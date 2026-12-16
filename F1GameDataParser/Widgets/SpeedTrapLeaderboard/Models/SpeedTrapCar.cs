using F1GameDataParser.ViewModels;

namespace F1GameDataParser.Widgets.SpeedTrapLeaderboard.Models
{
    public class SpeedTrapCar
    {
        public int VehicleIdx { get; set; }
        public DriverBasicDetails? Driver { get; set; }
        public short Speed { get; set; }  
        public int OrdinalNumber { get; set; }
        public bool NeedDivider { get; set; }
    }
}
