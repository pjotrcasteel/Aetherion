using System.Diagnostics;

namespace Aetherion.Experiments.Rendering;

public sealed record ImpactMetrics(int Removed, int CandidateCells, bool Localized, double MutationMs, int StoneRemoved, int GroundRemoved);
public sealed record ImpactResult(VoxelScene Scene, ImpactMetrics Metrics);

public sealed partial class VoxelScene
{
    // Bounded experimental substrate: no world storage or production terrain algorithm implied.
    // The previously accepted visual fixture is not altered.
    public static VoxelScene DamageFixture()
    {
        // Deliberately retain the historical impact target to keep the benchmark comparable.
        // The ordinary Clearing() fixture uses its protected, unobstructed trail layout.
        var forest=BuildClearing(true);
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

    public int ElevatedVoxelCount => cells.Keys.Count(cell=>cell.Z>0);

    public Camera ImpactCamera(float width,float height)
    {
        var scale=Math.Max(.1f,Math.Min(width/58,height/72));
        return new(width*.5f-5*scale,height*.52f-132.5f*scale,scale,3*Size+96);
    }

    // Fixed, bounded crater for the first measurement. No structural/physical simulation.
    // A new committed fixture is returned; the original snapshot is immutable.
    public ImpactResult ApplyDemoImpact(bool localized) => ApplyImpactAt(135,130,localized);

    // Explicit deterministic impact centers for overlap and boundary diagnostics.
    public ImpactResult ApplyImpactAt(int centerX,int centerY,bool localized)
    {
        if(centerX<12 || centerY<12 || centerX>=Size-12 || centerY>=Size-12)
        {
            throw new ArgumentOutOfRangeException(nameof(centerX));
        }
        var watch=Stopwatch.StartNew();
        var next=new Dictionary<Cell,int>(cells);
        var removed=new HashSet<Cell>();
        // One continuous volume spans both layered soil and the adjacent volumetric rock.
        // This fixed diagnostic volume does not yet model material-dependent resistance.
        for(var dx=-12;dx<=12;dx++)
        for(var dy=-12;dy<=12;dy++)
        for(var z=-6;z<=10;z++)
        {
            var verticalRadius=z<0 ? 6.0 : 10.0;
            if ((dx*dx+dy*dy)/144.0+z*z/(verticalRadius*verticalRadius)>1)
            {
                continue;
            }
            var cell=new Cell(centerX+dx,centerY+dy,z);
            if(next.Remove(cell))
            {
                removed.Add(cell);
            }
        }
        if(removed.Count==0)
        {
            return new(this,new(0,0,localized,watch.Elapsed.TotalMilliseconds,0,0));
        }

        // Only decorative understory loses its support in this fixed fixture.
        // Tree/actor collision and consequences are explicitly out of scope.
        var remainingObjects=objects.Where(o=>o.Kind<TreeVariantCount || o.Kind==MageKind ||
            !removed.Contains(new Cell(o.X,o.Y,0))).ToArray();
        IEnumerable<Face>? prepared=null;
        RegionCache? preparedRegions=null;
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
            var updated=dirty.SelectMany(cell=>ExtractFaces(next,cell)).ToArray();
            prepared=faces.Where(f=>!dirty.Contains(f.Cell)).Concat(updated);
            preparedRegions=UpdateRegionCache(dirty,updated);
        }
        var result=new VoxelScene(Size,next,remainingObjects,prepared,preparedRegions);
        var stoneRemoved=removed.Count(cell=>cell.Z>0);
        return new(result,new(removed.Count,candidates,localized,watch.Elapsed.TotalMilliseconds,stoneRemoved,removed.Count-stoneRemoved));
    }
}
