using Android.App;
using Android.OS;
using Android.Util;
using Android.Widget;
using Aetherion.Experiments.Runtime;

namespace Aetherion.Experiments.AndroidHost;

[Activity(Name = "org.aetherion.runtimeprobe.MainActivity", MainLauncher = true, Exported = true, Label = "Aetherion runtime probe")]
public sealed class MainActivity : Activity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        var status = new TextView(this) { Text = "Running native C# simulation…" };
        SetContentView(status);
        _ = Task.Run(() =>
        {
            try
            {
                var result = RuntimeProbe.Run();
                foreach (var line in result.Split('\n'))
                {
                    Log.Info("AETH_RUNTIME", line);
                }

                Log.Info("AETH_RUNTIME", "PASS");
                RunOnUiThread(() => status.Text = "PASS — native C# runtime\n" + result);
            }
            catch (Exception ex)
            {
                Log.Error("AETH_RUNTIME", "FAIL: " + ex);
                RunOnUiThread(() => status.Text = "FAIL — see runtime log");
            }
        });
    }
}
