using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Aetherion.Experiments.Generation;

string evidence=args.Length==1?args[0]:"evidence";
Directory.CreateDirectory(evidence);
int checks=0;
void Check(bool ok,string description)
{
    if(!ok)throw new InvalidOperationException(description);
    checks++;
    Console.WriteLine("PASS "+description);
}
string Digest(Volume volume)=>Convert.ToHexString(SHA256.HashData(volume.Bytes));
(Stage,T) Timed<T>(Func<T> work)
{
    long before=GC.GetAllocatedBytesForCurrentThread(),start=Stopwatch.GetTimestamp();
    T value=work();
    return (new(Stopwatch.GetElapsedTime(start).TotalMilliseconds,GC.GetAllocatedBytesForCurrentThread()-before),value);
}

var samples=new List<Sample>();
var summaries=new List<SeedResult>();
var shapeSamples=new List<ShapeSample>();
uint[] seeds=[17,31,42,99,1234,2026,7331,104729];
foreach(uint seed in seeds)
{
    var recipe=Recipe.Fixture(seed);
    Check(Validation.Graph(recipe),$"{seed}: all authored logical choices reach goal through required nodes");
    var bypass=recipe with{Links=[..recipe.Links,new(recipe.Start,recipe.Goal)]};
    Check(!Validation.Graph(bypass),$"{seed}: logical bypass rejected");
    var deadEnd=recipe with{Links=recipe.Links.Where(l=>l.From!=2).ToArray()};
    Check(!Validation.Graph(deadEnd),$"{seed}: dead-end branch rejected");
    var plan=new Plan(recipe,true);
    Check(Validation.PortalEdges(recipe,plan),$"{seed}: every authored portal edge obeys prerequisite and coordinates");
    var wrongPortal=recipe with{Portals=[recipe.Portals[0] with{X=recipe.Portals[0].X+1},recipe.Portals[1]]};
    var wrongPrerequisite=recipe with{Portals=[recipe.Portals[0] with{RequiredNode=5},recipe.Portals[1]]};
    Check(!Validation.PortalEdges(wrongPortal,plan)&&!Validation.PortalEdges(wrongPrerequisite,plan),$"{seed}: malformed portal coordinates and prerequisite rejected");
    var direct=Volume.Direct(plan);
    string digest=Digest(direct);
    Check(Validation.Edges(plan,direct),$"{seed}: every realized authored route traversable");
    Check(Validation.Reach(recipe,plan,direct,null,out int states),$"{seed}: voxel point-actor reaches goal");
    foreach(int id in recipe.Required)
        Check(!Validation.Reach(recipe,plan,direct,id,out _),$"{seed}: physical route cannot bypass required node {id}");
    Check(Volume.Direct(new Plan(recipe,true)).Bytes.SequenceEqual(direct.Bytes),$"{seed}: versioned seed replay exact");
    Check(Volume.Direct(new Plan(recipe,true,true)).Bytes.SequenceEqual(direct.Bytes),$"{seed}: reversed route-mask accumulation and field planning order exact");
    Check(ChunkRealization.Assemble(plan,false).Bytes.SequenceEqual(direct.Bytes)&&
          ChunkRealization.Assemble(plan,true).Bytes.SequenceEqual(direct.Bytes),$"{seed}: forward/reverse chunk order exact");
    byte[] first=ChunkRealization.Load(plan,2,3);
    _=ChunkRealization.Load(plan,3,3);
    _=ChunkRealization.Load(plan,2,4);
    Check(first.AsSpan().SequenceEqual(ChunkRealization.Load(plan,2,3)),$"{seed}: initial chunk reload unchanged");
    // All cells on edges against direct world, including four-chunk corners.
    bool seams=true;
    for(int cy=0;cy<plan.Height/ChunkRealization.Edge;cy++)
    for(int cx=0;cx<plan.Width/ChunkRealization.Edge;cx++)
    {
        var chunk=ChunkRealization.Load(plan,cx,cy);
        for(int y=0;y<ChunkRealization.Edge;y++)
        for(int x=0;x<ChunkRealization.Edge;x++)
        {
            if(x!=0&&y!=0&&x!=ChunkRealization.Edge-1&&y!=ChunkRealization.Edge-1)continue;
            for(int z=0;z<Plan.Depth;z++)
                seams &= chunk[(y*ChunkRealization.Edge+x)*Plan.Depth+z]==direct.At(new(cx*ChunkRealization.Edge+x,cy*ChunkRealization.Edge+y),z);
        }
    }
    Check(seams,$"{seed}: chunk seam and corner material occupancy exact");
    int cavities=0,roughness=0,solid=0,ore=0;
    for(int y=0;y<plan.Height;y++)
    for(int x=0;x<plan.Width;x++)
    {
        var p=new Point(x,y);int top=direct.Top(p);
        if(x>0)roughness+=Math.Abs(top-direct.Top(new(x-1,y)));
        if(y>0)roughness+=Math.Abs(top-direct.Top(new(x,y-1)));
        for(int z=0;z<=top;z++)
        {
            byte value=direct.At(p,z);
            if(value==0)cavities++;
            else solid++;
            if(value==6)ore++;
        }
    }
    Check(cavities>0 && ore>0,$"{seed}: volumetric voids and clustered subsurface deposits exist");
    var affected=plan.Paths[0].Skip(4).Take(3).Distinct().ToArray();
    foreach(var p in affected)direct.Block(p);
    string broken=Digest(direct);
    Check(!Validation.Edges(plan,direct),$"{seed}: blocked realized route rejected");
    Check(!Validation.Repair(plan,direct,2,out int failed)&&failed==0&&Digest(direct)==broken,
        $"{seed}: insufficient repair budget rejects without partial changes");
    Check(Validation.Repair(plan,direct,3,out int repaired)&&repaired==3&&Digest(direct)==digest&&
          Validation.Reach(recipe,plan,direct,null,out _),$"{seed}: bounded deterministic repair restores exact candidate");
    var baseline=Volume.Direct(new Plan(recipe,false));
    summaries.Add(new(seed,digest,solid,cavities,ore,roughness,states,Validation.Edges(new Plan(recipe,false),baseline)));
    if(seed is 17 or 42 or 2026)
    {
        Preview.Write(Path.Combine(evidence,$"world-{seed}.png"),recipe,direct);
        Preview.WriteIso(Path.Combine(evidence,$"world-{seed}-iso.png"),direct);
    }
    for(int trial=-1;trial<3;trial++)
    {
        bool[] shapes=trial%2==0?[false,true]:[true,false];
        foreach(bool shaped in shapes)
        {
            var (planning,planned)=Timed(()=>new Plan(recipe,shaped));
            var (realization,realized)=Timed(()=>Volume.Direct(planned));
            int rough=0;
            for(int y=0;y<planned.Height;y++)
            for(int x=0;x<planned.Width;x++)
            {
                int top=realized.Top(new(x,y));
                if(x>0)rough+=Math.Abs(top-realized.Top(new(x-1,y)));
                if(y>0)rough+=Math.Abs(top-realized.Top(new(x,y-1)));
            }
            bool routes=Validation.Edges(planned,realized);
            if(shaped)Check(routes&&Digest(realized)==digest,$"{seed}: shaped comparison {trial} exact and reachable");
            if(trial>=0)shapeSamples.Add(new(seed,shaped,trial,planning,realization,rough,routes,Digest(realized)));
        }
    }
    // Compare identical versions/seeds via direct versus chunk realization. Planning is included.
    for(int trial=-2;trial<5;trial++)
    {
        string[] modes=trial%2==0?["direct","chunk"]:["chunk","direct"];
        foreach(string mode in modes)
        {
            var (planning,p)=Timed(()=>new Plan(recipe,true));
            var (realization,v)=Timed(()=>mode=="direct"?Volume.Direct(p):ChunkRealization.Assemble(p,trial%2!=0));
            Check(Digest(v)==digest,$"{seed}: {mode} {trial} exact paired outcome");
            if(trial>=0)samples.Add(new(seed,mode,trial,planning,realization,v.Bytes.Length,digest));
        }
    }
}
Check(summaries.Select(s=>s.Digest).Distinct().Count()==seeds.Length,"all seed worlds distinct");
Check(samples.Count==80,"80 measured paired samples");
Check(shapeSamples.Count==48,"48 shaped/unshaped comparison samples");
var json=JsonSerializer.Serialize(new{Checks=checks,Runtime=Environment.Version.ToString(),Seeds=summaries,Samples=samples,ShapeSamples=shapeSamples},
    new JsonSerializerOptions{WriteIndented=true});
File.WriteAllText(Path.Combine(evidence,"samples.json"),json);
Console.WriteLine(json);
Console.WriteLine("PASS ALL");
readonly record struct Stage(double Milliseconds,long AllocatedBytes);
readonly record struct Sample(uint Seed,string Mode,int Trial,Stage Planning,Stage Realization,int Bytes,string Digest);
readonly record struct SeedResult(uint Seed,string Digest,int Solid,int Cavities,int Ore,int Roughness,int ReachStates,bool UnshapedRoutesPass);

readonly record struct ShapeSample(uint Seed,bool Shaped,int Trial,Stage Planning,Stage Realization,int Roughness,bool RoutesPass,string Digest);
