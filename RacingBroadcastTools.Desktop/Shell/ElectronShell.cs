using System.Diagnostics;
using RacingBroadcastTools.Desktop.Frontends;
using RacingBroadcastTools.Desktop.Hosting;

namespace RacingBroadcastTools.Desktop.Shell;

internal sealed class ElectronShell : BackgroundService
{
    private readonly IFrontendPages pages;
    private readonly IConfiguration configuration;
    private readonly IHostApplicationLifetime lifetime;
    private readonly ILogger<ElectronShell> logger;

    public ElectronShell(IFrontendPages pages, IConfiguration configuration, IHostApplicationLifetime lifetime, ILogger<ElectronShell> logger)
    {
        this.pages = pages;
        this.configuration = configuration.GetSection("Desktop:Shell");
        this.lifetime = lifetime;
        this.logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Process? electron = null;
        try
        {
            await WaitUntilServerStartedAsync(stoppingToken);
            var shellPages = await pages.GetAsync(stoppingToken);

            electron = Start(ElectronApp.Locate(configuration), shellPages);
            await electron.WaitForExitAsync(stoppingToken);
            logger.LogInformation("Electron exited with code {ExitCode}", electron.ExitCode);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "The Electron shell failed");
            ErrorDialog.Show($"Racing Broadcast Tools could not open its windows.\n\n{ex.Message}");
        }
        finally
        {
            Stop(electron);
        }

        lifetime.StopApplication();
    }

    private Task WaitUntilServerStartedAsync(CancellationToken stoppingToken)
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        lifetime.ApplicationStarted.Register(() => started.TrySetResult());
        return started.Task.WaitAsync(stoppingToken);
    }

    private Process Start(ElectronApp app, ShellPages shellPages)
    {
        var startInfo = new ProcessStartInfo(app.ExecutablePath)
        {
            WorkingDirectory = app.AppPath,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        startInfo.ArgumentList.Add(app.AppPath);
        startInfo.ArgumentList.Add($"--rbt-main-url={shellPages.MainUrl}");
        startInfo.ArgumentList.Add($"--rbt-overlay-url={shellPages.OverlayUrl}");
        startInfo.ArgumentList.Add($"--rbt-layout-socket={shellPages.LayoutSocketUrl}");
        startInfo.ArgumentList.Add($"--rbt-parent-pid={Environment.ProcessId}");

        logger.LogInformation("Starting Electron for {MainUrl}", shellPages.MainUrl);
        var process = Process.Start(startInfo) ?? throw new InvalidOperationException("Electron did not start.");
        process.OutputDataReceived += (_, args) => Log(args.Data);
        process.ErrorDataReceived += (_, args) => Log(args.Data);
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();
        return process;
    }

    private void Log(string? line)
    {
        if (!string.IsNullOrWhiteSpace(line))
            logger.LogInformation("[electron] {Line}", line);
    }

    private static void Stop(Process? process)
    {
        if (process is null)
            return;

        ProcessTree.Kill(process);
        process.Dispose();
    }
}
