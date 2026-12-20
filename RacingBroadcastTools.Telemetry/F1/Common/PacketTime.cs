namespace RacingBroadcastTools.Telemetry.F1.Common
{
    public static class PacketTime
    {
        public static uint ToMilliseconds(byte minutesPart, ushort millisecondsPart) => minutesPart * 60_000u + millisecondsPart;
    }
}
