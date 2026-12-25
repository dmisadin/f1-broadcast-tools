using Microsoft.AspNetCore.Mvc;
using RacingBroadcastTools.Application.Overlays.Layout;

namespace RacingBroadcastTools.Api.Controllers.Overlays;

[ApiController]
[Route("api/overlay-layout")]
public class OverlayLayoutController : ControllerBase
{
    private readonly IOverlayLayout layout;

    public OverlayLayoutController(IOverlayLayout layout)
    {
        this.layout = layout;
    }

    [HttpGet]
    public OverlayLayoutDto Get() => OverlayLayoutDto.From(layout);

    [HttpPut("editing")]
    public IActionResult SetEditing([FromBody] OverlayEditingRequest request)
    {
        layout.SetEditing(request.IsEditing);
        return NoContent();
    }

    [HttpPut("widgets/{key}/visibility")]
    public IActionResult SetVisible(string key, [FromBody] WidgetVisibilityRequest request) =>
        Apply(key, () => layout.SetVisible(key, request.IsVisible));

    [HttpPut("widgets/{key}/position")]
    public IActionResult MoveTo(string key, [FromBody] WidgetPositionRequest request) =>
        Apply(key, () => layout.MoveTo(key, request.X, request.Y));

    [HttpPut("widgets/{key}/scale")]
    public IActionResult SetScale(string key, [FromBody] WidgetScaleRequest request) =>
        Apply(key, () => layout.SetScale(key, request.Scale));

    [HttpPost("widgets/{key}/reset")]
    public IActionResult Reset(string key) =>
        Apply(key, () => layout.Reset(key));

    private IActionResult Apply(string key, Action change)
    {
        if (layout.Find(key) is null)
            return NotFound();

        change();
        return NoContent();
    }
}

public sealed record OverlayEditingRequest(bool IsEditing);

public sealed record WidgetVisibilityRequest(bool IsVisible);

public sealed record WidgetPositionRequest(int X, int Y);

public sealed record WidgetScaleRequest(int Scale);
