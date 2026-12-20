namespace PersistenceFeasibility;

// Contracts are immutable-by-convention detached owner exports; visibility is confined to this experiment.
public sealed record Receipt(int Id, string Kind, int Amount, int Bonus);
public sealed record TerrainState(int Version, int Tick, int Seed, byte[] Cells);
public sealed record HuntState(int Version, int Tick, int Unbanked, int Banked, int Gate, string? Ending,
    int[] Offers, int Choice, int[] Cards, int Rng, int[] SettledIds);
public sealed record ProgressState(int Version, int Tick, int Materials, int Xp, Receipt[] Receipts);
public sealed record KernelState(int Version, int Tick, int[] Pending);
public sealed record Snapshot(TerrainState Terrain, HuntState Hunt, ProgressState Progress, KernelState Kernel)
{
    public int Tick => Kernel.Tick;
    public int Critical => Progress.Receipts.Length;
    public void Validate()
    {
        if (Terrain is null || Hunt is null || Progress is null || Kernel is null)
            throw new InvalidDataException("missing owner contract");
        if (Terrain.Version != 1 || Hunt.Version != 1 || Progress.Version != 1 || Kernel.Version != 1)
            throw new IncompatibleException("unsupported owner contract");
        if (Tick < 0 || Terrain.Tick != Tick || Hunt.Tick != Tick || Progress.Tick != Tick)
            throw new InvalidDataException("owner ticks disagree");
        if (Terrain.Cells is null || Terrain.Cells.Length is < 1 or > 1_000_000 || Terrain.Cells.Any(x => x > 3))
            throw new InvalidDataException("invalid voxel cells");
        if (Kernel.Pending is null || Kernel.Pending.Any(x => x < 0 || x >= Terrain.Cells.Length))
            throw new InvalidDataException("invalid pending action");
        if (Hunt.Offers is null || Hunt.Cards is null || Hunt.SettledIds is null || Progress.Receipts is null ||
            Hunt.Unbanked < 0 || Hunt.Banked < 0 || Hunt.Gate < 0 || Hunt.Rng < 0 || Progress.Materials < 0 || Progress.Xp < 0)
            throw new InvalidDataException("invalid reward or hunt state");
        if (Hunt.Offers.Length != (Hunt.Gate == 0 ? 0 : 3) || Hunt.Offers.Any(x => x < 0) ||
            Hunt.Choice < -1 || Hunt.Choice >= Hunt.Offers.Length || Hunt.Cards.Any(x => x < 0) || (Hunt.Ending is null && Hunt.Cards.Length != Math.Max(0,Hunt.Gate-(Hunt.Choice < 0 ? 1 : 0))) ||
            (Hunt.Ending is not null && (Hunt.Cards.Length != 0 || Hunt.Unbanked != 0)))
            throw new InvalidDataException("invalid gate/ending state");
        if(Hunt.Ending is null && Hunt.Choice>=0 && Hunt.Cards[^1]!=Hunt.Offers[Hunt.Choice]) throw new InvalidDataException("card choice mismatch");
        var receipts = Progress.Receipts;
        if (receipts.Any(r => r is null || r.Id <= 0 || r.Amount < 0 || r.Bonus < 0 || r.Bonus > r.Amount || (r.Kind != "victory" && r.Bonus != 0) || r.Kind is not ("gate" or "victory" or "deposit" or "death" or "abandon")) ||
            receipts.Select(r => r.Id).Distinct().Count() != receipts.Length ||
            !Hunt.SettledIds.SequenceEqual(receipts.Select(r => r.Id)) ||
            receipts.Sum(r => (long)r.Amount) != Progress.Materials || Hunt.Banked != Progress.Materials ||
            receipts.Count(r => r.Kind == "gate") != Hunt.Gate ||
            receipts.Count(r => r.Kind is "victory" or "death" or "abandon") != (Hunt.Ending is null ? 0 : 1) ||
            (Hunt.Ending is not null && (receipts.Length==0 || receipts[^1].Kind!=Hunt.Ending)) ||
            receipts.Any(r=>r.Kind is "death" or "abandon" && r.Amount!=0))
            throw new InvalidDataException("incoherent settlement owners");
    }
}

public sealed class IncompatibleException(string message) : Exception(message) {}

