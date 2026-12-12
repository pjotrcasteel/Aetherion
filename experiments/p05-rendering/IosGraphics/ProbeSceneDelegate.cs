using Foundation;
using UIKit;
using CoreGraphics;

namespace Aetherion.Experiments.IosGraphics;

[Register("ProbeSceneDelegate")]
public sealed class ProbeSceneDelegate : UIWindowSceneDelegate
{
    private static int started;
    public override UIWindow? Window { get; set; }
    public override void WillConnect(UIScene scene,UISceneSession session,UISceneConnectionOptions connectionOptions)
    {
        if(scene is not UIWindowScene windowScene) return;
        var controller=new UIViewController();
        var imageView=new UIImageView { ContentMode=UIViewContentMode.ScaleAspectFit,BackgroundColor=UIColor.Black };
        controller.View=imageView;
        Window=new UIWindow(windowScene) { RootViewController=controller };
        Window.MakeKeyAndVisible();
        if(Interlocked.Exchange(ref started,1)!=0) return;
        var directory=Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        Directory.CreateDirectory(directory);
        void Publish(string content)
        {
            var destination=Path.Combine(directory,"graphics-result.txt");
            File.WriteAllText(destination+".tmp",content);
            File.Move(destination+".tmp",destination,true);
        }
        _=Task.Run(()=>
        {
            try
            {
                var result=MetalProbe.Run(directory);
                imageView.BeginInvokeOnMainThread(()=>
                {
                    try
                    {
                        UIImage Preview(byte[] pixels)
                        {
                            using var space=CGColorSpace.CreateDeviceRGB();
                            using var provider=new CGDataProvider(pixels);
                            using var image=new CGImage(MetalProbe.Width,MetalProbe.Height,8,32,MetalProbe.Width*4,space,
                                (CGBitmapFlags)CGImageAlphaInfo.Last,provider,null,false,CGColorRenderingIntent.Default);
                            return UIImage.FromImage(image);
                        }
                        var lit=Preview(result.Forest);var unlit=Preview(result.Unlit);
                        imageView.Image=lit;
                        imageView.UserInteractionEnabled=true;
                        var enabled=true;
                        imageView.AddGestureRecognizer(new UITapGestureRecognizer(()=>
                        {
                            enabled=!enabled;
                            imageView.Image=enabled?lit:unlit;
                        }));
                        Publish(result.Evidence);
                    }
                    catch(Exception ex) { Publish("FAIL: "+ex); }
                });
            }
            catch(Exception ex) { Publish("FAIL: "+ex); }
        });
    }
}
