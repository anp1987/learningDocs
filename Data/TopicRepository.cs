using learningDocs.Models;

namespace learningDocs.Data;

public class TopicRepository : ITopicRepository
{
    private readonly List<Category> _categories;

    public TopicRepository()
    {
        _categories = BuildCategories();

        // First: enrich from hardcoded content (legacy — remove as you migrate)
        TopicContent.EnrichAll(_categories);

        // Second: override with markdown files (new approach)
        var contentRoot = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Content");
        if (!Directory.Exists(contentRoot))
            contentRoot = Path.Combine(Directory.GetCurrentDirectory(), "Content");
        var loader = new MarkdownContentLoader(contentRoot);
        loader.EnrichCategories(_categories);
    }

    public IReadOnlyList<Category> GetAllCategories() => _categories;

    public Category? GetCategory(string slug) =>
        _categories.FirstOrDefault(c => c.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));

    public Topic? GetTopic(string categorySlug, string topicSlug) =>
        GetCategory(categorySlug)?.Groups
            .SelectMany(g => g.Topics)
            .FirstOrDefault(t => t.Slug.Equals(topicSlug, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<Topic> SearchTopics(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return Array.Empty<Topic>();
        var q = query.Trim();
        return _categories
            .SelectMany(c => c.Groups.SelectMany(g => g.Topics))
            .Where(t => t.Title.Contains(q, StringComparison.OrdinalIgnoreCase)
                     || t.Why.Contains(q, StringComparison.OrdinalIgnoreCase)
                     || t.When.Contains(q, StringComparison.OrdinalIgnoreCase)
                     || t.KeyPoints.Any(kp => kp.Contains(q, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }

    public IReadOnlyList<Category> SearchCategories(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return Array.Empty<Category>();
        var q = query.Trim();
        return _categories
            .Where(c => c.Title.Contains(q, StringComparison.OrdinalIgnoreCase)
                     || c.Description.Contains(q, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    // ─────────────────────────────────────────────────────────────────
    //  All 20 categories with topics
    // ─────────────────────────────────────────────────────────────────
    private static List<Category> BuildCategories() => new()
    {
        // ── 1. Programming Languages ─────────────────────────────────
        new Category
        {
            Order = 1, Slug = "programming-languages", Title = "Programming Languages",
            Icon = "💻", Description = "The languages you should know at various depths — from mastery to familiarity.",
            Groups = new()
            {
                new TopicGroup { Name = "Master", Topics = new()
                {
                    T("csharp", "C#", "programming-languages", "Master",
                      "C# is the backbone of the .NET ecosystem. As your primary language, deep mastery lets you write performant, type-safe, enterprise-grade applications.",
                      "Every day — it's your main language for backend, APIs, desktop, and cloud applications.",
                      new() { "Type system and generics", "async/await and Task-based patterns", "LINQ", "Pattern matching", "Records and value types", "Source generators" }),
                    T("sql", "SQL", "programming-languages", "Master",
                      "SQL is the universal language for relational databases. Every backend developer must write, read, and optimise queries.",
                      "Whenever you interact with relational data — schema design, querying, reporting, migrations.",
                      new() { "DDL and DML", "Joins and subqueries", "Window functions", "Indexing strategies", "Query execution plans", "Stored procedures and CTEs" }),
                    T("javascript", "JavaScript", "programming-languages", "Master",
                      "JavaScript runs in every browser and powers frontend frameworks. Full-stack developers need deep fluency.",
                      "Frontend development, browser scripting, Node.js backends, and serverless functions.",
                      new() { "ES6+ features", "Closures and prototypes", "Event loop and async patterns", "DOM manipulation", "Module systems", "Error handling" }),
                    T("typescript", "TypeScript", "programming-languages", "Master",
                      "TypeScript adds static typing to JavaScript, catching bugs at compile time and improving developer experience.",
                      "Any serious frontend/full-stack project — React, Angular, Node.js APIs.",
                      new() { "Type annotations and inference", "Interfaces and generics", "Union and intersection types", "Decorators", "Type guards", "Module resolution" }),
                }},
                new TopicGroup { Name = "Working Knowledge", Topics = new()
                {
                    T("python", "Python", "programming-languages", "Working Knowledge",
                      "Python dominates data science, scripting, AI/ML, and automation. Understanding it opens doors to vast ecosystems.",
                      "Scripting, AI/ML pipelines, data analysis, automation, and prototyping.",
                      new() { "Core syntax and data structures", "Virtual environments", "pip and package management", "List comprehensions", "File I/O", "Popular libraries (requests, pandas)" }),
                    T("java", "Java", "programming-languages", "Working Knowledge",
                      "Java powers massive enterprise systems worldwide. Many architectural patterns and frameworks originated here.",
                      "Enterprise integrations, Android development, understanding legacy systems.",
                      new() { "OOP fundamentals", "JVM architecture", "Spring Boot basics", "Maven/Gradle", "Generics", "Concurrency" }),
                    T("go", "Go", "programming-languages", "Working Knowledge",
                      "Go excels at building fast, concurrent microservices with minimal overhead. Cloud-native tools (Docker, Kubernetes) are written in Go.",
                      "Building high-performance microservices, CLI tools, and cloud-native applications.",
                      new() { "Goroutines and channels", "Interfaces", "Error handling patterns", "Standard library", "Cross-compilation", "Minimal runtime" }),
                }},
                new TopicGroup { Name = "Familiarity", Topics = new()
                {
                    T("rust", "Rust", "programming-languages", "Familiarity",
                      "Rust guarantees memory safety without a garbage collector. It's increasingly used for systems programming and performance-critical services.",
                      "When you need maximum performance with safety guarantees — systems programming, WebAssembly.",
                      new() { "Ownership and borrowing", "Pattern matching", "Traits", "Cargo package manager", "Zero-cost abstractions", "Concurrency safety" }),
                    T("kotlin", "Kotlin", "programming-languages", "Familiarity",
                      "Kotlin is a modern JVM language with concise syntax. It's the preferred language for Android development.",
                      "Android development, JVM projects wanting cleaner syntax than Java.",
                      new() { "Null safety", "Data classes", "Coroutines", "Extension functions", "Sealed classes", "Java interop" }),
                    T("swift", "Swift", "programming-languages", "Familiarity",
                      "Swift is Apple's language for iOS/macOS development. Understanding it helps when building cross-platform products.",
                      "iOS/macOS application development.",
                      new() { "Optionals", "Protocols", "Closures", "SwiftUI basics", "Memory management (ARC)", "Package manager" }),
                    T("cpp", "C++", "programming-languages", "Familiarity",
                      "C++ powers game engines, OS kernels, and high-frequency trading systems. Understanding it deepens your knowledge of how computers work.",
                      "Performance-critical applications, game development, embedded systems.",
                      new() { "Pointers and memory management", "RAII", "Templates", "STL", "Move semantics", "Multithreading" }),
                    T("php", "PHP", "programming-languages", "Familiarity",
                      "PHP still powers a huge portion of the web (WordPress, Laravel). Many legacy systems run on PHP.",
                      "Maintaining existing PHP applications, WordPress customization.",
                      new() { "Basic syntax", "Laravel framework", "Composer", "PDO for databases", "Session handling", "Modern PHP 8 features" }),
                    T("nodejs", "Node.js", "programming-languages", "Familiarity",
                      "Node.js lets you run JavaScript on the server. It's excellent for I/O-heavy applications and real-time systems.",
                      "Building lightweight APIs, real-time apps with WebSockets, serverless functions.",
                      new() { "Event loop", "Express/Fastify", "npm ecosystem", "Streams", "Cluster module", "CommonJS vs ESM" }),
                }},
            }
        },

        // ── 2. .NET Ecosystem ────────────────────────────────────────
        new Category
        {
            Order = 2, Slug = "dotnet-ecosystem", Title = ".NET Ecosystem",
            Icon = "🔷", Description = "Deep knowledge of the .NET runtime, ASP.NET Core, and data access — your primary technology stack.",
            Groups = new()
            {
                new TopicGroup { Name = "Runtime", Topics = new()
                {
                    T("clr", "CLR", "dotnet-ecosystem", "Essential",
                      "The Common Language Runtime is the execution engine for .NET. Understanding it helps you debug, optimise, and understand how your code actually runs.",
                      "Performance tuning, debugging memory issues, understanding assembly loading.",
                      new() { "Managed execution", "Type system", "Assembly loading", "AppDomains vs AssemblyLoadContext", "Exception handling internals", "Interop with native code" }),
                    T("jit", "JIT Compilation", "dotnet-ecosystem", "Essential",
                      "Just-In-Time compilation converts IL to native code at runtime. Understanding JIT helps you write code the compiler can optimise.",
                      "Performance-sensitive code, understanding startup time, tiered compilation.",
                      new() { "Tiered compilation", "ReadyToRun (R2R)", "Inlining", "Loop optimisations", "De-virtualisation", "PGO (Profile-Guided Optimisation)" }),
                    T("aot", "AOT Compilation", "dotnet-ecosystem", "Essential",
                      "Ahead-of-Time compilation produces native binaries without the JIT. Critical for cloud-native apps wanting fast startup.",
                      "Serverless/Lambda functions, containers, trimmed self-contained apps.",
                      new() { "Native AOT", "Trimming", "Single-file publish", "Limitations with reflection", "Source generators as alternative", "Startup time benefits" }),
                    T("gc", "Garbage Collection", "dotnet-ecosystem", "Essential",
                      "The GC automatically manages memory. Understanding it prevents memory leaks and helps tune performance for high-throughput apps.",
                      "When you see memory pressure, large object heap fragmentation, or GC pauses in production.",
                      new() { "Generational GC (Gen0/1/2)", "Large Object Heap", "Server vs Workstation GC", "Pinning", "Finalizers vs IDisposable", "GC tuning knobs" }),
                    T("memory-management", "Memory Management", "dotnet-ecosystem", "Essential",
                      "Beyond GC — understanding stack vs heap, value types vs reference types, and Span<T> prevents unnecessary allocations.",
                      "Optimising hot paths, reducing allocations in APIs handling thousands of requests/sec.",
                      new() { "Stack vs Heap", "Value types vs Reference types", "Boxing/unboxing", "ArrayPool and MemoryPool", "Unsafe code", "Memory<T> and Span<T>" }),
                    T("assemblies", "Assemblies", "dotnet-ecosystem", "Essential",
                      "Assemblies are the deployment units of .NET. Understanding them is key for modular architecture and plugin systems.",
                      "Building modular applications, understanding dependency resolution, plugin architectures.",
                      new() { "DLLs and EXEs", "Strong naming", "Assembly versioning", "AssemblyLoadContext", "Metadata and manifests", "InternalsVisibleTo" }),
                    T("reflection", "Reflection", "dotnet-ecosystem", "Essential",
                      "Reflection inspects and invokes types at runtime. Powerful but expensive — know when to use it and when to prefer source generators.",
                      "Building frameworks, serialization, dependency injection containers, testing utilities.",
                      new() { "Type inspection", "Dynamic invocation", "Attributes", "Performance costs", "Emit and dynamic methods", "Alternatives: source generators" }),
                    T("source-generators", "Source Generators", "dotnet-ecosystem", "Essential",
                      "Source generators produce C# code at compile time, replacing many reflection scenarios with zero-runtime-cost alternatives.",
                      "Reducing startup cost, AOT compatibility, generating boilerplate (DTOs, mappings, validators).",
                      new() { "ISourceGenerator vs IIncrementalGenerator", "Syntax trees", "Semantic model", "Emitting source", "Debugging generators", "Real-world uses (System.Text.Json, Mapperly)" }),
                    T("span-t", "Span<T>", "dotnet-ecosystem", "Essential",
                      "Span<T> enables high-performance, allocation-free slicing of arrays and memory. Essential for parsing and data processing.",
                      "Parsing protocols, processing large data buffers, avoiding array copies in hot paths.",
                      new() { "Stack-only constraint", "ReadOnlySpan<T>", "Slicing without allocation", "String processing", "Interop with native memory", "Limitations (can't be stored on heap)" }),
                    T("async-await-internals", "async/await Internals", "dotnet-ecosystem", "Essential",
                      "Understanding the state machine behind async/await helps you avoid pitfalls like deadlocks, ConfigureAwait issues, and thread-pool starvation.",
                      "Any async code — web APIs, I/O operations, background processing.",
                      new() { "State machine generation", "SynchronizationContext", "ConfigureAwait", "ValueTask vs Task", "Thread pool mechanics", "Avoiding async pitfalls" }),
                }},
                new TopicGroup { Name = "ASP.NET Core", Topics = new()
                {
                    T("mvc", "MVC", "dotnet-ecosystem", "Essential",
                      "Model-View-Controller is the foundational pattern for ASP.NET web apps. Understanding MVC is prerequisite for all ASP.NET Core development.",
                      "Building web applications with structured separation of concerns.",
                      new() { "Controllers and actions", "Views and Razor syntax", "Model binding", "Routing", "Areas", "View components" }),
                    T("razor-pages", "Razor Pages", "dotnet-ecosystem", "Essential",
                      "Razor Pages simplifies page-focused scenarios with a page-based programming model. Less ceremony than MVC for CRUD-style apps.",
                      "Building page-focused web UIs, admin panels, form-heavy applications.",
                      new() { "PageModel pattern", "Handlers (OnGet, OnPost)", "Tag helpers", "Partial views", "Sections", "Page filters" }),
                    T("minimal-apis", "Minimal APIs", "dotnet-ecosystem", "Essential",
                      "Minimal APIs reduce boilerplate for HTTP services. Ideal for microservices and lightweight endpoints.",
                      "Microservices, serverless functions, simple API endpoints without controller overhead.",
                      new() { "MapGet/MapPost patterns", "Route groups", "Filters", "Parameter binding", "OpenAPI integration", "Endpoint metadata" }),
                    T("web-api", "Web API", "dotnet-ecosystem", "Essential",
                      "ASP.NET Core Web API is the standard for building RESTful HTTP services consumed by SPAs, mobile apps, and other services.",
                      "Any project exposing HTTP APIs — the most common ASP.NET Core workload.",
                      new() { "Content negotiation", "Action results", "Model validation", "API versioning", "Problem Details (RFC 7807)", "Rate limiting" }),
                    T("middleware", "Middleware", "dotnet-ecosystem", "Essential",
                      "Middleware forms the HTTP request pipeline. Every request passes through middleware for logging, auth, error handling, etc.",
                      "Adding cross-cutting concerns — authentication, logging, CORS, exception handling, custom headers.",
                      new() { "Request pipeline", "Use/Map/Run", "Order matters", "Custom middleware", "Short-circuiting", "Branching with Map" }),
                    T("dependency-injection", "Dependency Injection", "dotnet-ecosystem", "Essential",
                      "DI is built into ASP.NET Core. It enables loose coupling, testability, and clean architecture.",
                      "Every ASP.NET Core application — it's the default way to manage service lifetimes and dependencies.",
                      new() { "Service lifetimes (Transient/Scoped/Singleton)", "Constructor injection", "IServiceProvider", "Keyed services (.NET 8)", "Options pattern", "Service descriptors" }),
                    T("filters", "Filters", "dotnet-ecosystem", "Essential",
                      "Filters run code before/after action execution — for authorization, validation, caching, exception handling.",
                      "Cross-cutting concerns at the action level — logging, validation, response caching.",
                      new() { "Authorization filters", "Action filters", "Exception filters", "Result filters", "Resource filters", "Filter ordering" }),
                    T("model-binding", "Model Binding", "dotnet-ecosystem", "Essential",
                      "Model binding maps HTTP request data to C# objects. Understanding it prevents subtle bugs with form posts and API payloads.",
                      "Handling form submissions, query strings, route parameters, and JSON bodies.",
                      new() { "Sources (body, query, route, header)", "[FromBody] vs [FromQuery]", "Custom model binders", "Validation attributes", "Complex type binding", "Collections and dictionaries" }),
                    T("validation", "Validation", "dotnet-ecosystem", "Essential",
                      "Server-side validation is your last line of defence. Never trust client input.",
                      "Every form submission and API endpoint — always validate on the server.",
                      new() { "Data annotations", "FluentValidation", "ModelState", "Custom validators", "Client-side + server-side", "Problem Details for API errors" }),
                    T("authentication", "Authentication", "dotnet-ecosystem", "Essential",
                      "Authentication verifies who the user is. ASP.NET Core supports cookies, JWT, OAuth, OpenID Connect, and more.",
                      "Any application that has users — login, registration, token management.",
                      new() { "Cookie authentication", "JWT Bearer", "OAuth 2.0 flows", "Identity framework", "External providers (Google, Azure AD)", "Multi-factor authentication" }),
                    T("authorization", "Authorization", "dotnet-ecosystem", "Essential",
                      "Authorization determines what an authenticated user can do. Policies and roles control access to resources.",
                      "Controlling access — admin panels, role-based features, resource-level permissions.",
                      new() { "Role-based (RBAC)", "Policy-based", "Claims-based", "Resource-based", "[Authorize] attribute", "Custom authorization handlers" }),
                    T("signalr", "SignalR", "dotnet-ecosystem", "Essential",
                      "SignalR enables real-time, bidirectional communication between server and clients over WebSockets.",
                      "Chat applications, live dashboards, notifications, real-time collaboration features.",
                      new() { "Hubs and clients", "Groups", "Streaming", "Strongly-typed hubs", "Scale-out with Redis backplane", "Authentication in SignalR" }),
                    T("grpc", "gRPC", "dotnet-ecosystem", "Essential",
                      "gRPC is a high-performance RPC framework using Protocol Buffers. Ideal for service-to-service communication.",
                      "Internal microservice communication where performance and strong contracts matter.",
                      new() { "Protocol Buffers (protobuf)", "Unary and streaming calls", "Deadlines and cancellation", "Interceptors", "Code generation", "gRPC-Web for browsers" }),
                    T("health-checks", "Health Checks", "dotnet-ecosystem", "Essential",
                      "Health checks let load balancers and orchestrators know if your service is alive and ready to handle traffic.",
                      "Any production deployment — Kubernetes liveness/readiness probes, load balancer health checks.",
                      new() { "IHealthCheck interface", "Liveness vs Readiness", "Database health checks", "Custom health checks", "Health check UI", "Publishing results" }),
                    T("hosted-services", "Hosted Services", "dotnet-ecosystem", "Essential",
                      "Hosted services run background tasks within your ASP.NET Core app — queues, timers, long-running processes.",
                      "Background job processing, scheduled tasks, queue consumers, warmup routines.",
                      new() { "IHostedService", "BackgroundService", "Timed background tasks", "Queue-based processing", "Graceful shutdown", "Scoped services in background tasks" }),
                }},
                new TopicGroup { Name = "Data Access", Topics = new()
                {
                    T("ef-core", "EF Core", "dotnet-ecosystem", "Essential",
                      "Entity Framework Core is the default ORM for .NET. It handles database interactions with LINQ and change tracking.",
                      "Most .NET projects — CRUD operations, complex queries, database migrations.",
                      new() { "DbContext and DbSet", "Migrations", "Change tracking", "Lazy vs Eager loading", "Query filters", "Interceptors" }),
                    T("dapper", "Dapper", "dotnet-ecosystem", "Essential",
                      "Dapper is a micro-ORM for when you need raw SQL performance without EF Core's overhead.",
                      "Performance-critical queries, reporting, complex SQL that doesn't map well to LINQ.",
                      new() { "Query and Execute", "Multi-mapping", "Stored procedures", "Bulk operations", "Transaction support", "When to choose over EF Core" }),
                    T("linq", "LINQ", "dotnet-ecosystem", "Essential",
                      "LINQ provides a unified query syntax for collections, databases, XML, and more. It's fundamental to C# development.",
                      "Every day — filtering, projecting, grouping, and transforming data.",
                      new() { "Method syntax vs Query syntax", "Deferred execution", "IQueryable vs IEnumerable", "Expression trees", "Custom LINQ providers", "Performance considerations" }),
                    T("transactions", "Transactions", "dotnet-ecosystem", "Essential",
                      "Transactions ensure atomicity — all operations succeed or none do. Critical for data integrity.",
                      "Any multi-step database operation that must be atomic — payments, transfers, order processing.",
                      new() { "ACID properties", "TransactionScope", "DbContext transactions", "Distributed transactions", "Savepoints", "Isolation levels" }),
                    T("connection-pooling", "Connection Pooling", "dotnet-ecosystem", "Essential",
                      "Connection pooling reuses database connections, dramatically reducing overhead in high-traffic applications.",
                      "Every production database application — misconfigured pooling causes outages.",
                      new() { "How pooling works", "Min/Max pool size", "Connection lifetime", "Pool exhaustion", "Monitoring pool usage", "Npgsql vs SqlClient pooling" }),
                    T("bulk-operations", "Bulk Operations", "dotnet-ecosystem", "Essential",
                      "Bulk operations insert/update thousands of rows efficiently instead of one-by-one, saving orders of magnitude in time.",
                      "Data imports, batch processing, ETL pipelines, seeding large datasets.",
                      new() { "EF Core bulk extensions", "SqlBulkCopy", "MERGE statements", "Batch size tuning", "Memory considerations", "Third-party libraries (EFCore.BulkExtensions)" }),
                    T("migrations", "Migrations", "dotnet-ecosystem", "Essential",
                      "Migrations version your database schema alongside your code. They enable safe, repeatable deployments.",
                      "Every database change — adding columns, creating tables, modifying indexes.",
                      new() { "Add/Remove migration", "Apply in CI/CD", "Data migrations", "Rollback strategies", "Idempotent scripts", "Multi-environment handling" }),
                }},
            }
        },

        // ── 3. Architecture ──────────────────────────────────────────
        new Category
        {
            Order = 3, Slug = "architecture", Title = "Architecture",
            Icon = "🏗️", Description = "Architectural styles and design patterns that shape how enterprise systems are structured.",
            Groups = new()
            {
                new TopicGroup { Name = "Essential Styles", Topics = new()
                {
                    T("monolith", "Monolith", "architecture", "Essential",
                      "A single deployable unit containing all functionality. Still the right choice for most startups and small teams.",
                      "Starting new projects, small teams, when simplicity outweighs distribution complexity.",
                      new() { "Single deployable", "Shared database", "Simpler debugging", "Lower operational cost", "When to outgrow it", "Modular monolith as middle ground" }),
                    T("modular-monolith", "Modular Monolith", "architecture", "Essential",
                      "A monolith with clear module boundaries. Gets 80% of microservice benefits without the operational complexity.",
                      "When a monolith grows but microservices are overkill — the sweet spot for most teams.",
                      new() { "Module boundaries", "Internal communication", "Shared kernel", "Independent data stores per module", "Path to microservices", "Vertical slices" }),
                    T("microservices", "Microservices", "architecture", "Essential",
                      "Independently deployable services communicating over the network. Maximum flexibility but maximum operational complexity.",
                      "Large teams, independent scaling needs, polyglot requirements, when organisational structure demands it.",
                      new() { "Service boundaries", "Independent deployment", "Data ownership", "Inter-service communication", "Service mesh", "Organisational alignment (Conway's Law)" }),
                    T("soa", "SOA (Service-Oriented Architecture)", "architecture", "Essential",
                      "SOA organises capabilities into reusable services with enterprise-wide contracts. The predecessor to microservices.",
                      "Enterprise integration, understanding legacy systems that use ESBs and SOAP.",
                      new() { "Service contracts", "Enterprise Service Bus", "SOAP/WSDL", "Service registry", "Loose coupling", "Reusability" }),
                    T("event-driven", "Event-Driven Architecture", "architecture", "Essential",
                      "Systems communicate through events, enabling loose coupling and reactive behaviour. Essential for scalable distributed systems.",
                      "Asynchronous workflows, audit trails, decoupled services, real-time processing.",
                      new() { "Event producers and consumers", "Event brokers", "Event sourcing", "CQRS", "Eventual consistency", "Choreography vs Orchestration" }),
                    T("serverless", "Serverless", "architecture", "Essential",
                      "Run code without managing servers — the cloud provider handles scaling and infrastructure.",
                      "Event-driven workloads, variable traffic, functions that run infrequently, cost-sensitive projects.",
                      new() { "Functions as a Service (Lambda)", "Cold starts", "Pay-per-invocation", "State management", "Limitations", "When NOT to go serverless" }),
                    T("clean-architecture", "Clean Architecture", "architecture", "Essential",
                      "Dependency rules ensure business logic is independent of frameworks, UI, and databases. The most recommended architecture for .NET.",
                      "Enterprise applications where business rules must be framework-agnostic and testable.",
                      new() { "Dependency rule (inward)", "Entities and Use Cases", "Interface adapters", "Frameworks as plugins", "Testability", "Common .NET project structure" }),
                    T("onion-architecture", "Onion Architecture", "architecture", "Essential",
                      "Similar to Clean Architecture — domain at the centre, infrastructure at the edges. Popularised in the .NET world.",
                      "When building domain-heavy applications with clear separation of concerns.",
                      new() { "Concentric layers", "Domain model at centre", "Infrastructure at edge", "Dependency inversion", "vs Clean Architecture", "vs Hexagonal" }),
                    T("hexagonal-architecture", "Hexagonal Architecture", "architecture", "Essential",
                      "Also called Ports and Adapters — the application core defines ports, external systems implement adapters.",
                      "When you want to swap infrastructure (database, message broker) without touching business logic.",
                      new() { "Ports (interfaces)", "Adapters (implementations)", "Primary vs Secondary ports", "Technology independence", "Testing with fake adapters", "Alistair Cockburn's original concept" }),
                    T("layered-architecture", "Layered Architecture", "architecture", "Essential",
                      "The classic approach — Presentation → Business Logic → Data Access. Simple to understand but can lead to tight coupling.",
                      "Simple applications, team ramp-up, when Clean/Onion is overkill.",
                      new() { "Presentation layer", "Business logic layer", "Data access layer", "Strict vs relaxed layering", "Cross-cutting concerns", "Limitations" }),
                }},
                new TopicGroup { Name = "Design Patterns", Topics = new()
                {
                    T("ddd", "Domain-Driven Design (DDD)", "architecture", "Essential",
                      "DDD aligns code with business language. Bounded Contexts, Aggregates, and Entities model complex business domains.",
                      "Complex business domains where the language of the business must be reflected in code.",
                      new() { "Ubiquitous language", "Bounded Context", "Aggregates and Entities", "Value Objects", "Domain Events", "Anti-corruption Layer" }),
                    T("cqrs", "CQRS", "architecture", "Essential",
                      "Command Query Responsibility Segregation separates read and write models. Enables independent scaling and optimisation.",
                      "Read-heavy applications, complex domains, event sourcing, separate read/write databases.",
                      new() { "Commands vs Queries", "Separate read/write models", "MediatR implementation", "Event sourcing companion", "Eventual consistency", "When it's overkill" }),
                    T("event-sourcing", "Event Sourcing", "architecture", "Essential",
                      "Store every state change as an immutable event. Enables full audit trail and temporal queries.",
                      "Financial systems, audit-critical domains, when you need to reconstruct state at any point in time.",
                      new() { "Events as source of truth", "Event store", "Projections", "Snapshots", "Replaying events", "Challenges (versioning, GDPR)" }),
                    T("saga-pattern", "Saga Pattern", "architecture", "Essential",
                      "Manages distributed transactions across microservices through a sequence of local transactions with compensating actions.",
                      "Multi-service workflows — order processing, payment + inventory + shipping coordination.",
                      new() { "Choreography-based saga", "Orchestration-based saga", "Compensating transactions", "Timeout handling", "Saga state machine", "Failure scenarios" }),
                    T("outbox-pattern", "Outbox Pattern", "architecture", "Essential",
                      "Guarantees that database changes and message publishing happen atomically — prevents lost messages.",
                      "When you need reliable messaging alongside database transactions in distributed systems.",
                      new() { "Transactional outbox", "Polling publisher", "CDC-based (Debezium)", "Idempotent consumers", "Ordering guarantees", "Implementation with EF Core" }),
                    T("repository-pattern", "Repository Pattern", "architecture", "Essential",
                      "Abstracts data access behind a collection-like interface. Enables testability and swappable data stores.",
                      "When you want to isolate data access logic and make it testable with mocks.",
                      new() { "Generic vs specific repositories", "Unit of Work companion", "EF Core as repository", "When NOT to use", "Specification pattern", "Testing benefits" }),
                    T("unit-of-work", "Unit of Work", "architecture", "Essential",
                      "Tracks changes across multiple repositories and commits them as a single transaction.",
                      "When multiple repositories must participate in a single database transaction.",
                      new() { "Change tracking", "Single SaveChanges", "EF Core DbContext as UoW", "Transaction boundaries", "Rollback semantics", "Relationship with Repository pattern" }),
                    T("specification-pattern", "Specification Pattern", "architecture", "Essential",
                      "Encapsulates query criteria in reusable objects. Keeps domain logic out of repositories.",
                      "Complex filtering logic that's reused across multiple queries or services.",
                      new() { "ISpecification<T>", "Composable specifications (And/Or)", "Expression-based", "Ardalis.Specification library", "Filtering + Sorting + Paging", "Repository integration" }),
                    T("mediator-pattern", "Mediator Pattern", "architecture", "Essential",
                      "Decouples request senders from handlers. MediatR is the most popular .NET implementation.",
                      "CQRS implementations, reducing controller complexity, cross-cutting behaviour via pipeline.",
                      new() { "IRequest / IRequestHandler", "Pipeline behaviours", "Notifications", "MediatR library", "Validation pipeline", "Logging and metrics pipeline" }),
                }},
                new TopicGroup { Name = "Saga Pattern Deep Dive", Topics = new()
                {
                    T("choreography-saga", "Choreography-Based Saga", "architecture", "Essential",
                      "Each service listens for events and reacts independently — no central coordinator. Services are fully decoupled but the overall flow is implicit.",
                      "Simple 2–3 step workflows, event-driven systems, when you want maximum service independence.",
                      new() { "Event-driven reactions", "No central coordinator", "Service autonomy", "Implicit flow", "Debugging challenges", "When to prefer over orchestration" }),
                    T("orchestration-saga", "Orchestration-Based Saga", "architecture", "Essential",
                      "A central orchestrator explicitly directs each step of the saga, telling services what to do and handling failures centrally.",
                      "Complex multi-step workflows (4+ steps), when you need clear visibility and control of the entire flow.",
                      new() { "Central orchestrator", "Explicit step sequencing", "State machine", "MassTransit / NServiceBus", "Single point of control", "When to prefer over choreography" }),
                    T("compensating-transactions", "Compensating Transactions", "architecture", "Essential",
                      "Semantic undo operations that reverse the effect of a completed step when a later step fails. Not rollbacks — they are new forward actions.",
                      "Every saga implementation — without compensating transactions, you can't handle failures in distributed workflows.",
                      new() { "Forward vs compensating actions", "Semantic reversal", "Refund vs reversal", "Idempotent compensations", "Compensation ordering", "Partial failures" }),
                    T("saga-timeout-handling", "Saga Timeout Handling", "architecture", "Essential",
                      "Handling scenarios where a saga step doesn't respond within expected time — preventing sagas from hanging indefinitely.",
                      "Production saga implementations where services may be slow or unavailable.",
                      new() { "Step-level timeouts", "Saga-level deadlines", "Timeout compensation", "Retry before timeout", "Dead letter handling", "Monitoring stale sagas" }),
                    T("saga-state-machine", "Saga State Machine", "architecture", "Essential",
                      "Modelling saga flow as a finite state machine with explicit states, transitions, and guards — making complex workflows predictable and testable.",
                      "Complex orchestration sagas where you need clear visibility into saga progress and state.",
                      new() { "States and transitions", "MassTransit Automatonymous", "NServiceBus saga", "State persistence", "Concurrency handling", "Testing state machines" }),
                    T("saga-failure-scenarios", "Saga Failure Scenarios", "architecture", "Essential",
                      "Understanding and handling the many ways a saga can fail — network errors, partial failures, compensation failures, poison messages.",
                      "Building resilient production sagas that handle real-world failure modes gracefully.",
                      new() { "Step failure", "Compensation failure", "Network partition", "Duplicate messages", "Out-of-order events", "Poison message handling" }),
                }},
            }
        },

        // ── 4. System Design ─────────────────────────────────────────
        new Category
        {
            Order = 4, Slug = "system-design", Title = "System Design",
            Icon = "🔧", Description = "Infrastructure concepts and patterns for building scalable, reliable, distributed systems.",
            Groups = new()
            {
                new TopicGroup { Name = "Core Concepts", Topics = new()
                {
                    T("load-balancer", "Load Balancer", "system-design", "Essential",
                      "Distributes incoming traffic across multiple servers, preventing any single server from becoming a bottleneck.",
                      "Any production system with more than one server — web apps, APIs, microservices.",
                      new() { "L4 vs L7 load balancing", "Round-robin, least connections", "Health checks", "Sticky sessions", "SSL termination", "AWS ALB/NLB" }),
                    T("reverse-proxy", "Reverse Proxy", "system-design", "Essential",
                      "Sits in front of your servers, handling SSL, caching, compression, and routing. NGINX and Caddy are common choices.",
                      "Every production deployment — security, performance, and traffic management.",
                      new() { "NGINX, Caddy, HAProxy", "SSL termination", "Request routing", "Compression", "Rate limiting", "vs Load Balancer" }),
                    T("cdn", "CDN (Content Delivery Network)", "system-design", "Essential",
                      "Caches and serves static content from edge locations close to users, dramatically reducing latency.",
                      "Serving static assets (JS, CSS, images), improving global page load times.",
                      new() { "Edge locations", "Cache invalidation", "Origin pull vs Push", "CloudFront, CloudFlare", "TTL strategies", "Dynamic content acceleration" }),
                    T("cache", "Cache", "system-design", "Essential",
                      "Caching stores frequently accessed data in fast storage (memory), reducing database load and improving response times.",
                      "Read-heavy workloads, expensive computations, session storage, API response caching.",
                      new() { "In-memory (IMemoryCache)", "Distributed (Redis)", "Cache-aside pattern", "Write-through/Write-behind", "Cache invalidation strategies", "TTL and eviction policies" }),
                    T("session-management", "Session Management", "system-design", "Essential",
                      "Managing user sessions across requests and servers. Critical for authentication and user experience.",
                      "Web applications with logged-in users, especially in load-balanced environments.",
                      new() { "Server-side sessions", "Distributed sessions (Redis)", "Stateless (JWT)", "Session affinity", "Security considerations", "Scaling challenges" }),
                    T("rate-limiting", "Rate Limiting", "system-design", "Essential",
                      "Controls how many requests a client can make in a time window. Protects your API from abuse and overload.",
                      "Public APIs, authentication endpoints, any endpoint vulnerable to abuse.",
                      new() { "Fixed window", "Sliding window", "Token bucket", "ASP.NET Core rate limiting middleware", "Per-client vs global", "Response headers (Retry-After)" }),
                    T("api-gateway", "API Gateway", "system-design", "Essential",
                      "A single entry point for all client requests, handling routing, authentication, rate limiting, and aggregation.",
                      "Microservice architectures where clients shouldn't call services directly.",
                      new() { "Request routing", "Authentication", "Rate limiting", "Response aggregation", "AWS API Gateway", "Ocelot / YARP in .NET" }),
                    T("service-discovery", "Service Discovery", "system-design", "Essential",
                      "Automatically finds and connects to service instances in a dynamic environment where IPs change constantly.",
                      "Microservices running in containers/Kubernetes where service locations are dynamic.",
                      new() { "Client-side vs Server-side", "Service registry", "DNS-based discovery", "Consul, Eureka", "Kubernetes DNS", "Health checking" }),
                    T("distributed-locking", "Distributed Locking", "system-design", "Essential",
                      "Coordinates access to shared resources across multiple servers. Prevents race conditions in distributed systems.",
                      "When multiple instances must not process the same work simultaneously — leader election, exclusive access.",
                      new() { "Redis Redlock", "Database-based locks", "ZooKeeper", "Lock expiration", "Deadlock prevention", "Fencing tokens" }),
                    T("sharding", "Sharding", "system-design", "Essential",
                      "Splits data across multiple databases to handle more data and traffic than a single server can manage.",
                      "When your database exceeds the capacity of a single server — massive scale.",
                      new() { "Hash-based sharding", "Range-based sharding", "Shard key selection", "Cross-shard queries", "Resharding challenges", "vs Partitioning" }),
                    T("replication", "Replication", "system-design", "Essential",
                      "Copies data across multiple servers for redundancy, read scaling, and disaster recovery.",
                      "High availability, read-heavy workloads, disaster recovery across regions.",
                      new() { "Leader-follower", "Multi-leader", "Leaderless", "Sync vs Async replication", "Replication lag", "Conflict resolution" }),
                    T("partitioning", "Partitioning", "system-design", "Essential",
                      "Divides a table into smaller pieces within the same database for better query performance and maintenance.",
                      "Large tables (logs, events, time-series) where queries always filter by a partition key.",
                      new() { "Range partitioning", "List partitioning", "Hash partitioning", "Partition pruning", "Maintenance benefits", "vs Sharding" }),
                    T("high-availability", "High Availability", "system-design", "Essential",
                      "Designing systems that remain operational even when components fail. Measured in 'nines' (99.9%, 99.99%).",
                      "Any production system where downtime has business impact.",
                      new() { "Redundancy", "Failover mechanisms", "Active-active vs Active-passive", "SLA/SLO/SLI", "Calculating availability", "Cost vs availability trade-off" }),
                    T("disaster-recovery", "Disaster Recovery", "system-design", "Essential",
                      "Plans and systems for recovering from catastrophic failures — region outages, data corruption, natural disasters.",
                      "Enterprise applications, compliance requirements, business continuity planning.",
                      new() { "RPO (Recovery Point Objective)", "RTO (Recovery Time Objective)", "Backup strategies", "Multi-region failover", "DR drills", "Pilot light vs Warm standby" }),
                    T("cap-theorem", "CAP Theorem", "system-design", "Essential",
                      "In a distributed system, you can only guarantee two of three: Consistency, Availability, Partition tolerance.",
                      "Every distributed system design decision — helps you understand trade-offs.",
                      new() { "Consistency", "Availability", "Partition tolerance", "CP vs AP systems", "PACELC extension", "Real-world examples" }),
                    T("consistency-models", "Consistency Models", "system-design", "Essential",
                      "Different guarantees about when writes become visible to reads. Strong consistency isn't always necessary or affordable.",
                      "Choosing the right consistency level for your use case — financial vs social media vs analytics.",
                      new() { "Strong consistency", "Eventual consistency", "Causal consistency", "Read-your-writes", "Linearizability", "Tunable consistency" }),
                    T("horizontal-scaling", "Horizontal Scaling", "system-design", "Essential",
                      "Adding more servers to handle more load. The foundation of cloud-native scalability.",
                      "When a single server can't handle the load — the primary scaling strategy for web applications.",
                      new() { "Stateless services", "Load balancing", "Auto-scaling", "Session management", "Database considerations", "vs Vertical scaling" }),
                    T("vertical-scaling", "Vertical Scaling", "system-design", "Essential",
                      "Adding more resources (CPU, RAM) to an existing server. Simpler but has hard limits.",
                      "Database servers, quick fixes, when horizontal scaling is too complex for the current stage.",
                      new() { "CPU and RAM upgrades", "Hardware limits", "Downtime for scaling", "Cost implications", "When it's the right choice", "Combining with horizontal" }),
                }},
            }
        },

        // ── 5. AWS ───────────────────────────────────────────────────
        new Category
        {
            Order = 5, Slug = "aws", Title = "AWS (Primary Cloud)",
            Icon = "☁️", Description = "Amazon Web Services — compute, networking, storage, databases, messaging, security, monitoring, and DevOps services.",
            Groups = new()
            {
                new TopicGroup { Name = "Compute", Topics = new()
                {
                    T("ec2", "EC2", "aws", "Essential", "Elastic Compute Cloud provides resizable virtual servers. The most fundamental AWS compute service.", "When you need full control over server configuration, OS, and networking.", new() { "Instance types and families", "AMIs", "Security groups", "Key pairs", "Elastic IPs", "Placement groups" }),
                    T("ecs", "ECS", "aws", "Essential", "Elastic Container Service runs Docker containers without managing the underlying cluster (with Fargate).", "Running containerised workloads without Kubernetes complexity.", new() { "Task definitions", "Services", "Fargate vs EC2 launch type", "Task networking", "Service discovery", "Auto-scaling" }),
                    T("eks", "EKS", "aws", "Essential", "Elastic Kubernetes Service provides managed Kubernetes. For teams that need Kubernetes-specific features.", "When you need Kubernetes ecosystem tools, multi-cloud portability, or complex orchestration.", new() { "Managed control plane", "Node groups", "Fargate profiles", "Helm charts", "Ingress controllers", "Cost considerations vs ECS" }),
                    T("lambda", "Lambda", "aws", "Essential", "Serverless compute — run code without provisioning servers. Pay only for execution time.", "Event-driven workloads, API backends, data processing, cron-like scheduled tasks.", new() { "Function handlers", "Triggers (API Gateway, S3, SQS)", "Cold starts", "Layers", "Concurrency limits", "Timeout and memory config" }),
                    T("auto-scaling", "Auto Scaling", "aws", "Essential", "Automatically adjusts the number of instances based on demand. Ensures performance while controlling costs.", "Any production workload with variable traffic patterns.", new() { "Launch templates", "Scaling policies", "Target tracking", "Step scaling", "Scheduled scaling", "Cooldown periods" }),
                }},
                new TopicGroup { Name = "Networking", Topics = new()
                {
                    T("vpc", "VPC", "aws", "Essential", "Virtual Private Cloud — your isolated network in AWS. The foundation of all AWS networking.", "Every AWS deployment — all resources run inside a VPC.", new() { "CIDR blocks", "Public vs Private subnets", "Internet Gateway", "NAT Gateway", "VPC Peering", "Transit Gateway" }),
                    T("subnets", "Subnets", "aws", "Essential", "Subdivisions of a VPC that control resource placement and network access.", "Isolating tiers (public web servers, private databases) and availability zones.", new() { "Public vs Private", "Availability Zone placement", "Subnet sizing", "Route table association", "NACL association", "Reserved IPs" }),
                    T("route-tables", "Route Tables", "aws", "Essential", "Control how traffic flows between subnets, the internet, and other networks.", "Configuring network paths — which subnet can reach the internet, other VPCs, or on-premises.", new() { "Main vs Custom route tables", "Route priorities", "Local routes", "Internet Gateway routes", "NAT routes", "VPN routes" }),
                    T("nat-gateway", "NAT Gateway", "aws", "Essential", "Allows private subnet resources to access the internet without being directly accessible from outside.", "When private instances need to download updates or call external APIs.", new() { "Public vs Private NAT", "AZ placement", "Elastic IP association", "Cost considerations", "Bandwidth scaling", "vs NAT Instance" }),
                    T("internet-gateway", "Internet Gateway", "aws", "Essential", "Connects your VPC to the public internet. Required for any public-facing resources.", "Any VPC that needs internet connectivity.", new() { "Attach to VPC", "Route table entries", "IPv4 and IPv6", "Horizontal scaling", "No bandwidth limits", "One per VPC" }),
                    T("security-groups", "Security Groups", "aws", "Essential", "Virtual firewalls controlling inbound and outbound traffic at the instance level.", "Every EC2 instance, RDS database, Lambda in VPC — all resources need security groups.", new() { "Stateful rules", "Allow-only (no deny)", "Referencing other SGs", "Inbound vs Outbound", "Default deny all inbound", "Best practices" }),
                    T("nacl", "NACLs", "aws", "Essential", "Network ACLs are stateless firewalls at the subnet level, providing an additional layer of security.", "Defence-in-depth — subnet-level rules complementing security groups.", new() { "Stateless (must define both directions)", "Allow and Deny rules", "Rule numbering and order", "Default NACL", "Ephemeral ports", "vs Security Groups" }),
                    T("route53", "Route 53", "aws", "Essential", "AWS's DNS service — domain registration, DNS routing, and health checking.", "Domain management, DNS-based failover, latency-based routing.", new() { "Hosted zones", "Record types (A, CNAME, ALIAS)", "Routing policies", "Health checks", "Domain registration", "Traffic flow" }),
                    T("cloudfront", "CloudFront", "aws", "Essential", "AWS's CDN — caches content at edge locations worldwide for low-latency delivery.", "Serving static assets, SPAs, API acceleration, DDoS protection.", new() { "Distributions", "Origin access identity", "Cache behaviours", "Invalidation", "Lambda@Edge", "Signed URLs/cookies" }),
                    T("aws-load-balancers", "Load Balancers (ALB/NLB)", "aws", "Essential", "Managed load balancers that distribute traffic across targets.", "Any multi-instance deployment — web apps, APIs, microservices.", new() { "ALB (Layer 7) vs NLB (Layer 4)", "Target groups", "Listener rules", "Path-based routing", "Host-based routing", "Health checks" }),
                }},
                new TopicGroup { Name = "Storage", Topics = new()
                {
                    T("s3", "S3", "aws", "Essential", "Simple Storage Service — virtually unlimited object storage with 11 nines durability.", "File storage, backups, static website hosting, data lakes, log archival.", new() { "Buckets and objects", "Storage classes", "Lifecycle policies", "Versioning", "Encryption", "Presigned URLs" }),
                    T("ebs", "EBS", "aws", "Essential", "Elastic Block Store — persistent block storage volumes for EC2 instances.", "Database storage, application data that needs persistent disk attached to an instance.", new() { "Volume types (gp3, io2)", "Snapshots", "Encryption", "Multi-attach", "Performance tuning", "Cost optimisation" }),
                    T("efs", "EFS", "aws", "Essential", "Elastic File System — managed NFS that can be mounted by multiple instances simultaneously.", "Shared file storage across multiple instances — content management, media processing.", new() { "NFS protocol", "Performance modes", "Throughput modes", "Mount targets", "Lifecycle management", "Cost vs EBS" }),
                    T("glacier", "Glacier", "aws", "Essential", "Ultra-low-cost archive storage for data you rarely access but must retain.", "Compliance archives, backup retention, data you must keep for years.", new() { "Retrieval tiers (expedited, standard, bulk)", "Vault Lock", "S3 Glacier integration", "Lifecycle transitions", "Retrieval costs", "Compliance use cases" }),
                }},
                new TopicGroup { Name = "Database", Topics = new()
                {
                    T("rds", "RDS", "aws", "Essential", "Relational Database Service — managed SQL databases (PostgreSQL, MySQL, SQL Server, Oracle).", "Any relational database workload — automated backups, patching, failover.", new() { "Multi-AZ deployment", "Read replicas", "Automated backups", "Parameter groups", "Encryption", "Performance Insights" }),
                    T("aurora", "Aurora", "aws", "Essential", "AWS's cloud-native relational database — MySQL/PostgreSQL compatible with 5x performance.", "High-performance relational workloads, global databases, serverless database needs.", new() { "Storage auto-scaling", "Aurora Serverless v2", "Global Database", "Reader endpoints", "Backtrack", "Cost vs RDS" }),
                    T("dynamodb", "DynamoDB", "aws", "Essential", "Fully managed NoSQL database with single-digit millisecond performance at any scale.", "Key-value and document workloads, session storage, gaming leaderboards.", new() { "Partition key design", "Sort keys", "GSI and LSI", "On-demand vs Provisioned", "DynamoDB Streams", "DAX caching" }),
                    T("elasticache", "ElastiCache", "aws", "Essential", "Managed Redis or Memcached for in-memory caching.", "Caching database queries, session storage, real-time analytics.", new() { "Redis vs Memcached", "Cluster mode", "Replication", "Backup and restore", "Data tiering", "Encryption" }),
                    T("redshift", "Redshift", "aws", "Essential", "Managed data warehouse for analytics and BI workloads.", "Running complex analytical queries across petabytes of data.", new() { "Columnar storage", "Distribution styles", "Sort keys", "Spectrum (query S3)", "Concurrency scaling", "Serverless option" }),
                }},
                new TopicGroup { Name = "Messaging", Topics = new()
                {
                    T("sqs", "SQS", "aws", "Essential", "Simple Queue Service — fully managed message queuing for decoupling services.", "Asynchronous processing, work queues, decoupling producers from consumers.", new() { "Standard vs FIFO queues", "Visibility timeout", "Dead-letter queues", "Long polling", "Message retention", "Batch operations" }),
                    T("sns", "SNS", "aws", "Essential", "Simple Notification Service — pub/sub messaging for fan-out scenarios.", "Broadcasting events to multiple subscribers — email, SMS, Lambda, SQS.", new() { "Topics", "Subscriptions", "Fan-out pattern", "Message filtering", "FIFO topics", "Mobile push" }),
                    T("eventbridge", "EventBridge", "aws", "Essential", "Serverless event bus for building event-driven architectures.", "Event routing between AWS services, SaaS apps, and custom applications.", new() { "Event bus", "Rules and targets", "Schema registry", "Archive and replay", "Cross-account events", "Scheduler" }),
                    T("amazon-mq", "Amazon MQ", "aws", "Essential", "Managed message broker for ActiveMQ and RabbitMQ.", "Migrating existing applications that use standard messaging protocols.", new() { "ActiveMQ vs RabbitMQ", "Broker deployment", "Network of brokers", "JMS/AMQP/MQTT", "Migration from on-prem", "vs SQS/SNS" }),
                    T("kinesis", "Kinesis", "aws", "Essential", "Real-time data streaming for high-volume data ingestion and processing.", "Log aggregation, real-time analytics, IoT data streams, click-stream processing.", new() { "Data Streams", "Firehose", "Analytics", "Shard management", "Consumer fan-out", "Retention and replay" }),
                }},
                new TopicGroup { Name = "Security", Topics = new()
                {
                    T("iam", "IAM", "aws", "Essential", "Identity and Access Management — controls who can do what in your AWS account.", "Every AWS resource — IAM is the foundation of AWS security.", new() { "Users and Groups", "Roles", "Policies (JSON)", "Least privilege", "Cross-account access", "Service-linked roles" }),
                    T("cognito", "Cognito", "aws", "Essential", "Managed user authentication and authorization for web and mobile apps.", "Adding sign-up/sign-in to your application without building auth from scratch.", new() { "User Pools", "Identity Pools", "OAuth2/OIDC", "Social login", "MFA", "Custom auth flows" }),
                    T("secrets-manager", "Secrets Manager", "aws", "Essential", "Securely stores and rotates secrets like database credentials and API keys.", "Managing any secret that shouldn't be in code or environment variables.", new() { "Secret rotation", "RDS integration", "Cross-account sharing", "Versioning", "Cost vs SSM Parameter Store", "SDK integration" }),
                    T("kms", "KMS", "aws", "Essential", "Key Management Service — create and manage encryption keys.", "Encrypting data at rest (S3, EBS, RDS), envelope encryption, compliance.", new() { "CMKs (Customer Master Keys)", "Envelope encryption", "Key policies", "Key rotation", "Grants", "Cost model" }),
                    T("waf", "WAF", "aws", "Essential", "Web Application Firewall — protects web apps from common exploits.", "Protecting APIs and web apps from SQL injection, XSS, bot traffic.", new() { "Web ACLs", "Rules and rule groups", "Managed rule sets", "Rate-based rules", "IP reputation", "Bot control" }),
                    T("shield", "Shield", "aws", "Essential", "DDoS protection service — Standard (free) and Advanced (paid).", "Protecting public-facing applications from DDoS attacks.", new() { "Shield Standard vs Advanced", "Always-on detection", "DDoS Response Team", "Cost protection", "CloudFront integration", "Route 53 protection" }),
                    T("guardduty", "GuardDuty", "aws", "Essential", "Intelligent threat detection using ML to identify suspicious activity.", "Continuous security monitoring of your AWS environment.", new() { "Threat detection", "VPC Flow Logs analysis", "DNS query analysis", "CloudTrail analysis", "Finding types", "Automated remediation" }),
                    T("inspector", "Inspector", "aws", "Essential", "Automated vulnerability assessment for EC2 instances and container images.", "Continuous vulnerability scanning as part of your security posture.", new() { "Automated scanning", "CVE detection", "Network reachability", "ECR image scanning", "Findings dashboard", "Integration with Security Hub" }),
                }},
                new TopicGroup { Name = "Monitoring", Topics = new()
                {
                    T("cloudwatch", "CloudWatch", "aws", "Essential", "AWS's monitoring service — metrics, logs, alarms, and dashboards.", "Monitoring every AWS resource — CPU, memory, custom metrics, application logs.", new() { "Metrics and namespaces", "Custom metrics", "Alarms and actions", "Log groups and streams", "Insights queries", "Dashboards" }),
                    T("cloudtrail", "CloudTrail", "aws", "Essential", "Logs every API call in your AWS account — who did what, when, from where.", "Security auditing, compliance, troubleshooting — who changed that security group?", new() { "Management events", "Data events", "Trail configuration", "Multi-region trails", "Log file integrity", "Integration with CloudWatch" }),
                    T("xray", "X-Ray", "aws", "Essential", "Distributed tracing for debugging and analysing microservice architectures.", "Tracing requests across multiple services to find performance bottlenecks.", new() { "Traces and segments", "Service map", "Annotations and metadata", "Sampling rules", "SDK integration", "OpenTelemetry compatibility" }),
                }},
                new TopicGroup { Name = "DevOps", Topics = new()
                {
                    T("codebuild", "CodeBuild", "aws", "Essential", "Managed build service — compiles code, runs tests, produces artifacts.", "CI/CD pipelines — building and testing your code on every commit.", new() { "Build specs", "Build environments", "Caching", "Docker builds", "Environment variables", "Report groups" }),
                    T("codedeploy", "CodeDeploy", "aws", "Essential", "Automated deployment service for EC2, ECS, and Lambda.", "Zero-downtime deployments with rollback capabilities.", new() { "Deployment groups", "AppSpec files", "In-place vs Blue/Green", "Lifecycle hooks", "Rollback configuration", "Lambda deployment preferences" }),
                    T("codepipeline", "CodePipeline", "aws", "Essential", "Managed CI/CD pipeline orchestration.", "End-to-end automated pipelines from source to production.", new() { "Stages and actions", "Source providers", "Manual approvals", "Cross-region", "Artifact stores", "Pipeline triggers" }),
                    T("cloudformation", "CloudFormation", "aws", "Essential", "Infrastructure as Code — define AWS resources in YAML/JSON templates.", "Repeatable, version-controlled infrastructure deployments.", new() { "Templates and stacks", "Parameters and outputs", "Intrinsic functions", "Stack sets", "Change sets", "Drift detection" }),
                    T("cdk", "CDK", "aws", "Essential", "Cloud Development Kit — define infrastructure using C#, TypeScript, Python, etc.", "When you prefer writing infrastructure code in a real programming language over YAML.", new() { "Constructs (L1/L2/L3)", "Stacks and Apps", "Synthesis to CloudFormation", "CDK patterns", "Testing constructs", "C# CDK examples" }),
                    T("systems-manager", "Systems Manager", "aws", "Essential", "Centralised management of AWS resources — patching, commands, parameters.", "Operational management — running scripts, storing config, patching instances.", new() { "Parameter Store", "Run Command", "Session Manager", "Patch Manager", "State Manager", "Automation runbooks" }),
                }},
            }
        },

        // ── 6. Databases ─────────────────────────────────────────────
        new Category
        {
            Order = 6, Slug = "databases", Title = "Databases",
            Icon = "🗄️", Description = "Relational, NoSQL, search, cache, and vector databases — choosing the right tool for the right job.",
            Groups = new()
            {
                new TopicGroup { Name = "Relational", Topics = new()
                {
                    T("sql-server", "SQL Server", "databases", "Essential", "Microsoft's enterprise relational database. Deep integration with .NET and Azure.", "Enterprise .NET applications, when your team has SQL Server expertise.", new() { "T-SQL", "Stored procedures", "Indexing", "Query plans", "Always On", "SSIS/SSRS" }),
                    T("postgresql", "PostgreSQL", "databases", "Essential", "The most advanced open-source relational database. Rich feature set and extensibility.", "Most new projects — best balance of features, performance, and cost.", new() { "JSONB support", "Extensions (PostGIS, pgvector)", "Partitioning", "Full-text search", "MVCC", "Replication" }),
                    T("mysql", "MySQL", "databases", "Essential", "The world's most popular open-source database. Simple, fast, and well-understood.", "Simple web applications, WordPress, when you need broad hosting compatibility.", new() { "InnoDB engine", "Replication", "Group Replication", "MySQL Shell", "Performance Schema", "MySQL 8 features" }),
                    T("oracle", "Oracle", "databases", "Familiarity", "Enterprise-grade relational database with the richest feature set but high licensing costs.", "Large enterprises with existing Oracle investments and expertise.", new() { "PL/SQL", "RAC (Real Application Clusters)", "Data Guard", "Partitioning", "Advanced compression", "Licensing models" }),
                }},
                new TopicGroup { Name = "NoSQL", Topics = new()
                {
                    T("mongodb", "MongoDB", "databases", "Essential", "Document database storing data as JSON-like documents. Flexible schema for evolving data models.", "Rapidly evolving schemas, content management, catalogs, real-time analytics.", new() { "Documents and collections", "Aggregation pipeline", "Indexing", "Replica sets", "Sharding", "Atlas (managed)" }),
                    T("dynamodb-db", "DynamoDB", "databases", "Essential", "AWS's managed NoSQL database with single-digit millisecond performance.", "High-throughput key-value workloads, serverless applications.", new() { "Partition key design", "Single-table design", "GSI/LSI", "Streams", "TTL", "On-demand capacity" }),
                    T("cassandra", "Cassandra", "databases", "Familiarity", "Wide-column database designed for massive scale and high write throughput.", "Time-series data, IoT, massive write workloads requiring linear scalability.", new() { "Partitioning", "Replication factor", "Consistency levels", "CQL", "Compaction strategies", "Multi-datacenter" }),
                    T("couchbase", "Couchbase", "databases", "Familiarity", "Distributed document database with built-in caching and full-text search.", "Mobile sync, caching-heavy workloads, when you need embedded + server database.", new() { "N1QL (SQL for JSON)", "Full-text search", "Mobile sync (Couchbase Lite)", "XDCR", "Memory-optimised", "Eventing" }),
                }},
                new TopicGroup { Name = "Search", Topics = new()
                {
                    T("elasticsearch", "Elasticsearch", "databases", "Essential", "Distributed search and analytics engine built on Apache Lucene.", "Full-text search, log analytics, application search, monitoring.", new() { "Indices and mappings", "Query DSL", "Aggregations", "Analyzers", "Cluster management", "ELK Stack" }),
                    T("opensearch", "OpenSearch", "databases", "Essential", "AWS's fork of Elasticsearch — managed search and analytics.", "When you need Elasticsearch on AWS without licensing concerns.", new() { "OpenSearch Dashboards", "ISM (Index State Management)", "Security plugin", "Alerting", "Anomaly detection", "Migration from Elasticsearch" }),
                }},
                new TopicGroup { Name = "Cache", Topics = new()
                {
                    T("redis", "Redis", "databases", "Essential", "In-memory data store used as cache, message broker, and session store.", "Caching, session management, real-time leaderboards, pub/sub, rate limiting.", new() { "Data structures (strings, hashes, lists, sets)", "Persistence (RDB, AOF)", "Clustering", "Sentinel", "Pub/Sub", "Lua scripting" }),
                    T("memcached", "Memcached", "databases", "Familiarity", "Simple, high-performance in-memory caching. Less feature-rich than Redis but simpler.", "Pure caching scenarios where you don't need Redis's data structures.", new() { "Key-value only", "Multi-threaded", "No persistence", "Consistent hashing", "Slab allocation", "When to choose over Redis" }),
                }},
                new TopicGroup { Name = "Vector Databases", Topics = new()
                {
                    T("pinecone", "Pinecone", "databases", "Familiarity", "Managed vector database purpose-built for AI/ML embedding search.", "RAG (Retrieval-Augmented Generation), semantic search, recommendation systems.", new() { "Indexes and namespaces", "Metadata filtering", "Hybrid search", "Serverless pricing", "SDK integration", "Upsert and query" }),
                    T("qdrant", "Qdrant", "databases", "Familiarity", "Open-source vector database with rich filtering and payload storage.", "Self-hosted vector search, when you need advanced filtering with similarity search.", new() { "Collections and points", "HNSW indexing", "Payload filtering", "Quantization", "Distributed mode", "REST and gRPC APIs" }),
                    T("milvus", "Milvus", "databases", "Familiarity", "Open-source vector database designed for billion-scale similarity search.", "Large-scale AI applications, image search, recommendation engines.", new() { "Collections and partitions", "Index types (IVF, HNSW)", "Hybrid search", "GPU acceleration", "Attu UI", "Cloud offering (Zilliz)" }),
                    T("pgvector", "pgvector", "databases", "Familiarity", "Vector similarity search extension for PostgreSQL.", "When you already use PostgreSQL and want vector search without a separate database.", new() { "Extension installation", "ivfflat vs hnsw indexes", "Distance functions", "Integration with EF Core", "Limitations at scale", "Simple RAG setup" }),
                }},
            }
        },

        // ── 7. AI ────────────────────────────────────────────────────
        new Category
        {
            Order = 7, Slug = "ai", Title = "AI",
            Icon = "🤖", Description = "Large Language Models, AI concepts, frameworks, and AWS AI services.",
            Groups = new()
            {
                new TopicGroup { Name = "LLMs", Topics = new()
                {
                    T("gpt", "GPT (OpenAI)", "ai", "Essential", "OpenAI's flagship language models. GPT-4 is the most widely used commercial LLM.", "Building AI-powered features — chatbots, content generation, code assistance.", new() { "API usage", "Token pricing", "System/User/Assistant messages", "Function calling", "Structured outputs", "Fine-tuning" }),
                    T("claude", "Claude (Anthropic)", "ai", "Essential", "Anthropic's AI assistant known for safety, long context windows, and strong reasoning.", "When you need large context windows (200K), nuanced reasoning, or safety-focused AI.", new() { "Messages API", "System prompts", "Tool use", "Vision capabilities", "Constitutional AI", "Extended thinking" }),
                    T("gemini", "Gemini (Google)", "ai", "Essential", "Google's multimodal AI model family.", "Multimodal tasks (text + image + video), Google Cloud integration.", new() { "Multimodal inputs", "Long context", "Gemini Pro vs Ultra", "Vertex AI integration", "Grounding", "Code generation" }),
                    T("llama", "Llama (Meta)", "ai", "Essential", "Meta's open-source LLM family. Run locally or deploy on your own infrastructure.", "When you need to self-host, data privacy, or want to fine-tune without API costs.", new() { "Open weights", "Self-hosting", "Fine-tuning", "Quantization", "GGUF format", "Local deployment" }),
                    T("mistral", "Mistral", "ai", "Essential", "European open-source LLMs known for efficiency and strong performance per parameter.", "Cost-effective AI, mixture-of-experts architecture, European data sovereignty.", new() { "Mixtral (MoE)", "Open weights", "Efficient inference", "Mistral API", "Instruction tuning", "Function calling" }),
                }},
                new TopicGroup { Name = "Concepts", Topics = new()
                {
                    T("prompt-engineering", "Prompt Engineering", "ai", "Essential", "Crafting effective prompts that guide LLMs to produce desired outputs.", "Every LLM interaction — the quality of your prompt determines the quality of the output.", new() { "System prompts", "Few-shot examples", "Chain-of-thought", "Prompt templates", "Role prompting", "Prompt injection defence" }),
                    T("rag", "RAG (Retrieval-Augmented Generation)", "ai", "Essential", "Combines LLM generation with retrieval from your own data, grounding responses in facts.", "When the LLM needs access to your private data — documents, knowledge bases, databases.", new() { "Embedding generation", "Vector store", "Chunking strategies", "Retrieval pipeline", "Reranking", "Evaluation metrics" }),
                    T("embeddings", "Embeddings", "ai", "Essential", "Numerical vector representations of text that capture semantic meaning.", "Semantic search, similarity matching, clustering, RAG pipelines.", new() { "Text embeddings", "Embedding models (Ada, BERT)", "Dimensionality", "Cosine similarity", "Batch processing", "Caching embeddings" }),
                    T("fine-tuning", "Fine-Tuning", "ai", "Essential", "Training a pre-trained model on your specific data to improve performance on your task.", "When prompt engineering isn't enough — domain-specific language, consistent formatting.", new() { "LoRA and QLoRA", "Training data preparation", "Hyperparameters", "Evaluation", "Cost considerations", "When NOT to fine-tune" }),
                    T("function-calling", "Function Calling", "ai", "Essential", "LLMs can invoke functions/tools to interact with external systems.", "Building AI agents that can query databases, call APIs, or perform actions.", new() { "Function definitions", "JSON schema", "Parallel function calls", "Error handling", "Security considerations", "Multi-step reasoning" }),
                    T("tool-calling", "Tool Calling", "ai", "Essential", "Extended version of function calling — LLMs decide which tools to use and when.", "AI agents that need to choose between multiple capabilities dynamically.", new() { "Tool definitions", "Tool choice (auto/required)", "Multi-tool orchestration", "Tool results", "Error recovery", "Human-in-the-loop" }),
                    T("ai-agents", "AI Agents", "ai", "Essential", "Autonomous AI systems that plan, reason, and execute multi-step tasks using tools.", "Complex workflows — research agents, coding agents, customer service automation.", new() { "Planning and reasoning", "Memory (short/long term)", "Tool usage", "Multi-agent systems", "Guardrails", "Human oversight" }),
                    T("mcp", "MCP (Model Context Protocol)", "ai", "Essential", "Anthropic's open protocol for connecting AI models to external data and tools.", "Building standardised tool integrations that work across different AI models and IDEs.", new() { "Servers and clients", "Resources and tools", "Transport (stdio, HTTP)", "Sampling", "SDK usage", "VS Code integration" }),
                    T("agent-to-agent", "Agent-to-Agent Communication", "ai", "Essential", "Protocols and patterns for AI agents to communicate and collaborate.", "Multi-agent systems where specialised agents work together on complex tasks.", new() { "Google A2A protocol", "Message passing", "Task delegation", "Agent discovery", "Coordination patterns", "Error handling" }),
                    T("context-windows", "Context Windows", "ai", "Essential", "The maximum amount of text an LLM can process in a single request.", "Choosing the right model for your use case — long documents vs short interactions.", new() { "Token limits", "Context length vs quality", "Attention mechanisms", "Chunking strategies", "Sliding window", "Long-context models" }),
                    T("tokenization", "Tokenization", "ai", "Essential", "How LLMs split text into tokens — affects cost, context window usage, and behaviour.", "Cost estimation, prompt optimisation, understanding model behaviour.", new() { "BPE (Byte Pair Encoding)", "Token counting", "Token limits", "Tiktoken library", "Multi-language tokenization", "Cost calculation" }),
                    T("guardrails", "Guardrails", "ai", "Essential", "Safety mechanisms that constrain LLM outputs to prevent harmful or incorrect responses.", "Any production AI deployment — content filtering, output validation, safety.", new() { "Input validation", "Output filtering", "Content policies", "Hallucination detection", "PII detection", "Monitoring and alerts" }),
                }},
                new TopicGroup { Name = "Frameworks", Topics = new()
                {
                    T("semantic-kernel", "Semantic Kernel", "ai", "Essential", "Microsoft's SDK for integrating AI into .NET applications.", "Building AI features in .NET/C# — your primary AI framework choice.", new() { "Kernel and plugins", "Planners", "Memory", "Connectors", "Prompt templates", "Function calling" }),
                    T("langchain", "LangChain", "ai", "Familiarity", "The most popular Python framework for building LLM-powered applications.", "Python-based AI applications, understanding the ecosystem.", new() { "Chains and agents", "Retrievers", "Memory", "Output parsers", "Callbacks", "LangSmith (observability)" }),
                    T("langgraph", "LangGraph", "ai", "Familiarity", "Framework for building stateful, multi-actor AI applications as graphs.", "Complex agent workflows with branching, loops, and human-in-the-loop.", new() { "State graphs", "Nodes and edges", "Checkpointing", "Human-in-the-loop", "Multi-agent", "Streaming" }),
                    T("autogen", "AutoGen", "ai", "Familiarity", "Microsoft's framework for building multi-agent conversational AI systems.", "Multi-agent conversations, agent collaboration, code generation workflows.", new() { "Conversable agents", "Group chat", "Code execution", "Human proxy", "Teaching", "Custom agents" }),
                    T("crewai", "CrewAI", "ai", "Familiarity", "Framework for orchestrating role-playing AI agents that collaborate.", "Building teams of specialised AI agents that work together.", new() { "Agents and crews", "Tasks", "Tools", "Process (sequential/hierarchical)", "Memory", "Delegation" }),
                }},
                new TopicGroup { Name = "AWS AI", Topics = new()
                {
                    T("bedrock", "Bedrock", "ai", "Essential", "AWS's managed service for accessing foundation models (Claude, Llama, etc.).", "Running LLMs on AWS without managing infrastructure — serverless AI.", new() { "Model access", "Knowledge bases", "Agents", "Guardrails", "Fine-tuning", "Model evaluation" }),
                    T("textract", "Textract", "ai", "Familiarity", "AWS service for extracting text and data from documents.", "Invoice processing, form extraction, document digitisation.", new() { "OCR", "Form extraction", "Table extraction", "Queries", "Expense analysis", "Identity documents" }),
                    T("comprehend", "Comprehend", "ai", "Familiarity", "AWS NLP service for sentiment analysis, entity recognition, and topic modelling.", "Analysing customer feedback, content classification, entity extraction.", new() { "Sentiment analysis", "Entity recognition", "Key phrase extraction", "Language detection", "Custom models", "PII detection" }),
                    T("rekognition", "Rekognition", "ai", "Familiarity", "AWS service for image and video analysis.", "Content moderation, facial analysis, object detection, celebrity recognition.", new() { "Label detection", "Face analysis", "Content moderation", "Text in images", "Custom labels", "Video analysis" }),
                    T("transcribe", "Transcribe", "ai", "Familiarity", "AWS speech-to-text service.", "Transcribing meeting recordings, call centre analytics, subtitling.", new() { "Real-time transcription", "Batch transcription", "Custom vocabulary", "Speaker identification", "Medical transcription", "Call analytics" }),
                    T("polly", "Polly", "ai", "Familiarity", "AWS text-to-speech service.", "Voice-enabled applications, accessibility, content narration.", new() { "Neural voices", "SSML", "Speech marks", "Lexicons", "Real-time streaming", "Multiple languages" }),
                }},
            }
        },

        // ── 8. Frontend ──────────────────────────────────────────────
        new Category
        {
            Order = 8, Slug = "frontend", Title = "Frontend",
            Icon = "🎨", Description = "Frontend technologies for building modern web user interfaces.",
            Groups = new()
            {
                new TopicGroup { Name = "Core", Topics = new()
                {
                    T("html5", "HTML5", "frontend", "Essential", "The foundation of all web content. Semantic HTML improves accessibility and SEO.", "Every web page you build.", new() { "Semantic elements", "Forms and validation", "Canvas and SVG", "Web Storage", "Accessibility (ARIA)", "SEO best practices" }),
                    T("css3", "CSS3", "frontend", "Essential", "Styling language for the web. Modern CSS with Grid, Flexbox, and custom properties.", "Styling every web application.", new() { "Flexbox and Grid", "Custom properties (variables)", "Animations and transitions", "Media queries", "Pseudo-classes/elements", "Container queries" }),
                    T("bootstrap", "Bootstrap", "frontend", "Essential", "The most popular CSS framework. Rapid prototyping with pre-built components.", "Admin panels, internal tools, quick prototypes.", new() { "Grid system", "Components", "Utilities", "Responsive breakpoints", "Customisation (Sass)", "Bootstrap 5 changes" }),
                    T("tailwind", "Tailwind CSS", "frontend", "Essential", "Utility-first CSS framework. Build designs directly in HTML with utility classes.", "Modern SPAs, when you want full design control without writing custom CSS.", new() { "Utility classes", "Responsive design", "Dark mode", "Custom configuration", "JIT compiler", "Component extraction" }),
                }},
                new TopicGroup { Name = "Languages", Topics = new()
                {
                    T("frontend-javascript", "JavaScript", "frontend", "Essential", "The programming language of the web. Runs in every browser.", "Interactive web pages, DOM manipulation, API calls.", new() { "ES6+ features", "DOM API", "Fetch API", "Event handling", "Modules", "Error handling" }),
                    T("frontend-typescript", "TypeScript", "frontend", "Essential", "Typed superset of JavaScript. Catches bugs at compile time.", "Any serious frontend project — better tooling, refactoring, and documentation.", new() { "Type annotations", "Interfaces", "Generics", "Type guards", "Module resolution", "tsconfig.json" }),
                }},
                new TopicGroup { Name = "Frameworks", Topics = new()
                {
                    T("react", "React", "frontend", "Essential", "The most popular UI library. Component-based architecture with virtual DOM.", "SPAs, complex interactive UIs, large teams, vast ecosystem.", new() { "Components and JSX", "Hooks (useState, useEffect)", "Context API", "React Router", "State management", "Performance optimisation" }),
                    T("angular", "Angular", "frontend", "Familiarity", "Google's full-featured framework with TypeScript, DI, and opinionated structure.", "Enterprise apps, teams that prefer an opinionated, batteries-included framework.", new() { "Components and modules", "Services and DI", "RxJS and Observables", "Routing", "Forms (reactive/template)", "Angular CLI" }),
                    T("vue", "Vue", "frontend", "Familiarity", "Progressive framework that's easy to adopt incrementally.", "Smaller projects, gradual adoption, when React feels too complex.", new() { "Composition API", "Single-file components", "Reactivity system", "Vue Router", "Pinia (state)", "Nuxt.js" }),
                    T("nextjs", "Next.js", "frontend", "Essential", "React framework with SSR, SSG, API routes, and full-stack capabilities.", "Production React apps that need SEO, performance, and server-side rendering.", new() { "App Router", "Server Components", "SSR/SSG/ISR", "API routes", "Middleware", "Image optimisation" }),
                }},
            }
        },

        // ── 9. Security ──────────────────────────────────────────────
        new Category
        {
            Order = 9, Slug = "security", Title = "Security",
            Icon = "🔒", Description = "Authentication, authorization, encryption, and web security best practices.",
            Groups = new()
            {
                new TopicGroup { Name = "Authentication & Authorization", Topics = new()
                {
                    T("jwt", "JWT (JSON Web Tokens)", "security", "Essential", "Compact, self-contained tokens for securely transmitting claims between parties.", "Stateless API authentication, single sign-on, microservice auth.", new() { "Header, Payload, Signature", "Access vs Refresh tokens", "Token expiration", "Claims", "Token validation", "Security considerations" }),
                    T("oauth2", "OAuth 2.0", "security", "Essential", "The industry-standard protocol for authorization delegation.", "When your app needs to access user resources on another service (Google, GitHub).", new() { "Authorization Code flow", "Client Credentials flow", "PKCE", "Scopes", "Token endpoints", "Refresh tokens" }),
                    T("openid-connect", "OpenID Connect", "security", "Essential", "Identity layer on top of OAuth 2.0 — standardises user authentication.", "Adding 'Sign in with Google/Microsoft' to your application.", new() { "ID tokens", "UserInfo endpoint", "Discovery document", "Claims", "Flows", "vs OAuth 2.0" }),
                    T("saml", "SAML", "security", "Familiarity", "Enterprise SSO standard using XML-based assertions.", "Enterprise integrations, SSO with corporate identity providers.", new() { "Identity Provider (IdP)", "Service Provider (SP)", "SAML assertions", "Bindings", "Metadata", "vs OIDC" }),
                    T("mfa", "MFA (Multi-Factor Authentication)", "security", "Essential", "Requires multiple verification factors — something you know, have, and are.", "Any application handling sensitive data — banking, healthcare, admin panels.", new() { "TOTP (authenticator apps)", "SMS codes", "Hardware keys (FIDO2)", "Biometrics", "Recovery codes", "Adaptive MFA" }),
                    T("rbac", "RBAC (Role-Based Access Control)", "security", "Essential", "Assigns permissions to roles, then roles to users. The most common authorization model.", "Most applications — admin/user/viewer roles, feature access control.", new() { "Roles and permissions", "Role hierarchy", "Default roles", "Permission granularity", "Role assignment", "vs ABAC" }),
                    T("abac", "ABAC (Attribute-Based Access Control)", "security", "Essential", "Access decisions based on user, resource, and environment attributes. More flexible than RBAC.", "Complex authorization — policies based on department, time, location, data classification.", new() { "Attributes", "Policies", "Policy Decision Point", "Policy Enforcement Point", "XACML", "When to use over RBAC" }),
                }},
                new TopicGroup { Name = "Data Protection", Topics = new()
                {
                    T("encryption", "Encryption", "security", "Essential", "Transforming data so only authorised parties can read it.", "Protecting data at rest (databases, files) and in transit (HTTPS, API calls).", new() { "Symmetric (AES)", "Asymmetric (RSA)", "At rest vs In transit", "Envelope encryption", "Key management", ".NET cryptography APIs" }),
                    T("hashing", "Hashing", "security", "Essential", "One-way transformation producing a fixed-size digest. Cannot be reversed.", "Password storage, data integrity verification, checksums.", new() { "bcrypt/scrypt/Argon2 for passwords", "SHA-256 for integrity", "Salt and pepper", "Rainbow table attacks", "HMAC", "Never use MD5/SHA1 for security" }),
                    T("https", "HTTPS", "security", "Essential", "HTTP over TLS — encrypts all communication between client and server.", "Every web application — no exceptions. Required for cookies, APIs, and user trust.", new() { "TLS handshake", "Certificates", "Certificate authorities", "Let's Encrypt", "HSTS", "Certificate pinning" }),
                    T("cors", "CORS", "security", "Essential", "Cross-Origin Resource Sharing controls which domains can call your API.", "Any API called from a browser on a different domain — SPAs, third-party integrations.", new() { "Preflight requests", "Allowed origins", "Allowed methods/headers", "Credentials", "ASP.NET Core CORS middleware", "Common pitfalls" }),
                    T("csp", "CSP (Content Security Policy)", "security", "Essential", "HTTP header that controls which resources the browser can load, mitigating XSS.", "Every web application — defence-in-depth against code injection.", new() { "Directives (script-src, style-src)", "Nonces and hashes", "Report-only mode", "Report-URI", "Strict CSP", "Common mistakes" }),
                }},
                new TopicGroup { Name = "OWASP", Topics = new()
                {
                    T("owasp-top-10", "OWASP Top 10", "security", "Essential", "The ten most critical web application security risks, updated regularly.", "Every web application — this is the minimum security checklist.", new() { "Broken Access Control", "Cryptographic Failures", "Injection", "Insecure Design", "Security Misconfiguration", "Software and Data Integrity Failures" }),
                    T("sql-injection", "SQL Injection", "security", "Essential", "Injecting malicious SQL through user input to manipulate or extract data.", "Understanding and preventing — parameterised queries, ORMs, input validation.", new() { "Attack vectors", "Parameterised queries", "ORM protection", "Stored procedures", "Input validation", "WAF rules" }),
                    T("xss", "XSS (Cross-Site Scripting)", "security", "Essential", "Injecting malicious scripts into web pages viewed by other users.", "Understanding and preventing — output encoding, CSP, sanitisation.", new() { "Reflected XSS", "Stored XSS", "DOM-based XSS", "Output encoding", "Content Security Policy", "DOMPurify" }),
                    T("csrf", "CSRF (Cross-Site Request Forgery)", "security", "Essential", "Tricking a user's browser into making unwanted requests to a site they're authenticated on.", "Any state-changing operation — form submissions, API calls with cookies.", new() { "Anti-forgery tokens", "SameSite cookies", "Double-submit cookie", "CSRF in SPAs", "ASP.NET Core anti-forgery", "Referer/Origin checking" }),
                    T("ssrf", "SSRF (Server-Side Request Forgery)", "security", "Essential", "Tricking the server into making requests to internal resources.", "Any feature that takes a URL as input — webhooks, image fetching, URL previews.", new() { "Internal network access", "Cloud metadata endpoint", "Input validation", "Allow-lists", "DNS rebinding", "IMDSv2 protection" }),
                }},
            }
        },

        // ── 10. DevOps ───────────────────────────────────────────────
        new Category
        {
            Order = 10, Slug = "devops", Title = "DevOps",
            Icon = "⚙️", Description = "Tools and practices for continuous integration, delivery, and infrastructure management.",
            Groups = new()
            {
                new TopicGroup { Name = "Version Control", Topics = new()
                {
                    T("git", "Git", "devops", "Essential", "Distributed version control — the foundation of all modern software development.", "Every day, every project.", new() { "Branching and merging", "Rebasing", "Cherry-pick", "Stashing", "Hooks", "Bisect" }),
                    T("github", "GitHub", "devops", "Essential", "The most popular Git hosting platform with CI/CD, project management, and collaboration.", "Code hosting, pull requests, code reviews, issue tracking.", new() { "Pull requests", "Code reviews", "Branch protection", "GitHub Apps", "Discussions", "Security features" }),
                    T("gitflow", "GitFlow", "devops", "Essential", "A branching model for managing features, releases, and hotfixes.", "Teams with regular release cycles — understanding branching strategies.", new() { "Feature branches", "Develop branch", "Release branches", "Hotfix branches", "Trunk-based development alternative", "When GitFlow is overkill" }),
                }},
                new TopicGroup { Name = "CI/CD", Topics = new()
                {
                    T("cicd", "CI/CD", "devops", "Essential", "Continuous Integration and Continuous Delivery — automate build, test, and deploy.", "Every project — fast feedback, reliable deployments.", new() { "Build automation", "Automated testing", "Deployment automation", "Pipeline stages", "Artifact management", "Rollback strategies" }),
                    T("github-actions", "GitHub Actions", "devops", "Essential", "GitHub's built-in CI/CD — workflows triggered by events.", "Automating builds, tests, deployments directly from GitHub.", new() { "Workflows and jobs", "Actions marketplace", "Secrets", "Matrix builds", "Caching", "Self-hosted runners" }),
                    T("jenkins", "Jenkins", "devops", "Familiarity", "The most widely used open-source CI/CD server.", "Legacy pipelines, complex build requirements, self-hosted CI.", new() { "Jenkinsfile (Pipeline as Code)", "Plugins", "Agents and nodes", "Blue Ocean UI", "Shared libraries", "Docker integration" }),
                }},
                new TopicGroup { Name = "Containers & Orchestration", Topics = new()
                {
                    T("docker", "Docker", "devops", "Essential", "Containerisation platform that packages applications with their dependencies.", "Consistent environments, microservices, CI/CD pipelines.", new() { "Dockerfile", "Images and containers", "Multi-stage builds", "Docker Hub", "Networking", "Volumes" }),
                    T("docker-compose", "Docker Compose", "devops", "Essential", "Define and run multi-container applications with a single YAML file.", "Local development, testing multi-service architectures.", new() { "docker-compose.yml", "Services", "Networks", "Volumes", "Environment variables", "Profiles" }),
                    T("kubernetes", "Kubernetes", "devops", "Essential", "Container orchestration platform for automating deployment, scaling, and management.", "Production container workloads, microservices, auto-scaling, self-healing.", new() { "Pods and Deployments", "Services and Ingress", "ConfigMaps and Secrets", "Namespaces", "Horizontal Pod Autoscaler", "Helm charts" }),
                    T("helm", "Helm", "devops", "Essential", "Package manager for Kubernetes — manages complex deployments with charts.", "Deploying and managing applications on Kubernetes.", new() { "Charts", "Values", "Releases", "Repositories", "Templating", "Rollback" }),
                }},
                new TopicGroup { Name = "Infrastructure as Code", Topics = new()
                {
                    T("terraform", "Terraform", "devops", "Essential", "HashiCorp's IaC tool — define and provision infrastructure across cloud providers.", "Multi-cloud infrastructure, reproducible environments, infrastructure versioning.", new() { "HCL syntax", "Providers", "State management", "Modules", "Workspaces", "Plan and Apply" }),
                    T("ansible", "Ansible", "devops", "Familiarity", "Agentless automation tool for configuration management and application deployment.", "Server configuration, application deployment, orchestration.", new() { "Playbooks", "Inventory", "Roles", "Modules", "Variables and templates", "Idempotency" }),
                }},
            }
        },

        // ── 11. Monitoring ───────────────────────────────────────────
        new Category
        {
            Order = 11, Slug = "monitoring", Title = "Monitoring",
            Icon = "📊", Description = "Observability tools for metrics, logs, traces, and alerting.",
            Groups = new()
            {
                new TopicGroup { Name = "Observability Stack", Topics = new()
                {
                    T("opentelemetry", "OpenTelemetry", "monitoring", "Essential", "Vendor-neutral standard for collecting metrics, logs, and traces.", "Any production application — future-proof observability that works with any backend.", new() { "Traces, Metrics, Logs", "SDKs and auto-instrumentation", "Exporters", "Collector", "Context propagation", ".NET integration" }),
                    T("grafana", "Grafana", "monitoring", "Essential", "Open-source dashboarding and visualisation platform.", "Building operational dashboards for metrics, logs, and traces.", new() { "Dashboards", "Panels and visualisations", "Data sources", "Alerting", "Variables and templates", "Grafana Cloud" }),
                    T("prometheus", "Prometheus", "monitoring", "Essential", "Open-source metrics collection and alerting toolkit.", "Collecting and querying application and infrastructure metrics.", new() { "Pull-based collection", "PromQL", "Exporters", "Alertmanager", "Service discovery", "Recording rules" }),
                    T("loki", "Loki", "monitoring", "Essential", "Grafana's log aggregation system — like Prometheus but for logs.", "Centralised logging that integrates seamlessly with Grafana.", new() { "Labels-based", "LogQL", "Promtail agent", "Storage backends", "Multi-tenancy", "Cost-effective vs ELK" }),
                    T("jaeger", "Jaeger", "monitoring", "Essential", "Open-source distributed tracing platform.", "Tracing requests across microservices to find latency bottlenecks.", new() { "Spans and traces", "Sampling strategies", "Service dependencies", "Comparison with Zipkin", "OpenTelemetry integration", "Jaeger UI" }),
                    T("elk", "ELK Stack", "monitoring", "Essential", "Elasticsearch, Logstash, Kibana — the classic log analytics stack.", "Log aggregation, full-text log search, log analytics dashboards.", new() { "Elasticsearch (storage)", "Logstash (ingestion)", "Kibana (visualisation)", "Filebeat", "Index lifecycle", "vs Loki" }),
                    T("monitoring-cloudwatch", "CloudWatch", "monitoring", "Essential", "AWS's native monitoring service — metrics, logs, alarms, dashboards.", "Monitoring AWS resources when you're already in the AWS ecosystem.", new() { "Metrics and custom metrics", "Log Insights", "Alarms", "Dashboards", "Contributor Insights", "Anomaly detection" }),
                }},
            }
        },

        // ── 12. Messaging ────────────────────────────────────────────
        new Category
        {
            Order = 12, Slug = "messaging", Title = "Messaging",
            Icon = "📨", Description = "Message brokers and event streaming platforms for asynchronous communication.",
            Groups = new()
            {
                new TopicGroup { Name = "Message Brokers", Topics = new()
                {
                    T("rabbitmq", "RabbitMQ", "messaging", "Essential", "The most widely deployed open-source message broker. Rich routing and delivery guarantees.", "Task queues, pub/sub, routing, when you need message acknowledgment and DLQs.", new() { "Exchanges and queues", "Routing (direct, topic, fanout)", "Acknowledgments", "Dead-letter queues", "Clustering", "Management UI" }),
                    T("kafka", "Kafka", "messaging", "Essential", "Distributed event streaming platform for high-throughput, fault-tolerant messaging.", "Event streaming, log aggregation, real-time data pipelines, event sourcing.", new() { "Topics and partitions", "Consumer groups", "Offset management", "Exactly-once semantics", "Kafka Streams", "Connect" }),
                    T("messaging-sqs", "SQS", "messaging", "Essential", "AWS's fully managed message queuing service.", "Simple queue-based decoupling on AWS.", new() { "Standard vs FIFO", "Visibility timeout", "Dead-letter queues", "Long polling", "Batch processing", "Lambda integration" }),
                    T("messaging-sns", "SNS", "messaging", "Essential", "AWS's pub/sub notification service for fan-out messaging.", "Broadcasting events to multiple subscribers.", new() { "Topics and subscriptions", "Fan-out to SQS", "Message filtering", "FIFO topics", "SMS/Email delivery", "Mobile push" }),
                    T("messaging-eventbridge", "EventBridge", "messaging", "Essential", "AWS's serverless event bus for event-driven architectures.", "Event routing between AWS services and custom applications.", new() { "Event bus", "Rules and targets", "Schema registry", "Archive and replay", "Cross-account events", "Scheduler" }),
                    T("activemq", "ActiveMQ", "messaging", "Familiarity", "Enterprise-grade message broker supporting JMS, AMQP, MQTT, and more.", "Legacy Java applications, when you need JMS compatibility.", new() { "JMS support", "Multiple protocols", "Master-slave", "Network of brokers", "Persistence", "AWS Amazon MQ" }),
                    T("azure-service-bus", "Azure Service Bus", "messaging", "Familiarity", "Microsoft's enterprise message broker — understand the concept even if AWS is your focus.", "Azure-based applications, enterprise integration patterns.", new() { "Queues and Topics", "Sessions", "Scheduled messages", "Dead-letter queues", "Duplicate detection", "vs RabbitMQ/SQS" }),
                }},
            }
        },

        // ── 13. APIs ─────────────────────────────────────────────────
        new Category
        {
            Order = 13, Slug = "apis", Title = "APIs",
            Icon = "🔌", Description = "API design styles, protocols, and documentation standards.",
            Groups = new()
            {
                new TopicGroup { Name = "Styles & Protocols", Topics = new()
                {
                    T("rest", "REST", "apis", "Essential", "The dominant API architectural style. Resource-oriented, stateless, HTTP-based.", "Most public and internal APIs — the default choice for web services.", new() { "Resources and URIs", "HTTP methods (GET/POST/PUT/DELETE)", "Status codes", "HATEOAS", "Idempotency", "Best practices" }),
                    T("graphql", "GraphQL", "apis", "Essential", "Query language for APIs — clients request exactly the data they need.", "When clients have diverse data needs, mobile apps, aggregating multiple services.", new() { "Schema and types", "Queries and mutations", "Resolvers", "Subscriptions", "N+1 problem", "vs REST trade-offs" }),
                    T("grpc-api", "gRPC", "apis", "Essential", "High-performance RPC using Protocol Buffers. Strongly typed, bi-directional streaming.", "Service-to-service communication where performance and contracts matter.", new() { "Protocol Buffers", "Unary and streaming", "Code generation", "Deadlines", "Load balancing", "gRPC-Web" }),
                    T("websockets", "WebSockets", "apis", "Essential", "Full-duplex communication over a single TCP connection.", "Real-time features — chat, live updates, gaming, collaborative editing.", new() { "Connection lifecycle", "Message framing", "Heartbeats", "Scaling challenges", "Authentication", "vs SSE" }),
                    T("signalr-api", "SignalR", "apis", "Essential", "ASP.NET Core's abstraction over WebSockets with automatic fallback and rich features.", "Real-time .NET applications — simpler than raw WebSockets with hub-based model.", new() { "Hubs", "Strongly-typed clients", "Groups", "Streaming", "Scale-out", "Authentication" }),
                }},
                new TopicGroup { Name = "Documentation", Topics = new()
                {
                    T("openapi", "OpenAPI", "apis", "Essential", "The standard specification for describing REST APIs.", "Every REST API should have an OpenAPI spec — enables code generation, testing, documentation.", new() { "OpenAPI 3.x", "Paths and operations", "Schemas and components", "Security schemes", "Code generation", "NSwag/Swashbuckle" }),
                    T("swagger", "Swagger", "apis", "Essential", "Tooling around OpenAPI — UI, editor, and code generation.", "Exploring and testing APIs interactively during development.", new() { "Swagger UI", "Swagger Editor", "Code generation", "Swashbuckle (ASP.NET Core)", "Try it out", "Custom themes" }),
                }},
            }
        },

        // ── 14. Enterprise Patterns ──────────────────────────────────
        new Category
        {
            Order = 14, Slug = "enterprise-patterns", Title = "Enterprise Patterns",
            Icon = "🏛️", Description = "Production-grade patterns for reliability, deployment, and data management.",
            Groups = new()
            {
                new TopicGroup { Name = "Deployment", Topics = new()
                {
                    T("feature-flags", "Feature Flags", "enterprise-patterns", "Essential", "Toggle features on/off without deploying new code. Decouple deployment from release.", "Progressive rollouts, A/B testing, kill switches, trunk-based development.", new() { "Boolean flags", "Percentage rollout", "User targeting", "LaunchDarkly / Unleash", "ASP.NET Core feature management", "Flag lifecycle" }),
                    T("blue-green-deployment", "Blue/Green Deployment", "enterprise-patterns", "Essential", "Run two identical environments — switch traffic between them for zero-downtime deploys.", "Production deployments where you need instant rollback capability.", new() { "Two environments", "Traffic switching", "Database considerations", "Instant rollback", "Cost implications", "AWS implementation" }),
                    T("canary-deployment", "Canary Deployment", "enterprise-patterns", "Essential", "Route a small percentage of traffic to the new version, gradually increasing.", "Reducing risk — catch issues before they affect all users.", new() { "Traffic splitting", "Metrics comparison", "Automatic rollback", "Progressive delivery", "vs Blue/Green", "AWS CodeDeploy canary" }),
                }},
                new TopicGroup { Name = "Resilience", Topics = new()
                {
                    T("circuit-breaker", "Circuit Breaker", "enterprise-patterns", "Essential", "Prevents cascading failures by stopping calls to a failing service.", "Any service calling external dependencies — databases, APIs, microservices.", new() { "Closed → Open → Half-Open states", "Failure threshold", "Timeout", "Polly (.NET)", "Monitoring", "Fallback responses" }),
                    T("retry-pattern", "Retry Pattern", "enterprise-patterns", "Essential", "Automatically retries failed operations with backoff, handling transient failures.", "Network calls, database operations, any external dependency that can have transient failures.", new() { "Exponential backoff", "Jitter", "Max retries", "Polly (.NET)", "Idempotency requirement", "When NOT to retry" }),
                    T("bulkhead", "Bulkhead", "enterprise-patterns", "Essential", "Isolates components so a failure in one doesn't bring down the entire system.", "When one slow dependency shouldn't exhaust all your thread pool or connections.", new() { "Thread pool isolation", "Semaphore isolation", "Partition resources", "Polly Bulkhead", "Resource limits", "Ship compartment analogy" }),
                }},
                new TopicGroup { Name = "Data Patterns", Topics = new()
                {
                    T("cqrs-enterprise", "CQRS", "enterprise-patterns", "Essential", "Separate read and write sides for independent scaling and optimisation.", "Read-heavy apps, complex domains, different read/write models.", new() { "Command handlers", "Query handlers", "Separate data stores", "Eventual consistency", "MediatR implementation", "When it's overkill" }),
                    T("event-sourcing-enterprise", "Event Sourcing", "enterprise-patterns", "Essential", "Store state changes as immutable events — full audit trail and temporal queries.", "Financial systems, compliance, when you need 'what happened when' queries.", new() { "Event store", "Projections", "Snapshots", "Replaying", "Event versioning", "GDPR challenges" }),
                    T("saga-enterprise", "Saga", "enterprise-patterns", "Essential", "Manages long-running transactions across services with compensating actions.", "Multi-service workflows — order → payment → inventory → shipping.", new() { "Choreography", "Orchestration", "Compensating transactions", "State machine", "Timeout handling", "NServiceBus/MassTransit" }),
                    T("idempotency", "Idempotency", "enterprise-patterns", "Essential", "Operations that produce the same result regardless of how many times they're executed.", "APIs, message consumers, payment processing — anywhere retries happen.", new() { "Idempotency keys", "Database constraints", "Deduplication", "PUT vs POST", "Message deduplication", "Payment safety" }),
                    T("api-versioning", "API Versioning", "enterprise-patterns", "Essential", "Managing breaking changes in APIs without breaking existing clients.", "Any API with external consumers — evolve without disruption.", new() { "URL versioning (/v1/)", "Header versioning", "Query string", "Content negotiation", "Deprecation strategy", "ASP.NET Core API Versioning" }),
                }},
            }
        },

        // ── 15. SaaS ─────────────────────────────────────────────────
        new Category
        {
            Order = 15, Slug = "saas", Title = "SaaS",
            Icon = "💰", Description = "Software as a Service patterns — multi-tenancy, billing, and product management.",
            Groups = new()
            {
                new TopicGroup { Name = "Architecture", Topics = new()
                {
                    T("multi-tenant", "Multi-Tenant Architecture", "saas", "Essential", "Single application serving multiple customers with data isolation.", "Building SaaS products — the fundamental architecture decision.", new() { "Shared vs Isolated databases", "Tenant identification", "Data isolation strategies", "Shared infrastructure", "Noisy neighbour problem", "Tenant onboarding" }),
                    T("tenant-isolation", "Tenant Isolation", "saas", "Essential", "Ensuring one tenant's data and operations don't leak to another.", "Every multi-tenant system — the most critical SaaS requirement.", new() { "Database-level isolation", "Row-level security", "Schema-per-tenant", "Network isolation", "Compute isolation", "Testing isolation" }),
                }},
                new TopicGroup { Name = "Business Features", Topics = new()
                {
                    T("billing", "Billing", "saas", "Essential", "Payment processing, invoicing, and subscription management.", "Any SaaS product that charges money.", new() { "Stripe integration", "Invoice generation", "Payment methods", "Tax handling", "Dunning", "Revenue recognition" }),
                    T("subscription", "Subscription Management", "saas", "Essential", "Managing plans, upgrades, downgrades, and cancellations.", "SaaS products with tiered pricing and recurring billing.", new() { "Plan management", "Trial periods", "Upgrades/downgrades", "Proration", "Grace periods", "Cancellation flows" }),
                    T("usage-metering", "Usage Metering", "saas", "Essential", "Tracking and billing based on actual usage (API calls, storage, compute).", "Usage-based or hybrid pricing models.", new() { "Event collection", "Aggregation", "Rate limiting by plan", "Usage dashboards", "Billing integration", "Real-time vs batch" }),
                    T("audit-logs-saas", "Audit Logs", "saas", "Essential", "Recording who did what, when, for compliance and troubleshooting.", "Enterprise SaaS, compliance requirements, customer-facing audit trails.", new() { "Event structure", "Immutable storage", "Searchable logs", "Retention policies", "Customer-facing audit trail", "Performance considerations" }),
                    T("notifications", "Notifications", "saas", "Essential", "Email, SMS, push, and in-app notifications for user engagement.", "User onboarding, alerts, marketing, transactional messages.", new() { "Email (SendGrid, SES)", "SMS (Twilio, SNS)", "Push notifications", "In-app notifications", "Notification preferences", "Rate limiting" }),
                    T("licensing", "Licensing", "saas", "Essential", "Managing product licenses — seats, features, entitlements.", "SaaS products with per-seat or feature-based licensing.", new() { "License keys", "Seat-based licensing", "Feature entitlements", "License enforcement", "Offline validation", "Enterprise licensing" }),
                    T("white-label", "White Label", "saas", "Essential", "Allowing customers to rebrand your product as their own.", "Enterprise SaaS products, platform plays, partner channels.", new() { "Custom domains", "Branding and themes", "Email customisation", "Custom login pages", "API whitelabelling", "Multi-level branding" }),
                    T("feature-management", "Feature Management", "saas", "Essential", "Controlling feature availability per tenant, plan, or user segment.", "SaaS products with multiple plans — Basic/Pro/Enterprise features.", new() { "Feature flags per tenant", "Plan-based access", "Beta features", "Gradual rollout", "A/B testing", "Kill switches" }),
                }},
            }
        },

        // ── 16. Testing ──────────────────────────────────────────────
        new Category
        {
            Order = 16, Slug = "testing", Title = "Testing",
            Icon = "🧪", Description = "Testing strategies and methodologies for building reliable software.",
            Groups = new()
            {
                new TopicGroup { Name = "Test Types", Topics = new()
                {
                    T("unit-testing", "Unit Testing", "testing", "Essential", "Testing individual methods/classes in isolation with mocked dependencies.", "Every project — the foundation of your test pyramid.", new() { "xUnit / NUnit / MSTest", "AAA pattern (Arrange-Act-Assert)", "Mocking (Moq, NSubstitute)", "Test naming", "Code coverage", "What NOT to unit test" }),
                    T("integration-testing", "Integration Testing", "testing", "Essential", "Testing how components work together — database, APIs, external services.", "Verifying that your code works with real dependencies.", new() { "WebApplicationFactory", "TestServer", "Test database (Testcontainers)", "Fixture sharing", "Cleanup strategies", "Respawn library" }),
                    T("functional-testing", "Functional Testing", "testing", "Essential", "End-to-end tests that verify complete user workflows through the UI.", "Critical user journeys — login, purchase, registration.", new() { "Playwright / Selenium", "Page Object Model", "Test data management", "Headless browsers", "CI integration", "Flaky test management" }),
                    T("contract-testing", "Contract Testing", "testing", "Essential", "Verifying that API providers and consumers agree on the contract.", "Microservices — ensuring services can communicate without integration tests.", new() { "Pact", "Consumer-driven contracts", "Provider verification", "Contract broker", "Breaking change detection", "vs Integration testing" }),
                    T("load-testing", "Load Testing", "testing", "Essential", "Simulating concurrent users to verify system performance under load.", "Before production launch, capacity planning, SLA validation.", new() { "k6 / JMeter / Artillery", "Ramp-up patterns", "Think time", "Percentile metrics (P99)", "Baseline establishment", "Continuous load testing" }),
                    T("stress-testing", "Stress Testing", "testing", "Essential", "Pushing the system beyond normal limits to find breaking points.", "Understanding system limits, capacity planning, failure mode discovery.", new() { "Beyond normal load", "Finding breaking points", "Resource exhaustion", "Recovery behaviour", "Graceful degradation", "vs Load testing" }),
                    T("chaos-engineering", "Chaos Engineering", "testing", "Essential", "Deliberately injecting failures to build confidence in system resilience.", "Production systems that must be highly available.", new() { "Steady-state hypothesis", "Inject failures", "Netflix Chaos Monkey", "AWS Fault Injection Simulator", "Game days", "Blast radius" }),
                }},
                new TopicGroup { Name = "Methodologies", Topics = new()
                {
                    T("tdd", "TDD (Test-Driven Development)", "testing", "Essential", "Write the test first, then write the code to make it pass.", "When you want tests to drive design — cleaner APIs, better testability.", new() { "Red-Green-Refactor", "Test first", "Small increments", "Refactoring with confidence", "Design benefits", "When to skip TDD" }),
                    T("bdd", "BDD (Behaviour-Driven Development)", "testing", "Essential", "Describe behaviour in business language (Given-When-Then), then automate.", "Bridging the gap between business and development — shared understanding.", new() { "Given-When-Then", "SpecFlow (.NET)", "Feature files", "Step definitions", "Living documentation", "Stakeholder collaboration" }),
                }},
            }
        },

        // ── 17. Leadership ───────────────────────────────────────────
        new Category
        {
            Order = 17, Slug = "leadership", Title = "Leadership",
            Icon = "👔", Description = "Agile methodologies, team management, and technical leadership skills.",
            Groups = new()
            {
                new TopicGroup { Name = "Agile", Topics = new()
                {
                    T("agile", "Agile", "leadership", "Essential", "Iterative development methodology focused on delivering value in small increments.", "Every modern software team.", new() { "Agile Manifesto", "12 Principles", "Iterative delivery", "Customer collaboration", "Responding to change", "vs Waterfall" }),
                    T("scrum", "Scrum", "leadership", "Essential", "The most popular Agile framework with sprints, ceremonies, and defined roles.", "Most software teams — structured iteration with clear ceremonies.", new() { "Sprint (2-4 weeks)", "Daily standup", "Sprint planning", "Retrospective", "Sprint review", "Scrum Master / Product Owner" }),
                    T("kanban", "Kanban", "leadership", "Essential", "Visual workflow management with WIP limits and continuous flow.", "Support teams, DevOps, when sprints feel too rigid.", new() { "Kanban board", "WIP limits", "Continuous flow", "Lead time", "Cycle time", "Pull-based system" }),
                    T("safe", "SAFe (Scaled Agile Framework)", "leadership", "Familiarity", "Framework for scaling Agile across large organisations.", "Large enterprises with multiple teams working on the same product.", new() { "Program Increment", "Agile Release Train", "Portfolio level", "PI Planning", "Roles", "Criticisms" }),
                }},
                new TopicGroup { Name = "Planning & Metrics", Topics = new()
                {
                    T("sprint-planning", "Sprint Planning", "leadership", "Essential", "Deciding what to build in the next sprint and how to build it.", "Start of every sprint.", new() { "Backlog refinement", "Story selection", "Capacity planning", "Sprint goal", "Task breakdown", "Commitment" }),
                    T("estimation", "Estimation", "leadership", "Essential", "Predicting effort and complexity for upcoming work.", "Backlog refinement, capacity planning, roadmap commitments.", new() { "Story points", "T-shirt sizing", "Planning poker", "#NoEstimates", "Velocity-based forecasting", "Estimation accuracy" }),
                    T("story-points", "Story Points", "leadership", "Essential", "Relative estimation units measuring complexity rather than time.", "Sprint planning and backlog refinement.", new() { "Relative sizing", "Fibonacci sequence", "Reference stories", "Velocity tracking", "Complexity vs effort", "Common pitfalls" }),
                }},
                new TopicGroup { Name = "Technical Leadership", Topics = new()
                {
                    T("architecture-reviews", "Architecture Reviews", "leadership", "Essential", "Structured evaluation of architectural decisions and designs.", "Before major implementations — ensuring the design will meet requirements.", new() { "Review checklist", "Trade-off analysis", "Non-functional requirements", "Risk identification", "Decision documentation", "Stakeholder alignment" }),
                    T("hiring", "Hiring", "leadership", "Essential", "Building a team — interviewing, assessing, and selecting candidates.", "When your team needs to grow.", new() { "Job descriptions", "Screening", "Technical interviews", "System design interviews", "Culture fit", "Onboarding" }),
                    T("mentoring", "Mentoring", "leadership", "Essential", "Developing team members' skills through guidance and support.", "Continuous — investing in your team's growth.", new() { "1-on-1s", "Career development", "Code reviews as teaching", "Pairing", "Growth plans", "Feedback" }),
                    T("okrs", "OKRs", "leadership", "Essential", "Objectives and Key Results — goal-setting framework.", "Aligning team work with company goals.", new() { "Objectives (qualitative)", "Key Results (measurable)", "Quarterly cadence", "Scoring", "Stretch goals", "vs KPIs" }),
                    T("kpis", "KPIs", "leadership", "Essential", "Key Performance Indicators — measuring what matters.", "Tracking team and system performance.", new() { "DORA metrics", "Lead time", "Deployment frequency", "Change failure rate", "MTTR", "Business KPIs" }),
                    T("stakeholder-management", "Stakeholder Management", "leadership", "Essential", "Managing expectations and communication with non-technical stakeholders.", "Any leadership role — keeping business aligned with engineering.", new() { "Stakeholder mapping", "Communication cadence", "Status updates", "Managing expectations", "Trade-off discussions", "Technical debt communication" }),
                    T("technical-debt", "Technical Debt", "leadership", "Essential", "Managing shortcuts taken in code that will need to be repaid later.", "Every project — tracking, prioritising, and communicating debt.", new() { "Identifying debt", "Categorising severity", "Paying down debt", "Debt budget", "Communicating to stakeholders", "Prevention strategies" }),
                }},
            }
        },

        // ── 18. Business ─────────────────────────────────────────────
        new Category
        {
            Order = 18, Slug = "business", Title = "Business",
            Icon = "📈", Description = "Product strategy, SaaS metrics, and compliance requirements.",
            Groups = new()
            {
                new TopicGroup { Name = "Product", Topics = new()
                {
                    T("product-roadmap", "Product Roadmap", "business", "Essential", "Visual plan showing what you'll build and when.", "Aligning team, stakeholders, and customers on product direction.", new() { "Now/Next/Later format", "Theme-based roadmaps", "Outcome-driven", "Stakeholder alignment", "Roadmap tools", "Avoiding feature factories" }),
                    T("pricing", "Pricing", "business", "Essential", "How you charge for your product — the most impactful business decision.", "Any product generating revenue.", new() { "Value-based pricing", "Tiered plans", "Freemium", "Usage-based", "Per-seat", "Price anchoring" }),
                }},
                new TopicGroup { Name = "SaaS Metrics", Topics = new()
                {
                    T("arr", "ARR (Annual Recurring Revenue)", "business", "Essential", "Annualised value of recurring subscription revenue.", "Tracking SaaS business health and growth.", new() { "Calculation", "New ARR vs Expansion", "Churned ARR", "Net new ARR", "ARR growth rate", "Benchmarks" }),
                    T("mrr", "MRR (Monthly Recurring Revenue)", "business", "Essential", "Monthly recurring revenue from subscriptions.", "Monthly business health tracking.", new() { "New MRR", "Expansion MRR", "Churned MRR", "Net MRR", "MRR movements", "vs ARR" }),
                    T("cac", "CAC (Customer Acquisition Cost)", "business", "Essential", "Total cost of acquiring a new customer.", "Marketing efficiency, unit economics.", new() { "Calculation", "Sales + Marketing costs", "CAC payback period", "CAC by channel", "Reducing CAC", "CAC:LTV ratio" }),
                    T("ltv", "LTV (Lifetime Value)", "business", "Essential", "Total revenue expected from a customer over their lifetime.", "Understanding customer value, marketing budget allocation.", new() { "Calculation", "LTV:CAC ratio (>3:1)", "Cohort analysis", "Improving LTV", "Gross margin LTV", "Predictive LTV" }),
                    T("churn", "Churn", "business", "Essential", "The rate at which customers stop paying or using your product.", "Understanding retention problems and revenue predictability.", new() { "Revenue churn vs Logo churn", "Voluntary vs Involuntary", "Churn analysis", "Reducing churn", "Negative churn", "Benchmarks by segment" }),
                    T("roi", "ROI (Return on Investment)", "business", "Essential", "Measuring the return generated by an investment.", "Justifying projects, budgets, and technology decisions.", new() { "Calculation", "ROI of technical debt", "ROI of automation", "Time to value", "TCO (Total Cost of Ownership)", "Presenting ROI to stakeholders" }),
                }},
                new TopicGroup { Name = "Compliance", Topics = new()
                {
                    T("gdpr", "GDPR", "business", "Essential", "EU regulation for data protection and privacy.", "Any application handling EU residents' data.", new() { "Data subject rights", "Consent management", "Data processing agreements", "Right to erasure", "DPO role", "Breach notification" }),
                    T("dpdp", "DPDP (India)", "business", "Essential", "India's Digital Personal Data Protection Act.", "Applications handling Indian users' data.", new() { "Consent requirements", "Data fiduciary obligations", "Cross-border data transfer", "Children's data", "Penalties", "Compliance checklist" }),
                    T("soc2", "SOC 2", "business", "Essential", "Security audit framework for service organisations.", "Enterprise SaaS — often required by B2B customers.", new() { "Trust Service Criteria", "Type I vs Type II", "Audit process", "Evidence collection", "Continuous compliance", "Cost and timeline" }),
                    T("iso27001", "ISO 27001", "business", "Essential", "International standard for information security management.", "Enterprise customers requiring security certifications.", new() { "ISMS", "Risk assessment", "Controls (Annex A)", "Certification process", "Continuous improvement", "vs SOC 2" }),
                    T("hipaa", "HIPAA", "business", "Familiarity", "US healthcare data protection regulation.", "Any application handling Protected Health Information (PHI).", new() { "PHI protection", "BAA agreements", "Technical safeguards", "Administrative safeguards", "Breach notification", "Minimum necessary rule" }),
                    T("pci-dss", "PCI DSS", "business", "Familiarity", "Payment card industry data security standard.", "Any application that processes, stores, or transmits credit card data.", new() { "12 requirements", "SAQ levels", "Tokenization", "Encryption", "Network segmentation", "Compliance levels" }),
                }},
            }
        },

        // ── 19. Interview Topics ─────────────────────────────────────
        new Category
        {
            Order = 19, Slug = "interview-topics", Title = "Interview Topics",
            Icon = "🎯", Description = "Core computer science and engineering concepts frequently asked in interviews.",
            Groups = new()
            {
                new TopicGroup { Name = "Principles & Patterns", Topics = new()
                {
                    T("solid", "SOLID Principles", "interview-topics", "Essential", "Five principles for writing maintainable, extensible object-oriented code.", "Design discussions, code reviews, architecture conversations.", new() { "Single Responsibility", "Open/Closed", "Liskov Substitution", "Interface Segregation", "Dependency Inversion", "Real-world C# examples" }),
                    T("design-patterns-gof", "Design Patterns (GoF)", "interview-topics", "Essential", "23 classic patterns from the Gang of Four — reusable solutions to common problems.", "Interviews, code design, recognising patterns in frameworks.", new() { "Creational (Factory, Singleton, Builder)", "Structural (Adapter, Decorator, Proxy)", "Behavioural (Observer, Strategy, Command)", "When to apply", "Anti-patterns", ".NET examples" }),
                }},
                new TopicGroup { Name = "Data & Algorithms", Topics = new()
                {
                    T("acid", "ACID Properties", "interview-topics", "Essential", "Atomicity, Consistency, Isolation, Durability — guarantees of relational transactions.", "Database discussions, system design, ensuring data integrity.", new() { "Atomicity", "Consistency", "Isolation levels", "Durability", "ACID vs BASE", "Transaction isolation" }),
                    T("cap-interview", "CAP Theorem", "interview-topics", "Essential", "In a distributed system, you can only guarantee two of three: Consistency, Availability, Partition tolerance.", "System design interviews, database selection, distributed system trade-offs.", new() { "Consistency", "Availability", "Partition Tolerance", "CP systems (HBase)", "AP systems (Cassandra)", "PACELC" }),
                    T("base", "BASE", "interview-topics", "Essential", "Basically Available, Soft-state, Eventually consistent — the NoSQL counterpart to ACID.", "NoSQL discussions, eventual consistency design, distributed systems.", new() { "Basically Available", "Soft State", "Eventually Consistent", "vs ACID", "Use cases", "Trade-offs" }),
                    T("big-o", "Big O Notation", "interview-topics", "Essential", "Describes algorithm efficiency — how performance scales with input size.", "Every coding interview, choosing algorithms and data structures.", new() { "O(1), O(log n), O(n), O(n log n), O(n²)", "Time vs Space complexity", "Best/Average/Worst case", "Amortised analysis", "Common operations", "Practical implications" }),
                    T("data-structures", "Data Structures", "interview-topics", "Essential", "Fundamental ways to organise and store data in memory.", "Coding interviews, choosing the right structure for performance.", new() { "Arrays and Lists", "Hash tables / Dictionaries", "Trees (BST, AVL, Red-Black)", "Graphs", "Stacks and Queues", "Heaps" }),
                    T("algorithms", "Algorithms", "interview-topics", "Essential", "Step-by-step procedures for solving computational problems.", "Coding interviews, optimising solutions.", new() { "Sorting (Quick, Merge, Heap)", "Searching (Binary, BFS, DFS)", "Dynamic programming", "Greedy algorithms", "Backtracking", "Sliding window" }),
                }},
                new TopicGroup { Name = "Concurrency & Memory", Topics = new()
                {
                    T("threading", "Threading", "interview-topics", "Essential", "Running multiple threads of execution concurrently.", "Performance, parallel processing, understanding async internals.", new() { "Thread vs ThreadPool", "Task Parallel Library", "Parallel.ForEach", "Thread synchronisation", "async/await vs threads", "Thread safety" }),
                    T("concurrency", "Concurrency", "interview-topics", "Essential", "Managing multiple operations that overlap in time.", "Shared resources, race conditions, parallel processing.", new() { "Concurrent collections", "Lock, Monitor, Semaphore", "Interlocked operations", "ReaderWriterLockSlim", "Concurrent vs Parallel", "Immutability" }),
                    T("deadlocks", "Deadlocks", "interview-topics", "Essential", "Two or more threads waiting for each other, creating a permanent block.", "Debugging production issues, designing lock-free algorithms.", new() { "Four conditions (Coffman)", "Detection", "Prevention", "async deadlocks", "Lock ordering", "Timeout-based breaking" }),
                    T("memory-leaks", "Memory Leaks", "interview-topics", "Essential", "Objects that should be collected but aren't — growing memory over time.", "Production debugging, performance tuning.", new() { "Event handler leaks", "Static references", "Large Object Heap fragmentation", "IDisposable patterns", "dotnet-dump / dotMemory", "WeakReference" }),
                    T("garbage-collection", "Garbage Collection", "interview-topics", "Essential", "Automatic memory management — how .NET reclaims unused memory.", "Performance interviews, understanding runtime behaviour.", new() { "Generational GC", "Roots and reachability", "Finalizers", "GC.Collect (don't!)", "Server vs Workstation", "GC pressure indicators" }),
                }},
            }
        },

        // ── 20. Soft Skills ──────────────────────────────────────────
        new Category
        {
            Order = 20, Slug = "soft-skills", Title = "Soft Skills",
            Icon = "🤝", Description = "Non-technical skills that make the difference between a good developer and a great leader.",
            Groups = new()
            {
                new TopicGroup { Name = "Communication & Leadership", Topics = new()
                {
                    T("communication", "Communication", "soft-skills", "Essential", "Clear, concise communication is the most important skill for any senior role.", "Every interaction — standups, design reviews, stakeholder meetings, written docs.", new() { "Written vs verbal", "Audience awareness", "Active listening", "Asking the right questions", "Status updates", "Difficult conversations" }),
                    T("leadership-skill", "Leadership", "soft-skills", "Essential", "Guiding teams, making decisions, and taking responsibility for outcomes.", "Any role beyond individual contributor.", new() { "Leading by example", "Decision making", "Delegation", "Building trust", "Accountability", "Servant leadership" }),
                    T("negotiation", "Negotiation", "soft-skills", "Essential", "Finding mutually beneficial outcomes in discussions about scope, timeline, and resources.", "Sprint planning, project scoping, salary discussions, vendor contracts.", new() { "BATNA", "Win-win mindset", "Scope negotiation", "Timeline discussions", "Salary negotiation", "Contract negotiation" }),
                    T("conflict-resolution", "Conflict Resolution", "soft-skills", "Essential", "Resolving disagreements constructively without damaging relationships.", "Technical disagreements, team friction, cross-team misalignment.", new() { "Address early", "Focus on facts", "Seek understanding", "Find common ground", "Escalation paths", "Post-conflict follow-up" }),
                    T("technical-writing", "Technical Writing", "soft-skills", "Essential", "Writing clear documentation, ADRs, RFCs, and design documents.", "Architecture decisions, API documentation, onboarding guides, blog posts.", new() { "Audience-appropriate", "Structure and formatting", "ADR templates", "RFC process", "Diagrams", "Editing and review" }),
                    T("public-speaking", "Public Speaking", "soft-skills", "Essential", "Presenting ideas to groups — from standups to conference talks.", "Sprint demos, architecture presentations, conference talks, teaching.", new() { "Preparation", "Storytelling", "Slide design", "Handling Q&A", "Managing nervousness", "Practice techniques" }),
                    T("decision-making", "Decision Making", "soft-skills", "Essential", "Making timely, informed decisions with incomplete information.", "Architecture choices, technology selection, prioritisation.", new() { "Decision frameworks", "Reversible vs irreversible", "Data-driven decisions", "Bias awareness", "Documenting decisions", "Disagree and commit" }),
                    T("coaching", "Coaching", "soft-skills", "Essential", "Helping others find their own solutions rather than giving answers.", "1-on-1s, code reviews, career development conversations.", new() { "Asking questions", "Active listening", "Growth mindset", "Socratic method", "Feedback techniques", "Coaching vs Mentoring" }),
                    T("time-management", "Time Management", "soft-skills", "Essential", "Prioritising work, managing interruptions, and maintaining focus.", "Daily work — especially as responsibilities grow.", new() { "Eisenhower matrix", "Time blocking", "Deep work", "Meeting management", "Context switching cost", "Saying no" }),
                }},
            }
        },
    };

    private static Topic T(string slug, string title, string catSlug, string level, string why, string when, List<string> keyPoints,
        string content = "", string architectPerspective = "", List<string>? interviewQuestions = null) =>
        new() { Slug = slug, Title = title, CategorySlug = catSlug, Level = level, Why = why, When = when, KeyPoints = keyPoints,
                Content = content, ArchitectPerspective = architectPerspective, InterviewQuestions = interviewQuestions ?? new() };
}
