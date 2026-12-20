using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RacingBroadcastTools.Domain.Enums;
using RacingBroadcastTools.Telemetry.F1.Common;

namespace RacingBroadcastTools.Telemetry.GameSwitch
{
    public class GameManager : IGameManager
    {
        private readonly IServiceProvider serviceProvider;
        private readonly IServiceProviderIsKeyedService keyedServices;
        private readonly ILogger<GameManager> logger;
        private readonly HashSet<PacketFormat> reportedUnsupportedFormats = new();
        private ITelemetryClient? activeClient;
        private PacketFormat? activeFormat;

        public GameManager(IServiceProvider serviceProvider,
                           IServiceProviderIsKeyedService keyedServices,
                           ILogger<GameManager> logger)
        {
            this.serviceProvider = serviceProvider;
            this.keyedServices = keyedServices;
            this.logger = logger;
        }

        public bool SwitchGame(PacketFormat format)
        {
            if (activeFormat.HasValue && activeFormat.Value == format)
                return false;

            if (!keyedServices.IsKeyedService(typeof(ITelemetryClient), format))
            {
                if (reportedUnsupportedFormats.Add(format))
                    logger.LogWarning("Received telemetry in unsupported packet format {PacketFormat}, staying on {ActiveFormat}", format, activeFormat);

                return false;
            }

            if (activeFormat.HasValue)
                logger.LogInformation("Detected {PacketFormat} telemetry, switching from {PreviousFormat}", format, activeFormat);

            Stop();

            try
            {
                activeClient = serviceProvider.GetRequiredKeyedService<ITelemetryClient>(format);
                activeClient.Start();
                activeFormat = format;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to start {PacketFormat} telemetry", format);
            }

            return true;
        }

        public void Stop()
        {
            if (activeClient == null)
                return;

            try
            {
                activeClient.Stop();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to stop {PacketFormat} telemetry", activeFormat);
            }

            activeClient = null;
            activeFormat = null;
        }
    }
}
