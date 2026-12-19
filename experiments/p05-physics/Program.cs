using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Aetherion.Experiments.Physics;

string evidence=args.Length==1?args[0]:"evidence";
Directory.CreateDirectory(evidence);
int checks=0;
void Check(bool ok,string name)
{
    if(!ok)throw new InvalidOperationException(name);
    checks++;Console.WriteLine("PASS "+name);
}
string Hash(World world)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(world.Canonical())));
(Stage,T) Timed<T>(Func<T> work)
{
    long before=GC.GetAllocatedBytesForCurrentThread(),start=Stopwatch.GetTimestamp();
    T value=work();
    return(new(Stopwatch.GetElapsedTime(start).TotalMilliseconds,GC.GetAllocatedBytesForCurrentThread()-before),value);
}
var samples=new List<Sample>();

Impact left=new(1,[new(6,2,2)],"spell");
Impact right=new(2,[new(25,2,2)],"environment");
Impact platform=new(3,[new(6,2,1),new(25,2,1)],"impact");
foreach(bool localized in new[]{false,true})
{
    var world=World.Fixture(3);
    string initial=Hash(world);
    if(localized)Preview.Write(Path.Combine(evidence,"structure-before.png"),world);
    var deferred=world.TryImpact(left,localized,1);
    Check(!deferred.Accepted&&Hash(world)==initial&&world.Conserved(),"insufficient support budget defers without commit");
    var a=world.TryImpact(left,localized,int.MaxValue);
    Check(a.Accepted&&a.Removed==1&&a.Detached==0&&world.BodyCount==0&&world.Conserved(),"one support removed, alternate support retains bridge");
    string afterFirst=Hash(world);
    Check(world.TryImpact(left with{Source="creature"},localized,int.MaxValue).Removed==0&&Hash(world)==afterFirst,"duplicate identity no duplicate destruction");
    bool conflicting=false;
    try{world.TryImpact(left with{Cells=[new(7,2,8)]},localized,int.MaxValue);}
    catch(InvalidOperationException){conflicting=true;}
    Check(conflicting&&Hash(world)==afterFirst,"conflicting receipt rejected");
    var b=world.TryImpact(right,localized,int.MaxValue);
    Check(b.Accepted&&b.Detached==30&&world.BodyCount==1&&world.Conserved(),"cross-chunk bridge detaches as one group");
    Check(world.Solid(new(16,2,8))&&world.Solid(new(35,2,13)),"detached occupancy preserved and remote anchor retained");
    if(localized)Preview.Write(Path.Combine(evidence,"structure-detached.png"),world);
    string detached=Hash(world);
    Check(!world.TryTick(0,out _)&&Hash(world)==detached,"body movement budget defers atomically");
    Check(world.TryTick(1,out int work)&&work==1&&!world.Solid(new(16,2,8))&&world.Solid(new(16,2,7)),"body falls one unit; collision moves with it");
    Check(world.TryTick(1,out _)&&world.ActiveBodies==0&&world.Conserved(),"group sleeps on platform");
    if(localized)Preview.Write(Path.Combine(evidence,"structure-settled.png"),world);
    Check(world.TryTick(0,out int idle)&&idle==0,"stable body incurs no motion work");
    world.TryImpact(platform,localized,int.MaxValue);
    Check(world.ActiveBodies==1&&world.Conserved(),"loss of settled support wakes body");
    Check(world.TryTick(1,out _)&&world.TryTick(1,out _)&&world.ActiveBodies==0&&world.Solid(new(16,2,6))&&world.Conserved(),"wake and settle preserves identity and collision");
    Check(world.TryImpact(new(4,[new(35,2,12)],"impact"),localized,int.MaxValue).Removed==0,"explicit anchor protected");
}

