using System.Diagnostics;
using RacingBroadcastTools.Desktop.Hosting;

namespace RacingBroadcastTools.Desktop.Shell;

internal sealed record ElectronApp(string ExecutablePath, string AppPath) : IShellApp
{
    public string Name => "Electron";

    public static ElectronApp Locate(IConfiguration configuration)
    {
        var appPath = configuration["AppPath"] ?? SourceTree.Find(Path.Combine("RacingBroadcastTools.Desktop", "Electron"))
            ?? throw new InvalidOperationException("The Electron shell was not found. Set Desktop:Electron:AppPath.");

        if (!File.Exists(Path.Combine(appPath, "dist", "main.js")))
            throw new InvalidOperationException($"The Electron shell in {appPath} is not built. Build RacingBroadcastTools.Desktop, or run 'npm install' and 'npm run build' there.");

        var executablePath = configuration["ExecutablePath"] ?? InstalledElectron(appPath);
        if (!File.Exists(executablePath))
            throw new InvalidOperationException($"Electron was not found at {executablePath}. Build RacingBroadcastTools.Desktop, or run 'node node_modules/electron/install.js' in {appPath}.");

        return new ElectronApp(executablePath, appPath);
    }

    public ProcessStartInfo CreateStartInfo()
    {
        var startInfo = new ProcessStartInfo(ExecutablePath) { WorkingDirectory = AppPath };
        startInfo.ArgumentList.Add(AppPath);
        return startInfo;
    }

    private static string InstalledElectron(string appPath)
    {
        var package = Path.Combine(appPath, "node_modules", "electron");
        var pathFile = Path.Combine(package, "path.txt");
        var executable = File.Exists(pathFile)
            ? File.ReadAllText(pathFile).Trim()
            : OperatingSystem.IsWindows() ? "electron.exe" : "electron";

        return Path.Combine(package, "dist", executable);
    }
}
