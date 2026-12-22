using RacingBroadcastTools.Application.Common.Utility;
using RacingBroadcastTools.Application.Widgets.Common;
using RacingBroadcastTools.Application.Widgets.Stopwatch.Models;

namespace RacingBroadcastTools.Desktop.Widgets.Stopwatches;

internal sealed class StopwatchListDemoData : IDemoDataProvider<StopwatchListView>
{
    private const double StartSpacingSeconds = 8;
    private const double LapSeconds = 24;
    private const double HoldSeconds = 4;
    private const double WindowSeconds = 150;
    private const double WarmupSeconds = 30;
    private const double InvalidFromProgress = 0.6;
    private const int MaxCars = 4;
    private const int PoleLapMs = 80512;
    private const int GridSpacingMs = 45;
    private const int OutLapExtraMs = 31000;
    private const double SectorShareVariation = 0.0015;

    private static readonly int[] LapDeltasMs = [-214, 335, -488, 612, -41, 198, -702, 15, 270, -133, 502, -356];

    private readonly record struct Lap(int Vehicle, int Sector1, int Sector2, int Sector3)
    {
        public int Sector1And2 => Sector1 + Sector2;
        public int Total => Sector1 + Sector2 + Sector3;
    }

    public StopwatchListView Create()
    {
        var time = DemoRace.Seconds + WarmupSeconds;
        var classification = Classify(time);

        var entries = new List<StopwatchEntry>(MaxCars);
        var first = Math.Max(0, (int)Math.Floor((time - LapSeconds - HoldSeconds) / StartSpacingSeconds) + 1);
        for (var k = first; Start(k) <= time && entries.Count < MaxCars; k++)
            entries.Add(BuildEntry(k, time - Start(k), classification));

        var ranked = classification.OrderBy(lap => lap.Total).ThenBy(lap => lap.Vehicle).ToArray();
        var model = new StopwatchListViewModel
        {
            GameYear = DemoRace.Game,
            FastestLap = Fastest(ranked[0]),
            SecondFastestLap = Fastest(ranked[1]),
            Cars = entries.Select(entry => entry.Car).ToList(),
        };

        return new StopwatchListView(model, entries);
    }

    private static StopwatchEntry BuildEntry(int k, double elapsed, Lap[] classification)
    {
        var lap = LapOf(k);
        var start = Start(k);
        var finished = elapsed >= LapSeconds;
        var progress = Math.Min(1, elapsed / LapSeconds);

        var car = new StopwatchCar
        {
            VehicleIdx = (byte)lap.Vehicle,
            Position = (byte)Position(classification, lap.Vehicle),
            LastLapTime = TimeUtility.MillisecondsToTime(finished ? lap.Total : lap.Total + OutLapExtraMs),
            CurrentTime = TimeUtility.MillisecondsToTime((long)(progress * lap.Total), 1),
            IsLapValid = !(IsInvalid(k) && progress >= InvalidFromProgress),
            LapProgress = (int)(progress * 100),
            TyreCompoundVisual = k % 4 == 3 ? "Medium" : "Soft",
        };

        var sector1Progress = (double)lap.Sector1 / lap.Total;
        if (progress >= sector1Progress)
            ApplySector1(car, lap, Classify(start + sector1Progress * LapSeconds));

        var sector2Progress = (double)lap.Sector1And2 / lap.Total;
        if (progress >= sector2Progress)
            ApplySector2(car, lap, Classify(start + sector2Progress * LapSeconds));

        if (finished && !IsInvalid(k))
            ApplyLap(car, lap, Classify(start + LapSeconds, excludedLap: k));

        return new StopwatchEntry(car, DemoRace.Driver(lap.Vehicle));
    }

    private static void ApplySector1(StopwatchCar car, Lap lap, Lap[] classification)
    {
        var pole = Pole(classification);
        car.Sector1TimeStatus = Compare(lap.Sector1, classification.Min(best => best.Sector1), classification[lap.Vehicle].Sector1);
        car.Sector1GapToLeader = TimeUtility.MillisecondsToDifference(lap.Sector1 - pole.Sector1);
        car.Sector1TimeStatusRelativeToPole = CompareToPole(lap.Sector1, pole.Sector1);
    }

