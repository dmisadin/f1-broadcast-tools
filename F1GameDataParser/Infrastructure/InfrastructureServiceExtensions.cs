using F1GameDataParser.Infrastructure.Export;
using F1GameDataParser.Infrastructure.Export.Csv;
using F1GameDataParser.Infrastructure.Export.Json;
using F1GameDataParser.SessionResults;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace F1GameDataParser.Infrastructure;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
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
}
