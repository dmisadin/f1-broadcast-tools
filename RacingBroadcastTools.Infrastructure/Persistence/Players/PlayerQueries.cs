using Microsoft.EntityFrameworkCore;
using RacingBroadcastTools.Application.Common.Dtos;
using RacingBroadcastTools.Application.Players;
using RacingBroadcastTools.Domain.Players;

namespace RacingBroadcastTools.Infrastructure.Persistence.Players;

public class PlayerQueries : IPlayerQueries
{
    private readonly AppDbContext context;

    public PlayerQueries(AppDbContext context)
    {
        this.context = context;
    }

    public async Task<List<LookupDto>> SearchAsync(string name, int limit)
    {
        return await context.Players
                            .Where(p => p.Name.ToLower().Contains(name.ToLower()))
                            .Select(p => new LookupDto
                            {
                                Id = p.Id,
                                Label = p.Name
                            })
                            .Take(limit)
                            .ToListAsync();
    }

    public async Task<Dictionary<int, Player>> GetByIdsAsync(IEnumerable<int> ids)
    {
        return await context.Players
                            .Where(p => ids.Contains(p.Id))
                            .ToDictionaryAsync(p => p.Id);
    }
}
