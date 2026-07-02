# AWS Documentation

## Overview
Cloud infrastructure design, service selection, and deployment architecture on AWS.

## Contents

| Document | Description |
|----------|-------------|
| [Infrastructure-Overview.md](Infrastructure-Overview.md) | AWS services used and why |
| [Networking.md](Networking.md) | VPC, subnets, security groups |
| [Compute.md](Compute.md) | ECS/EKS/Lambda decisions |
| [Storage.md](Storage.md) | RDS, S3, ElastiCache |
| [Cost-Estimation.md](Cost-Estimation.md) | Monthly cost breakdown |

---

## Target Architecture

```
Route 53 → CloudFront → ALB → ECS Fargate
                                    ↓
                              RDS PostgreSQL
                              ElastiCache Redis
                              S3 (certificates, avatars)
```

## Environments

| Environment | Purpose | AWS Account |
|-------------|---------|-------------|
| Development | Local + feature testing | Dev account |
| Staging | Pre-production validation | Staging account |
| Production | Live users | Production account |
