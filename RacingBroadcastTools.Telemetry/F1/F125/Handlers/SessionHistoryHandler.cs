using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Domain.Telemetry.SessionHistory;
using RacingBroadcastTools.Telemetry.F1.Common;
using RacingBroadcastTools.Telemetry.F1.F125.ModelFactories;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.SessionHistory;

namespace RacingBroadcastTools.Telemetry.F1.F125.Handlers
{
    public class SessionHistoryHandler : GenericHandler<SessionHistoryPacket, SessionHistory>
    {
        private readonly IStateWriter<SessionHistory> _sessionHistoryState;

        public SessionHistoryHandler(IStateWriter<SessionHistory> sessionHistoryState)
        {
            _sessionHistoryState = sessionHistoryState;
        }

        protected override IModelFactory<SessionHistoryPacket, SessionHistory> ModelFactory => new SessionHistoryModelFactory();

        public override void OnReceived(SessionHistoryPacket packet)
        {
            var sessionHistoryModel = ModelFactory.ToModel(packet);

            if (sessionHistoryModel != null)
                _sessionHistoryState.Update(sessionHistoryModel);
            /*
                This packet contains lap times and tyre usage for the session. This packet works slightly differently
                to other packets. To reduce CPU and bandwidth, each packet relates to a specific vehicle and is
                sent every 1/20 s, and the vehicle being sent is cycled through. Therefore in a 20 car race you
                should receive an update for each vehicle at least once per second.
            */
        }
    }
}
