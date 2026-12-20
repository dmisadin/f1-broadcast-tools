using RacingBroadcastTools.Domain.Enums;
using RacingBroadcastTools.Domain.Teams;

namespace RacingBroadcastTools.Application.Drivers.Models
{
    public class DriverBasicDetails
    {
        public int VehicleIdx { get; set; }
        public Team TeamId { get; set; }
        public TeamDetails? TeamDetails { get; set; }
        public string Name { get; set; }
    }
}
