# Architecture Documentation

## Overview
System architecture decisions, patterns, and technical design documents.

## Contents

| Document | Description |
|----------|-------------|
| [System-Architecture.md](System-Architecture.md) | High-level system design |
| [Data-Model.md](Data-Model.md) | Database schema and relationships |
| [API-Design.md](API-Design.md) | API contracts and versioning |
| [Authentication-Flow.md](Authentication-Flow.md) | Auth architecture (Identity + JWT) |
| [CQRS-Pattern.md](CQRS-Pattern.md) | Command/Query separation design |

---

## Architecture Principles

1. **Separation of Concerns** — Clean layered architecture
2. **Dependency Inversion** — Depend on abstractions, not concretions
3. **Single Responsibility** — Each class/module has one reason to change
4. **Open/Closed** — Open for extension, closed for modification
5. **Don't Repeat Yourself** — Shared logic in appropriate layers
