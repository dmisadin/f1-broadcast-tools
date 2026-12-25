using RacingBroadcastTools.Application.Drivers.Models;
using RacingBroadcastTools.Domain.Enums;
using RacingBroadcastTools.Domain.Teams;

namespace RacingBroadcastTools.Application.Widgets.Demo;

internal static class DemoRace
{
    public const GameYear Game = GameYear.F125;
    public const double LapSeconds = 30;
    public const int SpectatedVehicle = 0;
    public const int RetiredVehicle = 19;

    private const double SpacingSeconds = 1.1;
    private const double BattleAmplitudeSeconds = 0.9;

    private static readonly long StartTimestamp = System.Diagnostics.Stopwatch.GetTimestamp();

    private static readonly string[] Names =
    [
        "NOVAK", "MOREAU", "LINDQVIST", "OKAFOR", "BRANDT", "CASTILLO", "TANAKA", "FERREIRA", "KOWALSKI", "MARCHETTI",
        "HADDAD", "JENSEN", "DUVAL", "PETROV", "WHITAKER", "IBARRA", "SATO", "KERR", "VIDAL", "HOLM",
    ];

    private static readonly DriverBasicDetails[] Drivers = Names
        .Select((name, vehicleIdx) => new DriverBasicDetails
        {
            VehicleIdx = vehicleIdx,
            TeamId = (Team)(vehicleIdx / 2),
            TeamDetails = GameSpecifics.GetTeamDetails(Game, (Team)(vehicleIdx / 2)),
            Name = name,
        })
        .ToArray();

    public static IReadOnlyList<int> GridOrder { get; } = [8, 2, 0, 16, 4, 9, 17, 1, 5, 12, 3, 14, 10, 6, 13, 18, 11, 7, 15, 19];

    public static IReadOnlyList<DriverBasicDetails> AllDrivers => Drivers;

    public static int Count => Drivers.Length;

    public static double Seconds => System.Diagnostics.Stopwatch.GetElapsedTime(StartTimestamp).TotalSeconds;

    public static DriverBasicDetails Driver(int vehicleIdx) => Drivers[vehicleIdx];

    public static double Distance(int vehicleIdx, double time)
    {
        var slot = GridSlot(vehicleIdx);
        var frequency = 0.15 + 0.013 * vehicleIdx;
        var phase = vehicleIdx * 1.7;
        return -slot * SpacingSeconds + BattleAmplitudeSeconds * Math.Sin(time * frequency + phase);
    }

    public static int GridSlot(int vehicleIdx)
    {
        for (var slot = 0; slot < GridOrder.Count; slot++)
        {
            if (GridOrder[slot] == vehicleIdx)
                return slot;
        }

        return GridOrder.Count;
    }
}
