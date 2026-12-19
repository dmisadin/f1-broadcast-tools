namespace RacingBroadcastTools.Application.Widgets.Stopwatch.Models;

public class LapTimeComparison
{
    public SectorTimeComparison? Sector1Gap { get; set; }
    public SectorTimeComparison? Sector2Gap { get; set; }
    public SectorTimeComparison? Sector3Gap { get; set; }
    public SectorTimeComparison? LapGap { get; set; }
}
