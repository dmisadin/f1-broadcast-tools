using Microsoft.Extensions.DependencyInjection;

namespace RacingBroadcastTools.Telemetry.F1.F125.Handlers
{
    public static class HandlerRegistration
    {
        public static IServiceCollection AddF125Handlers(this IServiceCollection services)
        {
            services.AddSingleton<MotionHandler>();
            services.AddSingleton<ParticipantsHandler>();
            services.AddSingleton<SessionHandler>();
            services.AddSingleton<CarTelemetryHandler>();
            services.AddSingleton<EventsHandler>();
            services.AddSingleton<CarStatusHandler>();
            services.AddSingleton<FinalClassificationHandler>();
            services.AddSingleton<LapHandler>();
            services.AddSingleton<SessionHistoryHandler>();
            services.AddSingleton<CarDamageHandler>();
            services.AddSingleton<LobbyInfoHandler>();

            return services;
        }
    }
}
