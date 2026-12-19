using RacingBroadcastTools.Application.SessionResults.Models;

namespace RacingBroadcastTools.Infrastructure.Export;

public interface ISessionResultFormatter
{
    ExportFormat Format { get; }
    string FileExtension { get; }
    Task WriteAsync(SessionResult result, Stream destination, CancellationToken cancellationToken);
}
