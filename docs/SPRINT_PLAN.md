# 🗓️ LearningDocs — Sprint Plan

## Vision
Transform LearningDocs from a static content viewer into a **full-featured learning platform** where users can register, track progress, attempt exams, earn certificates, and compete on leaderboards.

---

## Sprint 0 — Foundation (Current State ✅)
> What we have today

- [x] 318 topics across 20 categories
- [x] Razor Pages UI with Bootstrap 5
- [x] REST API with Swagger
- [x] Markdown-based content system
- [x] Health checks, Serilog, Docker, CI/CD
- [x] Search functionality

---

## 🏛️ Architecture Standards (Apply Across All Sprints)

> These are **non-negotiable cross-cutting concerns** that must be implemented from Sprint 1 onwards.

### 1. Role-Based Access Control (RBAC)

| Role | Permissions |
|------|------------|
| **SuperAdmin** | Full system access, manage admins, system config |
| **Admin** | Manage users, content, exams, view analytics |
| **Instructor** | Create/edit topics, create exams, view student progress |
| **Student** | Learn, attempt exams, track progress, earn certificates |
| **Guest** | Browse topics (read-only), no progress tracking |

**Implementation**: ASP.NET Core Identity + Policy-based authorization + Claims

```csharp
// Example policy
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ContentManager", policy =>
        policy.RequireRole("Admin", "Instructor"));
    options.AddPolicy("ExamAttempt", policy =>
        policy.RequireRole("Student", "Instructor"));
});
```

### 2. Audit Trail

Every state-changing operation must be logged:

| Field | Description |
|-------|-------------|
| `Id` | Unique audit entry ID |
| `UserId` | Who performed the action |
| `Action` | Create / Update / Delete / Login / ExamAttempt |
| `EntityType` | Topic, User, Exam, Question, etc. |
| `EntityId` | ID of the affected entity |
| `OldValues` | JSON snapshot before change |
| `NewValues` | JSON snapshot after change |
| `IpAddress` | Client IP |
| `UserAgent` | Browser/client info |
| `Timestamp` | UTC timestamp |

**Implementation**: EF Core interceptors (`SaveChangesInterceptor`) to auto-capture changes.

### 3. Multi-Tenancy (Future-Ready)

Design schema to support multi-tenant if needed later:
- `TenantId` column on all major tables
- Global query filter in EF Core: `.HasQueryFilter(x => x.TenantId == currentTenant)`
- Useful if the platform is offered to organizations (each org = tenant)

### 4. Soft Delete

Never hard-delete data:
- All entities implement `ISoftDeletable` with `IsDeleted` + `DeletedAt` + `DeletedBy`
- EF Core global query filter: `.HasQueryFilter(x => !x.IsDeleted)`
- Admin can view/restore deleted records

### 5. Base Entity Pattern

```csharp
public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; } = "";
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }
}
```

### 6. CQRS Pattern (Lightweight)

Separate read and write operations:
- **Commands**: `CreateTopicCommand`, `AttemptExamCommand` → via MediatR
- **Queries**: `GetTopicQuery`, `GetLeaderboardQuery` → via MediatR
- Not full Event Sourcing — just separation of concerns

### 7. Repository + Unit of Work

```
IRepository<T>  →  Generic CRUD operations
IUnitOfWork     →  SaveChangesAsync(), transaction management
```

### 8. API Versioning Strategy

| Version | Status | Path |
|---------|--------|------|
| v1 | Current | `/api/v1/...` |
| v2 | Future | `/api/v2/...` |

- Use URL-based versioning (`/api/v1/`)
- Deprecation headers on old versions
- Swagger docs per version

### 9. Exception Handling Strategy

| Layer | Approach |
|-------|----------|
| Domain | Throw custom exceptions (`NotFoundException`, `BusinessRuleException`) |
| Application | Catch and translate to appropriate results |
| API | Global middleware → RFC 7807 ProblemDetails |
| UI | Friendly error pages with correlation ID |

Custom exception hierarchy:
```
AppException (base)
├── NotFoundException
├── ValidationException
├── UnauthorizedException
├── ForbiddenException
├── ConflictException
└── BusinessRuleException
```

