using RacingBroadcastTools.Application.Common.Mappers;
using RacingBroadcastTools.Application.Overlays.Dtos;
using RacingBroadcastTools.Domain.Overlays;
using System.Linq.Expressions;

namespace RacingBroadcastTools.Application.Overlays.Mappers;

public class OverlayDtoMapper : DtoMapperBase<Overlay, OverlayDto>
{
    public override bool FromDto(Overlay entity, OverlayDto dto)
    {
        entity.Title = dto.Title;

        return true;
    }

    public override Expression<Func<Overlay, OverlayDto>> ToDtoExpression()
    {
        return entity => new OverlayDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Widgets = entity.Widgets.Select(widget => new WidgetDto
            {
                Id = widget.Id,
                OverlayId = widget.OverlayId,
                WidgetType = widget.WidgetType,
                PositionX = widget.PositionX,
                PositionY = widget.PositionY
            })
        };
    }
}
