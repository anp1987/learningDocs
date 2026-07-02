# 🗓️ LearningDocs — Enterprise Sprint Plan

## Vision
Transform LearningDocs into a **full-featured AI-powered learning SaaS platform** where organizations can onboard teams, individuals can learn with AI assistance, attempt exams in a code playground, earn verifiable certificates, and compete on leaderboards — all backed by enterprise-grade architecture.

## Target: 18 Sprints → Production SaaS

```mermaid
gantt
    title LearningDocs Enterprise Roadmap
    dateFormat YYYY-MM
    section Foundation
        Sprint 1 - Clean Architecture     :2025-01, 1M
        Sprint 2 - Identity & Security    :2025-02, 1M
    section Core Platform
        Sprint 3 - Learning Platform      :2025-03, 1M
        Sprint 4 - AI Learning Assistant  :2025-04, 1M
        Sprint 5 - Exam Engine            :2025-05, 1M
        Sprint 6 - Code Playground        :2025-06, 1M
    section Advanced
        Sprint 7 - AI Interview Simulator :2025-07, 1M
        Sprint 8 - Certificates & Skills  :2025-08, 1M
        Sprint 9 - Organization & Multi-Tenant :2025-09, 1M
        Sprint 10 - Admin Portal          :2025-10, 1M
    section Scale
        Sprint 11 - Analytics & BI        :2025-11, 1M
        Sprint 12 - Notifications & Workflow :2025-12, 1M
        Sprint 13 - API Platform          :2026-01, 1M
        Sprint 14 - DevOps & Observability :2026-02, 1M
    section Commercial
        Sprint 15 - Marketplace & Billing :2026-03, 1M
        Sprint 16 - Mobile & PWA          :2026-04, 1M
        Sprint 17 - Performance at Scale  :2026-05, 1M
        Sprint 18 - Production Hardening  :2026-06, 1M
```

---

## Sprint 0 — Foundation (Current State ✅)
> What we have today

- [x] 318 topics across 20 categories
- [x] Razor Pages UI with Bootstrap 5
- [x] REST API with Swagger
- [x] Markdown-based content system
- [x] Health checks, Serilog, Docker, CI/CD
- [x] Search functionality
- [x] Solution restructured (`src/`, `tests/`, `docs/`)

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

## Sprint 1 — Clean Architecture & Foundation
> **Goal**: Proper layered architecture, database, base patterns

| # | Task | Priority |
|---|------|----------|
| 1.1 | Create `learningDocs.Domain` project (entities, interfaces, value objects) | High |
| 1.2 | Create `learningDocs.Application` project (CQRS, MediatR, DTOs) | High |
| 1.3 | Create `learningDocs.Infrastructure` project (EF Core, external services) | High |
| 1.4 | Add Entity Framework Core + PostgreSQL | High |
| 1.5 | Implement `BaseEntity` (Id, CreatedAt/By, UpdatedAt/By, soft delete) | High |
| 1.6 | Implement `IRepository<T>` + `IUnitOfWork` pattern | High |
| 1.7 | Implement audit trail interceptor (EF Core `SaveChangesInterceptor`) | High |
| 1.8 | Add custom exception hierarchy (`AppException` → `NotFoundException`, etc.) | High |
| 1.9 | Add FluentValidation for command/query validation | Medium |
| 1.10 | Add MediatR pipeline behaviors (logging, validation, performance) | Medium |
| 1.11 | Database migrations + seed data | High |
| 1.12 | Add `global.json`, `Directory.Build.props` per layer | Medium |

**Definition of Done**: Clean Architecture in place. All future features follow this structure.

**New Projects**:
```
src/
├── learningDocs.Domain/           ← Entities, interfaces, enums, exceptions
├── learningDocs.Application/      ← Commands, queries, DTOs, validators
├── learningDocs.Infrastructure/   ← EF Core, repos, external services
└── learningDocs.Web/              ← Razor Pages, API, DI wiring
```

---

## Sprint 2 — Identity & Security
> **Goal**: Enterprise-grade authentication with MFA, SSO, and session management

