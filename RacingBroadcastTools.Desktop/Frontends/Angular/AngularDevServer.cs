using System.Diagnostics;
using RacingBroadcastTools.Desktop.Hosting;

namespace RacingBroadcastTools.Desktop.Frontends.Angular;

internal sealed class AngularDevServer : IDisposable
{
    private const string ClientDirectory = "RacingBroadcastTools.Client";

    private static readonly TimeSpan StartupTimeout = TimeSpan.FromMinutes(2);
    private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(500);
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(2) };

    private readonly string? clientPath;
    private readonly ILogger<AngularDevServer> logger;
    private Process? process;

    public AngularDevServer(string url, string? clientPath, ILogger<AngularDevServer> logger)
    {
        Url = url.TrimEnd('/');
        this.clientPath = clientPath;
        this.logger = logger;
    }

    public string Url { get; }

    public async Task EnsureRunningAsync(CancellationToken cancellationToken)
    {
        if (await IsReachableAsync(cancellationToken))
        {
            logger.LogInformation("Using the Angular dev server already running at {Url}", Url);
            return;
        }

        var directory = clientPath ?? SourceTree.Find(ClientDirectory)
            ?? throw new InvalidOperationException($"{ClientDirectory} was not found. Set Desktop:Angular:ClientPath or start ng serve yourself.");

        logger.LogInformation("Starting the Angular dev server in {Directory}", directory);
        process = Start(directory);

        var deadline = DateTime.UtcNow + StartupTimeout;
        while (DateTime.UtcNow < deadline)
        {
            if (process.HasExited)
                throw new InvalidOperationException($"The Angular dev server exited with code {process.ExitCode}. Check the log for its output.");

            if (await IsReachableAsync(cancellationToken))
                return;

            await Task.Delay(PollInterval, cancellationToken);
        }

        throw new TimeoutException($"The Angular dev server did not respond at {Url} within {StartupTimeout.TotalSeconds:0} seconds.");
    }

    public void Dispose()
    {
        if (process is null)
            return;

        ProcessTree.Kill(process);
        process.Dispose();
        process = null;
    }

    private Process Start(string directory)
    {
        var startInfo = OperatingSystem.IsWindows()
            ? new ProcessStartInfo("cmd.exe") { ArgumentList = { "/c", "npm", "start" } }
            : new ProcessStartInfo("npm") { ArgumentList = { "start" } };

        startInfo.WorkingDirectory = directory;
        startInfo.UseShellExecute = false;
        startInfo.CreateNoWindow = true;
        startInfo.RedirectStandardOutput = true;
        startInfo.RedirectStandardError = true;
        startInfo.Environment["NO_COLOR"] = "1";
        startInfo.Environment["FORCE_COLOR"] = "0";
        startInfo.Environment["NG_CLI_ANALYTICS"] = "false";

        var started = Process.Start(startInfo) ?? throw new InvalidOperationException("npm could not be started. Is Node.js installed?");
        started.OutputDataReceived += (_, args) => Log(args.Data);
        started.ErrorDataReceived += (_, args) => Log(args.Data);
        started.BeginOutputReadLine();
        started.BeginErrorReadLine();
        return started;
    }

    private void Log(string? line)
    {
        if (!string.IsNullOrWhiteSpace(line))
            logger.LogInformation("[ng] {Line}", line);
    }

    private async Task<bool> IsReachableAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var response = await Http.GetAsync(Url, cancellationToken);
            return true;
        }
        catch (HttpRequestException)
        {
            return false;
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return false;
        }
    }
}
