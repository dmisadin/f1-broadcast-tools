using RacingBroadcastTools.Application.Common.Dtos;
using RacingBroadcastTools.Domain.Common;
using System.Linq.Expressions;

namespace RacingBroadcastTools.Application.Common.Mappers;

public abstract class DtoMapperBase<TEntity, TDto> : IDtoMapper<TEntity, TDto>
    where TEntity : BaseEntity
    where TDto : BaseDto
{
    private Func<TEntity, TDto>? toDtoCompiled;

    public abstract bool FromDto(TEntity entity, TDto dto);
    public abstract Expression<Func<TEntity, TDto>> ToDtoExpression();

    public TDto ToDto(TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        toDtoCompiled ??= ToDtoExpression().Compile();
        return toDtoCompiled(entity);
    }
}
