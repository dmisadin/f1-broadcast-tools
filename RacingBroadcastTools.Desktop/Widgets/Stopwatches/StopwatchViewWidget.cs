using RacingBroadcastTools.Application.Drivers;
using RacingBroadcastTools.Application.Widgets;
using RacingBroadcastTools.Application.Widgets.Stopwatch;
using RacingBroadcastTools.Application.Widgets.Stopwatch.Models;

namespace RacingBroadcastTools.Desktop.Widgets.Stopwatches;

internal sealed class StopwatchViewWidget : IWidget<StopwatchView>
{
    private readonly IWidget<StopwatchSpectatedViewModel> stopwatch;
    private readonly IDriverDetailService driverDetails;

    public StopwatchViewWidget(IWidget<StopwatchSpectatedViewModel> stopwatch, IDriverDetailService driverDetails)
    {
        this.stopwatch = stopwatch;
        this.driverDetails = driverDetails;
    }

    public string Key => StopwatchSpectatedWidget.WidgetKey;

    public StopwatchView? GetViewModel()
    {
        var model = stopwatch.GetViewModel();
        if (model?.Car is not { } car)
            return null;

        var driver = driverDetails.GetDriverBasicDetails().FirstOrDefault(details => details.VehicleIdx == car.VehicleIdx);
        return new StopwatchView(model, car, driver);
    }
}
