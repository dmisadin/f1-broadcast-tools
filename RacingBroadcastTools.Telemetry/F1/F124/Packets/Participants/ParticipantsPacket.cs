using RacingBroadcastTools.Domain.Telemetry;
using RacingBroadcastTools.Telemetry.F1.Common.Packets;
using System.Runtime.InteropServices;

namespace RacingBroadcastTools.Telemetry.F1.F124.Packets.Participants
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct ParticipantsPacket
    {
        public PacketHeader header; // Header
        public byte numActiveCars;  // Number of active cars in the data – should match number of cars on HUD

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = Sizes.MaxPlayers)]
        public ParticipantData[] participants;
    }
}
