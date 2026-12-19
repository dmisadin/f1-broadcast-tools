using RacingBroadcastTools.Application.Widgets.Common;

namespace RacingBroadcastTools.Application.Widgets.Stopwatch.Models;

public class SectorTimeComparison
{
    public int Gap { get; set; }
    public SectorTimeStatus? SectorTimeStatus { get; set; }
    public SectorTimeStatus? SectorTimeStatusRelativeToPole { get; set; }
}
