using F1GameDataParser.Enums;
using F1GameDataParser.Models;
using F1GameDataParser.SessionResults.Models;
using F1GameDataParser.Utility;
using System.Globalization;

namespace F1GameDataParser.Infrastructure.Export.Tabular;

public sealed record SessionResultColumn(string Header,
                                         Func<SessionResult, SessionResultEntry, string> GetValue,
                                         bool IsFreeText = false);

public static class SessionResultTable
{
    public static readonly IReadOnlyList<SessionResultColumn> Columns =
    [
        new("Pos", (_, entry) => entry.Position.ToString()),
        new("No", (_, entry) => entry.RaceNumber.ToString()),
        new("Driver", (_, entry) => entry.DriverName, IsFreeText: true),
        new("Team", (_, entry) => entry.TeamName),
        new("Grid", (_, entry) => entry.GridPosition > 0 ? entry.GridPosition.ToString() : string.Empty),
        new("Laps", (_, entry) => entry.NumLaps.ToString()),
        new("Time", (result, entry) => result.IsRace && entry.HasFinished ? FormatRaceTime(entry.TotalTimeInMS) : string.Empty),
        new("Gap", (_, entry) => FormatGap(entry)),
        new("Best Lap", (_, entry) => entry.BestLapTimeInMS > 0 ? TimeUtility.MillisecondsToTime(entry.BestLapTimeInMS) : string.Empty),
        new("Pit Stops", (_, entry) => entry.NumPitStops.ToString()),
        new("Penalties", (_, entry) => entry.NumPenalties.ToString()),
        new("Penalty Time (s)", (_, entry) => entry.PenaltiesTime.ToString()),
        new("Status", (_, entry) => entry.ResultStatus.GetShortLabel()),
        new("Reason", (_, entry) => entry.ResultReason?.GetLabel() ?? string.Empty),
        new("Points", (_, entry) => entry.Points.ToString()),
        ..Enumerable.Range(0, Sizes.MaxTyreStints).SelectMany(CreateTyreStintColumns)
    ];

    private static IEnumerable<SessionResultColumn> CreateTyreStintColumns(int stintIndex) =>
    [
        TyreStintColumn(stintIndex, "Compound", stint => GetCompoundLetter(stint.VisualCompound)),
        TyreStintColumn(stintIndex, "End Lap", stint => stint.EndLap.ToString())
    ];

    private static SessionResultColumn TyreStintColumn(int stintIndex, string header, Func<SessionResultTyreStint, string> getValue) =>
        new($"Stint {stintIndex + 1} {header}", (_, entry) =>
            stintIndex < entry.TyreStints.Count ? getValue(entry.TyreStints[stintIndex]) : string.Empty);

    private static string GetCompoundLetter(TyreCompoundVisual compound) => compound switch
    {
        TyreCompoundVisual.F2_SuperSoft => "ss",
        TyreCompoundVisual.Soft or TyreCompoundVisual.F2_Soft => "s",
        TyreCompoundVisual.Medium or TyreCompoundVisual.F2_Medium => "m",
        TyreCompoundVisual.Hard or TyreCompoundVisual.F2_Hard => "h",
        TyreCompoundVisual.Inter => "i",
        TyreCompoundVisual.Wet or TyreCompoundVisual.F2_Wet or TyreCompoundVisual.F1Classic_Wet => "w",
        TyreCompoundVisual.F1Classic_Dry => "d",
        _ => compound.ToString()
    };

    private static string FormatRaceTime(long milliseconds)
    {
        var time = TimeSpan.FromMilliseconds(milliseconds);

        return time.TotalHours >= 1
            ? time.ToString(@"h\:mm\:ss\.fff", CultureInfo.InvariantCulture)
            : TimeUtility.MillisecondsToTime(milliseconds);
    }

    private static string FormatGap(SessionResultEntry entry)
    {
        if (entry.LapsBehindLeader > 0)
            return entry.LapsBehindLeader == 1 ? "+1 Lap" : $"+{entry.LapsBehindLeader} Laps";

        return TimeUtility.MillisecondsToDifference(entry.GapToLeaderInMS) ?? string.Empty;
    }
}
