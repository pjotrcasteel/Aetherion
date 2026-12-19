namespace Aetherion.Experiments.Generation;

readonly record struct Point(int X, int Y);
readonly record struct Node(int Id, Point Position);
readonly record struct Link(int From, int To);
readonly record struct Portal(int Row, int X, int RequiredNode);
sealed record Recipe(int Version, uint Seed, int Width, int Height, Node[] Nodes, Link[] Links,
    int Start, int Goal, int[] Required, Portal[] Portals)
{
    // Game-facing diagnostic recipe, not platform-wide content policy.
    public static Recipe Fixture(uint seed)
    {
        int left = 20 + (int)(Fields.Hash(seed, 0, 0, 11) % 12);
        int right = 65 + (int)(Fields.Hash(seed, 0, 0, 12) % 12);
        int gate = 38 + (int)(Fields.Hash(seed,0,0,13)%21);
        int boss = 36 + (int)(Fields.Hash(seed,0,0,14)%25);
        int end = 30 + (int)(Fields.Hash(seed,0,0,15)%36);
        return new(1, seed, 96, 144,
            [new(0,new(48,8)), new(1,new(left,32)), new(2,new(right,34)), new(3,new(gate,63)),
             new(4,new(gate,64)), new(5,new(boss,101)), new(6,new(boss,103)), new(7,new(boss,104)), new(8,new(end,136))],
            [new(0,1),new(0,2),new(1,3),new(2,3),new(3,4),new(4,5),new(5,6),new(6,7),new(7,8)],
            0,8,[3,5],[new(64,gate,3),new(104,boss,5)]);
    }
}

static class Fields
{
    // Integer-only coordinate hashing and smooth interpolation; distinct stage streams.
    public static uint Hash(uint seed, int x, int y, uint stream)
    {
        uint h = unchecked(seed ^ (uint)x * 0x9E3779B9u ^ (uint)y * 0x85EBCA6Bu ^ stream * 0xC2B2AE35u);
        h = unchecked((h ^ (h >> 16)) * 0x7FEB352Du);
        h = unchecked((h ^ (h >> 15)) * 0x846CA68Bu);
        return h ^ (h >> 16);
    }

    private static int Smooth(int n, int scale) => n * n * (3 * scale - 2 * n) * 1024 / (scale * scale * scale);
    private static int Lerp(int a, int b, int t) => (a * (1024 - t) + b * t) / 1024;
    public static int Noise(uint seed, int x, int y, int scale, uint stream)
    {
        // Fixture coordinates are nonnegative; all samples use absolute world coordinates.
        int gx = x / scale, gy = y / scale;
        int tx = Smooth(x % scale, scale), ty = Smooth(y % scale, scale);
        int At(int dx, int dy) => (int)(Hash(seed, gx + dx, gy + dy, stream) % 101);
        return Lerp(Lerp(At(0,0), At(1,0), tx), Lerp(At(0,1), At(1,1), tx), ty);
    }
}

sealed class Plan
{
    public const int Depth = 40;
    private readonly Recipe recipe;
    private readonly byte[] roadDistance;
    private readonly int[] tops;
    private readonly byte[] surfaces;
    private readonly bool[] caverns;
    private readonly bool[] deposits;
    public IReadOnlyList<Point[]> Paths { get; }
    public int Width => recipe.Width;
    public int Height => recipe.Height;
    public int Index(Point p) => p.Y * Width + p.X;
    public bool Inside(Point p) => p.X >= 0 && p.X < Width && p.Y >= 0 && p.Y < Height;
    public int TargetTop(Point p) => 8 + p.Y / 12;
    public bool Road(Point p) => roadDistance[Index(p)] <= 1;
    public int Influence(Point p) => p.Y * 100 / (Height - 1);

