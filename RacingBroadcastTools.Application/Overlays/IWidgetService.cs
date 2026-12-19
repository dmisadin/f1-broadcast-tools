using RacingBroadcastTools.Application.Overlays.Dtos;

namespace RacingBroadcastTools.Application.Overlays;

public interface IWidgetService
{
    Task<WidgetDto?> GetByIdAsync(int id, CancellationToken ct);
    Task<WidgetDto> AddAsync(WidgetDto dto, CancellationToken ct);
    Task<WidgetDto?> UpdateAsync(int id, WidgetDto dto, CancellationToken ct);
    Task<List<WidgetDto>?> UpdateManyAsync(IReadOnlyCollection<WidgetDto> dtos, CancellationToken ct);
}
