using RacingBroadcastTools.Domain.Telemetry.SessionHistory;

namespace RacingBroadcastTools.Application.Timing;

public interface ILapTimeService
{
    void UpdatePersonalBestLap(SessionHistory sessionHistory);
    void UpdateLatestLapTimes(SessionHistory sessionHistory);
    void UpdateFastestSectors(SessionHistory driverSessionHistory);
}
