using Microsoft.AspNetCore.Mvc;
using RacingBroadcastTools.Application.Widgets;
using RacingBroadcastTools.Application.Widgets.SectorTimingComparison;
using RacingBroadcastTools.Application.Widgets.SectorTimingComparison.Models;

namespace RacingBroadcastTools.Api.Controllers.Widgets;

[Route("api/widgets/" + SectorTimingComparisonWidget.WidgetKey)]
[ApiController]
public class SectorTimingComparisonController : ControllerBase
{
    private readonly IWidgetSettings<SectorTimingComparisonSettings> settings;

    public SectorTimingComparisonController(IWidgetSettings<SectorTimingComparisonSettings> settings)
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
