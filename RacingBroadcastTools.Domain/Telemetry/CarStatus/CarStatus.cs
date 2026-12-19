using RacingBroadcastTools.Domain.Common;

namespace RacingBroadcastTools.Domain.Telemetry.CarStatus
{
    public class CarStatus : MergeableBase<CarStatus>
    {
        public Header Header { get; set; }
        public CarStatusDetails[] Details { get; set; } = new CarStatusDetails[Sizes.MaxPlayers];
    }
}