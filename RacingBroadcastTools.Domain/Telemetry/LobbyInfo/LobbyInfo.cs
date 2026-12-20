using RacingBroadcastTools.Domain.Common;

namespace RacingBroadcastTools.Domain.Telemetry.LobbyInfo
{
    public class LobbyInfo : MergeableBase<LobbyInfo>
    {
        public byte NumPlayers { get; set; }
        public LobbyInfoDetails[] Details { get; set; } = new LobbyInfoDetails[Sizes.MaxPlayers];
    }
}
