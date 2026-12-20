using RacingBroadcastTools.Application.Common.Mappers;
using RacingBroadcastTools.Application.Players.Dtos;
using RacingBroadcastTools.Domain.Players;
using System.Linq.Expressions;

namespace RacingBroadcastTools.Application.Players.Mappers;

public class PlayerDtoMapper : DtoMapperBase<Player, PlayerDto>
{
    public override bool FromDto(Player entity, PlayerDto dto)
    {
        entity.Name = dto.Name;
        entity.Nationality = dto.Nationality;

        return true;
    }

    public override Expression<Func<Player, PlayerDto>> ToDtoExpression()
    {
        return entity => new PlayerDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Nationality = entity.Nationality,
        };
    }
}
