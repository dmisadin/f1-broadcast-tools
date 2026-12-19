using RacingBroadcastTools.Application.Common.Dtos;

namespace RacingBroadcastTools.Application.Players;

public interface IPlayerService
{
    Task<List<LookupDto>> SearchPlayers(string name, int limit);
}
