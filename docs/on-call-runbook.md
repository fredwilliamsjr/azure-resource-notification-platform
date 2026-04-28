# On-Call Runbook

## Check health

```bash
curl http://localhost:5000/health
```

## Check metrics

```bash
curl http://localhost:5000/api/metrics
```

Watch:

- queuedDeliveryCount
- deadLetterQueueCount
- deliveriesFailed
- retryCount
- averageDeliveryLatencyMs

## High queue depth

1. Check failed deliveries.
2. Identify subscriber or event type.
3. Disable bad subscriber or scale workers.
4. Throttle ingestion if needed.

## High dead-letter count

1. Inspect dead letters.
2. Identify event type and subscriber.
3. Fix subscriber/payload issue.
4. Replay after fix.
