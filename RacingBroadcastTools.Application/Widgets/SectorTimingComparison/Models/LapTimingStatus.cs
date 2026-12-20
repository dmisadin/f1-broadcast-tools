using RacingBroadcastTools.Application.Widgets.Common;

namespace RacingBroadcastTools.Application.Widgets.SectorTimingComparison.Models;

public class LapTimingStatus : LapTiming
{
    public SectorTimeStatus? Sector1TimeStatus { get; set; }
    public SectorTimeStatus? Sector2TimeStatus { get; set; }
    public SectorTimeStatus? Sector3TimeStatus { get; set; }
    public SectorTimeStatus? LapTimeStatus { get; set; }
}
