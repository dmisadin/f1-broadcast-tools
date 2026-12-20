using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Domain.Telemetry.CarStatus;
using RacingBroadcastTools.Telemetry.F1.Common;
using RacingBroadcastTools.Telemetry.F1.F125.ModelFactories;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.CarStatus;

namespace RacingBroadcastTools.Telemetry.F1.F125.Handlers
{
    public class CarStatusHandler : GenericHandler<CarStatusPacket, CarStatus>
    {
        private readonly IStateWriter<CarStatus> _carStatusState;

        public CarStatusHandler(IStateWriter<CarStatus> carStatusState) 
        {
            _carStatusState = carStatusState;
        }

        protected override IModelFactory<CarStatusPacket, CarStatus> ModelFactory => new CarStatusModelFactory();

        public override void OnReceived(CarStatusPacket packet)
        {
            var carStatusModel = ModelFactory.ToModel(packet);
            _carStatusState.Update(carStatusModel);
        }
    }
}
