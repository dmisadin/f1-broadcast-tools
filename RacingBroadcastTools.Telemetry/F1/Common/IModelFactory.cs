using System.Linq.Expressions;

namespace RacingBroadcastTools.Telemetry.F1.Common
{
    public interface IModelFactory<TPacket, TModel>
        where TPacket : struct
        where TModel : class 
    {
        Expression<Func<TPacket, TModel>> ToModelExpression();
        TModel ToModel(TPacket packet);
    }
}
