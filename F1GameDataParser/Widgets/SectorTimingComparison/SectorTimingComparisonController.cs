using F1GameDataParser.Widgets.SectorTimingComparison.Models;
using Microsoft.AspNetCore.Mvc;

namespace F1GameDataParser.Widgets.SectorTimingComparison;

[Route("api/widgets/" + SectorTimingComparisonWidget.WidgetKey)]
[ApiController]
public class SectorTimingComparisonController : ControllerBase
{
    private readonly WidgetSettings<SectorTimingComparisonSettings> settings;

    public SectorTimingComparisonController(WidgetSettings<SectorTimingComparisonSettings> settings)
    {
        this.settings = settings;
    }

    [HttpGet("settings")]
    public SectorTimingComparisonSettings GetSettings()
    {
        return settings.Current;
    }

    [HttpPost("settings")]
    public void UpdateSettings([FromBody] SectorTimingComparisonSettings newSettings)
    {
        settings.Update(newSettings);
    }
}
