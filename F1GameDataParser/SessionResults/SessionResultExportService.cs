using F1GameDataParser.Models.FinalClassification;
using F1GameDataParser.SessionResults.Models;
using Microsoft.Extensions.Logging;

namespace F1GameDataParser.SessionResults;

public class SessionResultExportService
{
    private readonly SessionResultFactory sessionResultFactory;
    private readonly ISessionResultExporter sessionResultExporter;
    private readonly ILogger<SessionResultExportService> logger;
    private string? lastExportKey;

    public SessionResultExportService(SessionResultFactory sessionResultFactory,
                                      ISessionResultExporter sessionResultExporter,
                                      ILogger<SessionResultExportService> logger)
    {
        this.sessionResultFactory = sessionResultFactory;
        this.sessionResultExporter = sessionResultExporter;
        this.logger = logger;
    }

    public void Enqueue(FinalClassification finalClassification)
    {
        var result = sessionResultFactory.Create(finalClassification);
        var exportKey = GetExportKey(result);

        if (Interlocked.Exchange(ref lastExportKey, exportKey) == exportKey)
            return;

        _ = Task.Run(async () =>
        {
            try
            {
                await sessionResultExporter.ExportAsync(result, CancellationToken.None);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to export session result for session {SessionUid}", result.SessionUid);
            }
        });
    }

    private static string GetExportKey(SessionResult result) =>
        $"{result.SessionUid}|" + string.Join(';', result.Entries.Select(entry =>
            $"{entry.VehicleIdx}:{entry.Position}:{entry.NumLaps}:{entry.RaceTimeInMS}:{entry.BestLapTimeInMS}"));
}
