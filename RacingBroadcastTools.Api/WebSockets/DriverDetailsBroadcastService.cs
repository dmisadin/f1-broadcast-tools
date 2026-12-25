using Microsoft.Extensions.Logging;
using RacingBroadcastTools.Application.Drivers;
using RacingBroadcastTools.Application.Drivers.Models;
using RacingBroadcastTools.Application.Widgets.Demo;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace RacingBroadcastTools.Api.WebSockets;

public class DriverDetailsBroadcastService : IDriverDetailsBroadcaster
{
    private readonly List<WebSocket> _clients = new();

    private readonly IDriverDetailService driverDetailService;
    private readonly IDemoDataProvider<IReadOnlyList<DriverBasicDetails>> demoDrivers;
    private readonly IDemoDataOptions demoOptions;
    private readonly ILogger<DriverDetailsBroadcastService> logger;

    public DriverDetailsBroadcastService(
        IDriverDetailService driverDetailService,
        IDemoDataProvider<IReadOnlyList<DriverBasicDetails>> demoDrivers,
        IDemoDataOptions demoOptions,
        ILogger<DriverDetailsBroadcastService> logger)
    {
        this.driverDetailService = driverDetailService;
        this.demoDrivers = demoDrivers;
        this.demoOptions = demoOptions;
        this.logger = logger;

        demoOptions.Changed += () => _ = UpdateDrivers();
    }

    public IReadOnlyList<DriverBasicDetails> GetDrivers()
    {
        var live = driverDetailService.GetDriverBasicDetails().ToList();
        return live.Count > 0 || !demoOptions.IsEnabled ? live : demoDrivers.Create();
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
            var drivers = GetDrivers();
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
