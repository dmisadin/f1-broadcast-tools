using RacingBroadcastTools.Application.Overlays.Dtos;

namespace RacingBroadcastTools.Application.Overlays.Persistence;

public interface IOverlayCommands
{
    Task<OverlayDto> AddAsync(OverlayDto dto, CancellationToken ct);
    Task<OverlayDto?> UpdateAsync(int id, OverlayDto dto, CancellationToken ct);
}
