using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RacingBroadcastTools.Api;
using RacingBroadcastTools.Application;
using RacingBroadcastTools.Application.DriverOverrides;
using RacingBroadcastTools.Application.State;
using RacingBroadcastTools.Application.State.ComputedStates;
using RacingBroadcastTools.Infrastructure;
using RacingBroadcastTools.Infrastructure.Persistence;
using RacingBroadcastTools.Telemetry;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddFilter("Microsoft.AspNetCore", LogLevel.Warning);
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddTelemetry();
builder.Services.AddApi();

await DataAccess.InitializeAndMigrateDatabase();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var motionState = services.GetRequiredService<MotionState>();
    var participantsState = services.GetRequiredService<ParticipantsState>();
    var sessionState = services.GetRequiredService<SessionState>();
    var carTelemetryState = services.GetRequiredService<CarTelemetryState>();
    var lapState = services.GetRequiredService<LapState>();
    var sessionFastestLapsState = services.GetRequiredService<PersonalBestLapState>();
    var latestLapTimeState = services.GetRequiredService<LatestLapTimeState>();
    var sessionHistoryState = services.GetRequiredService<SessionHistoryState>();
    var carDamageState = services.GetRequiredService<CarDamageState>();
    var carStatusState = services.GetRequiredService<CarStatusState>();
    var lobbyInfoState = services.GetRequiredService<LobbyInfoState>();
    var driverOverrideState = services.GetRequiredService<IDriverOverrideService>();

    services.StartTelemetry();
}

app.UseApi();

await app.RunAsync();