    public Plan(Recipe recipe, bool shaped, bool reversePlanning=false)
    {
        if (recipe.Version != 1 || recipe.Width != 96 || recipe.Height != 144)
            throw new ArgumentException("Unsupported diagnostic recipe version or size.");
        this.recipe = recipe;
        var nodes = recipe.Nodes.ToDictionary(n => n.Id, n => n.Position);
        if (nodes.Values.Any(p => !Inside(p))) throw new ArgumentException("Node outside world.");
        Paths = recipe.Links.Select(l => Trace(nodes[l.From], nodes[l.To],recipe.Seed,(uint)(100+l.From*31+l.To))).ToArray();
        roadDistance = new byte[Width * Height];
        Array.Fill(roadDistance, byte.MaxValue);
        IEnumerable<Point[]> orderedPaths=reversePlanning?Paths.Reverse():Paths;
        foreach (var p in orderedPaths.SelectMany(p => p))
            for (int dy = -5; dy <= 5; dy++)
            for (int dx = -5; dx <= 5; dx++)
            {
                var q = new Point(p.X + dx,p.Y + dy);
                if (Inside(q))
                    roadDistance[Index(q)] = Math.Min(roadDistance[Index(q)], (byte)(Math.Abs(dx)+Math.Abs(dy)));
            }
        tops = new int[roadDistance.Length];
        surfaces = new byte[roadDistance.Length];
        caverns = new bool[roadDistance.Length];
        deposits = new bool[roadDistance.Length];
        for(int ordinal=0;ordinal<Width*Height;ordinal++)
        {
            int i=reversePlanning?Width*Height-1-ordinal:ordinal;
            int x=i%Width,y=i/Width;
            var p = new Point(x,y);
            int influence = Influence(p);
            int macro = Fields.Noise(recipe.Seed,x,y,32,1);
            int meso = Fields.Noise(recipe.Seed,x,y,12,2);
            int micro = Fields.Noise(recipe.Seed,x,y,4,3);
            int moisture = Fields.Noise(recipe.Seed,x,y,24,4);
            int relief = 5 + macro/9 + meso/15 + micro/35;
            if (shaped)
            {
                // Authored geographic intent: gradual rise and a coherent off-route ridge.
                int ridge = Math.Max(0, 18 - Math.Abs(x - (18 + macro/3)));
                relief += influence/10 + ridge/3 - 4;
            }
            int blend = Math.Clamp(roadDistance[i]-1,0,4);
            tops[i] = shaped ? (TargetTop(p)*(4-blend) + relief*blend)/4 : relief;
            // Continuous influence and coherent environmental/material fields.
            int band=Math.Clamp((influence+(50-moisture)/3)/7,0,15);
            surfaces[i] = shaped && Road(p) ? (byte)4 : (byte)(16+band*2+(moisture>48?1:0));
            caverns[i] = shaped && roadDistance[i]>5 && Fields.Noise(recipe.Seed,x,y,10,5)>72;
            deposits[i] = Fields.Noise(recipe.Seed,x,y,8,6)>76;
        }
    }

    private static Point[] Trace(Point a, Point b,uint seed,uint stream)
    {
        if (b.Y <= a.Y) throw new ArgumentException("Recipe edges must advance.");
        var points = new List<Point> { a };
        int x=a.X,span=b.Y-a.Y;
        int bend=span>=8?(int)(Fields.Hash(seed,a.X,a.Y,stream)%19)-9:0;
        int wiggle=span>=8?(int)(Fields.Hash(seed,b.X,b.Y,stream+101)%15)-7:0;
        for (int y=a.Y+1;y<=b.Y;y++)
        {
            points.Add(new(x,y));
            int n=y-a.Y;
            int target=a.X+(b.X-a.X)*n/span + bend*4*n*(span-n)/(span*span) +
                wiggle*8*n*(span-n)*(2*n-span)/(span*span*span);
            while(x!=target)
            {
                x+=Math.Sign(target-x);
                points.Add(new(x,y));
            }
        }
        return points.ToArray();
    }

    public byte At(Point p,int z)
    {
        int i=Index(p),top=tops[i];
        if(z<0 || z>top) return 0;
        if(caverns[i] && z>=3 && z<=5 && z<top-2) return 0;
        if(z==top) return surfaces[i];
        return z<top-3 && deposits[i] ? (byte)6 : (byte)5;
    }
}

