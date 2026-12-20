using RacingBroadcastTools.Domain.Enums;
using RacingBroadcastTools.Domain.Telemetry.LobbyInfo;
using RacingBroadcastTools.Telemetry.F1.Common;
using RacingBroadcastTools.Telemetry.F1.F123.Packets.LobbyInfo;
using System.Linq.Expressions;
using System.Text;

namespace RacingBroadcastTools.Telemetry.F1.F123.ModelFactories
{
    public class LobbyInfoModelFactory : ModelFactoryBase<LobbyInfoPacket, LobbyInfo>
    {
        public override Expression<Func<LobbyInfoPacket, LobbyInfo>> ToModelExpression()
        {
            return packet => new LobbyInfo
            {
                NumPlayers = packet.numPlayers,
                Details = packet.lobbyInfoData.Select(player => new LobbyInfoDetails
                {
                    AiControlled = player.aiControlled == Toggle.Enabled,
                    TeamId = player.teamId,
                    Nationality = player.nationality,
                    Platform = player.platform,
                    Name = Encoding.ASCII.GetString(Encoding.ASCII.GetBytes(player.name)).TrimEnd((char)0),
                    CarNumber = player.carNumber,
                    ReadyStatus = player.readyStatus
                }).ToArray()
            };
        }
    }
}
