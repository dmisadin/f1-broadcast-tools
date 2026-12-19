using RacingBroadcastTools.Domain.Common;
using System.Linq.Expressions;

namespace RacingBroadcastTools.Application.Common.Mapping
{
    public interface IDtoFactory<TEntity, TDto> 
        where TEntity : BaseEntity
        where TDto : class
    {
        Expression<Func<TEntity, TDto>> ToDtoExpression();
        TDto ToDto(TEntity entity); 
        TEntity FromDto(TDto dto);
    }
}
