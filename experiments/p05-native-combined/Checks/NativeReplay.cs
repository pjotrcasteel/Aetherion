using System.Text.Json;
using Aetherion.Experiments.Combined;

internal sealed record ReplayResult(int Frames,int Submitted,int Tick,long Debt,long ActiveUs,int Touches,bool Completed,string Digest);
internal static class NativeReplay
{
    public static ReplayResult Validate(JsonElement report,string source)
    {
        void Require(bool ok,string detail){if(!ok)throw new InvalidDataException(detail);}
        Require(source.Length==40&&source.All(Uri.IsHexDigit)&&report.GetProperty("source_sha").GetString()==source,"source SHA mismatch/unverified");
        Require(report.GetProperty("schema").GetString()=="native-v1"&&report.GetProperty("platform_claim").GetString()=="unverified_operator_observation","schema or unsupported provenance claim");
        string? platform=report.GetProperty("platform").GetString();Require(platform is "android" or "ios" or "synthetic","unsupported platform");
        Require(report.GetProperty("error").ValueKind==JsonValueKind.Null,"failed host is not replayable as successful observation");
        Require(report.GetProperty("pressure_threshold_us").GetInt32()==NativeDiagnostic.PressureThresholdUs,"pressure threshold mismatch");
        var rows=report.GetProperty("workload_csv").GetString()!.Split('\n',StringSplitOptions.RemoveEmptyEntries).Skip(1).ToArray();
        Require(rows.Length>0&&rows.Length<=72_000,"frame count outside bound");
        var lifecycle=report.GetProperty("lifecycle").EnumerateArray().ToArray();var touches=report.GetProperty("touches").EnumerateArray().ToArray();
        var session=new CombinedSession(true);bool paused=true,reset=true;session.Pause();
        int frame=0,li=0,ti=0,submitted=0;long elapsed=0,lastTimestamp=0;(float X,float Y)? marker=null;
        void Boundary()
        {
            while(li<lifecycle.Length&&lifecycle[li].GetProperty("frame").GetInt32()==frame)
            {
                var e=lifecycle[li++];Require(e.GetProperty("tick").GetInt32()==session.Tick&&e.GetProperty("debt_us").GetInt64()==session.DebtUs,"lifecycle boundary mismatch");
                Require(!string.IsNullOrWhiteSpace(e.GetProperty("reason").GetString()),"missing lifecycle reason");
                long timestamp=e.GetProperty("timestamp_us").GetInt64();Require(timestamp>=lastTimestamp,"nonmonotonic lifecycle");lastTimestamp=timestamp;
                string? type=e.GetProperty("event").GetString();
                if(type=="resume"&&paused){paused=false;reset=true;session.Resume();}
                else if(type=="pause"&&!paused){paused=true;reset=true;session.Pause();}
                else if(type!="background"||!paused)throw new InvalidDataException("invalid lifecycle sequence");
            }
            while(ti<touches.Length&&touches[ti].GetProperty("frame").GetInt32()==frame)
            {
                var t=touches[ti++];float x=t.GetProperty("x").GetSingle(),y=t.GetProperty("y").GetSingle();
                Require(t.GetProperty("tick").GetInt32()==session.Tick&&float.IsFinite(x)&&float.IsFinite(y)&&x>=0&&x<=1&&y>=0&&y<=1&&t.GetProperty("kind").GetString()=="touch","invalid touch boundary");
                // Native collection stores separate frame-boundary touch/lifecycle streams. A touch may have
                // preceded a same-boundary pause; presentation on the next live frame uses the last marker.
                marker=(x,y);
            }
        }
        foreach(var f in report.GetProperty("native_frames").EnumerateArray())
        {
            Boundary();Require(!paused&&frame<rows.Length&&elapsed<NativeDiagnostic.TargetUs,"frame outside active collection");
            int interval=f.GetProperty("interval_us").GetInt32();Require(interval>=0&&interval<=2_000_000&&(!reset||interval==0),"invalid callback or resumed interval");long timestamp=f.GetProperty("timestamp_us").GetInt64();Require(timestamp>=lastTimestamp&&(reset||timestamp-lastTimestamp==interval),"nonmonotonic callback timestamp or interval mismatch");lastTimestamp=timestamp;reset=false;
            elapsed+=interval;bool injected=elapsed/1_000_000%60 is >=20 and <40;
            var r=session.AdvanceCalibrated(interval,injected,NativeDiagnostic.PressureThresholdUs);
            int width=f.GetProperty("width").GetInt32(),height=f.GetProperty("height").GetInt32();Require(width>0&&height>0&&width<=16_384&&height<=16_384,"invalid viewport");
            var geometry=NativeGeometry.Build(r,width,height,marker);var row=rows[frame].Split(',');frame++;
            Require(row.Length==18&&int.Parse(row[0])==frame&&int.Parse(row[1])==r.Tick&&int.Parse(row[2])==interval&&int.Parse(row[3])==r.Sample.Steps&&long.Parse(row[4])==r.DebtUs&&int.Parse(row[5])==(r.Sample.Pressure?1:0)&&int.Parse(row[6])==r.Profile&&int.Parse(row[17])==r.Sample.OptionalCount,"protected workload mismatch");
            Require(f.GetProperty("frame").GetInt32()==frame&&f.GetProperty("tick").GetInt32()==r.Tick&&f.GetProperty("active_us").GetInt64()==elapsed&&f.GetProperty("profile").GetInt32()==r.Profile&&f.GetProperty("debt_us").GetInt64()==r.DebtUs,"native frame mismatch");
            Require(f.GetProperty("injected_pressure").GetBoolean()==injected&&f.GetProperty("cadence_pressure").GetBoolean()==(interval>NativeDiagnostic.PressureThresholdUs)&&f.GetProperty("debt_pressure").GetBoolean()==(r.DebtUs>=FrameClock.TickUs)&&f.GetProperty("absolute_miss_60").GetBoolean()==(interval>16_667)&&f.GetProperty("absolute_miss_30").GetBoolean()==(interval>33_333),"pressure flags mismatch");
            Require(f.GetProperty("vertices").GetInt32()==geometry.VertexCount&&f.GetProperty("geometry_us").GetInt64()>=0&&f.GetProperty("submit_us").GetInt64()>=0,"geometry/timing shape mismatch");
            if(f.GetProperty("submitted").GetBoolean())submitted++;
        }
        Boundary();bool completed=report.GetProperty("completed_5_min").GetBoolean();string digest=session.ProtectedDigest();
        Require(frame==rows.Length&&li==lifecycle.Length&&ti==touches.Length&&elapsed==report.GetProperty("active_elapsed_us").GetInt64()&&digest==report.GetProperty("protected_digest").GetString(),"stream or final protected digest mismatch");
        Require(completed==(elapsed>=NativeDiagnostic.TargetUs)&&elapsed<=NativeDiagnostic.TargetUs+2_000_000&&(!completed||paused),"completion/elapsed mismatch");
        return new(frame,submitted,session.Tick,session.DebtUs,elapsed,ti,completed,digest);
    }
}
