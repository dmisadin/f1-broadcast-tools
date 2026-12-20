using RacingBroadcastTools.Domain.Enums;

namespace RacingBroadcastTools.Domain.Telemetry.SessionHistory
{
    public class TyreStintHistoryDetails
    {
        public byte EndLap { get; set; } // 255 for current tyre
        public TyreCompoundActual TyreActualCompound { get; set; }
        public TyreCompoundVisual TyreVisualCompound { get; set; }
    }
}
