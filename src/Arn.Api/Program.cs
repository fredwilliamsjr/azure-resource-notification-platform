using Arn.Api.Background;
using Arn.Api.Infrastructure;
using Arn.Api.Models;
using Arn.Api.Services;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();

builder.Services.AddSingleton<IEventStore, InMemoryEventStore>();
builder.Services.AddSingleton<ISubscriptionStore, InMemorySubscriptionStore>();
builder.Services.AddSingleton<IDeliveryQueue, InMemoryDeliveryQueue>();
builder.Services.AddSingleton<IMetricsService, MetricsService>();
builder.Services.AddSingleton<IEventRouter, EventRouter>();
builder.Services.AddHostedService<DeliveryWorker>();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { status = report.Status.ToString(), checkedAtUtc = DateTimeOffset.UtcNow });
    }
});

app.MapGet("/", () => Results.Ok(new { service = "Azure Resource Event Notification Platform", status = "running", docs = "/swagger", health = "/health" }));

app.MapPost("/api/subscriptions", (CreateSubscriptionRequest request, ISubscriptionStore store) =>
{
    if (string.IsNullOrWhiteSpace(request.SubscriberName)) return Results.BadRequest("subscriberName is required.");
    if (request.EventTypes.Count == 0) return Results.BadRequest("At least one event type is required.");

    var subscription = new Subscription
    {
        Id = Guid.NewGuid(),
        SubscriberName = request.SubscriberName.Trim(),
        EventTypes = request.EventTypes.Select(x => x.Trim()).Where(x => x.Length > 0).Distinct().ToList(),
        DeliveryEndpoint = request.DeliveryEndpoint,
        CreatedAtUtc = DateTimeOffset.UtcNow,
        IsActive = true
    };

    store.Add(subscription);
    return Results.Created($"/api/subscriptions/{subscription.Id}", subscription);
});

app.MapGet("/api/subscriptions", (ISubscriptionStore store) => Results.Ok(store.GetAll()));

app.MapPost("/api/resources/events", async (ResourceEventRequest request, IEventStore events, IEventRouter router, IMetricsService metrics) =>
{
    if (string.IsNullOrWhiteSpace(request.ResourceId)) return Results.BadRequest("resourceId is required.");
    if (string.IsNullOrWhiteSpace(request.EventType)) return Results.BadRequest("eventType is required.");

    var resourceEvent = new ResourceEvent
    {
        Id = Guid.NewGuid(),
        ResourceId = request.ResourceId.Trim(),
        EventType = request.EventType.Trim(),
        CorrelationId = string.IsNullOrWhiteSpace(request.CorrelationId) ? Guid.NewGuid().ToString("n") : request.CorrelationId,
        Timestamp = request.Timestamp ?? DateTimeOffset.UtcNow,
        Payload = request.Payload ?? new Dictionary<string, object?>()
    };

    events.Add(resourceEvent);
    metrics.RecordIngested(resourceEvent.EventType);
    var result = await router.RouteAsync(resourceEvent);

    return Results.Accepted($"/api/resources/events/{resourceEvent.Id}", new
    {
        resourceEvent.Id,
        resourceEvent.EventType,
        resourceEvent.CorrelationId,
        result.MatchedSubscribers,
        result.QueuedDeliveries
    });
});

app.MapGet("/api/resources/events", (IEventStore store) => Results.Ok(store.GetRecent(100)));
app.MapGet("/api/deadletters", (IDeliveryQueue queue) => Results.Ok(queue.GetDeadLetters()));
app.MapGet("/api/metrics", (IMetricsService metrics, IDeliveryQueue queue) => Results.Ok(metrics.GetSnapshot(queue)));

app.MapPost("/api/simulate", async (SimulationRequest request, IEventStore events, IEventRouter router, IMetricsService metrics) =>
{
    var count = Math.Clamp(request.Count, 1, 1_000_000);
    var eventTypes = request.EventTypes.Count == 0
        ? new[] { "VirtualMachine.Created", "StorageAccount.Updated", "Database.Deleted", "Deployment.Completed", "Resource.HealthChanged" }
        : request.EventTypes.ToArray();

    var started = DateTimeOffset.UtcNow;

    for (var i = 0; i < count; i++)
    {
        var resourceEvent = new ResourceEvent
        {
            Id = Guid.NewGuid(),
            ResourceId = $"/subscriptions/demo/resourceGroups/rg/providers/Microsoft.Compute/virtualMachines/vm-{i % 100}",
            EventType = eventTypes[i % eventTypes.Length],
            CorrelationId = Guid.NewGuid().ToString("n"),
            Timestamp = DateTimeOffset.UtcNow,
            Payload = new Dictionary<string, object?> { ["region"] = "eastus", ["status"] = i % 2 == 0 ? "Running" : "Updating", ["sequence"] = i }
        };

        events.Add(resourceEvent);
        metrics.RecordIngested(resourceEvent.EventType);
        await router.RouteAsync(resourceEvent);
    }

    var elapsed = DateTimeOffset.UtcNow - started;
    return Results.Ok(new { count, elapsedMs = elapsed.TotalMilliseconds, estimatedEventsPerSecond = Math.Round(count / Math.Max(0.001, elapsed.TotalSeconds), 2) });
});

app.Run();

public partial class Program { }
