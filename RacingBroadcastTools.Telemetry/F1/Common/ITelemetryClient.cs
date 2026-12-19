namespace RacingBroadcastTools.Telemetry.F1.Common
{
    public interface ITelemetryClient
    {
        bool Connected { get; }

        event Action<bool>? OnConnectedStatusChange;

        void Start();
        void Stop();
    }
}
