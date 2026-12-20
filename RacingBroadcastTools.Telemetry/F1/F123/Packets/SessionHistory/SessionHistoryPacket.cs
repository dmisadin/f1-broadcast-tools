using RacingBroadcastTools.Telemetry.F1.Common.Packets;
using System.Runtime.InteropServices;

namespace RacingBroadcastTools.Telemetry.F1.F123.Packets.SessionHistory
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct SessionHistoryPacket
    {
        public PacketHeader header;

        public byte carIdx;
        public byte numLaps;
        public byte numTyreStints;

        public byte bestLapTimeLapNum;
        public byte bestSector1LapNum;
        public byte bestSector2LapNum;
        public byte bestSector3LapNum;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 100)]
        public LapHistoryData[] lapHistoryData;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
        public TyreStintHistoryData[] tyreStintHistoryDetails;
    }
}