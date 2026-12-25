namespace RacingBroadcastTools.Desktop.Shell;

public enum DesktopShellKind
{
    Electron,
    Tauri,
}

internal static class DesktopShells
{
    public const string ConfigurationKey = "Desktop:Shell";

    public static IShellApp Locate(IConfiguration configuration) =>
        configuration.GetValue(ConfigurationKey, DesktopShellKind.Electron) switch
        {
            DesktopShellKind.Tauri => TauriApp.Locate(configuration.GetSection("Desktop:Tauri")),
            _ => ElectronApp.Locate(configuration.GetSection("Desktop:Electron")),
        };
}
