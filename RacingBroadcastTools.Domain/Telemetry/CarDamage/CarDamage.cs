using RacingBroadcastTools.Domain.Common;

namespace RacingBroadcastTools.Domain.Telemetry.CarDamage
{
    public class CarDamage : MergeableBase<CarDamage>
    {
        public Header Header { get; set; }
        public CarDamageDetails[] CarDamageDetails { get; set; } = new CarDamageDetails[Sizes.MaxPlayers];
    }
}
