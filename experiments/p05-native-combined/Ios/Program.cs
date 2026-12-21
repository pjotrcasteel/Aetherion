using Foundation;
using UIKit;

UIApplication.Main(args,null,typeof(Aetherion.Experimental.NativeIos.AppDelegate));
namespace Aetherion.Experimental.NativeIos
{
    [Register("NativeCombinedAppDelegate")]
    public sealed class AppDelegate:UIApplicationDelegate
    {
        public override bool FinishedLaunching(UIApplication application,NSDictionary? launchOptions)=>true;
    }
}