### 10. Configuration Management

| Environment | Source |
|-------------|--------|
| Local | `appsettings.Development.json` + User Secrets |
| CI/CD | Environment variables |
| Production | Azure Key Vault / AWS Secrets Manager |

**Never** store secrets in `appsettings.json` or source control.

### 11. Pagination Standard

All list endpoints return paginated responses:

```json
{
  "data": [...],
  "pagination": {
    "page": 1,
    "pageSize": 20,
    "totalCount": 318,
    "totalPages": 16,
    "hasNext": true,
    "hasPrevious": false
  }
}
```

### 12. Logging Standards

| Level | When |
|-------|------|
| `Fatal` | App cannot start or continue |
| `Error` | Unhandled exception, failed external call |
| `Warning` | Handled exception, deprecated usage, retry |
| `Information` | Request start/end, business events (exam passed, user registered) |
| `Debug` | Detailed flow for troubleshooting |

Always include: `CorrelationId`, `UserId`, `Action`, `Duration`

### 13. Security Standards

- HTTPS everywhere (HSTS in production)
- CSRF protection on all forms
- Input validation at API boundary (FluentValidation)
- Output encoding (XSS prevention)
- Rate limiting on auth endpoints (prevent brute force)
- Password hashing (ASP.NET Identity default: PBKDF2)
- JWT with short expiry + refresh token rotation
- CORS policy (whitelist origins)
- Security headers (CSP, X-Frame-Options, X-Content-Type-Options)

### 14. Testing Strategy

| Type | Coverage Target | Tools |
|------|----------------|-------|
| Unit Tests | 80%+ business logic | xUnit, FluentAssertions, Moq |
| Integration Tests | All API endpoints | WebApplicationFactory, TestContainers |
| E2E Tests | Critical user flows | Playwright |
| Load Tests | Performance baselines | k6, NBomber |

---

## Sprint 1 — Database & Authentication
> **Goal**: User accounts, persistent storage, role-based access

| # | Task | Priority | Estimate |
|---|------|----------|----------|
| 1.1 | Add Entity Framework Core + SQL Server (or PostgreSQL) | High | |
| 1.2 | Design database schema (Users, Roles, Progress, Exams) | High | |
| 1.3 | Add ASP.NET Core Identity (register, login, logout) | High | |
| 1.4 | Add JWT authentication for API endpoints | High | |
| 1.5 | Social login (Google, GitHub OAuth) | Medium | |
| 1.6 | Email verification + password reset flow | Medium | |
| 1.7 | User profile page (avatar, bio, stats) | Medium | |
| 1.8 | Role-based authorization (Admin, Instructor, Student) | High | |
| 1.9 | Database migrations + seed data | High | |

**Definition of Done**: Users can register, login, and see their profile. Admins can manage users.

---

## Sprint 2 — Learning Progress & Bookmarks
> **Goal**: Users can track what they've learned and bookmark topics

| # | Task | Priority | Estimate |
|---|------|----------|----------|
| 2.1 | "Mark as Complete" button on each topic | High | |
| 2.2 | Progress bar per category (% completed) | High | |
| 2.3 | Overall dashboard with learning stats | High | |
| 2.4 | Bookmark/favorite topics | Medium | |
| 2.5 | "Continue where you left off" feature | Medium | |
| 2.6 | Learning streak tracking (daily/weekly) | Medium | |
| 2.7 | Topic difficulty ratings by users | Low | |
| 2.8 | Time spent tracking per topic | Low | |
| 2.9 | Progress API endpoints | High | |

**Definition of Done**: Users see their completion percentage, can bookmark topics, and resume learning.

---

## Sprint 3 — Exam Engine
> **Goal**: Users can attempt quizzes/exams per topic or category

