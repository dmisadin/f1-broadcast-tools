using System.Collections.Concurrent;

namespace RacingBroadcastTools.Application.Common.Logging;

public sealed class LogThrottle
{
    private readonly TimeSpan interval;
    private readonly ConcurrentDictionary<string, Entry> entries = new();

    public LogThrottle(TimeSpan interval)
    {
        this.interval = interval;
    }

    public bool TryEnter(string key, out int suppressedCount)
    {
        var entry = entries.GetOrAdd(key, _ => new Entry());
        var now = Environment.TickCount64;

        lock (entry)
        {
            if (entry.LastLoggedAt is long lastLoggedAt 
                && now - lastLoggedAt < interval.TotalMilliseconds)
            {
                entry.SuppressedCount++;
                suppressedCount = 0;
                return false;
            }

            suppressedCount = entry.SuppressedCount;
            entry.SuppressedCount = 0;
            entry.LastLoggedAt = now;
            return true;
        }
    }

    private sealed class Entry
    {
        public long? LastLoggedAt { get; set; }
        public int SuppressedCount { get; set; }
    }
}
