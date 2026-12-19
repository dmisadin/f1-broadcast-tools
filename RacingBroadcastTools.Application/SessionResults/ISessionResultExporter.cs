using RacingBroadcastTools.Application.SessionResults.Models;

namespace RacingBroadcastTools.Application.SessionResults;

public interface ISessionResultExporter
{
    Task ExportAsync(SessionResult result, CancellationToken cancellationToken);
}
