namespace Aetherion.Experiments.Voxel;

// Disposable material occupancy candidates, one cell per source pixel.
readonly record struct Cell(int X, int Y, int Z);
readonly record struct Voxel(Cell Cell, byte Material);

interface IGrid
{
    byte At(Cell cell);
    void Set(Cell cell, byte material);
    IEnumerable<Voxel> Voxels();
    long PayloadBytes { get; }
}

// Payload estimates exclude managed object, array, dictionary bucket and spare capacity overhead.
sealed class ReferenceGrid : IGrid
{
    private readonly Dictionary<Cell, byte> cells = new();
    public byte At(Cell cell) => cells.GetValueOrDefault(cell);
    public void Set(Cell cell, byte material)
    {
        if (material == 0) cells.Remove(cell);
        else cells[cell] = material;
    }
    public IEnumerable<Voxel> Voxels() => cells.Select(p => new Voxel(p.Key, p.Value));
    public long PayloadBytes => (long)cells.Count * 13;
}

sealed class ChunkGrid : IGrid
{
    private const int Shift = 3;
    private const int Edge = 1 << Shift;
    private const int Mask = Edge - 1;
    private readonly Dictionary<Cell, Chunk> chunks = new();

    private static Cell Key(Cell cell) => new(cell.X >> Shift, cell.Y >> Shift, cell.Z >> Shift);
    private static int Index(Cell cell) => (cell.X & Mask) | ((cell.Y & Mask) << Shift) | ((cell.Z & Mask) << (2 * Shift));
    public byte At(Cell cell) => chunks.TryGetValue(Key(cell), out var chunk) ? chunk.Values[Index(cell)] : (byte)0;
    public void Set(Cell cell, byte material)
    {
        var key = Key(cell);
        if (!chunks.TryGetValue(key, out var chunk))
        {
            if (material == 0) return;
            chunk = new();
            chunks.Add(key, chunk);
        }
        int index = Index(cell);
        byte previous = chunk.Values[index];
        if (material == previous) return;
        chunk.Values[index] = material;
        if (previous == 0) chunk.Count++;
        if (material == 0 && --chunk.Count == 0) chunks.Remove(key);
    }
    public IEnumerable<Voxel> Voxels()
    {
        foreach (var (key, chunk) in chunks)
            for (int i = 0; i < chunk.Values.Length; i++)
                if (chunk.Values[i] != 0)
                    yield return new(new((key.X << Shift) + (i & Mask),
                        (key.Y << Shift) + ((i >> Shift) & Mask),
                        (key.Z << Shift) + ((i >> (2 * Shift)) & Mask)), chunk.Values[i]);
    }
    public long PayloadBytes => (long)chunks.Count * (Edge * Edge * Edge + 12 + sizeof(int));

    private sealed class Chunk
    {
        public readonly byte[] Values = new byte[Edge * Edge * Edge];
        public int Count;
    }
}
