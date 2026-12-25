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
