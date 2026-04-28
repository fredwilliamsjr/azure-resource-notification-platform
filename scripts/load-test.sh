#!/usr/bin/env bash
set -euo pipefail

BASE_URL=${BASE_URL:-http://localhost:5000}
COUNT=${COUNT:-10000}

curl -s -X POST "$BASE_URL/api/subscriptions" \
  -H "Content-Type: application/json" \
  -d '{"subscriberName":"ops-dashboard","eventTypes":["VirtualMachine.Created","StorageAccount.Updated","Database.Deleted","Deployment.Completed","Resource.HealthChanged"],"deliveryEndpoint":"https://example.com/webhook"}' >/dev/null

curl -s -X POST "$BASE_URL/api/simulate" \
  -H "Content-Type: application/json" \
  -d "{\"count\":$COUNT}"

echo
curl -s "$BASE_URL/api/metrics"
echo
