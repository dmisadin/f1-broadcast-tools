using F1GameDataParser.Services;
using F1GameDataParser.Widgets;
using Microsoft.AspNetCore.Mvc;
using System.Net.WebSockets;

namespace F1GameDataParser.Controllers;

[ApiController]
[Route("ws")]
public class WebSocketController : ControllerBase
{
    private readonly WebSocketConnectionManager webSocketConnectionManager;

    public WebSocketController(WebSocketConnectionManager webSocketConnectionManager)
    {
        this.webSocketConnectionManager = webSocketConnectionManager;
    }

    [HttpGet("{key}")]
    public async Task Connect(string key, [FromServices] IEnumerable<IWidget<object>> widgets)
    {
        if (!widgets.Any(w => w.Key == key))
        {
            HttpContext.Response.StatusCode = 404;
            return;
        }

        await HandleConnection(key);
    }

    [HttpGet("minimap")]
    public async Task ConnectMinimap() => await HandleConnection("minimap");

    [HttpGet("stopwatch-spectated")]
    public async Task ConnectStopwatchSpectated() => await HandleConnection("stopwatch-spectated");

    [HttpGet("stopwatch-list")]
    public async Task ConnectStopwatchList() => await HandleConnection("stopwatch-list");

    [HttpGet("halo-telemetry")]
    public async Task ConnectHaloTelemetry() => await HandleConnection("halo-telemetry");

    [HttpGet("speed-difference")]
    public async Task ConnectSpeedDifference() => await HandleConnection("speed-difference");

    [HttpGet(SessionEventService.SocketKey)]
    public async Task ConnectSessionEvents() => await HandleConnection(SessionEventService.SocketKey);

    private async Task HandleConnection(string widgetType)
    {
        if (!HttpContext.WebSockets.IsWebSocketRequest)
        {
            HttpContext.Response.StatusCode = 400;
            return;
        }

        var socket = await HttpContext.WebSockets.AcceptWebSocketAsync();
        webSocketConnectionManager.AddSocket(widgetType, socket);
        Console.WriteLine($"[WebSocket] {widgetType} connected");

        var buffer = new byte[512];
        try
        {
            while (socket.State == WebSocketState.Open && !HttpContext.RequestAborted.IsCancellationRequested)
            {
                var result = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), HttpContext.RequestAborted);
                if (result.MessageType == WebSocketMessageType.Close)
                    break;
            }
        }
        finally
        {
            webSocketConnectionManager.RemoveSocket(widgetType, socket);
            try
            {
                await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", CancellationToken.None);
            }
            catch { }
            Console.WriteLine($"[WebSocket] {widgetType} disconnected");
        }
    }
}
