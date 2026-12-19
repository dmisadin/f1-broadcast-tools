using RacingBroadcastTools.Application.Common.Mappers;
using RacingBroadcastTools.Application.Overlays.Dtos;
using RacingBroadcastTools.Domain.Overlays;
using System.Linq.Expressions;

namespace RacingBroadcastTools.Application.Overlays.Mappers;

public class WidgetDtoMapper : DtoMapperBase<Widget, WidgetDto>
{
    public override bool FromDto(Widget entity, WidgetDto dto)
    {
        entity.OverlayId = dto.OverlayId;
        entity.WidgetType = dto.WidgetType;
        entity.PositionX = dto.PositionX;
        entity.PositionY = dto.PositionY;

        return true;
    }

    public override Expression<Func<Widget, WidgetDto>> ToDtoExpression()
    {
        return entity => new WidgetDto
        {
            Id = entity.Id,
            OverlayId = entity.OverlayId,
            WidgetType = entity.WidgetType,
            PositionX = entity.PositionX,
            PositionY = entity.PositionY
        };
    }
}
