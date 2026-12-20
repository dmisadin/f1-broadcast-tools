using RacingBroadcastTools.Domain.Common;

namespace RacingBroadcastTools.Domain.Overlays
{
    public class Overlay : BaseEntity
    {
        public string Title { get; set; }

        public ICollection<Widget> Widgets { get; set; } = new List<Widget>();
    }
}
