using System.Collections.Concurrent;
using Arn.Api.Infrastructure;

namespace Arn.Api.Services;

public interface IMetricsService
{
    void RecordIngested(string eventType);
    void RecordRouted(string eventType, int subscriberCount);
    void RecordDelivered(TimeSpan latency);
    void RecordFailed();
    void RecordRetry();
    object GetSnapshot(IDeliveryQueue queue);
}

public sealed class MetricsService : IMetricsService
{
    private long _ingested;
    private long _routed;
    private long _delivered;
    private long _failed;
    private long _retries;
    private long _totalLatencyMs;
    private readonly DateTimeOffset _startedAtUtc = DateTimeOffset.UtcNow;
    private readonly ConcurrentDictionary<string, long> _byEventType = new();

    public void RecordIngested(string eventType)
    {
        Interlocked.Increment(ref _ingested);
        _byEventType.AddOrUpdate(eventType, 1, (_, current) => current + 1);
    }

    public void RecordRouted(string eventType, int subscriberCount) => Interlocked.Add(ref _routed, subscriberCount);

    public void RecordDelivered(TimeSpan latency)
    {
        Interlocked.Increment(ref _delivered);
        Interlocked.Add(ref _totalLatencyMs, (long)latency.TotalMilliseconds);
    }

    public void RecordFailed() => Interlocked.Increment(ref _failed);
    public void RecordRetry() => Interlocked.Increment(ref _retries);

    public object GetSnapshot(IDeliveryQueue queue)
    {
        var uptime = DateTimeOffset.UtcNow - _startedAtUtc;
        var delivered = Interlocked.Read(ref _delivered);
        var avgLatency = delivered == 0 ? 0 : Interlocked.Read(ref _totalLatencyMs) / delivered;

        return new
        {
            startedAtUtc = _startedAtUtc,
            uptimeSeconds = Math.Round(uptime.TotalSeconds, 2),
            eventsIngested = Interlocked.Read(ref _ingested),
            eventsRouted = Interlocked.Read(ref _routed),
            deliveriesSucceeded = delivered,
            deliveriesFailed = Interlocked.Read(ref _failed),
            retryCount = Interlocked.Read(ref _retries),
            deadLetterQueueCount = queue.DeadLetterCount,
            queuedDeliveryCount = queue.QueuedCount,
            averageDeliveryLatencyMs = avgLatency,
            eventsByType = _byEventType.OrderByDescending(x => x.Value).ToDictionary(x => x.Key, x => x.Value)
        };
    }
}
