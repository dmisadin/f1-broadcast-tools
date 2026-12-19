using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Application.Widgets.Minimap.Models;
using RacingBroadcastTools.Domain.Constants;
using RacingBroadcastTools.Domain.Enums;
using RacingBroadcastTools.Domain.Teams;

namespace RacingBroadcastTools.Application.Widgets.Minimap;

public class MinimapWidget : IWidget<MinimapViewModel>
{
    public const string WidgetKey = "minimap";

    private TrackDetails? trackDetails;

    private readonly MotionState _motionState;
    private readonly SessionState _sessionState;
    private readonly ParticipantsState _participantsState;
    private readonly LapState _lapState;

    public MinimapWidget(MotionState motionState, 
                        SessionState sessionState, 
                        ParticipantsState participantsState, 
                        LapState lapState)
    {
        _motionState = motionState;
        _sessionState = sessionState;
        _participantsState = participantsState;
        _lapState = lapState;
    }

    public string Key => WidgetKey;

    public MinimapViewModel? GetViewModel()
    {
        SetTrackDetails();
        if (_motionState == null || this.trackDetails == null) return null;

        var cars = _motionState.State
                    .Where(m => _lapState.State.TryGetValue(m.Key, out var car) 
                                && (car.ResultStatus == ResultStatus.Active || car.ResultStatus == ResultStatus.Finished))
                    .Select(car => new MinimapCar
                    {
                        X = Normalize(car.Value.WorldPositionX, trackDetails.minX, trackDetails.maxX) * 100f,
                        Y = Normalize(car.Value.WorldPositionZ, trackDetails.minZ, trackDetails.maxZ) * 100f,
                        Rotation = car.Value.Yaw * (180f / MathF.PI),
                        VehicleIdx = car.Key,
                        TeamColor = GetTeamColor(car.Key)
                    })
                    .ToList();

        return new MinimapViewModel { TrackId = trackDetails.Id, Cars = cars, SpectatorCarIdx = 255, Rotation = trackDetails.rotation };
    }

    private float Normalize(float value, float min, float max) => (value - min) / (max - min);

    private void SetTrackDetails()
    {
        if (_sessionState.State == null || _sessionState.State.TrackId == trackDetails?.Id) return;

        if (Tracks.AllTracks.TryGetValue(_sessionState.State.TrackId, out var track))
            this.trackDetails = track;
    }

    private string GetTeamColor(int vehicleIdx)
    {
        if (_participantsState.State == null) return "white";

        var teamId = _participantsState.State.ParticipantList.ElementAtOrDefault(vehicleIdx)?.TeamId;

        if (teamId == null) return "white";

        var gameYear = _participantsState.State.Header.GameYear;

        return GameSpecifics.GetTeamDetails(gameYear, teamId ?? Team.Undefined)?.PrimaryColor ?? "white";
    }
}