| # | Task | Priority |
|---|------|----------|
| 2.1 | ASP.NET Core Identity (register, login, logout) | High |
| 2.2 | JWT authentication for API + refresh token rotation | High |
| 2.3 | Role-based authorization (SuperAdmin, Admin, Instructor, Student, Guest) | High |
| 2.4 | Policy-based authorization with claims | High |
| 2.5 | Multi-Factor Authentication (MFA) — TOTP + email codes | High |
| 2.6 | Social login (Google, GitHub, Microsoft OAuth) | Medium |
| 2.7 | SSO support (SAML, OpenID Connect, Microsoft Entra ID) | Medium |
| 2.8 | Email verification + password reset flow | High |
| 2.9 | Password policy enforcement (complexity, history, expiry) | Medium |
| 2.10 | Login history + device management | Medium |
| 2.11 | Suspicious login detection (new device, new location) | Low |
| 2.12 | IP whitelist/blacklist | Low |
| 2.13 | Session management (concurrent session limit, force logout) | Medium |
| 2.14 | Account lockout after failed attempts | High |
| 2.15 | Security headers (CSP, HSTS, X-Frame-Options) | High |
| 2.16 | Rate limiting on auth endpoints | High |

**Definition of Done**: Users can register with MFA, login via OAuth/SSO, admins manage sessions.

---

## Sprint 3 — Learning Platform
> **Goal**: Progress tracking, bookmarks, notes, highlights, study tools

| # | Task | Priority |
|---|------|----------|
| 3.1 | "Mark as Complete" button on each topic | High |
| 3.2 | Progress bar per category (% completed) | High |
| 3.3 | Overall learning dashboard with stats | High |
| 3.4 | Bookmark/favorite topics | High |
| 3.5 | "Continue where you left off" feature | Medium |
| 3.6 | Private notes per topic (Markdown, auto-save) | High |
| 3.7 | Text highlighting (yellow, green, red) stored per user | Medium |
| 3.8 | Flashcard generation from topic content | Medium |
| 3.9 | Revision mode — spaced repetition reminders (7-day review) | Medium |
| 3.10 | Learning streak tracking (daily/weekly) | Medium |
| 3.11 | Pomodoro timer built-in (25min focus + break + analytics) | Low |
| 3.12 | Study planner (calendar, goals, deadlines) | Low |
| 3.13 | Time spent tracking per topic | Medium |
| 3.14 | Reading speed analytics | Low |
| 3.15 | Progress API endpoints | High |

**Definition of Done**: Users track progress, take notes, highlight text, and use study tools.

---

## Sprint 4 — AI Learning Assistant
> **Goal**: AI Tutor, code reviewer, resume analyzer, career advisor

