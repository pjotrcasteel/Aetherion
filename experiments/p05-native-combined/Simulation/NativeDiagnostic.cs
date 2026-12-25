using System.Diagnostics;
using System.Reflection;
using System.Text.Json;

namespace Aetherion.Experiments.Combined;

public sealed record NativeGeometry(float[] Vertices,int VoxelCount,int OptionalCount)
{
    public const float SourcePixelWorldUnits=1f;
    public const float DiagnosticCameraZoom=8f;
    public int VertexCount=>Vertices.Length/5;
    // Same visible voxel/effect packet as the other diagnostic host; no authority or gameplay in presentation.
    public static NativeGeometry Build(FrameResult report,int width,int height,(float X,float Y)? touch)
    {
        if(width<=0||height<=0)throw new ArgumentOutOfRangeException(nameof(width));
        if(report.Voxels.Length%4!=0||report.Effects.Length%2!=0)throw new InvalidDataException("invalid presentation packet");
        int voxels=report.Voxels.Length/4,effects=report.Effects.Length/2;
        var vertices=new float[(voxels+effects+(touch.HasValue?4:0))*30];int at=0;
        float scale=Math.Min(width/320f,height/160f),ox=(width-320*scale)/2,oy=(height-160*scale)/2;
        void Vertex(float x,float y,float r,float g,float b)
        {
            vertices[at++]=x/width*2-1;vertices[at++]=1-y/height*2;vertices[at++]=r;vertices[at++]=g;vertices[at++]=b;
        }
        void Rect(float x,float y,float w,float h,float r,float g,float b)
        {
            Vertex(x,y,r,g,b);Vertex(x+w,y,r,g,b);Vertex(x,y+h,r,g,b);
            Vertex(x+w,y,r,g,b);Vertex(x+w,y+h,r,g,b);Vertex(x,y+h,r,g,b);
        }
        // Opaque diagnostic particles (not a blend-quality benchmark). Voxel rectangles overwrite effects.
        for(int i=0;i<report.Effects.Length;i+=2)
            Rect(ox+(32+report.Effects[i])*scale,oy+(8+report.Effects[i+1])*scale,scale,scale,0.27f,0.30f,0.25f);
        for(int i=0;i<report.Voxels.Length;i+=4)
        {
            var rgb=report.Voxels[i+3]!=0?(0.86f,0.59f,0.38f):report.Voxels[i+2] switch
            {1=>(0.38f,0.46f,0.42f),2=>(0.67f,0.54f,0.35f),3=>(0.73f,0.63f,0.78f),_=>throw new InvalidDataException("invalid material")};
            float viewScale=SourcePixelWorldUnits*DiagnosticCameraZoom*scale;
            Rect(ox+(12+report.Voxels[i]*SourcePixelWorldUnits)*DiagnosticCameraZoom*scale,
                oy+(144-report.Voxels[i+1]*SourcePixelWorldUnits)*DiagnosticCameraZoom*scale,
                viewScale,viewScale,rgb.Item1,rgb.Item2,rgb.Item3);
        }
        if(touch is { } mark)
        {
            float x=mark.X*width-8,y=mark.Y*height-8;
            Rect(x,y,16,2,0.91f,0.78f,0.53f);Rect(x,y+14,16,2,0.91f,0.78f,0.53f);
            Rect(x,y+2,2,12,0.91f,0.78f,0.53f);Rect(x+14,y+2,2,12,0.91f,0.78f,0.53f);
        }
        return new(vertices,voxels,effects);
    }
}
public sealed record NativeFrame(int Frame,int Tick,long TimestampUs,int IntervalUs,long ActiveUs,int Profile,long DebtUs,bool Injected,bool CadencePressure,bool DebtPressure,bool Miss60,bool Miss30,int Width,int Height,long GeometryUs,long SubmitUs,bool Submitted,int Vertices);
public sealed record NativeStatus(int Tick,int Profile,long ActiveUs,long DebtUs,bool Paused,bool Completed,string? Error,int Destroyed);

