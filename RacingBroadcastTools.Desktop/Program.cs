using System.Globalization;
using System.Windows.Forms;
using RacingBroadcastTools.Desktop.Hosting;
using RacingBroadcastTools.Desktop.Shell;
using WinFormsApplication = System.Windows.Forms.Application;

namespace RacingBroadcastTools.Desktop;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;

        WinFormsApplication.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        WinFormsApplication.EnableVisualStyles();
        WinFormsApplication.SetCompatibleTextRenderingDefault(false);

        WebApplication web;
        try
        {
            web = DesktopWebHost.Build(args);
        }
        catch (Exception ex)
        {
            ShowStartupError(ex);
            return;
        }

        var services = web.Services;
        using var mainForm = new MainForm(services.GetRequiredService<IWebViewEnvironmentProvider>());
        services.GetRequiredService<UiDispatcher>().Attach(SynchronizationContext.Current!);

        try
        {
            Task.Run(() => web.StartAsync()).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            ShowStartupError(ex);
            return;
        }

        var overlayController = services.GetRequiredService<OverlayWindowController>();
        overlayController.Start();

        WinFormsApplication.Run(mainForm);

        overlayController.Dispose();
        Task.Run(async () =>
        {
            await web.StopAsync(TimeSpan.FromSeconds(3));
            await web.DisposeAsync();
        }).Wait(TimeSpan.FromSeconds(5));
    }

    private static void ShowStartupError(Exception ex) =>
        MessageBox.Show($"Racing Broadcast Tools could not start.\n\n{ex.Message}", "Racing Broadcast Tools", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
