using RacingBroadcastTools.Desktop.Frontends.Angular;
using RacingBroadcastTools.Desktop.Frontends.Blazor;

namespace RacingBroadcastTools.Desktop.Frontends;

public enum DesktopFrontendKind
{
    Blazor,
    Angular,
}

public static class DesktopFrontends
{
    public const string ConfigurationKey = "Desktop:Frontend";

    public static IDesktopFrontend Create(IConfiguration configuration) =>
        configuration.GetValue(ConfigurationKey, DesktopFrontendKind.Blazor) switch
        {
            DesktopFrontendKind.Angular => new AngularFrontend(configuration.GetSection("Desktop:Angular")),
            _ => new BlazorFrontend(),
        };

    public static string LayoutSocketUrl(string serverUrl) =>
        $"{serverUrl.Replace("http", "ws", StringComparison.OrdinalIgnoreCase)}/ws/overlay-layout";
}
