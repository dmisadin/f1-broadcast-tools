using Microsoft.AspNetCore.Mvc;
using RacingBroadcastTools.Application.Common.Dtos;
using RacingBroadcastTools.Application.Drivers;
using RacingBroadcastTools.Application.Widgets;
using RacingBroadcastTools.Application.Widgets.TyreStintComparison;
using RacingBroadcastTools.Application.Widgets.TyreStintComparison.Models;

namespace RacingBroadcastTools.Api.Controllers.Widgets;

[Route("api/widgets/" + TyreStintComparisonWidget.WidgetKey)]
[ApiController]
public class TyreStintComparisonController : ControllerBase
{
    private readonly IWidgetSettings<TyreStintComparisonSettings> settings;
    private readonly IDriverDetailService driverDetailService;

    public TyreStintComparisonController(IWidgetSettings<TyreStintComparisonSettings> settings,
                                         IDriverDetailService driverDetailService)
    {
        this.settings = settings;
        this.driverDetailService = driverDetailService;
    }

    [HttpGet("settings")]
    public List<LookupDto> GetSettings()
    {
        return driverDetailService.GetDriverLookupDto(settings.Current.SelectedVehicles);
    }

    [HttpPost("settings")]
    public void UpdateSettings([FromBody] List<int> selectedVehicles)
    {
        settings.Update(new TyreStintComparisonSettings { SelectedVehicles = selectedVehicles });
    }
}
