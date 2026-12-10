using System.Diagnostics;

namespace Aetherion.Experiments.Rendering;

public sealed record CullingMetrics(int RegionSize, int TotalRegions, int VisibleRegions, int TotalFaces, int SubmittedFaces,
    double SelectionMs, int ReusedRegions, int RebuiltRegions, bool CacheHit);
public sealed record CulledGeometry(Geometry Geometry, CullingMetrics Metrics);

public sealed partial class VoxelScene
{
    private const int CachedRegionSize = 16;
    private readonly record struct RegionKey(int X,int Y);
    private sealed record RegionMesh(Face[] Faces,int MinX,int MaxX,int MinY,int MaxY,int MinZ,int MaxZ)
    {
        public static RegionMesh Create(Face[] entries) => new(entries,
            entries.Min(f=>f.Cell.X),entries.Max(f=>f.Cell.X)+1,
            entries.Min(f=>f.Cell.Y),entries.Max(f=>f.Cell.Y)+1,
            entries.Min(f=>f.Cell.Z),entries.Max(f=>f.Cell.Z)+1);
    }

    // Private derived presentation data, scoped to this immutable snapshot.
    // Region arrays are never mutated after publication.
    private sealed record RegionCache(Dictionary<RegionKey,RegionMesh> Meshes,int Reused,int Rebuilt);
    private RegionCache? regionCache;

    private static RegionKey Region(Cell cell,int size) => new((int)Math.Floor(cell.X/(double)size),
        (int)Math.Floor(cell.Y/(double)size));

    private RegionCache CreateRegionCache(int size)
    {
        var meshes=faces.GroupBy(f=>Region(f.Cell,size)).ToDictionary(g=>g.Key,g=>RegionMesh.Create(g.ToArray()));
        return new(meshes,0,meshes.Count);
    }

    private RegionCache? UpdateRegionCache(HashSet<Cell> dirty,Face[] updated)
    {
        if (regionCache is not { } previous)
        {
            return null;
        }
        var keys=dirty.Select(cell=>Region(cell,CachedRegionSize)).ToHashSet();
        var replacements=updated.GroupBy(f=>Region(f.Cell,CachedRegionSize)).ToDictionary(g=>g.Key,g=>g.ToArray());
        var meshes=new Dictionary<RegionKey,RegionMesh>(previous.Meshes);
        var rebuilt=0;
        foreach(var key in keys)
        {
            var retained=previous.Meshes.TryGetValue(key,out var old)
                ? old.Faces.Where(f=>!dirty.Contains(f.Cell)) : Enumerable.Empty<Face>();
            var additions=replacements.TryGetValue(key,out var fresh) ? fresh : Array.Empty<Face>();
            var entries=retained.Concat(additions).ToArray();
            if(entries.Length==0)
            {
                meshes.Remove(key);
            }
            else
            {
                meshes[key]=RegionMesh.Create(entries);
                rebuilt++;
            }
        }
        var reused=meshes.Keys.Count(key=>!keys.Contains(key));
        return new(meshes,reused,rebuilt);
    }

    // Preserve the exact global reference face order. Region meshes cache descriptors
    // and bounds, not projected GPU vertices. Selection and packing remain batched.
    public CulledGeometry BuildCulledVisual(Camera camera,float width,float height,int regionSize=CachedRegionSize,bool referencePacking=false)
    {
        if(width<=0 || height<=0 || regionSize<=0)
        {
            throw new ArgumentOutOfRangeException(nameof(regionSize));
        }
        var watch=Stopwatch.StartNew();
        var cacheHit=regionSize==CachedRegionSize && regionCache is not null;
        var cache=regionSize==CachedRegionSize
            ? regionCache ??= CreateRegionCache(regionSize)
            : CreateRegionCache(regionSize);
        var visible=new HashSet<RegionKey>();
        foreach(var (key,mesh) in cache.Meshes)
        {
            var left=camera.Project(mesh.MinX,mesh.MaxY,mesh.MinZ).X;
            var right=camera.Project(mesh.MaxX,mesh.MinY,mesh.MinZ).X;
            var top=camera.Project(mesh.MinX,mesh.MinY,mesh.MaxZ).Y;
            var bottom=camera.Project(mesh.MaxX,mesh.MaxY,mesh.MinZ).Y;
            if(right>=-1 && left<=width+1 && bottom>=-1 && top<=height+1)
            {
                visible.Add(key);
            }
        }
        var selected=faces.Where(face=>visible.Contains(Region(face.Cell,regionSize))).ToArray();
        var selectionMs=watch.Elapsed.TotalMilliseconds;
        var geometry=BuildVisualFaces(camera,selected,referencePacking);
        return new(geometry with { PreparationMs=geometry.PreparationMs+selectionMs },
            new(regionSize,cache.Meshes.Count,visible.Count,faces.Length,selected.Length,selectionMs,cache.Reused,cache.Rebuilt,cacheHit));
    }
}
