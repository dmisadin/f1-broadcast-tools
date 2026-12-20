using RacingBroadcastTools.Domain.Enums;

namespace RacingBroadcastTools.Application.Widgets.Stopwatch.Models
{
    public class StopwatchBase
    {
        public GameYear GameYear { get; set; }
        public FastestQualifyingLap? FastestLap { get; set; }
        public FastestQualifyingLap? SecondFastestLap { get; set; }
    }
}
