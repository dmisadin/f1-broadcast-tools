using RacingBroadcastTools.Domain.Common;

namespace RacingBroadcastTools.Domain.Timing
{
    public class LapTime : MergeableBase<LapTime>
    {
        public byte VehicleIdx { get; set; }
        public uint LapTimeInMS { get; set; }
        public uint Sector1TimeInMS { get; set; }
        public uint Sector2TimeInMS { get; set; }
        public uint Sector3TimeInMS { get; set; }

        public bool? Sector1Changed { get; set; }
        public bool? Sector2Changed { get; set; }
        public bool? Sector3Changed { get; set; }
        public bool? LapTimeChanged { get; set; }
    }
}
