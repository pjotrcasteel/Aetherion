using System.Text.Json;

namespace PersistenceFeasibility;
public enum Fault { None, BeforeWrite, PartialWrite, AfterFlush, BeforePublish, AfterPublish, BeforeFloorPublish, FloorPartialWrite, FloorAfterFlush, FloorBeforeRename, AfterFloorPublish }
public enum RecoveryStatus { NoCheckpoint, Exact, PublishedUnacknowledged, Fallback, Corrupt, Incompatible, UnsafeFallback }
public sealed record Recovery(RecoveryStatus Status, Decoded? Checkpoint, string Detail, int? SlotIndex=null);
public sealed record Floor(int Version,int Generation,int LastPublished,string CriticalDigest);
public sealed class InterruptedException(Fault fault) : IOException(fault.ToString()) {}

// A single-writer, two-generation filesystem candidate. File flush and rename are exercised on the CI host;
// directory fsync / physical power-loss durability are explicitly not established by this managed prototype.
public sealed class Store(string path)
{
    private string FloorPath => Path.Combine(path,"floor");
    public string Slot(int n) => Path.Combine(path,$"slot-{n%2}");
    private static bool IsCorrupt(Exception e) => e is IOException or InvalidDataException or JsonException or InvalidOperationException or ArgumentException or KeyNotFoundException or FormatException or OverflowException;
    public void Initialize()
    {
        Directory.CreateDirectory(path);
        if(Directory.EnumerateFileSystemEntries(path).Any()) throw new InvalidOperationException("refuse to initialize nonempty storage");
        Publish(FloorPath,Codec.Protect(new Floor(1,0,0,"")),Fault.None);
    }
    private Floor ReadFloor()
    {
        var f=Codec.DecodeProtected<Floor>(File.ReadAllBytes(FloorPath));
        if(f.Version!=1) throw new IncompatibleException("unsupported confirmation marker");
        if(f.Generation<0 || f.LastPublished<f.Generation || f.CriticalDigest is null || (f.Generation==0 ? f.CriticalDigest!="" : f.CriticalDigest.Length!=64))
            throw new InvalidDataException("invalid confirmation marker");
        return f;
    }
    private static void Trip(Fault actual,Fault expected) { if(actual==expected) throw new InterruptedException(actual); }
    private static void Publish(string final,byte[] bytes,Fault fault)
    {
        Trip(fault,Fault.BeforeWrite);
        string temp=final+".staged";
        using(var stream=new FileStream(temp,FileMode.Create,FileAccess.Write,FileShare.None))
        {
            if(fault==Fault.PartialWrite) { stream.Write(bytes.AsSpan(0,bytes.Length/2)); stream.Flush(true); Trip(fault,Fault.PartialWrite); }
            stream.Write(bytes); stream.Flush(true);
        }
        Trip(fault,Fault.AfterFlush);
        // Verify exact staged bytes before publication; abandoned staged files are never recovered.
        if(!File.ReadAllBytes(temp).AsSpan().SequenceEqual(bytes)) throw new InvalidDataException("staged write mismatch");
        Codec.Verify(bytes);
        Trip(fault,Fault.BeforePublish);
        File.Move(temp,final,true);
        Trip(fault,Fault.AfterPublish);
    }
    public Recovery Restore()
    {
        Floor floor;
        try { floor=ReadFloor(); }
        catch(IncompatibleException e) { return new(RecoveryStatus.Incompatible,null,e.Message); }
        catch(Exception e) when(IsCorrupt(e)) { return new(RecoveryStatus.Corrupt,null,"confirmation marker: "+e.Message); }
        var candidates=new List<(Decoded Data,int SlotIndex)>();
        var errors=new List<string>();
        bool incompatible=false;
        for(int i=0;i<2;i++)
        {
            if(!File.Exists(Slot(i))) continue;
            try
            {
                var d=Codec.Decode(File.ReadAllBytes(Slot(i)));
                candidates.Add((d,i));
            }
            catch(IncompatibleException e) { incompatible=true; errors.Add(e.Message); }
            catch(Exception e) when(IsCorrupt(e)) { errors.Add(e.Message); }
        }
        // Do not guess whether an unsupported committed generation is safe to replace or roll back.
        if(incompatible) return new(RecoveryStatus.Incompatible,null,string.Join("; ",errors));
        if(candidates.Count==2 && candidates[0].Data.Generation==candidates[1].Data.Generation)
            return new(RecoveryStatus.Corrupt,null,"ambiguous duplicate generation");
        var latestSlot=candidates.OrderByDescending(c=>c.Data.Generation).FirstOrDefault();
        var latest=latestSlot.Data;
        if(latest is null)
            return new(errors.Count>0 || floor.LastPublished>0 ? RecoveryStatus.Corrupt : RecoveryStatus.NoCheckpoint,null,string.Join("; ",errors));
        if(latest.Generation<floor.Generation)
            return new(RecoveryStatus.UnsafeFallback,null,"cannot restore confirmed progression; original files retained");
        if(latest.Generation>floor.LastPublished)
        {
            // Exactly one generation may have been published before marker acknowledgement. Verify that
            // it extends the confirmed state, not merely that the new payload has a valid checksum.
            var acknowledged=candidates.Where(c=>c.Data.Generation<=floor.LastPublished && c.Data.Generation>=floor.Generation).Select(c=>c.Data).SingleOrDefault();
            if(latest.Generation!=floor.LastPublished+1 || (floor.LastPublished>0 &&
               (acknowledged is null || Codec.CriticalDigest(acknowledged.State)!=floor.CriticalDigest || !Extends(acknowledged.State,latest.State))))
                return new(RecoveryStatus.UnsafeFallback,null,"unacknowledged generation lacks a coherent acknowledged predecessor");
            return new(RecoveryStatus.PublishedUnacknowledged,latest,"complete publication; acknowledgement must finish before confirming progress",latestSlot.SlotIndex);
        }
        if(Codec.CriticalDigest(latest.State)!=floor.CriticalDigest)
            return new(RecoveryStatus.UnsafeFallback,null,"confirmed critical state differs; original files retained");
        bool missingExpected=latest.Generation<floor.LastPublished || (latest.Generation>1 && candidates.Count==1);
        bool fallback=errors.Count>0 || missingExpected;
        return new(fallback?RecoveryStatus.Fallback:RecoveryStatus.Exact,latest,fallback?"retained coherent generation; another generation unavailable: "+string.Join("; ",errors):"newest coherent generation",latestSlot.SlotIndex);
    }
    private static bool Extends(Snapshot old,Snapshot state) =>
        state.Tick>=old.Tick && (state.Tick!=old.Tick || (state.Terrain.Cells.SequenceEqual(old.Terrain.Cells) && state.Kernel.Pending.SequenceEqual(old.Kernel.Pending))) && state.Terrain.Seed==old.Terrain.Seed && state.Terrain.Cells.Length==old.Terrain.Cells.Length &&
        state.Progress.Xp>=old.Progress.Xp && state.Progress.Receipts.Take(old.Progress.Receipts.Length).SequenceEqual(old.Progress.Receipts) &&
        state.Hunt.Gate>=old.Hunt.Gate &&
        (old.Hunt.Ending is null || Codec.Digest(old)==Codec.Digest(state)) &&
        (state.Hunt.Gate!=old.Hunt.Gate || (state.Hunt.Offers.SequenceEqual(old.Hunt.Offers) && state.Hunt.Rng==old.Hunt.Rng && (old.Hunt.Choice<0 || state.Hunt.Choice==old.Hunt.Choice))) &&
        (state.Hunt.Ending is not null || state.Hunt.Cards.Take(old.Hunt.Cards.Length).SequenceEqual(old.Hunt.Cards));
    public int Save(Snapshot state,Representation representation,Fault fault=Fault.None)
    {
        state.Validate();
        var recovered=Restore();
        if(recovered.Status is not (RecoveryStatus.NoCheckpoint or RecoveryStatus.Exact or RecoveryStatus.Fallback or RecoveryStatus.PublishedUnacknowledged))
            throw new InvalidOperationException("storage recovery blocked: "+recovered.Status);
        var previous=recovered.Checkpoint;
        if(previous is not null && !Extends(previous.State,state)) throw new InvalidOperationException("refuse stale/divergent save");
        // Complete acknowledgement of an already-published candidate before overwriting its predecessor.
        if(recovered.Status==RecoveryStatus.PublishedUnacknowledged)
        {
            var priorFloor=ReadFloor(); var unacknowledged=previous!; string digest=Codec.CriticalDigest(unacknowledged.State);
            Publish(FloorPath,Codec.Protect(new Floor(1,digest!=priorFloor.CriticalDigest?unacknowledged.Generation:priorFloor.Generation,unacknowledged.Generation,digest)),Fault.None);
        }
        var floor=ReadFloor(); int generation=checked(Math.Max(previous?.Generation??0,floor.LastPublished)+1);
        string critical=Codec.CriticalDigest(state);
        byte[] bytes=Codec.Encode(state,generation,representation);
        var decoded=Codec.Decode(bytes);
        if(decoded.Generation!=generation || Codec.Digest(decoded.State)!=Codec.Digest(state)) throw new InvalidDataException("encoded state differs");
        // Slot selection preserves the last coherent source even after a missing/corrupt generation.
        Publish(Slot(recovered.SlotIndex is int slot ? 1-slot : 1),bytes,fault);
        // Marker records latest acknowledged publication and protects every changed critical state.
        // A crash before updating it is not an acknowledgement.
        Trip(fault,Fault.BeforeFloorPublish);
        var markerFault=fault switch { Fault.FloorPartialWrite=>Fault.PartialWrite, Fault.FloorAfterFlush=>Fault.AfterFlush, Fault.FloorBeforeRename=>Fault.BeforePublish, _=>Fault.None };
        Publish(FloorPath,Codec.Protect(new Floor(1,critical!=floor.CriticalDigest?generation:floor.Generation,generation,critical)),markerFault);
        Trip(fault,Fault.AfterFloorPublish);
        return generation;
    }
    public long RetainedBytes() => Directory.EnumerateFiles(path).Where(p=>!p.EndsWith(".staged",StringComparison.Ordinal)).Sum(p=>new FileInfo(p).Length);
    public void CleanupStaged() { foreach(string p in Directory.EnumerateFiles(path,"*.staged")) File.Delete(p); }
}
