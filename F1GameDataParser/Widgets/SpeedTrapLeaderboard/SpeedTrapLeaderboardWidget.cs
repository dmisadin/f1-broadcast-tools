using F1GameDataParser.Services;
using F1GameDataParser.State;
using F1GameDataParser.Widgets.SpeedTrapLeaderboard.Models;

namespace F1GameDataParser.Widgets.SpeedTrapLeaderboard;

public class SpeedTrapLeaderboardWidget : IWidget<IList<SpeedTrapCar>>
{
    public const string WidgetKey = "speed-trap-leaderboard";

    private readonly LapState lapState;
    private readonly DriverOverrideService driverOverrideService;
    private readonly WidgetSettings<SpeedTrapLeaderboardSettings> settings;

    public SpeedTrapLeaderboardWidget(LapState lapState,
                                      DriverOverrideService driverOverrideService,
                                      WidgetSettings<SpeedTrapLeaderboardSettings> settings)
    {
        this.lapState = lapState;
        this.driverOverrideService = driverOverrideService;
        this.settings = settings;
    }

    public string Key => WidgetKey;

    public IList<SpeedTrapCar>? GetViewModel()
    {
        if (lapState?.State == null)
            return null;

        var sortedCars = lapState.GetAll().Select((l, index) => new
        {
            VehicleIdx = index,
            Speed = l.SpeedTrapFastestSpeed
        })
        .Where(x => x.Speed != 0)
        .OrderByDescending(x => x.Speed)
        .Select((x, index) => new
        {
            OrdinalNumber = index + 1,
            VehicleIdx = x.VehicleIdx,
            Speed = x.Speed
        });

        var selectedVehicles = settings.Current.SelectedVehicles;
        List<SpeedTrapCar> cars = new List<SpeedTrapCar>();
        int i = 0;

        foreach (var vehicle in sortedCars)
        {
            i++;
            if (i > 5 && !selectedVehicles.Contains(vehicle.VehicleIdx))
                continue;

            var fastestCar = cars.FirstOrDefault();
            short speed = 0;
            if (fastestCar == null && vehicle.Speed != null)
                speed = (short)Math.Round(vehicle.Speed.Value);
            else if (fastestCar != null && vehicle.Speed != null)
                speed = (short)Math.Round(vehicle.Speed.Value - fastestCar.Speed);

            var previousCar = cars.LastOrDefault();

            cars.Add(new SpeedTrapCar
            {
                VehicleIdx = vehicle.VehicleIdx,
                Driver = driverOverrideService.GetDriverBasicDetails(vehicle.VehicleIdx),
                Speed = speed,
                OrdinalNumber = vehicle.OrdinalNumber,
                NeedDivider = DoesRowNeedDivider(vehicle.OrdinalNumber, previousCar?.OrdinalNumber ?? 0)
            });
        }

        return cars;
    }

    private bool DoesRowNeedDivider(int position, int previousCarPosition)
    {
        return position - previousCarPosition > 1;
    }
}