| # | Task | Priority | Estimate |
|---|------|----------|----------|
| 3.1 | Design Question model (MCQ, True/False, Multi-select, Code snippet) | High | |
| 3.2 | Question bank stored in DB (or YAML files) | High | |
| 3.3 | Exam configuration (time limit, passing score, randomization) | High | |
| 3.4 | Exam attempt flow UI (question navigation, timer, submit) | High | |
| 3.5 | Auto-grading engine for objective questions | High | |
| 3.6 | Exam results page with correct/wrong breakdown | High | |
| 3.7 | Retry logic (max attempts, cooldown period) | Medium | |
| 3.8 | Topic-level mini-quiz (5 questions after reading) | Medium | |
| 3.9 | Category-level certification exam (20-50 questions) | Medium | |
| 3.10 | Exam history and score trends | Medium | |
| 3.11 | Anti-cheating: randomize question order, no back navigation option | Low | |
| 3.12 | Timed exam with auto-submit | Medium | |

**Definition of Done**: Users can attempt MCQ exams, see scores, and review answers.

---

## Sprint 4 — Certificates & Achievements
> **Goal**: Gamification to motivate learners

| # | Task | Priority | Estimate |
|---|------|----------|----------|
| 4.1 | Certificate generation (PDF) on passing exam | High | |
| 4.2 | Shareable certificate URL (public verification page) | High | |
| 4.3 | Achievement/badge system (First Topic, 10 Streak, Category Master) | Medium | |
| 4.4 | XP/points system for completing topics and exams | Medium | |
| 4.5 | Level progression (Beginner → Intermediate → Expert → Master) | Medium | |
| 4.6 | Certificate template design (with user name, date, score) | Medium | |
| 4.7 | LinkedIn-shareable badge links | Low | |
| 4.8 | Achievement notification toasts | Low | |

**Definition of Done**: Users earn certificates on passing exams and can share them publicly.

---

## Sprint 5 — Leaderboard & Social
> **Goal**: Competition and community features

| # | Task | Priority | Estimate |
|---|------|----------|----------|
| 5.1 | Global leaderboard (XP, topics completed, exams passed) | High | |
| 5.2 | Category-wise leaderboard | Medium | |
| 5.3 | Weekly/monthly leaderboard resets | Medium | |
| 5.4 | User public profile (achievements, stats, certificates) | High | |
| 5.5 | Follow other learners | Low | |
| 5.6 | Activity feed (X completed Y topic) | Low | |
| 5.7 | Discussion/comments on topics | Medium | |
| 5.8 | Upvote helpful comments | Low | |

**Definition of Done**: Users can see rankings and visit other users' profiles.

---

## Sprint 6 — Admin Panel & Content Management
> **Goal**: Admin can manage content, users, and exams from UI

| # | Task | Priority | Estimate |
|---|------|----------|----------|
| 6.1 | Admin dashboard (user stats, popular topics, exam pass rates) | High | |
| 6.2 | CRUD for topics from admin UI (no file editing needed) | High | |
| 6.3 | CRUD for exam questions from admin UI | High | |
| 6.4 | User management (ban, role change, reset password) | Medium | |
| 6.5 | Content approval workflow (draft → review → published) | Medium | |
| 6.6 | Bulk import questions from CSV/JSON | Medium | |
| 6.7 | Analytics: most viewed topics, avg exam scores, drop-off rates | Medium | |
| 6.8 | Audit log (who changed what, when) | Low | |

**Definition of Done**: Admins can manage all content and users without touching code.

---

## Sprint 7 — Learning Paths & Recommendations
> **Goal**: Guided learning experience

| # | Task | Priority | Estimate |
|---|------|----------|----------|
| 7.1 | Curated learning paths (e.g., "Backend Developer Path") | High | |
| 7.2 | Prerequisite system (Topic B requires Topic A) | Medium | |
| 7.3 | "Recommended next" after completing a topic | Medium | |
| 7.4 | Skill gap analysis (what you know vs job requirements) | Medium | |
| 7.5 | Custom learning plan builder | Low | |
| 7.6 | Email reminders for inactive users | Low | |
| 7.7 | Weekly digest email (your progress, new content) | Low | |

**Definition of Done**: Users can follow structured learning paths with recommendations.

---

## Sprint 8 — Advanced Exam Features
> **Goal**: Code-based assessments and real-world scenarios

