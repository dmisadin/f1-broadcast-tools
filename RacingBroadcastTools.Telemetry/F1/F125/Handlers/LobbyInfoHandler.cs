using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Domain.Telemetry.LobbyInfo;
using RacingBroadcastTools.Telemetry.F1.Common;
using RacingBroadcastTools.Telemetry.F1.F125.ModelFactories;
using RacingBroadcastTools.Telemetry.F1.F125.Packets.LobbyInfo;

namespace RacingBroadcastTools.Telemetry.F1.F125.Handlers
{
    public class LobbyInfoHandler : GenericHandler<LobbyInfoPacket, LobbyInfo>
    {
        private readonly IStateWriter<LobbyInfo> _state;
        public LobbyInfoHandler(IStateWriter<LobbyInfo> state)
        {
            _state = state;

        }
        protected override IModelFactory<LobbyInfoPacket, LobbyInfo> ModelFactory => new LobbyInfoModelFactory();

        public override void OnReceived(LobbyInfoPacket packet)
        {
            var lobbyInfoModel = ModelFactory.ToModel(packet);
            _state.Update(lobbyInfoModel);
        }
    }
}
