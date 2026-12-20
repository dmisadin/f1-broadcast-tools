using RacingBroadcastTools.Domain.Enums;
using RacingBroadcastTools.Domain.Telemetry;
using RacingBroadcastTools.Telemetry.F1.Common.Packets;
using System.Runtime.InteropServices;

namespace RacingBroadcastTools.Telemetry.F1.F123.Packets.CarTelemetry
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct CarTelemetryPacket
    {
        public PacketHeader header;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = Sizes.MaxPlayers)]
        public CarTelemetryData[] carTelemetryDetails;

        public MFDPanel mfdPanelIndex;
        public MFDPanel mfdPanelIndexSecondaryPlayer;
        public sbyte suggestedGear; // 0 if no gear suggested, else [1, 8]
    }
}
