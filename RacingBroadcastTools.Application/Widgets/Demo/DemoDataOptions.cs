namespace RacingBroadcastTools.Application.Widgets.Demo;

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
