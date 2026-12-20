using Microsoft.EntityFrameworkCore;
using RacingBroadcastTools.Application.Common.Mappers;
using RacingBroadcastTools.Application.Overlays.Dtos;
using RacingBroadcastTools.Application.Overlays.Persistence;
using RacingBroadcastTools.Domain.Overlays;
using RacingBroadcastTools.Infrastructure.Extensions;

namespace RacingBroadcastTools.Infrastructure.Persistence.Overlays;

internal class OverlayCommands : IOverlayCommands
{
    private readonly AppDbContext context;
    private readonly IDtoMapper<Overlay, OverlayDto> mapper;

    public OverlayCommands(AppDbContext context, IDtoMapper<Overlay, OverlayDto> mapper)
    {
        this.context = context;
        this.mapper = mapper;
    }

    public async Task<OverlayDto> AddAsync(OverlayDto dto, CancellationToken ct)
    {
        var overlay = new Overlay();
        mapper.FromDto(overlay, dto);

        context.Overlays.Add(overlay);

        await context.SaveChangesAsync(ct);

        return mapper.ToDto(overlay);
    }

    public async Task<OverlayDto?> UpdateAsync(int id, OverlayDto dto, CancellationToken ct)
    {
        var overlay = await context.Overlays
            .TagWithSource(nameof(OverlayCommands), nameof(UpdateAsync), "overlay")
            .Include(o => o.Widgets)
            .SingleOrDefaultAsync(o => o.Id == id, ct);

        if (overlay is null)
            return null;

        mapper.FromDto(overlay, dto);

        await context.SaveChangesAsync(ct);

        return mapper.ToDto(overlay);
    }
}
