using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Opengl;
using Android.Views;
using Android.Widget;
using Aetherion.Experiments.Combined;

namespace Aetherion.Experimental.NativeAndroid;

[Activity(Name="org.aetherion.nativecombined.MainActivity", MainLauncher=true, Exported=true, Label="Aetherion native combined", ScreenOrientation=ScreenOrientation.Portrait)]
public sealed class MainActivity:Activity
{
    private const int ExportRequest=91;
    private readonly NativeDiagnostic diagnostic=new();
    private GLSurfaceView? surface;
    private GlesRenderer? renderer;
    private TextView? label;
    private byte[]? pendingExport;
    private bool smokeExported;
    protected override void OnCreate(Bundle? state)
    {
        base.OnCreate(state);Window!.AddFlags(WindowManagerFlags.KeepScreenOn);
        var root=new LinearLayout(this){Orientation=Orientation.Vertical};
        label=new TextView(this){Text="Aetherion P05.9 — native GLES2\nFive-minute collection; touch stage and background/resume."};
        var export=new Button(this){Text="Export local evidence"};
        export.Click+=(_,_)=>Export();root.AddView(label);root.AddView(export);
        surface=new GLSurfaceView(this);surface.SetEGLContextClientVersion(2);surface.SetEGLConfigChooser(8,8,8,8,0,0);
        renderer=new GlesRenderer(diagnostic,Status);surface.SetRenderer(renderer);
        surface.Touch+=(_,args)=>
        {
            var e=args.Event;
            if(e is not null&&e.Action==MotionEventActions.Down&&surface.Width>0&&surface.Height>0)
                diagnostic.Touch(Math.Clamp(e.GetX()/surface.Width,0f,1f),Math.Clamp(e.GetY()/surface.Height,0f,1f),"touch");
            args.Handled=true;
        };
        root.AddView(surface,new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent,0,1));SetContentView(root);
    }
    private void Status(NativeStatus s)=>RunOnUiThread(()=>
    {
        if(!smokeExported&&s.ActiveUs>=3_000_000&&Intent?.GetBooleanExtra("native-smoke",false)==true)
        {
            smokeExported=true;
            try
            {
                var folder=GetExternalFilesDir(null)?.AbsolutePath??throw new IOException("App external files unavailable");
                var path=Path.Combine(folder,"native-smoke.json");File.WriteAllBytes(path+".tmp",Report());File.Move(path+".tmp",path,true);
            }
            catch(Exception ex){diagnostic.Fail("Smoke export: "+ex.Message);}
        }
        if(surface is not null&&(s.Completed||s.Error is not null))surface.RenderMode=Rendermode.WhenDirty;
        if(label is not null)label.Text=$"Aetherion P05.9 — GLES2\nTick {s.Tick} · profile {s.Profile}/2 · {s.ActiveUs/1_000_000}/300 s · debt {s.DebtUs} µs\nDestroyed {s.Destroyed} · "+(s.Error is not null?"FAILED: "+s.Error:s.Completed?"COLLECTION COMPLETE — export (not acceptance)":s.Paused?"Paused":"Running");
    });
    protected override void OnPause(){diagnostic.Pause("Android activity onPause");surface?.OnPause();base.OnPause();}
    protected override void OnStop(){diagnostic.MarkBackground("Android activity onStop");base.OnStop();}
    protected override void OnResume(){base.OnResume();diagnostic.Resume("Android activity onResume");surface?.OnResume();}
    private byte[] Report()=>diagnostic.Export(NativeDiagnostic.SourceSha(typeof(MainActivity).Assembly),"android",Build.Model??"unknown",Build.VERSION.Release??"unknown",renderer?.Description??"GLES2 unavailable");
    private void Export()
    {
        try
        {
            pendingExport=Report();
            using var intent=new Intent(Intent.ActionCreateDocument);intent.AddCategory(Intent.CategoryOpenable);intent.SetType("application/json");intent.PutExtra(Intent.ExtraTitle,"aetherion-p059-native-android.json");
#pragma warning disable CS0618
            StartActivityForResult(intent,ExportRequest);
#pragma warning restore CS0618
        }
        catch(Exception ex){if(label is not null)label.Text="Export failed: "+ex.Message;}
    }
#pragma warning disable CS0672, CS0618
    protected override void OnActivityResult(int requestCode,Result resultCode,Intent? data)
    {
        base.OnActivityResult(requestCode,resultCode,data);
        if(requestCode!=ExportRequest)return;
        try
        {
            if(resultCode!=Result.Ok||data?.Data is null||pendingExport is null)return;
            using var output=ContentResolver!.OpenOutputStream(data.Data)??throw new IOException("document stream unavailable");output.Write(pendingExport);
            Toast.MakeText(this,"Evidence saved locally",ToastLength.Long)?.Show();
        }
        catch(Exception ex){Toast.MakeText(this,"Export failed: "+ex.Message,ToastLength.Long)?.Show();}
        finally{pendingExport=null;}
    }
#pragma warning restore CS0672, CS0618
}
