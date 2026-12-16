using F1GameDataParser.Enums;
using F1GameDataParser.ViewModels;

namespace F1GameDataParser.Widgets.TimingTower.Models
{
    public class DriverTimingDetails : DriverDetails
    {
        public byte TyreAge { get; set; }
        public ResultStatus ResultStatus { get; set; }
        public DriverStatus DriverStatus { get; set; }
        public int Penalties { get; set; }
        public byte Warnings { get; set; }
        public bool HasFastestLap { get; set; }
        public bool IsInPits { get; set; }

        public byte NumPitStops { get; set; }
        public int PositionsGained { get; set; }
    }
}
