using Microsoft.AspNetCore.Mvc;
using RacingBroadcastTools.Application.Overlays;
using RacingBroadcastTools.Application.Overlays.Dtos;

namespace RacingBroadcastTools.Api.Controllers.Overlays;

[Route("api/overlay")]
[ApiController]
public class OverlayController : ControllerBase
{
    private readonly IOverlayService overlayService;

    public OverlayController(IOverlayService overlayService)
    {
        this.overlayService = overlayService;
    }

    [HttpGet("get")]
    public async Task<ActionResult<OverlayDto>> Get([FromQuery] int id, CancellationToken ct)
    {
        var overlay = await overlayService.GetByIdAsync(id, ct);

        if (overlay is null)
            return NotFound();

        return Ok(overlay);
    }

    [HttpGet("get-all")]
    public async Task<ActionResult<List<OverlayDto>>> GetAll(CancellationToken ct)
    {
        return Ok(await overlayService.GetAllAsync(ct));
    }

    [HttpPost("add")]
    public async Task<ActionResult<int>> Add([FromBody] OverlayDto dto, CancellationToken ct)
    {
        var overlay = await overlayService.AddAsync(dto, ct);

        return Ok(overlay.Id);
    }

    [HttpPost("update")]
    public async Task<ActionResult<int>> Update([FromBody] OverlayDto dto, CancellationToken ct)
    {
        var overlay = await overlayService.UpdateAsync(dto.Id, dto, ct);

        if (overlay is null)
            return NotFound();

        return Ok(overlay.Id);
    }
}
