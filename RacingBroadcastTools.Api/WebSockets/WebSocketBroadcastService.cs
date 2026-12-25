using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RacingBroadcastTools.Application.Common.Logging;
using RacingBroadcastTools.Application.Widgets;
using RacingBroadcastTools.Application.Widgets.Demo;
using System.Text.Json;

namespace RacingBroadcastTools.Api.WebSockets;

public class WebSocketBroadcastService : BackgroundService, IWidgetEventBroadcaster
{
    private readonly WebSocketConnectionManager _connections;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<WebSocketBroadcastService> _logger;
    private readonly IReadOnlyDictionary<string, IDemoDataProvider<object>> _demoData;
    private readonly IDemoDataOptions _demoOptions;
    private readonly LogThrottle _logThrottle = new(TimeSpan.FromSeconds(30));

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public WebSocketBroadcastService(
        WebSocketConnectionManager connections,
        IServiceScopeFactory scopeFactory,
        IEnumerable<IDemoDataProvider<object>> demoData,
        IDemoDataOptions demoOptions,
        ILogger<WebSocketBroadcastService> logger)
    {
        _connections = connections;
        _scopeFactory = scopeFactory;
        _demoData = demoData.ToDictionary(provider => provider.Key);
        _demoOptions = demoOptions;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                BroadcastActiveWidgets();
            }
            catch (Exception ex)
            {
                if (_logThrottle.TryEnter("broadcast", out var suppressedCount))
                    _logger.LogError(ex, "Failed to broadcast widget states ({SuppressedCount} similar suppressed)", suppressedCount);
            }

            await Task.Delay(100, stoppingToken);
        }
    }

    private void BroadcastActiveWidgets()
    {
        var activeWidgets = _connections.ActiveWidgets().ToList();

        if (activeWidgets.Count == 0)
            return;

        using var scope = _scopeFactory.CreateScope();
        var widgets = scope.ServiceProvider.GetServices<IWidget<object>>().ToDictionary(w => w.Key);

        foreach (var connectionKey in activeWidgets)
        {
            var (widget, forceDemo) = WidgetConnectionKey.Parse(connectionKey);
            if (!widgets.TryGetValue(widget, out var registeredWidget))
                continue;

            try
            {
                var data = forceDemo ? null : registeredWidget.GetViewModel();

                if (data is null && (forceDemo || _demoOptions.IsEnabled) && _demoData.TryGetValue(widget, out var demo))
                    data = demo.Create();

                if (data is null)
                    continue;

                var payload = JsonSerializer.SerializeToUtf8Bytes(data, _jsonOptions);

                foreach (var connection in _connections.GetConnections(connectionKey))
                    connection.SendState(payload);
            }
            catch (Exception ex)
            {
                if (_logThrottle.TryEnter(widget, out var suppressedCount))
                    _logger.LogError(ex, "Failed to build state for widget {Widget} ({SuppressedCount} similar suppressed)", widget, suppressedCount);
            }
        }
    }

    public void BroadcastEvent(string widget, object data)
    {
        var connections = _connections.GetConnections(widget);
        if (connections.Count == 0)
            return;

        var payload = JsonSerializer.SerializeToUtf8Bytes(data, _jsonOptions);

        foreach (var connection in connections)
            connection.SendEvent(payload);
    }
}
