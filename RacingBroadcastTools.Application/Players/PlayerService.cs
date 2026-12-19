using RacingBroadcastTools.Application.Common.Dtos;

namespace RacingBroadcastTools.Application.Players
{
    public class PlayerService : IPlayerService
    {
        private readonly IPlayerQueries playerQueries;

        public PlayerService(IPlayerQueries playerQueries)
        {
            this.playerQueries = playerQueries;
        }

        public async Task<List<LookupDto>> SearchPlayers(string name, int limit)
        {
            return await playerQueries.SearchAsync(name, limit);
        }
    }
}
