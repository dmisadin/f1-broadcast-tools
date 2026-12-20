namespace RacingBroadcastTools.Application.Widgets;

public interface IWidgetSettings<TSettings>
    where TSettings : class, new()
{
    TSettings Current { get; }
    void Update(TSettings settings);
}
