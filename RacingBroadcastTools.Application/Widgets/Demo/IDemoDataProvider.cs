namespace RacingBroadcastTools.Application.Widgets.Demo;

public interface IDemoDataProvider<out TViewModel>
    where TViewModel : class
{
    string Key { get; }

    TViewModel Create();
}
