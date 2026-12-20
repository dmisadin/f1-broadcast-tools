using RacingBroadcastTools.Domain.Enums;

namespace RacingBroadcastTools.Application.SessionResults.Models;

public sealed record SessionResult
{
    public ulong SessionUid { get; init; }
    public GameYear GameYear { get; init; }
    public Track Track { get; init; } = Track.Unknown;
    public SessionType SessionType { get; init; } = SessionType.Unknown;
    public DateTimeOffset CompletedAt { get; init; }
    public IReadOnlyList<SessionResultEntry> Entries { get; init; } = [];

    public bool IsRace => SessionType is SessionType.Race or SessionType.Race2 or SessionType.Race3;
}
