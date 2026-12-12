using Android.App;
using Android.OS;
using Android.Opengl;
using Android.Views;
using Android.Content.PM;

namespace Aetherion.Experiments.AndroidGraphics;

[Activity(Name = "org.aetherion.graphicsprobe.MainActivity", MainLauncher = true, Exported = true,
    Label = "Aetherion graphics probe", ScreenOrientation = ScreenOrientation.Portrait)]
public sealed class MainActivity : Activity
{
    private GLSurfaceView? surface;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        Window!.AddFlags(WindowManagerFlags.Fullscreen);
        var renderer = new NativeRenderer(Assets!);
        surface = new GLSurfaceView(this);
        surface.SetEGLContextClientVersion(2);
        surface.SetEGLConfigChooser(8,8,8,8,24,0);
        surface.SetRenderer(renderer);
        surface.Touch += (_, args) =>
        {
            if (args.Event?.Action == MotionEventActions.Up)
            {
                surface.QueueEvent(renderer.ToggleScene);
                surface.RequestRender();
            }
            args.Handled = true;
        };
        SetContentView(surface);
    }

    protected override void OnPause()
    {
        surface?.OnPause();
        base.OnPause();
    }

    protected override void OnResume()
    {
        base.OnResume();
        surface?.OnResume();
    }
}
