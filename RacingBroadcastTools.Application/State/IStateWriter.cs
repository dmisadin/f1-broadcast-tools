namespace RacingBroadcastTools.Application.State;

public interface IStateWriter<in TModel>
{
    void Update(TModel newState);
}
