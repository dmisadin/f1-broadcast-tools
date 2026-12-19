using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Domain.Telemetry.Participants;
using RacingBroadcastTools.Telemetry.F1.Common;
using RacingBroadcastTools.Telemetry.F1.F125.ModelFactories;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.Participants;

namespace RacingBroadcastTools.Telemetry.F1.F125.Handlers
{
    public class ParticipantsHandler : GenericHandler<ParticipantsPacket, Participants>
    {
        private readonly IStateWriter<Participants> _participantsState;
        public ParticipantsHandler(IStateWriter<Participants> participantsState)
        {
            _participantsState = participantsState;
        }
        protected override IModelFactory<ParticipantsPacket, Participants> ModelFactory => new ParticipantsModelFactory();

        public override void OnReceived(ParticipantsPacket packet)
        {
            var participants = ModelFactory.ToModel(packet);
            _participantsState.Update(participants);
        }
    }
}
