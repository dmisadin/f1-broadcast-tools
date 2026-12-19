using RacingBroadcastTools.Domain.Telemetry.Lap;

namespace RacingBroadcastTools.Application.Timing;

public interface ILapService
{
    void UpdateDriversOnFlyingLap(IDictionary<int, LapDetails> oldState, IEnumerable<LapDetails> newState);
}
