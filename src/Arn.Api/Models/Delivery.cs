namespace Arn.Api.Models;

public enum DeliveryStatus { Queued, Delivered, Failed, DeadLettered }

public sealed class DeliveryAttempt
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required Guid EventId { get; init; }
    public required Guid SubscriptionId { get; init; }
    public required string EventType { get; init; }
    public required string SubscriberName { get; init; }
    public int AttemptNumber { get; set; }
    public int MaxAttempts { get; init; } = 3;
    public DateTimeOffset QueuedAtUtc { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? DeliveredAtUtc { get; set; }
    public DateTimeOffset? NextAttemptAtUtc { get; set; }
    public DeliveryStatus Status { get; set; } = DeliveryStatus.Queued;
    public string? LastError { get; set; }
}

public sealed class RoutingResult
{
    public int MatchedSubscribers { get; init; }
    public int QueuedDeliveries { get; init; }
}

public sealed class SimulationRequest
{
    public int Count { get; init; } = 10_000;
    public List<string> EventTypes { get; init; } = new();
}
