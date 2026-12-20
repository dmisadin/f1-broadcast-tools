using RacingBroadcastTools.Application.Timing;
using RacingBroadcastTools.Domain.Telemetry.SessionHistory;

namespace RacingBroadcastTools.Application.State
{
    public class SessionHistoryState : DictionaryStateBase<SessionHistory>
    {
        private readonly ILapTimeService sessionFastestLapService;

        public SessionHistoryState(ILapTimeService sessionFastestLapService)
        {
            this.sessionFastestLapService = sessionFastestLapService;
        }

        protected override int? GetModelKey(SessionHistory sessionHistory) => sessionHistory.CarIdx;

        protected override void OnModelAdded(int key, SessionHistory newModel)
        {
            OnModelMerged(key, null, newModel);
        }

        protected override void OnModelMerged(int key, SessionHistory? existingModel, SessionHistory newModel)
        {
            this.sessionFastestLapService.UpdatePersonalBestLap(newModel);
            this.sessionFastestLapService.UpdateLatestLapTimes(newModel);
            this.sessionFastestLapService.UpdateFastestSectors(newModel);
        }   
    }
}
