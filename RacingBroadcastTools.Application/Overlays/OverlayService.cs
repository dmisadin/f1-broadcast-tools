using RacingBroadcastTools.Application.Overlays.Dtos;
using RacingBroadcastTools.Application.Overlays.Persistence;

namespace RacingBroadcastTools.Application.Overlays;

public class OverlayService : IOverlayService
{
    private readonly IOverlayQueries queries;
    private readonly IOverlayCommands commands;

    public OverlayService(IOverlayQueries queries, IOverlayCommands commands)
    {
        this.queries = queries;
        this.commands = commands;
    }

    public async Task<OverlayDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await queries.GetByIdAsync(id, ct);
    }

    public async Task<List<OverlayDto>> GetAllAsync(CancellationToken ct)
    {
        return await queries.GetAllAsync(ct);
    }

    public async Task<OverlayDto> AddAsync(OverlayDto dto, CancellationToken ct)
    {
        return await commands.AddAsync(dto, ct);
    }

    public async Task<OverlayDto?> UpdateAsync(int id, OverlayDto dto, CancellationToken ct)
    {
        return await commands.UpdateAsync(id, dto, ct);
    }
}
