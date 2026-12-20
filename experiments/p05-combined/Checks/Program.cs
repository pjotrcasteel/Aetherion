using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Aetherion.Experiments.Combined;

if(args.Length==3&&args[0]=="--replay")
{
    using var doc=JsonDocument.Parse(File.ReadAllText(args[1]));var root=doc.RootElement;
    if(root.GetProperty("source_sha").GetString()!=args[2]||args[2].Length!=40||args[2].Any(c=>!Uri.IsHexDigit(c)))throw new Exception("report source SHA not verified");
    var replay=new CombinedSession(true);
    var rows=(root.GetProperty("workload_csv").GetString()??"").Split('\n',StringSplitOptions.RemoveEmptyEntries).Skip(1).ToArray();
    var policy=ReplayPolicy.Read(root);int pressureThreshold=policy.Threshold;bool revisedReport=policy.Revised;
    int i=0;long elapsedTotal=0;
    foreach(var item in root.GetProperty("browser_frames").EnumerateArray())
    {
        if(i>=rows.Length)throw new Exception("missing C# frame sample");
        var row=rows[i].Split(',');if(row.Length!=18)throw new Exception("invalid frame sample");
        int elapsed=item.GetProperty("raf_interval_us").GetInt32();
        elapsedTotal+=elapsed;
        var injected=item.GetProperty("injected_pressure").GetBoolean();
        var actual=pressureThreshold==0?replay.Advance(elapsed,injected):replay.AdvanceCalibrated(elapsed,injected,pressureThreshold);
        if(actual.Sample.Frame!=item.GetProperty("frame").GetInt32()||actual.Tick!=item.GetProperty("tick").GetInt32()||
            actual.Sample.Frame!=int.Parse(row[0])||actual.Tick!=int.Parse(row[1])||elapsed!=int.Parse(row[2])||
            actual.Sample.Steps!=int.Parse(row[3])||actual.DebtUs!=long.Parse(row[4])||(actual.Sample.Pressure?1:0)!=int.Parse(row[5])||
            actual.Profile!=int.Parse(row[6])||actual.Sample.OptionalCount!=int.Parse(row[17]))throw new Exception("frame replay mismatch at "+i);
        if(revisedReport&&(item.GetProperty("cadence_pressure").GetBoolean()!=(elapsed>(pressureThreshold==0?25_000:pressureThreshold))||
            item.GetProperty("debt_pressure").GetBoolean()!=(actual.DebtUs>=FrameClock.TickUs)||
            item.GetProperty("absolute_miss_60").GetBoolean()!=(elapsed>16_667)||item.GetProperty("absolute_miss_30").GetBoolean()!=(elapsed>33_333)))throw new Exception("pressure cause/pacing flag mismatch at "+i);
        i++;
    }
    if(revisedReport&&root.GetProperty("active_elapsed_us").GetInt64()!=elapsedTotal)throw new Exception("active frame duration mismatch");
    if(i==0||i!=rows.Length||replay.ProtectedDigest()!=root.GetProperty("protected_digest").GetString())throw new Exception("report stream/digest mismatch");
    Console.WriteLine($"PASS replay: {i} frames; tick {replay.Tick}; debt {replay.DebtUs} us; observed protected digest {replay.ProtectedDigest()}. {policy.Collection}. This is NOT physical-device or performance acceptance.");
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
// Stable slow host cadence is not itself workload overwhelm. Controlled pressure and debt remain protected.
int threshold=CombinedSession.CalibratePressure(Enumerable.Repeat(33_333,300).ToArray());
Check(threshold==38_333,"idle p95 plus margin");
Throws<ArgumentException>(()=>CombinedSession.CalibratePressure([0,1]),"invalid idle samples rejected");
var calibrated=new CombinedSession(true);var legacy=new CombinedSession(true);
string initialDigest=calibrated.ProtectedDigest();var preview=calibrated.Preview();
Check(preview.Effects.Length==2048&&calibrated.SampleCount==0&&calibrated.ProtectedDigest()==initialDigest,"render-only preview has no simulation/sample effect");
for(int i=0;i<180;i++)
{
    bool injected=i>=4&&i<12;
    var a=calibrated.AdvanceCalibrated(33_333,injected,threshold);var b=legacy.Advance(33_333,injected);
    Check(a.Voxels.SequenceEqual(b.Voxels)&&a.Tick==b.Tick&&a.DebtUs==b.DebtUs,"calibration cannot alter protected ticks or voxels");
    if(i==3)Check(a.Profile==2&&b.Profile==0,"stable 30Hz does not saturate calibrated controller");
    if(i==11)Check(a.Profile==0,"explicit pressure still reduces calibrated detail");
}
Check(calibrated.Profile==2&&legacy.Profile==0&&calibrated.ProtectedDigest()==legacy.ProtectedDigest(),"calibrated recovery and deterministic equivalence");
var overrun=calibrated.AdvanceCalibrated(300_000,false,threshold);
Check(overrun.Sample.Pressure&&overrun.DebtUs>=FrameClock.TickUs&&overrun.Sample.Steps==3,"overrun pressure preserves catch-up debt");
// A synthetic calibration report exercises the same revised replay schema, not physical provenance.
var calibrationFixture=new[]{"idle","render"}.SelectMany(phase=>Enumerable.Range(0,301).Select(_=>new{phase,raf_interval_us=33_333,render_submit_us=0})).ToArray();
var calibratedRows=calibrated.SamplesCsv().Split('\n',StringSplitOptions.RemoveEmptyEntries).Skip(1).Select(r=>r.Split(',')).ToArray();
var calibratedFrames=calibratedRows.Select((r,index)=>new{frame=int.Parse(r[0]),tick=int.Parse(r[1]),raf_interval_us=int.Parse(r[2]),injected_pressure=index>=4&&index<12,cadence_pressure=int.Parse(r[2])>threshold,debt_pressure=long.Parse(r[4])>=FrameClock.TickUs,absolute_miss_60=int.Parse(r[2])>16_667,absolute_miss_30=int.Parse(r[2])>33_333}).ToArray();
string synthetic=JsonSerializer.Serialize(new{source_sha=new string('a',40),origin="synthetic replay schema regression; not device evidence",completed_calibration=false,completed_5_min=false,pressure_mode="calibrated-v1",pressure_threshold_us=threshold,calibration_frames=calibrationFixture,browser_frames=calibratedFrames,workload_csv=calibrated.SamplesCsv(),active_elapsed_us=calibratedFrames.Sum(f=>(long)f.raf_interval_us),protected_digest=calibrated.ProtectedDigest()});
File.WriteAllText(Path.Combine(evidence,"calibrated-synthetic.json"),synthetic);
ReplayPolicy ParsePolicy(string s){using var doc=JsonDocument.Parse(s);return ReplayPolicy.Read(doc.RootElement);}
Check(ParsePolicy(synthetic).Threshold==threshold&&ParsePolicy(synthetic).Collection.Contains("partial"),"valid partial calibration schema");
void RejectReport(Action<JsonObject> tamper,string label)
{
    var j=JsonNode.Parse(synthetic)!.AsObject();tamper(j);
    Throws<InvalidDataException>(()=>ParsePolicy(j.ToJsonString()),label);
}
RejectReport(j=>j["calibration_frames"]![0]!["raf_interval_us"]=-1,"negative idle callback rejected");
RejectReport(j=>j["calibration_frames"]![0]!["raf_interval_us"]=2_000_001,"overlarge idle callback rejected");
RejectReport(j=>j["calibration_frames"]![0]!["phase"]="unknown","unknown calibration phase rejected");
RejectReport(j=>j["calibration_frames"]![0]!["phase"]="render","render before idle rejected");
RejectReport(j=>j["calibration_frames"]!.AsArray().Add(JsonNode.Parse("{\"phase\":\"idle\",\"raf_interval_us\":1,\"render_submit_us\":0}")),"idle after render rejected");
RejectReport(j=>j["calibration_frames"]!.AsArray().Add(JsonNode.Parse("{\"phase\":\"render\",\"raf_interval_us\":1,\"render_submit_us\":0}")),"extra phase data rejected");
RejectReport(j=>j["pressure_threshold_us"]=100_000,"incorrect threshold rejected");
RejectReport(j=>j["active_elapsed_us"]=300_000_000,"legacy duration mislabeled calibration rejected");
RejectReport(j=>j["completed_calibration"]=true,"short partial mislabeled complete rejected");
RejectReport(j=>j["completed_5_min"]=true,"calibration cannot claim five-minute completion");
RejectReport(j=>j.Remove("pressure_mode"),"new source cannot omit revised schema");
RejectReport(j=>j["source_sha"]="952e236873ef8523bfc18eb6dca0b93dfcac4ae6","historical source cannot claim revised schema");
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
