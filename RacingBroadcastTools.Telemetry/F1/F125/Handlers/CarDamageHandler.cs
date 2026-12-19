using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Domain.Telemetry.CarDamage;
using RacingBroadcastTools.Telemetry.F1.Common;
using RacingBroadcastTools.Telemetry.F1.F125.ModelFactories;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.CarDamage;

namespace RacingBroadcastTools.Telemetry.F1.F125.Handlers
{
    public class CarDamageHandler : GenericHandler<CarDamagePacket, CarDamage>
    {
        private readonly IStateWriter<CarDamage> _carDamageState;

        public CarDamageHandler(IStateWriter<CarDamage> carDamageState)
        {
            _carDamageState = carDamageState;
        }

        protected override IModelFactory<CarDamagePacket, CarDamage> ModelFactory => new CarDamageModelFactory();

        public override void OnReceived(CarDamagePacket packet)
        {
            var carDamage = ModelFactory.ToModel(packet);
            _carDamageState.Update(carDamage);
        }
    }
}
