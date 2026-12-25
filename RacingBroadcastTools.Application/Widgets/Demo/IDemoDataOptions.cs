namespace RacingBroadcastTools.Application.Widgets.Demo;

public interface IDemoDataOptions
{
    event Action? Changed;

    bool IsEnabled { get; }

    void SetEnabled(bool enabled);
}
