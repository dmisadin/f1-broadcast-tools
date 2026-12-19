using RacingBroadcastTools.Domain.Telemetry;
using RacingBroadcastTools.Telemetry.F1.Common.Packets;
using System.Runtime.InteropServices;

namespace RacingBroadcastTools.Telemetry.F1.F125.Packets.LobbyInfo
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct LobbyInfoPacket
    {
        public PacketHeader header;
        public byte numPlayers;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = Sizes.MaxPlayers)]
        public LobbyInfoData[] lobbyInfoData;
    }
}
