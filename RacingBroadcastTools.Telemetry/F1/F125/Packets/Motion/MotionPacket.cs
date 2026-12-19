using RacingBroadcastTools.Domain.Telemetry;
using RacingBroadcastTools.Telemetry.F1.Common.Packets;
using System.Runtime.InteropServices;

namespace RacingBroadcastTools.Telemetry.F1.F125.Packets.Motion
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct MotionPacket
    {
        public PacketHeader header;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = Sizes.MaxPlayers)]
        public CarMotionData[] carMotionDetails;

        // to do: extra motion data
    }
}
