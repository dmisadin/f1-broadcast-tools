using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Domain.Telemetry.Motion;
using RacingBroadcastTools.Telemetry.F1.Common;
using RacingBroadcastTools.Telemetry.F1.F125.ModelFactories;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.Motion;

namespace RacingBroadcastTools.Telemetry.F1.F125.Handlers
{
    public class MotionHandler : GenericHandler<MotionPacket, IEnumerable<CarMotionDetails>>
    {
        private readonly IDictionaryStateWriter<CarMotionDetails> _state;

        public MotionHandler(IDictionaryStateWriter<CarMotionDetails> motionState)
        {
            _state = motionState;
        }

        protected override IModelFactory<MotionPacket, IEnumerable<CarMotionDetails>> ModelFactory => new MotionModelFactory();

        public override void OnReceived(MotionPacket packet)
        {
            var lapModel = ModelFactory.ToModel(packet);
            _state.Update(lapModel);
        }
    }
}