// Platform adapters own API submission only. All protected work, clocks, input evidence and export share this synchronized host.
public sealed class NativeDiagnostic
{
    public const long TargetUs=300_000_000;
    public const int PressureThresholdUs=38_333;
    private readonly object gate=new();
    private readonly CombinedSession session=new(true);
    private readonly List<NativeFrame> frames=[];
    private readonly List<(string Event,string Reason,int Frame,int Tick,long Debt,long Timestamp)> lifecycle=[];
    private readonly Func<long> clock;
    private long eventTimestamp;
    private readonly List<(int Frame,int Tick,float X,float Y,string Kind)> touches=[];
    private long? last;
    private long activeUs;
    private bool suspended=true,completed;
    private string? error;
    private int destroyed;
    private (float X,float Y)? touch;
    public NativeDiagnostic(Func<long>? clock=null){this.clock=clock??TimestampUs;session.Pause();}
    public static long TimestampUs()=>Stopwatch.GetElapsedTime(0).Ticks/10;
    private static long Micros(long start)=>(long)(Stopwatch.GetElapsedTime(start).TotalMilliseconds*1000);
    public static string SourceSha(Assembly assembly)=>assembly.GetCustomAttributes<AssemblyMetadataAttribute>().SingleOrDefault(a=>a.Key=="SourceSha")?.Value??"unavailable";
    public NativeStatus Status(){lock(gate)return Snapshot();}
    private NativeStatus Snapshot()=>new(session.Tick,session.Profile,activeUs,session.DebtUs,suspended,completed,error,destroyed);
    public void Resume(string reason)
    {
        lock(gate){if(!suspended||completed||error is not null)return;suspended=false;last=null;session.Resume();RecordLifecycle("resume",reason);}
    }
    public void Pause(string reason)
    {
        lock(gate){if(suspended)return;suspended=true;last=null;session.Pause();RecordLifecycle("pause",reason);}
    }
    private void RecordLifecycle(string kind,string reason)
    {
        eventTimestamp=Math.Max(eventTimestamp,clock());
        lifecycle.Add((kind,reason,session.SampleCount,session.Tick,session.DebtUs,eventTimestamp));
    }
    public void MarkBackground(string reason)
    {
        lock(gate){if(suspended&&!completed&&error is null)RecordLifecycle("background",reason);}
    }
    public void Fail(string reason)
    {
        lock(gate){error??=reason;Pause("failure");}
    }
    public void Touch(float x,float y,string kind)
    {
        if(!float.IsFinite(x)||!float.IsFinite(y)||x<0||x>1||y<0||y>1)throw new ArgumentOutOfRangeException(nameof(x));
        lock(gate){if(suspended||completed||error is not null)return;touch=(x,y);touches.Add((session.SampleCount,session.Tick,x,y,kind));}
    }
    // The delegate returns whether real API submission occurred. No graphics callback is silently counted as a submitted frame.
    public NativeStatus Frame(long timestampUs,int width,int height,Func<NativeGeometry,bool> submit)
    {
        lock(gate)
        {
            if(suspended||completed||error is not null||timestampUs<eventTimestamp)return Snapshot();
            try
            {
                long delta=last.HasValue?timestampUs-last.Value:0;last=timestampUs;
                if(delta<0||delta>2_000_000)throw new InvalidOperationException("callback gap outside valid range; lifecycle missing or stalled host");
                activeUs+=delta;
                bool injected=activeUs/1_000_000%60 is >=20 and <40;
                var r=session.AdvanceCalibrated((int)delta,injected,PressureThresholdUs);destroyed=r.Destroyed;
                long start=Stopwatch.GetTimestamp();var geometry=NativeGeometry.Build(r,width,height,touch);long geometryUs=Micros(start);
                start=Stopwatch.GetTimestamp();bool submitted=submit(geometry);long submitUs=Micros(start);
                frames.Add(new(r.Sample.Frame,r.Tick,timestampUs,(int)delta,activeUs,r.Profile,r.DebtUs,injected,delta>PressureThresholdUs,r.DebtUs>=FrameClock.TickUs,delta>16_667,delta>33_333,width,height,geometryUs,submitUs,submitted,geometry.VertexCount));
                if(activeUs>=TargetUs){completed=true;Pause("collection complete");}
            }
            catch(Exception e){Fail(e.GetType().Name+": "+e.Message);}
            return Snapshot();
        }
    }
    public string ProtectedDigest(){lock(gate)return session.ProtectedDigest();}
    // Explicit fields avoid relying on reflection-based JSON serialization in platform AOT builds.
    public byte[] Export(string sourceSha,string platform,string device,string os,string renderer)
    {
        lock(gate)
        {
            using var stream=new MemoryStream();using(var w=new Utf8JsonWriter(stream))
            {
                w.WriteStartObject();w.WriteString("schema","native-v1");w.WriteString("source_sha",sourceSha);w.WriteString("platform",platform);w.WriteString("platform_claim","unverified_operator_observation");w.WriteString("device",device);w.WriteString("os",os);w.WriteString("renderer",renderer);w.WriteString("utc",DateTimeOffset.UtcNow.ToString("O"));
                w.WriteBoolean("completed_5_min",completed&&error is null);w.WriteNumber("active_elapsed_us",activeUs);w.WriteNumber("pressure_threshold_us",PressureThresholdUs);w.WriteString("error",error);if(error is null)w.WriteString("protected_digest",session.ProtectedDigest());else w.WriteNull("protected_digest");
                w.WriteString("workload_csv",session.SamplesCsv());w.WriteString("simulation_lifecycle_csv",session.LifecycleCsv());
                w.WriteStartArray("native_frames");foreach(var f in frames)
                {
                    w.WriteStartObject();w.WriteNumber("frame",f.Frame);w.WriteNumber("tick",f.Tick);w.WriteNumber("timestamp_us",f.TimestampUs);w.WriteNumber("interval_us",f.IntervalUs);w.WriteNumber("active_us",f.ActiveUs);w.WriteNumber("profile",f.Profile);w.WriteNumber("debt_us",f.DebtUs);w.WriteBoolean("injected_pressure",f.Injected);w.WriteBoolean("cadence_pressure",f.CadencePressure);w.WriteBoolean("debt_pressure",f.DebtPressure);w.WriteBoolean("absolute_miss_60",f.Miss60);w.WriteBoolean("absolute_miss_30",f.Miss30);w.WriteNumber("width",f.Width);w.WriteNumber("height",f.Height);w.WriteNumber("geometry_us",f.GeometryUs);w.WriteNumber("submit_us",f.SubmitUs);w.WriteBoolean("submitted",f.Submitted);w.WriteNumber("vertices",f.Vertices);w.WriteEndObject();
                }w.WriteEndArray();
                w.WriteStartArray("lifecycle");foreach(var e in lifecycle){w.WriteStartObject();w.WriteString("event",e.Event);w.WriteString("reason",e.Reason);w.WriteNumber("frame",e.Frame);w.WriteNumber("tick",e.Tick);w.WriteNumber("debt_us",e.Debt);w.WriteNumber("timestamp_us",e.Timestamp);w.WriteEndObject();}w.WriteEndArray();
                w.WriteStartArray("touches");foreach(var t in touches){w.WriteStartObject();w.WriteNumber("frame",t.Frame);w.WriteNumber("tick",t.Tick);w.WriteNumber("x",t.X);w.WriteNumber("y",t.Y);w.WriteString("kind",t.Kind);w.WriteEndObject();}w.WriteEndArray();w.WriteEndObject();
            }
            return stream.ToArray();
        }
    }
}
