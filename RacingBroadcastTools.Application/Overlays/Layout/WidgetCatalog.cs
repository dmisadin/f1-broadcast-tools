using RacingBroadcastTools.Application.Widgets.HaloTelemetry;
using RacingBroadcastTools.Application.Widgets.Minimap;
using RacingBroadcastTools.Application.Widgets.Stopwatch;
using RacingBroadcastTools.Application.Widgets.TimingTower;

namespace RacingBroadcastTools.Application.Overlays.Layout;

public sealed record WidgetDescriptor(string Key, string DisplayName, int Width, int Height, int DefaultX, int DefaultY);

public static class WidgetCatalog
{
    public const int StageWidth = 1920;
    public const int StageHeight = 1080;

    public static IReadOnlyList<WidgetDescriptor> All { get; } =
    [
        new(HaloTelemetryWidget.WidgetKey, "Halo Telemetry", 1532, 648, (StageWidth - 1532) / 2, StageHeight - 648),
        new(TimingTowerWidget.WidgetKey, "Timing Tower", 570, 1080, 24, 0),
        new(MinimapWidget.WidgetKey, "Minimap", 500, 500, StageWidth - 500 - 24, 24),
        new(StopwatchSpectatedWidget.WidgetKey, "Stopwatch", 320, 136, (StageWidth - 320) / 2, 24),
        new(StopwatchListWidget.WidgetKey, "Stopwatch List", 992, 136, (StageWidth - 992) / 2, 24 + 136 + 24),
    ];

    public static WidgetDescriptor? Find(string key) => All.FirstOrDefault(widget => widget.Key == key);
}
