using RacingBroadcastTools.Application.Drivers.Models;
using RacingBroadcastTools.Application.Widgets.Demo;
using RacingBroadcastTools.Application.Widgets.Stopwatch.Models;

namespace RacingBroadcastTools.Desktop.Widgets.Stopwatches;

internal sealed class StopwatchViewDemoData : IDemoDataProvider<StopwatchView>
{
    private readonly IDemoDataProvider<StopwatchSpectatedViewModel> stopwatch;
    private readonly IDemoDataProvider<IReadOnlyList<DriverBasicDetails>> drivers;

    public StopwatchViewDemoData(IDemoDataProvider<StopwatchSpectatedViewModel> stopwatch,
                                 IDemoDataProvider<IReadOnlyList<DriverBasicDetails>> drivers)
    {
        this.stopwatch = stopwatch;
        this.drivers = drivers;
    }

    public string Key => stopwatch.Key;

    public StopwatchView Create()
    {
        var model = stopwatch.Create();
        var car = model.Car!;
        var driver = drivers.Create().FirstOrDefault(details => details.VehicleIdx == car.VehicleIdx);
        return new StopwatchView(model, car, driver);
    }
}
