using F1GameDataParser.ViewModels;

namespace F1GameDataParser.Widgets.SectorTimingComparison.Models;

public class DriverPreviousLapDetails
{
    public byte Position { get; set; }
    public int VehicleIdx { get; set; }
    public string VisualTyreCompound { get; set; }
    public DriverBasicDetails Driver { get; set; }
    public LapTimingStatus LapTiming { get; set; }
}
