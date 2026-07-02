# Monitoring Documentation

## Overview
Observability stack — metrics, logging, tracing, and alerting.

## Contents

| Document | Description |
|----------|-------------|
| [Observability-Stack.md](Observability-Stack.md) | Tools and architecture |
| [Metrics.md](Metrics.md) | Key metrics and dashboards |
| [Alerting-Rules.md](Alerting-Rules.md) | Alert thresholds and escalation |
| [Dashboards.md](Dashboards.md) | Grafana dashboard definitions |
| [SLOs.md](SLOs.md) | Service Level Objectives |

---

## Observability Pillars

| Pillar | Tool | Purpose |
|--------|------|---------|
| Logs | Serilog → Seq / CloudWatch | Structured event logs |
| Metrics | Prometheus + Grafana | System and business metrics |
| Traces | OpenTelemetry → Jaeger | Distributed request tracing |
| Health | ASP.NET Health Checks | Service availability |

## Key Metrics (SLIs)

| Metric | Target (SLO) | Alert Threshold |
|--------|-------------|-----------------|
| Availability | 99.9% | < 99.5% for 5 min |
| Response Time (p95) | < 500ms | > 1s for 5 min |
| Error Rate | < 0.1% | > 1% for 2 min |
| Exam Submit Success | > 99% | < 95% for 5 min |
| DB Connection Pool | < 80% used | > 90% for 3 min |

## Business Metrics

| Metric | Description |
|--------|-------------|
| Daily Active Users | Unique users per day |
| Topics Completed/Day | Learning velocity |
| Exam Pass Rate | % passing per exam |
| Avg Session Duration | Time spent learning |
| Certificate Issued/Week | Completion rate |
