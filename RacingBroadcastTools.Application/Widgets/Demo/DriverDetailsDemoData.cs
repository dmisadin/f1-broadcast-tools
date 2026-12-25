using RacingBroadcastTools.Application.Drivers.Models;

namespace RacingBroadcastTools.Application.Widgets.Demo;

internal sealed class DriverDetailsDemoData : IDemoDataProvider<IReadOnlyList<DriverBasicDetails>>
{
    public const string DemoKey = "driver-details";

    public string Key => DemoKey;

    public IReadOnlyList<DriverBasicDetails> Create() => DemoRace.AllDrivers;
}
