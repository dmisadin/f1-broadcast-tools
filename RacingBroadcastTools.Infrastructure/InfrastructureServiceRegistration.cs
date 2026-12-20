using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RacingBroadcastTools.Application.Overlays.Persistence;
using RacingBroadcastTools.Application.Players.Persistence;
using RacingBroadcastTools.Application.SessionResults;
using RacingBroadcastTools.Infrastructure.Export;
using RacingBroadcastTools.Infrastructure.Export.Csv;
using RacingBroadcastTools.Infrastructure.Export.Json;
using RacingBroadcastTools.Infrastructure.Persistence;
using RacingBroadcastTools.Infrastructure.Persistence.Overlays;
using RacingBroadcastTools.Infrastructure.Persistence.Players;

namespace RacingBroadcastTools.Infrastructure;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options => options.UseSqlite($"Data Source={AppDbContext.DatabasePath}"));
        services.AddQueriesAndCommands();

        services.AddOptions<SessionResultExportOptions>()
                .Bind(configuration.GetSection(SessionResultExportOptions.SectionName))
                .PostConfigure(options =>
                {
                    if (options.Formats.Count == 0)
                        options.Formats.AddRange([ExportFormat.Csv, ExportFormat.Json]);
                });

        services.AddSingleton<ISessionResultFormatter, CsvSessionResultFormatter>();
        services.AddSingleton<ISessionResultFormatter, JsonSessionResultFormatter>();
        services.AddSingleton<ISessionResultExporter, FileSessionResultExporter>();

        return services;
    }

    private static IServiceCollection AddQueriesAndCommands(this IServiceCollection services)
    {
        services.AddScoped<IPlayerQueries, PlayerQueries>();
        services.AddScoped<IPlayerCommands, PlayerCommands>();
        services.AddScoped<IOverlayQueries, OverlayQueries>();
        services.AddScoped<IOverlayCommands, OverlayCommands>();
        services.AddScoped<IWidgetQueries, WidgetQueries>();
        services.AddScoped<IWidgetCommands, WidgetCommands>();

        return services;
    }
}
