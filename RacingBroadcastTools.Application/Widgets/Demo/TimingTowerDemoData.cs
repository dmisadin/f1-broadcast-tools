using RacingBroadcastTools.Application.Common.Utility;
using RacingBroadcastTools.Application.Widgets.TimingTower;
using RacingBroadcastTools.Application.Widgets.TimingTower.Models;
using RacingBroadcastTools.Domain.Common;
using RacingBroadcastTools.Domain.Enums;

namespace RacingBroadcastTools.Application.Widgets.Demo;

internal sealed class TimingTowerDemoData : IDemoDataProvider<TimingTowerViewModel>
{
    private const byte TotalLaps = 20;
    private const int PittingVehicle = 7;
    private const double FlagCycleSeconds = 60;

    private static readonly AdditionalInfoType[] AdditionalInfoCycle =
    [
        AdditionalInfoType.None,
        AdditionalInfoType.PositionsGained,
        AdditionalInfoType.NumPitStops,
        AdditionalInfoType.Penalties,
        AdditionalInfoType.Warnings,
    ];

    private static readonly string[] Compounds = ["Soft", "Medium", "Hard"];

    public string Key => TimingTowerWidget.WidgetKey;

    public TimingTowerViewModel Create()
    {
        var time = DemoRace.Seconds;
        var lapIndex = (int)(time / DemoRace.LapSeconds);
        var currentLap = (byte)(lapIndex % TotalLaps + 1);
        var fastestLapVehicle = currentLap > 1 ? DemoRace.GridOrder[lapIndex % 6] : -1;
        var pitWindow = time % 90 is >= 30 and < 40;

        var running = Enumerable.Range(0, DemoRace.Count)
            .Where(vehicleIdx => vehicleIdx != DemoRace.RetiredVehicle)
            .Select(vehicleIdx => (VehicleIdx: vehicleIdx, Distance: DemoRace.Distance(vehicleIdx, time)))
            .OrderByDescending(car => car.Distance)
            .ToList();

        var drivers = new List<DriverTimingDetails>(DemoRace.Count);
        for (var index = 0; index < running.Count; index++)
        {
            var (vehicleIdx, distance) = running[index];
            var intervalMs = index == 0 ? 0 : (long)Math.Round((running[index - 1].Distance - distance) * 1000);
            var gap = index == 0 ? "Interval" : intervalMs == 0 ? "-" : $"+{TimeUtility.MillisecondsToTime(intervalMs)}";

            drivers.Add(CreateDriver(vehicleIdx, (byte)(index + 1), gap, currentLap, ResultStatus.Active,
                isInPits: pitWindow && vehicleIdx == PittingVehicle,
                hasFastestLap: vehicleIdx == fastestLapVehicle));
        }

        drivers.Add(CreateDriver(DemoRace.RetiredVehicle, (byte)DemoRace.Count, ResultStatus.Retired.GetShortLabel(), currentLap,
            ResultStatus.Retired, isInPits: false, hasFastestLap: false));

        var (yellowFlags, safetyCar) = Flags(time);

        return new TimingTowerViewModel
        {
            GameYear = DemoRace.Game,
            IsRaceSession = true,
            IsSessionFinished = false,
            CurrentLap = currentLap,
            TotalLaps = TotalLaps,
            SafetyCarStatus = safetyCar,
            SectorYellowFlags = yellowFlags,
            ShowAdditionalInfo = AdditionalInfoCycle[(int)(time / 8) % AdditionalInfoCycle.Length],
            SessionTimeLeft = null,
            DriverTimingDetails = drivers,
            SpectatorCarIdx = DemoRace.SpectatedVehicle,
        };
    }

    private static DriverTimingDetails CreateDriver(int vehicleIdx, byte position, string gap, byte currentLap,
        ResultStatus resultStatus, bool isInPits, bool hasFastestLap)
    {
        var driver = DemoRace.Driver(vehicleIdx);
        var gridSlot = DemoRace.GridSlot(vehicleIdx);

        return new DriverTimingDetails
        {
            VehicleIdx = vehicleIdx,
            Position = position,
            TeamId = driver.TeamId,
            TeamDetails = driver.TeamDetails,
            Name = driver.Name,
            TyreAge = (byte)((currentLap + vehicleIdx) % 15),
            VisualTyreCompound = Compounds[vehicleIdx % Compounds.Length],
            Gap = gap,
            ResultStatus = resultStatus,
            DriverStatus = isInPits ? DriverStatus.InLap : DriverStatus.OnTrack,
            Penalties = gridSlot == 5 ? 5 : 0,
            Warnings = (byte)(gridSlot switch { 9 => 2, 12 => 1, _ => 0 }),
            HasFastestLap = hasFastestLap,
            IsInPits = isInPits,
            NumPitStops = (byte)(vehicleIdx % 4 == 0 ? 2 : vehicleIdx % 5 == 0 ? 0 : 1),
            PositionsGained = gridSlot + 1 - position,
        };
    }

    private static (bool[] YellowFlags, SafetyCarType SafetyCar) Flags(double time)
    {
        var phase = time % FlagCycleSeconds;
        if (phase is < 36 or >= 46)
            return ([false, false, false], SafetyCarType.None);

        return ((int)(time / FlagCycleSeconds) % 4) switch
        {
            0 => ([false, true, false], SafetyCarType.None),
            1 => ([true, false, true], SafetyCarType.None),
            2 => ([true, true, true], SafetyCarType.Full),
            _ => ([true, true, true], SafetyCarType.Virtual),
        };
    }
}
