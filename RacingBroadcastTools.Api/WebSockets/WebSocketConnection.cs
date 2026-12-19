using System.Net.WebSockets;
using System.Threading.Channels;

namespace RacingBroadcastTools.Api.WebSockets;

public sealed class WebSocketConnection
{
    private readonly WebSocket socket;
    private readonly Channel<byte[]> outgoing;
    private byte[]? lastState;

    public WebSocketConnection(WebSocket socket, int bufferSize)
    {
        this.socket = socket;
        outgoing = Channel.CreateBounded<byte[]>(new BoundedChannelOptions(bufferSize)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true
        });
    }

    public bool IsOpen => socket.State == WebSocketState.Open;

    public void SendState(byte[] payload)
    {
        if (lastState is not null && lastState.AsSpan().SequenceEqual(payload))
            return;

        lastState = payload;
        outgoing.Writer.TryWrite(payload);
    }

    public void SendEvent(byte[] payload)
    {
        outgoing.Writer.TryWrite(payload);
    }

    public async Task RunSendLoopAsync(CancellationToken cancellationToken)
    {
        await foreach (var payload in outgoing.Reader.ReadAllAsync(cancellationToken))
            await socket.SendAsync(payload, WebSocketMessageType.Text, true, cancellationToken);
    }

    public void Complete()
    {
        outgoing.Writer.TryComplete();
    }
}
