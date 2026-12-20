using RacingBroadcastTools.Domain.Enums;
using System.Runtime.InteropServices;

namespace RacingBroadcastTools.Telemetry.F1.F125.Packets.SessionHistory
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct LapHistoryData
    {
        public uint lapTimeInMS;
        public ushort sector1TimeMSPart; // Sector 1 time milliseconds part
        public byte sector1TimeMinutesPart; // Sector 1 whole minute part
        public ushort sector2TimeMSPart;
        public byte sector2TimeMinutesPart;
        public ushort sector3TimeMSPart;
        public byte sector3TimeMinutesPart;

        // 0x01 bit set-lap valid, 0x02 bit set-sector 1 valid
        // 0x04 bit set-sector 2 valid, 0x08 bit set-sector 3 valid
        public LapSectorsValidity lapValidBitFlags;
    }
}
