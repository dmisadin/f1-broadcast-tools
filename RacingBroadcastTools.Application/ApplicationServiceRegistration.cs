using Microsoft.Extensions.DependencyInjection;
using RacingBroadcastTools.Application.Common.Mappers;
using RacingBroadcastTools.Application.DriverOverrides;
using RacingBroadcastTools.Application.Drivers;
using RacingBroadcastTools.Application.Overlays;
using RacingBroadcastTools.Application.Overlays.Layout;
using RacingBroadcastTools.Application.Players;
using RacingBroadcastTools.Application.SessionResults;
using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Application.State.ComputedStates;
using RacingBroadcastTools.Application.Timing;
using RacingBroadcastTools.Application.Widgets;
using RacingBroadcastTools.Application.Widgets.Demo;
using RacingBroadcastTools.Application.Widgets.SessionEvents;
using RacingBroadcastTools.Domain.Telemetry.CarDamage;
using RacingBroadcastTools.Domain.Telemetry.CarStatus;
using RacingBroadcastTools.Domain.Telemetry.CarTelemetry;
using RacingBroadcastTools.Domain.Telemetry.Lap;
using RacingBroadcastTools.Domain.Telemetry.LobbyInfo;
using RacingBroadcastTools.Domain.Telemetry.Motion;
using RacingBroadcastTools.Domain.Telemetry.Participants;
using RacingBroadcastTools.Domain.Telemetry.Session;
using RacingBroadcastTools.Domain.Telemetry.SessionHistory;

namespace RacingBroadcastTools.Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddDictionaryState<MotionState, CarMotionDetails>();
        services.AddState<ParticipantsState, Participants>();
        services.AddState<SessionState, Session>();
        services.AddState<CarTelemetryState, CarTelemetry>();
        services.AddState<CarStatusState, CarStatus>();
        services.AddDictionaryState<LapState, LapDetails>();
        services.AddState<SessionHistoryState, SessionHistory>();
        services.AddState<CarDamageState, CarDamage>();
        services.AddState<LobbyInfoState, LobbyInfo>();
        services.AddSingleton<DriverOverrideState>();

        services.AddSingleton<PersonalBestLapState>();
        services.AddSingleton<LatestLapTimeState>();
        services.AddSingleton<DriversOnFlyingLapState>();
        services.AddSingleton<FastestSectorTimeState>();

        services.AddTransient<ILapService, LapService>();
        services.AddTransient<ILapTimeService, LapTimeService>();

        services.AddTransient<IDriverDetailService, DriverDetailService>();
        services.AddTransient<IDriverOverrideService, DriverOverrideService>();
        services.AddTransient<ISessionEventService, SessionEventService>();

        services.AddScoped<IPlayerService, PlayerService>();
        services.AddScoped<IOverlayService, OverlayService>();
        services.AddScoped<IWidgetService, WidgetService>();
        services.AddSingleton<IOverlayLayout, OverlayLayout>();

        services.AddDtoMappers();

        services.AddWidgets();
        services.AddDemoData();
        services.AddSessionResults();

        return services;
    }

    private static IServiceCollection AddDtoMappers(this IServiceCollection services)
    {
        var mapperInterface = typeof(IDtoMapper<,>);

        var mapperTypes = typeof(ApplicationServiceRegistration).Assembly
            .GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false })
            .Select(type => new
            {
                Implementation = type,
                Service = type.GetInterfaces()
                    .SingleOrDefault(i =>
                        i.IsGenericType &&
                        i.GetGenericTypeDefinition() == mapperInterface)
            })
            .Where(x => x.Service is not null);

        foreach (var mapper in mapperTypes)
        {
            services.AddSingleton(mapper.Service!, mapper.Implementation);
        }

        return services;
    }

    private static IServiceCollection AddState<TState, TModel>(this IServiceCollection services)
        where TState : class, IStateWriter<TModel>
    {
        services.AddSingleton<TState>();
        services.AddSingleton<IStateWriter<TModel>>(provider => provider.GetRequiredService<TState>());

        return services;
    }

    private static IServiceCollection AddDictionaryState<TState, TModel>(this IServiceCollection services)
        where TState : class, IDictionaryStateWriter<TModel>
    {
        services.AddState<TState, TModel>();
        services.AddSingleton<IDictionaryStateWriter<TModel>>(provider => provider.GetRequiredService<TState>());

        return services;
    }
}
