# DevOps Documentation

## Overview
CI/CD pipelines, branching strategy, and development workflow.

## Contents

| Document | Description |
|----------|-------------|
| [Branching-Strategy.md](Branching-Strategy.md) | Git workflow and branch naming |
| [CI-Pipeline.md](CI-Pipeline.md) | GitHub Actions build/test pipeline |
| [CD-Pipeline.md](CD-Pipeline.md) | Deployment pipeline stages |
| [Code-Review.md](Code-Review.md) | PR review checklist and guidelines |
| [Release-Process.md](Release-Process.md) | Versioning and release workflow |

---

## Branching Strategy (GitHub Flow)

```
main (protected, always deployable)
  ├── feature/sprint1-user-auth
  ├── feature/sprint1-jwt-api
  ├── fix/login-redirect-issue
  └── release/v1.0.0
```

### Branch Naming
| Type | Pattern | Example |
|------|---------|---------|
| Feature | `feature/{sprint}-{description}` | `feature/sprint1-user-auth` |
| Bug fix | `fix/{description}` | `fix/exam-timer-overflow` |
| Hotfix | `hotfix/{description}` | `hotfix/security-patch` |
| Release | `release/v{major}.{minor}.{patch}` | `release/v2.0.0` |

### Commit Convention (Conventional Commits)
```
feat: add exam attempt endpoint
fix: correct timer countdown on submit
docs: update API documentation
test: add integration tests for auth
refactor: extract exam grading service
chore: upgrade EF Core to 8.0.4
```

## Pipeline Stages

```
Push → Build → Test → Analyze → Deploy(staging) → Smoke Test → Deploy(prod)
```
