using RacingBroadcastTools.Desktop.Components;
using RacingBroadcastTools.Desktop.Hosting;

namespace RacingBroadcastTools.Desktop.Frontends.Blazor;

internal sealed class BlazorFrontend : IDesktopFrontend
{
    public string ServerUrl => DesktopEndpoints.BaseUrl;

    public void ConfigureBuilder(WebApplicationBuilder builder)
    {
        builder.WebHost.UseStaticWebAssets();

        builder.Services.AddRazorComponents()
                        .AddInteractiveServerComponents();

        builder.Services.AddBlazorWidgets();
        builder.Services.AddScoped<IClipboardService, BrowserClipboardService>();
        builder.Services.AddSingleton<IFrontendPages, BlazorPages>();
    }

    public void ConfigureApp(WebApplication app)
    {
        app.UseAntiforgery();
        app.MapStaticAssets();
        app.MapRazorComponents<App>()
           .AddInteractiveServerRenderMode();
        app.MapOverlayLayoutSocket();
    }

    private sealed class BlazorPages : IFrontendPages
    {
        public Task<ShellPages> GetAsync(CancellationToken cancellationToken) => Task.FromResult(new ShellPages(
            MainUrl: DesktopEndpoints.Home.ToString(),
            OverlayUrl: $"{DesktopEndpoints.Overlay}?editable=true",
            LayoutSocketUrl: DesktopFrontends.LayoutSocketUrl(DesktopEndpoints.BaseUrl)));
    }
}
