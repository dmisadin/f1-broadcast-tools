using F1GameDataParser.ViewModels;

namespace F1GameDataParser.Widgets.Stopwatch.Models
{
    public class FastestQualifyingLap
    {
        public DriverBasicDetails Driver { get; set; }
        public string LapTime { get; set; }
        public string Sector1Time { get; set; }
        public string Sector1And2Time { get; set; }
    }
}
