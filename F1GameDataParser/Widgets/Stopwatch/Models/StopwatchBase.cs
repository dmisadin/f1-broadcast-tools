using F1GameDataParser.Enums;

namespace F1GameDataParser.Widgets.Stopwatch.Models
{
    public class StopwatchBase
    {
        public GameYear GameYear { get; set; }
        public FastestQualifyingLap? FastestLap { get; set; }
        public FastestQualifyingLap? SecondFastestLap { get; set; }
    }
}
