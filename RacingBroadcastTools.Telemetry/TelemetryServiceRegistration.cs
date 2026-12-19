using Microsoft.Extensions.DependencyInjection;
using RacingBroadcastTools.Domain.Enums;
using RacingBroadcastTools.Telemetry.F1.Common;
using RacingBroadcastTools.Telemetry.F1.F123;
using RacingBroadcastTools.Telemetry.F1.F123.Handlers;
using RacingBroadcastTools.Telemetry.F1.F125;
using RacingBroadcastTools.Telemetry.F1.F125.Handlers;
using RacingBroadcastTools.Telemetry.GameSwitch;

namespace RacingBroadcastTools.Telemetry;

public static class TelemetryServiceRegistration
{
    public static IServiceCollection AddTelemetry(this IServiceCollection services)
    {
        services.AddKeyedTransient<ITelemetryClient, F123TelemetryClient>(PacketFormat.F123);
        services.AddKeyedTransient<ITelemetryClient, F125TelemetryClient>(PacketFormat.F125);
        services.AddSingleton<IGameManager, GameManager>();

        services.AddF123Handlers();
        services.AddF125Handlers();

        return services;
    }

    public static void StartTelemetry(this IServiceProvider services)
    {
        GameDetector.Initialize(services.GetRequiredService<IGameManager>());
        GameDetector.Start();
    }
}
