# 📚 LearningDocs

[![CI/CD](https://github.com/anp1987/learningDocs/actions/workflows/ci.yml/badge.svg)](https://github.com/anp1987/learningDocs/actions/workflows/ci.yml)
[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4)](https://dotnet.microsoft.com/)
[![Docker](https://img.shields.io/badge/Docker-Ready-2496ED)](https://www.docker.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

A **modern, enterprise-grade learning roadmap application** built with ASP.NET Core 8.0. Designed to help developers track and organize their technical knowledge across multiple domains.

---

## ✨ Features

- **200+ curated learning topics** across 20 categories
- **Markdown-based content** — easy to maintain, no recompilation needed
- **REST API** with OpenAPI/Swagger documentation
- **Full-text search** across topics and categories
- **Responsive UI** with Bootstrap 5
- **Health checks** with detailed diagnostics
- **Structured logging** with Serilog
- **Docker support** for containerized deployment
- **CI/CD pipeline** with GitHub Actions

## 🏗️ Architecture

```mermaid
graph TB
    subgraph "Presentation Layer"
        RP[Razor Pages]
        API[Minimal API<br>/api/v1]
        SW[Swagger UI]
    end

    subgraph "Application Layer"
        REPO[ITopicRepository]
        CACHE[MemoryCache]
        HC[Health Checks]
    end

    subgraph "Data Layer"
        MD[Markdown Files<br>/Content]
        YAML[YAML Frontmatter]
        LEGACY[Hardcoded Data<br>Migration in progress]
    end

    subgraph "Cross-Cutting"
        LOG[Serilog]
        ERR[Exception Middleware]
        COMP[Response Compression]
    end

    RP --> REPO
    API --> REPO
    REPO --> CACHE
    CACHE --> MD
    CACHE --> LEGACY
    HC --> REPO
    SW --> API
```

## 🚀 Getting Started

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker](https://www.docker.com/) (optional)

### Run Locally

```bash
# Clone the repository
git clone https://github.com/anp1987/learningDocs.git
cd learningDocs

# Build and run
dotnet run

# Or with hot reload
dotnet watch run
```

The app will be available at `http://localhost:5132`

### Run with Docker

```bash
docker compose up --build
```

Access at `http://localhost:8080`

### Run Tests

```bash
dotnet test
```

## 📁 Project Structure

```
learningDocs/
├── src/
│   └── learningDocs.Web/          # ASP.NET Core Web Application
│       ├── ApiEndpoints.cs        # REST API (Minimal APIs)
│       ├── Program.cs             # App startup & DI
│       ├── Content/               # 📝 Markdown topic files
│       │   ├── architecture/
│       │   │   ├── _category.yml
│       │   │   └── monolith.md
│       │   └── programming-languages/
│       ├── Data/                  # Repository & data loading
│       │   ├── ITopicRepository.cs
│       │   ├── TopicRepository.cs
│       │   └── MarkdownContentLoader.cs
│       ├── Middleware/            # Custom middleware
│       ├── Models/                # Domain models
│       ├── Pages/                 # Razor Pages UI
│       │   └── Shared/
│       └── wwwroot/               # Static assets
├── tests/
│   └── learningDocs.Tests/        # xUnit test project
├── docs/                          # 📖 Documentation
│   ├── Product/
│   ├── Architecture/
│   ├── AWS/
│   ├── Security/
│   ├── Database/
│   ├── API/
│   ├── DevOps/
│   ├── ADR/
│   ├── Runbooks/
│   └── Roadmap/
├── learningDocs.sln               # Solution file
├── Directory.Build.props          # Shared build properties
├── global.json                    # SDK version pinning
├── Dockerfile                     # Multi-stage Docker build
└── docker-compose.yml             # Container orchestration
```

## 🔌 API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/v1/categories` | List all categories |
| GET | `/api/v1/categories/{slug}` | Get category with topics |
| GET | `/api/v1/categories/{cat}/topics/{topic}` | Get topic detail |
| GET | `/api/v1/search?q={query}` | Search topics |
| GET | `/health` | Health check status |
| GET | `/swagger` | API documentation (dev only) |

## 📝 Content Management

Topics are stored as **Markdown files with YAML frontmatter**:

```markdown
---
slug: microservices
title: Microservices
category: architecture
level: Essential
why: >
  Microservices enable independent deployment and scaling of services.
keyPoints:
  - Independent deployment
  - Database per service
interviewQuestions:
  - When would you choose microservices over a monolith?
---

<h5>Your HTML content here</h5>
```

See [Content/README.md](Content/README.md) for the full migration guide.

## 🛠️ Tech Stack

| Layer | Technology |
|-------|-----------|
| Framework | ASP.NET Core 8.0 |
| UI | Razor Pages + Bootstrap 5 |
| API | Minimal APIs + Swagger |
| Logging | Serilog (Console + File) |
| Content | YAML + Markdown (YamlDotNet) |
| Testing | xUnit + FluentAssertions |
| CI/CD | GitHub Actions |
| Container | Docker + docker-compose |

## 📄 License

This project is licensed under the MIT License — see the [LICENSE](LICENSE) file for details.

---

⭐ **If you find this useful, please star the repository!**
├── Program.cs       # Application entry point
├── appsettings.json # Configuration
└── learningDocs.csproj
```
