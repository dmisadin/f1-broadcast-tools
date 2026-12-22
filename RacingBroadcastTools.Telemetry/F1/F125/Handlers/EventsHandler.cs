using Microsoft.Extensions.DependencyInjection;
using RacingBroadcastTools.Application.Widgets.SessionEvents;
using RacingBroadcastTools.Domain.Telemetry.Event;
using RacingBroadcastTools.Telemetry.F1.Common;
using RacingBroadcastTools.Telemetry.F1.F125.ModelFactories;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.Event;

namespace RacingBroadcastTools.Telemetry.F1.F125.Handlers
{
    // This should be a stateless handler, just send data to client
    public class EventsHandler : GenericHandler<EventPacket, Event>
    {
        private readonly IServiceScopeFactory scopeFactory;

        public EventsHandler(IServiceScopeFactory scopeFactory)
        {
            this.scopeFactory = scopeFactory;
        }

        protected override IModelFactory<EventPacket, Event> ModelFactory => new EventModelFactory();

        public override void OnReceived(EventPacket packet)
        {
            var eventModel = ModelFactory.ToModel(packet);
            if (!EventCodes.EnabledEvents.Contains(eventModel.EventStringCode))
                return;

            using var scope = scopeFactory.CreateScope();
            scope.ServiceProvider.GetRequiredService<ISessionEventService>().HandleSessionEvents(eventModel);
        }
    }
}
