using Microsoft.AspNetCore.Mvc;
using RacingBroadcastTools.Application.Widgets;
using RacingBroadcastTools.Application.Widgets.SpeedTrapLeaderboard;
using RacingBroadcastTools.Application.Widgets.SpeedTrapLeaderboard.Models;

namespace RacingBroadcastTools.Api.Controllers.Widgets;

[Route("api/widgets/" + SpeedTrapLeaderboardWidget.WidgetKey)]
[ApiController]
public class SpeedTrapLeaderboardController : ControllerBase
{
    private readonly IWidgetSettings<SpeedTrapLeaderboardSettings> settings;

    public SpeedTrapLeaderboardController(IWidgetSettings<SpeedTrapLeaderboardSettings> settings)
    {
        this.settings = settings;
    }

    [HttpGet("settings")]
    public SpeedTrapLeaderboardSettings GetSettings()
    {
        return settings.Current;
    }

    [HttpPost("settings")]
    public void UpdateSettings([FromBody] SpeedTrapLeaderboardSettings newSettings)
    {
        settings.Update(newSettings);
    }
}
