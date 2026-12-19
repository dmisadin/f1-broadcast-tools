using RacingBroadcastTools.Application.Drivers;
using RacingBroadcastTools.Application.SessionResults.Models;
using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Domain.Common;
using RacingBroadcastTools.Domain.Enums;
using RacingBroadcastTools.Domain.Teams;
using RacingBroadcastTools.Domain.Telemetry.FinalClassification;
using RacingBroadcastTools.Domain.Telemetry.Participants;
using RacingBroadcastTools.Domain.Telemetry.Session;

namespace RacingBroadcastTools.Application.SessionResults;

public class SessionResultFactory : ISessionResultFactory
{
    private readonly SessionState sessionState;
    private readonly ParticipantsState participantsState;
    private readonly SessionHistoryState sessionHistoryState;
    private readonly IDriverDetailService driverDetailService;

    public SessionResultFactory(SessionState sessionState,
                                ParticipantsState participantsState,
                                SessionHistoryState sessionHistoryState,
                                IDriverDetailService driverDetailService)
    {
        this.sessionState = sessionState;
        this.participantsState = participantsState;
        this.sessionHistoryState = sessionHistoryState;
        this.driverDetailService = driverDetailService;
    }

    public SessionResult Create(FinalClassification finalClassification)
    {
        var header = finalClassification.Header;
        var session = ResolveSession(header.SessionUID);
        var participants = participantsState.State?.ParticipantList;

        var entries = finalClassification.Details
            .Select((details, vehicleIdx) => (details, vehicleIdx))
            .Where(x => x.details is { Position: > 0 })
            .Select(x => CreateEntry(x.vehicleIdx, x.details, participants?.ElementAtOrDefault(x.vehicleIdx), header.GameYear))
            .OrderBy(entry => entry.Position)
            .ToList();

        var result = new SessionResult
        {
            SessionUid = session?.Header.SessionUID ?? header.SessionUID,
            GameYear = header.GameYear,
            Track = session?.TrackId ?? Track.Unknown,
            SessionType = session?.SessionType ?? SessionType.Unknown,
            CompletedAt = DateTimeOffset.Now
        };

        var leader = entries.FirstOrDefault();

        return leader is null
            ? result
            : result with { Entries = entries.Select(entry => WithGapToLeader(entry, leader, result.IsRace)).ToList() };
    }

    private Session? ResolveSession(ulong sessionUid)
    {
        var session = sessionState.State;

        return sessionUid == 0 || session?.Header.SessionUID == sessionUid ? session : null;
    }

    private SessionResultEntry CreateEntry(int vehicleIdx,
                                           FinalClassificationDetails details,
                                           ParticipantDetails? participant,
                                           GameYear gameYear)
    {
        var team = participant?.TeamId ?? Team.Undefined;
        var tyreStints = CreateTyreStints(details);

        return new SessionResultEntry
        {
            VehicleIdx = vehicleIdx,
            Position = details.Position,
            DriverName = driverDetailService.GetDriverName(vehicleIdx),
            RaceNumber = participant?.RaceNumber ?? 0,
            Team = team,
            TeamName = GameSpecifics.GetTeamDetails(gameYear, team)?.Name ?? team.GetLabel(),
            GridPosition = details.GridPosition,
            NumLaps = details.NumLaps,
            ResultStatus = details.ResultStatus,
            ResultReason = details.ResultReason,
            BestLapTimeInMS = details.BestLapTimeInMS,
            BestLapTyre = GetBestLapTyre(vehicleIdx, details.BestLapTimeInMS, tyreStints),
            RaceTimeInMS = (long)Math.Round(details.TotalRaceTime * 1000),
            PenaltiesTime = details.PenaltiesTime,
            NumPenalties = details.NumPenalties,
            NumPitStops = details.NumPitStops,
            Points = details.Points,
            TyreStints = tyreStints
        };
    }

    private TyreCompoundVisual? GetBestLapTyre(int vehicleIdx, uint bestLapTimeInMS, List<SessionResultTyreStint> tyreStints)
    {
        var sessionHistory = sessionHistoryState.GetModel(vehicleIdx);

        if (sessionHistory is null || bestLapTimeInMS == 0)
            return null;

        int bestLapNum = sessionHistory.BestLapTimeLapNum;
        var bestLap = sessionHistory.LapHistoryDetails?.ElementAtOrDefault(bestLapNum - 1);

        if (bestLap?.LapTimeInMS != bestLapTimeInMS)
            return null;

        return tyreStints.FirstOrDefault(stint => stint.EndLap >= bestLapNum)?.VisualCompound;
    }

    private static List<SessionResultTyreStint> CreateTyreStints(FinalClassificationDetails details)
    {
        if (details.TyreStintsVisual is null || details.TyreStintsActual is null || details.TyreStintsEndLaps is null)
            return [];

        return details.TyreStintsVisual
            .Zip(details.TyreStintsActual, details.TyreStintsEndLaps)
            .Take(details.NumTyreStints)
            .Select(stint => new SessionResultTyreStint(stint.First,
                                                        stint.Second,
                                                        stint.Third == byte.MaxValue ? details.NumLaps : stint.Third))
            .ToList();
    }

    private static SessionResultEntry WithGapToLeader(SessionResultEntry entry, SessionResultEntry leader, bool isRace)
    {
        if (entry.VehicleIdx == leader.VehicleIdx)
            return entry;

        if (!isRace)
        {
            return entry.BestLapTimeInMS > 0 && leader.BestLapTimeInMS > 0
                ? entry with { GapToLeaderInMS = (long)entry.BestLapTimeInMS - leader.BestLapTimeInMS }
                : entry;
        }

        if (!entry.HasFinished || !leader.HasFinished)
            return entry;

        int lapsBehind = leader.NumLaps - entry.NumLaps;

        return lapsBehind > 0
            ? entry with { LapsBehindLeader = lapsBehind }
            : entry with { GapToLeaderInMS = entry.TotalTimeInMS - leader.TotalTimeInMS };
    }
}