foreach(int distant in new[]{0,512,4096})
{
    // Untimed exact trace comparison, including overlap, deferred work, wake and collision.
    var reference=World.Fixture(distant);var candidate=World.Fixture(distant);
    void Same(string stage)=>Check(reference.Canonical()==candidate.Canonical()&&reference.Conserved()&&candidate.Conserved(),$"trace {distant}: {stage}");
    void Apply(Impact impact,int capacity)
    {
        var a=reference.TryImpact(impact,false,capacity);var b=candidate.TryImpact(impact,true,capacity);
        Check(a.Accepted==b.Accepted&&a.Removed==b.Removed&&a.Detached==b.Detached,$"trace {distant}: same receipt effect {impact.Id}");
        Same($"impact {impact.Id}");
    }
    Apply(left,1);Apply(left,int.MaxValue);
    Apply(new(50,[new(6,2,2),new(35,2,12)],"distinct overlap"),int.MaxValue);
    Apply(right with{Cells=[..right.Cells,..left.Cells]},int.MaxValue);
    Check(reference.BodyCount==1&&candidate.BodyCount==1&&candidate.DestroyedCount==2,"distinct overlapping impact preserves new effect only");
    void Drain()
    {
        int step=0;
        while(reference.ActiveBodies>0||candidate.ActiveBodies>0)
        {
            Check(step++<16,"trace settles within fixture bound");
            Check(reference.TryTick(1,out int a)&&candidate.TryTick(1,out int b)&&a==b,"equal gravity work");
            Same($"gravity {step}");
        }
    }
    Check(!reference.TryTick(0,out _)&&!candidate.TryTick(0,out _),"both refuse zero motion budget");Same("motion deferral");
    Drain();Apply(platform,int.MaxValue);Drain();
    Check(reference.TryTick(0,out int zeroA)&&candidate.TryTick(0,out int zeroB)&&zeroA==0&&zeroB==0,"both stable inactive");Same("sleep");
    string? baseline=null;
    for(int trial=-2;trial<5;trial++)
    {
        bool[] modes=trial%2==0?[false,true]:[true,false];
        foreach(bool local in modes)
        {
            var w=World.Fixture(distant);
            var (timing,results)=Timed(()=>new[]{w.TryImpact(left,local,int.MaxValue),w.TryImpact(right,local,int.MaxValue)});
            var (motion,ticks)=Timed(()=>
            {
                int count=0;
                while(w.ActiveBodies>0&&count<16){w.TryTick(1,out _);count++;}
                return count;
            });
            string digest=Hash(w);
            baseline??=digest;
            Check(w.ActiveBodies==0&&w.Conserved()&&results.All(x=>x.Accepted)&&digest==baseline,$"reference/local identical outcome scale {distant}/{trial}/{local}");
            if(trial>=0)samples.Add(new(distant,local,trial,results.Sum(x=>x.Visits),timing,motion,ticks,digest));
        }
    }
}

// Damaged traversal fixture: top heights 1, 5, 6, 1. Point actor begins on exact voxel support.
var terrain=new World();
for(int x=0;x<4;x++)terrain.Add(new(x,0,0),1,true);
for(int x=0;x<4;x++)
for(int z=1;z<=new[]{1,5,6,1}[x];z++)terrain.Add(new(x,0,z),2);
var capable=new Capability(1,5,5);
var limited=new Capability(1,2,2);
Check(Traversal.CanStand(terrain,new(0,0,2))&&!Traversal.CanStand(terrain,new(1,0,2)),"explicit occupancy rejects blocked feet/headroom");
Check(Traversal.Move(terrain,new(0,0,2),new(1,0,0),capable,true)==MoveKind.Climb,"capable climbs deep crater wall");
Check(Traversal.Move(terrain,new(0,0,2),new(1,0,0),limited,true)==MoveKind.Blocked,"limited actor cannot climb same wall");
Check(Traversal.Move(terrain,new(1,0,6),new(2,0,0),capable,true)==MoveKind.Step,"minor elevation is a step");
Check(Traversal.Move(terrain,new(2,0,7),new(3,0,0),capable,true)==MoveKind.ControlledDescent,"eligible voluntary descent distinguished");
Check(Traversal.Move(terrain,new(2,0,7),new(3,0,0),capable,false)==MoveKind.Fall,"uncontrolled fall distinguished");
terrain.TryImpact(new(10,[new(2,0,4),new(2,0,5),new(2,0,6)],"support loss"),true,int.MaxValue);
Check(Traversal.Move(terrain,new(2,0,7),new(2,0,0),capable,false)==MoveKind.Fall,"removed support triggers fall probe");

