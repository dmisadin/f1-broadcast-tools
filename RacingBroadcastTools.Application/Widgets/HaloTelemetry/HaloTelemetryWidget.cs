using RacingBroadcastTools.Application.DriverOverrides;
using RacingBroadcastTools.Application.Drivers.Models;
using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Application.Widgets.HaloTelemetry.Models;
using RacingBroadcastTools.Domain.Enums;

namespace RacingBroadcastTools.Application.Widgets.HaloTelemetry;

public class HaloTelemetryWidget : IWidget<HaloTelemetryViewModel>
{
    public const string WidgetKey = "halo-telemetry";

    private readonly CarTelemetryState carTelemetryState;
    private readonly SessionState sessionState;
    private readonly CarStatusState carStatusState;
    private readonly IDriverOverrideService driverOverrideService;
    private readonly LapState lapState;

    public HaloTelemetryWidget(CarTelemetryState carTelemetryState, 
                                         SessionState sessionState, 
                                         CarStatusState carStatusState, 
                                         IDriverOverrideService driverOverrideService,
                                         LapState lapState)
    {
        this.carTelemetryState = carTelemetryState;
        this.sessionState = sessionState;
        this.carStatusState = carStatusState;
        this.driverOverrideService = driverOverrideService;
        this.lapState = lapState;
    }

    public string Key => WidgetKey;

    public HaloTelemetryViewModel? GetViewModel()
    {
        if (carTelemetryState?.State == null
            || sessionState?.State == null)
            return null;

        var vehicleIdx = sessionState.State.SpectatorCarIndex;

        if (vehicleIdx == 255)
            vehicleIdx = sessionState.State.Header.PlayerCarIndex;

        var carTelemetry = carTelemetryState.State.CarTelemetryDetails.ElementAtOrDefault(vehicleIdx);

        if (carTelemetry == null)
            return null;

        var carStatus = carStatusState.State?.Details.ElementAtOrDefault(vehicleIdx);
        double maxRpm = carStatus?.MaxRPM ?? 13500;
        double idleRpm = carStatus?.IdleRPM ?? 3000;

        DriverBasicDetails? nextDriver = null;
        var driverLapState = lapState.GetModel(vehicleIdx);

        if (driverLapState != null && driverLapState.CarPosition > 1)
        {
            var nextDriverVehicleIdx = lapState.State.Values.ToList().FindIndex(driver => driver.CarPosition == driverLapState.CarPosition - 1);
            nextDriver = driverOverrideService.GetDriverBasicDetails(nextDriverVehicleIdx);
        }

        return new HaloTelemetryViewModel
        {
            VehicleIdx = vehicleIdx,
            Speed = carTelemetry.Speed,
            Throttle = carTelemetry.Throttle,
            Brake = carTelemetry.Brake,
            Gear = carTelemetry.Gear,
            EngineRPM = carTelemetry.EngineRPM,
            EngineRPMPercentage = 1 - ((carTelemetry.EngineRPM - idleRpm) / (maxRpm - idleRpm)),
            DRS = carTelemetry.DRS,
            Position = driverLapState?.CarPosition ?? 0,
            ErsDeployMode = carStatus?.ErsDeployMode ?? ERSDeployMode.None,
            Driver = driverOverrideService.GetDriverBasicDetails(vehicleIdx),
            NextDriver = nextDriver,
        };
    }
}
