using Microsoft.Extensions.Hosting;
using RacingBroadcastTools.Application.Overlays.Layout;
using System.Text.Json;

namespace RacingBroadcastTools.Api.WebSockets;

public sealed class OverlayLayoutBroadcastService : IHostedService
{
    public const string Key = "overlay-layout";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly IOverlayLayout layout;
    private readonly WebSocketConnectionManager connections;
    private readonly Lock sync = new();

    public OverlayLayoutBroadcastService(IOverlayLayout layout, WebSocketConnectionManager connections)
    {
        this.layout = layout;
        this.connections = connections;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        layout.Changed += Broadcast;
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        layout.Changed -= Broadcast;
        return Task.CompletedTask;
    }

    public void SendSnapshot(WebSocketConnection connection)
    {
        lock (sync)
            connection.SendState(Serialize());
    }

    private void Broadcast()
    {
        lock (sync)
        {
            var targets = connections.GetConnections(Key);
            if (targets.Count == 0)
                return;

            var payload = Serialize();
            foreach (var connection in targets)
                connection.SendState(payload);
        }
    }

    private byte[] Serialize() => JsonSerializer.SerializeToUtf8Bytes(OverlayLayoutDto.From(layout), JsonOptions);
}
