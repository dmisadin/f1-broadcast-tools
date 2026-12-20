using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Domain.Telemetry.CarTelemetry;
using RacingBroadcastTools.Telemetry.F1.Common;
using RacingBroadcastTools.Telemetry.F1.F123.ModelFactories;
using RacingBroadcastTools.Telemetry.F1.F123.Packets.CarTelemetry;

namespace RacingBroadcastTools.Telemetry.F1.F123.Handlers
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