// Fluid owns separate volume; terrain query is the fixture's coordination seam.
// An explicitly anchored ledge holds a removable plug at the vertical chunk edge.
var tank=new World();
tank.Add(new(15,0,16),1,true);tank.Add(new(16,0,16),2);
var fluid=new Fluid([new(15,0,17),new(16,0,17)],tank.Solid,32,32);
Check(fluid.TryTick(2,out _)&&!fluid.Awake&&fluid.Volume==2,"fluid stable on barrier");
tank.TryImpact(new(20,[new(16,0,16)],"breach"),true,int.MaxValue);
fluid.NotifyTerrainChanged();
string previous=fluid.Canonical();
Check(!fluid.TryTick(1,out _)&&fluid.Canonical()==previous,"fluid work defers without losing volume");
Check(fluid.TryTick(2,out _)&&fluid.Has(new(16,0,16))&&fluid.Volume==2,"barrier breach activates cross-z-chunk flow");
for(int i=0;i<32&&fluid.Awake;i++)fluid.TryTick(2,out _);
Check(!fluid.Awake&&fluid.Has(new(16,0,0))&&fluid.Volume==2&&fluid.TryTick(0,out int fluidIdle)&&fluidIdle==0,"fluid settles and remains inactive without volume loss");

// Independent diagonal-down candidate: conflict-free downhill flow crosses x=16.
var slope=new HashSet<Cell>{new(14,0,1),new(14,0,2),new(15,0,1)};
var downhill=new Fluid([new(15,0,2)],slope.Contains,32,8,true);
Check(downhill.TryTick(1,out _)&&downhill.Has(new(16,0,1))&&downhill.Volume==1,"downhill flow crosses horizontal chunk seam without penetrating barrier");
Check(downhill.TryTick(1,out _)&&downhill.Has(new(16,0,0))&&downhill.Volume==1,"downhill flow conserves volume and continues gravity");
// Material eligibility, bounded propagation, then explicit support change request.
var heated=new World();
heated.Add(new(15,0,0),1,true);heated.Add(new(16,0,0),1,true);
heated.Add(new(15,0,1),4);heated.Add(new(16,0,1),4);
heated.Add(new(15,0,2),3);heated.Add(new(16,0,2),3);
var eligible=heated.Occupancy.Where(p=>p.Voxel.Material==4).Select(p=>p.Cell).ToHashSet();
Check(!Heat.TryPropagate(new(15,0,1),eligible.Contains,1,out var failed)&&failed.Length==0,"environment propagation rejects insufficient budget");
Check(Heat.TryPropagate(new(15,0,1),eligible.Contains,2,out var burn)&&burn.Length==2&&burn.Contains(new(16,0,1)),"material-eligible propagation across chunk edge");
Check(Heat.TryPropagate(new(15,0,0),eligible.Contains,2,out var inert)&&inert.Length==0,"ineligible anchored material unchanged");
var heatImpact=heated.TryImpact(new(30,burn,"environment"),true,int.MaxValue);
Check(heatImpact.Detached==2&&heated.Conserved()&&heated.BodyCount==1,"environmental support loss causes structural consequence");
Check(heated.TryImpact(new(30,burn,"environment"),true,int.MaxValue).Detached==0&&heated.Conserved(),"causal retry cannot duplicate structural consequence");

Check(samples.Count==30,"30 paired measured samples");
var json=JsonSerializer.Serialize(new{Checks=checks,Runtime=Environment.Version.ToString(),Samples=samples},
    new JsonSerializerOptions{WriteIndented=true});
File.WriteAllText(Path.Combine(evidence,"samples.json"),json);
Console.WriteLine(json);Console.WriteLine("PASS ALL");
readonly record struct Stage(double Milliseconds,long AllocatedBytes);
readonly record struct Sample(int Distant,bool Local,int Trial,int Visits,Stage Impact,Stage Motion,int Ticks,string Digest);
