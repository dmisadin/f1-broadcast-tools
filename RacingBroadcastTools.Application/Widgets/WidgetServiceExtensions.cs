using Microsoft.Extensions.DependencyInjection;

namespace RacingBroadcastTools.Application.Widgets;

public static class WidgetServiceExtensions
{
    public static IServiceCollection AddWidgets(this IServiceCollection services)
    {
        var widgetTypes = typeof(IWidget<>).Assembly
            .GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } && type.IsAssignableTo(typeof(IWidget<object>)));

        foreach (var widgetType in widgetTypes)
            services.AddTransient(typeof(IWidget<object>), widgetType);

        services.AddSingleton(typeof(IWidgetSettings<>), typeof(WidgetSettings<>));

        return services;
    }
}
