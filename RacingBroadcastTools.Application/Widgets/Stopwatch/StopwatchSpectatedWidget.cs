using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Application.State.ComputedStates;
using RacingBroadcastTools.Application.Widgets.Stopwatch.Models;

namespace RacingBroadcastTools.Application.Widgets.Stopwatch;

public class StopwatchSpectatedWidget : StopwatchWidgetBase, IWidget<StopwatchSpectatedViewModel>
{
    public const string WidgetKey = "stopwatch-spectated";

    public StopwatchSpectatedWidget(LapState lapState,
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

    public StopwatchSpectatedViewModel? GetViewModel()
    {
        if (sessionState?.State == null) return null;

        return GenerateSingle(sessionState.State.SpectatorCarIndex);
    }

    private StopwatchSpectatedViewModel? GenerateSingle(byte vehicleIdx)
    {
        if (lapState?.State == null || participantsState?.State == null || sessionState?.State == null)
            return null;

        var fastestLap = personalBestLapState.GetFastestLap();
        var secondFastestLap = personalBestLapState.GetSecondFastestLap();

        return new StopwatchSpectatedViewModel
        {
            GameYear = sessionState.State.Header.GameYear,
            FastestLap = GetFastestLapDetails(fastestLap),
            SecondFastestLap = GetFastestLapDetails(secondFastestLap),
            Car = BuildStopwatchCar(vehicleIdx)
        };
    }
}
