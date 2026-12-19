using Microsoft.AspNetCore.Mvc;
using RacingBroadcastTools.Application.Common.Dtos;
using RacingBroadcastTools.Application.Common.Mapping;
using RacingBroadcastTools.Application.Common.Persistence;
using RacingBroadcastTools.Application.Players;
using RacingBroadcastTools.Application.Players.Dtos;
using RacingBroadcastTools.Domain.Players;

namespace RacingBroadcastTools.Api.Controllers.Players
{
    [Route("api/player")]
    [ApiController]
    public class PlayerController : GenericController<Player, PlayerDto>
    {
        private readonly IPlayerService playerService;
        public PlayerController(IRepository<Player> playerRepository,
                                IDtoFactory<Player, PlayerDto> dtoFactory,
                                IPlayerService playerService)
            :base(playerRepository, dtoFactory)
        {
            this.playerService = playerService;
        }

        [HttpGet("search")]
        public async Task<List<LookupDto>> SearchPlayers([FromQuery] string query, [FromQuery] string field = "name", [FromQuery] int limit = 20)
        {
            if (string.IsNullOrEmpty(query))
                return new List<LookupDto>();

            return await playerService.SearchPlayers(query, limit);
        }
    }
}
