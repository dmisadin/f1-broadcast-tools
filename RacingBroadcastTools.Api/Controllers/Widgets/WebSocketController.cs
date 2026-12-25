using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using RacingBroadcastTools.Api.WebSockets;
using RacingBroadcastTools.Application.Widgets;
using RacingBroadcastTools.Application.Widgets.SessionEvents;
using System.Net.WebSockets;

namespace RacingBroadcastTools.Api.Controllers.Widgets;

[ApiController]
[Route("ws")]
public class WebSocketController : ControllerBase
{
    private readonly WebSocketConnectionManager webSocketConnectionManager;
    private readonly ILogger<WebSocketController> logger;

    public WebSocketController(WebSocketConnectionManager webSocketConnectionManager,
                               ILogger<WebSocketController> logger)
    {
        this.webSocketConnectionManager = webSocketConnectionManager;
        this.logger = logger;
    }

    [HttpGet("{key}")]
    public async Task Connect(string key, [FromServices] IEnumerable<IWidget<object>> widgets, [FromQuery] bool demo = false)
    {
        if (!widgets.Any(w => w.Key == key))
        {
            HttpContext.Response.StatusCode = 404;
            return;
        }

        await HandleConnection(WidgetConnectionKey.For(key, demo));
    }

    [HttpGet(OverlayLayoutBroadcastService.Key)]
    public async Task ConnectOverlayLayout([FromServices] OverlayLayoutBroadcastService layoutBroadcast) =>
        await HandleConnection(OverlayLayoutBroadcastService.Key, onConnected: layoutBroadcast.SendSnapshot);

    [HttpGet(SessionEventService.WidgetKey)]
    public async Task ConnectSessionEvents() => await HandleConnection(SessionEventService.WidgetKey, bufferSize: 100);

    private async Task HandleConnection(string widgetType, int bufferSize = 1, Action<WebSocketConnection>? onConnected = null)
    {
        if (!HttpContext.WebSockets.IsWebSocketRequest)
        {
            HttpContext.Response.StatusCode = 400;
            return;
        }

        using var socket = await HttpContext.WebSockets.AcceptWebSocketAsync();
        using var sendCancellation = CancellationTokenSource.CreateLinkedTokenSource(HttpContext.RequestAborted);
        var connection = new WebSocketConnection(socket, bufferSize);

        webSocketConnectionManager.AddConnection(widgetType, connection);
        var sending = connection.RunSendLoopAsync(sendCancellation.Token);
        onConnected?.Invoke(connection);
        logger.LogInformation("Widget {Widget} connected", widgetType);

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
        catch (WebSocketException) { }
        catch (OperationCanceledException) { }
        finally
        {
            webSocketConnectionManager.RemoveConnection(widgetType, connection);
            connection.Complete();
            sendCancellation.Cancel();
            try
            {
                await sending;
            }
            catch (OperationCanceledException) { }
            catch (WebSocketException) { }
            try
            {
                await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", CancellationToken.None);
            }
            catch { }
            logger.LogInformation("Widget {Widget} disconnected", widgetType);
        }
    }
}
