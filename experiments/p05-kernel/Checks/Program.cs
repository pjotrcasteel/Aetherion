using System.Diagnostics;
using System.Text.Json;
using Aetherion.Experiments.Kernel.Contracts;
using Aetherion.Experiments.Kernel.Owner;
using Aetherion.Experiments.Kernel.Observer;
using Aetherion.Experiments.Kernel.Router;

const int operations = 200000;
const int batchSize = 100;
int checks = 0;

void Check(bool condition, string name)
{
    if (!condition)
    {
        throw new InvalidOperationException(name);
    }
    checks++;
    Console.WriteLine("PASS " + name);
}

void Reject(Action action, string name)
{
    try
    {
        action();
    }
    catch (InvalidOperationException)
    {
        Check(true, name);
        return;
    }
    throw new InvalidOperationException("Expected rejection: " + name);
}

TypedRouter Compose(CounterOwner owner, Action<CounterChanged>? subscriber = null)
{
    var router = new TypedRouter();
    router.RegisterCommand<Add, CounterChanged>(owner.Apply);
    router.RegisterQuery<ReadCounter, CounterState>(owner.Read);
    if (subscriber is not null)
    {
        router.Subscribe(subscriber);
    }
    return router;
}

void Seal(TypedRouter router) => router.Seal<Add, CounterChanged, ReadCounter, CounterState>();

var owner = new CounterOwner();
var router = Compose(owner);
var observer = new CommitObserver(router);
router.Subscribe<CounterChanged>(observer.Observe);
Reject(() => router.RegisterCommand<Add, CounterChanged>(owner.Apply), "duplicate command rejected");
Reject(() => router.RegisterQuery<ReadCounter, CounterState>(owner.Read), "duplicate query rejected");
Reject(() => router.Query<ReadCounter, CounterState>(new ReadCounter()), "unsealed query rejected");
Seal(router);
Reject(() => router.Subscribe<CounterChanged>(_ => { }), "sealed registration rejected");
Check(!router.Send<Add, CounterChanged>(new Add(0, 1)).Completed && observer.Notifications == 0, "invalid count emits no event");
Check(!router.Send<Add, CounterChanged>(new Add(10001, 1)).Completed && observer.Notifications == 0, "oversized batch rejected");
Check(!router.Send<Add, CounterChanged>(new Add(1, -1)).Completed && observer.Notifications == 0, "invalid delta emits no event");
Check(router.Query<ReadCounter, CounterState>(new ReadCounter()) == default, "rejections preserve state");
Check(router.Send<Add, CounterChanged>(new Add(1, 7)).Completed, "single command completes");
Check(router.Send<Add, CounterChanged>(new Add(3, 2)).Completed, "batch completes");
Check(observer.Last == new CounterState(13, 4) && observer.Operations == 4 && observer.Notifications == 2, "committed facts and query order");
var snapshot = router.Query<ReadCounter, CounterState>(new ReadCounter());
router.Send<Add, CounterChanged>(new Add(1, 2));
Check(snapshot == new CounterState(13, 4), "read snapshot is a value");
Reject(() => Seal(new TypedRouter()), "missing routes rejected");
var incompatible = new TypedRouter();
incompatible.RegisterCommand<Add, CounterChanged>(owner.Apply);
incompatible.RegisterQuery<ReadCounter, long>(_ => 0);
Reject(() => Seal(incompatible), "wrong query signature rejected at seal");
var noObserver = Compose(new CounterOwner());
Seal(noObserver);
Check(noObserver.Send<Add, CounterChanged>(new Add(2, 3)).Completed, "zero subscribers allowed");

