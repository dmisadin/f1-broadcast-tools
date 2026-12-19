using RacingBroadcastTools.Domain.Telemetry;
using RacingBroadcastTools.Telemetry.F1.Common.Packets;
using System.Runtime.InteropServices;

namespace RacingBroadcastTools.Telemetry.F1.F123.Packets.CarDamage
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct CarDamagePacket
    {
        public PacketHeader header;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = Sizes.MaxPlayers)]
        public CarDamageData[] carDamageDetails;
    }
}
