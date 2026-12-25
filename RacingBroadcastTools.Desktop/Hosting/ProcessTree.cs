using System.Diagnostics;

namespace RacingBroadcastTools.Desktop.Hosting;

internal static class ProcessTree
{
    private static readonly TimeSpan KillTimeout = TimeSpan.FromSeconds(5);

    public static void Kill(Process process)
    {
        try
        {
            if (process.HasExited)
                return;

            if (OperatingSystem.IsWindows())
                KillWithTaskkill(process.Id);
            else
                process.Kill(entireProcessTree: true);
        }
        catch (InvalidOperationException)
        {
        }
    }

    private static void KillWithTaskkill(int processId)
    {
        var startInfo = new ProcessStartInfo("taskkill")
        {
            ArgumentList = { "/PID", processId.ToString(), "/T", "/F" },
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };

        using var taskkill = Process.Start(startInfo);
        taskkill?.WaitForExit(KillTimeout);
    }
}
