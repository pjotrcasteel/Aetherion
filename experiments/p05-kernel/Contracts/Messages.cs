namespace Aetherion.Experiments.Kernel.Contracts;

// Synthetic integer workload only. No production API or gameplay contract.
public readonly record struct Add(int Count, int Delta);
public readonly record struct ReadCounter;
public readonly record struct CounterState(long Value, long Version);
public readonly record struct CounterChanged(CounterState State, int Count);
public readonly record struct Outcome<T>(bool Completed, T Event) where T : struct;

public interface IQueryBus
{
    TResult Query<TQuery, TResult>(TQuery query) where TQuery : struct where TResult : struct;
}
