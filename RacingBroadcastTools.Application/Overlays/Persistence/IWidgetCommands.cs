using RacingBroadcastTools.Application.Overlays.Dtos;

namespace RacingBroadcastTools.Application.Overlays.Persistence;

public interface IWidgetCommands
{
    Task<WidgetDto> AddAsync(WidgetDto dto, CancellationToken ct);
    Task<WidgetDto?> UpdateAsync(int id, WidgetDto dto, CancellationToken ct);
    Task<List<WidgetDto>?> UpdateManyAsync(IReadOnlyCollection<WidgetDto> dtos, CancellationToken ct);
}
