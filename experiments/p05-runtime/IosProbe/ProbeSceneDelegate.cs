using Foundation;
using UIKit;
using Aetherion.Experiments.Runtime;

namespace Aetherion.Experiments.IosHost;

[Register("ProbeSceneDelegate")]
public sealed class ProbeSceneDelegate : UIWindowSceneDelegate
{
    private static int started;

    public override UIWindow? Window { get; set; }

    public override void WillConnect(UIScene scene, UISceneSession session, UISceneConnectionOptions connectionOptions)
    {
        if (scene is not UIWindowScene windowScene)
        {
            return;
        }

        var controller = new UIViewController();
        var label = new UILabel { Text = "Running native C# simulation…", TextAlignment = UITextAlignment.Center, Lines = 0 };
        controller.View = label;
        Window = new UIWindow(windowScene) { RootViewController = controller };
        Window.MakeKeyAndVisible();

        if (Interlocked.Exchange(ref started, 1) != 0)
        {
            return;
        }

        _ = Task.Run(() =>
        {
            try
            {
                var result = RuntimeProbe.Run();
                Publish(result + "\nPASS\n");
                label.BeginInvokeOnMainThread(() => label.Text = "PASS — native C# simulation");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
                Publish("FAIL: " + ex + "\n");
                label.BeginInvokeOnMainThread(() => label.Text = "FAIL — see runtime evidence");
            }
        });
    }

    private static void Publish(string content)
    {
        var documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        if (string.IsNullOrEmpty(documents))
        {
            throw new InvalidOperationException("App documents directory unavailable.");
        }

        Directory.CreateDirectory(documents);
        var destination = Path.Combine(documents, "runtime-result.txt");
        var temporary = destination + ".tmp";
        File.WriteAllText(temporary, content);
        File.Move(temporary, destination, overwrite: true);
    }
}
