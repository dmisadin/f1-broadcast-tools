using RacingBroadcastTools.Application.Drivers.Models;

namespace RacingBroadcastTools.Application.Widgets.HaloTelemetry.Models
{
    public class HaloTelemetryViewModel : HybridTelemetryDashboard
    {
        public byte Turn { get; set; } = 0;
        public DriverBasicDetails? Driver { get; set; }
        public DriverBasicDetails? NextDriver { get; set; }
    }
}
