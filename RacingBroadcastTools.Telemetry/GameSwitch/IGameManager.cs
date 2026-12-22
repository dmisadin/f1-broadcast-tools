using RacingBroadcastTools.Domain.Enums;

namespace RacingBroadcastTools.Telemetry.GameSwitch;

public interface IGameManager
{
    event Action? StatusChanged;

    TelemetryStatus Status { get; }

    bool SwitchGame(PacketFormat format);
    bool Retry();
    void Stop();
}
