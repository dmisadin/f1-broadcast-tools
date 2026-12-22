using RacingBroadcastTools.Application.Drivers.Models;
using RacingBroadcastTools.Application.Widgets.Stopwatch.Models;

namespace RacingBroadcastTools.Desktop.Widgets.Stopwatches;

public sealed record StopwatchView(StopwatchSpectatedViewModel Model, StopwatchCar Car, DriverBasicDetails? Driver);
