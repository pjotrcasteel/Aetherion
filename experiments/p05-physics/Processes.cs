namespace Aetherion.Experiments.Physics;

readonly record struct Capability(int Step,int Climb,int Descent);
enum MoveKind { Blocked, Step, Climb, ControlledDescent, Fall }
static class Traversal
{
    // Point-footprint surface proxy, two cells of clearance. No general actor solver.
    public static MoveKind Move(World world,Cell feet,Cell target,Capability profile,bool intentional)
    {
        if(intentional&&Math.Abs(target.X-feet.X)+Math.Abs(target.Y-feet.Y)!=1)return MoveKind.Blocked;
        int top=world.Top(target.X,target.Y);
        if(top<0||world.Solid(new(target.X,target.Y,top+1))||world.Solid(new(target.X,target.Y,top+2)))return MoveKind.Blocked;
        int delta=top+1-feet.Z;
        if(delta<0)
            return intentional&&-delta<=profile.Descent?MoveKind.ControlledDescent:MoveKind.Fall;
        if(delta<=profile.Step)return MoveKind.Step;
        return delta<=profile.Climb?MoveKind.Climb:MoveKind.Blocked;
    }
}

sealed class Fluid(IEnumerable<Cell> water,Func<Cell,bool> solid,int width,int height)
{
    private HashSet<Cell> cells=water.ToHashSet();
    public int Volume=>cells.Count;
    public bool Has(Cell c)=>cells.Contains(c);
    public bool Awake { get; private set; }=true;
    public void NotifyTerrainChanged()=>Awake=true;
    public string Canonical()=>string.Join(';',cells.OrderBy(c=>c.X).ThenBy(c=>c.Y).ThenBy(c=>c.Z));
    // Downward unit-volume transport in a sealed 2D slice; no lateral pressure solver.
    // Stable fluid is inactive until notified; admission budget is number of fluid cells.
    public bool TryTick(int capacity,out int work)
    {
        work=0;
        if(!Awake)return true;
        if(cells.Count>capacity)return false;
        var next=new HashSet<Cell>(cells);
        bool changed=false;
        foreach(var c in cells.OrderBy(c=>c.Z).ThenBy(c=>c.X))
        {
            work++;
            var down=c.Below;
            bool Inside(Cell p)=>p.X>=0&&p.X<width&&p.Z>=0&&p.Z<height&&p.Y==0;
            if(Inside(down)&&!solid(down)&&!cells.Contains(down)&&!next.Contains(down))
            {
                next.Remove(c);next.Add(down);changed=true;
            }
        }
        cells=next;Awake=changed;return true;
    }
}

static class Heat
{
    // Propagation over eligible material through contact; returned batch is a proposed
    // terrain effect, not cross-owner mutation. Finite domain and explicit budget.
    public static bool TryPropagate(Cell start,Func<Cell,bool> eligible,int capacity,out Cell[] batch)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(capacity);
        var seen=new HashSet<Cell>();var queue=new Queue<Cell>();
        if(eligible(start)){seen.Add(start);queue.Enqueue(start);}
        int work=0;
        while(queue.TryDequeue(out var c))
        {
            if(work++==capacity){batch=[];return false;}
            foreach(var n in c.Adjacent())if(eligible(n)&&seen.Add(n))queue.Enqueue(n);
        }
        batch=seen.OrderBy(c=>c.X).ThenBy(c=>c.Y).ThenBy(c=>c.Z).ToArray();return true;
    }
}
