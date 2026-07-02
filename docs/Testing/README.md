# Testing Documentation

## Overview
Testing strategy, guidelines, and test plan for all layers of the application.

## Contents

| Document | Description |
|----------|-------------|
| [Testing-Strategy.md](Testing-Strategy.md) | Overall testing approach |
| [Unit-Tests.md](Unit-Tests.md) | Unit testing guidelines and patterns |
| [Integration-Tests.md](Integration-Tests.md) | API and database integration tests |
| [E2E-Tests.md](E2E-Tests.md) | End-to-end test scenarios |
| [Load-Tests.md](Load-Tests.md) | Performance testing approach |
| [Test-Data.md](Test-Data.md) | Test data management |

---

## Testing Pyramid

```
        /  E2E  \          ← Few, slow, high confidence
       / Integration \      ← Moderate, API + DB
      /   Unit Tests   \    ← Many, fast, isolated
```

## Coverage Targets

| Layer | Target | Tool |
|-------|--------|------|
| Domain/Business Logic | 90% | xUnit + Moq |
| Application Services | 80% | xUnit + Moq |
| API Endpoints | 100% of happy paths | WebApplicationFactory |
| Critical User Flows | Top 10 flows | Playwright |

## Test Naming Convention

```
MethodName_Scenario_ExpectedResult

Examples:
- GetCategory_WithValidSlug_ShouldReturnCategory
- AttemptExam_WhenTimeExpired_ShouldAutoSubmit
- Login_WithInvalidPassword_ShouldReturn401
```
