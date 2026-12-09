namespace Aetherion.Experiments.Rendering;

// Experimental contiguous patch of the packed visual batch. Match complete face/sprite
// records, not arbitrary bytes. This preserves reference submission order exactly.
public sealed record GeometryPatch(int OldLength, int NewLength, int PrefixBytes, int SuffixBytes, byte[] Changed)
{
    public const int RecordBytes = 192;
    private const int CapacityStep = 1024 * 1024;

    // Reserve bounded headroom for newly exposed faces. Destruction may grow a mesh.
    public static int ReserveCapacity(int length)
    {
        if (length < 0 || length % RecordBytes != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length));
        }
        return checked((length / CapacityStep + 1) * CapacityStep);
    }

    public static GeometryPatch Create(byte[] before, byte[] after)
    {
        if (before.Length % RecordBytes != 0 || after.Length % RecordBytes != 0)
        {
            throw new ArgumentException("Expected complete visual face/sprite records");
        }

        var common = Math.Min(before.Length, after.Length);
        var prefix = 0;
        while (prefix < common && before.AsSpan(prefix,RecordBytes).SequenceEqual(after.AsSpan(prefix,RecordBytes)))
        {
            prefix += RecordBytes;
        }

        var suffix = 0;
        while (prefix + suffix < common &&
            before.AsSpan(before.Length-suffix-RecordBytes,RecordBytes)
                .SequenceEqual(after.AsSpan(after.Length-suffix-RecordBytes,RecordBytes)))
        {
            suffix += RecordBytes;
        }

        return new(before.Length,after.Length,prefix,suffix,after.AsSpan(prefix,after.Length-prefix-suffix).ToArray());
    }

    public byte[] Reconstruct(byte[] before)
    {
        if (before.Length != OldLength)
        {
            throw new ArgumentException("Unexpected baseline geometry length");
        }

        var result = new byte[NewLength];
        before.AsSpan(0,PrefixBytes).CopyTo(result);
        Changed.CopyTo(result,PrefixBytes);
        before.AsSpan(OldLength-SuffixBytes,SuffixBytes).CopyTo(result.AsSpan(NewLength-SuffixBytes));
        return result;
    }
}
