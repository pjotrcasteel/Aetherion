using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PersistenceFeasibility;
public enum Representation { Full, Delta }
public sealed record VoxelChange(int Index, byte Value);
public sealed record TerrainPayload(int Version,int Tick,int Seed,int GeneratorVersion,int Count,byte[]? Full,VoxelChange[]? Changes);
public sealed record Envelope(int Format,int Generation,Representation Representation,TerrainPayload Terrain,HuntState Hunt,ProgressState Progress,KernelState Kernel);
public sealed record Decoded(int Generation,Snapshot State);
public static class Codec
{
    private static readonly JsonSerializerOptions Options=new() { UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow, RespectRequiredConstructorParameters=true };
    public static byte[] Protect<T>(T value)
    {
        byte[] body=JsonSerializer.SerializeToUtf8Bytes(value,Options);
        byte[] result=new byte[32+body.Length]; SHA256.HashData(body).CopyTo(result,0); body.CopyTo(result,32); return result;
    }
    public static ReadOnlyMemory<byte> Verify(byte[] data)
    {
        if(data.Length<33 || data.Length>64_000_000 || !CryptographicOperations.FixedTimeEquals(data.AsSpan(0,32),SHA256.HashData(data.AsSpan(32))))
            throw new InvalidDataException("checkpoint integrity failure");
        return data.AsMemory(32);
    }
    public static T DecodeProtected<T>(byte[] bytes) where T:class => JsonSerializer.Deserialize<T>(Verify(bytes).Span,Options) ?? throw new InvalidDataException("null document");
    public static Envelope Build(Snapshot s,int generation,Representation kind)
    {
        s.Validate(); if(generation<1) throw new ArgumentOutOfRangeException(nameof(generation));
        var t=s.Terrain;
        VoxelChange[]? delta=null;
        if(kind==Representation.Delta)
        {
            var changes=new List<VoxelChange>();
            for(int i=0;i<t.Cells.Length;i++) if(t.Cells[i]!=TerrainOwner.Initial(t.Seed,i)) changes.Add(new(i,t.Cells[i]));
            delta=changes.ToArray();
        }
        else if(kind!=Representation.Full) throw new ArgumentOutOfRangeException(nameof(kind));
        return new(1,generation,kind,new(t.Version,t.Tick,t.Seed,1,t.Cells.Length,kind==Representation.Full?t.Cells:null,delta),s.Hunt,s.Progress,s.Kernel);
    }
    public static byte[] Encode(Snapshot s,int generation,Representation kind) => Protect(Build(s,generation,kind));
    public static Decoded Decode(byte[] bytes)
    {
        var body=Verify(bytes);
        using(var doc=JsonDocument.Parse(body))
        {
            if(doc.RootElement.GetProperty("Format").GetInt32()!=1) throw new IncompatibleException("unsupported envelope format");
        }
        var e=JsonSerializer.Deserialize<Envelope>(body.Span,Options) ?? throw new InvalidDataException("null envelope");
        if(e.Generation<1 || e.Terrain is null) throw new InvalidDataException("invalid generation/terrain");
        var t=e.Terrain;
        if(t.GeneratorVersion!=1) throw new IncompatibleException("unsupported generator version");
        if(t.Count is <1 or >1_000_000) throw new InvalidDataException("invalid voxel count");
        byte[] cells;
        if(e.Representation==Representation.Full && t.Full is not null && t.Full.Length==t.Count && t.Changes is null)
            cells=t.Full;
        else if(e.Representation==Representation.Delta && t.Changes is not null && t.Full is null)
        {
            cells=Enumerable.Range(0,t.Count).Select(i=>TerrainOwner.Initial(t.Seed,i)).ToArray();
            int last=-1;
            foreach(var c in t.Changes)
            {
                if(c is null || c.Index<=last || c.Index>=t.Count || c.Value>3 || c.Value==cells[c.Index]) throw new InvalidDataException("invalid canonical delta");
                cells[c.Index]=c.Value; last=c.Index;
            }
        }
        else throw new InvalidDataException("invalid representation");
        var s=new Snapshot(new(t.Version,t.Tick,t.Seed,cells),e.Hunt,e.Progress,e.Kernel); s.Validate();
        return new(e.Generation,s);
    }
    public static string Digest(Snapshot s) => Convert.ToHexString(SHA256.HashData(Encode(s,1,Representation.Full)));
    public static string CriticalDigest(Snapshot s) => Convert.ToHexString(SHA256.HashData(Protect(new {s.Progress.Materials,s.Progress.Xp,s.Progress.Receipts,s.Hunt.Gate,s.Hunt.Ending,s.Hunt.Rng,s.Hunt.Offers,s.Hunt.Choice,s.Hunt.Cards})));
}
