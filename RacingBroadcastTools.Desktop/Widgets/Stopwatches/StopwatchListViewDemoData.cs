using RacingBroadcastTools.Application.Drivers.Models;
using RacingBroadcastTools.Application.Widgets.Demo;
using RacingBroadcastTools.Application.Widgets.Stopwatch.Models;

namespace RacingBroadcastTools.Desktop.Widgets.Stopwatches;

internal sealed class StopwatchListViewDemoData : IDemoDataProvider<StopwatchListView>
{
    private readonly IDemoDataProvider<StopwatchListViewModel> stopwatchList;
    private readonly IDemoDataProvider<IReadOnlyList<DriverBasicDetails>> drivers;

    public StopwatchListViewDemoData(IDemoDataProvider<StopwatchListViewModel> stopwatchList,
                                     IDemoDataProvider<IReadOnlyList<DriverBasicDetails>> drivers)
    {
        this.stopwatchList = stopwatchList;
        this.drivers = drivers;
    }

    public string Key => stopwatchList.Key;

    public StopwatchListView Create()
    {
        var model = stopwatchList.Create();
        var demoDrivers = drivers.Create();
        var entries = model.Cars
            .Select(car => new StopwatchEntry(car, demoDrivers.FirstOrDefault(driver => driver.VehicleIdx == car.VehicleIdx)))
            .ToList();

        return new StopwatchListView(model, entries);
    }
}
