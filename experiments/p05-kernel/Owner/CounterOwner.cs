using Aetherion.Experiments.Kernel.Contracts;

namespace Aetherion.Experiments.Kernel.Owner;

public sealed class CounterOwner
{
    private CounterState state;

    public CounterState Read(ReadCounter request) => state;

    public Outcome<CounterChanged> Apply(Add request)
    {
        if (request.Count is < 1 or > 10000 || request.Delta <= 0)
        {
            return default;
        }

        // Validate both arithmetic results before committing either.
        var next = new CounterState(checked(state.Value + (long)request.Count * request.Delta),
            checked(state.Version + request.Count));
        state = next;
        return new Outcome<CounterChanged>(true, new CounterChanged(next, request.Count));
    }
}
