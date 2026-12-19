using System.Diagnostics;
using System.Text.Json;
using Aetherion.Experiments.Voxel;

int checks = 0;
void Check(bool ok, string description)
{
    if (!ok) throw new InvalidOperationException(description);
    checks++;
    Console.WriteLine("PASS " + description);
}

Cell[] directions = [new(1,0,0), new(-1,0,0), new(0,1,0), new(0,-1,0), new(0,0,1), new(0,0,-1)];
Cell Plus(Cell a, Cell b) => new(checked(a.X + b.X), checked(a.Y + b.Y), checked(a.Z + b.Z));
Voxel[] Ordered(IGrid grid) => grid.Voxels().OrderBy(v => v.Cell.X).ThenBy(v => v.Cell.Y).ThenBy(v => v.Cell.Z).ToArray();
Face[] Faces(IGrid grid) => Ordered(grid).SelectMany(v => directions.Select((d, i) => (d, i))
    .Where(pair => grid.At(Plus(v.Cell, pair.d)) == 0)
    .Select(pair => new Face(v.Cell, pair.i, v.Material))).ToArray();
bool OccupiedBox(IGrid grid, Cell low, Cell high)
{
    for (int x = low.X; x <= high.X; x++)
    for (int y = low.Y; y <= high.Y; y++)
    for (int z = low.Z; z <= high.Z; z++)
        if (grid.At(new(x,y,z)) != 0) return true;
    return false;
}

foreach (IGrid grid in new IGrid[] { new ReferenceGrid(), new ChunkGrid() })
{
    var a = new Cell(-1, -8, 7);
    var b = new Cell(0, -8, 7);
    grid.Set(a, 2);
    Check(grid.At(a) == 2 && grid.At(b) == 0 && Faces(grid).Length == 6, "single unit voxel, empty across chunk boundary");
    grid.Set(b, 3);
    Check(Faces(grid).Length == 10 && OccupiedBox(grid, a, b), "adjacent voxel shared face removed, occupied box");
    grid.Set(a, 4);
    Check(grid.At(a) == 4 && Ordered(grid).Length == 2, "material overwrite retains occupancy");
    grid.Set(a, 0);
    grid.Set(a, 0);
    Check(Faces(grid).Length == 6 && !OccupiedBox(grid, a, a), "repeated removal and restored neighbor face");
    grid.Set(b, 0);
    Check(Ordered(grid).Length == 0 && grid.PayloadBytes == 0, "empty occupancy releases logical payload");
    grid.Set(new(-9, -9, -9), 7);
    Check(grid.Voxels().Single() == new Voxel(new(-9,-9,-9),7), "negative chunk reconstruction");
}

Voxel[] Fixture(int size, bool dense)
{
    var cells = new List<Voxel>();
    for (int x = -size/2; x < size/2; x++)
    for (int y = -size/2; y < size/2; y++)
    for (int z = -8; z < 8; z++)
    {
        uint h = unchecked((uint)(x * 73856093 ^ y * 19349663 ^ z * 83492791));
        if (dense ? h % 10 != 0 : h % 41 == 0)
            cells.Add(new(new(x,y,z), (byte)(1 + h % 5)));
    }
    return cells.ToArray();
}

Voxel[] Mutations(int size)
{
    var changes = new List<Voxel>();
    for (int x = -size/2; x < size/2; x++)
    for (int y = -size/2; y < size/2; y++)
    {
        // Cross zero and positive/negative 8-cell boundaries.
        if (x*x + y*y <= size*size/16)
            for (int z = -5; z <= 5; z++)
                changes.Add(new(new(x,y,z), 0));
        if ((x + y) % 17 == 0)
            changes.Add(new(new(x,y,7), 6));
    }
    return changes.ToArray();
}

Cell[] Queries(int size)
{
    var cells = new List<Cell>();
    for (int x = -size/2-1; x <= size/2; x++)
    for (int y = -size/2-1; y <= size/2; y++)
    for (int z = -9; z <= 8; z++)
        cells.Add(new(x,y,z));
    return cells.ToArray();
}

(Stage Stage, T Output) Timed<T>(Func<T> work)
{
    long before = GC.GetAllocatedBytesForCurrentThread();
    long start = Stopwatch.GetTimestamp();
    T output = work();
    double ms = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
    return (new(ms, GC.GetAllocatedBytesForCurrentThread() - before), output);
}

