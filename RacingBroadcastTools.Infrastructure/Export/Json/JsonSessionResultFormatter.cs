using RacingBroadcastTools.Application.SessionResults.Models;
using RacingBroadcastTools.Domain.Common;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace RacingBroadcastTools.Infrastructure.Export.Json;

public sealed class JsonSessionResultFormatter : ISessionResultFormatter
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
        WriteIndented = true
    };

    public ExportFormat Format => ExportFormat.Json;
    public string FileExtension => ".json";

    public Task WriteAsync(SessionResult result, Stream destination, CancellationToken cancellationToken) =>
        JsonSerializer.SerializeAsync(destination, ToDocument(result), SerializerOptions, cancellationToken);

    private static SessionResultJsonDocument ToDocument(SessionResult result) =>
        new(result.SessionUid.ToString(),
            (int)result.GameYear,
            (int)result.Track,
            result.SessionType,
            result.CompletedAt,
            result.Entries.Select(entry => ToEntry(result, entry)).ToList());

    private static SessionResultJsonEntry ToEntry(SessionResult result, SessionResultEntry entry) =>
        new(entry.DriverName,
            entry.RaceNumber,
            (int)entry.Team,
            result.SessionType,
            entry.Position,
            entry.GridPosition > 0 ? entry.GridPosition : null,
            (short)entry.ResultStatus,
            result.IsRace && entry.RaceTimeInMS > 0 ? (int)entry.RaceTimeInMS : null,
            entry.PenaltiesTime,
            entry.NumLaps,
            result.IsRace ? entry.Points : null,
            entry.BestLapTimeInMS > 0 ? (int)entry.BestLapTimeInMS : null,
            entry.BestLapTyre?.GetShortLabel(),
            entry.TyreStints.Select(stint => new SessionResultJsonTyreStint(stint.VisualCompound.GetShortLabel(), stint.EndLap)).ToList());
}
