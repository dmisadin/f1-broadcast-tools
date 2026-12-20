using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RacingBroadcastTools.Application.SessionResults;
using RacingBroadcastTools.Application.SessionResults.Models;

namespace RacingBroadcastTools.Infrastructure.Export;

public sealed class FileSessionResultExporter : ISessionResultExporter
{
    private readonly Dictionary<ExportFormat, ISessionResultFormatter> formatters;
    private readonly IOptions<SessionResultExportOptions> options;
    private readonly ILogger<FileSessionResultExporter> logger;

    public FileSessionResultExporter(IEnumerable<ISessionResultFormatter> formatters,
                                     IOptions<SessionResultExportOptions> options,
                                     ILogger<FileSessionResultExporter> logger)
    {
        this.formatters = formatters.ToDictionary(formatter => formatter.Format);
        this.options = options;
        this.logger = logger;
    }

    public async Task ExportAsync(SessionResult result, CancellationToken cancellationToken)
    {
        var settings = options.Value;

        if (!settings.Enabled || result.Entries.Count == 0)
            return;

        Directory.CreateDirectory(settings.OutputDirectory);

        foreach (var format in settings.Formats.Distinct())
        {
            if (!formatters.TryGetValue(format, out var formatter))
            {
                logger.LogWarning("No session result formatter is registered for {Format}", format);
                continue;
            }

            var path = Path.Combine(settings.OutputDirectory, GetFileName(result) + formatter.FileExtension);

            await using var stream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize: 4096, useAsync: true);
            await formatter.WriteAsync(result, stream, cancellationToken);

            logger.LogInformation("Saved session result to {Path}", path);
        }
    }

    private static string GetFileName(SessionResult result) =>
        $"{result.CompletedAt:yyyy-MM-dd_HH-mm-ss}_{result.Track}_{result.SessionType}";
}
