namespace Arn.Api.Models;

public sealed class ResourceEvent
{
    public Guid Id { get; init; }
    public required string ResourceId { get; init; }
    public required string EventType { get; init; }
    public required string CorrelationId { get; init; }
    public DateTimeOffset Timestamp { get; init; }
    public Dictionary<string, object?> Payload { get; init; } = new();
}

public sealed class ResourceEventRequest
{
    public string ResourceId { get; init; } = string.Empty;
    public string EventType { get; init; } = string.Empty;
    public string? CorrelationId { get; init; }
    public DateTimeOffset? Timestamp { get; init; }
    public Dictionary<string, object?>? Payload { get; init; }
}
