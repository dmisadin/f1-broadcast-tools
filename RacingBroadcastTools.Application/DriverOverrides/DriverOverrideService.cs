using RacingBroadcastTools.Application.DriverOverrides.Dtos;
using RacingBroadcastTools.Application.Drivers;
using RacingBroadcastTools.Application.Drivers.Models;
using RacingBroadcastTools.Application.Players.Persistence;
using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Domain.DriverOverrides;
using RacingBroadcastTools.Domain.Teams;

namespace RacingBroadcastTools.Application.DriverOverrides
{
    public class DriverOverrideService : IDriverOverrideService
    {
        private readonly IPlayerQueries playerQueries;
        private readonly ParticipantsState participantsState;
        private readonly LapState lapState;
        private readonly DriverOverrideState driverOverrideState;
        private readonly IDriverDetailsBroadcaster driverDetailsBroadcaster;

        public DriverOverrideService(ParticipantsState participantsState,
                                    LapState lapState,
                                    DriverOverrideState driverOverrideState,
                                    IDriverDetailsBroadcaster driverDetailsBroadcaster,
                                    IPlayerQueries playerQueries)
        {
            this.participantsState = participantsState;
            this.lapState = lapState;
            this.driverOverrideState = driverOverrideState;
            this.driverDetailsBroadcaster = driverDetailsBroadcaster;
            this.playerQueries = playerQueries;
        }

        public List<DriverOverrideDto> GetAll()
        {
            if (participantsState.State == null || lapState.State == null)
                return new List<DriverOverrideDto>();

            var participants = participantsState.State.ParticipantList;
            var laps = lapState.State?.Select(kvp => kvp.Value).ToList();

            // Generate initial drivers list
            var drivers = participants.Zip(laps, (participant, lap) => new DriverOverrideDto
            {
                RacingNumber = participant.RaceNumber,
                Name = participant.Name,
                Position = lap.CarPosition,
                Team = participant.TeamId
            }).Where(d => d.Position > 0).ToList(); // Materializing the list here to avoid re-evaluations

            var driverOverrides = this.driverOverrideState.State.Select(d => new DriverPlayerDto
            {
                DriverId = d.Value.Id,
                PlayerId = d.Value.PlayerId,
                PlayerName = d.Value.Player.Name
            }).ToDictionary(d => d.DriverId);

            // Construct final list with indexed Id and lookup dictionary for Player
            return drivers.Select((d, index) => new DriverOverrideDto
            {
                Id = index,
                RacingNumber = d.RacingNumber,
                Name = d.Name,
                Position = d.Position,
                Team = d.Team,
                PlayerId = driverOverrides.TryGetValue(index, out var player) ? player.PlayerId : null,
                Player = player
            }).ToList();
        }

        public DriverBasicDetails? GetDriverBasicDetails(int vehicleIdx)
        {
            if (participantsState?.State == null) return null;

            var participant = participantsState.State.ParticipantList.ElementAtOrDefault(vehicleIdx);

            if (participant == null) return null;

            var overrideDriver = driverOverrideState.GetModel(vehicleIdx);

            return new DriverBasicDetails
            {
                VehicleIdx = vehicleIdx,
                TeamId = participant.TeamId,
                TeamDetails = GameSpecifics.GetTeamDetails(participantsState.State.Header.GameYear, participant.TeamId),
                Name = overrideDriver?.Player.Name ?? participant.Name,
            };
        }

        public async Task UpdateOverrides(List<DriverOverrideDto> drivers, CancellationToken ct)
        {

            var playerIds = drivers.Where(d => d.PlayerId.HasValue)
                                    .Select(d => d.PlayerId!.Value)
                                    .ToList();

            var players = await playerQueries.GetByIdsAsync(playerIds, ct);

            var driverOverrides = players.Select((p, index) => new DriverOverride
            {
                Id = drivers.FirstOrDefault(d => d.PlayerId == p.Key)?.Id ?? 0,
                PlayerId = p.Value.Id,
                Player = p.Value
            });

            this.driverOverrideState.Update(driverOverrides);

            await this.driverDetailsBroadcaster.UpdateDrivers();
        }
    }
}
