namespace RacingBroadcastTools.Application.Widgets;

public interface IWidgetEventBroadcaster
{
    void BroadcastEvent(string widget, object data);
}
