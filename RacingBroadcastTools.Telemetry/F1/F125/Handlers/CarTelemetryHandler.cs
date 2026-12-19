using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Domain.Telemetry.CarTelemetry;
using RacingBroadcastTools.Telemetry.F1.Common;
using RacingBroadcastTools.Telemetry.F1.F125.ModelFactories;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.CarTelemetry;

namespace RacingBroadcastTools.Telemetry.F1.F125.Handlers
{
    public class CarTelemetryHandler : GenericHandler<CarTelemetryPacket, CarTelemetry>
    {
        private readonly IStateWriter<CarTelemetry> _carTelemetryState;

        public CarTelemetryHandler(IStateWriter<CarTelemetry> carTelemetryState) 
        {
            _carTelemetryState = carTelemetryState;
        }

        protected override IModelFactory<CarTelemetryPacket, CarTelemetry> ModelFactory => new CarTelemetryModelFactory();

        public override void OnReceived(CarTelemetryPacket packet)
        {
            var carTelemetryModel = ModelFactory.ToModel(packet);
            _carTelemetryState.Update(carTelemetryModel);
        }
    }
}
