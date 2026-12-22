using RacingBroadcastTools.Application.Drivers;
using RacingBroadcastTools.Application.Widgets;
using RacingBroadcastTools.Application.Widgets.Stopwatch;
using RacingBroadcastTools.Application.Widgets.Stopwatch.Models;

namespace RacingBroadcastTools.Desktop.Widgets.Stopwatches;

internal sealed class StopwatchListViewWidget : IWidget<StopwatchListView>
{
    private readonly IWidget<StopwatchListViewModel> stopwatchList;
    private readonly IDriverDetailService driverDetails;

    public StopwatchListViewWidget(IWidget<StopwatchListViewModel> stopwatchList, IDriverDetailService driverDetails)
    {
        this.stopwatchList = stopwatchList;
        this.driverDetails = driverDetails;
    }

    public string Key => StopwatchListWidget.WidgetKey;

    public StopwatchListView? GetViewModel()
    {
        var model = stopwatchList.GetViewModel();
        if (model is null)
            return null;

        var cars = model.Cars?.ToList() ?? [];
        if (cars.Count == 0)
            return new StopwatchListView(model, []);

        var drivers = driverDetails.GetDriverBasicDetails().ToList();
        var entries = cars
            .Select(car => new StopwatchEntry(car, drivers.FirstOrDefault(driver => driver.VehicleIdx == car.VehicleIdx)))
            .ToList();

        return new StopwatchListView(model, entries);
    }
}
