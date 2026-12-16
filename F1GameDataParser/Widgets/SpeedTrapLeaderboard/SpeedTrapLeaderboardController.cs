using F1GameDataParser.Widgets.SpeedTrapLeaderboard.Models;
using Microsoft.AspNetCore.Mvc;

namespace F1GameDataParser.Widgets.SpeedTrapLeaderboard;

[Route("api/widgets/" + SpeedTrapLeaderboardWidget.WidgetKey)]
[ApiController]
public class SpeedTrapLeaderboardController : ControllerBase
{
    private readonly WidgetSettings<SpeedTrapLeaderboardSettings> settings;

    public SpeedTrapLeaderboardController(WidgetSettings<SpeedTrapLeaderboardSettings> settings)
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
