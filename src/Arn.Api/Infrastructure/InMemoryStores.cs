using System.Collections.Concurrent;
using Arn.Api.Models;

namespace Arn.Api.Infrastructure;

public interface IEventStore
{
    void Add(ResourceEvent resourceEvent);
    IReadOnlyCollection<ResourceEvent> GetRecent(int count);
}

public interface ISubscriptionStore
{
    void Add(Subscription subscription);
    IReadOnlyCollection<Subscription> GetAll();
    IReadOnlyCollection<Subscription> GetMatching(string eventType);
}

public interface IDeliveryQueue
{
    void Enqueue(DeliveryAttempt delivery);
    bool TryDequeue(out DeliveryAttempt? delivery);
    void Requeue(DeliveryAttempt delivery);
    void AddDeadLetter(DeliveryAttempt delivery);
    IReadOnlyCollection<DeliveryAttempt> GetDeadLetters();
    int QueuedCount { get; }
    int DeadLetterCount { get; }
}

public sealed class InMemoryEventStore : IEventStore
{
    private readonly ConcurrentQueue<ResourceEvent> _events = new();

    public void Add(ResourceEvent resourceEvent)
    {
        _events.Enqueue(resourceEvent);
        while (_events.Count > 10_000 && _events.TryDequeue(out _)) { }
    }

    public IReadOnlyCollection<ResourceEvent> GetRecent(int count)
        => _events.Reverse().Take(count).ToArray();
}

public sealed class InMemorySubscriptionStore : ISubscriptionStore
{
    private readonly ConcurrentDictionary<Guid, Subscription> _subscriptions = new();

    public void Add(Subscription subscription) => _subscriptions[subscription.Id] = subscription;

    public IReadOnlyCollection<Subscription> GetAll()
        => _subscriptions.Values.OrderBy(x => x.CreatedAtUtc).ToArray();

    public IReadOnlyCollection<Subscription> GetMatching(string eventType)
        => _subscriptions.Values
            .Where(s => s.IsActive && s.EventTypes.Any(e => string.Equals(e, eventType, StringComparison.OrdinalIgnoreCase)))
            .ToArray();
}

public sealed class InMemoryDeliveryQueue : IDeliveryQueue
{
    private readonly ConcurrentQueue<DeliveryAttempt> _queue = new();
    private readonly ConcurrentQueue<DeliveryAttempt> _deadLetters = new();

    public int QueuedCount => _queue.Count;
    public int DeadLetterCount => _deadLetters.Count;

    public void Enqueue(DeliveryAttempt delivery) => _queue.Enqueue(delivery);
    public bool TryDequeue(out DeliveryAttempt? delivery) => _queue.TryDequeue(out delivery);

    public void Requeue(DeliveryAttempt delivery)
    {
        delivery.NextAttemptAtUtc = DateTimeOffset.UtcNow.AddSeconds(Math.Pow(2, delivery.AttemptNumber));
        _queue.Enqueue(delivery);
    }

    public void AddDeadLetter(DeliveryAttempt delivery)
    {
        delivery.Status = DeliveryStatus.DeadLettered;
        _deadLetters.Enqueue(delivery);
    }

    public IReadOnlyCollection<DeliveryAttempt> GetDeadLetters()
        => _deadLetters.Reverse().Take(500).ToArray();
}
