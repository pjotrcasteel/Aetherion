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
    trace.Add(new {tick=a.Tick,events,states=Enumerable.Range(0,3).Concat(events.Select(e=>e.Id)).Distinct().Order().Select(i=>a.At(i).Snapshot()).ToArray()});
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
Step(new Notice(89,Signal.SafeDormancy,0));
Check(a.At(89).Relevance==Relevance.Dormant && a.At(89).Position==123,"safe dormancy retains identity/position");
Step(new Notice(89,Signal.Approach,0));
Check(a.At(89).Relevance==Relevance.Detailed && a.At(89).ActivatedAt==a.Tick-1,"reactivation before routine scan");
var limited = new Simulation(16,true,2);
var reference = new Simulation(16,false,16);
limited.Step(new[]{new Notice(15,Signal.Approach,0)});
reference.Step(new[]{new Notice(15,Signal.Approach,0)});
limited.Step(new[]{new Notice(15,Signal.RoutineCue,-1)});
reference.Step(new[]{new Notice(15,Signal.RoutineCue,-1)});
Check(limited.At(15).Intention!=Intention.SeekShelter && reference.At(15).Intention==Intention.SeekShelter,"retained intention until scheduled optional query");
int delayed=0;
while(limited.At(15).Intention!=Intention.SeekShelter && delayed<8)
{
    limited.Step(Array.Empty<Notice>()); reference.Step(Array.Empty<Notice>()); delayed++;
}
Check(delayed>0 && delayed<8 && limited.At(15).Snapshot()==reference.At(15).Snapshot(),"bounded routine convergence");
limited.Step(new[]{new Notice(15,Signal.Quiet,0),new Notice(15,Signal.SafeDormancy,0)});
Check(limited.At(15).Relevance==Relevance.Dormant,"can return to dormant");
limited.Step(new[]{new Notice(15,Signal.Hazard,9),new Notice(15,Signal.Encounter,7),new Notice(15,Signal.SafeDormancy,0)});
Check(limited.At(15).Intention==Intention.Evade && limited.At(15).Consequences==2 && limited.At(15).Relevance==Relevance.Detailed && limited.MaxWakeLatency==0,"urgent overlap, no unsafe dormancy, immediate mandatory processing");
Check(limited.At(15).RetainedTarget==9 && limited.At(15).EncounterTarget==7,"competing target memory");
var reversed=new Simulation(16,true,2);
reversed.Step(new[]{new Notice(15,Signal.Encounter,7),new Notice(15,Signal.Hazard,9)});
Check(reversed.At(15).Intention==Intention.Evade && reversed.At(15).RetainedTarget==9 && reversed.At(15).Consequences==2,"hazard precedence both orders");
reversed.Step(new[]{new Notice(15,Signal.ThreatSeen,65),new Notice(15,Signal.Disturbance,4),new Notice(15,Signal.RouteBlocked,3),new Notice(15,Signal.ThreatLost,0)});
Check(reversed.At(15).RetainedTarget==9 && reversed.At(15).LastThreat==65 && reversed.At(15).DisturbanceTarget==4 && reversed.At(15).Consequences==3,"urgent retained target and mandatory route notice survive other stimuli");
var encounter=new Simulation(16,true,2);
encounter.Step(new[]{new Notice(15,Signal.Encounter,7),new Notice(15,Signal.ThreatSeen,65),new Notice(15,Signal.ThreatLost,0)});
Check(encounter.At(15).Intention==Intention.Defend && encounter.At(15).RetainedTarget==7,"lost threat does not resolve encounter");
var reduced=new Simulation(17,true,2);
reduced.Step(new[]{new Notice(16,Signal.Quiet,0)});
for(int i=0;i<45;i++) reduced.Step(Array.Empty<Notice>());
int oldQueryCount=reduced.At(16).RoutineQueries;
int cueTick=reduced.Tick;
reduced.Step(new[]{new Notice(16,Signal.RoutineCue,-1)});
while(reduced.At(16).Intention!=Intention.SeekShelter && reduced.Tick-cueTick<=45) reduced.Step(Array.Empty<Notice>());
Check(reduced.At(16).Intention==Intention.SeekShelter && reduced.Tick-cueTick<=45 && reduced.At(16).RoutineQueries>oldQueryCount,"reduced non-divisible cohort makes bounded progress");
trace.Add(new {optionalLagTicks=delayed,reducedLagTicks=reduced.Tick-cueTick-1,limitedQueries=limited.RoutineQueries,referenceQueries=reference.RoutineQueries,overlapState=limited.At(15).Snapshot(),reversedState=reversed.At(15).Snapshot()});
File.WriteAllText(Path.Combine(dir,"trace.json"),JsonSerializer.Serialize(trace,new JsonSerializerOptions{WriteIndented=true}));

var custom = new BehaviorProfile("Custom",Intention.Patrol,Intention.Flee,Intention.Defend,true);
var customSim=new Simulation(2,true,1,_=>custom);
customSim.Step(new[]{new Notice(0,Signal.Disturbance,6),new Notice(1,Signal.ThreatSeen,7)});
Check(customSim.At(0).Profile==custom && customSim.At(0).Intention==Intention.Defend && customSim.At(1).Intention==Intention.Flee,"configured profile alters decisions without policy code changes");
var samples = new List<object>();
using var process = Process.GetCurrentProcess();
foreach(int n in new[]{128,1024,8192})
foreach(bool dense in new[]{false,true})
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
            if(dense) sim.Step(Enumerable.Range(0,n).Select(i=>new Notice(i,Signal.Approach,0)).ToArray());
            var priorNotices=sim.Notices;
            var priorVisits=sim.RoutineVisits;
            var priorDecisions=sim.RoutineDecisions;
            var priorQueries=sim.RoutineQueries;
            process.Refresh();
            var cpuBefore=process.TotalProcessorTime;
            var allocatedBefore=GC.GetAllocatedBytesForCurrentThread();
            var start=Stopwatch.GetTimestamp();
            foreach(var e in events) sim.Step(e);
            var elapsed=Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            var allocated=GC.GetAllocatedBytesForCurrentThread()-allocatedBefore;
            process.Refresh();
            var processCpuMs=(process.TotalProcessorTime-cpuBefore).TotalMilliseconds;
            string state=sim.Snapshot();
            baseline??=state;
            Check(state==baseline,$"repeat/reference equivalence n={n} rep={rep}");
            Check(sim.Notices-priorNotices==events.Sum(e=>e.Length),"all mandatory events processed");
            if(rep>=0) samples.Add(new{population=n,dense,rep,adaptive,elapsedMs=elapsed,processCpuMs,allocatedBytes=allocated,routineVisits=sim.RoutineVisits-priorVisits,routineDecisions=sim.RoutineDecisions-priorDecisions,routineQueries=sim.RoutineQueries-priorQueries,notices=sim.Notices-priorNotices,sim.PeakRoutineVisits,sim.MaxWakeLatency});
        }
    }
}
File.WriteAllText(Path.Combine(dir,"samples.json"),JsonSerializer.Serialize(samples,new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine($"{assertions} assertions; {samples.Count} measured samples");
Console.WriteLine("PASS ALL");
