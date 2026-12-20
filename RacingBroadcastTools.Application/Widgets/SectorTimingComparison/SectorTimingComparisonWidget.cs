using RacingBroadcastTools.Application.Common.Utility;
using RacingBroadcastTools.Application.DriverOverrides;
using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Application.State.ComputedStates;
using RacingBroadcastTools.Application.Widgets.Common;
using RacingBroadcastTools.Application.Widgets.SectorTimingComparison.Models;
using RacingBroadcastTools.Domain.Enums;

namespace RacingBroadcastTools.Application.Widgets.SectorTimingComparison;

public class SectorTimingComparisonWidget : IWidget<SectorTimingComparisonViewModel>
{
    public const string WidgetKey = "sector-timing-comparison";

    private readonly LatestLapTimeState latestLapTimeState;
    private readonly SessionHistoryState sessionHistoryState;
    private readonly SessionState sessionState;
    private readonly LapState lapState;
    private readonly CarStatusState carStatusState;
    private readonly IDriverOverrideService driverOverrideService;
    private readonly IWidgetSettings<SectorTimingComparisonSettings> settings;

    public SectorTimingComparisonWidget(LatestLapTimeState latestLapTimeState,
                                        SessionHistoryState sessionHistoryState,
                                        SessionState sessionState,
                                        LapState lapState,
                                        CarStatusState carStatusState,
                                        IDriverOverrideService driverOverrideService,
                                        IWidgetSettings<SectorTimingComparisonSettings> settings)
    {
        this.latestLapTimeState = latestLapTimeState; // use only for qualifying
        this.sessionHistoryState = sessionHistoryState;
        this.sessionState = sessionState; // get sessiontype Q or Race
        this.lapState = lapState;
        this.carStatusState = carStatusState;
        this.driverOverrideService = driverOverrideService;
        this.settings = settings;
    }

    public string Key => WidgetKey;

