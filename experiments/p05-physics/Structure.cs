namespace Aetherion.Experiments.Physics;

readonly record struct Cell(int X,int Y,int Z)
{
    public override string ToString()=>$"{X},{Y},{Z}";
    public Cell Below=>this with{Z=Z-1};
    public Cell Above=>this with{Z=Z+1};
    public IEnumerable<Cell> Adjacent()
    {
        yield return this with{X=X-1};yield return this with{X=X+1};
        yield return this with{Y=Y-1};yield return this with{Y=Y+1};
        yield return Below;yield return Above;
    }
}
readonly record struct Voxel(int Id,byte Material,bool Anchor);
readonly record struct Impact(int Id,Cell[] Cells,string Source);
readonly record struct ImpactResult(bool Accepted,int Visits,int Removed,int Detached);
sealed class Body(int id,Dictionary<Cell,Voxel> cells)
{
    public int Id { get; }=id;
    public Dictionary<Cell,Voxel> Cells { get; set; }=cells;
    public bool Sleeping { get; set; }
}

sealed class World
{
    // Single experimental host; these are not production engine APIs.
    private readonly Dictionary<Cell,Voxel> terrain=new();
    private readonly List<Body> bodies=new();
    private readonly HashSet<int> destroyed=new();
    private readonly Dictionary<int,HashSet<Cell>> receipts=new();
    private int nextId=1;
    public int InitialCount { get; private set; }
    public int TerrainCount=>terrain.Count;
    public int BodyCount=>bodies.Count;
    public int DestroyedCount=>destroyed.Count;
    public int ActiveBodies=>bodies.Count(b=>!b.Sleeping);
    public IEnumerable<(Cell Cell,Voxel Voxel,bool Body)> Occupancy =>
        terrain.Select(p=>(p.Key,p.Value,false)).Concat(bodies.SelectMany(b=>b.Cells.Select(p=>(p.Key,p.Value,true))));
    public bool Solid(Cell cell)=>terrain.ContainsKey(cell)||bodies.Any(b=>b.Cells.ContainsKey(cell));
    public int Top(int x,int y)=>Occupancy.Where(p=>p.Cell.X==x&&p.Cell.Y==y).Select(p=>p.Cell.Z).DefaultIfEmpty(-1).Max();
    public void Add(Cell cell,byte material=2,bool anchor=false)
    {
        terrain.Add(cell,new(nextId++,material,anchor));InitialCount++;
    }

    public static World Fixture(int distant)
    {
        var world=new World();
        // Two grounded piers carrying a unit-voxel beam over chunk x=16.
        for(int x=4;x<=27;x++){world.Add(new(x,2,0),1,true);world.Add(new(x,2,1),2);}
        for(int z=2;z<=7;z++){world.Add(new(6,2,z),3);world.Add(new(25,2,z),3);}
        for(int x=6;x<=25;x++)world.Add(new(x,2,8),3);
        // Anchored hanging structure, deliberately disconnected from the damage.
        world.Add(new(35,2,12),1,true);world.Add(new(35,2,13),3);
        for(int i=0;i<distant;i++)
        {
            int x=100+i*3;
            world.Add(new(x,2,0),1,true);world.Add(new(x,2,1),2);world.Add(new(x,2,2),3);
        }
        return world;
    }

