using RacingBroadcastTools.Application.SessionResults.Models;
using RacingBroadcastTools.Domain.Telemetry.FinalClassification;

namespace RacingBroadcastTools.Application.SessionResults;

public interface ISessionResultFactory
{
    SessionResult Create(FinalClassification finalClassification);
}
