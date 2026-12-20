using RacingBroadcastTools.Domain.Telemetry.Lap;
using RacingBroadcastTools.Telemetry.F1.Common;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.Lap;
using System.Linq.Expressions;

namespace RacingBroadcastTools.Telemetry.F1.F125.ModelFactories
{
    public class LapModelFactory : ModelFactoryBase<LapPacket, IEnumerable<LapDetails>>
    {
        public override Expression<Func<LapPacket, IEnumerable<LapDetails>>> ToModelExpression()
        {
            return packet => packet.lapDetails.Select(lap => new LapDetails
            {
                GameYear = packet.header.gameYear,
                FrameIdentifier = packet.header.frameIdentifier,

                LastLapTimeInMS = lap.lastLapTimeInMS,
                CurrentLapTimeInMS = lap.currentLapTimeInMS,
                Sector1TimeInMS = PacketTime.ToMilliseconds(lap.sector1TimeMinutesPart, lap.sector1TimeMSPart),
                Sector2TimeInMS = PacketTime.ToMilliseconds(lap.sector2TimeMinutesPart, lap.sector2TimeMSPart),

                DeltaToCarInFrontInMS = PacketTime.ToMilliseconds(lap.deltaToCarInFrontMinutesPart, lap.deltaToCarInFrontMSPart),
                DeltaToRaceLeaderInMS = PacketTime.ToMilliseconds(lap.deltaToRaceLeaderMinutesPart, lap.deltaToRaceLeaderMSPart),

                LapDistance = lap.lapDistance,
                TotalDistance = lap.totalDistance,
                SafetyCarDelta = lap.safetyCarDelta,

                CarPosition = lap.carPosition,
                CurrentLapNum = lap.currentLapNum,
                PitStatus = lap.pitStatus,
                NumPitStops = lap.numPitStops,
                Sector = lap.sector,
                CurrentLapInvalid = lap.currentLapInvalid,
                Penalties = lap.penalties,
                TotalWarnings = lap.totalWarnings,
                CornerCuttingWarnings = lap.cornerCuttingWarnings,
                NumUnservedDriveThroughPens = lap.numUnservedDriveThroughPens,
                NumUnservedStopGoPens = lap.numUnservedStopGoPens,
                GridPosition = lap.gridPosition,
                DriverStatus = lap.driverStatus,
                ResultStatus = lap.resultStatus,
                PitLaneTimeInLaneInMS = lap.pitLaneTimeInLaneInMS,
                PitLaneTimerActive = lap.pitLaneTimerActive,
                PitStopTimerInMS = lap.pitStopTimerInMS,
                PitStopShouldServePen = lap.pitStopShouldServePen,
                SpeedTrapFastestSpeed = lap.speedTrapFastestSpeed,
                SpeedTrapFastestLap = lap.speedTrapFastestLap
            }).ToList();
        }
    }
}
