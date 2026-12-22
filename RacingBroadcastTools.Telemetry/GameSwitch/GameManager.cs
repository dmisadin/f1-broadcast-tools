using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RacingBroadcastTools.Domain.Enums;
using RacingBroadcastTools.Telemetry.F1.Common;
using System.Net.Sockets;

namespace RacingBroadcastTools.Telemetry.GameSwitch
{
    public class GameManager : IGameManager
    {
        private readonly IServiceProvider serviceProvider;
        private readonly IServiceProviderIsKeyedService keyedServices;
        private readonly ILogger<GameManager> logger;
        private readonly HashSet<PacketFormat> reportedUnsupportedFormats = new();
        private readonly Lock sync = new();
        private ITelemetryClient? activeClient;
        private Action<bool>? activeClientHandler;
        private PacketFormat? activeFormat;
        private volatile TelemetryStatus status = TelemetryStatus.Stopped;

        public event Action? StatusChanged;

        public TelemetryStatus Status => status;

        public GameManager(IServiceProvider serviceProvider,
                           IServiceProviderIsKeyedService keyedServices,
                           ILogger<GameManager> logger)
        {
            this.serviceProvider = serviceProvider;
            this.keyedServices = keyedServices;
            this.logger = logger;
        }

        public bool SwitchGame(PacketFormat format) => Update(() => SwitchGameLocked(format));

        public bool Retry() => Update(() =>
        {
            if (status.State is not (TelemetryListenerState.PortInUse or TelemetryListenerState.Failed)
                || status.Format is not { } format)
                return false;

            StopLocked();
            SwitchGameLocked(format);
            return status.State == TelemetryListenerState.Listening;
        });

        public void Stop() => Update(() =>
        {
            StopLocked();
            status = TelemetryStatus.Stopped;
            return true;
        });

        private bool SwitchGameLocked(PacketFormat format)
        {
            if (activeFormat == format)
                return false;

            if (!keyedServices.IsKeyedService(typeof(ITelemetryClient), format))
            {
                if (reportedUnsupportedFormats.Add(format))
                    logger.LogWarning("Received telemetry in unsupported packet format {PacketFormat}, staying on {ActiveFormat}", format, activeFormat);

                return false;
            }

            if (activeFormat.HasValue)
                logger.LogInformation("Detected {PacketFormat} telemetry, switching from {PreviousFormat}", format, activeFormat);

            StopLocked();

            try
            {
                var client = serviceProvider.GetRequiredKeyedService<ITelemetryClient>(format);
                Action<bool> handler = connected => OnClientConnectionChanged(client, connected);
                client.OnConnectedStatusChange += handler;
                activeClient = client;
                activeClientHandler = handler;

                client.Start();
                activeFormat = format;
                status = new TelemetryStatus(TelemetryListenerState.Listening, format, TelemetryPorts.Default);
            }
            catch (Exception ex) when (IsPortInUse(ex))
            {
                logger.LogError("UDP port {Port} is already in use by another application, {PacketFormat} telemetry is not running", TelemetryPorts.Default, format);
                status = new TelemetryStatus(TelemetryListenerState.PortInUse, format, TelemetryPorts.Default);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to start {PacketFormat} telemetry", format);
                status = new TelemetryStatus(TelemetryListenerState.Failed, format, TelemetryPorts.Default, ex.Message);
            }

            return true;
        }

        private void StopLocked()
        {
            if (activeClient == null)
                return;

            if (activeClientHandler != null)
                activeClient.OnConnectedStatusChange -= activeClientHandler;

            try
            {
                activeClient.Stop();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to stop {PacketFormat} telemetry", activeFormat);
            }

            activeClient = null;
            activeClientHandler = null;
            activeFormat = null;
        }

        private void OnClientConnectionChanged(ITelemetryClient client, bool connected) => Update(() =>
        {
            if (!ReferenceEquals(client, activeClient))
                return false;

            status = status with { State = connected ? TelemetryListenerState.Receiving : TelemetryListenerState.Listening };
            return true;
        });

        private bool Update(Func<bool> change)
        {
            bool result;
            bool changed;

            lock (sync)
            {
                var before = status;
                result = change();
                changed = !before.Equals(status);
            }

            if (changed)
                StatusChanged?.Invoke();

            return result;
        }

        private static bool IsPortInUse(Exception exception)
        {
            for (var current = exception; current != null; current = current.InnerException)
            {
                if (current is SocketException { SocketErrorCode: SocketError.AddressAlreadyInUse })
                    return true;
            }

            return false;
        }
    }
}
