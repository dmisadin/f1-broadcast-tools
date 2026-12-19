using RacingBroadcastTools.Domain.Telemetry;
using RacingBroadcastTools.Telemetry.F1.Common.Packets;
using System.Runtime.InteropServices;

namespace RacingBroadcastTools.Telemetry.F1.F123.Packets.FinalClassification
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct FinalClassificationPacket
    {
        public PacketHeader header;
        public byte numCars;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = Sizes.MaxPlayers)]
        public FinalClassificationData[] classificationDetails;
    }
}
