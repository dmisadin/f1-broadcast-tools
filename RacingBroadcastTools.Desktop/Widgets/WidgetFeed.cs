using RacingBroadcastTools.Application.Widgets;

namespace RacingBroadcastTools.Desktop.Widgets;

internal sealed class WidgetFeed<TViewModel> : IWidgetFeed<TViewModel>
    where TViewModel : class
{
    private readonly IWidget<TViewModel> widget;
    private readonly IDemoDataProvider<TViewModel> demoData;
    private readonly IDemoDataOptions demoOptions;

    public WidgetFeed(IWidget<TViewModel> widget, IDemoDataProvider<TViewModel> demoData, IDemoDataOptions demoOptions)
    {
        this.widget = widget;
        this.demoData = demoData;
        this.demoOptions = demoOptions;
    }

    public WidgetFrame<TViewModel> Current()
    {
        var live = widget.GetViewModel();
        if (live is not null)
            return new WidgetFrame<TViewModel>(live, IsDemo: false);

        return demoOptions.IsEnabled ? Demo() : WidgetFrame<TViewModel>.Empty;
    }

    public WidgetFrame<TViewModel> Demo() => new(demoData.Create(), IsDemo: true);
}

internal sealed class DemoDataOptions : IDemoDataOptions
{
    private volatile bool isEnabled = true;

    public event Action? Changed;

    public bool IsEnabled => isEnabled;

    public void SetEnabled(bool enabled)
    {
        if (isEnabled == enabled)
            return;

        isEnabled = enabled;
        Changed?.Invoke();
    }
}
