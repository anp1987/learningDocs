# Deployment Documentation

## Overview
Deployment architecture, environment configuration, and rollback procedures.

## Contents

| Document | Description |
|----------|-------------|
| [Environments.md](Environments.md) | Environment setup and configuration |
| [Docker-Deployment.md](Docker-Deployment.md) | Container deployment guide |
| [Terraform.md](Terraform.md) | Infrastructure as Code |
| [Rollback-Procedure.md](Rollback-Procedure.md) | How to rollback a bad deployment |
| [Blue-Green.md](Blue-Green.md) | Blue/Green deployment strategy |

---

## Deployment Environments

| Environment | URL | Deploy Trigger | Database |
|-------------|-----|----------------|----------|
| Local | localhost:5132 | Manual | LocalDB / Docker PostgreSQL |
| Development | dev.learningdocs.com | Push to `main` | Dev PostgreSQL |
| Staging | staging.learningdocs.com | Release branch | Staging PostgreSQL |
| Production | learningdocs.com | Manual approval | Production PostgreSQL |

## Deployment Checklist

- [ ] All tests passing
- [ ] Database migrations reviewed
- [ ] No secrets in code or config
- [ ] Health check endpoint responds
- [ ] Performance baseline met
- [ ] Rollback plan documented
- [ ] Stakeholders notified
