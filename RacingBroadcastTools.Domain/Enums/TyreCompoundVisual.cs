using RacingBroadcastTools.Domain.Common;

namespace RacingBroadcastTools.Domain.Enums
{
    public enum TyreCompoundVisual : byte
    {
        // F1
        [Label("Intermediate", "I")]
        Inter = 7,
        [Label("Wet", "W")]
        Wet = 8,

        // F1 Classic
        [Label("Dry", "D")]
        F1Classic_Dry = 9,
        [Label("Wet", "W")]
        F1Classic_Wet = 10,

        // F2 '19
        [Label("Wet", "W")]
        F2_Wet = 15,

        // F1
        [Label("Soft", "S")]
        Soft = 16,
        [Label("Medium", "M")]
        Medium = 17,
        [Label("Hard", "H")]
        Hard = 18,

        // F2 '19
        [Label("Super Soft", "SS")]
        F2_SuperSoft = 19,
        [Label("Soft", "S")]
        F2_Soft = 20,
        [Label("Medium", "M")]
        F2_Medium = 21,
        [Label("Hard", "H")]
        F2_Hard = 22
    }
}
