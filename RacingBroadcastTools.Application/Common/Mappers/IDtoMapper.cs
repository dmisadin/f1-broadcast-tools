using RacingBroadcastTools.Domain.Common;
using System.Linq.Expressions;

namespace RacingBroadcastTools.Application.Common.Mappers;

public interface IDtoMapper<TEntity, TDto>
    where TEntity : BaseEntity
{
    Expression<Func<TEntity, TDto>> ToDtoExpression();

    bool FromDto(TEntity entity, TDto dto);

    TDto ToDto(TEntity entity);
}
