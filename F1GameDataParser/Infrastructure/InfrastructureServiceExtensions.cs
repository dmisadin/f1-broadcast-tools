using F1GameDataParser.Infrastructure.Export;
using F1GameDataParser.Infrastructure.Export.Csv;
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
                        options.Formats.Add(ExportFormat.Csv);
                });

        services.AddSingleton<ISessionResultFormatter, CsvSessionResultFormatter>();
        services.AddSingleton<ISessionResultExporter, FileSessionResultExporter>();

        return services;
    }
}
