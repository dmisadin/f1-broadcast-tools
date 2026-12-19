using RacingBroadcastTools.Application.Overlays.Dtos;

namespace RacingBroadcastTools.Application.Overlays;

public interface IOverlayService
{
    Task<OverlayDto?> GetByIdAsync(int id, CancellationToken ct);
    Task<List<OverlayDto>> GetAllAsync(CancellationToken ct);
    Task<OverlayDto> AddAsync(OverlayDto dto, CancellationToken ct);
    Task<OverlayDto?> UpdateAsync(int id, OverlayDto dto, CancellationToken ct);
}
