using RacingBroadcastTools.Domain.Telemetry.FinalClassification;
using RacingBroadcastTools.Telemetry.F1.Common;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.FinalClassification;
using System.Linq.Expressions;

namespace RacingBroadcastTools.Telemetry.F1.F125.ModelFactories
{
    public class FinalClassificationModelFactory : ModelFactoryBase<FinalClassificationPacket, FinalClassification>
    {
        public override Expression<Func<FinalClassificationPacket, FinalClassification>> ToModelExpression()
        {
            return packet => new FinalClassification
            {
                Header = HeaderExpressionCompiled.Invoke(packet.header),
                NumCars = packet.numCars,
                Details = packet.classificationDetails.Select(result => new FinalClassificationDetails
                    {
                        Position = result.position,
                        NumLaps = result.numLaps,
                        GridPosition = result.gridPosition,
                        Points = result.points,
                        NumPitStops = result.numPitStops,
                        ResultStatus = result.resultStatus,
                        ResultReason = result.resultReason,
                        BestLapTimeInMS = result.bestLapTimeInMS,
                        TotalRaceTime = result.totalRaceTime,
                        PenaltiesTime = result.penaltiesTime,
                        NumPenalties = result.numPenalties,
                        NumTyreStints = result.numTyreStints,
                        TyreStintsActual = result.tyreStintsActual,
                        TyreStintsVisual = result.tyreStintsVisual,
                        TyreStintsEndLaps = result.tyreStintsEndLaps
                    }).ToArray()
            };
        }
    }
}
