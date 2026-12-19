using Microsoft.Extensions.Options;
using RacingBroadcastTools.Application.SessionResults.Models;
using RacingBroadcastTools.Infrastructure.Export.Tabular;
using System.Text;

namespace RacingBroadcastTools.Infrastructure.Export.Csv;

public sealed class CsvSessionResultFormatter : ISessionResultFormatter
{
    private const string FormulaPrefixes = "=+-@\t\r";
    private static readonly UTF8Encoding Utf8WithBom = new(encoderShouldEmitUTF8Identifier: true);

    private readonly IOptions<SessionResultExportOptions> options;

    public CsvSessionResultFormatter(IOptions<SessionResultExportOptions> options)
    {
        this.options = options;
    }

    public ExportFormat Format => ExportFormat.Csv;
    public string FileExtension => ".csv";

    public async Task WriteAsync(SessionResult result, Stream destination, CancellationToken cancellationToken)
    {
        char delimiter = options.Value.Csv.Delimiter;
        var columns = SessionResultTable.Columns;

        await using var writer = new StreamWriter(destination, Utf8WithBom, leaveOpen: true) { NewLine = "\r\n" };

        var header = string.Join(delimiter, columns.Select(column => Escape(column.Header, delimiter, isFreeText: false)));
        await writer.WriteLineAsync(header.AsMemory(), cancellationToken);

        foreach (var entry in result.Entries)
        {
            var row = string.Join(delimiter, columns.Select(column => Escape(column.GetValue(result, entry), delimiter, column.IsFreeText)));
            await writer.WriteLineAsync(row.AsMemory(), cancellationToken);
        }
    }

    private static string Escape(string value, char delimiter, bool isFreeText)
    {
        if (isFreeText && value.Length > 0 && FormulaPrefixes.Contains(value[0]))
            value = "'" + value;

        return value.AsSpan().IndexOfAny([delimiter, '"', '\r', '\n']) >= 0
            ? $"\"{value.Replace("\"", "\"\"")}\""
            : value;
    }
}
