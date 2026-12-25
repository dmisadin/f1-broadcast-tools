using System.Diagnostics;
using Microsoft.AspNetCore.WebUtilities;
using RacingBroadcastTools.Desktop.Frontends;
using RacingBroadcastTools.Desktop.Hosting;

namespace RacingBroadcastTools.Desktop.Shell;

internal sealed class ShellLauncher : BackgroundService
{
    private readonly IFrontendPages pages;
    private readonly IConfiguration configuration;
    private readonly IHostApplicationLifetime lifetime;
    private readonly ILogger<ShellLauncher> logger;

    public ShellLauncher(IFrontendPages pages, IConfiguration configuration, IHostApplicationLifetime lifetime, ILogger<ShellLauncher> logger)
    {
        this.pages = pages;
        this.configuration = configuration;
        this.lifetime = lifetime;
        this.logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Process? shell = null;
        try
        {
            await WaitUntilServerStartedAsync(stoppingToken);
            var shellPages = await pages.GetAsync(stoppingToken);
            var app = DesktopShells.Locate(configuration);

            shell = Start(app, shellPages);
            await shell.WaitForExitAsync(stoppingToken);
            logger.LogInformation("{Shell} exited with code {ExitCode}", app.Name, shell.ExitCode);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "The desktop shell failed");
            ErrorDialog.Show($"Racing Broadcast Tools could not open its windows.\n\n{ex.Message}");
        }
        finally
        {
            Stop(shell);
        }

        lifetime.StopApplication();
    }

    private Task WaitUntilServerStartedAsync(CancellationToken stoppingToken)
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        lifetime.ApplicationStarted.Register(() => started.TrySetResult());
        return started.Task.WaitAsync(stoppingToken);
    }

    private Process Start(IShellApp app, ShellPages shellPages)
    {
        var startInfo = app.CreateStartInfo();
        startInfo.UseShellExecute = false;
        startInfo.CreateNoWindow = true;
        startInfo.RedirectStandardOutput = true;
        startInfo.RedirectStandardError = true;
        var mainUrl = QueryHelpers.AddQueryString(shellPages.MainUrl, "shell", app.Name);
        startInfo.ArgumentList.Add($"--rbt-main-url={mainUrl}");
        startInfo.ArgumentList.Add($"--rbt-overlay-url={shellPages.OverlayUrl}");
        startInfo.ArgumentList.Add($"--rbt-layout-socket={shellPages.LayoutSocketUrl}");
        startInfo.ArgumentList.Add($"--rbt-parent-pid={Environment.ProcessId}");

        logger.LogInformation("Starting {Shell} for {MainUrl}", app.Name, mainUrl);
        var process = Process.Start(startInfo) ?? throw new InvalidOperationException($"{app.Name} did not start.");
        var prefix = app.Name.ToLowerInvariant();
        process.OutputDataReceived += (_, args) => Log(prefix, args.Data);
        process.ErrorDataReceived += (_, args) => Log(prefix, args.Data);
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();
        return process;
    }

    private void Log(string prefix, string? line)
    {
        if (!string.IsNullOrWhiteSpace(line))
            logger.LogInformation("[{Prefix}] {Line}", prefix, line);
    }

    private static void Stop(Process? process)
    {
        if (process is null)
            return;

        ProcessTree.Kill(process);
        process.Dispose();
    }
}