sealed class Volume(int width,int height)
{
    public int Width { get; }=width;
    public int Height { get; }=height;
    private readonly byte[] data=new byte[width*height*Plan.Depth];
    public ReadOnlySpan<byte> Bytes=>data;
    public byte At(Point p,int z)=>data[(p.Y*Width+p.X)*Plan.Depth+z];
    public void Set(Point p,int z,byte material)=>data[(p.Y*Width+p.X)*Plan.Depth+z]=material;
    public int Top(Point p)
    {
        for(int z=Plan.Depth-1;z>=0;z--) if(At(p,z)!=0) return z;
        return -1;
    }
    public static Volume Direct(Plan plan)
    {
        var result=new Volume(plan.Width,plan.Height);
        for(int y=0;y<plan.Height;y++)
        for(int x=0;x<plan.Width;x++)
        for(int z=0;z<Plan.Depth;z++) result.Set(new(x,y),z,plan.At(new(x,y),z));
        return result;
    }
    public void Block(Point p)
    {
        for(int z=0;z<Plan.Depth;z++) Set(p,z,5);
    }
    public void Restore(Plan plan,Point p)
    {
        for(int z=0;z<Plan.Depth;z++) Set(p,z,plan.At(p,z));
    }
}

static class ChunkRealization
{
    public const int Edge=16;
    public static byte[] Load(Plan plan,int cx,int cy)
    {
        var result=new byte[Edge*Edge*Plan.Depth];
        for(int y=0;y<Edge;y++)
        for(int x=0;x<Edge;x++)
        for(int z=0;z<Plan.Depth;z++)
            result[(y*Edge+x)*Plan.Depth+z]=plan.At(new(cx*Edge+x,cy*Edge+y),z);
        return result;
    }
    public static Volume Assemble(Plan plan,bool reverse)
    {
        var volume=new Volume(plan.Width,plan.Height);
        int cols=plan.Width/Edge,rows=plan.Height/Edge;
        for(int i=0;i<cols*rows;i++)
        {
            int id=reverse?cols*rows-1-i:i,cx=id%cols,cy=id/cols;
            byte[] chunk=Load(plan,cx,cy);
            for(int y=0;y<Edge;y++)
            for(int x=0;x<Edge;x++)
            for(int z=0;z<Plan.Depth;z++)
                volume.Set(new(cx*Edge+x,cy*Edge+y),z,chunk[(y*Edge+x)*Plan.Depth+z]);
        }
        return volume;
    }
}

static class Validation
{
    public static bool Graph(Recipe recipe)
    {
        var ids=recipe.Nodes.Select(n=>n.Id).ToHashSet();
        if(ids.Count!=recipe.Nodes.Length || !ids.Contains(recipe.Start) || !ids.Contains(recipe.Goal) ||
            recipe.Required.Any(id=>!ids.Contains(id)) || recipe.Links.Any(l=>!ids.Contains(l.From)||!ids.Contains(l.To))) return false;
        var positions=recipe.Nodes.ToDictionary(n=>n.Id,n=>n.Position);
        if(recipe.Links.Any(l=>positions[l.To].Y<=positions[l.From].Y)) return false;
        HashSet<int> Reach(int start,int? forbidden)
        {
            var visited=new HashSet<int>();
            var queue=new Queue<int>();
            if(start!=forbidden){visited.Add(start);queue.Enqueue(start);}
            while(queue.TryDequeue(out int id))
                foreach(var e in recipe.Links.Where(l=>l.From==id))
                    if(e.To!=forbidden&&visited.Add(e.To))queue.Enqueue(e.To);
            return visited;
        }
        var reachable=Reach(recipe.Start,null);
        return reachable.SetEquals(ids) && ids.All(id=>Reach(id,null).Contains(recipe.Goal)) &&
            recipe.Required.All(id=>!Reach(recipe.Start,id).Contains(recipe.Goal));
    }

