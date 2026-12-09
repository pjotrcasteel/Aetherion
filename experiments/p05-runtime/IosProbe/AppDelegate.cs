using Foundation;
using UIKit;

namespace Aetherion.Experiments.IosHost;

[Register("AppDelegate")]
public sealed class AppDelegate : UIApplicationDelegate
{
    public override bool FinishedLaunching(UIApplication application, NSDictionary? launchOptions)
    {
        return true;
    }
}
