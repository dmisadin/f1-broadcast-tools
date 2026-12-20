using RacingBroadcastTools.Application.Overlays.Dtos;
using RacingBroadcastTools.Application.Overlays.Persistence;

namespace RacingBroadcastTools.Application.Overlays;

public class WidgetService : IWidgetService
{
    private readonly IWidgetQueries queries;
    private readonly IWidgetCommands commands;

    public WidgetService(IWidgetQueries queries, IWidgetCommands commands)
    {
        this.queries = queries;
        this.commands = commands;
    }

    public async Task<WidgetDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await queries.GetByIdAsync(id, ct);
    }

    public async Task<WidgetDto> AddAsync(WidgetDto dto, CancellationToken ct)
    {
        return await commands.AddAsync(dto, ct);
    }

    public async Task<WidgetDto?> UpdateAsync(int id, WidgetDto dto, CancellationToken ct)
    {
        return await commands.UpdateAsync(id, dto, ct);
    }

    public async Task<List<WidgetDto>?> UpdateManyAsync(IReadOnlyCollection<WidgetDto> dtos, CancellationToken ct)
    {
        return await commands.UpdateManyAsync(dtos, ct);
    }
}
