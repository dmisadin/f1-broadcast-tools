namespace RacingBroadcastTools.Application.State;

public interface IDictionaryStateWriter<TModel> : IStateWriter<TModel>
{
    void Update(IEnumerable<TModel> newState);
}
