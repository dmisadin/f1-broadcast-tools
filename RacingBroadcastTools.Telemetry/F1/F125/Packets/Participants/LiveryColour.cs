using System.Runtime.InteropServices;

namespace RacingBroadcastTools.Telemetry.F1.F125.Packets.Participants
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct LiveryColour
    {
        byte red;
        byte green;
        byte blue;
    }
}
