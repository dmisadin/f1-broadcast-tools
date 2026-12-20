using RacingBroadcastTools.Application.Drivers.Models;

namespace RacingBroadcastTools.Application.Widgets.SessionEvents.Models
{
    public class SessionEventViewModel
    {
        public long Id { get; set; }
        public DriverBasicDetails? Driver { get; set; }
        public DriverBasicDetails? InvolvedDriver { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
    }
}
