using System.Diagnostics;

namespace Aetherion.Experiments.Rendering;

public sealed record CullingMetrics(int RegionSize, int TotalRegions, int VisibleRegions, int TotalFaces, int SubmittedFaces, double SelectionMs);
public sealed record CulledGeometry(Geometry Geometry, CullingMetrics Metrics);

public sealed partial class VoxelScene
{
    // Bounded presentation experiment. Retain the exact global reference face order;
    // spatial regions determine selection only, not simulation ownership or draw order.
    public CulledGeometry BuildCulledVisual(Camera camera, float width, float height, int regionSize = 16)
    {
        if (width <= 0 || height <= 0 || regionSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(regionSize));
        }

        var watch = Stopwatch.StartNew();
        (int X,int Y) Region(Cell cell) => ((int)Math.Floor(cell.X/(double)regionSize),
            (int)Math.Floor(cell.Y/(double)regionSize));
        var visible = new HashSet<(int X,int Y)>();
        var groups = faces.GroupBy(face => Region(face.Cell)).ToArray();
        foreach (var group in groups)
        {
            // Include the complete voxel extent, not only the face origin.
            var minX = group.Min(f=>f.Cell.X);
            var maxX = group.Max(f=>f.Cell.X)+1;
            var minY = group.Min(f=>f.Cell.Y);
            var maxY = group.Max(f=>f.Cell.Y)+1;
            var minZ = group.Min(f=>f.Cell.Z);
            var maxZ = group.Max(f=>f.Cell.Z)+1;
            var left = camera.Project(minX,maxY,minZ).X;
            var right = camera.Project(maxX,minY,minZ).X;
            var top = camera.Project(minX,minY,maxZ).Y;
            var bottom = camera.Project(maxX,maxY,minZ).Y;
            // Conservative one-CSS-pixel guard at viewport edges.
            if (right >= -1 && left <= width+1 && bottom >= -1 && top <= height+1)
            {
                visible.Add(group.Key);
            }
        }

        var selected = faces.Where(face=>visible.Contains(Region(face.Cell))).ToArray();
        var selectionMs = watch.Elapsed.TotalMilliseconds;
        var geometry = BuildVisualFaces(camera,selected);
        return new(geometry with { PreparationMs=geometry.PreparationMs+selectionMs },
            new(regionSize,groups.Length,visible.Count,faces.Length,selected.Length,selectionMs));
    }
}
