using System.Diagnostics;
using System.Globalization;

namespace Aetherion.Experiments.Runtime;

// Disposable test workload only. Not a game engine or production RNG.
public static class RuntimeProbe
{
    private static readonly (uint Seed, int Count, int Ticks, uint Expected)[] Cases =
    [
        (1, 1, 1, 0xf22889b5),
        (12345, 256, 120, 0xc21eae02),
        (12345, 4096, 240, 0x736e1ef5),
        (98765, 256, 120, 0xe5d23c02)
    ];

    public static string Run()
    {
        var lines = new List<string>();
        foreach (var (seed, count, ticks, expected) in Cases)
        {
            // Warm-up is excluded; independently assert every measured repetition.
            AssertDigest(Execute(seed, count, ticks), expected);
            for (var repetition = 0; repetition < 5; repetition++)
            {
                var before = AllocatedBytes();
                var start = Stopwatch.GetTimestamp();
                var digest = Execute(seed, count, ticks);
                var elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                var after = AllocatedBytes();
                AssertDigest(digest, expected);
                var allocation = before >= 0 && after >= before ? after - before : -1;
                lines.Add(FormattableString.Invariant(
                    $"case|{seed}|{count}|{ticks}|{repetition}|{digest:x8}|{elapsed:F6}|{allocation}|{GC.GetTotalMemory(false)}"));
            }
        }

        return string.Join("\n", lines);
    }

    private static uint Execute(uint seed, int count, int ticks)
    {
        var state = seed;
        var positions = new (int X, int Y)[count];

        for (var i = 0; i < count; i++)
        {
            positions[i] = ((int)(Next(ref state) % 1024), (int)(Next(ref state) % 1024));
        }

        for (var tick = 0; tick < ticks; tick++)
        {
            for (var i = 0; i < count; i++)
            {
                var dx = (int)(Next(ref state) % 3) - 1;
                var dy = (int)(Next(ref state) % 3) - 1;
                positions[i] = ((positions[i].X + dx) & 1023, (positions[i].Y + dy) & 1023);
            }
        }

        uint hash = 2166136261;
        foreach (var (x, y) in positions)
        {
            hash = Mix(Mix(hash, (uint)x), (uint)y);
        }

        return Mix(Mix(Mix(Mix(hash, seed), (uint)count), (uint)ticks), state);
    }

    private static uint Next(ref uint state)
    {
        state ^= state << 13;
        state ^= state >> 17;
        state ^= state << 5;
        return state;
    }

    private static uint Mix(uint hash, uint value)
    {
        return unchecked((hash ^ value) * 16777619);
    }

    private static long AllocatedBytes()
    {
        try
        {
            return GC.GetAllocatedBytesForCurrentThread();
        }
        catch (Exception ex) when (ex is PlatformNotSupportedException or NotImplementedException)
        {
            return -1;
        }
    }

    private static void AssertDigest(uint actual, uint expected)
    {
        if (actual != expected)
        {
            throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture,
                "Unexpected state digest {0:x8}; expected {1:x8}.", actual, expected));
        }
    }
}
