namespace RacingBroadcastTools.Application.Widgets;

public sealed class WidgetSettings<TSettings> : IWidgetSettings<TSettings>
    where TSettings : class, new()
{
    public TSettings Current { get; private set; } = new();

    public void Update(TSettings settings) => Current = settings;
}
