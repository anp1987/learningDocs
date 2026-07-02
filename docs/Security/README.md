# Security Documentation

## Overview
Security policies, threat modeling, and implementation guidelines.

## Contents

| Document | Description |
|----------|-------------|
| [Threat-Model.md](Threat-Model.md) | STRIDE threat analysis |
| [Authentication.md](Authentication.md) | Auth implementation details |
| [Authorization.md](Authorization.md) | RBAC policies and claims |
| [Data-Protection.md](Data-Protection.md) | Encryption at rest and in transit |
| [Security-Checklist.md](Security-Checklist.md) | Pre-deployment security checklist |
| [Incident-Response.md](Incident-Response.md) | Security incident playbook |

---

## Security Principles

1. **Defense in Depth** — Multiple layers of security
2. **Least Privilege** — Minimum permissions required
3. **Zero Trust** — Verify every request
4. **Secure by Default** — Safe defaults, opt-in for relaxation
5. **Fail Secure** — On error, deny access

## OWASP Top 10 Mitigations

| Risk | Mitigation |
|------|-----------|
| Injection | Parameterized queries (EF Core), input validation |
| Broken Auth | ASP.NET Identity, JWT with refresh rotation |
| Sensitive Data | HTTPS, encryption at rest, no secrets in code |
| XXE | Disabled XML external entities |
| Broken Access | Policy-based authorization, resource-level checks |
| Misconfiguration | Security headers, HSTS, CSP |
| XSS | Output encoding, CSP, sanitized HTML |
| Insecure Deserialization | Type-safe DTOs, System.Text.Json |
| Vulnerable Components | Dependabot, NuGet audit |
| Insufficient Logging | Serilog audit trail, failed login tracking |
