using F1GameDataParser.Mapping.ViewModelFactories;
using F1GameDataParser.ViewModels.SectorTimingComparison;
using F1GameDataParser.ViewModels.SpeedTrapLeaderboard;
using Microsoft.AspNetCore.Mvc;

namespace F1GameDataParser.Controllers
{
    [Route("api/static-widget")]
    [ApiController]
    public class StaticWidgetController : ControllerBase
    {
        private readonly SectorTimingComparisonFactory sectorTimingComparisonFactory;
        private readonly SpeedTrapLeaderboardFactory speedTrapLeaderboardFactory;

        public StaticWidgetController(SectorTimingComparisonFactory sectorTimingComparisonFactory,
                                      SpeedTrapLeaderboardFactory speedTrapLeaderboardFactory)
        {
            this.sectorTimingComparisonFactory = sectorTimingComparisonFactory;
            this.speedTrapLeaderboardFactory = speedTrapLeaderboardFactory;
        }

        [HttpGet("previous-lap-sector-comparison")]
        public SectorTimingComparison? PreviousLapSectorComparison()
        {
            return sectorTimingComparisonFactory.Generate();
        }

        [HttpGet("get-speed-trap-leaderboard")]
        public IList<SpeedTrapCar>? GetSpeedTrapLeaderboard()
        {
            return speedTrapLeaderboardFactory.GenerateList();
        }
    }
}
