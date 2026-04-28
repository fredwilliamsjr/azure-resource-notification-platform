using Arn.Api.Infrastructure;
using Arn.Api.Models;

namespace Arn.Api.Services;

public interface IEventRouter
{
    Task<RoutingResult> RouteAsync(ResourceEvent resourceEvent);
}

public sealed class EventRouter : IEventRouter
{
    private readonly ISubscriptionStore _subscriptions;
    private readonly IDeliveryQueue _deliveryQueue;
    private readonly IMetricsService _metrics;

    public EventRouter(ISubscriptionStore subscriptions, IDeliveryQueue deliveryQueue, IMetricsService metrics)
    {
        _subscriptions = subscriptions;
        _deliveryQueue = deliveryQueue;
        _metrics = metrics;
    }

    public Task<RoutingResult> RouteAsync(ResourceEvent resourceEvent)
    {
        var matchingSubscribers = _subscriptions.GetMatching(resourceEvent.EventType);

        foreach (var subscriber in matchingSubscribers)
        {
            _deliveryQueue.Enqueue(new DeliveryAttempt
            {
                EventId = resourceEvent.Id,
                SubscriptionId = subscriber.Id,
                EventType = resourceEvent.EventType,
                SubscriberName = subscriber.SubscriberName
            });
        }

        _metrics.RecordRouted(resourceEvent.EventType, matchingSubscribers.Count);

        return Task.FromResult(new RoutingResult
        {
            MatchedSubscribers = matchingSubscribers.Count,
            QueuedDeliveries = matchingSubscribers.Count
        });
    }
}
