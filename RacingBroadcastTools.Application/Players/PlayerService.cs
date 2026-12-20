using RacingBroadcastTools.Application.Common.Dtos;
using RacingBroadcastTools.Application.Common.Grid;
using RacingBroadcastTools.Application.Players.Dtos;
using RacingBroadcastTools.Application.Players.Persistence;

namespace RacingBroadcastTools.Application.Players;

public class PlayerService : IPlayerService
{
    private const int DefaultPageSize = 10;

    private readonly IPlayerQueries queries;
    private readonly IPlayerCommands commands;

    public PlayerService(IPlayerQueries queries, IPlayerCommands commands)
    {
        this.queries = queries;
        this.commands = commands;
    }

    public async Task<PlayerDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await queries.GetByIdAsync(id, ct);
    }

    public async Task<GridResponse<PlayerDto>> GetGridDataAsync(GridRequest request, CancellationToken ct)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize < 1 ? DefaultPageSize : request.PageSize;

        return await queries.GetPagedAsync(page, pageSize, ct);
    }

    public async Task<List<LookupDto>> SearchAsync(string name, int limit, CancellationToken ct)
    {
        return await queries.SearchAsync(name, limit, ct);
    }

    public async Task<PlayerDto> AddAsync(PlayerDto dto, CancellationToken ct)
    {
        return await commands.AddAsync(dto, ct);
    }

    public async Task<PlayerDto?> UpdateAsync(int id, PlayerDto dto, CancellationToken ct)
    {
        return await commands.UpdateAsync(id, dto, ct);
    }
}
