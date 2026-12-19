using Microsoft.Extensions.DependencyInjection;
using RacingBroadcastTools.Domain.Enums;
using RacingBroadcastTools.Telemetry.F1.Common;

namespace RacingBroadcastTools.Telemetry.GameSwitch
{
    public class GameManager : IGameManager
    {
        private readonly IServiceProvider serviceProvider;
        private ITelemetryClient? activeClient;
        private PacketFormat? activeFormat;

        public GameManager(IServiceProvider serviceProvider)
        {
            this.serviceProvider = serviceProvider;
        }

        public bool SwitchGame(PacketFormat format)
        {
            if (activeFormat.HasValue && activeFormat.Value == format)
                return false;

            activeClient?.Stop();
            activeClient = serviceProvider.GetRequiredKeyedService<ITelemetryClient>(format);
            activeClient.Start();

            activeFormat = format;
            Console.WriteLine($"[GameManager] Switched to {format}.");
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
                Console.WriteLine($"[GameManager] Error stopping client: {ex.Message}");
            }

            activeClient = null;
            activeFormat = null;
        }
    }
}
