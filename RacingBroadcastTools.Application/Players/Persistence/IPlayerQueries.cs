using RacingBroadcastTools.Application.Common.Dtos;
using RacingBroadcastTools.Application.Common.Grid;
using RacingBroadcastTools.Application.Players.Dtos;
using RacingBroadcastTools.Domain.Players;

namespace RacingBroadcastTools.Application.Players.Persistence;

public interface IPlayerQueries
{
    Task<PlayerDto?> GetByIdAsync(int id, CancellationToken ct);
    Task<GridResponse<PlayerDto>> GetPagedAsync(int page, int pageSize, CancellationToken ct);
    Task<List<LookupDto>> SearchAsync(string name, int limit, CancellationToken ct);
    Task<Dictionary<int, Player>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct);
}
