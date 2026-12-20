using RacingBroadcastTools.Application.Common.Dtos;
using RacingBroadcastTools.Domain.Overlays;

namespace RacingBroadcastTools.Application.Overlays.Dtos
{
    public class WidgetDto : BaseDto
    {
        public int OverlayId { get; set; }
        public WidgetType WidgetType { get; set; }
        public int PositionX { get; set; } = 0;
        public int PositionY { get; set; } = 0;
    }
}
