using Microsoft.EntityFrameworkCore;
using RacingBroadcastTools.Application.Common.Mappers;
using RacingBroadcastTools.Application.Players.Dtos;
using RacingBroadcastTools.Application.Players.Persistence;
using RacingBroadcastTools.Domain.Players;
using RacingBroadcastTools.Infrastructure.Extensions;

namespace RacingBroadcastTools.Infrastructure.Persistence.Players;

internal class PlayerCommands : IPlayerCommands
{
    private readonly AppDbContext context;
    private readonly IDtoMapper<Player, PlayerDto> mapper;

    public PlayerCommands(AppDbContext context, IDtoMapper<Player, PlayerDto> mapper)
    {
        this.context = context;
        this.mapper = mapper;
    }

    public async Task<PlayerDto> AddAsync(PlayerDto dto, CancellationToken ct)
    {
        var player = new Player();
        mapper.FromDto(player, dto);

        context.Players.Add(player);

        await context.SaveChangesAsync(ct);

        return mapper.ToDto(player);
    }

    public async Task<PlayerDto?> UpdateAsync(int id, PlayerDto dto, CancellationToken ct)
    {
        var player = await context.Players
            .TagWithSource(nameof(PlayerCommands), nameof(UpdateAsync), "player")
            .SingleOrDefaultAsync(p => p.Id == id, ct);

        if (player is null)
            return null;

        mapper.FromDto(player, dto);

        await context.SaveChangesAsync(ct);

        return mapper.ToDto(player);
    }
}
