using System.Diagnostics;
using RacingBroadcastTools.Desktop.Hosting;

namespace RacingBroadcastTools.Desktop.Shell;

internal sealed record TauriApp(string ExecutablePath) : IShellApp
{
    private const string ExecutableName = "racing-broadcast-tools-shell";
    private static readonly string[] CargoProfiles = ["release", "debug"];

    public string Name => "Tauri";

    public static TauriApp Locate(IConfiguration configuration)
    {
        var executablePath = configuration["ExecutablePath"] ?? BuiltExecutable()
            ?? throw new InvalidOperationException("The Tauri shell is not built. Install Rust and build RacingBroadcastTools.Desktop, run 'cargo build' in RacingBroadcastTools.Desktop/Tauri, or set Desktop:Tauri:ExecutablePath.");

        if (!File.Exists(executablePath))
            throw new InvalidOperationException($"The Tauri shell was not found at {executablePath}.");

        return new TauriApp(executablePath);
    }

    public ProcessStartInfo CreateStartInfo() =>
        new(ExecutablePath) { WorkingDirectory = Path.GetDirectoryName(ExecutablePath) };

    private static string? BuiltExecutable()
    {
        var target = SourceTree.Find(Path.Combine("RacingBroadcastTools.Desktop", "Tauri", "target"));
        if (target is null)
            return null;

        var fileName = OperatingSystem.IsWindows() ? $"{ExecutableName}.exe" : ExecutableName;
        return CargoProfiles
            .Select(profile => Path.Combine(target, profile, fileName))
            .Where(File.Exists)
            .OrderByDescending(File.GetLastWriteTimeUtc)
            .FirstOrDefault();
    }
}
