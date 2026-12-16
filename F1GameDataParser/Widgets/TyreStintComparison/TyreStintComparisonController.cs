using F1GameDataParser.Database.Dtos;
using F1GameDataParser.Services;
using F1GameDataParser.Widgets.TyreStintComparison.Models;
using Microsoft.AspNetCore.Mvc;

namespace F1GameDataParser.Widgets.TyreStintComparison;

[Route("api/widgets/" + TyreStintComparisonWidget.WidgetKey)]
[ApiController]
public class TyreStintComparisonController : ControllerBase
{
    private readonly WidgetSettings<TyreStintComparisonSettings> settings;
    private readonly DriverDetailService driverDetailService;

    public TyreStintComparisonController(WidgetSettings<TyreStintComparisonSettings> settings,
                                         DriverDetailService driverDetailService)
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
