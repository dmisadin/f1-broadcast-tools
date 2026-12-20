using RacingBroadcastTools.Domain.Telemetry.SessionHistory;
using RacingBroadcastTools.Telemetry.F1.Common;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.SessionHistory;
using System.Linq.Expressions;

namespace RacingBroadcastTools.Telemetry.F1.F125.ModelFactories
{
    public class SessionHistoryModelFactory : ModelFactoryBase<SessionHistoryPacket, SessionHistory>
    {
        public override Expression<Func<SessionHistoryPacket, SessionHistory>> ToModelExpression()
        {
            return packet => new SessionHistory
            {
                Header = HeaderExpressionCompiled.Invoke(packet.header),
                CarIdx = packet.carIdx,
                NumLaps = packet.numLaps,
                NumTyreStints = packet.numTyreStints,
                BestLapTimeLapNum = packet.bestLapTimeLapNum,
                BestSector1LapNum = packet.bestSector1LapNum,
                BestSector2LapNum = packet.bestSector2LapNum,
                BestSector3LapNum = packet.bestSector3LapNum,
                LapHistoryDetails = packet.lapHistoryData.Take(packet.numLaps + 1) // +1 for Qualifying issues
                                            .Select(lap => new LapHistoryDetails
                                            {
                                                LapTimeInMS = lap.lapTimeInMS,
                                                Sector1TimeInMS = lap.sector1TimeMSPart,
                                                Sector1TimeMinutes = lap.sector1TimeMinutesPart,
                                                Sector2TimeInMS = lap.sector2TimeMSPart,
                                                Sector2TimeMinutes = lap.sector2TimeMinutesPart,
                                                Sector3TimeInMS = lap.sector3TimeMSPart,
                                                Sector3TimeMinutes = lap.sector3TimeMinutesPart,
                                                LapValidBitFlags = lap.lapValidBitFlags
                                            }),
                TyreStintHistoryDetails = packet.tyreStintHistoryDetails.Take(packet.numTyreStints)
                    .Select(tyre => new TyreStintHistoryDetails
                    {
                        EndLap = tyre.endLap,
                        TyreActualCompound = tyre.tyreActualCompound,
                        TyreVisualCompound = tyre.tyreVisualCompound
                    })
            };
        }
    }
}
