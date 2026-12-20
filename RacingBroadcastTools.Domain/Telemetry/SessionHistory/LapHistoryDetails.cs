using RacingBroadcastTools.Domain.Enums;

namespace RacingBroadcastTools.Domain.Telemetry.SessionHistory
{
    public class LapHistoryDetails
    {
        public uint LapTimeInMS { get; set; }
        public uint Sector1TimeInMS { get; set; }
        public uint Sector2TimeInMS { get; set; }
        public uint Sector3TimeInMS { get; set; }

        // 0x01 bit set-lap valid, 0x02 bit set-sector 1 valid
        // 0x04 bit set-sector 2 valid, 0x08 bit set-sector 3 valid
        // example: enum.HasFlag(LapSectorsValidity.Sector1Valid)
        public LapSectorsValidity LapValidBitFlags { get; set; }
    }
}
