using RacingBroadcastTools.Application.Common.Dtos;
using RacingBroadcastTools.Domain.Players;

namespace RacingBroadcastTools.Application.Players;

public interface IPlayerQueries
{
    Task<List<LookupDto>> SearchAsync(string name, int limit);
    Task<Dictionary<int, Player>> GetByIdsAsync(IEnumerable<int> ids);
}
