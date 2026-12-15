using F1GameDataParser.Models.WidgetModels;
using F1GameDataParser.State.WidgetStates;
using Microsoft.AspNetCore.Mvc;

namespace F1GameDataParser.Controllers
{
    [Route("api/widget-state")]
    [ApiController]
    public class WidgetStateController : ControllerBase
    {
        private readonly SectorTimingComparisonState sectorTimingComparisonState;

        public WidgetStateController(SectorTimingComparisonState sectorTimingComparisonState)
        {
            this.sectorTimingComparisonState = sectorTimingComparisonState;
        }

        [HttpGet("get-sector-timing-comparison-model")]
        public SectorTimingComparisonModel? GetSectorTimingComparisonModel()
        {
            return this.sectorTimingComparisonState?.State;
        }

        [HttpPost("update-sector-timing-comparison")]
        public void UpdateSectorTimingComparison([FromBody] SectorTimingComparisonModel previousLapSectorComparisonModel)
        {
            this.sectorTimingComparisonState.Update(previousLapSectorComparisonModel);
        }
    }
}
