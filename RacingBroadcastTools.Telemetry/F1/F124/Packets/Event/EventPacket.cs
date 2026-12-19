using RacingBroadcastTools.Telemetry.F1.Common.Packets;
using System.Runtime.InteropServices;

namespace RacingBroadcastTools.Telemetry.F1.F124.Packets.Event
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct EventPacket
    {
        public PacketHeader header;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public char[] eventStringCode;

        public EventData eventDetails;
    }
}
