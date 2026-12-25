using RacingBroadcastTools.Application.Drivers.Models;
using RacingBroadcastTools.Application.Widgets.HaloTelemetry;
using RacingBroadcastTools.Application.Widgets.HaloTelemetry.Models;
using RacingBroadcastTools.Domain.Enums;
using RacingBroadcastTools.Domain.Teams;

namespace RacingBroadcastTools.Application.Widgets.Demo;

internal sealed class HaloTelemetryDemoData : IDemoDataProvider<HaloTelemetryViewModel>
{
    private const double LapSeconds = 30;
    private const double IdleRpm = 4000;
    private const double MaxRpm = 13000;

    private static readonly (double Time, double Speed)[] SpeedTrace =
    [
        (0.0, 150), (8.0, 318), (9.4, 112), (10.2, 108), (14.5, 268), (15.4, 172), (16.3, 166),
        (20.0, 292), (20.8, 208), (21.6, 204), (24.0, 252), (25.6, 96), (26.6, 84), (30.0, 150),
    ];

    private static readonly int[] GearFloors = [0, 75, 110, 145, 180, 215, 250, 285, 340];

    private static readonly long StartTimestamp = System.Diagnostics.Stopwatch.GetTimestamp();

    private readonly DriverBasicDetails driver = CreateDriver(0, "Player", Team.AstonMartin);
    private readonly DriverBasicDetails nextDriver = CreateDriver(1, "Rival", Team.McLaren);

    public string Key => HaloTelemetryWidget.WidgetKey;

    public HaloTelemetryViewModel Create()
    {
        var time = System.Diagnostics.Stopwatch.GetElapsedTime(StartTimestamp).TotalSeconds % LapSeconds;
        var (speed, slope) = SampleSpeed(time);

        var accelerating = slope > 3;
        var braking = slope < -25;
        var drs = accelerating && time is >= 2.5 and < 8.0;

        var gear = Array.FindLastIndex(GearFloors, floor => speed >= floor) + 1;
        gear = Math.Clamp(gear, 1, 8);
        var bandFloor = GearFloors[gear - 1];
        var bandCeiling = GearFloors[gear];
        var rpmFill = 0.45 + 0.53 * Math.Clamp((speed - bandFloor) / (bandCeiling - bandFloor), 0, 1);

        return new HaloTelemetryViewModel
        {
            VehicleIdx = 0,
            Speed = (ushort)Math.Round(speed),
            Throttle = accelerating ? 1f : braking ? 0f : 0.45f,
            Brake = braking ? (float)Math.Clamp(-slope / 160, 0.35, 1) : 0f,
            Gear = (sbyte)gear,
            EngineRPM = (ushort)(IdleRpm + rpmFill * (MaxRpm - IdleRpm)),
            EngineRPMPercentage = 1 - rpmFill,
            DRS = drs,
            Position = 2,
            ErsDeployMode = drs ? ERSDeployMode.Overtake : time is >= 16.3 and < 20 ? ERSDeployMode.Hotlap : ERSDeployMode.Medium,
            Driver = driver,
            NextDriver = nextDriver,
        };
    }

    private static (double Speed, double Slope) SampleSpeed(double time)
    {
        for (var i = 1; i < SpeedTrace.Length; i++)
        {
            var (t1, v1) = SpeedTrace[i];
            if (time > t1)
                continue;

            var (t0, v0) = SpeedTrace[i - 1];
            var slope = (v1 - v0) / (t1 - t0);
            return (v0 + slope * (time - t0), slope);
        }

        return (SpeedTrace[^1].Speed, 0);
    }

    private static DriverBasicDetails CreateDriver(int vehicleIdx, string name, Team team) => new()
    {
        VehicleIdx = vehicleIdx,
        TeamId = team,
        TeamDetails = GameSpecifics.GetTeamDetails(GameYear.F125, team),
        Name = name,
    };
}
