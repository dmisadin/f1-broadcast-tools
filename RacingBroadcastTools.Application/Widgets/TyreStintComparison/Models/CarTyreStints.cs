using RacingBroadcastTools.Application.Drivers.Models;

namespace RacingBroadcastTools.Application.Widgets.TyreStintComparison.Models;

public class CarTyreStints
{
    public DriverBasicDetails? Driver { get; set; }
    public IList<TyreStint> TyreStints { get; set; }
}
