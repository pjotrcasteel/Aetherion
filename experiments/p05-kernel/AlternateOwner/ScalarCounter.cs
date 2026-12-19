using Aetherion.Experiments.Kernel.Contracts;

namespace Aetherion.Experiments.Kernel.AlternateOwner;

// Independently stored scalars, same public contract; replace only at composition.
public sealed class ScalarCounter
{
    private long value;
    private long version;

    public CounterState Read(ReadCounter request) => new(value, version);

    public Outcome<CounterChanged> Apply(Add request)
    {
        if (request.Count < 1 || request.Count > 10000 || request.Delta <= 0)
            return default;

        long nextValue = checked(value + (long)request.Count * request.Delta);
        long nextVersion = checked(version + request.Count);
        value = nextValue;
        version = nextVersion;
        return new(true, new(new(value, version), request.Count));
    }
}
