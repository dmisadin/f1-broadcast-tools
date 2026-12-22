using RacingBroadcastTools.Application;
using RacingBroadcastTools.Application.DriverOverrides;
using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Application.State.ComputedStates;
using RacingBroadcastTools.Desktop.Components;
using RacingBroadcastTools.Infrastructure;
using RacingBroadcastTools.Infrastructure.Persistence;
using RacingBroadcastTools.Telemetry;

namespace RacingBroadcastTools.Desktop.Hosting;

public static class DesktopWebHost
{
    public static WebApplication Build(string[] args)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            Args = args,
            ContentRootPath = AppContext.BaseDirectory,
        });

        builder.WebHost.UseStaticWebAssets();
        builder.WebHost.UseUrls(DesktopEndpoints.BaseUrl);

        builder.Logging.AddFilter("Microsoft.AspNetCore", LogLevel.Warning);
        builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning);

        builder.Services.AddRazorComponents()
                        .AddInteractiveServerComponents();

        builder.Services.AddApplication();
        builder.Services.AddInfrastructure(builder.Configuration);
        builder.Services.AddTelemetry();
        builder.Services.AddDesktop();

        DataAccess.InitializeAndMigrateDatabase().GetAwaiter().GetResult();

        var app = builder.Build();

        StartTelemetry(app.Services);

        app.UseAntiforgery();
        app.MapStaticAssets();
        app.MapRazorComponents<App>()
           .AddInteractiveServerRenderMode();

        return app;
    }

    private static void StartTelemetry(IServiceProvider rootServices)
    {
        using var scope = rootServices.CreateScope();
        var services = scope.ServiceProvider;

        services.GetRequiredService<MotionState>();
        services.GetRequiredService<ParticipantsState>();
        services.GetRequiredService<SessionState>();
        services.GetRequiredService<CarTelemetryState>();
        services.GetRequiredService<LapState>();
        services.GetRequiredService<PersonalBestLapState>();
        services.GetRequiredService<LatestLapTimeState>();
        services.GetRequiredService<SessionHistoryState>();
        services.GetRequiredService<CarDamageState>();
        services.GetRequiredService<CarStatusState>();
        services.GetRequiredService<LobbyInfoState>();
        services.GetRequiredService<IDriverOverrideService>();

        services.StartTelemetry();
    }
}
