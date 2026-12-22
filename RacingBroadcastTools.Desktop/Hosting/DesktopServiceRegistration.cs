using RacingBroadcastTools.Application.Drivers;
using RacingBroadcastTools.Application.Widgets;
using RacingBroadcastTools.Application.Widgets.HaloTelemetry;
using RacingBroadcastTools.Application.Widgets.HaloTelemetry.Models;
using RacingBroadcastTools.Application.Widgets.Minimap;
using RacingBroadcastTools.Application.Widgets.Minimap.Models;
using RacingBroadcastTools.Application.Widgets.Stopwatch;
using RacingBroadcastTools.Application.Widgets.Stopwatch.Models;
using RacingBroadcastTools.Application.Widgets.TimingTower;
using RacingBroadcastTools.Application.Widgets.TimingTower.Models;
using RacingBroadcastTools.Desktop.Overlays;
using RacingBroadcastTools.Desktop.Shell;
using RacingBroadcastTools.Desktop.Widgets;
using RacingBroadcastTools.Desktop.Widgets.HaloTelemetry;
using RacingBroadcastTools.Desktop.Widgets.Minimap;
using RacingBroadcastTools.Desktop.Widgets.Stopwatches;
using RacingBroadcastTools.Desktop.Widgets.TimingTower;

namespace RacingBroadcastTools.Desktop.Hosting;

public static class DesktopServiceRegistration
{
    public static IServiceCollection AddDesktop(this IServiceCollection services)
    {
        services.AddSingleton<IWidgetEventBroadcaster, NullWidgetEventBroadcaster>();
        services.AddSingleton<IDriverDetailsBroadcaster, NullDriverDetailsBroadcaster>();

        services.AddSingleton<IOverlayLayout, OverlayLayout>();
        services.AddSingleton<IDemoDataOptions, DemoDataOptions>();
        services.AddScoped(typeof(IWidgetFeed<>), typeof(WidgetFeed<>));

        services.AddTransient<IWidget<HaloTelemetryViewModel>, HaloTelemetryWidget>();
        services.AddSingleton<IDemoDataProvider<HaloTelemetryViewModel>, HaloTelemetryDemoData>();

        services.AddTransient<IWidget<TimingTowerViewModel>, TimingTowerWidget>();
        services.AddSingleton<IDemoDataProvider<TimingTowerViewModel>, TimingTowerDemoData>();

        services.AddTransient<IWidget<MinimapViewModel>, MinimapWidget>();
        services.AddSingleton<IDemoDataProvider<MinimapViewModel>, MinimapDemoData>();
        services.AddSingleton<ITrackImageSizes, TrackImageSizes>();

        services.AddTransient<IWidget<StopwatchSpectatedViewModel>, StopwatchSpectatedWidget>();
        services.AddTransient<IWidget<StopwatchView>, StopwatchViewWidget>();
        services.AddSingleton<IDemoDataProvider<StopwatchView>, StopwatchDemoData>();
        services.AddTransient<IWidget<StopwatchListViewModel>, StopwatchListWidget>();
        services.AddTransient<IWidget<StopwatchListView>, StopwatchListViewWidget>();
        services.AddSingleton<IDemoDataProvider<StopwatchListView>, StopwatchListDemoData>();

        services.AddSingleton<UiDispatcher>();
        services.AddSingleton<IUiDispatcher>(provider => provider.GetRequiredService<UiDispatcher>());
        services.AddSingleton<IClipboardService, ClipboardService>();
        services.AddSingleton<IWebViewEnvironmentProvider, WebViewEnvironmentProvider>();
        services.AddSingleton<OverlayWindowController>();

        return services;
    }
}