| # | Task | Priority |
|---|------|----------|
| 4.1 | AI Tutor — chat interface per topic ("explain like I'm 10") | High |
| 4.2 | Context-aware AI (knows the topic content, user's level) | High |
| 4.3 | AI Code Reviewer — paste code, get feedback on: | High |
|     | • Best practices, security, performance, SOLID, clean code | |
| 4.4 | AI Quiz Generator — auto-generate MCQs from markdown content | High |
| 4.5 | AI Resume Analyzer — upload resume, compare against job roles | Medium |
|     | • Missing skills → learning path → topics to complete | |
| 4.6 | AI Career Advisor — generate 90-day roadmaps based on goals | Medium |
|     | • Current skills + target role → books, topics, projects | |
| 4.7 | AI-powered semantic search (embeddings-based) | High |
| 4.8 | Conversation history per user | Medium |
| 4.9 | AI token usage tracking and rate limiting | High |
| 4.10 | OpenAI / Azure OpenAI integration (pluggable LLM provider) | High |
| 4.11 | Prompt templates management | Medium |
| 4.12 | AI response caching (same questions → cached answers) | Medium |

**Architecture**:
```
User Question → API → Prompt Builder → LLM (OpenAI/Azure)
                         ↓
              Topic Context (RAG)
              User Level
              Conversation History
                         ↓
                    AI Response → Store → Return
```

**Definition of Done**: Users chat with AI tutor, get code reviewed, and receive career guidance.

---

## Sprint 5 — Exam Engine
> **Goal**: Full exam system with multiple question types, grading, and history

| # | Task | Priority |
|---|------|----------|
| 5.1 | Question model (MCQ, True/False, Multi-select, Fill-in-blank) | High |
| 5.2 | Question bank stored in DB with tagging | High |
| 5.3 | Exam configuration (time limit, passing score, randomization) | High |
| 5.4 | Exam attempt flow UI (question navigation, timer, submit) | High |
| 5.5 | Auto-grading engine for objective questions | High |
| 5.6 | Exam results page with correct/wrong breakdown | High |
| 5.7 | AI-generated questions from topic content (Sprint 4 integration) | High |
| 5.8 | Retry logic (max attempts, cooldown period) | Medium |
| 5.9 | Topic-level mini-quiz (5 questions after reading) | Medium |
| 5.10 | Category-level certification exam (20-50 questions) | Medium |
| 5.11 | Exam history and score trends | Medium |
| 5.12 | Anti-cheating (randomize order, no back navigation option) | Medium |
| 5.13 | Timed exam with auto-submit | Medium |
| 5.14 | Explanation shown after answering (learn from mistakes) | High |
| 5.15 | Practice mode vs Exam mode | Medium |
| 5.16 | Adaptive difficulty (harder questions if scoring well) | Low |

**Definition of Done**: Users attempt exams, see scores, review answers with explanations.

---

## Sprint 6 — Code Playground
> **Goal**: Interactive code execution within the platform

| # | Task | Priority |
|---|------|----------|
| 6.1 | Monaco editor integration (VS Code editor in browser) | High |
| 6.2 | C# code execution (sandboxed via Roslyn/Docker) | High |
| 6.3 | SQL query execution (against sample databases) | High |
| 6.4 | JavaScript/TypeScript execution (in-browser sandbox) | Medium |
| 6.5 | HTML/CSS live preview | Medium |
| 6.6 | Pre-defined coding challenges per topic | High |
| 6.7 | Test case validation (input → expected output) | High |
| 6.8 | Hints system (progressive hints for stuck users) | Medium |
| 6.9 | AI code review integration (from Sprint 4) | Medium |
| 6.10 | Code submission history | Medium |
| 6.11 | Leaderboard for coding challenges (speed + correctness) | Low |
| 6.12 | Template starter code per challenge | High |

**Definition of Done**: Users write and execute C#/SQL/JS code in-browser with test validation.

---

## Sprint 7 — AI Interview Simulator
> **Goal**: Realistic AI-powered mock interviews with scoring

| # | Task | Priority |
|---|------|----------|
| 7.1 | Interview session setup (topic, difficulty, question count) | High |
| 7.2 | AI asks questions conversationally | High |
| 7.3 | User answers (text or voice-to-text) | High |
| 7.4 | AI evaluates answers (correctness, depth, communication) | High |
| 7.5 | Scoring rubric (technical accuracy, completeness, clarity) | High |
| 7.6 | Interview report with strengths and weaknesses | High |
| 7.7 | Follow-up questions based on answers | Medium |
| 7.8 | System design interview mode (architecture questions) | Medium |
| 7.9 | Behavioral interview mode (STAR format) | Medium |
| 7.10 | Interview history and improvement tracking | Medium |
| 7.11 | Compare against "ideal answer" | Medium |
| 7.12 | Interview difficulty progression | Low |

**Definition of Done**: Users take realistic AI interviews, get scored, and see improvement areas.

---

## Sprint 8 — Certificates & Gamification
> **Goal**: Verifiable certificates, XP system, achievements, skill tree

| # | Task | Priority |
|---|------|----------|
| 8.1 | Certificate generation (PDF) on passing exam | High |
| 8.2 | QR code on certificate → public verification page | High |
| 8.3 | Blockchain hash for tamper-proof verification | Medium |
| 8.4 | Certificate expiry (re-certification required) | Medium |
| 8.5 | Employer verification portal | Low |
| 8.6 | LinkedIn-shareable certificate links | Medium |
| 8.7 | XP/points system (topics, exams, streaks, challenges) | High |
| 8.8 | Level progression (Beginner → Junior → Mid → Senior → Expert) | Medium |
| 8.9 | Achievement/badge system (50+ badges) | Medium |
| 8.10 | Skill tree visualization (unlock paths) | Medium |
| 8.11 | Daily missions + weekly/monthly challenges | Medium |
| 8.12 | Coins/currency + rewards marketplace | Low |
| 8.13 | Season pass (time-limited challenges) | Low |
| 8.14 | Global leaderboard (XP, topics, exams, streaks) | High |
| 8.15 | Category-wise leaderboard | Medium |
| 8.16 | Weekly/monthly leaderboard resets | Medium |

**Definition of Done**: Users earn verifiable certificates, XP, badges, and compete on leaderboards.

---

## Sprint 9 — Organization & Multi-Tenant
> **Goal**: Enterprise support — companies, teams, managers, SSO per org

| # | Task | Priority |
|---|------|----------|
| 9.1 | Organization entity (company, logo, domain, settings) | High |
| 9.2 | Multi-tenant data isolation (`TenantId` on all tables) | High |
| 9.3 | EF Core global query filters per tenant | High |
| 9.4 | Organization admin portal (separate from platform admin) | High |
| 9.5 | Department and team hierarchy | Medium |
| 9.6 | Manager → employee relationships | Medium |
| 9.7 | Invite users by email (assign role, temp password) | High |
| 9.8 | Bulk user import (CSV) | Medium |
| 9.9 | Team dashboard (manager view: progress, weak topics, time spent) | High |
| 9.10 | Organization-level learning paths (assign to teams) | Medium |
| 9.11 | Custom branding per organization (logo, colors) | Low |
| 9.12 | SSO configuration per organization (Entra ID, Okta, Google Workspace) | Medium |
| 9.13 | Organization billing and seat management | Medium |

**Definition of Done**: Companies can onboard, manage teams, and track employee learning progress.

---

## Sprint 10 — Admin Portal
> **Goal**: Full admin panel for platform and content management

| # | Task | Priority |
|---|------|----------|
| 10.1 | Admin dashboard (DAU, MAU, revenue, exam pass rates) | High |
| 10.2 | CRUD for topics from admin UI (rich editor) | High |
| 10.3 | Rich text editor with version history | High |
| 10.4 | Content approval workflow (draft → review → published) | Medium |
| 10.5 | Content rollback to previous versions | Medium |
| 10.6 | Publishing schedule (publish at future date) | Low |
| 10.7 | CRUD for exam questions from admin UI | High |
| 10.8 | Bulk import questions from CSV/JSON | Medium |
| 10.9 | User management (ban, role change, impersonate) | High |
| 10.10 | Audit log viewer (who changed what, when) | High |
| 10.11 | Feature flags management UI | Medium |
| 10.12 | Background jobs dashboard (Hangfire/Quartz) | Medium |
| 10.13 | System health dashboard | Medium |
| 10.14 | Content translation support (i18n) | Low |

**Definition of Done**: Admins manage all content, users, and system without touching code.

---

## Sprint 11 — Analytics & BI
> **Goal**: Deep learning analytics for users, managers, and platform admins

| # | Task | Priority |
|---|------|----------|
| 11.1 | User analytics dashboard (reading speed, attention, session time) | High |
| 11.2 | Best learning time detection (when user is most productive) | Medium |
| 11.3 | Weakest categories identification | High |
| 11.4 | Drop-off rate analysis (where users stop) | Medium |
| 11.5 | Exam analytics (avg scores, pass rates per topic, difficulty curve) | High |
| 11.6 | Organization analytics (team comparison, department progress) | High |
| 11.7 | Platform-wide analytics (DAU, MAU, retention, churn) | High |
| 11.8 | Conversion funnel (guest → registered → active → paying) | Medium |
| 11.9 | Revenue analytics (MRR, ARR, LTV, CAC) | Medium |
| 11.10 | Export reports (PDF, CSV, Excel) | Medium |
| 11.11 | Scheduled report delivery (email weekly digest) | Low |
| 11.12 | Custom dashboard builder (drag-and-drop widgets) | Low |

**Definition of Done**: Users see learning insights, managers see team analytics, admins see platform health.

---

## Sprint 12 — Notifications & Workflow Automation
> **Goal**: Multi-channel notifications and automated workflows

| # | Task | Priority |
|---|------|----------|
| 12.1 | SignalR real-time in-app notifications | High |
| 12.2 | Notification center (inbox with read/unread) | High |
| 12.3 | Email notifications (SendGrid/SES) | High |
| 12.4 | Push notifications (browser Web Push API) | Medium |
| 12.5 | Slack integration (post achievements to channel) | Medium |
| 12.6 | Microsoft Teams integration | Medium |
| 12.7 | Discord webhook integration | Low |
| 12.8 | SMS notifications (Twilio) | Low |
| 12.9 | Custom webhook support (for integrations) | Medium |
| 12.10 | Notification preferences per user (per channel, per type) | High |
| 12.11 | Workflow automation (if streak broken → reminder email) | Medium |
| 12.12 | Scheduled notifications (7-day review reminder) | Medium |
| 12.13 | Digest mode (batch notifications into daily/weekly summary) | Medium |

**Definition of Done**: Users receive contextual notifications across email, push, Slack, and Teams.

---

## Sprint 13 — API Platform
> **Goal**: Multi-protocol API with SDK, API keys, and developer portal

| # | Task | Priority |
|---|------|----------|
| 13.1 | REST API (existing) — finalize all endpoints | High |
| 13.2 | GraphQL API (Hot Chocolate) | High |
| 13.3 | gRPC services (for internal service-to-service) | Medium |
| 13.4 | API key management (create, revoke, scope) | High |
| 13.5 | API rate limiting (per key, per endpoint) | High |
| 13.6 | API versioning (v1, v2 coexistence) | High |
| 13.7 | Webhook system (subscribe to events) | Medium |
| 13.8 | OpenAPI spec generation + Postman collection export | High |
| 13.9 | Developer portal / API documentation site | Medium |
| 13.10 | SDK generation (.NET, JS/TS, Python) | Low |
| 13.11 | API usage analytics (calls per key, errors, latency) | Medium |
| 13.12 | API sandbox environment for developers | Low |

**Definition of Done**: Platform exposes REST + GraphQL + gRPC with rate limiting and API keys.

---

## Sprint 14 — DevOps & Observability
> **Goal**: Full observability stack, feature flags, resilience patterns

| # | Task | Priority |
|---|------|----------|
| 14.1 | OpenTelemetry integration (traces, metrics, logs) | High |
| 14.2 | Jaeger/Zipkin for distributed tracing | High |
| 14.3 | Prometheus metrics collection | High |
| 14.4 | Grafana dashboards (system + business metrics) | High |
| 14.5 | Seq / Elasticsearch for log aggregation | Medium |
| 14.6 | Feature flags (LaunchDarkly or custom) | High |
| 14.7 | Blue/Green deployment setup | Medium |
| 14.8 | Canary deployment support | Medium |
| 14.9 | Circuit breaker pattern (Polly) | High |
| 14.10 | Retry pattern with exponential backoff | High |
| 14.11 | Bulkhead pattern (isolate failures) | Medium |
| 14.12 | Dead letter queue for failed messages | Medium |
| 14.13 | Distributed cache (Redis) | High |
| 14.14 | Message queue (RabbitMQ/Azure Service Bus) | High |
| 14.15 | Distributed lock (Redis/PostgreSQL advisory) | Medium |
| 14.16 | Health dashboard (all services at a glance) | Medium |
| 14.17 | Background jobs dashboard (Hangfire) | Medium |

**Definition of Done**: Full observability with traces, metrics, logs. Resilience patterns in place.

---

## Sprint 15 — Marketplace & Billing
> **Goal**: SaaS monetization — plans, billing, marketplace

| # | Task | Priority |
|---|------|----------|
| 15.1 | Subscription plans (Free, Starter, Pro, Enterprise) | High |
| 15.2 | Stripe/Paddle payment integration | High |
| 15.3 | Plan feature gating (limit AI calls, exam attempts, etc.) | High |
| 15.4 | Usage-based billing (AI tokens, API calls) | Medium |
| 15.5 | Coupon/discount codes | Medium |
| 15.6 | Invoice generation (PDF) | Medium |
| 15.7 | Organization seat-based billing | Medium |
| 15.8 | Trial periods with auto-conversion | Medium |
| 15.9 | Marketplace: sell courses/learning paths | Low |
| 15.10 | Instructor revenue sharing | Low |
| 15.11 | Subscription lifecycle webhooks | Medium |
| 15.12 | Usage dashboard (how much of plan consumed) | Medium |

**Definition of Done**: Users subscribe to plans, pay via Stripe, see invoices. Feature gating active.

---

## Sprint 16 — Mobile & PWA
> **Goal**: Offline-capable mobile experience

| # | Task | Priority |
|---|------|----------|
| 16.1 | Progressive Web App (PWA) setup | High |
| 16.2 | Service worker for offline access | High |
| 16.3 | Offline topic reading (cached markdown) | High |
| 16.4 | Offline quiz attempt (sync when online) | Medium |
| 16.5 | Background sync for progress updates | Medium |
| 16.6 | Push notification support (mobile) | Medium |
| 16.7 | App install prompt (Add to Home Screen) | High |
| 16.8 | Responsive mobile-first UI redesign | High |
| 16.9 | Download topics for offline (selective sync) | Medium |
| 16.10 | Dark mode toggle | Medium |
| 16.11 | Touch-optimized exam interface | Medium |
| 16.12 | Mobile-optimized code playground | Low |

**Definition of Done**: Users install PWA, read topics offline, attempt quizzes, sync progress later.

---

## Sprint 17 — Performance & Scalability (100K+ Users)
> **Goal**: Handle 100K+ concurrent users with sub-200ms response times

| # | Task | Priority |
|---|------|----------|
| 17.1 | Redis caching layer (distributed cache) | High |
| 17.2 | CDN for static assets (CloudFront/Azure CDN) | High |
| 17.3 | Database read replicas | Medium |
| 17.4 | Connection pooling optimization | High |
| 17.5 | Response caching + ETag support | Medium |
| 17.6 | Database query optimization (indexes, query plans) | High |
| 17.7 | Horizontal scaling (stateless app, sticky sessions removed) | High |
| 17.8 | Load testing with k6 (establish baselines) | High |
| 17.9 | Auto-scaling configuration (ECS/Kubernetes HPA) | Medium |
| 17.10 | Database sharding strategy (if needed) | Low |
| 17.11 | Asset minification + bundling optimization | Medium |
| 17.12 | Lazy loading for heavy pages | Medium |
| 17.13 | API response pagination optimization | Medium |

**Definition of Done**: Platform handles 100K users, p95 < 200ms, auto-scales under load.

---

## Sprint 18 — Production Hardening & Compliance
> **Goal**: Production-ready with security audit, compliance, disaster recovery

| # | Task | Priority |
|---|------|----------|
| 18.1 | GDPR compliance (data export, right to erasure, consent) | High |
| 18.2 | SOC 2 readiness (audit logging, access control evidence) | Medium |
| 18.3 | Data encryption at rest (AES-256) | High |
| 18.4 | Data encryption in transit (TLS 1.3) | High |
| 18.5 | Automated backup + disaster recovery drills | High |
| 18.6 | Incident response playbook | High |
| 18.7 | Penetration testing + vulnerability scan | High |
| 18.8 | File virus scanning (uploaded content) | Medium |
| 18.9 | DDoS protection (WAF, rate limiting) | High |
| 18.10 | SLA/SLO documentation and monitoring | High |
| 18.11 | Dependency vulnerability scanning (Dependabot, Snyk) | High |
| 18.12 | Chaos engineering (fault injection testing) | Low |
| 18.13 | Multi-region deployment (failover) | Low |
| 18.14 | Compliance dashboard (show audit readiness) | Medium |

**Definition of Done**: Platform passes security audit, complies with GDPR, has DR plan tested.

---

## Technology Additions Per Sprint

| Sprint | New Technologies |
|--------|-----------------|
| 1 | EF Core, PostgreSQL, MediatR, FluentValidation |
| 2 | ASP.NET Identity, JWT, OAuth, TOTP (MFA) |
| 3 | — (uses existing stack) |
| 4 | OpenAI/Azure OpenAI, Semantic Kernel, Vector DB (embeddings) |
| 5 | Background jobs (Hangfire/Quartz.NET) |
| 6 | Monaco Editor, Roslyn (C# execution), Docker sandboxing |
| 7 | Speech-to-Text API (optional), LLM evaluation |
| 8 | QuestPDF (certificates), Blockchain hash verification |
| 9 | Multi-tenant middleware, tenant-aware DI |
| 10 | Rich text editor (TinyMCE/Tiptap), feature flag SDK |
| 11 | Chart.js/D3.js, data export libraries |
| 12 | SignalR, SendGrid/SES, Twilio, Slack SDK |
| 13 | Hot Chocolate (GraphQL), gRPC, API key middleware |
| 14 | OpenTelemetry, Jaeger, Prometheus, Grafana, Polly, RabbitMQ, Redis |
| 15 | Stripe SDK, webhook handling, invoice generation |
| 16 | Service Worker, Workbox (PWA), Background Sync API |
| 17 | k6/NBomber, CDN, auto-scaling config |
| 18 | WAF, Snyk/Dependabot, Chaos Monkey, Terraform |

---

## Database Schema (High-Level)

```mermaid
erDiagram
    Tenant ||--o{ User : belongs_to
    Tenant ||--o{ Organization : has

    Organization ||--o{ Department : contains
    Department ||--o{ Team : has
    Team ||--o{ User : members

    User ||--o{ Progress : tracks
    User ||--o{ ExamAttempt : attempts
    User ||--o{ Bookmark : saves
    User ||--o{ Note : writes
    User ||--o{ Highlight : marks
    User ||--o{ Achievement : earns
    User ||--o{ Certificate : receives
    User ||--o{ AIConversation : has
    User ||--o{ Subscription : subscribes

    Topic ||--o{ Progress : "completed by"
    Topic ||--o{ Question : contains
    Topic ||--o{ Bookmark : "bookmarked in"
    Topic ||--o{ Note : "notes on"
    Topic ||--o{ CodingChallenge : has

    Category ||--o{ Topic : contains
    Category ||--o{ Exam : has

    Exam ||--o{ Question : includes
    Exam ||--o{ ExamAttempt : "attempted in"

    ExamAttempt ||--o{ Answer : contains
    ExamAttempt ||--o| Certificate : generates

    LearningPath ||--o{ LearningPathTopic : includes
    LearningPathTopic ||--|| Topic : references

    AIConversation ||--o{ AIMessage : contains

    Subscription ||--|| Plan : uses
    Plan ||--o{ PlanFeature : includes

    AuditLog }|--|| User : performed_by
    Notification ||--|| User : sent_to
```

---

## Architecture Overview (Target State)

```mermaid
graph TB
    subgraph "Clients"
        WEB[Web Browser / PWA]
        MOB[Mobile App]
        SDK[API SDK]
    end

    subgraph "API Gateway"
        GW[Rate Limiting + Auth]
    end

    subgraph "Application Layer"
        REST[REST API]
        GQL[GraphQL]
        GRPC[gRPC]
        SIG[SignalR Hub]
    end

    subgraph "Domain Services"
        AUTH[Identity Service]
        LEARN[Learning Service]
        EXAM[Exam Engine]
        AI[AI Service]
        CODE[Code Playground]
        NOTIFY[Notification Service]
        BILL[Billing Service]
    end

    subgraph "Infrastructure"
        DB[(PostgreSQL)]
        REDIS[(Redis Cache)]
        MQ[RabbitMQ]
        BLOB[S3/Blob Storage]
        SEARCH[Elasticsearch]
    end

    subgraph "AI/ML"
        LLM[OpenAI / Azure OpenAI]
        EMB[Embeddings / Vector DB]
    end

    subgraph "Observability"
        OTEL[OpenTelemetry]
        JAEGER[Jaeger]
        GRAF[Grafana]
        PROM[Prometheus]
    end

    WEB --> GW
    MOB --> GW
    SDK --> GW
    GW --> REST
    GW --> GQL
    GW --> GRPC
    GW --> SIG

    REST --> AUTH
    REST --> LEARN
    REST --> EXAM
    REST --> AI
    REST --> CODE
    REST --> BILL

    AI --> LLM
    AI --> EMB
    LEARN --> DB
    LEARN --> REDIS
    EXAM --> DB
    NOTIFY --> MQ
    AUTH --> DB
    CODE --> BLOB
    LEARN --> SEARCH

    REST --> OTEL
    OTEL --> JAEGER
    OTEL --> PROM
    PROM --> GRAF
```

---

## Sprint Releases & Versioning

| Sprint | Version | Codename | Milestone |
|--------|---------|----------|-----------|
| 1-2 | v1.0 | **Foundation** | Clean arch + auth working |
| 3-4 | v2.0 | **Intelligence** | AI tutor + learning tools |
| 5-6 | v3.0 | **Assessment** | Exams + code playground |
| 7-8 | v4.0 | **Recognition** | Interviews + certificates |
| 9-10 | v5.0 | **Enterprise** | Multi-tenant + admin |
| 11-12 | v6.0 | **Engagement** | Analytics + notifications |
| 13-14 | v7.0 | **Platform** | API platform + observability |
| 15-16 | v8.0 | **Commercial** | Billing + mobile |
| 17-18 | v9.0 | **Scale** | Performance + compliance |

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
