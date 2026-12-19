namespace CreatureFeasibility;

public enum Relevance { Dormant, Reduced, Detailed }
public enum Intention { Graze, Patrol, Rest, Flee, Pursue, Investigate, Replan, Defend, Evade, SeekShelter, SeekFood }
public enum Signal { ThreatSeen, ThreatLost, Disturbance, RouteBlocked, Hazard, Encounter, Approach, Quiet, SafeDormancy, RoutineCue }
public readonly record struct Notice(int Id, Signal Kind, int Position);
public sealed record BehaviorProfile(string Name, Intention Calm, Intention Threat, Intention Disturbance, bool SeeksFood)
{
    public static BehaviorProfile Grazer { get; } = new("Grazer",Intention.Graze,Intention.Flee,Intention.Flee,true);
    public static BehaviorProfile Predator { get; } = new("Predator",Intention.Patrol,Intention.Pursue,Intention.Investigate,false);
    public static BehaviorProfile Territorial { get; } = new("Territorial",Intention.Patrol,Intention.Defend,Intention.Investigate,false);
    public static BehaviorProfile Default(int id) => (id%3) switch { 0=>Grazer,1=>Predator,_=>Territorial };
}
public sealed class Creature(int id, BehaviorProfile profile)
{
    public int Id { get; } = id;
    public BehaviorProfile Profile { get; } = profile;
    public int Position { get; private set; }
    public int? LastObservation { get; private set; }
    public int? LastThreat { get; private set; }
    public int? HazardTarget { get; private set; }
    public int? EncounterTarget { get; private set; }
    public int? DisturbanceTarget { get; private set; }
    public bool ThreatVisible { get; private set; }
    public Relevance Relevance { get; private set; } = Relevance.Dormant;
    public Intention Intention { get; private set; } = Intention.Rest;
    public int Consequences { get; private set; }
    public int? ActivatedAt { get; private set; }
    private Signal? urgentSource;
    private bool hazardActive, encounterActive;
    private int routineCue;
    public int LastRoutineTick { get; private set; } = -1;
    public int RoutineQueries { get; private set; }
    public int MaxWakeLatency { get; private set; }
    public int? RetainedTarget { get; private set; }
    public bool Urgent { get; private set; }
    public void Observe(Notice n, int tick)
    {
        if (n.Id != Id) throw new InvalidOperationException("misrouted observation");
        if (n.Kind == Signal.RoutineCue) { routineCue = n.Position; return; }
        if (n.Kind == Signal.SafeDormancy)
        {
            if (!Urgent && !ThreatVisible && Relevance == Relevance.Reduced) Relevance = Relevance.Dormant;
            return;
        }
        bool activation = n.Kind != Signal.Quiet && Relevance != Relevance.Detailed;
        if (activation) ActivatedAt = tick;
        switch(n.Kind)
        {
            case Signal.ThreatSeen:
                ThreatVisible = true; LastObservation = n.Position; LastThreat = n.Position;
                if (urgentSource is Signal.Hazard or Signal.Encounter) break;
                RetainedTarget = n.Position;
                Urgent = true; urgentSource = Signal.ThreatSeen;
                Intention = Profile.Threat;
                Relevance = Relevance.Detailed; break;
            case Signal.ThreatLost:
                ThreatVisible = false;
                if (urgentSource == Signal.ThreatSeen) { Urgent = false; urgentSource = null; Intention = Intention.Investigate; }
                Relevance = Relevance.Detailed; break;
            case Signal.Disturbance:
                LastObservation = n.Position; DisturbanceTarget = n.Position;
                if (!Urgent) { RetainedTarget = n.Position; Intention = Profile.Disturbance; }
                Relevance = Relevance.Detailed; break;
            case Signal.RouteBlocked:
                if (!Urgent) Intention = Intention.Replan;
                Relevance = Relevance.Detailed; Consequences++; break;
            case Signal.Hazard:
                hazardActive = true; HazardTarget = n.Position; RetainedTarget = n.Position; Urgent = true; urgentSource = Signal.Hazard; Intention = Intention.Evade; Relevance = Relevance.Detailed; Consequences++; break;
            case Signal.Encounter:
                encounterActive = true; EncounterTarget = n.Position; Urgent = true;
                if (!hazardActive) { RetainedTarget = n.Position; urgentSource = Signal.Encounter; Intention = Intention.Defend; } Relevance = Relevance.Detailed; Consequences++; break;
            case Signal.Approach:
                Relevance = Relevance.Detailed; if (Intention == Intention.Rest) Intention = RoutineIntention(); break;
            case Signal.Quiet:
                Urgent = false; hazardActive = false; encounterActive = false; urgentSource = null; ThreatVisible = false; RetainedTarget = null; HazardTarget = null; EncounterTarget = null;
                Relevance = Relevance.Reduced;
                Intention = RoutineIntention(); break;
            default: throw new ArgumentOutOfRangeException(nameof(n));
        }
        if (activation && Relevance == Relevance.Detailed)
            MaxWakeLatency = Math.Max(MaxWakeLatency, tick - ActivatedAt!.Value);
    }
    private Intention RoutineIntention() => Profile.Calm;
    // Routine evaluation must not erase a retained response before an explicit resolution observation.
    public void Routine(int tick)
    {
        if (Relevance == Relevance.Dormant || Urgent) return;
        if (Intention is not (Intention.Rest or Intention.Graze or Intention.Patrol or Intention.SeekShelter or Intention.SeekFood)) return;
        // A bounded synthetic local observation query: a single supplied cue, never global world state.
        RoutineQueries++; LastRoutineTick = tick;
        Intention = routineCue < 0 ? Intention.SeekShelter :
            routineCue > 0 && Profile.SeeksFood ? Intention.SeekFood : RoutineIntention();
    }
    // A movement observation is authoritative input, not a navigation or physics calculation.
    public void PositionObserved(int position) => Position = position;
    public string Snapshot() => $"{Id}|{Profile}|{Position}|{LastObservation}|{ThreatVisible}|{Relevance}|{Intention}|{Consequences}|{RetainedTarget}|{Urgent}|{ActivatedAt}|{urgentSource}|{hazardActive}|{encounterActive}|{routineCue}|{LastThreat}|{HazardTarget}|{EncounterTarget}|{DisturbanceTarget}";
}
public sealed class Simulation
{
    private readonly Creature[] creatures;
    private readonly bool adaptive;
    private readonly int budget;
    private int cursor;
    public long RoutineVisits { get; private set; }
    public long RoutineDecisions { get; private set; }
    public long Notices { get; private set; }
    public int PeakRoutineVisits { get; private set; }
    public long RoutineQueries => creatures.Sum(c => (long)c.RoutineQueries);
    public int MaxWakeLatency => creatures.Max(c=>c.MaxWakeLatency);
    public int Tick { get; private set; }
    public Creature At(int id) => creatures[id];
    public Simulation(int count, bool adaptive, int budget, Func<int,BehaviorProfile>? profileFor = null)
    {
        if (count < 1 || budget < 1) throw new ArgumentOutOfRangeException();
        this.adaptive = adaptive; this.budget = budget;
        creatures = Enumerable.Range(0,count).Select(id=>new Creature(id,profileFor?.Invoke(id) ?? BehaviorProfile.Default(id))).ToArray();
    }
    public void Step(IReadOnlyList<Notice> observations)
    {
        // Mandatory work is never silently discarded by optional budget. Input order is explicit.
        foreach (var n in observations) { creatures[n.Id].Observe(n, Tick); Notices++; }
        var visits = adaptive ? Math.Min(budget, creatures.Length) : creatures.Length;
        PeakRoutineVisits = Math.Max(PeakRoutineVisits, visits);
        for (int i=0;i<visits;i++)
        {
            int id = adaptive ? cursor : i;
            var c = creatures[id];
            RoutineVisits++;
            bool due = !adaptive || c.Relevance == Relevance.Detailed ||
                (c.Relevance == Relevance.Reduced && (c.LastRoutineTick < 0 || Tick - c.LastRoutineTick >= 4*Math.Max(1,(creatures.Length+budget-1)/budget)));
            if (due) { c.Routine(Tick); RoutineDecisions++; }
            if(adaptive) cursor=(cursor+1)%creatures.Length;
        }
        Tick++;
    }
    public string Snapshot() => string.Join("\n",creatures.Select(c=>c.Snapshot()));
}
