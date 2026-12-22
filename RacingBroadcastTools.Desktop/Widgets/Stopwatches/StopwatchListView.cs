using RacingBroadcastTools.Application.Drivers.Models;
using RacingBroadcastTools.Application.Widgets.Stopwatch.Models;

namespace RacingBroadcastTools.Desktop.Widgets.Stopwatches;

public sealed record StopwatchEntry(StopwatchCar Car, DriverBasicDetails? Driver);

public sealed record StopwatchListView(StopwatchListViewModel Model, IReadOnlyList<StopwatchEntry> Cars);
