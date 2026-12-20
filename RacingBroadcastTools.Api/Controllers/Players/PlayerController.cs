using Microsoft.AspNetCore.Mvc;
using RacingBroadcastTools.Application.Common.Dtos;
using RacingBroadcastTools.Application.Common.Grid;
using RacingBroadcastTools.Application.Players;
using RacingBroadcastTools.Application.Players.Dtos;

namespace RacingBroadcastTools.Api.Controllers.Players;

[Route("api/player")]
[ApiController]
public class PlayerController : ControllerBase
{
    private readonly IPlayerService playerService;

    public PlayerController(IPlayerService playerService)
    {
        this.playerService = playerService;
    }

    [HttpGet("get")]
    public async Task<ActionResult<PlayerDto>> Get([FromQuery] int id, CancellationToken ct)
    {
        var player = await playerService.GetByIdAsync(id, ct);

        if (player is null)
            return NotFound();

        return Ok(player);
    }

    [HttpPost("add")]
    public async Task<ActionResult<int>> Add([FromBody] PlayerDto dto, CancellationToken ct)
    {
        var player = await playerService.AddAsync(dto, ct);

        return Ok(player.Id);
    }

    [HttpPost("update")]
    public async Task<ActionResult<int>> Update([FromBody] PlayerDto dto, CancellationToken ct)
    {
        var player = await playerService.UpdateAsync(dto.Id, dto, ct);

        if (player is null)
            return NotFound();

        return Ok(player.Id);
    }

    [HttpGet("search")]
    public async Task<List<LookupDto>> SearchPlayers([FromQuery] string query, [FromQuery] string field = "name", [FromQuery] int limit = 20, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(query))
            return new List<LookupDto>();

        return await playerService.SearchAsync(query, limit, ct);
    }

    [HttpGet("get-grid-structure")]
    public GridStructure GetGridStructure()
    {
        return GridUtility.GetStructure<PlayerDto>();
    }

    [HttpPost("get-grid-data")]
    public async Task<GridResponse<PlayerDto>> GetGridData([FromBody] GridRequest gridRequest, CancellationToken ct)
    {
        return await playerService.GetGridDataAsync(gridRequest, ct);
    }
}
