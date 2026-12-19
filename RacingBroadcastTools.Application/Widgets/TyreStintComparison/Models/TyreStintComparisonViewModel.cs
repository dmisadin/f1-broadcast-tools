namespace RacingBroadcastTools.Application.Widgets.TyreStintComparison.Models;

public class TyreStintComparisonViewModel
{
    public byte TotalLaps { get; set; }
    public byte TotalSizePercentage { get; set; }
    public IEnumerable<CarTyreStints> Cars { get; set; }
    public IEnumerable<byte> PitStopLapMarkers { get; set; }= new List<byte> { 1 };
}
