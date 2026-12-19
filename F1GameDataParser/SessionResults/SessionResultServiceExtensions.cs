using Microsoft.Extensions.DependencyInjection;

namespace F1GameDataParser.SessionResults;

public static class SessionResultServiceExtensions
{
    public static IServiceCollection AddSessionResults(this IServiceCollection services)
    {
        services.AddSingleton<SessionResultFactory>();
        services.AddSingleton<SessionResultExportService>();

        return services;
    }
}
