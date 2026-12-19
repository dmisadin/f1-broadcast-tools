using RacingBroadcastTools.Domain.Enums;
using RacingBroadcastTools.Domain.Telemetry.Event;

namespace RacingBroadcastTools.Application.Widgets.SessionEvents;

public interface ISessionEventService
{
    void HandlePenaltyTracking(Penalty penalty, GameYear gameYear);
    void HandleSessionEvents(Event sessionEvent);
}