    public SectorTimingComparisonViewModel? GetViewModel()
    {
        if (latestLapTimeState?.State == null
            || sessionHistoryState?.State == null
            || sessionState?.State == null
            || lapState?.State == null
            || carStatusState?.State == null)
            return null;

        var currentSettings = settings.Current;

        var vehicleIdx = currentSettings.VehicleIdx ?? sessionState.State.SpectatorCarIndex;

        if (!lapState.State.TryGetValue(vehicleIdx, out var lapDetails))
            return null;

        var comparingVehicleIdx = currentSettings.ComparingVehicleIdx ?? lapState.GetVehicleIdxAtPosition(lapDetails.CarPosition + 1);

        if (comparingVehicleIdx == null)
            return null;

        if (!lapState.State.TryGetValue(comparingVehicleIdx.Value, out var comparingLapDetails))
            return null;

        var isRaceSession = sessionState.State.SessionType >= SessionType.Race;

        var sessionHistory = sessionHistoryState.GetModel(vehicleIdx);

        var previousLapAndIndex = currentSettings.LapNumber is int lapNumber
            ? sessionHistory?.LapHistoryDetails
                .Select((lap, idx) => new { lap, idx })
                .ElementAtOrDefault(lapNumber - 1)
            : null;

        if (previousLapAndIndex == null) // Fallback: get previous completed lap
            previousLapAndIndex = sessionHistory?.LapHistoryDetails
                .Select((lap, idx) => new { lap, idx })
                .LastOrDefault(l => l.lap.LapTimeInMS > 0);

        if (previousLapAndIndex == null)
            return null;

        var lap = previousLapAndIndex.lap;
        var lapIndex = previousLapAndIndex.idx;
        var comparingSessionHistory = sessionHistoryState.GetModel(comparingVehicleIdx.Value);
        var comparingLap = comparingSessionHistory?.LapHistoryDetails.ElementAtOrDefault(lapIndex);

        if (comparingLap == null || comparingLap.LapTimeInMS == 0) // Try to match laps with comparingCar's current lap
        {
            lapIndex--;
            lap = sessionHistory?.LapHistoryDetails.ElementAtOrDefault(lapIndex);
            comparingLap = comparingSessionHistory?.LapHistoryDetails.ElementAtOrDefault(lapIndex);

            if (lap == null || comparingLap == null)
                return null;
        }

        var carStatus = carStatusState.State.Details.ElementAtOrDefault(vehicleIdx);
        var comparingCarStatus = carStatusState.State.Details.ElementAtOrDefault(comparingVehicleIdx.Value);
        var driver = driverOverrideService.GetDriverBasicDetails(vehicleIdx);
        var comparingDriver = driverOverrideService.GetDriverBasicDetails(comparingVehicleIdx.Value);

        if (carStatus == null || comparingCarStatus == null || driver == null || comparingDriver == null)
            return null;

        var tyreUsedInTheLap = sessionHistory?.TyreStintHistoryDetails.FirstOrDefault(t => lapIndex <= t.EndLap)?.TyreVisualCompound;
        var comparingTyreUsedInTheLap = comparingSessionHistory?.TyreStintHistoryDetails.FirstOrDefault(t => lapIndex <= t.EndLap)?.TyreVisualCompound;

        return new SectorTimingComparisonViewModel
        {
            LapNumber = lapIndex + 1,
            DriverPreviousLapDetails = new DriverPreviousLapDetails
            {
                VehicleIdx = vehicleIdx,
                Position = lapDetails.CarPosition,
                VisualTyreCompound = (tyreUsedInTheLap ?? carStatus!.VisualTyreCompound).ToString(),
                Driver = driver,
                LapTiming = new LapTimingStatus
                {
                    LapTime = TimeUtility.MillisecondsToTime(lap.LapTimeInMS),
                    Sector1Time = TimeUtility.MillisecondsToTime(lap.Sector1TimeInMS),
                    Sector2Time = TimeUtility.MillisecondsToTime(lap.Sector2TimeInMS),
                    Sector3Time = TimeUtility.MillisecondsToTime(lap.Sector3TimeInMS)
                }
            },
            ComparingDriverPreviousLapDetails = new DriverPreviousLapDetails
            {
                VehicleIdx = comparingVehicleIdx.Value,
                Position = comparingLapDetails.CarPosition,
                VisualTyreCompound = (comparingTyreUsedInTheLap ?? comparingCarStatus!.VisualTyreCompound).ToString(),
                Driver = comparingDriver,
                LapTiming = new LapTimingStatus
                {
                    LapTime = TimeUtility.MillisecondsToDifference((long)comparingLap.LapTimeInMS - lap.LapTimeInMS) ?? "0.000",
                    Sector1Time = TimeUtility.MillisecondsToDifference((long)comparingLap.Sector1TimeInMS - lap.Sector1TimeInMS) ?? "0.000",
                    Sector2Time = TimeUtility.MillisecondsToDifference((long)comparingLap.Sector2TimeInMS - lap.Sector2TimeInMS) ?? "0.000",
                    Sector3Time = TimeUtility.MillisecondsToDifference((long)comparingLap.Sector3TimeInMS - lap.Sector3TimeInMS) ?? "0.000",
                    LapTimeStatus = LapTimingUtility.CompareSectorTimes(comparingLap.LapTimeInMS, lap.LapTimeInMS),
                    Sector1TimeStatus = LapTimingUtility.CompareSectorTimes(comparingLap.Sector1TimeInMS, lap.Sector1TimeInMS),
                    Sector2TimeStatus = LapTimingUtility.CompareSectorTimes(comparingLap.Sector2TimeInMS, lap.Sector2TimeInMS),
                    Sector3TimeStatus = LapTimingUtility.CompareSectorTimes(comparingLap.Sector3TimeInMS, lap.Sector3TimeInMS)
                }
            }
        };
    }
}
