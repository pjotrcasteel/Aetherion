using Aetherion.Experiments.Kernel.Contracts;

namespace Aetherion.Experiments.Kernel.Observer;

public sealed class CommitObserver(IQueryBus queries)
{
    public long Operations { get; private set; }
    public long Notifications { get; private set; }
    public CounterState Last { get; private set; }

    public void Observe(CounterChanged change)
    {
        if (change.Count <= 0 || change.State.Version != Last.Version + change.Count ||
            queries.Query<ReadCounter, CounterState>(new ReadCounter()) != change.State)
        {
            throw new InvalidOperationException("Observer did not see committed state in order.");
        }

        Operations += change.Count;
        Notifications++;
        Last = change.State;
    }
}
