using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace Aetherion.Experiments.Rendering;

public readonly record struct Cell(int X, int Y, int Z);
public readonly record struct Point(float X, float Y, float Depth);
public readonly record struct GroundIntent(float X, float Y);
public readonly record struct Camera(float OriginX, float OriginY, float Scale, float DepthRange)
{
    public Point Project(float x, float y, float z) =>
        new(OriginX + (x - y) * Scale, OriginY + ((x + y) * 0.5f - z) * Scale, -(x + y + z) / DepthRange);

    public GroundIntent Ground(float screenX, float screenY)
    {
        var difference = (screenX - OriginX) / Scale;
        var sum = (screenY - OriginY) / Scale * 2;
        return new((sum + difference) * 0.5f, (sum - difference) * 0.5f);
    }

    public Camera Pan(float dx, float dy) => this with { OriginX = OriginX + dx, OriginY = OriginY + dy };
}

public sealed record Geometry(byte[] Bytes, int FaceCount, int VoxelCount, string WorldDigest, string GeometryDigest, double PreparationMs);
internal readonly record struct Face(Cell Cell, int Axis, int Color)
{
    public int Depth => 2 * (Cell.X + Cell.Y + Cell.Z) + 4;
}

/// <summary>Disposable read-only fixture. Each occupied cell is one source-artwork voxel.</summary>
public sealed partial class VoxelScene
{
    private readonly Dictionary<Cell, int> cells;
    private readonly Face[] faces;
    private readonly string digest;
    private readonly GroveObject[] objects;
    public int SpriteCount => objects.Length;
    public int Size { get; }
    public int VoxelCount => cells.Count;
    public int FaceCount => faces.Length;
    public string WorldDigest => digest;

