using System.Diagnostics;

namespace Aetherion.Experiments.Rendering;

public sealed record ImpactMetrics(int Removed, int CandidateCells, bool Localized, double MutationMs);
public sealed record ImpactResult(VoxelScene Scene, ImpactMetrics Metrics);

public sealed partial class VoxelScene
{
    // Bounded experimental substrate: no world storage or production terrain algorithm implied.
    // The previously accepted visual fixture is not altered.
    public static VoxelScene DamageFixture()
    {
        var forest=Clearing();
        var occupied=new Dictionary<Cell,int>(forest.cells);
        for(var x=114;x<=150;x++)
        for(var y=114;y<=150;y++)
        for(var z=-8;z<0;z++)
        {
            var tone=(x*13+y*7-z*3)&3;
            var color=(z>=-2 ? 0x806244 : 0x584735)+tone*0x030302;
            occupied[new Cell(x,y,z)]=color;
        }
        return new VoxelScene(forest.Size,occupied,forest.objects);
    }

    public bool ContainsVoxel(Cell cell) => cells.ContainsKey(cell);

    // Fixed, bounded crater for the first measurement. No structural/physical simulation.
    // A new committed fixture is returned; the original snapshot is immutable.
    public ImpactResult ApplyDemoImpact(bool localized)
    {
        var watch=Stopwatch.StartNew();
        var next=new Dictionary<Cell,int>(cells);
        var removed=new HashSet<Cell>();
        for(var dx=-10;dx<=10;dx++)
        for(var dy=-10;dy<=10;dy++)
        for(var z=-6;z<=0;z++)
        {
            if ((dx*dx+dy*dy)/100.0+z*z/36.0>1)
            {
                continue;
            }
            var cell=new Cell(132+dx,132+dy,z);
            if(next.Remove(cell))
            {
                removed.Add(cell);
            }
        }
        if(removed.Count==0)
        {
            return new(this,new(0,0,localized,watch.Elapsed.TotalMilliseconds));
        }

        // Only decorative understory loses its support in this fixed fixture.
        // Tree/actor collision and consequences are explicitly out of scope.
        var remainingObjects=objects.Where(o=>o.Kind<TreeVariantCount || o.Kind==MageKind ||
            !removed.Contains(new Cell(o.X,o.Y,0))).ToArray();
        IEnumerable<Face>? prepared=null;
        var candidates=next.Count;
        if(localized)
        {
            // A removed cell can affect its own faces and the three neighbors whose
            // positive-axis faces were hidden by it. This crosses any chunk boundary.
            var dirty=new HashSet<Cell>();
            foreach(var cell in removed)
            {
                dirty.Add(cell);
                dirty.Add(cell with { X=cell.X-1 });
                dirty.Add(cell with { Y=cell.Y-1 });
                dirty.Add(cell with { Z=cell.Z-1 });
            }
            candidates=dirty.Count;
            prepared=faces.Where(f=>!dirty.Contains(f.Cell))
                .Concat(dirty.SelectMany(cell=>ExtractFaces(next,cell)));
        }
        var result=new VoxelScene(Size,next,remainingObjects,prepared);
        return new(result,new(removed.Count,candidates,localized,watch.Elapsed.TotalMilliseconds));
    }
}
