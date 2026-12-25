using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using Aetherion.Experiments.Generation;
using Aetherion.Experiments.Physics;
using Aetherion.Experiments.Kernel.Router;
using CreatureFeasibility;
using PersistenceFeasibility;
using PhysicsWorld=Aetherion.Experiments.Physics.World;
using HuntWorld=PersistenceFeasibility.World;

namespace Aetherion.Experiments.Combined;

// Diagnostic fixed-step cadence, not a selected product tick rate. Debt is retained; overload is explicit.
public sealed class FrameClock
{
    public const int TickUs=33333;
    public const int MaxTicksPerFrame=3;
    public long DebtUs { get; private set; }
    public bool Paused { get; private set; }
    public void Pause()=>Paused=true;
    public void Resume()=>Paused=false;
    public int Advance(int elapsedUs)
    {
        if(elapsedUs<0 || elapsedUs>2_000_000) throw new ArgumentOutOfRangeException(nameof(elapsedUs));
        if(Paused)return 0;
        DebtUs=checked(DebtUs+elapsedUs);
        int ticks=(int)Math.Min(MaxTicksPerFrame,DebtUs/TickUs);
        DebtUs-=ticks*TickUs;
        return ticks;
    }
}

public sealed class AdaptiveQuality(bool enabled)
{
    public int Level { get; private set; }=2;
    private int pressured, calm;
    public int OptionalSamples=>Level switch {2=>1024,1=>256,_=>32};
    public void Observe(bool pressure)
    {
        if(!enabled)return;
        if(pressure)
        {
            calm=0;
            if(++pressured>=2) { Level=Math.Max(0,Level-1); pressured=0; }
        }
        else
        {
            pressured=0;
            if(++calm>=60) { Level=Math.Min(2,Level+1); calm=0; }
        }
    }
}

public sealed record FrameSample(int Frame,int Tick,int ElapsedUs,int Steps,long DebtUs,bool Pressure,int Profile,
    long GenerationUs,long ImpactUs,long BodiesUs,long FluidUs,long IntelligenceUs,long PersistenceUs,long OptionalUs,long PresentUs,long TotalUs,long AllocatedBytes,int OptionalCount);
public sealed record PresentationPacket(int[] Voxels,int[] Effects);
public sealed record FrameResult(int Tick,int Profile,long DebtUs,int Destroyed,int FluidVolume,int Pending,int[] Voxels,int[] Effects,FrameSample Sample);

