namespace RacingBroadcastTools.Desktop.Shell;

public enum DesktopShellKind
{
    Electron,
}

internal static class DesktopShells
{
    public const string ConfigurationKey = "Desktop:Shell";

    public static IShellApp Locate(IConfiguration configuration) =>
        configuration.GetValue(ConfigurationKey, DesktopShellKind.Electron) switch
        {
            _ => ElectronApp.Locate(configuration.GetSection("Desktop:Electron")),
        };
}
