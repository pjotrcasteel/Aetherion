using System.Text.Json;
using System.Text.Json.Nodes;
using Aetherion.Experiments.Combined;

if(args.Length==3&&args[0]=="--replay-native")
{
    using var doc=JsonDocument.Parse(File.ReadAllBytes(args[1]));var r=NativeReplay.Validate(doc.RootElement,args[2]);
    Console.WriteLine($"PASS native replay: {r.Frames} callbacks, reported submissions {r.Submitted}, {r.Tick} ticks, debt {r.Debt} us, active {r.ActiveUs} us, {r.Touches} touches; {(r.Completed?"collection complete":"partial collection")}; digest {r.Digest}. This validates logical consistency, not physical provenance, GPU presentation or pacing acceptance.");return;
}
string evidence=args.Length==1?args[0]:"evidence";Directory.CreateDirectory(evidence);int assertions=0;
void Check(bool ok,string message){if(!ok)throw new Exception(message);assertions++;}
void Reject(Action act,string message){try{act();}catch(InvalidDataException){assertions++;return;}throw new Exception(message);}
const string source="aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
long t=1_000_000;var host=new NativeDiagnostic(()=>t);int submits=0;
bool Submit(NativeGeometry g){Check(g.Vertices.Length==g.VertexCount*5&&g.Vertices.All(float.IsFinite),"valid finite native vertices");Check(g.VertexCount>=g.VoxelCount*6,"protected geometry not culled");submits++;return true;}
var before=host.Status();host.Frame(t,320,640,Submit);Check(submits==0&&before==host.Status(),"initial paused no submission");
host.Resume("synthetic active");var initial=host.Frame(t,320,640,Submit);Check(initial.Tick==0&&initial.ActiveUs==0,"first callback establishes origin");
var reference=new CombinedSession(true);reference.AdvanceCalibrated(0,false,NativeDiagnostic.PressureThresholdUs);
for(int i=1;i<=130;i++)
{
    t+=33_333;var state=host.Frame(t,320,640,Submit);var expected=reference.AdvanceCalibrated(33_333,false,NativeDiagnostic.PressureThresholdUs);
    Check(state.Tick==expected.Tick&&state.DebtUs==expected.DebtUs&&state.Profile==2,"stable 30 Hz and protected equivalence");
    if(i==17){host.Touch(.25f,.75f,"touch");host.Touch(.5f,.5f,"touch");}
}
Check(host.ProtectedDigest()==reference.ProtectedDigest(),"touch and native geometry have no authority");
var paused=host.Status();host.Pause("synthetic pause");host.MarkBackground("synthetic background");t+=10_000_000;int prior=submits;host.Frame(t,320,640,Submit);
Check(host.Status().Tick==paused.Tick&&host.Status().DebtUs==paused.DebtUs&&submits==prior,"pause freezes simulation and GPU submission");
host.Resume("synthetic foreground");host.Frame(t,320,640,Submit);reference.AdvanceCalibrated(0,false,NativeDiagnostic.PressureThresholdUs);Check(host.Status().Tick==paused.Tick&&host.Status().ActiveUs==paused.ActiveUs,"resume excludes hidden time");
t+=130_000;var overloaded=host.Frame(t,320,640,_=>false);reference.AdvanceCalibrated(130_000,false,NativeDiagnostic.PressureThresholdUs);Check(overloaded.DebtUs>=FrameClock.TickUs/2,"overload debt retained despite no render submission");
Check(host.ProtectedDigest()==reference.ProtectedDigest(),"missing drawable does not change protected work");
byte[] report=host.Export(source,"synthetic","test host","test","stub submit — not GPU");File.WriteAllBytes(Path.Combine(evidence,"native-synthetic.json"),report);
using(var doc=JsonDocument.Parse(report))
{
    var result=NativeReplay.Validate(doc.RootElement,source);Check(result.Frames==133&&result.Submitted==132&&result.Touches==2&&!result.Completed,"native synthetic report exact replay and failed submission counted");
}
void Tamper(Action<JsonObject> edit,string message){var j=JsonNode.Parse(report)!.AsObject();edit(j);using var d=JsonDocument.Parse(j.ToJsonString());Reject(()=>NativeReplay.Validate(d.RootElement,source),message);}
Tamper(j=>j["source_sha"]="unavailable","source rejected");Tamper(j=>j["completed_5_min"]=true,"short run cannot claim complete");Tamper(j=>j["native_frames"]![0]!["interval_us"]=1,"first callback origin mismatch");Tamper(j=>j["native_frames"]![1]!["vertices"]=1,"malformed geometry count rejected");Tamper(j=>j["lifecycle"]![1]!["tick"]=0,"pause tick witness tamper rejected");Tamper(j=>j["lifecycle"]![2]!["timestamp_us"]=0,"nonmonotonic background rejected");Tamper(j=>j["touches"]![0]!["x"]=2,"invalid normalized touch rejected");Tamper(j=>j["error"]="GPU error","failed runtime not successful replay");Tamper(j=>j["native_frames"]![1]!["absolute_miss_30"]=true,"absolute pacing flags checked");
var bad=new NativeDiagnostic(()=>0);bad.Resume("start");bad.Frame(0,320,640,_=>true);var failed=bad.Frame(2_000_001,320,640,_=>true);Check(failed.Paused&&failed.Error is not null,"missed lifecycle gap fails rather than rewinds");
long ct=0;var complete=new NativeDiagnostic(()=>ct);complete.Resume("synthetic completion test");complete.Frame(0,320,640,_=>false);for(int i=1;i<=300;i++){ct=i*1_000_000L;complete.Frame(ct,320,640,_=>false);}
var final=complete.Status();Check(final.Completed&&final.Paused&&final.DebtUs>0,"collection completion is not pacing success");Check(complete.Frame(400_000_000,320,640,_=>throw new Exception("unexpected render"))==final,"completed collection freezes");
using(var doc=JsonDocument.Parse(complete.Export(source,"synthetic","test","test","stub")))Check(NativeReplay.Validate(doc.RootElement,source).Completed,"complete synthetic report replay");
assertions+=ResolutionChecks.Run(Console.Out);
Console.WriteLine($"{assertions} native diagnostic assertions; synthetic only; PASS ALL");
