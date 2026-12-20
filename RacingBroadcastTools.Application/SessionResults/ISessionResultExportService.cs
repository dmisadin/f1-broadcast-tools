using RacingBroadcastTools.Domain.Telemetry.FinalClassification;

namespace RacingBroadcastTools.Application.SessionResults;

public interface ISessionResultExportService
{
    void Enqueue(FinalClassification finalClassification);
}
