using RacingBroadcastTools.Application.Overlays.Dtos;

namespace RacingBroadcastTools.Application.Overlays.Persistence;

public interface IOverlayQueries
{
    Task<OverlayDto?> GetByIdAsync(int id, CancellationToken ct);
    Task<List<OverlayDto>> GetAllAsync(CancellationToken ct);
}