    public ImpactResult TryImpact(Impact request,bool localized,int budget)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(budget);
        var asked=request.Cells.ToHashSet();
        if(receipts.TryGetValue(request.Id,out var prior))
        {
            if(!prior.SetEquals(asked))throw new InvalidOperationException("Conflicting retry identity.");
            return new(true,0,0,0);
        }
        var removed=asked.Where(p=>terrain.TryGetValue(p,out var v)&&!v.Anchor).ToHashSet();
        if(removed.Count==0)
        {
            receipts.Add(request.Id,asked);
            return new(true,0,0,0);
        }
        // Start from a fully supported terrain candidate. Removing cells can only
        // disconnect components touching removed cells; all other terrain retains support.
        bool Present(Cell p)=>terrain.ContainsKey(p)&&!removed.Contains(p);
        var visited=new HashSet<Cell>();
        var detached=new List<List<Cell>>();
        int visits=0;
        IEnumerable<Cell> starts=localized?removed.SelectMany(c=>c.Adjacent()):terrain.Keys;
        foreach(var start in starts)
        {
            if(!Present(start)||!visited.Add(start))continue;
            var queue=new Queue<Cell>();queue.Enqueue(start);
            var component=new List<Cell>();bool anchored=false;
            while(queue.TryDequeue(out var current))
            {
                if(visits==budget)return new(false,visits,0,0); // no committed mutations
                visits++;component.Add(current);
                anchored|=terrain[current].Anchor;
                foreach(var n in current.Adjacent())
                    if(Present(n)&&visited.Add(n))queue.Enqueue(n);
            }
            if(!anchored)detached.Add(component);
        }
        foreach(var p in removed)
        {
            destroyed.Add(terrain[p].Id);terrain.Remove(p);
        }
        foreach(var component in detached.OrderBy(c=>c.Min(p=>terrain[p].Id)).ToArray())
        {
            var cells=component.ToDictionary(p=>p,p=>terrain[p]);
            foreach(var p in component)terrain.Remove(p);
            bodies.Add(new(cells.Values.Min(v=>v.Id),cells));
        }
        WakeAbove(removed.Concat(detached.SelectMany(c=>c)));
        receipts.Add(request.Id,asked);
        return new(true,visits,removed.Count,detached.Sum(c=>c.Count));
    }

    private void WakeAbove(IEnumerable<Cell> vacated)
    {
        var set=vacated.ToHashSet();
        foreach(var body in bodies.Where(b=>b.Sleeping))
            if(body.Cells.Keys.Any(c=>set.Contains(c.Below)))body.Sleeping=false;
    }

    // One deterministic gravity step per active group, no rotation or deformable dynamics.
    public bool TryTick(int budget,out int work)
    {
        var active=bodies.Where(b=>!b.Sleeping).OrderBy(b=>b.Id).ToArray();
        work=0;
        if(active.Length>budget)return false;
        foreach(var body in active)
        {
            work++;
            bool canDrop=body.Cells.Keys.All(c=>c.Z>0&&
                (body.Cells.ContainsKey(c.Below)||!Solid(c.Below)));
            if(!canDrop){body.Sleeping=true;continue;}
            var before=body.Cells.Keys.ToArray();
            body.Cells=body.Cells.ToDictionary(p=>p.Key.Below,p=>p.Value);
            WakeAbove(before.Where(c=>!body.Cells.ContainsKey(c)));
        }
        return true;
    }

    public bool Conserved()
    {
        var occupied=Occupancy.ToArray();
        return occupied.Select(p=>p.Cell).Distinct().Count()==occupied.Length&&
            occupied.Select(p=>p.Voxel.Id).Concat(destroyed).ToHashSet().SetEquals(Enumerable.Range(1,InitialCount))&&
            occupied.Length+destroyed.Count==InitialCount;
    }
    public string Canonical()
    {
        var terrainState=string.Join(';',terrain.OrderBy(p=>p.Value.Id).Select(p=>$"{p.Value.Id}:{p.Key.X},{p.Key.Y},{p.Key.Z}:{p.Value.Material}:{p.Value.Anchor}"));
        var bodyState=string.Join(';',bodies.OrderBy(b=>b.Id).Select(b=>$"{b.Id}:{b.Sleeping}:"+string.Join(',',b.Cells.OrderBy(p=>p.Value.Id).Select(p=>$"{p.Value.Id}@{p.Key.X}/{p.Key.Y}/{p.Key.Z}/{p.Value.Material}"))));
        return terrainState+"|"+bodyState+"|"+string.Join(',',destroyed.Order());
    }
}