// Composition of bounded prior probes, not a production engine integration. Generation is a neighboring
// immutable region, physics owns the visible destructible region, and Hunt checkpoint fixture owns its own
// separate miniature state. No duplicated authority for one simulated object; all calls mediated here.
public sealed class CombinedSession
{
    private readonly Plan plan=new(Recipe.Fixture(17),true);
    private readonly PhysicsWorld physics=PhysicsWorld.Fixture(32);
    private readonly Fluid fluid;
    private readonly CreatureFeasibility.Simulation intelligence=new(128,true,16);
    private HuntWorld hunt=new(17,4096);
    private readonly BoundedScheduler scheduler=new(6);
    private readonly FrameClock clock=new();
    private readonly AdaptiveQuality quality;
    private uint generated=2166136261;
    private int tick,frame,mandatoryNotices,checkpointCount,impactCount,streamCount;
    private bool faulted;
    private readonly List<FrameSample> samples=[];
    private readonly List<string> lifecycle=[];
    private const int MaxFrames=72000;
    public int Tick=>tick;
    public bool Paused=>clock.Paused;
    public int Profile=>quality.Level;
    public int SampleCount=>samples.Count;
    public int MandatoryNotices=>mandatoryNotices;
    public int CheckpointCount=>checkpointCount;
    public int ImpactCount=>impactCount;
    public int StreamCount=>streamCount;
    public long DebtUs=>clock.DebtUs;
    public CombinedSession(bool adaptive=true)
    {
        quality=new(adaptive);
        // Separate sealed fluid fixture at y=0 queried through the coordinating host.
        fluid=new Fluid(Enumerable.Range(0,8).Select(i=>new Cell(8+i,0,10)),p=>physics.Solid(p)||p.Z==0,48,20,true);
    }
    public void Pause()
    {
        if(clock.Paused)return;
        clock.Pause(); lifecycle.Add($"pause,{frame},{tick},{clock.DebtUs}");
    }
    public void Resume()
    {
        if(!clock.Paused)return;
        clock.Resume(); lifecycle.Add($"resume,{frame},{tick},{clock.DebtUs}");
    }
    private static long Micros(long start)=>(long)(Stopwatch.GetElapsedTime(start).TotalMilliseconds*1000);
    private static void Measure(Action action,ref long elapsed)
    {
        long start=Stopwatch.GetTimestamp();action();elapsed+=Micros(start);
    }
    private static uint Hash(uint state,ReadOnlySpan<byte> bytes)
    {
        foreach(byte b in bytes)state=unchecked((state^b)*16777619u);return state;
    }
    // Legacy rule stays unchanged so the original physical report remains replayable.
    public FrameResult Advance(int elapsedUs,bool injectedPressure=false)=>AdvanceCore(elapsedUs,injectedPressure,25_000);
    // Calibrated pressure is relative to observed idle host cadence; absolute pacing is reported separately.
    public static int CalibratePressure(int[] idleIntervalsUs)
    {
        if(idleIntervalsUs.Length<10||idleIntervalsUs.Any(i=>i<=0||i>2_000_000))throw new ArgumentException("invalid idle cadence sample");
        var ordered=idleIntervalsUs.Order().ToArray();
        int p95=ordered[(int)Math.Ceiling(ordered.Length*0.95)-1];
        return Math.Clamp(p95+5_000,25_000,100_000);
    }
    public FrameResult AdvanceCalibrated(int elapsedUs,bool injectedPressure,int pressureThresholdUs)
    {
        if(pressureThresholdUs is <25_000 or >100_000)throw new ArgumentOutOfRangeException(nameof(pressureThresholdUs));
        return AdvanceCore(elapsedUs,injectedPressure,pressureThresholdUs);
    }
    public PresentationPacket Preview()=>new(Voxels(),Effects(1024));
    private int[] Effects(int count)
    {
        var effects=new int[count*2];
        for(int p=0;p<count;p++)
        {
            uint h=Fields.Hash(17,p,tick,91);effects[2*p]=(int)(h%256);effects[2*p+1]=(int)((h>>16)%128);
        }
        return effects;
    }
    private int[] Voxels()=>physics.Occupancy.Where(p=>p.Cell.X<=35&&p.Cell.Y==2)
        .OrderBy(p=>p.Cell.Z).ThenBy(p=>p.Cell.X).SelectMany(p=>new[]{p.Cell.X,p.Cell.Z,(int)p.Voxel.Material,p.Body?1:0}).ToArray();
    private FrameResult AdvanceCore(int elapsedUs,bool injectedPressure,int pressureThresholdUs)
    {
        if(faulted || clock.Paused || frame>=MaxFrames) throw new InvalidOperationException("session not runnable (paused, faulted or sample bound reached)");
        int ticks=clock.Advance(elapsedUs);
        long all=Stopwatch.GetTimestamp(),allocation=GC.GetAllocatedBytesForCurrentThread();
        long generationUs=0,impactUs=0,bodiesUs=0,fluidUs=0,intelligenceUs=0,persistenceUs=0;
        bool pressure=injectedPressure||elapsedUs>pressureThresholdUs||clock.DebtUs>=FrameClock.TickUs;
        quality.Observe(pressure);
        try
        {
            for(int i=0;i<ticks;i++)
            {
                int next=tick+1;
                void Admit(int priority,int dependency,Action action)
                {
                    if(!scheduler.TryEnqueue(priority,dependency,action))throw new InvalidOperationException("protected workload admission failed");
                }
                Admit(3,-1,()=>Measure(()=>
                {
                    if(next%15!=0)return;
                    // Deterministic independent neighbor chunk; streaming work not altered by presentation profile.
                    byte[] chunk=ChunkRealization.Load(plan,(next/15)%6,(next/90)%9);
                    generated=Hash(generated,chunk);streamCount++;
                },ref generationUs));
                Admit(5,-1,()=>Measure(()=>
                {
                    Cell[]? cells=next switch {15=>[new(6,2,2),new(25,2,2)],45=>[new(12,2,1)],90=>[new(18,2,1)],_=>null};
                    if(cells is null)return;
                    var result=physics.TryImpact(new Impact(next,cells,"combined"),true,100_000);
                    if(!result.Accepted)throw new InvalidOperationException("protected impact deferred without retry path");
                    impactCount++;fluid.NotifyTerrainChanged();
                },ref impactUs));
                Admit(5,1,()=>Measure(()=>
                {
                    if(!physics.TryTick(100_000,out _))throw new InvalidOperationException("protected gravity rejected");
                },ref bodiesUs));
                Admit(5,2,()=>Measure(()=>
                {
                    if(!fluid.TryTick(100_000,out _))throw new InvalidOperationException("protected sealed fluid rejected");
                },ref fluidUs));
                Admit(4,3,()=>Measure(()=>
                {
                    Notice[] notices=next%11==0?[new(next%128,Signal.Approach,0),new((next*3)%128,Signal.Hazard,next)]:[];
                    intelligence.Step(notices);mandatoryNotices+=notices.Length;
                },ref intelligenceUs));
                Admit(4,4,()=>Measure(()=>
                {
                    hunt.Step(next%4096);
                    if(next%120==60){hunt.Settle(next,next==60?"gate":"deposit");if(next==60)hunt.Choose(1);}
                    if(next%60==0)
                    {
                        var snapshot=hunt.Capture();var decoded=Codec.Decode(Codec.Encode(snapshot,next/60,Representation.Full));
                        if(Codec.Digest(decoded.State)!=Codec.Digest(snapshot))throw new InvalidOperationException("checkpoint divergence");
                        hunt=new HuntWorld(decoded.State);checkpointCount++;
                    }
                },ref persistenceUs));
                if(scheduler.Run(6)!=6||scheduler.Pending!=0)throw new InvalidOperationException("required workload not completed");
                scheduler.Reset();tick=next;
            }
        }
        catch { faulted=true;throw; }
        // Profile scales only optional decorative sampling. Never remove/render-substitute protected voxel cells.
        long start=Stopwatch.GetTimestamp();
        var effects=Effects(quality.OptionalSamples);
        long optionalUs=Micros(start);start=Stopwatch.GetTimestamp();
        int[] voxels=Voxels();
        long presentUs=Micros(start);
        var sample=new FrameSample(++frame,tick,elapsedUs,ticks,clock.DebtUs,pressure,quality.Level,generationUs,impactUs,bodiesUs,fluidUs,intelligenceUs,persistenceUs,optionalUs,presentUs,Micros(all),GC.GetAllocatedBytesForCurrentThread()-allocation,quality.OptionalSamples);
        samples.Add(sample);
        return new(tick,quality.Level,clock.DebtUs,physics.DestroyedCount,fluid.Volume,scheduler.Pending,voxels,effects,sample);
    }
    public string ProtectedDigest()
    {
        if(faulted)throw new InvalidOperationException("faulted simulation has no valid digest");
        if(!physics.Conserved()||fluid.Volume!=8||intelligence.Tick!=tick||intelligence.Notices!=mandatoryNotices||hunt.Capture().Tick!=tick||scheduler.Pending!=0)
            throw new InvalidOperationException("protected workload invariant failed");
        string state=$"{tick}|{generated}|{streamCount}|{impactCount}|{mandatoryNotices}|{checkpointCount}|{physics.Canonical()}|{fluid.Canonical()}|{fluid.Awake}|{intelligence.RoutineVisits}|{intelligence.RoutineDecisions}|{intelligence.RoutineQueries}|{intelligence.PeakRoutineVisits}|{intelligence.MaxWakeLatency}|{intelligence.Snapshot()}|{Codec.Digest(hunt.Capture())}";
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(state)));
    }
    public string PresentationDigest(FrameResult result)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join(',',result.Voxels))));
    public string SamplesCsv()
    {
        var b=new StringBuilder("frame,tick,elapsed_us,steps,debt_us,pressure,profile,generation_us,impact_us,bodies_us,fluid_us,intelligence_us,persistence_us,optional_us,present_us,total_us,allocated_bytes,optional_count\n");
        foreach(var s in samples)b.AppendLine(FormattableString.Invariant($"{s.Frame},{s.Tick},{s.ElapsedUs},{s.Steps},{s.DebtUs},{(s.Pressure?1:0)},{s.Profile},{s.GenerationUs},{s.ImpactUs},{s.BodiesUs},{s.FluidUs},{s.IntelligenceUs},{s.PersistenceUs},{s.OptionalUs},{s.PresentUs},{s.TotalUs},{s.AllocatedBytes},{s.OptionalCount}"));
        return b.ToString();
    }
    public string LifecycleCsv()=>"event,frame,tick,debt_us\n"+string.Join('\n',lifecycle)+"\n";
}
