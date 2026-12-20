using RacingBroadcastTools.Domain.Common;

namespace RacingBroadcastTools.Domain.Timing
{
    public class DriverOnFlyingLap : MergeableBase<DriverOnFlyingLap>
    {
        public byte VehicleIdx { get; set; }
        public float LapDistance { get; set; }
        public uint FrameIdentifier { get; set; }
        public bool MarkedForDeletion { get; set; } = false;
        public bool IgnoreFiltering { get; set; } = false;
    }
}
