# Tradeoffs

## In-memory queue

Fast for local demos, but not durable. Production should use Azure Service Bus.

## Simulated delivery

Good for showing retries and dead-letter logic without external dependencies. Production should use HttpClient with timeouts, auth, and response-code policies.

## Metrics endpoint

Easy to demo locally. Production should use Application Insights and OpenTelemetry.

## Current limitations

- No persistent database
- No real Azure Service Bus integration yet
- No authentication yet
- No dead-letter replay endpoint yet
