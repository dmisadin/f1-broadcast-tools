using RacingBroadcastTools.Application.Drivers;
using RacingBroadcastTools.Application.Widgets;

namespace RacingBroadcastTools.Desktop.Hosting;

internal sealed class NullWidgetEventBroadcaster : IWidgetEventBroadcaster
{
    public void BroadcastEvent(string widget, object data)
    {
    }
}

internal sealed class NullDriverDetailsBroadcaster : IDriverDetailsBroadcaster
{
    public Task UpdateDrivers() => Task.CompletedTask;
}
