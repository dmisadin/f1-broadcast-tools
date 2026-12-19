using Microsoft.EntityFrameworkCore;
using RacingBroadcastTools.Application.Common.Dtos;
using RacingBroadcastTools.Application.Common.Grid;
using RacingBroadcastTools.Application.Common.Mappers;
using RacingBroadcastTools.Application.Players.Dtos;
using RacingBroadcastTools.Application.Players.Persistence;
using RacingBroadcastTools.Domain.Players;
using RacingBroadcastTools.Infrastructure.Extensions;

namespace RacingBroadcastTools.Infrastructure.Persistence.Players;

internal class PlayerQueries : IPlayerQueries
{
    private readonly AppDbContext context;
    private readonly IDtoMapper<Player, PlayerDto> mapper;

    public PlayerQueries(AppDbContext context, IDtoMapper<Player, PlayerDto> mapper)
    {
        this.context = context;
        this.mapper = mapper;
    }

    public async Task<PlayerDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await context.Players
            .TagWithSource(nameof(PlayerQueries), nameof(GetByIdAsync))
            .Where(p => p.Id == id)
            .Select(mapper.ToDtoExpression())
            .SingleOrDefaultAsync(ct);
    }

    public async Task<GridResponse<PlayerDto>> GetPagedAsync(int page, int pageSize, CancellationToken ct)
    {
        var query = context.Players
            .OrderBy(p => p.Id)
            .Select(mapper.ToDtoExpression());

        var totalRecords = await query
            .TagWithSource(nameof(PlayerQueries), nameof(GetPagedAsync), "totalRecords")
            .CountAsync(ct);

        var records = await query
            .TagWithSource(nameof(PlayerQueries), nameof(GetPagedAsync), "records")
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new GridResponse<PlayerDto>
        {
            Records = records,
            TotalRecords = totalRecords
        };
    }

    public async Task<List<LookupDto>> SearchAsync(string name, int limit, CancellationToken ct)
    {
        return await context.Players
            .TagWithSource(nameof(PlayerQueries), nameof(SearchAsync))
            .Where(p => p.Name.ToLower().Contains(name.ToLower()))
            .Select(p => new LookupDto
            {
                Id = p.Id,
                Label = p.Name
            })
            .Take(limit)
            .ToListAsync(ct);
    }

    public async Task<Dictionary<int, Player>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct)
    {
        return await context.Players
            .TagWithSource(nameof(PlayerQueries), nameof(GetByIdsAsync))
            .Where(p => ids.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, ct);
    }
}