    public static bool PortalEdges(Recipe recipe,Plan plan)
    {
        var ids=recipe.Nodes.Select(n=>n.Id).ToHashSet();
        if(recipe.Portals.Any(p=>!ids.Contains(p.RequiredNode)||!recipe.Required.Contains(p.RequiredNode)))return false;
        bool CanReachWithout(int target,int forbidden)
        {
            var seen=new HashSet<int>();
            var queue=new Queue<int>();
            if(recipe.Start!=forbidden){seen.Add(recipe.Start);queue.Enqueue(recipe.Start);}
            while(queue.TryDequeue(out int id))
                foreach(var e in recipe.Links.Where(l=>l.From==id))
                    if(e.To!=forbidden&&seen.Add(e.To))queue.Enqueue(e.To);
            return seen.Contains(target);
        }
        var crossed=new HashSet<Portal>();
        for(int i=0;i<recipe.Links.Length;i++)
        foreach(var pair in plan.Paths[i].Zip(plan.Paths[i].Skip(1)))
        foreach(var portal in recipe.Portals)
        {
            var (a,b)=pair;
            if((a.Y<portal.Row)==(b.Y<portal.Row))continue;
            if(a.Y>=portal.Row||a.X!=portal.X||b.X!=portal.X||CanReachWithout(recipe.Links[i].From,portal.RequiredNode))return false;
            crossed.Add(portal);
        }
        return crossed.SetEquals(recipe.Portals);
    }

    private static bool Step(Volume volume,Point a,Point b)
    {
        int topA=volume.Top(a),topB=volume.Top(b);
        return Math.Abs(a.X-b.X)+Math.Abs(a.Y-b.Y)==1 && topA>=0 && topB>=0 &&
            topA<Plan.Depth-2 && topB<Plan.Depth-2 && Math.Abs(topA-topB)<=1;
    }

    public static bool Edges(Plan plan,Volume volume) =>
        plan.Paths.All(path=>path.Zip(path.Skip(1)).All(pair=>Step(volume,pair.First,pair.Second)));

    // Diagnostic point actor, one-voxel step, two-voxel vertical clearance.
    // Portal rules are recipe policy, not physical terrain or a gameplay gate implementation.
    public static bool Reach(Recipe recipe,Plan plan,Volume volume,int? forbidNode,out int visitedCount)
    {
        var nodes=recipe.Nodes.ToDictionary(n=>n.Id,n=>n.Position);
        var required=recipe.Required.Select((id,i)=>(id,i)).ToDictionary(x=>x.id,x=>1<<x.i);
        int Mark(Point p,int flags)
        {
            foreach(var pair in required) if(nodes[pair.Key]==p)flags|=pair.Value;
            return flags;
        }
        var start=nodes[recipe.Start];
        var initial=(start,Mark(start,0));
        var seen=new HashSet<(Point,int)>{initial};
        var queue=new Queue<(Point,int)>();queue.Enqueue(initial);
        Point[] directions=[new(1,0),new(-1,0),new(0,1),new(0,-1)];
        bool found=false;
        while(queue.TryDequeue(out var state))
        {
            if(state.Item1==nodes[recipe.Goal])found=true;
            foreach(var d in directions)
            {
                var a=state.Item1;
                var b=new Point(a.X+d.X,a.Y+d.Y);
                if(!plan.Inside(b)||(forbidNode is int id && nodes[id]==b)||!Step(volume,a,b))continue;
                bool allowed=true;
                foreach(var portal in recipe.Portals)
                    if((a.Y<portal.Row)!=(b.Y<portal.Row))
                        allowed &= a.Y<portal.Row && a.X==portal.X && b.X==portal.X &&
                            (state.Item2&required[portal.RequiredNode])!=0;
                if(!allowed)continue;
                var next=(b,Mark(b,state.Item2));
                if(seen.Add(next))queue.Enqueue(next);
            }
        }
        visitedCount=seen.Count;
        return found;
    }

    // Only initial candidate repair. Preflight bounded work, never mutate an accepted world.
    public static bool Repair(Plan plan,Volume volume,int budget,out int repaired)
    {
        var dirty=plan.Paths.SelectMany(path=>path).Distinct().Where(p=>
            Enumerable.Range(0,Plan.Depth).Any(z=>volume.At(p,z)!=plan.At(p,z))).ToArray();
        repaired=0;
        if(dirty.Length>budget)return false;
        foreach(var p in dirty){volume.Restore(plan,p);repaired++;}
        return Edges(plan,volume);
    }
}
