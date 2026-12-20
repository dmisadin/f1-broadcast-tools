using RacingBroadcastTools.Domain.Common;

namespace RacingBroadcastTools.Domain.Enums
{
    public enum Team : byte
    {
        [Label("Mercedes", "MER")]
        Mercedes,
        [Label("Ferrari", "FER")]
        Ferrari,
        [Label("Red Bull Racing", "RBR")]
        RedBullRacing,
        [Label("Williams", "WIL")]
        Williams,
        [Label("Aston Martin", "AM")]
        AstonMartin,
        [Label("Alpine", "ALP")]
        Alpine,
        [Label("AlphaTauri", "AT")]
        AlphaTauri,
        [Label("Haas", "HAAS")]
        Haas,
        [Label("McLaren", "MCL")]
        McLaren,
        [Label("Alfa Romeo", "AR")]
        AlfaRomeo,

        // Added in F1 24
        F1Generic = 41,

        Mercedes2020 = 85,
        Ferrari2020,
        RedBull2020,
        Williams2020,
        RacingPoint2020,
        Renault2020,
        AlphaTauri2020,
        Haas2020,
        McLaren2020,
        AlfaRomeo2020,

        AstonMartinDB11V12 = 95,
        AstonMartinVantageF1Edition,
        AstonMartinVantageSafetyCar,
        FerrariF8Tributo,
        FerrariRoma,
        McLaren720S,
        McLarenArtura,
        MercedesAMGGTBlackSeriesSafetyCar,
        MercedesAMGGTRPro,
        F1CustomTeam,

        Prema21 = 106,
        UniVirtuosi21,
        Carlin21,
        Hitech21,
        ArtGP21,
        MPMotorsport21,
        Charouz21,
        Dams21,
        Campos21,
        BWT21,
        Trident21,

        MercedesAMGGTBlackSeries = 117,

        Mercedes22 = 118,
        Ferrari22,
        RedBullRacing22,
        Williams22,
        AstonMartin22,
        Alpine22,
        AlphaTauri22,
        Haas22,
        McLaren22,
        AlfaRomeo22,
        Konnersport22,
        Konnersport,

        Prema22 = 130,
        Virtuosi22,
        Carlin22,
        MPMotorsport22,
        Charouz22,
        Dams22,
        Campos22,
        VanAmersfoortRacing22,
        Trident22,
        Hitech22,
        ArtGP22,

        // Added in F1 25
        APXGP24 = 142,

        // Added in F1 24
        ArtGP23 = 143,
        Campos23,
        Carlin23,
        PHM23,
        Dams23,
        Hitech23,
        MPMotorsport23,
        Prema23,
        Trident23,
        VanAmersfoortRacing23,
        Virtuosi23,

        // Added in F1 25
        APXGP25 = 154,
        Konnersport24,

        ArtGP24 = 158,
        Campos24,
        RodinMotorsport24,
        AIXRacing24,
        Dams24,
        Hitech24,
        MPMotorsport24,
        Prema24,
        Trident24,
        VanAmersfoortRacing24,
        Invicta24,

        Mercedes24 = 185,
        Ferrari24,
        RedBullRacing24,
        Williams24,
        AstonMartin24,
        Alpine24,
        RB24,
        Haas24,
        McLaren24,
        Sauber24,

        Undefined = 255
    }
}
