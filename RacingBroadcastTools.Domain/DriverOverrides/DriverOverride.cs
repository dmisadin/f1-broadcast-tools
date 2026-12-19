using RacingBroadcastTools.Domain.Common;
using RacingBroadcastTools.Domain.Players;

namespace RacingBroadcastTools.Domain.DriverOverrides
{
    public class DriverOverride : MergeableBase<DriverOverride>
    {
        public int Id { get; set; }
        public int PlayerId { get; set; }
        public Player Player { get; set; }
    }
}
