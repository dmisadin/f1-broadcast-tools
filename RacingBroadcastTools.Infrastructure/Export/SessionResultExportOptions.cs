namespace RacingBroadcastTools.Infrastructure.Export;

public sealed class SessionResultExportOptions
{
    public const string SectionName = "SessionResultExport";

    public bool Enabled { get; set; } = true;

    public string OutputDirectory { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        "RacingBroadcastTools",
        "Session Results");

    public List<ExportFormat> Formats { get; set; } = [];

    public CsvExportOptions Csv { get; set; } = new();
}

public sealed class CsvExportOptions
{
    public char Delimiter { get; set; } = ',';
}
