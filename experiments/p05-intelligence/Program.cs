using System.Diagnostics;
using System.Text.Json;
using CreatureFeasibility;

var dir = args.Length == 1 ? args[0] : "evidence";
Directory.CreateDirectory(dir);
int assertions=0;
void Check(bool ok,string name)
{
    if(!ok) throw new Exception(name);
    assertions++;
}
var a = new Simulation(90,true,9);
var b = new Simulation(90,false,90);
var trace = new List<object>();
void Step(params Notice[] events)
{
    a.Step(events); b.Step(events);
    Check(a.Snapshot()==b.Snapshot(), $"exact semantic state step {a.Tick}");
    trace.Add(new {tick=a.Tick,events,states=Enumerable.Range(0,3).Select(i=>a.At(i).Snapshot()).ToArray()});
}
Step(new Notice(0,Signal.Approach,0),new Notice(1,Signal.Approach,0),new Notice(2,Signal.Approach,0));
Check(a.At(0).ActivatedAt==0 && a.At(0).Intention==Intention.Graze,"predictive activation and immediate calm behavior");
Step(new Notice(0,Signal.ThreatSeen,17),new Notice(1,Signal.ThreatSeen,17),new Notice(2,Signal.ThreatSeen,17));
Check(a.At(0).Intention==Intention.Flee && a.At(1).Intention==Intention.Pursue && a.At(2).Intention==Intention.Defend,"species distinction");
Step(new Notice(1,Signal.ThreatLost,88));
Check(a.At(1).LastObservation==17 && a.At(1).RetainedTarget==17 && !a.At(1).ThreatVisible && a.At(1).Intention==Intention.Investigate,"lost sight retains only last actual sight");
Step(new Notice(1,Signal.RouteBlocked,4));
Check(a.At(1).Intention==Intention.Replan && a.At(1).Consequences==1,"terrain change");
Step(new Notice(1,Signal.Disturbance,9),new Notice(50,Signal.Encounter,99),new Notice(89,Signal.Hazard,99));
Check(a.At(1).Intention==Intention.Investigate && a.At(1).RetainedTarget==9,"disturbance");
Check(a.At(50).Intention==Intention.Defend && a.At(89).Intention==Intention.Evade && a.At(89).ActivatedAt==4,"offscreen mandatory wake independent of routine budget");
Step(new Notice(89,Signal.ThreatLost,0));
Check(a.At(89).Intention==Intention.Evade && a.At(89).Urgent,"lost sight must not cancel hazard");
a.At(89).PositionObserved(123); b.At(89).PositionObserved(123);
Step(new Notice(89,Signal.Quiet,0));
Check(a.At(89).Position==123 && a.At(89).Id==89 && a.At(89).Consequences==1,"authoritative identity and position survive reduction");
for(int i=0;i<100;i++) Step();
Check(a.PeakRoutineVisits==9 && b.PeakRoutineVisits==90,"routine budget bound");
File.WriteAllText(Path.Combine(dir,"trace.json"),JsonSerializer.Serialize(trace,new JsonSerializerOptions{WriteIndented=true}));

var samples = new List<object>();
foreach(int n in new[]{128,1024,8192})
{
    // Same deterministic explicit observation stream for both candidates; every 11th tick wakes a new agent.
    var events = Enumerable.Range(0,256).Select(t=>t%11==0?
        new Notice[]{new(t%n,Signal.Approach,0),new((t*3+1)%n,Signal.Hazard,t),new((t*7+2)%n,Signal.Encounter,t)}:
        Array.Empty<Notice>()).ToArray();
    string? baseline=null;
    for(int rep=-2;rep<5;rep++)
    {
        foreach(bool adaptive in rep%2==0?new[]{false,true}:new[]{true,false})
        {
            var sim = new Simulation(n,adaptive,Math.Max(1,n/8));
            var allocatedBefore=GC.GetAllocatedBytesForCurrentThread();
            var start=Stopwatch.GetTimestamp();
            foreach(var e in events) sim.Step(e);
            var elapsed=Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            var allocated=GC.GetAllocatedBytesForCurrentThread()-allocatedBefore;
            string state=sim.Snapshot();
            baseline??=state;
            Check(state==baseline,$"repeat/reference equivalence n={n} rep={rep}");
            Check(sim.Notices==events.Sum(e=>e.Length),"all mandatory events processed");
            if(rep>=0) samples.Add(new{population=n,rep,adaptive,elapsedMs=elapsed,allocatedBytes=allocated,sim.RoutineVisits,sim.RoutineDecisions,sim.Notices,sim.PeakRoutineVisits});
        }
    }
}
File.WriteAllText(Path.Combine(dir,"samples.json"),JsonSerializer.Serialize(samples,new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine($"{assertions} assertions; {samples.Count} measured samples");
Console.WriteLine("PASS ALL");
