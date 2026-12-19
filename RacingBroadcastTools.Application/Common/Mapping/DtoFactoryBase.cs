using RacingBroadcastTools.Domain.Common;
using System.Linq.Expressions;

namespace RacingBroadcastTools.Application.Common.Mapping
{
    public abstract class DtoFactoryBase<TEntity, TDto> : IDtoFactory<TEntity, TDto>
        where TEntity : BaseEntity
        where TDto : class
    {
        public abstract Expression<Func<TEntity, TDto>> ToDtoExpression();
        public abstract TEntity FromDto(TDto dto);

        public virtual TDto ToDto(TEntity entity)
        {
            var expression = ToDtoExpression();
            return expression.Compile().Invoke(entity);
        }
    }
}
