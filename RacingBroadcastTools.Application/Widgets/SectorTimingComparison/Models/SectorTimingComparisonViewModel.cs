namespace RacingBroadcastTools.Application.Widgets.SectorTimingComparison.Models;

public class SectorTimingComparisonViewModel
{
    public int LapNumber { get; set; }
    public DriverPreviousLapDetails DriverPreviousLapDetails { get; set; } 
    public DriverPreviousLapDetails ComparingDriverPreviousLapDetails { get; set; } 
}
