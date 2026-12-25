using Microsoft.Extensions.DependencyInjection;
using RacingBroadcastTools.Application.Drivers.Models;
using RacingBroadcastTools.Application.Widgets.HaloTelemetry.Models;
using RacingBroadcastTools.Application.Widgets.Minimap.Models;
using RacingBroadcastTools.Application.Widgets.Stopwatch.Models;
using RacingBroadcastTools.Application.Widgets.TimingTower.Models;

namespace RacingBroadcastTools.Application.Widgets.Demo;

public static class DemoDataServiceExtensions
{
    public static IServiceCollection AddDemoData(this IServiceCollection services)
    {
        services.AddSingleton<IDemoDataOptions, DemoDataOptions>();
        services.AddSingleton<IDemoDataProvider<IReadOnlyList<DriverBasicDetails>>, DriverDetailsDemoData>();

        services.AddWidgetDemo<HaloTelemetryViewModel, HaloTelemetryDemoData>();
        services.AddWidgetDemo<MinimapViewModel, MinimapDemoData>();
        services.AddWidgetDemo<TimingTowerViewModel, TimingTowerDemoData>();
        services.AddWidgetDemo<StopwatchSpectatedViewModel, StopwatchSpectatedDemoData>();
        services.AddWidgetDemo<StopwatchListViewModel, StopwatchListDemoData>();

        return services;
    }

    private static void AddWidgetDemo<TViewModel, TProvider>(this IServiceCollection services)
        where TViewModel : class
        where TProvider : class, IDemoDataProvider<TViewModel>
    {
        services.AddSingleton<TProvider>();
        services.AddSingleton<IDemoDataProvider<TViewModel>>(provider => provider.GetRequiredService<TProvider>());
        services.AddSingleton<IDemoDataProvider<object>>(provider => provider.GetRequiredService<TProvider>());
    }
}
