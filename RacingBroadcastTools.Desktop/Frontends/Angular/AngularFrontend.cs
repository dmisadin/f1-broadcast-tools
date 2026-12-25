using Microsoft.Extensions.FileProviders;
using RacingBroadcastTools.Api;
using RacingBroadcastTools.Desktop.Hosting;

namespace RacingBroadcastTools.Desktop.Frontends.Angular;

internal sealed class AngularFrontend : IDesktopFrontend
{
    private const string DefaultServerUrl = "http://localhost:5000";
    private static readonly string BuildOutput = Path.Combine("RacingBroadcastTools.Client", "dist", "racing-broadcast-tools-client", "browser");

    private readonly IConfiguration configuration;

    public AngularFrontend(IConfiguration configuration)
    {
        this.configuration = configuration;
    }

    public string ServerUrl => DefaultServerUrl;

    private string? DevServerUrl => configuration["DevServerUrl"];

    public void ConfigureBuilder(WebApplicationBuilder builder)
    {
        builder.Services.AddApi();
        builder.Services.AddSingleton<IFrontendPages>(provider => new AngularPages(
            ServerUrl,
            DevServerUrl is { } url
                ? new AngularDevServer(url, configuration["ClientPath"], provider.GetRequiredService<ILogger<AngularDevServer>>())
                : null));
    }

    public void ConfigureApp(WebApplication app)
    {
        app.UseApi();

        if (DevServerUrl is null)
            ServeBuildOutput(app);
    }

    private void ServeBuildOutput(WebApplication app)
    {
        var root = configuration["BuildPath"] ?? SourceTree.Find(BuildOutput)
            ?? throw new InvalidOperationException(
                "The Angular build was not found. Run 'ng build' in RacingBroadcastTools.Client, set Desktop:Angular:BuildPath, or set Desktop:Angular:DevServerUrl to use ng serve.");

        var files = new StaticFileOptions { FileProvider = new PhysicalFileProvider(Path.GetFullPath(root)) };
        app.UseStaticFiles(files);
        app.MapFallbackToFile("index.html", files);
    }

    private sealed class AngularPages : IFrontendPages, IDisposable
    {
        private readonly string serverUrl;
        private readonly AngularDevServer? devServer;

        public AngularPages(string serverUrl, AngularDevServer? devServer)
        {
            this.serverUrl = serverUrl;
            this.devServer = devServer;
        }

        public async Task<ShellPages> GetAsync(CancellationToken cancellationToken)
        {
            var pagesUrl = serverUrl;
            if (devServer is not null)
            {
                await devServer.EnsureRunningAsync(cancellationToken);
                pagesUrl = devServer.Url;
            }

            return new ShellPages(
                MainUrl: $"{pagesUrl}/desktop",
                OverlayUrl: $"{pagesUrl}/desktop/overlay?editable=true",
                LayoutSocketUrl: DesktopFrontends.LayoutSocketUrl(serverUrl));
        }

        public void Dispose() => devServer?.Dispose();
    }
}
