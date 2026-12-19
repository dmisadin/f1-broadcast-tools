using Microsoft.Extensions.DependencyInjection;

namespace RacingBroadcastTools.Application.SessionResults;

public static class SessionResultServiceExtensions
{
    public static IServiceCollection AddSessionResults(this IServiceCollection services)
    {
        services.AddSingleton<ISessionResultFactory, SessionResultFactory>();
        services.AddSingleton<ISessionResultExportService, SessionResultExportService>();

        return services;
    }
}
