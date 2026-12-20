using RacingBroadcastTools.Domain.Enums;
using System.Runtime.InteropServices;

namespace RacingBroadcastTools.Telemetry.F1.F123.Packets.Session
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct WeatherForecastSampleData
    {
        public Enums.SessionType sessionType;
        public byte timeOffset;
        public Weather weather;
        public sbyte trackTemperature;
        public ChangeType trackTemperatureChange;
        public sbyte airTemperature;
        public ChangeType airTemperatureChange;
        public byte rainPercentage;
    }
}
