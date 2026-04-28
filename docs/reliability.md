# Reliability

The platform assumes consumers will fail.

Reliability behaviors:

- Async delivery queue
- Retry attempts
- Exponential backoff
- Dead-letter queue
- Health check endpoint
- Metrics for queue depth, failures, retries, and latency

Next improvements:

- Add jitter to retry backoff.
- Persist queue state in Azure Service Bus.
- Add replay endpoint for dead-lettered events.
- Add subscriber-level circuit breakers.