internal sealed class TerrainOwner
{
    private byte[] cells;
    private readonly int seed;
    private int tick;
    public static byte Initial(int seed, int index) => (byte)(unchecked((uint)seed * 1664525u + (uint)index * 1013904223u) >> 30);
    public TerrainOwner(int seed, int count) { this.seed = seed; cells = Enumerable.Range(0,count).Select(i=>Initial(seed,i)).ToArray(); }
    public TerrainOwner(TerrainState s) { seed=s.Seed; tick=s.Tick; cells=(byte[])s.Cells.Clone(); }
    public void Mutate(int index) => cells[index] = (byte)((cells[index]+1)%4);
    public void CommitTick(int next) => tick=next;
    public TerrainState Export() => new(1,tick,seed,(byte[])cells.Clone());
}
internal sealed class HuntOwner
{
    private HuntState state;
    public HuntOwner(int seed) => state = new(1,0,0,0,0,null,[],-1,[],seed & int.MaxValue,[]);
    public HuntOwner(HuntState s) => state=s with {Offers=(int[])s.Offers.Clone(), Cards=(int[])s.Cards.Clone(), SettledIds=(int[])s.SettledIds.Clone()};
    public bool IsEnded => state.Ending is not null;
    public void Gather() { if (state.Ending is null) state=state with {Unbanked=checked(state.Unbanked+1)}; }
    public int Prepare(string kind, int bonus)
    {
        if (state.Ending is not null || (kind != "victory" && bonus != 0) || bonus < 0 ||
            (kind == "gate" && state.Gate > 0 && state.Choice < 0) || kind is not ("gate" or "victory" or "deposit" or "death" or "abandon"))
            throw new InvalidOperationException("invalid settlement request");
        return kind is "death" or "abandon"?0:checked(state.Unbanked+bonus);
    }
    public void Apply(Receipt receipt)
    {
        var s=state;
        if(receipt.Kind=="gate")
        {
            int rng=unchecked(s.Rng * 1103515245 + 12345) & int.MaxValue;
            s=s with {Gate=s.Gate+1, Rng=rng, Offers=[rng%100,(rng/100)%100,(rng/10000)%100],Choice=-1};
        }
        if(receipt.Kind is "victory" or "death" or "abandon") s=s with {Ending=receipt.Kind,Cards=[]};
        state=s with {Banked=checked(s.Banked+receipt.Amount),Unbanked=0,SettledIds=[..s.SettledIds,receipt.Id]};
    }
    public void Choose(int index)
    {
        if(state.Ending is not null || state.Gate == 0 || state.Choice >= 0 || index < 0 || index >= state.Offers.Length)
            throw new InvalidOperationException("invalid or already committed card choice");
        state=state with {Choice=index,Cards=[..state.Cards,state.Offers[index]]};
    }
    public void CommitTick(int next) => state=state with {Tick=next};
    public HuntState Export() => state with {Offers=(int[])state.Offers.Clone(),Cards=(int[])state.Cards.Clone(),SettledIds=(int[])state.SettledIds.Clone()};
}
internal sealed class ProgressOwner
{
    private ProgressState state=new(1,0,0,0,[]);
    public ProgressOwner() { }
    public ProgressOwner(ProgressState s) => state=s with {Receipts=(Receipt[])s.Receipts.Clone()};
    public Receipt? Find(int id) => state.Receipts.SingleOrDefault(r=>r.Id==id);
    public void ValidateAmount(int amount) { _ = checked(state.Materials+amount); }
    public void Apply(Receipt r) => state=state with {Materials=checked(state.Materials+r.Amount),Receipts=[..state.Receipts,r]};
    public void EarnXp() => state=state with {Xp=checked(state.Xp+1)};
    public void CommitTick(int next) => state=state with {Tick=next};
    public ProgressState Export() => state with {Receipts=(Receipt[])state.Receipts.Clone()};
}

// Single-threaded simulation barrier. Owners never call another owner. Policy and storage are separate.
public sealed class World
{
    private readonly TerrainOwner terrain;
    private readonly HuntOwner hunt;
    private readonly ProgressOwner progress;
    private readonly int count;
    private int tick;
    private bool inStep, failed;
    private int[] pending=[];
    public World(int seed,int count)
    {
        if(count is <1 or >1_000_000) throw new ArgumentOutOfRangeException(nameof(count));
        this.count=count; terrain=new(seed,count); hunt=new(seed); progress=new();
    }
    public World(Snapshot s)
    {
        s.Validate(); count=s.Terrain.Cells.Length; terrain=new(s.Terrain); hunt=new(s.Hunt); progress=new(s.Progress);
        tick=s.Tick; pending=(int[])s.Kernel.Pending.Clone();
    }
    public void Step(int index, Action? midStep=null, bool earn=true)
    {
        if(failed || inStep || hunt.IsEnded || index<0 || index>=count) throw new InvalidOperationException("invalid step");
        inStep=true;
        try
        {
            foreach(int action in pending) terrain.Mutate(action);
            terrain.Mutate(index); midStep?.Invoke();
            if(earn) { hunt.Gather(); progress.EarnXp(); }
            pending=[(index+1)%count]; tick++; terrain.CommitTick(tick); hunt.CommitTick(tick); progress.CommitTick(tick);
        }
        catch { failed=true; throw; }
        finally { inStep=false; }
    }
    public Snapshot Capture()
    {
        if(failed || inStep) throw new InvalidOperationException("capture outside committed barrier");
        var s=new Snapshot(terrain.Export(),hunt.Export(),progress.Export(),new(1,tick,(int[])pending.Clone()));
        s.Validate(); return s;
    }
    // Synthetic game-owned eligibility/provenance; Kernel mediates owner commands. A receipt is the stable operation identity.
    public Receipt Settle(int id,string kind,int bonus=0)
    {
        if(failed || inStep || id<=0) throw new InvalidOperationException("invalid settlement identity/barrier");
        var existing=progress.Find(id);
        if(existing is not null)
        {
            if(existing.Kind != kind || existing.Bonus != bonus) throw new InvalidOperationException("operation identity reused");
            return existing;
        }
        int amount=hunt.Prepare(kind,bonus); progress.ValidateAmount(amount);
        var r=new Receipt(id,kind,amount,bonus); hunt.Apply(r); progress.Apply(r); return r;
    }
    public void Choose(int index) { if(failed || inStep) throw new InvalidOperationException("not a barrier"); hunt.Choose(index); }
}
