using RacingBroadcastTools.Application.DriverOverrides;
using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Application.Widgets.SpeedTrapLeaderboard.Models;

namespace RacingBroadcastTools.Application.Widgets.SpeedTrapLeaderboard;

public class SpeedTrapLeaderboardWidget : IWidget<IList<SpeedTrapCar>>
{
    public const string WidgetKey = "speed-trap-leaderboard";

    private readonly LapState lapState;
    private readonly IDriverOverrideService driverOverrideService;
    private readonly IWidgetSettings<SpeedTrapLeaderboardSettings> settings;

    public SpeedTrapLeaderboardWidget(LapState lapState,
                                      IDriverOverrideService driverOverrideService,
                                      IWidgetSettings<SpeedTrapLeaderboardSettings> settings)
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
