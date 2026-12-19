using Microsoft.AspNetCore.Mvc;
using RacingBroadcastTools.Application.Widgets;

namespace RacingBroadcastTools.Api.Controllers.Widgets;

[Route("api/widgets")]
[ApiController]
public class WidgetsController : ControllerBase
{
    private readonly IEnumerable<IWidget<object>> widgets;

    public WidgetsController(IEnumerable<IWidget<object>> widgets)
    {
        this.widgets = widgets;
    }

    [HttpGet("{key}")]
    public ActionResult<object?> Get(string key)
    {
        var widget = widgets.FirstOrDefault(w => w.Key == key);

        if (widget is null)
            return NotFound();

        return widget.GetViewModel();
    }
}