    private VoxelScene(int size, Dictionary<Cell, int> occupied, GroveObject[]? objectDefinitions = null, IEnumerable<Face>? preparedFaces = null, RegionCache? preparedRegions = null)
    {
        Size = size;
        regionCache = preparedRegions;
        cells = new(occupied);
        objects = objectDefinitions is null ? [] : (GroveObject[])objectDefinitions.Clone();
        var visible = preparedFaces ?? cells.Keys.SelectMany(cell => ExtractFaces(cells, cell));
        faces = visible.OrderBy(f => f.Depth).ThenBy(f => f.Cell.X).ThenBy(f => f.Cell.Y)
            .ThenBy(f => f.Cell.Z).ThenBy(f => f.Axis).ToArray();
        // Stable ordered occupied cells, independent of camera or presentation.
        var state = cells.OrderBy(p => p.Key.X).ThenBy(p => p.Key.Y).ThenBy(p => p.Key.Z)
            .SelectMany(p => new[] { p.Key.X, p.Key.Y, p.Key.Z, p.Value }).ToArray();
        // Entity descriptors participate in fixture identity, independently of their artwork.
        if (objects.Length > 0)
        {
            state = state.Concat(objects.SelectMany(o => new[] { o.X, o.Y, o.Kind, o.Radius, o.Height })).ToArray();
        }
        digest = Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(state.AsSpan()))).ToLowerInvariant();
    }

    private static IEnumerable<Face> ExtractFaces(Dictionary<Cell,int> occupied, Cell cell)
    {
        if (!occupied.TryGetValue(cell,out var color))
        {
            yield break;
        }
        for (var axis=0;axis<3;axis++)
        {
            var neighbor=axis switch
            {
                0 => cell with { X=cell.X+1 },
                1 => cell with { Y=cell.Y+1 },
                _ => cell with { Z=cell.Z+1 }
            };
            if (!occupied.ContainsKey(neighbor))
            {
                yield return new Face(cell,axis,Shade(color,axis));
            }
        }
    }

    public static VoxelScene Canonical(bool overlap = true)
    {
        var occupied = new Dictionary<Cell, int> { [new(0, 0, 0)] = 0xD6A450 };
        if (overlap)
        {
            occupied[new(1, 1, 1)] = 0x50C878; // exactly overlaps in projection, closer to camera
        }
        return new(2, occupied);
    }

    public static VoxelScene Adjacent() => new(2, new() { [new(0, 0, 0)] = 0x50C878, [new(1, 0, 0)] = 0x50C878 });

    public static VoxelScene Forest(int size)
    {
        if (size is not (32 or 100 or 224))
        {
            throw new ArgumentOutOfRangeException(nameof(size));
        }
        var occupied = new Dictionary<Cell, int>(size * size);
        for (var x = 0; x < size; x++)
        for (var y = 0; y < size; y++)
        {
            var hash = unchecked((uint)(x * 73856093 ^ y * 19349663));
            var path = Math.Abs(x - size / 2 - (int)(3 * Math.Sin(y * 0.17))) <= 2;
            var ground = path ? 0xA28A5C : (hash % 3) switch { 0 => 0x4C8B58, 1 => 0x548F62, _ => 0x397A50 };
            occupied[new(x, y, 0)] = ground;
        }
        // Deliberately small handcrafted-style diagnostic features, not procedural gameplay.
        for (var x = 5; x < size - 4; x += 11)
        for (var y = 6; y < size - 4; y += 13)
        {
            if (Math.Abs(x - size / 2) < 6)
            {
                continue;
            }
            for (var z = 1; z <= 5; z++)
            {
                occupied[new(x, y, z)] = 0x795335;
            }
            for (var dx = -1; dx <= 1; dx++)
            for (var dy = -1; dy <= 1; dy++)
            for (var z = 4; z <= 6; z++)
            {
                if (Math.Abs(dx) + Math.Abs(dy) + Math.Abs(z - 5) <= 2)
                {
                    occupied[new(x + dx, y + dy, z)] = z == 6 ? 0x91C778 : 0x397B4E;
                }
            }
        }
        var center = size / 2;
        occupied[new(center, center, 1)] = 0x6844A8;
        occupied[new(center, center, 2)] = 0x8661CB;
        occupied[new(center, center, 3)] = 0xE2B98C;
        occupied[new(center, center, 4)] = 0x513F88;
        occupied[new(center + 3, center + 2, 1)] = 0x9295A0;
        occupied[new(center + 3, center + 2, 2)] = 0xB4B6BD;
        return new(size, occupied);
    }

    public Camera Fit(float width, float height, bool canonical)
    {
        var scale = canonical ? 24 : Math.Min((width - 16) / (2 * Size), (height - 24) / (Size + 8));
        return new(width / 2, canonical ? height / 2 : (height - Size * scale) / 2 + 5 * scale,
            Math.Max(0.1f, scale), 3 * Size + 24);
    }

    private static int Shade(int color, int axis)
    {
        var amount = axis switch { 0 => 80, 1 => 60, _ => 100 };
        var r = (color >> 16 & 255) * amount / 100;
        var g = (color >> 8 & 255) * amount / 100;
        var b = (color & 255) * amount / 100;
        return r << 16 | g << 8 | b;
    }

    /// <summary>One packed batch: six vertices per face, each x/y/depth/r/g/b float32.</summary>
    public Geometry Build(Camera camera, bool reverseFaces = false) => BuildFaces(camera, faces, reverseFaces);

    private Geometry BuildFaces(Camera camera, Face[] selected, bool reverseFaces = false)
    {
        var watch = Stopwatch.StartNew();
        var values = new float[selected.Length * 36];
        var cursor = 0;
        Span<Point> quad = stackalloc Point[4];
        for (var index = 0; index < selected.Length; index++)
        {
            var f = selected[reverseFaces ? selected.Length - 1 - index : index];
            ProjectFace(camera,f,quad);
            Write(quad[0]); Write(quad[1]); Write(quad[2]);
            Write(quad[0]); Write(quad[2]); Write(quad[3]);
            void Write(Point p)
            {
                values[cursor++] = p.X;
                values[cursor++] = p.Y;
                values[cursor++] = p.Depth;
                values[cursor++] = f.Color >> 16 & 255;
                values[cursor++] = f.Color >> 8 & 255;
                values[cursor++] = f.Color & 255;
            }
        }
        var bytes = MemoryMarshal.AsBytes(values.AsSpan()).ToArray();
        var hash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        return new(bytes, selected.Length, cells.Count, digest, hash, watch.Elapsed.TotalMilliseconds);
    }

    private static void ProjectFace(Camera camera, Face f, Span<Point> quad)
    {
        var (x, y, z) = f.Cell;
        switch (f.Axis)
        {
            case 0:
                quad[0] = camera.Project(x + 1, y, z);
                quad[1] = camera.Project(x + 1, y + 1, z);
                quad[2] = camera.Project(x + 1, y + 1, z + 1);
                quad[3] = camera.Project(x + 1, y, z + 1);
                break;
            case 1:
                quad[0] = camera.Project(x, y + 1, z);
                quad[1] = camera.Project(x + 1, y + 1, z);
                quad[2] = camera.Project(x + 1, y + 1, z + 1);
                quad[3] = camera.Project(x, y + 1, z + 1);
                break;
            default:
                quad[0] = camera.Project(x, y, z + 1);
                quad[1] = camera.Project(x + 1, y, z + 1);
                quad[2] = camera.Project(x + 1, y + 1, z + 1);
                quad[3] = camera.Project(x, y + 1, z + 1);
                break;
        }
    }
}
