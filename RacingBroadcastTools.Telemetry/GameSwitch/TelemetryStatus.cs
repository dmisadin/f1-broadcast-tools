using RacingBroadcastTools.Domain.Enums;
using RacingBroadcastTools.Telemetry.F1.Common;

namespace RacingBroadcastTools.Telemetry.GameSwitch;

public sealed record TelemetryStatus(TelemetryListenerState State, PacketFormat? Format, int Port, string? Error = null)
{
    public static TelemetryStatus Stopped { get; } = new(TelemetryListenerState.Stopped, null, TelemetryPorts.Default);
}
