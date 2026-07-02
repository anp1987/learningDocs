# Database Documentation

## Overview
Database design, schema documentation, migration strategy, and performance guidelines.

## Contents

| Document | Description |
|----------|-------------|
| [Schema-Design.md](Schema-Design.md) | Complete ER diagram and table definitions |
| [Migration-Strategy.md](Migration-Strategy.md) | EF Core migrations workflow |
| [Indexing-Strategy.md](Indexing-Strategy.md) | Index design for query performance |
| [Seed-Data.md](Seed-Data.md) | Initial data seeding approach |
| [Backup-Restore.md](Backup-Restore.md) | Backup schedule and recovery procedures |

---

## Database Choice

| Criteria | Decision |
|----------|----------|
| Engine | PostgreSQL 16 |
| ORM | Entity Framework Core 8 |
| Migrations | Code-first with EF Core Migrations |
| Caching | Redis (ElastiCache) |
| Search | PostgreSQL Full-Text Search (→ Elasticsearch later) |

## Naming Conventions

| Element | Convention | Example |
|---------|-----------|---------|
| Tables | PascalCase, plural | `Users`, `ExamAttempts` |
| Columns | PascalCase | `CreatedAt`, `UserId` |
| Primary Keys | `Id` (Guid) | `Id` |
| Foreign Keys | `{Entity}Id` | `UserId`, `ExamId` |
| Indexes | `IX_{Table}_{Columns}` | `IX_Users_Email` |
| Constraints | `CK_{Table}_{Rule}` | `CK_ExamAttempts_Score` |
