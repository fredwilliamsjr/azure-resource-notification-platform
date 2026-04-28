using Arn.Api.Infrastructure;
using Arn.Api.Models;
using Arn.Api.Services;

namespace Arn.Api.Background;

public sealed class DeliveryWorker : BackgroundService
{
    private readonly IDeliveryQueue _queue;
    private readonly IMetricsService _metrics;
    private readonly ILogger<DeliveryWorker> _logger;
    private readonly Random _random = new();

    public DeliveryWorker(IDeliveryQueue queue, IMetricsService metrics, ILogger<DeliveryWorker> logger)
    {
        _queue = queue;
        _metrics = metrics;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            if (!_queue.TryDequeue(out var delivery) || delivery is null)
            {
                await Task.Delay(100, stoppingToken);
                continue;
            }

            if (delivery.NextAttemptAtUtc is not null && delivery.NextAttemptAtUtc > DateTimeOffset.UtcNow)
            {
                _queue.Requeue(delivery);
                await Task.Delay(100, stoppingToken);
                continue;
            }

            await DeliverAsync(delivery, stoppingToken);
        }
    }

    private async Task DeliverAsync(DeliveryAttempt delivery, CancellationToken cancellationToken)
    {
        delivery.AttemptNumber++;
        await Task.Delay(_random.Next(10, 75), cancellationToken);

        var failed = _random.NextDouble() < 0.08;

        if (!failed)
        {
            delivery.Status = DeliveryStatus.Delivered;
            delivery.DeliveredAtUtc = DateTimeOffset.UtcNow;
            _metrics.RecordDelivered(delivery.DeliveredAtUtc.Value - delivery.QueuedAtUtc);
            return;
        }

        delivery.Status = DeliveryStatus.Failed;
        delivery.LastError = "Simulated subscriber delivery failure.";
        _metrics.RecordFailed();

        if (delivery.AttemptNumber >= delivery.MaxAttempts)
        {
            _queue.AddDeadLetter(delivery);
            _logger.LogWarning("Delivery {DeliveryId} dead-lettered after {Attempts} attempts.", delivery.Id, delivery.AttemptNumber);
            return;
        }

        _metrics.RecordRetry();
        _queue.Requeue(delivery);
    }
}
