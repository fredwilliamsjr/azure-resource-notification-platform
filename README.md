# Azure Resource Event Notification Platform

A production-style C#/.NET event notification platform that simulates how cloud resource events are ingested, routed, retried, observed, and dead-lettered.

## What it does

Cloud resources publish events such as:

```text
VirtualMachine.Created
StorageAccount.Updated
Database.Deleted
Deployment.Completed
Resource.HealthChanged
```

Subscribers register interest in specific event types. The system accepts events through an API, routes them to matching subscribers, simulates delivery through webhook/API targets, retries failed deliveries, and moves exhausted failures to a dead-letter queue.

## Tech stack

- C# / ASP.NET Core Minimal API
- Background worker service for async delivery
- Retry and dead-letter handling
- Health checks
- Metrics endpoint
- Docker
- GitHub Actions CI skeleton
- Terraform Azure Container Apps skeleton

## Quick start

```bash
dotnet restore
dotnet run --project src/Arn.Api
```

Swagger:

```text
http://localhost:5000/swagger
```

Health:

```bash
curl http://localhost:5000/health
```

## Example calls

Create subscriber:

```bash
curl -X POST http://localhost:5000/api/subscriptions -H "Content-Type: application/json" -d '{
  "subscriberName": "ops-dashboard",
  "eventTypes": ["VirtualMachine.Created", "Resource.HealthChanged"],
  "deliveryEndpoint": "https://example.com/webhook"
}'
```

Publish event:

```bash
curl -X POST http://localhost:5000/api/resources/events -H "Content-Type: application/json" -d '{
  "resourceId": "/subscriptions/123/resourceGroups/prod/providers/Microsoft.Compute/virtualMachines/vm-01",
  "eventType": "VirtualMachine.Created",
  "correlationId": "abc-123",
  "timestamp": "2026-04-28T18:00:00Z",
  "payload": {"status": "Running", "region": "eastus"}
}'
```

Simulate load:

```bash
curl -X POST http://localhost:5000/api/simulate -H "Content-Type: application/json" -d '{"count":10000}'
curl http://localhost:5000/api/metrics
```

## Honest resume bullet after the code is pushed and running

Built an Azure-style distributed pub/sub notification platform in C#/.NET with event ingestion APIs, subscription routing, async background workers, retry policies, dead-letter handling, health checks, metrics, Docker, and Terraform deployment scaffolding; simulated 10K+ resource events to measure throughput, latency, retries, failures, and delivery reliability.

## Safer resume bullet if submitting before finishing deployment/load test

Developing an Azure-style distributed pub/sub notification platform in C#/.NET with event ingestion APIs, subscription routing, retry/dead-letter handling, observability endpoints, Docker packaging, and Terraform deployment plans.
