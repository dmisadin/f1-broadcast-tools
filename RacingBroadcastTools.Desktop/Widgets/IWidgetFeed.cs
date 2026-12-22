namespace RacingBroadcastTools.Desktop.Widgets;

public sealed record WidgetFrame<TViewModel>(TViewModel? Data, bool IsDemo)
    where TViewModel : class
{
    public static WidgetFrame<TViewModel> Empty { get; } = new(null, false);
}

public interface IWidgetFeed<TViewModel>
    where TViewModel : class
{
    WidgetFrame<TViewModel> Current();

    WidgetFrame<TViewModel> Demo();
}

public interface IDemoDataProvider<out TViewModel>
    where TViewModel : class
{
    TViewModel Create();
}

public interface IDemoDataOptions
{
    event Action? Changed;

    bool IsEnabled { get; }

    void SetEnabled(bool enabled);
}
