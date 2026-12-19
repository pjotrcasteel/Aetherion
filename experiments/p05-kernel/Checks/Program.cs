using System.Diagnostics;
using System.Text.Json;
using Aetherion.Experiments.Kernel.Contracts;
using Aetherion.Experiments.Kernel.AlternateOwner;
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
    return ComposeHandlers(owner.Apply, owner.Read, subscriber);
}

TypedRouter ComposeHandlers(Func<Add, Outcome<CounterChanged>> apply, Func<ReadCounter, CounterState> read, Action<CounterChanged>? subscriber = null)
{
    var router = new TypedRouter();
    router.RegisterCommand<Add, CounterChanged>(apply);
    router.RegisterQuery<ReadCounter, CounterState>(read);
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
var wrongCommand = new TypedRouter();
wrongCommand.RegisterCommand<Add, CounterState>(_ => default);
wrongCommand.RegisterQuery<ReadCounter, CounterState>(owner.Read);
Reject(() => Seal(wrongCommand), "wrong command signature rejected at seal");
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

// Repeat the same scheduled contract workload with either concrete owner.
(CounterState State, CounterChanged[] Events, int[] Order) RunCohort(bool substitute, int budget)
{
    var primary = new CounterOwner();
    var alternate = new ScalarCounter();
    var bus = substitute ? ComposeHandlers(alternate.Apply, alternate.Read) : Compose(primary);
    var watch = new CommitObserver(bus);
    var events = new List<CounterChanged>();
    var order = new List<int>();
    bus.Subscribe<CounterChanged>(watch.Observe);
    bus.Subscribe<CounterChanged>(events.Add);
    Seal(bus);
    var scheduler = new BoundedScheduler(4);
    int rejected = 0;
    Action Job(int id, Add request) => () =>
    {
        order.Add(id);
        if (!bus.Send<Add, CounterChanged>(request).Completed)
            rejected++;
    };

    Check(scheduler.TryEnqueue(1, -1, Job(0, new Add(1, 5))), "admit predecessor");
    Check(scheduler.TryEnqueue(9, 0, Job(1, new Add(2, 3))), "admit dependent high priority");
    Check(scheduler.TryEnqueue(2, -1, Job(2, new Add(1, 0))), "admit independent rejected command");
    Check(scheduler.TryEnqueue(2, -1, Job(3, new Add(3, 4))), "admit equal priority");
    var overflow = Job(4, new Add(1, 2));
    Check(!scheduler.TryEnqueue(99, -1, overflow) && scheduler.Pending == 4, "capacity rejects before admission");
    Reject(scheduler.Reset, "pending cohort cannot reset");
    int first = scheduler.Run(budget);
    Check(first == Math.Min(budget, 4) && scheduler.Pending == 4 - first, "execution budget preserves backlog");
    Check(!scheduler.TryEnqueue(99, -1, overflow), "sealed cohort rejects new arrivals");
    while (scheduler.Pending > 0)
        scheduler.Run(budget);
    Check(order.SequenceEqual(new[] { 2, 3, 0, 1 }), "priority, tie order and dependency deterministic");
    Check(rejected == 1 && watch.Notifications == 3 && watch.Operations == 6, "rejected command has no committed notification");
    scheduler.Reset();
    Check(scheduler.TryEnqueue(99, -1, overflow) && scheduler.Run(1) == 1, "caller retries overflow in next cohort");
    Check(watch.Last == new CounterState(25, 7) && watch.Operations == 7 &&
          watch.Notifications == 4 && scheduler.Pending == 0, "required work drained without loss or duplicate");
    Check((substitute ? primary.Read(new ReadCounter()) : alternate.Read(new ReadCounter())) == default,
        "unselected owner remains unchanged");
    return (watch.Last, events.ToArray(), order.ToArray());
}

var reference = RunCohort(false, 1);
var replacement = RunCohort(true, 3);
var replay = RunCohort(false, 4);
Check(reference.State == replacement.State && reference.Events.SequenceEqual(replacement.Events) &&
      reference.Order.SequenceEqual(replacement.Order), "composition substitute identical committed trace");
Check(reference.State == replay.State && reference.Events.SequenceEqual(replay.Events) &&
      reference.Order.SequenceEqual(replay.Order), "different step budgets replay identical trace");
Check(!typeof(ScalarCounter).Assembly.GetReferencedAssemblies().Any(a => a.Name is "Owner" or "Observer" or "Router") &&
      !typeof(CounterOwner).Assembly.GetReferencedAssemblies().Any(a => a.Name == "AlternateOwner") &&
      !typeof(CommitObserver).Assembly.GetReferencedAssemblies().Any(a => a.Name == "AlternateOwner") &&
      !typeof(BoundedScheduler).Assembly.GetReferencedAssemblies().Any(a => a.Name is "Owner" or "Observer" or "AlternateOwner"),
    "substitution and scheduler preserve implementation isolation");

// Distinguish a sealed cohort from a full queue: capacity remains available.
var partial = new BoundedScheduler(3);
int drained = 0;
Check(partial.TryEnqueue(1, -1, () => drained++) &&
      partial.TryEnqueue(1, 0, () => drained++), "partially filled cohort admitted");
Check(partial.Run(1) == 1 && partial.Pending == 1, "partial cohort started");
Check(!partial.TryEnqueue(99, -1, () => drained++) && partial.Pending == 1,
    "sealed cohort rejects arrivals despite spare capacity");
Check(partial.Run(1) == 1 && drained == 2, "partial cohort drains");
partial.Reset();
Check(partial.TryEnqueue(1, -1, () => drained++) && partial.Run(1) == 1 && drained == 3,
    "admission reopens only after reset");

var broken = new BoundedScheduler(2);
Reject(() => broken.TryEnqueue(1, 0, () => { }), "missing/self dependency rejected");
var faultOwner = new CounterOwner();
var faultBus = Compose(faultOwner, _ => throw new InvalidOperationException("Committed subscriber fault"));
Seal(faultBus);
int later = 0;
Check(broken.TryEnqueue(1, -1, () => faultBus.Send<Add, CounterChanged>(new Add(1, 3))) &&
      broken.TryEnqueue(9, 0, () => later++), "fault cohort admitted");
Reject(() => broken.Run(2), "scheduled committed fault surfaced");
Check(faultOwner.Read(new ReadCounter()) == new CounterState(3, 1) && later == 0 &&
      broken.Pending == 2, "fault does not replay committed effect or execute dependent");
Reject(() => broken.Run(2), "faulted scheduler cannot resume");
Reject(broken.Reset, "faulted scheduler cannot discard backlog");
Reject(() => broken.TryEnqueue(1, -1, () => { }), "faulted scheduler cannot accept work");
var nested = new BoundedScheduler(1);
nested.TryEnqueue(1, -1, () => nested.Run(1));
Reject(() => nested.Run(1), "recursive scheduling rejected");

// Same routed callbacks and notifications in both modes; only dispatch differs.
ScheduleSample MeasureSchedule(string mode, int trial, int count)
{
    const int width = 8;
    var target = new CounterOwner();
    var bus = Compose(target);
    var watch = new CommitObserver(bus);
    bus.Subscribe<CounterChanged>(watch.Observe);
    Seal(bus);
    var scheduler = new BoundedScheduler(width);
    Action work = () =>
    {
        if (!bus.Send<Add, CounterChanged>(new Add(1, 3)).Completed)
            throw new InvalidOperationException("Scheduled workload rejected.");
    };
    var startBytes = GC.GetAllocatedBytesForCurrentThread();
    var start = Stopwatch.GetTimestamp();
    for (int offset = 0; offset < count; offset += width)
    {
        int n = Math.Min(width, count - offset);
        for (int i = 0; i < n; i++)
        {
            if (mode == "inline")
                work();
            else if (!scheduler.TryEnqueue(1, i - 1, work))
                throw new InvalidOperationException("Unexpected backpressure.");
        }
        if (mode == "scheduled")
        {
            while (scheduler.Pending > 0)
                scheduler.Run(3);
            scheduler.Reset();
        }
    }
    var elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
    var bytes = GC.GetAllocatedBytesForCurrentThread() - startBytes;
    var state = bus.Query<ReadCounter, CounterState>(new ReadCounter());
    if (state != new CounterState(3L * count, count) || watch.Last != state ||
        watch.Notifications != count || watch.Operations != count || scheduler.Pending != 0)
        throw new InvalidOperationException("Scheduling benchmark outcomes differ.");
    return new(mode, trial, count, elapsed, bytes, watch.Notifications, state);
}

var scheduleSamples = new List<ScheduleSample>();
for (int i = 0; i < 3; i++)
{
    _ = MeasureSchedule("inline", -1, 20000);
    _ = MeasureSchedule("scheduled", -1, 20000);
}
string[] scheduleModes = ["inline", "scheduled"];
for (int trial = 0; trial < 5; trial++)
    for (int i = 0; i < scheduleModes.Length; i++)
        scheduleSamples.Add(MeasureSchedule(scheduleModes[(trial + i) % 2], trial, operations));
Check(scheduleSamples.Count == 10 && scheduleSamples.All(s => s.State == new CounterState(600000, 200000)),
    "all scheduling benchmark outcomes equal");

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
var output = JsonSerializer.Serialize(new { Checks = checks, Runtime = Environment.Version.ToString(), Samples = samples, ScheduleSamples = scheduleSamples },
    new JsonSerializerOptions { WriteIndented = true });
if (args.Length == 1)
{
    File.WriteAllText(args[0], output);
}
Console.WriteLine(output);
Console.WriteLine("PASS ALL");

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

readonly record struct ScheduleSample(string Mode, int Trial, int Operations, double Milliseconds, long AllocatedBytes, long Notifications, CounterState State);
