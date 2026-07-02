# Architecture Decision Records (ADR)

## Overview
Documenting significant architectural decisions with context, options considered, and rationale.

## Template

Each ADR follows this format:
- **Title**: Short descriptive name
- **Status**: Proposed | Accepted | Deprecated | Superseded
- **Context**: What problem are we solving?
- **Decision**: What did we decide?
- **Consequences**: What are the trade-offs?

## ADR Index

| # | Title | Status | Date |
|---|-------|--------|------|
| 001 | [Use PostgreSQL over SQL Server](001-use-postgresql.md) | Accepted | 2024-XX-XX |
| 002 | [Use ASP.NET Core Identity for auth](002-aspnet-identity.md) | Accepted | 2024-XX-XX |
| 003 | [Markdown files for content storage](003-markdown-content.md) | Accepted | 2024-XX-XX |
| 004 | [Minimal APIs for REST endpoints](004-minimal-apis.md) | Accepted | 2024-XX-XX |
| 005 | [CQRS with MediatR](005-cqrs-mediatr.md) | Proposed | 2024-XX-XX |

---

## ADR-001: Use PostgreSQL over SQL Server

**Status**: Accepted

**Context**:  
We need a relational database for user data, progress tracking, and exam results. Options: SQL Server, PostgreSQL, MySQL.

**Decision**:  
Use PostgreSQL because:
- Free and open-source (no licensing cost)
- Excellent JSON support for flexible schemas
- Full-text search built-in
- First-class support in EF Core
- Runs well in Docker and AWS (RDS)

**Consequences**:
- Team needs PostgreSQL-specific knowledge
- Some SQL Server-specific features unavailable
- Better Docker local development experience
