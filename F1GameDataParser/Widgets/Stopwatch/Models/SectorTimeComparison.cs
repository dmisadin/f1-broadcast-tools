using F1GameDataParser.ViewModels.Enums;

namespace F1GameDataParser.Widgets.Stopwatch.Models;

public class SectorTimeComparison
{
    public int Gap { get; set; }
    public SectorTimeStatus? SectorTimeStatus { get; set; }
    public SectorTimeStatus? SectorTimeStatusRelativeToPole { get; set; }
}
