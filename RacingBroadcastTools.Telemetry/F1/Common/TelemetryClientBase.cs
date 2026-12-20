using Microsoft.Extensions.Logging;
using RacingBroadcastTools.Application.Common.Logging;
using RacingBroadcastTools.Domain.Enums;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Timers;
using Timer = System.Timers.Timer;

namespace RacingBroadcastTools.Telemetry.F1.Common
{
    public abstract class TelemetryClientBase<THeader, TPacketId> : ITelemetryClient
        where THeader : struct
        where TPacketId : Enum
    {
        private static readonly TimeSpan StreamTimeout = TimeSpan.FromSeconds(5);
        private static readonly TimeSpan RepeatedLogInterval = TimeSpan.FromSeconds(30);

        private readonly UdpClient _client;
        private IPEndPoint _peerEndPoint;
        private readonly Timer _timeoutTimer;
        private readonly int _port;
        private readonly ILogger _logger;
        private readonly LogThrottle _logThrottle = new(RepeatedLogInterval);
        private readonly ConcurrentDictionary<Type, byte> _reportedShortPackets = new();

        private long _lastPacketTicks;
        private int _receiving;
        private volatile bool IsRunning;

        public bool Connected => Volatile.Read(ref _receiving) == 1;

        protected PacketFormat PacketFormat { get; }

        public event Action<bool>? OnConnectedStatusChange;

        protected TelemetryClientBase(int port, PacketFormat packetFormat, ILogger logger)
        {
            _port = port;
            PacketFormat = packetFormat;
            _logger = logger;

            _client = new UdpClient(port);
            _peerEndPoint = new IPEndPoint(IPAddress.Any, port);

            _timeoutTimer = new Timer(1000) { AutoReset = true };
            _timeoutTimer.Elapsed += TimeoutEvent;
        }

        private void TimeoutEvent(object? sender, ElapsedEventArgs e)
        {
            if (Volatile.Read(ref _receiving) == 0
                || Environment.TickCount64 - Interlocked.Read(ref _lastPacketTicks) < StreamTimeout.TotalMilliseconds)
                return;

            if (Interlocked.Exchange(ref _receiving, 0) == 1)
            {
                _logger.LogInformation("No {PacketFormat} telemetry received for {Seconds} seconds", PacketFormat, StreamTimeout.TotalSeconds);
                OnConnectedStatusChange?.Invoke(false);
            }
        }

        private void MarkPacketReceived()
        {
            Interlocked.Exchange(ref _lastPacketTicks, Environment.TickCount64);

            if (Interlocked.Exchange(ref _receiving, 1) == 0)
            {
                _logger.LogInformation("Receiving {PacketFormat} telemetry from {Endpoint}", PacketFormat, _peerEndPoint);
                OnConnectedStatusChange?.Invoke(true);
            }
        }

        private void ReceiveCallback(IAsyncResult result)
        {
            try
            {
                var data = _client.EndReceive(result, ref _peerEndPoint);
                ProcessPacket(data);
            }
            catch (ObjectDisposedException) when (!IsRunning)
            {
            }
            catch (Exception ex)
            {
                if (_logThrottle.TryEnter("receive", out var suppressedCount))
                    _logger.LogError(ex, "Failed to receive {PacketFormat} telemetry ({SuppressedCount} similar suppressed)", PacketFormat, suppressedCount);
            }
            finally
            {
                if (IsRunning)
                {
                    try
                    {
                        _client.BeginReceive(ReceiveCallback, null);
                    }
                    catch (ObjectDisposedException)
                    {
                        // Socket closed, ignore
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Stopped receiving {PacketFormat} telemetry", PacketFormat);
                    }
                }
            }
        }

        private void ProcessPacket(byte[] data)
        {
            if (data.Length < StructSize<THeader>.Bytes)
            {
                if (_logThrottle.TryEnter("header", out var suppressedCount))
                    _logger.LogWarning("Ignored a {Length}-byte datagram, too short for a {PacketFormat} packet header ({SuppressedCount} similar suppressed)", data.Length, PacketFormat, suppressedCount);
                return;
            }

            var header = ByteArrayToStruct<THeader>(data);

            if (OnHeaderRecieved(header))
            {
                this.Stop();
                return;
            }

            if (!ShouldProcessPacket(header, out var packetId))
                return;

            MarkPacketReceived();

            try
            {
                ParseAndDispatchPacket(data, packetId);
            }
            catch (Exception ex)
            {
                if (_logThrottle.TryEnter(packetId.ToString(), out var suppressedCount))
                    _logger.LogError(ex, "Failed to process {PacketType} packet ({SuppressedCount} similar suppressed)", packetId, suppressedCount);
            }
        }

        protected T ByteArrayToStruct<T>(byte[] data) where T : struct
        {
            var size = StructSize<T>.Bytes;

            if (data.Length < size)
            {
                if (_reportedShortPackets.TryAdd(typeof(T), 0))
                    _logger.LogWarning("{Packet} was {Length} bytes, expected {Size}; the missing bytes are read as zeros. This is reported once per packet type", typeof(T).Name, data.Length, size);

                var padded = new byte[size];
                data.CopyTo(padded, 0);
                data = padded;
            }

            var handle = GCHandle.Alloc(data, GCHandleType.Pinned);
            try
            {
                return Marshal.PtrToStructure<T>(handle.AddrOfPinnedObject())!;
            }
            finally
            {
                handle.Free();
            }
        }

        public virtual void Start()
        {
            IsRunning = true;
            _client.BeginReceive(ReceiveCallback, null);
            _timeoutTimer.Start();

            _logger.LogInformation("Listening for {PacketFormat} telemetry on UDP port {Port}", PacketFormat, _port);
        }

        public virtual void Stop()
        {
            IsRunning = false;
            _timeoutTimer.Stop();
            _client.Close();
            Interlocked.Exchange(ref _receiving, 0);
        }

        /// <summary>
        /// Extract the packet ID from the header.
        /// </summary>
        protected abstract bool ShouldProcessPacket(THeader header, out TPacketId packetId);

        /// <summary>
        /// Actual game-specific dispatch logic (based on header & packet type)
        /// </summary>
        protected abstract void ParseAndDispatchPacket(byte[] data, TPacketId packetId);
        protected abstract bool OnHeaderRecieved(THeader header);

        private static class StructSize<T> where T : struct
        {
            public static readonly int Bytes = Marshal.SizeOf<T>();
        }
    }
}
