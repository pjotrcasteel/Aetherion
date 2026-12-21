using Foundation;
using UIKit;
using CoreGraphics;
using Metal;
using MetalKit;
using Aetherion.Experiments.Combined;

namespace Aetherion.Experimental.NativeIos;

[Register("NativeCombinedSceneDelegate")]
public sealed class SceneDelegate:UIWindowSceneDelegate
{
    private readonly NativeDiagnostic diagnostic=new();
    private MTKView? surface;
    private MetalRenderer? renderer;
    private UILabel? label;
    private UIViewController? controller;
    private bool smokeExported;
    public override UIWindow? Window {get;set;}
    public override void WillConnect(UIScene scene,UISceneSession session,UISceneConnectionOptions connectionOptions)
    {
        if(scene is not UIWindowScene windowScene)return;
        controller=new UIViewController();var root=new UIView{BackgroundColor=UIColor.Black};controller.View=root;
        label=new UILabel{Text="Aetherion P05.9 — native Metal\nFive-minute collection; touch stage and background/resume.",Lines=0,TextColor=UIColor.White};
        var export=UIButton.FromType(UIButtonType.System);export.SetTitle("Export local evidence",UIControlState.Normal);export.TouchUpInside+=(_,_)=>Export(export);
        var stack=new UIStackView(new UIView[]{label,export}){Axis=UILayoutConstraintAxis.Vertical,Spacing=8,TranslatesAutoresizingMaskIntoConstraints=false};
        root.AddSubview(stack);var safe=root.SafeAreaLayoutGuide;
        NSLayoutConstraint.ActivateConstraints([stack.TopAnchor.ConstraintEqualTo(safe.TopAnchor,8),stack.BottomAnchor.ConstraintEqualTo(safe.BottomAnchor,-8),stack.LeadingAnchor.ConstraintEqualTo(safe.LeadingAnchor,8),stack.TrailingAnchor.ConstraintEqualTo(safe.TrailingAnchor,-8)]);
        try
        {
            var device=MTLDevice.SystemDefault??throw new InvalidOperationException("Metal unavailable");
            surface=new MTKView(CGRect.Empty,device){PreferredFramesPerSecond=60,Paused=true,EnableSetNeedsDisplay=false,ColorPixelFormat=MTLPixelFormat.BGRA8Unorm,ClearColor=new MTLClearColor(24/255.0,40/255.0,44/255.0,1)};
            renderer=new MetalRenderer(device,surface,diagnostic,Status);surface.Delegate=renderer;
            surface.UserInteractionEnabled=true;UITapGestureRecognizer? tap=null;
            tap=new UITapGestureRecognizer(()=>{if(surface.Bounds.Width>0&&surface.Bounds.Height>0){var point=tap!.LocationInView(surface);diagnostic.Touch(Math.Clamp((float)(point.X/surface.Bounds.Width),0f,1f),Math.Clamp((float)(point.Y/surface.Bounds.Height),0f,1f),"touch");}});
            surface.AddGestureRecognizer(tap);stack.AddArrangedSubview(surface);
            label.SetContentHuggingPriority(1000f,UILayoutConstraintAxis.Vertical);export.SetContentHuggingPriority(1000f,UILayoutConstraintAxis.Vertical);
        }
        catch(Exception ex){diagnostic.Fail("Metal setup: "+ex.Message);Status(diagnostic.Status());}
        Window=new UIWindow(windowScene){RootViewController=controller};Window.MakeKeyAndVisible();
    }
    public override void DidBecomeActive(UIScene scene){diagnostic.Resume("iOS scene didBecomeActive");if(surface is not null&&!diagnostic.Status().Paused)surface.Paused=false;}
    public override void WillResignActive(UIScene scene){if(surface is not null)surface.Paused=true;diagnostic.Pause("iOS scene willResignActive");Status(diagnostic.Status());}
    public override void DidEnterBackground(UIScene scene){if(surface is not null)surface.Paused=true;diagnostic.Pause("iOS scene didEnterBackground");diagnostic.MarkBackground("iOS scene didEnterBackground");}
    public override void DidDisconnect(UIScene scene){if(surface is not null)surface.Paused=true;diagnostic.Pause("iOS scene didDisconnect");}
    private void Status(NativeStatus s)=>label?.BeginInvokeOnMainThread(()=>
    {
        if(!smokeExported&&s.ActiveUs>=3_000_000&&NSProcessInfo.ProcessInfo.Arguments.Contains("--native-smoke"))
        {
            smokeExported=true;
            try{WriteReport("native-smoke.json");}catch(Exception ex){diagnostic.Fail("Smoke export: "+ex.Message);}
        }
        if(label is not null)label.Text=$"Aetherion P05.9 — Metal\nTick {s.Tick} · profile {s.Profile}/2 · {s.ActiveUs/1_000_000}/300 s · debt {s.DebtUs} µs\nDestroyed {s.Destroyed} · "+(s.Error is not null?"FAILED: "+s.Error:s.Completed?"COLLECTION COMPLETE — export (not acceptance)":s.Paused?"Paused":"Running");
    });
    private string WriteReport(string name)
    {
        var bytes=diagnostic.Export(NativeDiagnostic.SourceSha(typeof(SceneDelegate).Assembly),"ios",UIDevice.CurrentDevice.Model,UIDevice.CurrentDevice.SystemVersion,renderer?.RendererDescription??"Metal unavailable");
        var folder=Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);if(string.IsNullOrEmpty(folder))throw new IOException("Documents unavailable");Directory.CreateDirectory(folder);
        var path=Path.Combine(folder,name);File.WriteAllBytes(path+".tmp",bytes);File.Move(path+".tmp",path,true);return path;
    }
    private void Export(UIButton button)
    {
        try
        {
            var path=WriteReport("aetherion-p059-native-ios.json");
            var share=new UIActivityViewController(new NSObject[]{NSUrl.FromFilename(path)},null);if(share.PopoverPresentationController is { } popover){popover.SourceView=button;popover.SourceRect=button.Bounds;}controller!.PresentViewController(share,true,null);
        }
        catch(Exception ex){if(label is not null)label.Text="Export failed: "+ex.Message;}
    }
}
