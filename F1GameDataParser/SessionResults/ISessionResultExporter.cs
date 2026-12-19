using F1GameDataParser.SessionResults.Models;

namespace F1GameDataParser.SessionResults;

public interface ISessionResultExporter
{
    Task ExportAsync(SessionResult result, CancellationToken cancellationToken);
}
