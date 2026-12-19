using Microsoft.AspNetCore.Mvc;
using RacingBroadcastTools.Application.Overlays;
using RacingBroadcastTools.Application.Overlays.Dtos;

namespace RacingBroadcastTools.Api.Controllers.Overlays;

[Route("api/widget")]
[ApiController]
public class WidgetController : ControllerBase
{
    private readonly IWidgetService widgetService;

    public WidgetController(IWidgetService widgetService)
    {
        this.widgetService = widgetService;
    }

    [HttpGet("get")]
    public async Task<ActionResult<WidgetDto>> Get([FromQuery] int id, CancellationToken ct)
    {
        var widget = await widgetService.GetByIdAsync(id, ct);

        if (widget is null)
            return NotFound();

        return Ok(widget);
    }

    [HttpPost("add")]
    public async Task<ActionResult<int>> Add([FromBody] WidgetDto dto, CancellationToken ct)
    {
        var widget = await widgetService.AddAsync(dto, ct);

        return Ok(widget.Id);
    }

    [HttpPost("update")]
    public async Task<ActionResult<int>> Update([FromBody] WidgetDto dto, CancellationToken ct)
    {
        var widget = await widgetService.UpdateAsync(dto.Id, dto, ct);

        if (widget is null)
            return NotFound();

        return Ok(widget.Id);
    }

    [HttpPost("update-many")]
    public async Task<ActionResult<List<int>>> UpdateMany([FromBody] List<WidgetDto> dtos, CancellationToken ct)
    {
        var widgets = await widgetService.UpdateManyAsync(dtos, ct);

        if (widgets is null)
            return NotFound();

        return Ok(widgets.Select(w => w.Id).ToList());
    }
}
