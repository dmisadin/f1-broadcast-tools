using Microsoft.Web.WebView2.Core;

namespace RacingBroadcastTools.Desktop.Shell;

public interface IWebViewEnvironmentProvider
{
    Task<CoreWebView2Environment> GetAsync();
}

internal sealed class WebViewEnvironmentProvider : IWebViewEnvironmentProvider
{
    private static readonly string UserDataFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "RacingBroadcastTools",
        "Desktop",
        "WebView2");

    private Task<CoreWebView2Environment>? environment;

    public Task<CoreWebView2Environment> GetAsync() =>
        environment ??= CoreWebView2Environment.CreateAsync(browserExecutableFolder: null, userDataFolder: UserDataFolder);
}
