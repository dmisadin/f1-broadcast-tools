using RacingBroadcastTools.Application.Common.Dtos;
using RacingBroadcastTools.Application.Common.Grid;

namespace RacingBroadcastTools.Application.Overlays.Dtos
{
    public class OverlayDto : BaseDto
    {
        [GridColumn("Title")]
        public string Title { get; set; }
        public IEnumerable<WidgetDto> Widgets { get; set; } = new List<WidgetDto>();
    }
}
