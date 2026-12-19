namespace RacingBroadcastTools.Application.Widgets.SectorTimingComparison.Models;

public sealed class SectorTimingComparisonSettings
{
    public byte? VehicleIdx { get; init; }
    public byte? ComparingVehicleIdx { get; init; }
    public int? LapNumber { get; init; }
}
