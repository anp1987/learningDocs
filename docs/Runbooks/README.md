# Runbooks

## Overview
Step-by-step operational procedures for common tasks and incident responses.

## Contents

| Runbook | When to Use |
|---------|-------------|
| [Deploy-Hotfix.md](Deploy-Hotfix.md) | Emergency production fix |
| [Database-Migration.md](Database-Migration.md) | Running EF Core migrations |
| [Scale-Up.md](Scale-Up.md) | Handling traffic spikes |
| [Rollback-Deployment.md](Rollback-Deployment.md) | Reverting a bad deploy |
| [Reset-User-Password.md](Reset-User-Password.md) | Admin password reset |
| [Restore-Database.md](Restore-Database.md) | DB restore from backup |
| [Certificate-Renewal.md](Certificate-Renewal.md) | SSL certificate renewal |
| [Clear-Cache.md](Clear-Cache.md) | Redis/memory cache invalidation |

---

## Runbook Template

```markdown
# Runbook: [Title]

## When to Use
[Describe the scenario that triggers this runbook]

## Prerequisites
- [ ] Access to [system/tool]
- [ ] Required permissions: [list]

## Steps
1. Step one
2. Step two
3. Step three

## Verification
- [ ] Check that [expected outcome]
- [ ] Confirm [metric] is normal

## Rollback
If something goes wrong:
1. Rollback step one
2. Rollback step two

## Contacts
- Primary: [name/team]
- Escalation: [name/team]
```

---

## Sample: Deploy Hotfix

### When to Use
Critical bug in production that cannot wait for next release.

### Steps
1. Create branch from `main`: `hotfix/description`
2. Apply minimal fix + add regression test
3. Run full test suite locally
4. Create PR with `hotfix` label
5. Get emergency approval (1 reviewer)
6. Merge and deploy immediately
7. Monitor error rates for 15 minutes
8. Notify team in Slack #deployments