(IGrid Grid, Sample Sample, byte[] QueryResults, Face[] Faces) Measure(string mode, int size, bool dense,
    int trial, Voxel[] input, Voxel[] mutations, Cell[] queries)
{
    var build = Timed(() =>
    {
        IGrid candidate = mode == "reference" ? new ReferenceGrid() : new ChunkGrid();
        foreach (var v in input) candidate.Set(v.Cell, v.Material);
        return candidate;
    });
    var grid = build.Output;
    long initialPayload = grid.PayloadBytes;
    // Query buffer is intentionally included in both modes.
    var read = Timed(() => queries.Select(grid.At).ToArray());
    var mutation = Timed(() =>
    {
        foreach (var v in mutations) grid.Set(v.Cell, v.Material);
        foreach (var v in mutations) grid.Set(v.Cell, v.Material);
        return grid.PayloadBytes;
    });
    var surface = Timed(() => Faces(grid));
    return (grid, new(mode, size, dense, trial, input.Length, queries.Length, 2 * mutations.Length,
        initialPayload, mutation.Output, build.Stage, read.Stage, mutation.Stage, surface.Stage, surface.Output.Length),
        read.Output, surface.Output);
}

// Independently account for retained chunk payload from reference occupancy, including
// negative positions. Correctness probes are not included in the paired timings.
void VerifyMutationPasses(Voxel[] input, Voxel[] mutations, string label)
{
    IGrid reference = new ReferenceGrid();
    IGrid candidate = new ChunkGrid();
    void CheckState(string phase)
    {
        var expected = Ordered(reference);
        long occupiedChunks = expected.Select(v => (
            Math.Floor(v.Cell.X / 8.0), Math.Floor(v.Cell.Y / 8.0), Math.Floor(v.Cell.Z / 8.0)))
            .Distinct().LongCount();
        Check(expected.SequenceEqual(Ordered(candidate)), $"{label} material state {phase}");
        Check(candidate.PayloadBytes == occupiedChunks * 528 &&
              reference.PayloadBytes == expected.LongLength * 13, $"{label} independent payload accounting {phase}");
    }
    foreach (var v in input)
    {
        reference.Set(v.Cell, v.Material);
        candidate.Set(v.Cell, v.Material);
    }
    CheckState("build");
    foreach (var v in mutations)
    {
        reference.Set(v.Cell, v.Material);
        candidate.Set(v.Cell, v.Material);
    }
    CheckState("first mutation pass");
    var previous = Ordered(reference);
    foreach (var v in mutations)
    {
        reference.Set(v.Cell, v.Material);
        candidate.Set(v.Cell, v.Material);
    }
    CheckState("repeated mutation pass");
    Check(previous.SequenceEqual(Ordered(reference)), $"{label} identical second pass is idempotent");
}

var samples = new List<Sample>();
foreach (int size in new[] { 32, 64 })
foreach (bool dense in new[] { false, true })
{
    var input = Fixture(size, dense);
    var mutations = Mutations(size);
    var queries = Queries(size);
    VerifyMutationPasses(input, mutations, $"{size}/{dense}");
    for (int trial = -2; trial < 5; trial++)
    {
        var first = trial % 2 == 0 ? "reference" : "chunk";
        var second = first == "reference" ? "chunk" : "reference";
        var a = Measure(first, size, dense, trial, input, mutations, queries);
        var b = Measure(second, size, dense, trial, input, mutations, queries);
        Check(a.QueryResults.SequenceEqual(b.QueryResults) &&
              Ordered(a.Grid).SequenceEqual(Ordered(b.Grid)) &&
              a.Faces.SequenceEqual(b.Faces), $"query, final occupancy/material and all six-direction surface parity {size}/{dense}/{trial}");
        Check(queries.All(c => a.Grid.At(c) == b.Grid.At(c)), $"post-mutation point collision parity {size}/{dense}/{trial}");
        for (int offset = -size/2; offset < size/2; offset += 7)
        {
            var low = new Cell(offset, offset, -3);
            var high = new Cell(offset + 2, offset + 2, 0);
            Check(OccupiedBox(a.Grid, low, high) == OccupiedBox(b.Grid, low, high), $"box collision parity {size}/{dense}/{trial}/{offset}");
        }
        if (trial >= 0)
        {
            samples.Add(a.Sample);
            samples.Add(b.Sample);
        }
    }
}
Check(samples.Count == 40, "40 measured paired samples");
var json = JsonSerializer.Serialize(new { Checks = checks, Runtime = Environment.Version.ToString(), Samples = samples },
    new JsonSerializerOptions { WriteIndented = true });
if (args.Length == 1) File.WriteAllText(args[0], json);
Console.WriteLine(json);
Console.WriteLine("PASS ALL");

readonly record struct Face(Cell Cell, int Direction, byte Material);
readonly record struct Stage(double Milliseconds, long AllocatedBytes);
readonly record struct Sample(string Mode, int Size, bool Dense, int Trial, int InputVoxels,
    int Queries, int Mutations, long InitialPayload, long FinalPayload, Stage Build, Stage Read, Stage Mutation, Stage Surface, int FaceCount);
