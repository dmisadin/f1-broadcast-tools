using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Domain.Telemetry.Lap;
using RacingBroadcastTools.Telemetry.F1.Common;
using RacingBroadcastTools.Telemetry.F1.F123.ModelFactories;
using RacingBroadcastTools.Telemetry.F1.F123.Packets.Lap;

namespace RacingBroadcastTools.Telemetry.F1.F123.Handlers
{
    public class LapHandler : GenericHandler<LapPacket, IEnumerable<LapDetails>>
    {
        private readonly IDictionaryStateWriter<LapDetails> _state;

        public LapHandler(IDictionaryStateWriter<LapDetails> lapState)
        {
            _state = lapState;
        }

        protected override IModelFactory<LapPacket, IEnumerable<LapDetails>> ModelFactory => new LapModelFactory();

        public override void OnReceived(LapPacket packet)
        {
            var lapModel = ModelFactory.ToModel(packet);
            _state.Update(lapModel);
        }
    }
}
