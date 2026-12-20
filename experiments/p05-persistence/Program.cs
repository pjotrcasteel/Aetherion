using System.Diagnostics;
using System.Text.Json;
using PersistenceFeasibility;

string evidence=args.Length==1?args[0]:"evidence";
Directory.CreateDirectory(evidence);
var trace=new List<object>(); var samples=new List<object>();
int assertions=0;
void Check(bool ok,string label) { if(!ok) throw new Exception(label); assertions++; }
void Throws<T>(Action action,string label) where T:Exception
{
    try { action(); } catch(T) { assertions++; return; }
    throw new Exception("expected "+typeof(T).Name+": "+label);
}
string Dir() { string d=Path.Combine(Path.GetTempPath(),"aetherion-p05-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(d); return d; }
void WithStore(Action<Store,string> body)
{
    string path=Dir(); try { var store=new Store(path); store.Initialize(); body(store,path); } finally { Directory.Delete(path,true); }
}
void Equal(Snapshot left,Snapshot right,string label) => Check(Codec.Digest(left)==Codec.Digest(right),label);
void RecoveryIs(Store store,RecoveryStatus status,Snapshot? expected,string label)
{
    var result=store.Restore();
    Check(result.Status==status,label+" status "+result.Status+" "+result.Detail);
    if(expected is not null) Equal(result.Checkpoint!.State,expected,label+" exact state");
    else Check(result.Checkpoint is null,label+" no unsafe activation");
    trace.Add(new{label,status=result.Status.ToString(),generation=result.Checkpoint?.Generation,digest=result.Checkpoint is null?null:Codec.Digest(result.Checkpoint.State)});
}
var w=new World(17,256);
w.Step(7,()=>Throws<InvalidOperationException>(()=>w.Capture(),"mid-step capture prohibited"));
var first=w.Capture(); Check(first.Kernel.Pending.SequenceEqual(new[]{8}),"pending mandatory action retained");
byte detached=first.Terrain.Cells[9]; w.Step(9); Check(first.Terrain.Cells[9]==detached,"owner exports detached from mutation");
Throws<InvalidDataException>(()=>(first with {Hunt=first.Hunt with {Tick=99}}).Validate(),"mixed tick owner snapshots rejected");
var restored=new World(first); restored.Step(9); Equal(w.Capture(),restored.Capture(),"pending operation and deterministic continuation");
var poison=new World(17,16); Throws<Exception>(()=>poison.Step(1,()=>throw new Exception("failed step")),"failed simulation step");
Throws<InvalidOperationException>(()=>poison.Capture(),"failed step cannot yield checkpoint");

foreach(var repr in Enum.GetValues<Representation>())
{
    var a=new World(42,1024); for(int i=0;i<37;i++) a.Step(i*13%1024);
    var initial=a.Capture();
    var gate=a.Settle(101,"gate"); Check(gate.Amount==37 && a.Capture().Hunt.Unbanked==0,"gate banks eligible material");
    var gated=a.Capture(); Check(gated.Hunt.Offers.Length==3 && gated.Hunt.Choice==-1,"offers committed at gate");
    Equal(gated,Codec.Decode(Codec.Encode(gated,1,repr)).State,"candidate exact round trip");
    var b=new World(Codec.Decode(Codec.Encode(gated,1,repr)).State);
    Check(b.Settle(101,"gate")==gate,"duplicate gate returns identical receipt"); Equal(gated,b.Capture(),"duplicate gate neither rerolls nor pays");
    Throws<InvalidOperationException>(()=>b.Settle(101,"deposit"),"operation ID collision");
    a.Choose(1); b.Choose(1); Equal(a.Capture(),b.Capture(),"same gate offer choice after restore");
    Throws<InvalidOperationException>(()=>b.Choose(2),"cannot reroll committed choice");
    for(int i=0;i<11;i++){a.Step(i);b.Step(i);}
    var deposit=a.Settle(102,"deposit"); b.Settle(102,"deposit");
    Check(deposit.Amount==11 && a.Capture().Hunt.Gate==1,"separate deposit not gate transition");
    a.Step(99);b.Step(99); var victory=a.Settle(103,"victory",20); b.Settle(103,"victory",20);
    var victorious=a.Capture(); Equal(victorious,b.Capture(),"restore continuation with distinct legitimate deposits and victory");
    Check(victorious.Hunt.Ending=="victory" && victorious.Hunt.Cards.Length==0 && victorious.Progress.Materials==69,"victory secures rewards and expires cards");
    var final=new World(Codec.Decode(Codec.Encode(victorious,3,repr)).State);
    Check(final.Settle(103,"victory",20)==victory,"interrupted presentation duplicate victory receipt");
    Throws<InvalidOperationException>(()=>final.Settle(103,"victory",21),"same operation ID different bonus");
    Equal(victorious,final.Capture(),"victory restore cannot reopen settled encounter");
    Throws<InvalidOperationException>(()=>final.Settle(104,"deposit"),"no settlement after successful ending");
    foreach(var ending in new[]{"death","abandon"})
    {
        var failedHunt=new World(gated); failedHunt.Choose(1); failedHunt.Step(100); failedHunt.Step(101);
        var receipt=failedHunt.Settle(201,ending); var ended=failedHunt.Capture();
        Check(receipt.Amount==0 && ended.Hunt.Ending==ending && ended.Hunt.Unbanked==0 && ended.Progress.Materials==37 && ended.Progress.Xp==39 && ended.Hunt.Cards.Length==0,"failure retains banked loot and XP only");
        var again=new World(Codec.Decode(Codec.Encode(ended,1,repr)).State);
        Check(again.Settle(201,ending)==receipt,"failure receipt idempotent"); Equal(ended,again.Capture(),"definitive failure restore exact state");
        Throws<InvalidOperationException>(()=>again.Step(3),"definitive ending cannot resume simulation");
    }
    var encoded=Codec.Encode(initial,1,repr); encoded[^1]^=1;
    Throws<InvalidDataException>(()=>Codec.Decode(encoded),"corrupt payload hash");
    var envelope=Codec.Build(initial,1,repr);
    Throws<IncompatibleException>(()=>Codec.Decode(Codec.Protect(envelope with {Format=2})),"future format");
    Throws<IncompatibleException>(()=>Codec.Decode(Codec.Protect(envelope with {Terrain=envelope.Terrain with {GeneratorVersion=2}})),"future generator");
    Throws<IncompatibleException>(()=>Codec.Decode(Codec.Protect(envelope with {Hunt=envelope.Hunt with {Version=2}})),"future owner contract");
    Throws<InvalidDataException>(()=>Codec.Decode(Codec.Protect(envelope with {Progress=envelope.Progress with {Materials=1000}})),"valid hash but incoherent owner credit");
    if(repr==Representation.Delta)
        Throws<InvalidDataException>(()=>Codec.Decode(Codec.Protect(envelope with {Terrain=envelope.Terrain with {Changes=[new(-1,1)]}})),"bad delta index");

    foreach(var fault in Enum.GetValues<Fault>().Where(f=>f!=Fault.None))
    {
        bool published=fault is Fault.AfterPublish or Fault.BeforeFloorPublish or Fault.FloorPartialWrite or Fault.FloorAfterFlush or Fault.FloorBeforeRename or Fault.AfterFloorPublish;
        var publishedStatus=fault==Fault.AfterFloorPublish?RecoveryStatus.Exact:RecoveryStatus.PublishedUnacknowledged;
        WithStore((s,path)=>
        {
            Throws<InterruptedException>(()=>s.Save(gated,repr,fault),"interrupted initial "+fault);
            var reopened=new Store(path);
            RecoveryIs(reopened,published?publishedStatus:RecoveryStatus.NoCheckpoint,published?gated:null,"initial "+fault+" "+repr);
            reopened.CleanupStaged();
            // Retry from identical state, including a committed-but-unacknowledged operation.
            reopened.Save(gated,repr); RecoveryIs(reopened,RecoveryStatus.Exact,gated,"initial retry "+fault+" "+repr);
        });
        WithStore((s,path)=>
        {
            s.Save(initial,repr);
            Throws<InterruptedException>(()=>s.Save(gated,repr,fault),"interrupted replacement "+fault);
            var reopened=new Store(path);
            RecoveryIs(reopened,published?publishedStatus:RecoveryStatus.Exact,published?gated:initial,"replacement "+fault+" "+repr);
            reopened.CleanupStaged();
            reopened.Save(gated,repr); RecoveryIs(reopened,RecoveryStatus.Exact,gated,"replacement retry "+fault+" "+repr);
            var rewardRetry=new World(reopened.Restore().Checkpoint!.State); Check(rewardRetry.Settle(101,"gate")==gate,"reward receipt after recovery");
        });
        WithStore((s,path)=>
        {
            s.Save(initial,repr); s.Save(gated,repr);
            var choosing=new World(gated); choosing.Choose(1); var third=choosing.Capture();
            Throws<InterruptedException>(()=>s.Save(third,repr,fault),"interrupted third generation "+fault);
            var reopened=new Store(path);
            RecoveryIs(reopened,published?publishedStatus:RecoveryStatus.Exact,published?third:gated,"existing two-slot replacement "+fault+" "+repr);
            reopened.CleanupStaged(); reopened.Save(third,repr);
            RecoveryIs(reopened,RecoveryStatus.Exact,third,"retry two-slot replacement "+fault+" "+repr);
        });
    }
    // Ordinary (noncritical) generation loss: retained prior world is valid, explicitly report fallback.
    WithStore((s,path)=>
    {
        s.Save(gated,repr);
        var ordinary=new World(gated); ordinary.Step(3,earn:false); var next=ordinary.Capture();
        s.Save(next,repr); File.WriteAllBytes(s.Slot(2),[1,2,3]);
        var reopened=new Store(path); RecoveryIs(reopened,RecoveryStatus.Fallback,gated,"corrupt newer ordinary generation "+repr);
        reopened.CleanupStaged(); RecoveryIs(reopened,RecoveryStatus.Fallback,gated,"fallback repeat "+repr);
        reopened.Save(next,repr); RecoveryIs(reopened,RecoveryStatus.Exact,next,"recover replacement "+repr);
        File.Delete(reopened.Slot(2)); RecoveryIs(reopened,RecoveryStatus.Fallback,gated,"missing newest ordinary generation reported "+repr);
    });
    // The failed slot may be replaced again after fallback; preserve the valid slot even when generation numbers skip.
    foreach(var fault in Enum.GetValues<Fault>().Where(f=>f!=Fault.None))
    WithStore((s,path)=>
    {
        s.Save(gated,repr); var ordinary=new World(gated); ordinary.Step(3,earn:false); var second=ordinary.Capture();
        s.Save(second,repr); File.WriteAllBytes(s.Slot(2),[1,2,3]);
        RecoveryIs(s,RecoveryStatus.Fallback,gated,"pre-replacement fallback "+fault+" "+repr);
        var choosing=new World(gated); choosing.Choose(2); var newState=choosing.Capture();
        Throws<InterruptedException>(()=>s.Save(newState,repr,fault),"interrupted fallback replacement "+fault);
        var reopened=new Store(path);
        bool published=fault is Fault.AfterPublish or Fault.BeforeFloorPublish or Fault.FloorPartialWrite or Fault.FloorAfterFlush or Fault.FloorBeforeRename or Fault.AfterFloorPublish;
        var status=published?(fault==Fault.AfterFloorPublish?RecoveryStatus.Exact:RecoveryStatus.PublishedUnacknowledged):RecoveryStatus.Fallback;
        RecoveryIs(reopened,status,published?newState:gated,"interrupted fallback replacement "+fault+" "+repr);
        reopened.Save(newState,repr); RecoveryIs(reopened,RecoveryStatus.Exact,newState,"retry fallback replacement "+fault+" "+repr);
    });
    // Critical acknowledgements forbid corrupt fallback to pre-settlement / pre-choice state.
    WithStore((s,path)=>
    {
        s.Save(initial,repr); s.Save(gated,repr); File.WriteAllBytes(s.Slot(2),[9,9]);
        RecoveryIs(new Store(path),RecoveryStatus.UnsafeFallback,null,"cannot lose confirmed gate reward "+repr);
        Throws<InvalidOperationException>(()=>s.Save(initial,repr),"unsafe original storage not overwritten");
    });
    WithStore((s,path)=>
    {
        s.Save(gated,repr); var choose=new World(gated); choose.Choose(2); s.Save(choose.Capture(),repr); File.Delete(s.Slot(2));
        RecoveryIs(new Store(path),RecoveryStatus.UnsafeFallback,null,"cannot reroll confirmed gate selection "+repr);
    });
    WithStore((s,path)=>
    {
        s.Save(initial,repr); s.Save(gated,repr);
        Throws<InvalidOperationException>(()=>s.Save(initial,repr),"stale save rejected");
        File.WriteAllBytes(s.Slot(2),Codec.Protect(Codec.Build(gated,2,repr) with {Format=99}));
        RecoveryIs(new Store(path),RecoveryStatus.Incompatible,null,"unknown committed save format "+repr);
    });
    WithStore((s,path)=>
    {
        s.Save(gated,repr); var altered=(byte[])gated.Terrain.Cells.Clone(); altered[0]=(byte)((altered[0]+1)%4);
        Throws<InvalidOperationException>(()=>s.Save(gated with {Terrain=gated.Terrain with {Cells=altered}},repr),"same-tick divergent terrain save");
        Throws<InvalidOperationException>(()=>s.Save(gated with {Kernel=gated.Kernel with {Pending=[999]}},repr),"same-tick divergent pending action save");
        var ordinary=new World(gated); ordinary.Step(3,earn:false); s.Save(ordinary.Capture(),repr);
        File.WriteAllBytes(s.Slot(2),Codec.Encode(initial,2,repr));
        RecoveryIs(s,RecoveryStatus.UnsafeFallback,null,"valid checksum newer generation loses confirmed gate "+repr);
    });
    WithStore((s,path)=>
    {
        s.Save(gated,repr); File.WriteAllBytes(s.Slot(2),Codec.Encode(initial,2,repr));
        RecoveryIs(s,RecoveryStatus.UnsafeFallback,null,"unacknowledged newer generation diverges from acknowledged predecessor "+repr);
    });
    WithStore((s,path)=>
    {
        s.Save(gated,repr); var choice=new World(gated); choice.Choose(1); var chosen=choice.Capture();
        var malformed=Codec.Build(chosen,2,repr); malformed=malformed with {Hunt=malformed.Hunt with {Cards=[chosen.Hunt.Cards[0]+99]}};
        Throws<InvalidDataException>(()=>Codec.Decode(Codec.Protect(malformed)),"valid hash but chosen card differs from offer");
        File.WriteAllBytes(s.Slot(2),Codec.Protect(malformed));
        RecoveryIs(s,RecoveryStatus.Fallback,gated,"coherent prior retained after malformed card "+repr);
    });
    WithStore((s,path)=>
    {
        s.Save(gated,repr); File.WriteAllBytes(Path.Combine(path,"floor"),[1]);
        RecoveryIs(new Store(path),RecoveryStatus.Corrupt,null,"confirmation marker corruption "+repr);
    });
    // Repeated checkpoint generations keep two slots and floor; uncommitted writes are disposable.
    WithStore((s,path)=>
    {
        var run=new World(gated);
        Snapshot? previous=null;
        for(int i=1;i<=16;i++) {previous=run.Capture(); run.Step(i,earn:false);s.Save(run.Capture(),repr);Check(Directory.GetFiles(path).Length<=3,"bounded committed file count");}
        var latest=run.Capture(); RecoveryIs(s,RecoveryStatus.Exact,latest,"bounded retention "+repr);
        File.WriteAllBytes(s.Slot(16),[1]); RecoveryIs(s,RecoveryStatus.Fallback,previous!,"bounded retention fallback "+repr);
    });
}

// Two candidates, same deterministic fixtures. Paired order alternates; two warmups per combination.
// Capture, encoding, full durable protocol attempt and restoration measured separately; no device claims.
using var process=Process.GetCurrentProcess();
foreach(int count in new[]{4096,65536})
foreach(bool dense in new[]{false,true})
{
    var fixture=new World(912,count);
    int edits=dense?count/2:Math.Max(1,count/256);
    for(int i=0;i<edits;i++) fixture.Step(i*2%count,earn:false);
    fixture.Step(count-1);
    fixture.Settle(1,"gate"); fixture.Choose(0);
    var expected=fixture.Capture(); string expectedDigest=Codec.Digest(expected);
    var updated=new World(expected); updated.Step(0,earn:false); var expectedNext=updated.Capture();
    for(int rep=-2;rep<5;rep++)
    foreach(var repr in rep%2==0?new[]{Representation.Full,Representation.Delta}:new[]{Representation.Delta,Representation.Full})
    {
        string path=Dir();
        try
        {
            var storage=new Store(path); storage.Initialize();
            process.Refresh(); var cpu=process.TotalProcessorTime;
            var allocation=GC.GetAllocatedBytesForCurrentThread(); var start=Stopwatch.GetTimestamp();
            var capture=fixture.Capture(); double captureMs=Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            long captureBytes=GC.GetAllocatedBytesForCurrentThread()-allocation;
            allocation=GC.GetAllocatedBytesForCurrentThread();start=Stopwatch.GetTimestamp();
            var encoded=Codec.Encode(capture,1,repr); double encodeMs=Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            long encodeBytes=GC.GetAllocatedBytesForCurrentThread()-allocation;
            allocation=GC.GetAllocatedBytesForCurrentThread();start=Stopwatch.GetTimestamp();
            storage.Save(capture,repr); double saveMs=Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            long saveBytes=GC.GetAllocatedBytesForCurrentThread()-allocation;
            allocation=GC.GetAllocatedBytesForCurrentThread();start=Stopwatch.GetTimestamp();
            storage.Save(expectedNext,repr); double replaceMs=Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            long replaceBytes=GC.GetAllocatedBytesForCurrentThread()-allocation;
            allocation=GC.GetAllocatedBytesForCurrentThread();start=Stopwatch.GetTimestamp();
            var recovered=new Store(path).Restore(); var continuation=new World(recovered.Checkpoint!.State);
            double restoreMs=Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            long restoreBytes=GC.GetAllocatedBytesForCurrentThread()-allocation;
            process.Refresh(); double totalCpuMs=(process.TotalProcessorTime-cpu).TotalMilliseconds;
            Check(Codec.Digest(capture)==expectedDigest,"benchmark detached capture exact");
            Check(Codec.Digest(Codec.Decode(encoded).State)==expectedDigest,"benchmark candidate decode exact");
            Check(recovered.Status==RecoveryStatus.Exact,"benchmark restore exact status");
            Equal(expectedNext,continuation.Capture(),"benchmark replacement restore exact");
            if(rep>=0) samples.Add(new{count,dense,edits,seed=912,rep,representation=repr.ToString(),captureMs,captureBytes,encodeMs,encodeBytes,saveMs,saveBytes,replaceMs,replaceBytes,restoreMs,restoreBytes,encodedBytes=encoded.Length,retainedBytes=storage.RetainedBytes(),totalCpuMs});
        }
        finally { Directory.Delete(path,true); }
    }
}
var json=new JsonSerializerOptions{WriteIndented=true};
File.WriteAllText(Path.Combine(evidence,"samples.json"),JsonSerializer.Serialize(samples,json));
File.WriteAllText(Path.Combine(evidence,"trace.json"),JsonSerializer.Serialize(trace,json));
File.WriteAllText(Path.Combine(evidence,"environment.json"),JsonSerializer.Serialize(new{runtime=System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,os=System.Runtime.InteropServices.RuntimeInformation.OSDescription,architecture=System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString(),processorCount=Environment.ProcessorCount,clockFrequency=Stopwatch.Frequency,tempPath=Path.GetTempPath(),warmups=2,repetitions=5},json));
Console.WriteLine($"{assertions} assertions; {samples.Count} measured samples");
Console.WriteLine("PASS ALL");
