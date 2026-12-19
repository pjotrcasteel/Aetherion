namespace CreatureFeasibility;

public enum Profile { Grazer, Predator, Territorial }
public enum Relevance { Dormant, Reduced, Detailed }
public enum Intention { Graze, Patrol, Rest, Flee, Pursue, Investigate, Replan, Defend, Evade }
public enum Signal { ThreatSeen, ThreatLost, Disturbance, RouteBlocked, Hazard, Encounter, Approach, Quiet }
public readonly record struct Notice(int Id, Signal Kind, int Position);
public sealed class Creature(int id, Profile profile)
{
    public int Id { get; } = id;
    public Profile Profile { get; } = profile;
    public int Position { get; private set; }
    public int? LastObservation { get; private set; }
    public bool ThreatVisible { get; private set; }
    public Relevance Relevance { get; private set; } = Relevance.Dormant;
    public Intention Intention { get; private set; } = Intention.Rest;
    public int Consequences { get; private set; }
    public int? ActivatedAt { get; private set; }
    private Signal? urgentSource;
    private bool hazardActive, encounterActive;
    public int? RetainedTarget { get; private set; }
    public bool Urgent { get; private set; }
    public void Observe(Notice n, int tick)
    {
        if (n.Id != Id) throw new InvalidOperationException("misrouted observation");
        if (n.Kind != Signal.Quiet && Relevance != Relevance.Detailed) ActivatedAt = tick;
        switch(n.Kind)
        {
            case Signal.ThreatSeen:
                ThreatVisible = true; LastObservation = n.Position; RetainedTarget = n.Position;
                if (urgentSource is Signal.Hazard or Signal.Encounter) break;
                Urgent = true; urgentSource = Signal.ThreatSeen;
                Intention = Profile == Profile.Predator ? Intention.Pursue : Profile == Profile.Territorial ? Intention.Defend : Intention.Flee;
                Relevance = Relevance.Detailed; break;
            case Signal.ThreatLost:
                ThreatVisible = false;
                if (urgentSource == Signal.ThreatSeen) { Urgent = false; urgentSource = null; Intention = Intention.Investigate; }
                Relevance = Relevance.Detailed; break;
            case Signal.Disturbance:
                LastObservation = n.Position; RetainedTarget = n.Position;
                if (!Urgent) Intention = Profile == Profile.Grazer ? Intention.Flee : Intention.Investigate;
                Relevance = Relevance.Detailed; break;
            case Signal.RouteBlocked:
                if (!Urgent) Intention = Intention.Replan;
                Relevance = Relevance.Detailed; Consequences++; break;
            case Signal.Hazard:
                hazardActive = true; Urgent = true; urgentSource = Signal.Hazard; Intention = Intention.Evade; Relevance = Relevance.Detailed; Consequences++; break;
            case Signal.Encounter:
                encounterActive = true; Urgent = true;
                if (!hazardActive) { urgentSource = Signal.Encounter; Intention = Intention.Defend; } Relevance = Relevance.Detailed; Consequences++; break;
            case Signal.Approach:
                Relevance = Relevance.Detailed; Routine(); break;
            case Signal.Quiet:
                Urgent = false; hazardActive = false; encounterActive = false; urgentSource = null; ThreatVisible = false; RetainedTarget = null;
                Relevance = Relevance.Reduced;
                Intention = RoutineIntention(); break;
            default: throw new ArgumentOutOfRangeException(nameof(n));
        }
        Routine();
    }
    private Intention RoutineIntention() => Profile == Profile.Grazer ? Intention.Graze : Intention.Patrol;
    // Routine evaluation must not erase a retained response before an explicit resolution observation.
    public void Routine()
    {
        if (Intention == Intention.Rest && Relevance != Relevance.Dormant) Intention = RoutineIntention();
    }
    // A movement observation is authoritative input, not a navigation or physics calculation.
    public void PositionObserved(int position) => Position = position;
    public string Snapshot() => $"{Id}|{Profile}|{Position}|{LastObservation}|{ThreatVisible}|{Relevance}|{Intention}|{Consequences}|{RetainedTarget}|{Urgent}|{ActivatedAt}|{urgentSource}|{hazardActive}|{encounterActive}";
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
    public int Tick { get; private set; }
    public Creature At(int id) => creatures[id];
    public Simulation(int count, bool adaptive, int budget)
    {
        if (count < 1 || budget < 1) throw new ArgumentOutOfRangeException();
        this.adaptive = adaptive; this.budget = budget;
        creatures = Enumerable.Range(0,count).Select(id=>new Creature(id,(Profile)(id%3))).ToArray();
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
                (c.Relevance == Relevance.Reduced && ((Tick / Math.Max(1,(creatures.Length+budget-1)/budget)) + id)%4 == 0);
            if (due) { c.Routine(); RoutineDecisions++; }
            if(adaptive) cursor=(cursor+1)%creatures.Length;
        }
        Tick++;
    }
    public string Snapshot() => string.Join("\n",creatures.Select(c=>c.Snapshot()));
}
