using RacingBroadcastTools.Domain.Enums;

namespace RacingBroadcastTools.Telemetry.GameSwitch;

public interface IGameManager
{
    bool SwitchGame(PacketFormat format);
    void Stop();
}
