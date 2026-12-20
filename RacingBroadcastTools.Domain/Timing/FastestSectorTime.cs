using RacingBroadcastTools.Domain.Common;
using RacingBroadcastTools.Domain.Enums;

namespace RacingBroadcastTools.Domain.Timing
{
    public class FastestSectorTime : MergeableBase<FastestSectorTime>
    {
        public Sector Sector { get; set; }
        public byte VehicleIdx { get; set; }
        public uint TimeInMS { get; set; } = uint.MaxValue;
        public uint PreviousTimeInMS { get; set; } = uint.MaxValue;
    }
}
