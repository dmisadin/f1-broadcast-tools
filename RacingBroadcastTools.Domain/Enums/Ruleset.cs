namespace RacingBroadcastTools.Domain.Enums
{
    public enum Ruleset : byte
    {
        PracticeAndQualifying = 0,
        Race = 1,
        TimeTrial = 2,
        TImeAttack = 4,
        CheckpointChallenge = 6,
        Autocross = 8,
        Drift = 9,
        AverageSpeedZone = 10,
        RivalDuel = 11,
        Elimination = 12    // Added in F1 25
    }
}
