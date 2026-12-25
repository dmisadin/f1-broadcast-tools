using RacingBroadcastTools.Application.Common.Utility;
using RacingBroadcastTools.Application.Widgets.Common;
using RacingBroadcastTools.Application.Widgets.Stopwatch;
using RacingBroadcastTools.Application.Widgets.Stopwatch.Models;

namespace RacingBroadcastTools.Application.Widgets.Demo;

internal sealed class StopwatchSpectatedDemoData : IDemoDataProvider<StopwatchSpectatedViewModel>
{
    private const double LapSeconds = 36;
    private const double DisplayedLapSeconds = 81;
    private const double ResultSeconds = 4;

    private sealed record LapOutcome(string LapTime, string Sector1Gap, string Sector2Gap, string LapGap,
        SectorTimeStatus Sector1, SectorTimeStatus Sector2, SectorTimeStatus Sector3, SectorTimeStatus Lap, SectorTimeStatus RelativeToPole);

    private static readonly LapOutcome Improved = new("1:20.211", "-0.112", "-0.205", "-0.301",
        SectorTimeStatus.FasterThanLeader, SectorTimeStatus.FasterThanLeader, SectorTimeStatus.PersonalBest,
        SectorTimeStatus.FasterThanLeader, SectorTimeStatus.FasterThanLeader);

    private static readonly LapOutcome Slower = new("1:21.029", "+0.245", "+0.388", "+0.517",
        SectorTimeStatus.PersonalBest, SectorTimeStatus.NoImprovement, SectorTimeStatus.NoImprovement,
        SectorTimeStatus.NoImprovement, SectorTimeStatus.NoImprovement);

    private static readonly FastestQualifyingLap RivalPole = Fastest(3, "1:20.512", "26.801", "53.990");
    private static readonly FastestQualifyingLap RivalSecond = Fastest(8, "1:20.733", "26.912", "54.104");
    private static readonly FastestQualifyingLap OwnPole = Fastest(DemoRace.SpectatedVehicle, Improved.LapTime, "26.689", "53.785");

    public string Key => StopwatchSpectatedWidget.WidgetKey;

    public StopwatchSpectatedViewModel Create()
    {
        var time = DemoRace.Seconds;
        var lapNumber = (int)(time / LapSeconds);
        var lapTime = time % LapSeconds;
        var progress = lapTime / LapSeconds;

        var current = Outcome(lapNumber);
        var previous = lapNumber > 0 ? Outcome(lapNumber - 1) : null;
        var invalid = lapNumber % 5 == 3 && progress > 0.5;

        var car = new StopwatchCar
        {
            VehicleIdx = DemoRace.SpectatedVehicle,
            Position = (byte)(previous == Improved ? 1 : 2),
            LastLapTime = previous?.LapTime ?? "1:21.402",
            CurrentTime = TimeUtility.MillisecondsToTime((long)(lapTime / LapSeconds * DisplayedLapSeconds * 1000), 1),
            IsLapValid = !invalid,
            LapProgress = (int)(progress * 100),
            TyreCompoundVisual = "Soft",
        };

        if (previous is not null && lapTime < ResultSeconds)
        {
            ApplySector1(car, previous);
            ApplySector2(car, previous);
            car.Sector3TimeStatus = previous.Sector3;
            car.LapTimeStatus = previous.Lap;
            car.LapGapToLeader = previous.LapGap;
            car.LapTimeStatusRelativeToPole = previous.RelativeToPole;
        }
        else
        {
            if (progress >= 1 / 3d)
                ApplySector1(car, current);
            if (progress >= 2 / 3d)
                ApplySector2(car, current);
        }

        var ownPole = previous == Improved;
        return new StopwatchSpectatedViewModel
        {
            GameYear = DemoRace.Game,
            FastestLap = ownPole ? OwnPole : RivalPole,
            SecondFastestLap = ownPole ? RivalPole : RivalSecond,
            Car = car,
        };
    }

    private static LapOutcome Outcome(int lapNumber) => lapNumber % 2 == 0 ? Improved : Slower;

    private static void ApplySector1(StopwatchCar car, LapOutcome outcome)
    {
        car.Sector1TimeStatus = outcome.Sector1;
        car.Sector1GapToLeader = outcome.Sector1Gap;
        car.Sector1TimeStatusRelativeToPole = outcome.RelativeToPole;
    }

    private static void ApplySector2(StopwatchCar car, LapOutcome outcome)
    {
        car.Sector2TimeStatus = outcome.Sector2;
        car.Sector2GapToLeader = outcome.Sector2Gap;
        car.Sector2TimeStatusRelativeToPole = outcome.RelativeToPole;
    }

    private static FastestQualifyingLap Fastest(int vehicleIdx, string lapTime, string sector1, string sector1And2) => new()
    {
        Driver = DemoRace.Driver(vehicleIdx),
        LapTime = lapTime,
        Sector1Time = sector1,
        Sector1And2Time = sector1And2,
    };
}
