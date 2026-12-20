using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Application.State.ComputedStates;
using RacingBroadcastTools.Application.Widgets.Stopwatch.Models;

namespace RacingBroadcastTools.Application.Widgets.Stopwatch;

public class StopwatchListWidget : StopwatchWidgetBase, IWidget<StopwatchListViewModel>
{
    public const string WidgetKey = "stopwatch-list";

    public StopwatchListWidget(LapState lapState,
                               ParticipantsState participantsState,
                               SessionState sessionState,
                               PersonalBestLapState personalBestLapState,
                               LatestLapTimeState latestLapTimeState,
                               DriversOnFlyingLapState driversOnFlyingLapState,
                               FastestSectorTimeState fastestSectorTimeState,
                               DriverOverrideState driverOverrideState,
                               CarStatusState carStatusState)
        : base(lapState, participantsState, sessionState, personalBestLapState, latestLapTimeState, driversOnFlyingLapState, fastestSectorTimeState, driverOverrideState, carStatusState)
    {
    }

    public string Key => WidgetKey;

    public StopwatchListViewModel? GetViewModel()
    {
        if (lapState?.State == null || participantsState?.State == null || sessionState?.State == null)
            return null;

        var vehicleIdxOnHotlap = FindDriversOnFlyingLap();
        var stopwatchCars = new List<StopwatchCar>();

        foreach (var vehicleIdx in vehicleIdxOnHotlap)
        {
            var car = BuildStopwatchCar(vehicleIdx);
            if (car != null)
            {
                stopwatchCars.Add(car);
            }
        }

        var fastestLap = personalBestLapState.GetFastestLap();
        var secondFastestLap = personalBestLapState.GetSecondFastestLap();

        return new StopwatchListViewModel
        {
            GameYear = sessionState.State.Header.GameYear,
            FastestLap = GetFastestLapDetails(fastestLap),
            SecondFastestLap = GetFastestLapDetails(secondFastestLap),
            Cars = stopwatchCars
        };
    }
}
