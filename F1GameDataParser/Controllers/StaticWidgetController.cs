using F1GameDataParser.Mapping.ViewModelFactories;
using F1GameDataParser.ViewModels.SectorTimingComparison;
using Microsoft.AspNetCore.Mvc;

namespace F1GameDataParser.Controllers
{
    [Route("api/static-widget")]
    [ApiController]
    public class StaticWidgetController : ControllerBase
    {
        private readonly SectorTimingComparisonFactory sectorTimingComparisonFactory;

        public StaticWidgetController(SectorTimingComparisonFactory sectorTimingComparisonFactory)
        {
            this.sectorTimingComparisonFactory = sectorTimingComparisonFactory;
        }

        [HttpGet("previous-lap-sector-comparison")]
        public SectorTimingComparison? PreviousLapSectorComparison()
        {
            return sectorTimingComparisonFactory.Generate();
        }
    }
}
