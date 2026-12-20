using RacingBroadcastTools.Application.DriverOverrides;
using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Application.Widgets.TyreStintComparison.Models;
using RacingBroadcastTools.Domain.Constants;
using RacingBroadcastTools.Domain.Enums;
using RacingBroadcastTools.Domain.Telemetry.SessionHistory;

namespace RacingBroadcastTools.Application.Widgets.TyreStintComparison;

public class TyreStintComparisonWidget : IWidget<TyreStintComparisonViewModel>
{
    public const string WidgetKey = "tyre-stint-comparison";

    private readonly SessionHistoryState sessionHistoryState;
    private readonly SessionState sessionState;
    private readonly LapState lapState;
    private readonly IDriverOverrideService driverOverrideService;
    private readonly IWidgetSettings<TyreStintComparisonSettings> settings;

    public TyreStintComparisonWidget(SessionHistoryState sessionHistoryState,
                                     SessionState sessionState,
                                     LapState lapState,
                                     IDriverOverrideService driverOverrideService,
                                     IWidgetSettings<TyreStintComparisonSettings> settings)
    {
        this.sessionHistoryState = sessionHistoryState;
        this.sessionState = sessionState;
        this.lapState = lapState;
        this.driverOverrideService = driverOverrideService;
        this.settings = settings;
    }

    public string Key => WidgetKey;

    public TyreStintComparisonViewModel? GetViewModel()
    {
        if (sessionHistoryState?.State == null)
            return null;

        List<int> carIdxs = new List<int>();
        var selectedVehicles = settings.Current.SelectedVehicles;

        if (selectedVehicles.Count > 0)
        {
            carIdxs.AddRange(selectedVehicles);
        }
        else if (sessionState?.State != null)
        {
            int spectatedCarIdx = sessionState.State.SpectatorCarIndex;
            var spectatedAndFollowingVehicleIdxs = lapState.GetCarAndFollowingCarVehicleIdx(spectatedCarIdx);

            if (spectatedAndFollowingVehicleIdxs != null)
                carIdxs.AddRange(spectatedAndFollowingVehicleIdxs);
        }
        else
            return null;

        var selectedVehicleSessionHistories = sessionHistoryState.GetModels(carIdxs);
        byte currentLap = lapState.GetLeadingLapNumber();
        byte totalLaps = sessionState?.State?.TotalLaps ?? 1;

        var pitStopLapMarkers = new HashSet<byte> { 1 };

        var cars = new List<CarTyreStints>();

        foreach (var v in selectedVehicleSessionHistories)
        {
            var carTyreStints = new CarTyreStints
            {
                Driver = driverOverrideService.GetDriverBasicDetails(v.CarIdx),
                TyreStints = new List<TyreStint>()
            };

            TyreStintHistoryDetails? previousStint = null;

            foreach (var t in v.TyreStintHistoryDetails)
            {
                byte? endLap = t.EndLap == byte.MaxValue ? null : (byte)(t.EndLap + 1);

                bool hasFinished = lapState.GetModel(v.CarIdx)?.ResultStatus != ResultStatus.Active;

                if (endLap == null && hasFinished)
                {
                    endLap = v.LapHistoryDetails.Select((l, index) => new
                                                {
                                                    LapIndex = (byte)index,
                                                    l.LapTimeInMS
                                                })
                                                .FirstOrDefault(l => l.LapTimeInMS == 0)
                                                ?.LapIndex;
                }
                byte endLapOrCurrentLap = endLap ?? currentLap;
                int duration = previousStint == null
                    ? endLapOrCurrentLap
                    : endLapOrCurrentLap - (previousStint.EndLap + 1);

                pitStopLapMarkers.Add(endLapOrCurrentLap);

                carTyreStints.TyreStints.Add(new TyreStint
                {
                    TyreCompound = t.TyreVisualCompound.ToString().ToLower(),
                    TyreColor = Tyres.Colors.GetValueOrDefault(t.TyreVisualCompound) ?? "#fff",
                    StartLap = (byte)(endLapOrCurrentLap - duration + 1),
                    EndLap = endLap,
                    Duration = (byte)duration
                });

                previousStint = t;
            }

            cars.Add(carTyreStints);
        }

        pitStopLapMarkers.Add(totalLaps);

        return new TyreStintComparisonViewModel
        {
            TotalLaps = totalLaps,
            Cars = cars,
            PitStopLapMarkers = pitStopLapMarkers.OrderBy(lap => lap).ToList()
        };
    }
}