var failingOwner = new CounterOwner();
var failing = Compose(failingOwner, _ => throw new InvalidOperationException("Synthetic subscriber fault"));
Seal(failing);
Reject(() => failing.Send<Add, CounterChanged>(new Add(1, 1)), "subscriber failure surfaced");
Check(failingOwner.Read(new ReadCounter()) == new CounterState(1, 1), "committed state not falsely rolled back");
Reject(() => failing.Send<Add, CounterChanged>(new Add(1, 1)), "faulted router rejects additional work");
Reject(() => failing.Query<ReadCounter, CounterState>(new ReadCounter()), "faulted router rejects reads");
var recursive = Compose(new CounterOwner());
recursive.Subscribe<CounterChanged>(_ => recursive.Send<Add, CounterChanged>(new Add(1, 1)));
Seal(recursive);
Reject(() => recursive.Send<Add, CounterChanged>(new Add(1, 1)), "recursive commands rejected");
Check(!typeof(CounterOwner).Assembly.GetReferencedAssemblies().Any(a => a.Name is "Router" or "Observer") &&
      !typeof(CommitObserver).Assembly.GetReferencedAssemblies().Any(a => a.Name is "Router" or "Owner"), "participants isolated from implementations");

Sample Measure(string mode, int trial, int count)
{
    var target = new CounterOwner();
    var bus = Compose(target);
    var watch = new CommitObserver(mode == "direct" ? new DirectQuery(target) : bus);
    bus.Subscribe<CounterChanged>(watch.Observe);
    Seal(bus);
    int size = mode == "batch" ? batchSize : 1;
    var startBytes = GC.GetAllocatedBytesForCurrentThread();
    var start = Stopwatch.GetTimestamp();
    for (int i = 0; i < count; i += size)
    {
        var request = new Add(Math.Min(size, count - i), 3);
        if (mode == "direct")
        {
            var receipt = target.Apply(request);
            if (!receipt.Completed)
            {
                throw new InvalidOperationException("Direct workload rejected.");
            }
            watch.Observe(receipt.Event);
        }
        else if (!bus.Send<Add, CounterChanged>(request).Completed)
        {
            throw new InvalidOperationException("Routed workload rejected.");
        }
    }
    var elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
    var allocated = GC.GetAllocatedBytesForCurrentThread() - startBytes;
    var actual = bus.Query<ReadCounter, CounterState>(new ReadCounter());
    if (actual != new CounterState(3L * count, count) || watch.Last != actual || watch.Operations != count ||
        watch.Notifications != (count + size - 1) / size)
    {
        throw new InvalidOperationException("Non-equivalent benchmark outcome.");
    }
    return new Sample(mode, trial, count, elapsed, allocated, watch.Notifications, actual);
}

string[] modes = ["direct", "routed", "batch"];
for (int i = 0; i < 3; i++)
{
    foreach (var mode in modes)
    {
        _ = Measure(mode, -1, 20000);
    }
}
var samples = new List<Sample>();
for (int trial = 0; trial < 5; trial++)
{
    for (int i = 0; i < modes.Length; i++)
    {
        samples.Add(Measure(modes[(trial + i) % modes.Length], trial, operations));
    }
}
Check(samples.Count == 15 && samples.All(s => s.State == new CounterState(600000, 200000)), "all paired benchmark outcomes equal");
Console.WriteLine("PASS ALL");
var output = JsonSerializer.Serialize(new { Checks = checks, Runtime = Environment.Version.ToString(), Samples = samples },
    new JsonSerializerOptions { WriteIndented = true });
if (args.Length == 1)
{
    File.WriteAllText(args[0], output);
}
Console.WriteLine(output);

// Only the headless host may reference concrete implementations for the direct baseline.
sealed class DirectQuery(CounterOwner owner) : IQueryBus
{
    public R Query<T, R>(T query) where T : struct where R : struct
    {
        // Typed delegate cast avoids boxing on the reference path.
        if (typeof(T) != typeof(ReadCounter) || typeof(R) != typeof(CounterState))
        {
            throw new InvalidOperationException("Unexpected baseline query.");
        }
        return ((Func<T, R>)read)(query);
    }

    private readonly Delegate read = (Func<ReadCounter, CounterState>)owner.Read;
}
readonly record struct Sample(string Mode, int Trial, int Operations, double Milliseconds, long AllocatedBytes, long Notifications, CounterState State);
