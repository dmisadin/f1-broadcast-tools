using F1GameDataParser.SessionResults.Models;

namespace F1GameDataParser.Infrastructure.Export;

public interface ISessionResultFormatter
{
    ExportFormat Format { get; }
    string FileExtension { get; }
    Task WriteAsync(SessionResult result, Stream destination, CancellationToken cancellationToken);
}
