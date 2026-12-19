using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RacingBroadcastTools.Application.Widgets;
using System.Text.Json;

namespace RacingBroadcastTools.Api.WebSockets;

public class WebSocketBroadcastService : BackgroundService, IWidgetEventBroadcaster
{
    private readonly WebSocketConnectionManager _connections;
    private readonly IServiceScopeFactory _scopeFactory;

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public WebSocketBroadcastService(WebSocketConnectionManager connections,
                                       IServiceScopeFactory scopeFactory)
    {
        _connections = connections;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var activeWidgets = _connections.ActiveWidgets().ToList();

            if (activeWidgets.Count > 0)
            {
                using var scope = _scopeFactory.CreateScope();
                var widgets = scope.ServiceProvider.GetServices<IWidget<object>>().ToDictionary(w => w.Key);

                foreach (var widget in activeWidgets)
                {
                    object? data = widgets.TryGetValue(widget, out var registeredWidget)
                        ? registeredWidget.GetViewModel()
                        : null;

                    if (data is null)
                        continue;

                    var payload = JsonSerializer.SerializeToUtf8Bytes(data, _jsonOptions);

                    foreach (var connection in _connections.GetConnections(widget))
                        connection.SendState(payload);
                }
            }

            await Task.Delay(100, stoppingToken);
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
