using RacingBroadcastTools.Domain.Common;
using RacingBroadcastTools.Domain.Telemetry.CarTelemetry;
using RacingBroadcastTools.Telemetry.F1.Common;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.CarTelemetry;
using System.Linq.Expressions;

namespace RacingBroadcastTools.Telemetry.F1.F125.ModelFactories
{
    public class CarTelemetryModelFactory : ModelFactoryBase<CarTelemetryPacket, CarTelemetry>
    {
        public override Expression<Func<CarTelemetryPacket, CarTelemetry>> ToModelExpression()
        {
            return packet => new CarTelemetry
            {
                Header = HeaderExpressionCompiled.Invoke(packet.header),
                CarTelemetryDetails = packet.carTelemetryDetails.Select(car => new CarTelemetryDetails 
                {
                    Speed = car.speed,
                    Throttle = car.throttle,
                    Steer = car.steer,
                    Brake = car.brake,
                    Clutch = car.clutch,
                    Gear = car.gear,
                    EngineRPM = car.engineRPM,
                    DRS = car.drs.ToBool(),
                    RevLightsPercent = car.revLightsPercent,
                    RevLightsBitValue = car.revLightsBitValue,
                    BrakesTemperature = car.brakesTemperature, // will it work, array to ienumerable ?
                    TyresSurfaceTemperature = car.tyresSurfaceTemperature, // will it work, array to ienumerable ?
                    TyresInnerTemperature = car.tyresInnerTemperature, // will it work, array to ienumerable ?
                    EngineTemperature = car.engineTemperature,
                    TyresPressure = car.tyresPressure, // will it work, array to ienumerable ?
                    SurfaceType = car.surfaceType // will it work, array to ienumerable ?
                }).ToArray(),
                MFDPanelIndex = packet.mfdPanelIndex,
                MFDPanelIndexSecondaryPlayer = packet.mfdPanelIndexSecondaryPlayer,
                SuggestedGear = packet.suggestedGear
            };
        }
    }
}
