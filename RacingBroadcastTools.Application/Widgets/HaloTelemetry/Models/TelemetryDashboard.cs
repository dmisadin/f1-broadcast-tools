namespace RacingBroadcastTools.Application.Widgets.HaloTelemetry.Models
{
    public class TelemetryDashboard
    {
        public byte VehicleIdx { get; set; }
        public ushort Speed { get; set; }
        public float Throttle { get; set; }
        public float Brake { get; set; }
        public sbyte Gear { get; set; }
        public ushort EngineRPM { get; set; }
        public double EngineRPMPercentage { get; set; }
        public bool DRS { get; set; } = false;

        public byte Position { get; set; }
    }
}
