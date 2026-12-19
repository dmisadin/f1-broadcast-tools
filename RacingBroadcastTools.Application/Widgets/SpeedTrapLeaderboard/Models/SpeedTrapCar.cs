using RacingBroadcastTools.Application.Drivers.Models;

namespace RacingBroadcastTools.Application.Widgets.SpeedTrapLeaderboard.Models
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
