# Compliance Documentation

## Overview
Regulatory compliance, data privacy, and legal requirements.

## Contents

| Document | Description |
|----------|-------------|
| [GDPR.md](GDPR.md) | GDPR compliance measures |
| [Data-Privacy.md](Data-Privacy.md) | Data collection and processing policies |
| [Cookie-Policy.md](Cookie-Policy.md) | Cookie usage and consent |
| [Terms-of-Service.md](Terms-of-Service.md) | Platform terms |
| [Accessibility.md](Accessibility.md) | WCAG 2.1 compliance |

---

## GDPR Requirements

| Requirement | Implementation |
|-------------|---------------|
| Right to Access | User can export all their data (JSON) |
| Right to Erasure | Account deletion removes/anonymizes PII |
| Data Minimization | Only collect what's needed |
| Consent | Explicit opt-in for marketing emails |
| Breach Notification | Incident response within 72 hours |
| Data Processing Records | Audit trail of all data operations |

## Data Classification

| Level | Examples | Protection |
|-------|----------|-----------|
| Public | Topic content, leaderboard names | None required |
| Internal | Exam questions, analytics | Access control |
| Confidential | User emails, progress data | Encryption + access control |
| Restricted | Passwords, tokens | Hashed/encrypted, no logging |

## Accessibility (WCAG 2.1 AA)

- Keyboard navigable (all interactive elements)
- Screen reader compatible (ARIA labels)
- Sufficient color contrast (4.5:1 minimum)
- Resizable text (up to 200%)
- No time-dependent content (or extendable timers)
