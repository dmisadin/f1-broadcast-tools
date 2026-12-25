using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using RacingBroadcastTools.Api.WebSockets;
using RacingBroadcastTools.Application.Drivers;
using RacingBroadcastTools.Application.Widgets;

namespace RacingBroadcastTools.Api;

public static class ApiServiceRegistration
{
    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        services.AddControllers()
                .AddApplicationPart(typeof(ApiServiceRegistration).Assembly)
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                });

        services.AddSingleton<DriverDetailsBroadcastService>();
        services.AddSingleton<IDriverDetailsBroadcaster>(provider => provider.GetRequiredService<DriverDetailsBroadcastService>());

        services.AddSingleton<WebSocketConnectionManager>();
        services.AddSingleton<WebSocketBroadcastService>();
        services.AddSingleton<IWidgetEventBroadcaster>(provider => provider.GetRequiredService<WebSocketBroadcastService>());
        services.AddHostedService(provider => provider.GetRequiredService<WebSocketBroadcastService>());

        services.AddSingleton<OverlayLayoutBroadcastService>();
        services.AddHostedService(provider => provider.GetRequiredService<OverlayLayoutBroadcastService>());

        return services;
    }

    public static WebApplication UseApi(this WebApplication app)
    {
        app.UseWebSockets();
        app.UseRouting();
        app.MapControllers();
        app.UseCors(policy => policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());

        return app;
    }
}