| # | Task | Priority | Estimate |
|---|------|----------|----------|
| 8.1 | Code snippet questions (fill in the blank, fix the bug) | High | |
| 8.2 | Monaco editor integration for code questions | High | |
| 8.3 | Scenario-based questions (architecture decision records) | Medium | |
| 8.4 | Drag-and-drop ordering questions | Medium | |
| 8.5 | Matching questions (match term to definition) | Medium | |
| 8.6 | Explanation shown after answering (learn from mistakes) | High | |
| 8.7 | Adaptive difficulty (harder questions if scoring well) | Low | |
| 8.8 | Practice mode vs Exam mode | Medium | |

**Definition of Done**: Exams support code questions with syntax highlighting and varied question types.

---

## Sprint 9 — Notifications & Real-time
> **Goal**: Keep users engaged with real-time updates

| # | Task | Priority | Estimate |
|---|------|----------|----------|
| 9.1 | SignalR integration for real-time notifications | High | |
| 9.2 | In-app notification center | High | |
| 9.3 | Push notifications (browser) | Medium | |
| 9.4 | Real-time leaderboard updates | Medium | |
| 9.5 | "X users online learning this topic" indicator | Low | |
| 9.6 | Notification preferences (email, push, in-app) | Medium | |

**Definition of Done**: Users get real-time notifications for achievements, new content, and mentions.

---

## Sprint 10 — Performance & Production Readiness
> **Goal**: Production-grade scalability and observability

| # | Task | Priority | Estimate |
|---|------|----------|----------|
| 10.1 | Redis caching layer | High | |
| 10.2 | CDN for static assets | Medium | |
| 10.3 | Database connection pooling + read replicas | Medium | |
| 10.4 | Rate limiting on API endpoints | High | |
| 10.5 | OpenTelemetry distributed tracing | Medium | |
| 10.6 | Prometheus metrics + Grafana dashboard | Medium | |
| 10.7 | Azure/AWS deployment (Terraform IaC) | Medium | |
| 10.8 | Load testing with k6 or NBomber | Medium | |
| 10.9 | Database backups + disaster recovery plan | High | |
| 10.10 | GDPR compliance (data export, account deletion) | Medium | |

**Definition of Done**: Application handles 1000+ concurrent users with full observability.

---

## Technology Additions Per Sprint

| Sprint | New Technologies |
|--------|-----------------|
| 1 | EF Core, SQL Server/PostgreSQL, ASP.NET Identity, JWT |
| 2 | — (uses existing stack) |
| 3 | Background jobs (Hangfire or Quartz.NET) |
| 4 | QuestPDF or iTextSharp (certificate generation) |
| 5 | — (uses existing stack) |
| 6 | Blazor components (admin panel) or React SPA |
| 7 | ML.NET or rule engine for recommendations |
| 8 | Monaco Editor, Roslyn (code compilation) |
| 9 | SignalR, Web Push API |
| 10 | Redis, OpenTelemetry, Terraform, k6 |

---

## Database Schema (High-Level)

```mermaid
erDiagram
    User ||--o{ Progress : tracks
    User ||--o{ ExamAttempt : attempts
    User ||--o{ Bookmark : saves
    User ||--o{ Achievement : earns
    User ||--o{ Certificate : receives

    Topic ||--o{ Progress : "completed by"
    Topic ||--o{ Question : contains
    Topic ||--o{ Bookmark : "bookmarked in"

    Category ||--o{ Topic : contains
    Category ||--o{ Exam : has

    Exam ||--o{ Question : includes
    Exam ||--o{ ExamAttempt : "attempted in"

    ExamAttempt ||--o{ Answer : contains
    ExamAttempt ||--o| Certificate : generates

    LearningPath ||--o{ LearningPathTopic : includes
    LearningPathTopic ||--|| Topic : references
```

---

## Priority Legend
- **High** — Must have for the sprint goal
- **Medium** — Should have, improves UX significantly
- **Low** — Nice to have, can defer to next sprint

---

## How to Use This Plan
1. Pick a sprint to work on
2. Create a GitHub Project board for that sprint
3. Convert tasks to GitHub Issues
4. Work through issues one by one
5. Create PR per feature, merge to `main`
6. Tag a release at the end of each sprint (v1.0, v2.0, etc.)
