using Microsoft.Extensions.Logging;
using RacingBroadcastTools.Application.Drivers;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace RacingBroadcastTools.Api.WebSockets;

public class DriverDetailsBroadcastService : IDriverDetailsBroadcaster
{
    private readonly List<WebSocket> _clients = new();

    private readonly IDriverDetailService driverDetailService;
    private readonly ILogger<DriverDetailsBroadcastService> logger;

    public DriverDetailsBroadcastService(
        IDriverDetailService driverDetailService,
        ILogger<DriverDetailsBroadcastService> logger)
    {
        this.driverDetailService = driverDetailService;
        this.logger = logger;
    }

    public void AddClient(WebSocket socket)
    {
        lock (_clients)
        {
            _clients.Add(socket);
        }
    }

    public void RemoveClient(WebSocket socket)
    {
        lock (_clients)
        {
            _clients.Remove(socket);
        }
    }

    public async Task UpdateDrivers()
    {
        byte[] buffer;

        try
        {
            var drivers = this.driverDetailService.GetDriverBasicDetails();
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            var json = JsonSerializer.Serialize(drivers, options);
            buffer = Encoding.UTF8.GetBytes(json);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to read driver details for broadcasting");
            return;
        }

        var segment = new ArraySegment<byte>(buffer);

        List<WebSocket> snapshot;
        lock (_clients) snapshot = _clients.ToList();

        foreach (var socket in snapshot)
        {
            if (socket.State == WebSocketState.Open)
            {
                try
                {
                    await socket.SendAsync(segment, WebSocketMessageType.Text, true, CancellationToken.None);
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Failed to send driver details to a client, removing it");
                    RemoveClient(socket);
                }
            }
            else
            {
                RemoveClient(socket);
            }
        }
    }
}
