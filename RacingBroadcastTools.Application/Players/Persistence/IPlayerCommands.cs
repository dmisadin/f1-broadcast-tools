using RacingBroadcastTools.Application.Players.Dtos;

namespace RacingBroadcastTools.Application.Players.Persistence;

public interface IPlayerCommands
{
    Task<PlayerDto> AddAsync(PlayerDto dto, CancellationToken ct);
    Task<PlayerDto?> UpdateAsync(int id, PlayerDto dto, CancellationToken ct);
}
