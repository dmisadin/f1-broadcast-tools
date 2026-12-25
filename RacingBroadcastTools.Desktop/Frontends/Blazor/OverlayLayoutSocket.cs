using System.Net.WebSockets;
using System.Text.Json;
using System.Threading.Channels;
using RacingBroadcastTools.Application.Overlays.Layout;

namespace RacingBroadcastTools.Desktop.Frontends.Blazor;

public static class OverlayLayoutSocket
{
    public const string Path = "/ws/overlay-layout";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static WebApplication MapOverlayLayoutSocket(this WebApplication app)
    {
        app.UseWebSockets();
        app.Map(Path, HandleAsync);

        return app;
    }

    private static async Task HandleAsync(HttpContext context, IOverlayLayout layout, IHostApplicationLifetime lifetime)
    {
        if (!context.WebSockets.IsWebSocketRequest)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }

        using var socket = await context.WebSockets.AcceptWebSocketAsync();
        using var closed = CancellationTokenSource.CreateLinkedTokenSource(context.RequestAborted, lifetime.ApplicationStopping);
        var changes = Channel.CreateBounded<bool>(new BoundedChannelOptions(1)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true,
        });

        void OnChanged() => changes.Writer.TryWrite(true);

        layout.Changed += OnChanged;
        var receiving = ReceiveUntilClosedAsync(socket, closed);
        try
        {
            changes.Writer.TryWrite(true);
            while (await changes.Reader.WaitToReadAsync(closed.Token))
            {
                changes.Reader.TryRead(out _);
                var payload = JsonSerializer.SerializeToUtf8Bytes(OverlayLayoutDto.From(layout), JsonOptions);
                await socket.SendAsync(payload, WebSocketMessageType.Text, endOfMessage: true, closed.Token);
            }
        }
        catch (OperationCanceledException) { }
        catch (WebSocketException) { }
        finally
        {
            layout.Changed -= OnChanged;
            await closed.CancelAsync();
            await receiving;
        }

        await CloseAsync(socket);
    }

    private static async Task ReceiveUntilClosedAsync(WebSocket socket, CancellationTokenSource closed)
    {
        var buffer = new byte[256];
        try
        {
            while (!closed.IsCancellationRequested)
            {
                var result = await socket.ReceiveAsync(buffer, closed.Token);
                if (result.MessageType == WebSocketMessageType.Close)
                    break;
            }
        }
        catch (OperationCanceledException) { }
        catch (WebSocketException) { }
        finally
        {
            await closed.CancelAsync();
        }
    }

    private static async Task CloseAsync(WebSocket socket)
    {
        if (socket.State != WebSocketState.CloseReceived)
            return;

        try
        {
            await socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, null, CancellationToken.None);
        }
        catch (WebSocketException) { }
    }
}
