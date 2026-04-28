namespace Arn.Api.Models;

public sealed class Subscription
{
    public Guid Id { get; init; }
    public required string SubscriberName { get; init; }
    public List<string> EventTypes { get; init; } = new();
    public string? DeliveryEndpoint { get; init; }
    public DateTimeOffset CreatedAtUtc { get; init; }
    public bool IsActive { get; set; } = true;
}

public sealed class CreateSubscriptionRequest
{
    public string SubscriberName { get; init; } = string.Empty;
    public List<string> EventTypes { get; init; } = new();
    public string? DeliveryEndpoint { get; init; }
}
