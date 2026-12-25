using System.Diagnostics;
using System.Globalization;
using Aetherion.Experiments.Combined;

internal static class ResolutionChecks
{
    public static int Run(TextWriter output)
    {
        int assertions = 0;
        void Check(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException("Resolution check failed: " + message);
            assertions++;
        }

        Check(NativeGeometry.SourcePixelWorldUnits == 1f, "one source pixel occupies one authoritative world unit");
        Check(NativeGeometry.DiagnosticCameraZoom > 0, "presentation zoom is positive and separate from world units");

        foreach (int edge in new[] { 32, 64, 128 })
        {
            int pixelCount = checked(edge * edge);
            int removedPixel = (edge / 2) * edge + edge / 2;
            int[] intactPacket = PixelPacket(edge, -1);
            int[] damagedPacket = PixelPacket(edge, removedPixel);
            var intactReport = Report(intactPacket);
            var damagedReport = Report(damagedPacket);

            // Warm the managed geometry path before recording its diagnostic sample.
            _ = NativeGeometry.Build(Report(PixelPacket(2, -1)), 320, 160, null);
            long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
            long started = Stopwatch.GetTimestamp();
            NativeGeometry intact = NativeGeometry.Build(intactReport, 320, 160, null);
            long elapsedUs = (long)(Stopwatch.GetElapsedTime(started).TotalMilliseconds * 1000);
            long allocatedBytes = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;
            NativeGeometry damaged = NativeGeometry.Build(damagedReport, 320, 160, null);

            Check(intactPacket.Length == pixelCount * 4, $"{edge}x{edge} accepts a dimension supplied by the fixture");
            Check(intact.VoxelCount == pixelCount, $"{edge}x{edge} preserves one voxel record per source pixel");
            Check(intact.VertexCount == pixelCount * 6, $"{edge}x{edge} emits geometry for every supplied pixel");
            Check(damaged.VoxelCount == pixelCount - 1, $"{edge}x{edge} single-pixel destruction removes one voxel");
            Check(damaged.VertexCount == intact.VertexCount - 6, $"{edge}x{edge} destruction removes exactly one quad");
            Check(intact.Vertices.All(float.IsFinite) && damaged.Vertices.All(float.IsFinite), $"{edge}x{edge} geometry remains finite");

            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"resolution {edge}x{edge}: {pixelCount} source pixels, {intact.VertexCount} vertices, one-pixel delta 6 vertices, geometry {elapsedUs / 1000d:F3} ms, allocated {allocatedBytes} bytes (synthetic desktop CPU sample)"));
        }

        return assertions;
    }

    private static int[] PixelPacket(int edge, int omittedPixel)
    {
        var values = new List<int>(checked(edge * edge * 4));
        for (int y = 0; y < edge; y++)
        for (int x = 0; x < edge; x++)
        {
            if (y * edge + x == omittedPixel) continue;
            values.Add(x);
            values.Add(y);
            values.Add(1);
            values.Add(0);
        }
        return values.ToArray();
    }

    private static FrameResult Report(int[] voxels) => new(0, 2, 0, 0, 0, 0, voxels, [], null!);
}
