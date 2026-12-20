using System.Collections.Concurrent;

namespace RacingBroadcastTools.Api.WebSockets;

public class WebSocketConnectionManager
{
    private readonly ConcurrentDictionary<string, ConcurrentDictionary<WebSocketConnection, byte>> widgetConnections = new();

    public void AddConnection(string widget, WebSocketConnection connection)
    {
        widgetConnections.GetOrAdd(widget, _ => new()).TryAdd(connection, 0);
    }

    public void RemoveConnection(string widget, WebSocketConnection connection)
    {
        if (widgetConnections.TryGetValue(widget, out var connections))
            connections.TryRemove(connection, out _);
    }

    public IReadOnlyList<WebSocketConnection> GetConnections(string widget)
    {
        return widgetConnections.TryGetValue(widget, out var connections)
            ? connections.Keys.ToList()
            : [];
    }

    public IEnumerable<string> ActiveWidgets()
    {
        return widgetConnections
            .Where(kv => kv.Value.Keys.Any(connection => connection.IsOpen))
            .Select(kv => kv.Key);
    }
}
