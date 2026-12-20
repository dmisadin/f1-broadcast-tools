using Microsoft.Extensions.Logging;
using RacingBroadcastTools.Domain.Telemetry.Motion;

namespace RacingBroadcastTools.Application.State
{
    public class MotionState : DictionaryStateBase<CarMotionDetails>
    {
        public float MinX { get; private set; } = float.MaxValue;
        public float MaxX { get; private set; } = float.MinValue;
        public float MinZ { get; private set; } = float.MaxValue;
        public float MaxZ { get; private set; } = float.MinValue;

        private readonly ILogger<MotionState> logger;

        public MotionState(ILogger<MotionState> logger)
        {
            this.logger = logger;
        }

        /*
        public override void Update(IEnumerable<CarMotionDetails> newState)
        {
            base.Update(newState);
            AnalyzeTrack(newState);
        }
        */

        /// <summary>
        /// Use this when driving on the track to find bounds on map.
        /// Override Update method and call AnalyzeTrack.
        /// </summary>
        private void AnalyzeTrack(IEnumerable<CarMotionDetails> carMotionData)
        {
            foreach (var car in carMotionData)
            {
                if (car.WorldPositionX < MinX) MinX = car.WorldPositionX;
                if (car.WorldPositionX > MaxX) MaxX = car.WorldPositionX;

                if (car.WorldPositionZ < MinZ) MinZ = car.WorldPositionZ;
                if (car.WorldPositionZ > MaxZ) MaxZ = car.WorldPositionZ;
            }
            logger.LogDebug("Track bounds so far: X({MinX}, {MaxX}), Z({MinZ}, {MaxZ})", MinX, MaxX, MinZ, MaxZ);
        }
    }
}
