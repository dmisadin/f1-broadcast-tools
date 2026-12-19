using Microsoft.EntityFrameworkCore;
using RacingBroadcastTools.Application.Common.Mappers;
using RacingBroadcastTools.Application.Overlays.Dtos;
using RacingBroadcastTools.Application.Overlays.Persistence;
using RacingBroadcastTools.Domain.Overlays;
using RacingBroadcastTools.Infrastructure.Extensions;

namespace RacingBroadcastTools.Infrastructure.Persistence.Overlays;

internal class OverlayQueries : IOverlayQueries
{
    private readonly AppDbContext context;
    private readonly IDtoMapper<Overlay, OverlayDto> mapper;

    public OverlayQueries(AppDbContext context, IDtoMapper<Overlay, OverlayDto> mapper)
    {
        this.context = context;
        this.mapper = mapper;
    }

    public async Task<OverlayDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await context.Overlays
            .TagWithSource(nameof(OverlayQueries), nameof(GetByIdAsync))
            .Where(o => o.Id == id)
            .Select(mapper.ToDtoExpression())
            .SingleOrDefaultAsync(ct);
    }

    public async Task<List<OverlayDto>> GetAllAsync(CancellationToken ct)
    {
        return await context.Overlays
            .TagWithSource(nameof(OverlayQueries), nameof(GetAllAsync))
            .OrderBy(o => o.Id)
            .Select(mapper.ToDtoExpression())
            .ToListAsync(ct);
    }
}
