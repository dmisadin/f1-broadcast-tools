using RacingBroadcastTools.Application.Common.Dtos;
using RacingBroadcastTools.Application.Common.Grid;
using RacingBroadcastTools.Application.Players.Dtos;

namespace RacingBroadcastTools.Application.Players;

public interface IPlayerService
{
    Task<PlayerDto?> GetByIdAsync(int id, CancellationToken ct);
    Task<GridResponse<PlayerDto>> GetGridDataAsync(GridRequest request, CancellationToken ct);
    Task<List<LookupDto>> SearchAsync(string name, int limit, CancellationToken ct);
    Task<PlayerDto> AddAsync(PlayerDto dto, CancellationToken ct);
    Task<PlayerDto?> UpdateAsync(int id, PlayerDto dto, CancellationToken ct);
}
