using RacingBroadcastTools.Domain.Common;
using RacingBroadcastTools.Domain.Enums;

namespace RacingBroadcastTools.Domain.Timing
{
    public class FastestSectorTime : MergeableBase<FastestSectorTime>
    {
        public Sector Sector { get; set; }
        public byte VehicleIdx { get; set; }
        public ushort TimeInMS { get; set; } = ushort.MaxValue;
        public ushort PreviousTimeInMS { get; set; } = ushort.MaxValue;
    }
}
