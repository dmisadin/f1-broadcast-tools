using RacingBroadcastTools.Application.Overlays.Dtos;

namespace RacingBroadcastTools.Application.Overlays.Persistence;

public interface IWidgetQueries
{
    Task<WidgetDto?> GetByIdAsync(int id, CancellationToken ct);
}
