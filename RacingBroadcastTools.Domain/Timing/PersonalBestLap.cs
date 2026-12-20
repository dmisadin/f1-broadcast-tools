using RacingBroadcastTools.Domain.Common;

namespace RacingBroadcastTools.Domain.Timing
{
    public class PersonalBestLap : MergeableBase<PersonalBestLap>
    {
        public byte VehicleIdx { get; set; }
        public uint LapTimeInMS { get; set; }
        public uint Sector1TimeInMS { get; set; }
        public uint Sector2TimeInMS { get; set; }
        public uint Sector3TimeInMS { get; set; }
        public PersonalBestLap? PreviousBestLap { get; set; }
    }
}
