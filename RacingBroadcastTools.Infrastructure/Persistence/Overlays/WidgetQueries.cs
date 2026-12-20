using Microsoft.EntityFrameworkCore;
using RacingBroadcastTools.Application.Common.Mappers;
using RacingBroadcastTools.Application.Overlays.Dtos;
using RacingBroadcastTools.Application.Overlays.Persistence;
using RacingBroadcastTools.Domain.Overlays;
using RacingBroadcastTools.Infrastructure.Extensions;

namespace RacingBroadcastTools.Infrastructure.Persistence.Overlays;

internal class WidgetQueries : IWidgetQueries
{
    private readonly AppDbContext context;
    private readonly IDtoMapper<Widget, WidgetDto> mapper;

    public WidgetQueries(AppDbContext context, IDtoMapper<Widget, WidgetDto> mapper)
    {
        this.context = context;
        this.mapper = mapper;
    }

    public async Task<WidgetDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await context.Widgets
            .TagWithSource(nameof(WidgetQueries), nameof(GetByIdAsync))
            .Where(w => w.Id == id)
            .Select(mapper.ToDtoExpression())
            .SingleOrDefaultAsync(ct);
    }
}
