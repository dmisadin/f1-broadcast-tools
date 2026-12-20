using Microsoft.Extensions.Logging;
using RacingBroadcastTools.Application.Timing;
using RacingBroadcastTools.Domain.Enums;
using RacingBroadcastTools.Domain.Telemetry.Lap;

namespace RacingBroadcastTools.Application.State
{
    public class LapState : DictionaryStateBase<LapDetails>
    {
        public object Lock => _lock;

        private readonly ILapService lapService;
        private readonly ILogger<LapState> logger;

        public LapState(ILapService lapService, ILogger<LapState> logger)
        {
            this.lapService = lapService;
            this.logger = logger;
        }

        protected override void BeforeEnumerableMerged(IEnumerable<LapDetails> newState)
        {
            lapService.UpdateDriversOnFlyingLap(this.State, newState);
        }

        protected override void OnModelMerged(int key, LapDetails existingModel, LapDetails newModel)
        {
            if (existingModel.GameYear == GameYear.F123)
                this.CheckAndServeTimePenalites(existingModel);
        }

        private void CheckAndServeTimePenalites(LapDetails existingModel)
        {
            if (existingModel.PitStatus != PitStatus.None)
                this.RemoveServedPenalty(existingModel);
            else
                existingModel.IsServingPenalty = false;
        }

        private void RemoveServedPenalty(LapDetails driverLapData)
        {
            if (driverLapData.UnservedPenalties.Count() == 0
                || driverLapData.NumUnservedDriveThroughPens != 0
                || driverLapData.NumUnservedStopGoPens != 0
                || driverLapData.IsServingPenalty)
                return;
            // Speeding in the pit lane could become an edge case
            try
            {
                driverLapData.UnservedPenalties.Dequeue();
                driverLapData.IsServingPenalty = true;
            }
            catch (Exception e)
            {
                logger.LogWarning(e, "Failed to remove a served penalty from the queue");
            }
        }

        public LapDetails? GetModelAtPosition(int position)
        {
            return State?.FirstOrDefault(l => l.Value.CarPosition == position).Value;
        }

        public int? GetVehicleIdxAtPosition(int position)
        {
            return State?.FirstOrDefault(l => l.Value.CarPosition == position).Key;
        }

        public List<LapDetails>? GetModelAndFollowingCarModel(int vehicleIdx)
        {
            if (State == null || !State.ContainsKey(vehicleIdx))
                return null;

            var driverLapData = State.GetValueOrDefault(vehicleIdx);

            if (driverLapData == null)
                return null;

            var carPosition = driverLapData.CarPosition;
            var result = new List<LapDetails> { driverLapData };
            var followingDriverLapData = GetModelAtPosition(carPosition + 1);

            if (followingDriverLapData != null)
                result.Add(followingDriverLapData);

            return result;
        }

        public List<int>? GetCarAndFollowingCarVehicleIdx(int vehicleIdx)
        {
            if (State == null || !State.ContainsKey(vehicleIdx))
                return null;

            var driverLapData = State.GetValueOrDefault(vehicleIdx);

            if (driverLapData == null)
                return null;

            var carPosition = driverLapData.CarPosition;
            var result = new List<int> { vehicleIdx };
            var followingVehicleIdx = GetVehicleIdxAtPosition(carPosition + 1);

            if (followingVehicleIdx != null)
                result.Add(followingVehicleIdx.Value);

            return result;
        }

        public byte GetLeadingLapNumber()
        {
            var firstPlaceDriver = GetModelAtPosition(1);
            return firstPlaceDriver?.CurrentLapNum ?? 0;
        }
    }
}
