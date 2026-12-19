using Microsoft.EntityFrameworkCore;
using RacingBroadcastTools.Application.Common.Mappers;
using RacingBroadcastTools.Application.Overlays.Dtos;
using RacingBroadcastTools.Application.Overlays.Persistence;
using RacingBroadcastTools.Domain.Overlays;
using RacingBroadcastTools.Infrastructure.Extensions;

namespace RacingBroadcastTools.Infrastructure.Persistence.Overlays;

internal class WidgetCommands : IWidgetCommands
{
    private readonly AppDbContext context;
    private readonly IDtoMapper<Widget, WidgetDto> mapper;

    public WidgetCommands(AppDbContext context, IDtoMapper<Widget, WidgetDto> mapper)
    {
        this.context = context;
        this.mapper = mapper;
    }

    public async Task<WidgetDto> AddAsync(WidgetDto dto, CancellationToken ct)
    {
        var widget = new Widget();
        mapper.FromDto(widget, dto);

        context.Widgets.Add(widget);

        await context.SaveChangesAsync(ct);

        return mapper.ToDto(widget);
    }

    public async Task<WidgetDto?> UpdateAsync(int id, WidgetDto dto, CancellationToken ct)
    {
        var widget = await context.Widgets
            .TagWithSource(nameof(WidgetCommands), nameof(UpdateAsync), "widget")
            .SingleOrDefaultAsync(w => w.Id == id, ct);

        if (widget is null)
            return null;

        mapper.FromDto(widget, dto);

        await context.SaveChangesAsync(ct);

        return mapper.ToDto(widget);
    }

    public async Task<List<WidgetDto>?> UpdateManyAsync(IReadOnlyCollection<WidgetDto> dtos, CancellationToken ct)
    {
        var ids = dtos.Select(d => d.Id).ToList();

        var widgets = await context.Widgets
                                   .TagWithSource(nameof(WidgetCommands), nameof(UpdateManyAsync), "widgets")
                                   .Where(w => ids.Contains(w.Id))
                                   .ToDictionaryAsync(w => w.Id, ct);

        if (dtos.Any(d => !widgets.ContainsKey(d.Id)))
            return null;

        foreach (var dto in dtos)
        {
            mapper.FromDto(widgets[dto.Id], dto);
        }

        await context.SaveChangesAsync(ct);

        return dtos.Select(d => mapper.ToDto(widgets[d.Id])).ToList();
    }
}
