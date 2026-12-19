using RacingBroadcastTools.Domain.Telemetry.Motion;
using RacingBroadcastTools.Telemetry.F1.Common;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.Motion;
using System.Linq.Expressions;

namespace RacingBroadcastTools.Telemetry.F1.F125.ModelFactories
{
    public class MotionModelFactory : ModelFactoryBase<MotionPacket, IEnumerable<CarMotionDetails>>
    {
        public override Expression<Func<MotionPacket, IEnumerable<CarMotionDetails>>> ToModelExpression()
        {
            return packet => packet.carMotionDetails.Select(car => new CarMotionDetails
            {
                WorldPositionX = car.worldPositionX,
                WorldPositionY = car.worldPositionY,
                WorldPositionZ = car.worldPositionZ,
                WorldVelocityX = car.worldVelocityX,
                WorldVelocityY = car.worldVelocityY,
                WorldVelocityZ = car.worldVelocityZ,
                WorldForwardDirX = car.worldForwardDirX,
                WorldForwardDirY = car.worldForwardDirY,
                WorldForwardDirZ = car.worldForwardDirZ,
                WorldRightDirX = car.worldForwardDirX,
                WorldRightDirY = car.worldForwardDirY,
                WorldRightDirZ = car.worldForwardDirZ,
                GForceLateral = car.gForceLateral,
                GForceLongitudinal = car.gForceLongitudinal,
                GForceVertical = car.gForceVertical,
                Yaw = car.yaw,
                Pitch = car.pitch,
                Roll = car.roll
            }).ToList();
        }
    }
}
