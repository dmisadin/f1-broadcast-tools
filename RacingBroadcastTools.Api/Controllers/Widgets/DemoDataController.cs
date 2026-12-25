using Microsoft.AspNetCore.Mvc;
using RacingBroadcastTools.Application.Widgets.Demo;

namespace RacingBroadcastTools.Api.Controllers.Widgets;

[ApiController]
[Route("api/demo-data")]
public class DemoDataController : ControllerBase
{
    private readonly IDemoDataOptions options;

    public DemoDataController(IDemoDataOptions options)
    {
        this.options = options;
    }

    [HttpGet]
    public DemoDataSettings Get() => new(options.IsEnabled);

    [HttpPut]
    public IActionResult Update([FromBody] DemoDataSettings settings)
    {
        options.SetEnabled(settings.IsEnabled);
        return NoContent();
    }
}

public sealed record DemoDataSettings(bool IsEnabled);
