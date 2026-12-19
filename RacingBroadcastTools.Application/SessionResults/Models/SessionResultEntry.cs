using RacingBroadcastTools.Domain.Enums;

namespace RacingBroadcastTools.Application.SessionResults.Models;

public sealed record SessionResultEntry
{
    public int VehicleIdx { get; init; }
    public byte Position { get; init; }
    public string DriverName { get; init; } = string.Empty;
    public byte RaceNumber { get; init; }
    public Team Team { get; init; } = Team.Undefined;
    public string TeamName { get; init; } = string.Empty;
    public byte GridPosition { get; init; }
    public byte NumLaps { get; init; }
    public ResultStatus ResultStatus { get; init; }
    public ResultReason? ResultReason { get; init; }
    public uint BestLapTimeInMS { get; init; }
    public TyreCompoundVisual? BestLapTyre { get; init; }
    public long RaceTimeInMS { get; init; }
    public byte PenaltiesTime { get; init; }
    public byte NumPenalties { get; init; }
    public byte NumPitStops { get; init; }
    public byte Points { get; init; }
    public long? GapToLeaderInMS { get; init; }
    public int LapsBehindLeader { get; init; }
    public IReadOnlyList<SessionResultTyreStint> TyreStints { get; init; } = [];

    public long TotalTimeInMS => RaceTimeInMS + PenaltiesTime * 1000L;
    public bool HasFinished => ResultStatus == ResultStatus.Finished;
}
