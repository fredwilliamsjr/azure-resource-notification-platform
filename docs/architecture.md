# Architecture Design

```text
Producer -> POST /api/resources/events -> Event Router -> Delivery Queue -> Background Worker
                                                        |-> Delivered
                                                        |-> Retry with backoff
                                                        |-> Dead-letter queue
```

## Components

- Ingestion API validates resource events and assigns correlation IDs.
- Subscription API lets consumers subscribe to event types.
- Event router performs one-to-many routing.
- Delivery queue decouples ingestion from subscriber delivery.
- Worker simulates downstream delivery, retries failures, and dead-letters exhausted attempts.
- Metrics endpoint exposes throughput, failures, retries, DLQ count, and latency.

## Production Azure mapping

| MVP component | Azure production version |
|---|---|
| ASP.NET Core API | Azure Container Apps / AKS |
| In-memory queue | Azure Service Bus Topics/Subscriptions |
| In-memory store | Azure SQL / PostgreSQL / Cosmos DB |
| Metrics endpoint | Application Insights + OpenTelemetry |
| Dockerfile | Azure Container Registry |
| Terraform skeleton | Infrastructure as Code |
