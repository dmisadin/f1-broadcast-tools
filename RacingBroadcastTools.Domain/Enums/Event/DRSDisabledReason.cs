namespace RacingBroadcastTools.Domain.Enums.Event
{
    public enum DRSDisabledReason : byte
    {
        WetTrack = 0,
        SafetyCarDeployed,
        RedFlag,
        MinLapNotReached
    }
}
