using RacingBroadcastTools.Application.Drivers.Models;

namespace RacingBroadcastTools.Application.Widgets.Stopwatch.Models
{
    public class FastestQualifyingLap
    {
        public DriverBasicDetails Driver { get; set; }
        public string LapTime { get; set; }
        public string Sector1Time { get; set; }
        public string Sector1And2Time { get; set; }
    }
}
