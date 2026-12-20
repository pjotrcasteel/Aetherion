using System.Diagnostics;
using System.Text.Json;
using Aetherion.Experiments.Combined;

if(args.Length==3&&args[0]=="--replay")
{
    using var doc=JsonDocument.Parse(File.ReadAllText(args[1]));var root=doc.RootElement;
    if(root.GetProperty("source_sha").GetString()!=args[2]||args[2].Length!=40)throw new Exception("report source SHA not verified");
    var replay=new CombinedSession(true);
    var rows=(root.GetProperty("workload_csv").GetString()??"").Split('\n',StringSplitOptions.RemoveEmptyEntries).Skip(1).ToArray();
    int i=0;
    foreach(var item in root.GetProperty("browser_frames").EnumerateArray())
    {
        if(i>=rows.Length)throw new Exception("missing C# frame sample");
        var row=rows[i].Split(',');if(row.Length!=18)throw new Exception("invalid frame sample");
        int elapsed=item.GetProperty("raf_interval_us").GetInt32();
        var actual=replay.Advance(elapsed,item.GetProperty("injected_pressure").GetBoolean());
        if(actual.Sample.Frame!=item.GetProperty("frame").GetInt32()||actual.Tick!=item.GetProperty("tick").GetInt32()||
            actual.Sample.Frame!=int.Parse(row[0])||actual.Tick!=int.Parse(row[1])||elapsed!=int.Parse(row[2])||
            actual.Sample.Steps!=int.Parse(row[3])||actual.DebtUs!=long.Parse(row[4])||(actual.Sample.Pressure?1:0)!=int.Parse(row[5])||
            actual.Profile!=int.Parse(row[6])||actual.Sample.OptionalCount!=int.Parse(row[17]))throw new Exception("frame replay mismatch at "+i);
        i++;
    }
    if(i==0||i!=rows.Length||replay.ProtectedDigest()!=root.GetProperty("protected_digest").GetString())throw new Exception("report stream/digest mismatch");
    Console.WriteLine($"PASS replay: {i} frames; tick {replay.Tick}; debt {replay.DebtUs} us; observed protected digest {replay.ProtectedDigest()}. This is NOT physical-device or performance acceptance.");
    return;
}
string evidence=args.Length==1?args[0]:"evidence"; Directory.CreateDirectory(evidence);
int assertions=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);assertions++;}
void Throws<T>(Action action,string label) where T:Exception{try{action();}catch(T){assertions++;return;}throw new Exception(label);}
var clock=new FrameClock();
Check(clock.Advance(FrameClock.TickUs-1)==0,"subtick debt retained");
Check(clock.Advance(1)==1&&clock.DebtUs==0,"fixed boundary");
Check(clock.Advance(FrameClock.TickUs*8)==3&&clock.DebtUs==FrameClock.TickUs*5,"catch-up capped without losing debt");
clock.Pause();Check(clock.Advance(1_000_000)==0&&clock.DebtUs==FrameClock.TickUs*5,"suspension retains debt without hidden advancement");
clock.Resume();Check(clock.Advance(0)==3&&clock.Advance(0)==2&&clock.DebtUs==0,"all debt drained");
Throws<ArgumentOutOfRangeException>(()=>clock.Advance(-1),"negative elapsed rejected");
var quality=new AdaptiveQuality(true);
quality.Observe(true);Check(quality.Level==2,"single pressure spike does not switch");quality.Observe(true);Check(quality.Level==1,"sustained pressure decreases profile");quality.Observe(true);quality.Observe(true);Check(quality.Level==0,"severe pressure reduces optional detail");
for(int i=0;i<59;i++)quality.Observe(false);Check(quality.Level==0,"recovery hysteresis");quality.Observe(false);Check(quality.Level==1,"bounded gradual recovery");for(int i=0;i<60;i++)quality.Observe(false);Check(quality.Level==2,"returns full profile");
long init=Stopwatch.GetTimestamp();var scaled=new CombinedSession(true);var full=new CombinedSession(false);double initializationMs=Stopwatch.GetElapsedTime(init).TotalMilliseconds;
Check(scaled.ProtectedDigest()==full.ProtectedDigest(),"initial protected state equivalence");
const int frames=1800;int expectedTick=0;long debt=0;int[] profileFrames=new int[3];long optionalScaled=0,optionalFull=0;
for(int i=0;i<frames;i++)
{
    // Controlled pressure waveform; elapsed input is synthetic target cadence, not measured display frames.
    bool pressure=(i>=200&&i<500)||(i>=900&&i<1200);int elapsed=16667;
    if(i==320||i==1000)elapsed=FrameClock.TickUs*8;
    debt+=elapsed;int n=(int)Math.Min(FrameClock.MaxTicksPerFrame,debt/FrameClock.TickUs);debt-=n*FrameClock.TickUs;expectedTick+=n;
    var a=i%2==0?scaled.Advance(elapsed,pressure):null;
    var b=full.Advance(elapsed,pressure);
    a??=scaled.Advance(elapsed,pressure);
    Check(a.Tick==expectedTick&&b.Tick==expectedTick&&a.DebtUs==debt&&b.DebtUs==debt,"clock exact debt and tick");
    Check(a.Pending==0&&b.Pending==0&&a.FluidVolume==8&&b.FluidVolume==8,"protected mandatory completion and fluid conservation");
    Check(a.Voxels.SequenceEqual(b.Voxels),"visible authoritative voxel equality independent of quality");
    Check(a.Sample.OptionalCount<=b.Sample.OptionalCount,"optional profile contributes no extra work");
    profileFrames[a.Profile]++;optionalScaled+=a.Sample.OptionalCount;optionalFull+=b.Sample.OptionalCount;
    if(i%15==0||i==frames-1)Check(scaled.ProtectedDigest()==full.ProtectedDigest(),"observed protected state/counters equivalence at measured observation");
    if(i==700)
    {
        string before=scaled.ProtectedDigest();int beforeTick=scaled.Tick;long beforeDebt=scaled.DebtUs;
        scaled.Pause();Throws<InvalidOperationException>(()=>scaled.Advance(1_000_000),"session cannot advance while suspended");
        Check(scaled.ProtectedDigest()==before&&scaled.Tick==beforeTick&&scaled.DebtUs==beforeDebt,"suspend protected checkpoint");scaled.Resume();
    }
}
Check(profileFrames.All(n=>n>0)&&optionalScaled<optionalFull&&scaled.Profile==2,"all profiles exercised and recovered");
Check(scaled.ImpactCount==3&&scaled.CheckpointCount==expectedTick/60&&scaled.StreamCount==expectedTick/15&&scaled.MandatoryNotices==expectedTick/11*2,"expected scheduled workload counts");
Check(full.ProtectedDigest()==scaled.ProtectedDigest(),"final state identical");
// Same total protected elapsed time under different presentation cadence, including catch-up.
var altered=new CombinedSession(true);long total=(frames-2L)*16667+2L*FrameClock.TickUs*8;
while(total>0){int elapsed=(int)Math.Min(total,50000);altered.Advance(elapsed);total-=elapsed;}
while(altered.DebtUs>=FrameClock.TickUs)altered.Advance(0);
Check(altered.Tick==scaled.Tick&&altered.DebtUs==scaled.DebtUs&&altered.ProtectedDigest()==scaled.ProtectedDigest(),"different frame cadence same authoritative state");
File.WriteAllText(Path.Combine(evidence,"scaled.csv"),scaled.SamplesCsv());File.WriteAllText(Path.Combine(evidence,"reference.csv"),full.SamplesCsv());File.WriteAllText(Path.Combine(evidence,"alternate-cadence.csv"),altered.SamplesCsv());File.WriteAllText(Path.Combine(evidence,"lifecycle.csv"),scaled.LifecycleCsv());
File.WriteAllText(Path.Combine(evidence,"summary.txt"),FormattableString.Invariant($"{assertions} assertions; {scaled.SampleCount+full.SampleCount+altered.SampleCount} raw frame samples\ninitialization_ms={initializationMs:F3}\nfinal_tick={scaled.Tick}\nfinal_debt_us={scaled.DebtUs}\nprotected_digest={scaled.ProtectedDigest()}\nprofiles_0_1_2={string.Join(',',profileFrames)}\noptional_samples_scaled={optionalScaled}\noptional_samples_full={optionalFull}\nimpacts={scaled.ImpactCount}\ncheckpoints={scaled.CheckpointCount}\nstreamed_chunks={scaled.StreamCount}\nmandatory_notices={scaled.MandatoryNotices}\nplatform=desktop_headless_synthetic_cadence\n"));
Console.Write(File.ReadAllText(Path.Combine(evidence,"summary.txt")));Console.WriteLine("PASS ALL");
