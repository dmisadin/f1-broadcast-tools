using RacingBroadcastTools.Domain.Common;

namespace RacingBroadcastTools.Domain.Enums
{
    public enum SafetyCarType : byte
    {
        None,
        [Label("Safety Car")]
        Full,
        [Label("Virtual Safety Car")]
        Virtual,
        [Label("Formation Lap")]
        FormationLap
    }
}
