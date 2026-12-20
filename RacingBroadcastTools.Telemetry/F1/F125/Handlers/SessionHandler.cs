using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Domain.Telemetry.Session;
using RacingBroadcastTools.Telemetry.F1.Common;
using RacingBroadcastTools.Telemetry.F1.F125.ModelFactories;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.Session;

namespace RacingBroadcastTools.Telemetry.F1.F125.Handlers
{
    public class SessionHandler : GenericHandler<SessionPacket, Session>
    {
        private readonly IStateWriter<Session> _sessionState;
        public SessionHandler(IStateWriter<Session> sessionState)
        {
            _sessionState = sessionState;
        }
        protected override IModelFactory<SessionPacket, Session> ModelFactory => new SessionModelFactory();

        public override void OnReceived(SessionPacket packet)
        {
            var sessionModel = ModelFactory.ToModel(packet);
            _sessionState.Update(sessionModel);
        }
    }
}