    private static void ApplySector2(StopwatchCar car, Lap lap, Lap[] classification)
    {
        var pole = Pole(classification);
        car.Sector2TimeStatus = Compare(lap.Sector2, classification.Min(best => best.Sector2), classification[lap.Vehicle].Sector2);
        car.Sector2GapToLeader = TimeUtility.MillisecondsToDifference(lap.Sector1And2 - pole.Sector1And2);
        car.Sector2TimeStatusRelativeToPole = CompareToPole(lap.Sector1And2, pole.Sector1And2);
    }

    private static void ApplyLap(StopwatchCar car, Lap lap, Lap[] classificationBefore)
    {
        var pole = Pole(classificationBefore);
        var personalBest = classificationBefore[lap.Vehicle];
        car.Sector3TimeStatus = Compare(lap.Sector3, classificationBefore.Min(best => best.Sector3), personalBest.Sector3);
        car.Sector3GapToLeader = TimeUtility.MillisecondsToDifference(lap.Sector3 - pole.Sector3);
        car.LapTimeStatus = Compare(lap.Total, pole.Total, personalBest.Total);
        car.LapGapToLeader = TimeUtility.MillisecondsToDifference(lap.Total - pole.Total);
        car.LapTimeStatusRelativeToPole = CompareToPole(lap.Total, pole.Total);
        car.LapProgress = 100;
    }

    private static Lap[] Classify(double time, int excludedLap = -1)
    {
        var best = new Lap[DemoRace.Count];
        for (var vehicle = 0; vehicle < best.Length; vehicle++)
            best[vehicle] = Baseline(vehicle);

        var first = Math.Max(0, (int)Math.Floor((time - WindowSeconds - LapSeconds) / StartSpacingSeconds) + 1);
        var last = (int)Math.Floor((time - LapSeconds) / StartSpacingSeconds);
        for (var k = first; k <= last; k++)
        {
            if (k == excludedLap || IsInvalid(k))
                continue;

            var lap = LapOf(k);
            if (lap.Total < best[lap.Vehicle].Total)
                best[lap.Vehicle] = lap;
        }

        return best;
    }

    private static int Position(Lap[] classification, int vehicle)
    {
        var own = classification[vehicle].Total;
        var position = 1;
        foreach (var lap in classification)
        {
            if (lap.Total < own || (lap.Total == own && lap.Vehicle < vehicle))
                position++;
        }

        return position;
    }

    private static Lap Pole(Lap[] classification)
    {
        var pole = classification[0];
        foreach (var lap in classification)
        {
            if (lap.Total < pole.Total)
                pole = lap;
        }

        return pole;
    }

    private static SectorTimeStatus Compare(int time, int sessionBest, int personalBest)
    {
        if (time <= sessionBest)
            return SectorTimeStatus.FasterThanLeader;

        return time <= personalBest ? SectorTimeStatus.PersonalBest : SectorTimeStatus.NoImprovement;
    }

    private static SectorTimeStatus CompareToPole(int time, int pole) =>
        time <= pole ? SectorTimeStatus.PersonalBest : SectorTimeStatus.NoImprovement;

    private static double Start(int k) => k * StartSpacingSeconds;

    private static bool IsInvalid(int k) => k % 7 == 5;

    private static Lap LapOf(int k)
    {
        var vehicle = DemoRace.GridOrder[k % DemoRace.GridOrder.Count];
        var total = Baseline(vehicle).Total + LapDeltasMs[k % LapDeltasMs.Length];
        return Split(vehicle, total, 0.331 + SectorShareVariation * Math.Sin(k * 2.1), 0.336 + SectorShareVariation * Math.Cos(k * 1.7));
    }

    private static Lap Baseline(int vehicle) =>
        Split(vehicle, PoleLapMs + DemoRace.GridSlot(vehicle) * GridSpacingMs, 0.331, 0.336);

    private static Lap Split(int vehicle, int total, double sector1Share, double sector2Share)
    {
        var sector1 = (int)Math.Round(total * sector1Share);
        var sector2 = (int)Math.Round(total * sector2Share);
        return new Lap(vehicle, sector1, sector2, total - sector1 - sector2);
    }

    private static FastestQualifyingLap Fastest(Lap lap) => new()
    {
        Driver = DemoRace.Driver(lap.Vehicle),
        LapTime = TimeUtility.MillisecondsToTime(lap.Total),
        Sector1Time = TimeUtility.MillisecondsToTime(lap.Sector1),
        Sector1And2Time = TimeUtility.MillisecondsToTime(lap.Sector1And2),
    };
}
