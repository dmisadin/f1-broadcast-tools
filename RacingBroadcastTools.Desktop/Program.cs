using System.Globalization;
using RacingBroadcastTools.Desktop.Hosting;

namespace RacingBroadcastTools.Desktop;

internal static class Program
{
    private const string HeadlessSwitch = "--headless";

    private static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;

        var headless = args.Contains(HeadlessSwitch, StringComparer.OrdinalIgnoreCase);
        var hostArgs = args.Where(arg => !string.Equals(arg, HeadlessSwitch, StringComparison.OrdinalIgnoreCase)).ToArray();

        try
        {
            using var web = DesktopWebHost.Build(hostArgs, launchShell: !headless);
            web.Run();
            return 0;
        }
        catch (Exception ex)
        {
            var message = $"Racing Broadcast Tools could not start.\n\n{ex.Message}";
            if (headless)
                Console.Error.WriteLine(message);
            else
                ErrorDialog.Show(message);

            return 1;
        }
    }
}
