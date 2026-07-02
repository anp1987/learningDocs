namespace learningDocs.Data;

/// <summary>
/// Detailed learning content for topics — separated from TopicRepository
/// to keep files manageable. Call EnrichAll() after building categories.
/// </summary>
public static partial class TopicContent
{
    public static void EnrichAll(List<Models.Category> categories)
    {
        var lookup = categories
            .SelectMany(c => c.Groups.SelectMany(g => g.Topics))
            .ToDictionary(t => $"{t.CategorySlug}/{t.Slug}");

        foreach (var (key, content, arch, questions) in AllContent())
        {
            if (lookup.TryGetValue(key, out var topic))
            {
                topic.Content = content;
                topic.ArchitectPerspective = arch;
                topic.InterviewQuestions = questions;
            }
        }
    }

    // ─────────────────────────────────────────────────────────────────
    // Returns (categorySlug/topicSlug, content, architectPerspective, interviewQuestions)
    // ─────────────────────────────────────────────────────────────────
    private static IEnumerable<(string key, string content, string arch, List<string> questions)> AllContent()
    {
        foreach (var item in ArchitectureContent()) yield return item;
        foreach (var item in ArchitectureExtraContent()) yield return item;
        foreach (var item in SystemDesignContent()) yield return item;
        foreach (var item in DotNetEcosystemContent()) yield return item;
        foreach (var item in DotNetEcosystemExtraContent()) yield return item;
        foreach (var item in ProgrammingLanguagesContent()) yield return item;
    }

    // ─────────────────────────────────────────────────────────────────
    //  CATEGORY 3 — ARCHITECTURE
    // ─────────────────────────────────────────────────────────────────
    private static IEnumerable<(string key, string content, string arch, List<string> questions)> ArchitectureContent()
    {

        // ── Monolith ─────────────────────────────────────────────────
        yield return ("architecture/monolith",
        @"<h5>What Is a Monolith?</h5>
<p>A monolithic architecture deploys the entire application as a <strong>single unit</strong> — one codebase, one build artifact, one deployment. All modules (UI, business logic, data access) live in the same process and share the same database.</p>

<h5>How It Works</h5>
<p>In a typical .NET monolith, you have one solution with projects like <code>Web</code>, <code>Application</code>, <code>Domain</code>, and <code>Infrastructure</code>. A single <code>dotnet publish</code> produces one deployable artifact. All modules communicate through in-process method calls — no network hops, no serialization overhead.</p>

<h5>Advantages</h5>
<ul>
  <li><strong>Simplicity</strong> — one repo, one CI/CD pipeline, one deployment, one debug session.</li>
  <li><strong>Performance</strong> — in-process calls are orders of magnitude faster than network calls.</li>
  <li><strong>Transactions</strong> — ACID transactions span all modules effortlessly.</li>
  <li><strong>Lower operational cost</strong> — no service mesh, no distributed tracing required, fewer infrastructure components.</li>
  <li><strong>Easier debugging</strong> — set a breakpoint and step through the entire flow.</li>
</ul>

<h5>Disadvantages</h5>
<ul>
  <li><strong>Scaling</strong> — must scale the entire application even if only one module is under load.</li>
  <li><strong>Deployment risk</strong> — a bug in one module can take down the whole system.</li>
  <li><strong>Team coupling</strong> — large teams step on each other; merge conflicts increase.</li>
  <li><strong>Technology lock-in</strong> — all modules must use the same language and framework.</li>
</ul>

<h5>Real-World Example</h5>
<p>Shopify ran a monolithic Ruby on Rails app handling billions in transactions. They invested in modularising it rather than breaking into microservices. GitHub, Stack Overflow, and Basecamp are also famously monolithic. The lesson: <em>a well-structured monolith can scale far further than most people assume.</em></p>",

        @"<strong>As a CTO / Architect, you must know when to defend the monolith.</strong> In interviews, junior architects jump to microservices. Senior architects recognise that a monolith is the correct starting point for 90% of projects. Your job is to articulate <em>why</em>:

<ul>
  <li><strong>Team size matters more than technology.</strong> If you have fewer than 30–50 engineers, microservices add complexity without proportional benefit.</li>
  <li><strong>Start monolithic, modularise early, extract later.</strong> This is the pattern used by Shopify, Amazon (initially), and most successful SaaS products.</li>
  <li><strong>Cost awareness.</strong> A monolith on a single EC2 instance costs $50/month. The same functionality in 10 microservices with load balancers, service discovery, and distributed tracing can cost $2,000+/month.</li>
  <li><strong>Architect's decision framework:</strong> Start with a monolith. Add module boundaries (Modular Monolith). Only extract to microservices when you have a proven scaling bottleneck or team independence requirement.</li>
</ul>",
        new() {
            "When would you choose a monolith over microservices? Give specific criteria.",
            "How would you structure a monolith to allow future decomposition into services?",
            "A client has 5 developers and wants microservices. How do you respond?",
            "What are the scaling limits of a monolith and how do you address them?",
            "How do you handle deployments in a monolith with 20 developers?"
        });

        // ── Modular Monolith ─────────────────────────────────────────
        yield return ("architecture/modular-monolith",
        @"<h5>What Is a Modular Monolith?</h5>
<p>A modular monolith is a single deployable application where the codebase is divided into <strong>well-defined, loosely coupled modules</strong>. Each module has its own domain, its own data access, and communicates with other modules through defined interfaces — not by directly accessing each other's database tables or internal classes.</p>

<h5>How It Differs from a Regular Monolith</h5>
<table class='table table-bordered table-sm'>
  <thead><tr><th>Aspect</th><th>Traditional Monolith</th><th>Modular Monolith</th></tr></thead>
  <tbody>
    <tr><td>Module boundaries</td><td>Blurred — anything calls anything</td><td>Strict — public API per module</td></tr>
    <tr><td>Database access</td><td>Shared tables across modules</td><td>Each module owns its tables</td></tr>
    <tr><td>Internal communication</td><td>Direct class references</td><td>Through interfaces or in-process events</td></tr>
    <tr><td>Deployment</td><td>Single unit</td><td>Single unit (same)</td></tr>
    <tr><td>Path to microservices</td><td>Painful rewrite</td><td>Extract module → service</td></tr>
  </tbody>
</table>

<h5>Implementation in .NET</h5>
<p>Each module is a separate project (or set of projects) within the solution:</p>
<pre><code>src/
├── Modules/
│   ├── Orders/
│   │   ├── Orders.Domain/
│   │   ├── Orders.Application/
│   │   ├── Orders.Infrastructure/
│   │   └── Orders.Api/          ← Controllers/endpoints for this module
│   ├── Inventory/
│   │   ├── Inventory.Domain/
│   │   └── ...
│   └── Shared.Kernel/           ← Shared base classes, events
├── Host/                        ← Single ASP.NET Core host wires all modules
</code></pre>

<h5>Module Communication</h5>
<ul>
  <li><strong>In-process events</strong> — Module A publishes <code>OrderPlacedEvent</code>; Module B handles it via MediatR notifications. No network hop, but fully decoupled.</li>
  <li><strong>Module interfaces</strong> — Module B exposes <code>IInventoryService</code>; Module A depends on the interface, not the implementation.</li>
  <li><strong>Shared Kernel</strong> — Base entity classes, common value objects, and integration event contracts that all modules agree on.</li>
</ul>

<h5>Data Isolation</h5>
<p>Each module uses its own <code>DbContext</code> with its own set of tables. Cross-module queries go through the module's public API, never through direct table joins. This is what makes future extraction possible — the module already owns its data.</p>",

        @"<strong>The Modular Monolith is the architect's sweet spot.</strong> In CTO/Architect interviews, this is where you demonstrate maturity:

<ul>
  <li><strong>It's the answer to 'monolith vs microservices.'</strong> The correct answer is usually neither — it's a modular monolith. You get module independence, clear boundaries, and testable components without distributed system complexity.</li>
  <li><strong>Extraction strategy.</strong> When a module needs independent scaling, you extract it into a microservice. The interfaces and events are already in place — you just change the transport from in-process to HTTP/messaging.</li>
  <li><strong>Team structure alignment.</strong> Each team owns one or more modules. They can develop independently within the same repo, with clear contracts between modules.</li>
  <li><strong>Real cost savings.</strong> You avoid API gateways, service meshes, distributed tracing, eventual consistency bugs, and 10× the infrastructure of microservices — until you actually need them.</li>
  <li><strong>Decision record:</strong> Document WHY you chose modular monolith in an ADR. Revisit when team size exceeds 40 engineers or a module needs independent scaling.</li>
</ul>",
        new() {
            "How do you enforce module boundaries in a monolith? What prevents developers from violating them?",
            "Walk me through extracting a module into a microservice. What changes?",
            "How do you handle cross-module transactions in a modular monolith?",
            "What tooling or patterns do you use to detect boundary violations?",
            "Compare modular monolith to microservices — when does each make sense?"
        });

        // ── Microservices ────────────────────────────────────────────
        yield return ("architecture/microservices",
        @"<h5>What Are Microservices?</h5>
<p>Microservices is an architectural style where the application is composed of <strong>small, independently deployable services</strong>, each owning its own data and communicating over the network (HTTP, gRPC, messaging). Each service is built, deployed, and scaled independently.</p>

<h5>Core Principles</h5>
<ul>
  <li><strong>Single Responsibility</strong> — each service does one thing well (Orders, Payments, Notifications).</li>
  <li><strong>Data Ownership</strong> — each service owns its database. No shared databases.</li>
  <li><strong>Independent Deployment</strong> — deploy one service without deploying others.</li>
  <li><strong>Technology Freedom</strong> — each service can use a different language, framework, or database.</li>
  <li><strong>Organisational Alignment</strong> — Conway's Law: system structure mirrors team structure.</li>
</ul>

<h5>Communication Patterns</h5>
<table class='table table-bordered table-sm'>
  <thead><tr><th>Pattern</th><th>Sync/Async</th><th>Use Case</th></tr></thead>
  <tbody>
    <tr><td>REST / HTTP</td><td>Synchronous</td><td>Simple request-response queries</td></tr>
    <tr><td>gRPC</td><td>Synchronous</td><td>High-performance internal calls</td></tr>
    <tr><td>Message Queue (SQS, RabbitMQ)</td><td>Asynchronous</td><td>Commands that don't need immediate response</td></tr>
    <tr><td>Event Bus (Kafka, SNS+SQS)</td><td>Asynchronous</td><td>Broadcasting domain events to multiple consumers</td></tr>
  </tbody>
</table>

<h5>What You Need That You Don't Need in a Monolith</h5>
<ul>
  <li><strong>Service Discovery</strong> — how services find each other (Consul, Kubernetes DNS).</li>
  <li><strong>API Gateway</strong> — single entry point for external clients (YARP, AWS API Gateway).</li>
  <li><strong>Distributed Tracing</strong> — tracking a request across 5 services (OpenTelemetry, Jaeger).</li>
  <li><strong>Circuit Breakers</strong> — preventing cascading failures (Polly).</li>
  <li><strong>Saga Pattern</strong> — managing distributed transactions without 2PC.</li>
  <li><strong>Container Orchestration</strong> — deploying and managing services (Kubernetes, ECS).</li>
</ul>

<h5>The Hidden Costs</h5>
<p>Microservices trade <strong>code complexity for operational complexity</strong>. Your code is simpler per service, but you now manage: 20+ deployments, network failures, data consistency across services, distributed debugging, and a significantly higher AWS bill. A survey by InfoQ found teams with fewer than 20 engineers often spend 40%+ of their time managing infrastructure instead of building features.</p>",

        @"<strong>As a CTO/Architect, microservices is your most heavily tested topic.</strong> Here's what separates senior architects from juniors:

<ul>
  <li><strong>Don't lead with microservices.</strong> In an interview, if you immediately propose microservices for a new product, that's a red flag. Start with the problem constraints: team size, scale requirements, deployment frequency, compliance needs.</li>
  <li><strong>The real reason for microservices is team independence, not technical scale.</strong> Amazon moved to microservices because they had 1,000+ engineers who couldn't work in the same codebase — not because a monolith couldn't handle the load.</li>
  <li><strong>Know the prerequisites.</strong> Before microservices, you need: CI/CD per service, containerisation, observability, a team mature enough to own a service end-to-end (you build it, you run it).</li>
  <li><strong>Data ownership is the hardest part.</strong> The technical challenge isn't HTTP calls — it's splitting a shared database into per-service stores and managing cross-service data consistency.</li>
  <li><strong>Cost model.</strong> Be ready to present the infrastructure cost comparison: monolith ($50–200/mo) vs microservices ($2,000–10,000/mo for the same functionality). A CTO must justify this to the board.</li>
</ul>",
        new() {
            "You're building a new SaaS product with a team of 8. Would you start with microservices? Why or why not?",
            "How do you determine service boundaries? What techniques do you use?",
            "A service is down. How does your architecture prevent cascading failures?",
            "Explain how you'd handle a distributed transaction across Order, Payment, and Inventory services.",
            "Your team adopted microservices and velocity dropped 40%. What went wrong and how do you fix it?",
            "How do you handle data consistency between services without distributed transactions?"
        });

        // ── Clean Architecture ───────────────────────────────────────
        yield return ("architecture/clean-architecture",
        @"<h5>What Is Clean Architecture?</h5>
<p>Clean Architecture, proposed by Robert C. Martin (Uncle Bob), structures code so that <strong>business rules are at the centre</strong> and everything else (frameworks, databases, UI) is a pluggable detail at the edge. The key rule: <strong>dependencies point inward</strong> — inner layers never know about outer layers.</p>

<h5>The Layers (Inside → Outside)</h5>
<ol>
  <li><strong>Entities (Domain)</strong> — Enterprise business rules. Pure C# classes with no framework dependencies. Example: <code>Order</code>, <code>Money</code>, <code>EmailAddress</code>.</li>
  <li><strong>Use Cases (Application)</strong> — Application-specific business rules. Orchestrates entities and defines <em>what</em> the system does. Example: <code>PlaceOrderCommand</code>, <code>GetOrderByIdQuery</code>.</li>
  <li><strong>Interface Adapters</strong> — Converts data between the use case format and external format. Controllers, Presenters, ViewModels, DTOs.</li>
  <li><strong>Frameworks &amp; Drivers</strong> — The outermost layer: ASP.NET Core, EF Core, external APIs, UI frameworks. These are <em>details</em> that can be swapped.</li>
</ol>

<h5>Standard .NET Project Structure</h5>
<pre><code>src/
├── Domain/              ← Entities, Value Objects, Domain Events, Interfaces
│   ├── Entities/
│   ├── ValueObjects/
│   ├── Events/
│   └── Interfaces/      ← Repository interfaces DEFINED here
├── Application/         ← Use Cases, DTOs, Validators, MediatR Handlers
│   ├── Commands/
│   ├── Queries/
│   ├── DTOs/
│   ├── Interfaces/      ← Service interfaces (email, storage)
│   └── Behaviours/      ← MediatR pipeline (logging, validation)
├── Infrastructure/      ← EF Core, external APIs, file system
│   ├── Persistence/     ← DbContext, Repositories (IMPLEMENT Domain interfaces)
│   ├── Services/        ← Email, SMS, Payment gateways
│   └── Identity/        ← Authentication providers
├── Web (or API)/        ← ASP.NET Core, Controllers, Middleware
│   ├── Controllers/
│   ├── Filters/
│   └── Program.cs       ← DI wiring
</code></pre>

<h5>The Dependency Rule</h5>
<p>The critical principle: <strong>source code dependencies only point inward.</strong></p>
<ul>
  <li><code>Domain</code> depends on nothing.</li>
  <li><code>Application</code> depends on <code>Domain</code>.</li>
  <li><code>Infrastructure</code> depends on <code>Application</code> and <code>Domain</code>.</li>
  <li><code>Web</code> depends on all layers (for DI wiring) but only calls <code>Application</code>.</li>
</ul>
<p>This means <code>Domain</code> defines <code>IOrderRepository</code>; <code>Infrastructure</code> implements it with EF Core. The domain never knows EF Core exists.</p>

<h5>Benefits for Architects</h5>
<ul>
  <li><strong>Testability</strong> — test business logic without a database, HTTP server, or any framework.</li>
  <li><strong>Framework independence</strong> — swap EF Core for Dapper, or ASP.NET for a console app, without touching business rules.</li>
  <li><strong>Enforced boundaries</strong> — project references physically prevent violations.</li>
  <li><strong>Onboarding</strong> — new developers know exactly where to put code.</li>
</ul>",

        @"<strong>Clean Architecture is the most asked architecture topic in .NET architect interviews.</strong>

<ul>
  <li><strong>Draw it on the whiteboard.</strong> You should be able to draw the concentric circles and explain the dependency rule in 2 minutes. Every interviewer expects this.</li>
  <li><strong>Know when it's overkill.</strong> For a CRUD app with 5 entities, Clean Architecture adds unnecessary ceremony. A senior architect recommends it for complex domains with 20+ entities and multiple integration points.</li>
  <li><strong>Defend the abstractions.</strong> A common pushback: 'Why abstract EF Core behind a repository? EF Core IS a repository.' Your answer: testability, and the freedom to optimise hot paths with Dapper without touching business logic.</li>
  <li><strong>Connect to DDD.</strong> Clean Architecture provides the structure; DDD provides the modelling. They are complementary — show you understand both.</li>
  <li><strong>Real-world pragmatism.</strong> Not every project needs all layers. Sometimes Application and Domain merge. A CTO knows when to simplify.</li>
</ul>",
        new() {
            "Draw the Clean Architecture layers and explain the dependency rule.",
            "Where does validation live — Domain, Application, or API layer? Why?",
            "How do you handle cross-cutting concerns (logging, caching) in Clean Architecture?",
            "Is Clean Architecture always the right choice? When would you choose something simpler?",
            "How do you prevent developers from violating the dependency rule in practice?"
        });

        // ── DDD ──────────────────────────────────────────────────────
        yield return ("architecture/ddd",
        @"<h5>What Is Domain-Driven Design?</h5>
<p>Domain-Driven Design (DDD), introduced by Eric Evans, is an approach to software development that places the <strong>business domain at the heart of the design</strong>. It provides patterns for modelling complex business logic and organising large codebases around business capabilities.</p>

<h5>Strategic Design (The Big Picture)</h5>
<p>Strategic DDD deals with how you divide a large system into manageable parts:</p>
<ul>
  <li><strong>Ubiquitous Language</strong> — A shared vocabulary between developers and business experts. If the business says 'Policy', the code has a <code>Policy</code> class, not a <code>Contract</code> class.</li>
  <li><strong>Bounded Context</strong> — A boundary within which a particular model is defined and applicable. Example: 'Customer' in the <em>Sales</em> context (has credit limit, purchase history) is different from 'Customer' in the <em>Shipping</em> context (has address, delivery preferences).</li>
  <li><strong>Context Mapping</strong> — How bounded contexts interact:
    <ul>
      <li><em>Shared Kernel</em> — two contexts share a common subset</li>
      <li><em>Customer-Supplier</em> — upstream context serves downstream</li>
      <li><em>Anti-corruption Layer (ACL)</em> — translates between contexts to prevent model pollution</li>
      <li><em>Open Host Service</em> — public API for external consumers</li>
    </ul>
  </li>
</ul>

<h5>Tactical Design (The Building Blocks)</h5>
<table class='table table-bordered table-sm'>
  <thead><tr><th>Pattern</th><th>Purpose</th><th>Example</th></tr></thead>
  <tbody>
    <tr><td><strong>Entity</strong></td><td>Has identity; tracked by ID across state changes</td><td><code>Order</code> (OrderId)</td></tr>
    <tr><td><strong>Value Object</strong></td><td>Defined by attributes, not identity; immutable</td><td><code>Money(100, ""USD"")</code>, <code>EmailAddress</code></td></tr>
    <tr><td><strong>Aggregate</strong></td><td>Cluster of entities with a root; transaction boundary</td><td><code>Order</code> (root) + <code>OrderLine</code> items</td></tr>
    <tr><td><strong>Domain Event</strong></td><td>Something that happened in the domain</td><td><code>OrderPlacedEvent</code></td></tr>
    <tr><td><strong>Repository</strong></td><td>Abstracts persistence for aggregates</td><td><code>IOrderRepository</code></td></tr>
    <tr><td><strong>Domain Service</strong></td><td>Logic that doesn't belong to a single entity</td><td><code>PricingService</code> (needs Order + Customer + Discounts)</td></tr>
    <tr><td><strong>Factory</strong></td><td>Complex object creation logic</td><td><code>OrderFactory.CreateFromQuote()</code></td></tr>
  </tbody>
</table>

<h5>Aggregate Rules</h5>
<ol>
  <li>Reference other aggregates by ID only, never by direct object reference.</li>
  <li>One transaction = one aggregate. Cross-aggregate consistency is eventual (via domain events).</li>
  <li>Aggregate root is the only entry point. External code never modifies child entities directly.</li>
  <li>Keep aggregates small. Large aggregates cause concurrency conflicts.</li>
</ol>

<h5>Anti-Corruption Layer (ACL)</h5>
<p>When integrating with a legacy system or external API, the ACL translates their model into your domain model. This prevents external concepts from leaking into your domain. In .NET, this is typically an adapter class in the Infrastructure layer.</p>",

        @"<strong>DDD is the #1 topic that separates Senior Developers from Architects in interviews.</strong>

<ul>
  <li><strong>Strategic DDD matters more than Tactical.</strong> Juniors talk about Entities and Value Objects. Architects talk about Bounded Contexts, Context Mapping, and how to decompose a business into independently evolvable models.</li>
  <li><strong>Bounded Contexts drive service boundaries.</strong> When asked 'How do you decide microservice boundaries?', the answer is Bounded Contexts — not technical layers.</li>
  <li><strong>Not every domain needs DDD.</strong> A CTO knows DDD is for complex domains with rich business rules. A CRUD app with simple data entry doesn't benefit from Aggregates and Domain Events — it just adds ceremony.</li>
  <li><strong>Ubiquitous Language is the hardest part.</strong> Getting developers to use business terms consistently is harder than any code pattern. As an architect, you enforce this through code reviews and naming conventions.</li>
  <li><strong>The aggregate boundary question is critical.</strong> In interviews, you'll be asked to model a domain. The quality of your aggregate boundaries reveals your DDD maturity.</li>
</ul>",
        new() {
            "Model an e-commerce domain: identify the Bounded Contexts and their relationships.",
            "What's the difference between an Entity and a Value Object? Give examples from a real project.",
            "How do you determine Aggregate boundaries? What are the consequences of making them too large?",
            "Two Bounded Contexts need to share data. What are your options? Which do you prefer and why?",
            "When is DDD overkill? How do you decide whether a project warrants full DDD?",
            "Explain the Anti-Corruption Layer pattern. When have you used it?"
        });

        // ── CQRS ─────────────────────────────────────────────────────
        yield return ("architecture/cqrs",
        @"<h5>What Is CQRS?</h5>
<p>Command Query Responsibility Segregation separates your application into two distinct models:</p>
<ul>
  <li><strong>Command Side (Write)</strong> — Handles state changes: <code>PlaceOrder</code>, <code>UpdateProfile</code>, <code>CancelSubscription</code>. Goes through full domain validation, business rules, and persists to the write database.</li>
  <li><strong>Query Side (Read)</strong> — Handles data retrieval: <code>GetOrderById</code>, <code>ListRecentOrders</code>. Reads from an optimised read model — can be a separate database, denormalised views, or materialised projections.</li>
</ul>

<h5>Why Separate Read and Write?</h5>
<p>In most applications, reads vastly outnumber writes (often 100:1). The optimal data model for writing (normalised, enforcing invariants) is different from the optimal model for reading (denormalised, pre-joined, fast). CQRS lets you optimise each side independently.</p>

<h5>Implementation in .NET with MediatR</h5>
<pre><code>// Command — changes state
public record PlaceOrderCommand(Guid CustomerId, List&lt;OrderItem&gt; Items) : IRequest&lt;Guid&gt;;

public class PlaceOrderHandler : IRequestHandler&lt;PlaceOrderCommand, Guid&gt;
{
    public async Task&lt;Guid&gt; Handle(PlaceOrderCommand cmd, CancellationToken ct)
    {
        var order = Order.Create(cmd.CustomerId, cmd.Items);  // Domain logic
        await _repo.AddAsync(order, ct);
        await _repo.SaveChangesAsync(ct);
        return order.Id;
    }
}

// Query — reads data
public record GetOrderQuery(Guid OrderId) : IRequest&lt;OrderDto&gt;;

public class GetOrderHandler : IRequestHandler&lt;GetOrderQuery, OrderDto&gt;
{
    public async Task&lt;OrderDto&gt; Handle(GetOrderQuery query, CancellationToken ct)
    {
        // Can read from a different DbContext, Dapper, Redis, or a read-replica
        return await _readDb.Orders
            .Where(o =&gt; o.Id == query.OrderId)
            .ProjectToDto()
            .FirstOrDefaultAsync(ct);
    }
}
</code></pre>

<h5>Levels of CQRS</h5>
<table class='table table-bordered table-sm'>
  <thead><tr><th>Level</th><th>Description</th><th>Complexity</th></tr></thead>
  <tbody>
    <tr><td><strong>Same database, different models</strong></td><td>Write uses EF Core entities; Read uses Dapper with DTOs</td><td>Low</td></tr>
    <tr><td><strong>Read replicas</strong></td><td>Write goes to primary DB; Reads go to read replicas</td><td>Medium</td></tr>
    <tr><td><strong>Separate read store</strong></td><td>Write to PostgreSQL; Read from Redis/Elasticsearch</td><td>High</td></tr>
    <tr><td><strong>Event-sourced</strong></td><td>Write appends events; Read projections rebuilt from events</td><td>Very High</td></tr>
  </tbody>
</table>

<h5>Common Pitfall</h5>
<p>Don't introduce CQRS everywhere. For simple CRUD entities, the overhead of separate command/query models adds complexity without benefit. Reserve it for complex domains or performance-critical read paths.</p>",

        @"<strong>CQRS is an interview favourite because it reveals architectural depth.</strong>

<ul>
  <li><strong>Start simple.</strong> In interviews, show you understand the spectrum. Level 1 (same DB, different models) is appropriate for 80% of cases. Jumping to event-sourced CQRS for a simple app is a red flag.</li>
  <li><strong>Eventual consistency trade-off.</strong> When read and write stores are separate, reads may be stale. A CTO must decide: is 2-second staleness acceptable for this feature? For a dashboard, yes. For a bank balance, no.</li>
  <li><strong>MediatR pipeline is your secret weapon.</strong> CQRS with MediatR gives you free cross-cutting concerns: validation, logging, performance metrics, and caching — all as pipeline behaviours. This is huge for enterprise apps.</li>
  <li><strong>Scaling story.</strong> CQRS lets you scale reads independently (10 read replicas) without affecting write performance. This is the primary justification for a Solutions Architect.</li>
</ul>",
        new() {
            "Explain CQRS. When would you introduce it and when is it overkill?",
            "How do you handle eventual consistency between the write and read models?",
            "Walk me through implementing CQRS with MediatR in a .NET application.",
            "What's the relationship between CQRS and Event Sourcing? Do you always need both?",
            "A query needs data from the write model that hasn't been projected yet. How do you handle this?"
        });

        // ── Event Sourcing ───────────────────────────────────────────
        yield return ("architecture/event-sourcing",
        @"<h5>What Is Event Sourcing?</h5>
<p>Instead of storing the <strong>current state</strong> of an entity, event sourcing stores the <strong>sequence of events</strong> that led to that state. The current state is derived by replaying all events from the beginning.</p>

<h5>Traditional vs Event-Sourced</h5>
<table class='table table-bordered table-sm'>
  <thead><tr><th>Traditional (State)</th><th>Event Sourced</th></tr></thead>
  <tbody>
    <tr><td>UPDATE Orders SET Status='Shipped' WHERE Id=1</td><td>APPEND OrderShippedEvent { OrderId=1, ShippedAt=... }</td></tr>
    <tr><td>Current state only</td><td>Full history of every change</td></tr>
    <tr><td>Lost: what was the status before?</td><td>Known: every state transition, who, when, why</td></tr>
  </tbody>
</table>

<h5>Core Concepts</h5>
<ul>
  <li><strong>Event Store</strong> — An append-only log of events (EventStoreDB, PostgreSQL with events table, Cosmos DB).</li>
  <li><strong>Aggregate Rehydration</strong> — Load all events for an aggregate, replay them to rebuild current state.</li>
  <li><strong>Projections</strong> — Event handlers that build read-optimised views from events (feed CQRS read models).</li>
  <li><strong>Snapshots</strong> — Periodic state snapshots to avoid replaying thousands of events. Snapshot + events since snapshot = current state.</li>
</ul>

<h5>Benefits</h5>
<ul>
  <li><strong>Complete audit trail</strong> — every change recorded with timestamp, user, and context.</li>
  <li><strong>Temporal queries</strong> — 'What was the order status at 3pm on Tuesday?' — replay events up to that point.</li>
  <li><strong>Debugging</strong> — reproduce any bug by replaying the exact event sequence.</li>
  <li><strong>New projections</strong> — need a new report? Create a new projection and replay all events.</li>
</ul>

<h5>Challenges</h5>
<ul>
  <li><strong>Event versioning</strong> — events are immutable. When the schema changes, you need upcasters.</li>
  <li><strong>GDPR</strong> — 'right to be forgotten' conflicts with immutable events. Solutions: crypto-shredding (encrypt PII with per-user keys, delete the key).</li>
  <li><strong>Complexity</strong> — eventual consistency, projection lag, event ordering, idempotent handlers.</li>
  <li><strong>Storage growth</strong> — events accumulate forever. Snapshots and archival strategies are essential.</li>
</ul>",

        @"<strong>Event Sourcing is the most challenging architecture topic — demonstrating knowledge here sets you apart.</strong>

<ul>
  <li><strong>Know when NOT to use it.</strong> 90% of systems don't need event sourcing. Use it when you need: full audit trails (financial/legal), temporal queries, or event-driven projections. Never for a simple CRUD app.</li>
  <li><strong>GDPR is the gotcha.</strong> Every interviewer asks about GDPR with event sourcing. Know the crypto-shredding pattern: encrypt personal data in events with a per-user key; 'delete' by destroying the key.</li>
  <li><strong>Pair with CQRS.</strong> Event sourcing naturally pairs with CQRS — events feed projections that serve the read side. Presenting them together shows architectural coherence.</li>
  <li><strong>Operational readiness.</strong> A CTO must consider: team experience, debugging complexity, monitoring projections, handling projection failures, and the learning curve for new developers.</li>
</ul>",
        new() {
            "Explain event sourcing. When would you choose it over traditional state storage?",
            "How do you handle GDPR right-to-erasure with immutable events?",
            "What happens when an event schema needs to change? How do you version events?",
            "How do projections work? What happens when a projection fails or falls behind?",
            "An aggregate has 100,000 events. How do you keep rehydration performant?"
        });

        // ── Saga Pattern ─────────────────────────────────────────────
        yield return ("architecture/saga-pattern",
        @"<h5>What Is the Saga Pattern?</h5>
<p>A saga manages a <strong>distributed transaction</strong> across multiple services by breaking it into a sequence of <strong>local transactions</strong>. Each local transaction updates one service and publishes an event/message to trigger the next step. If any step fails, <strong>compensating transactions</strong> undo the previous steps.</p>

<h5>Why Not Distributed Transactions (2PC)?</h5>
<p>Two-Phase Commit (2PC) requires all participants to lock resources and coordinate — this doesn't work well in microservices because:</p>
<ul>
  <li>Services are independently deployed and may be unavailable.</li>
  <li>Locking across network boundaries creates performance bottlenecks.</li>
  <li>Most cloud databases (DynamoDB, CosmosDB) don't support 2PC.</li>
</ul>
<p>Sagas trade <strong>atomicity</strong> for <strong>availability</strong>, using eventual consistency and compensating actions instead.</p>

<h5>Two Approaches</h5>
<table class='table table-bordered table-sm'>
  <thead><tr><th>Choreography</th><th>Orchestration</th></tr></thead>
  <tbody>
    <tr><td>Each service listens for events and reacts</td><td>A central orchestrator tells each service what to do</td></tr>
    <tr><td>No single point of control</td><td>Clear single point of control</td></tr>
    <tr><td>Simple for 2–3 steps</td><td>Better for 4+ steps</td></tr>
    <tr><td>Hard to understand the full flow</td><td>Flow is visible in orchestrator code</td></tr>
    <tr><td>Risk of cyclic dependencies</td><td>Risk of orchestrator becoming a god service</td></tr>
  </tbody>
</table>

<h5>Example: Order Processing Saga (Orchestration)</h5>
<pre><code>1. OrderService   → Create Order (status: Pending)
2. PaymentService → Charge Payment
   ✗ Failed? → Compensate: Cancel Order
3. InventoryService → Reserve Stock
   ✗ Failed? → Compensate: Refund Payment, Cancel Order
4. ShippingService → Schedule Delivery
   ✗ Failed? → Compensate: Release Stock, Refund Payment, Cancel Order
5. OrderService   → Mark Order as Confirmed
</code></pre>

<h5>Compensating Transactions</h5>
<p>Every step that changes state must have a compensating action. Compensations are <strong>not rollbacks</strong> — they're new transactions that semantically undo the previous action. A refund is not the same as 'the payment never happened' — it's a new financial event.</p>

<h5>📚 Deep Dive Topics</h5>
<p>Click each topic below for detailed learning content, code examples, and interview questions:</p>
<div class='row row-cols-1 row-cols-md-2 g-2 mb-3'>
  <div class='col'><a href='/TopicDetail/architecture/choreography-saga' class='btn btn-outline-primary w-100 text-start'><strong>▸ Choreography-Based Saga</strong><br/><small class='text-muted'>Event-driven, no central coordinator</small></a></div>
  <div class='col'><a href='/TopicDetail/architecture/orchestration-saga' class='btn btn-outline-primary w-100 text-start'><strong>▸ Orchestration-Based Saga</strong><br/><small class='text-muted'>Central coordinator directs each step</small></a></div>
  <div class='col'><a href='/TopicDetail/architecture/compensating-transactions' class='btn btn-outline-primary w-100 text-start'><strong>▸ Compensating Transactions</strong><br/><small class='text-muted'>Semantic undo for distributed steps</small></a></div>
  <div class='col'><a href='/TopicDetail/architecture/saga-timeout-handling' class='btn btn-outline-primary w-100 text-start'><strong>▸ Timeout Handling</strong><br/><small class='text-muted'>Preventing sagas from hanging forever</small></a></div>
  <div class='col'><a href='/TopicDetail/architecture/saga-state-machine' class='btn btn-outline-primary w-100 text-start'><strong>▸ Saga State Machine</strong><br/><small class='text-muted'>Modelling flows as finite state machines</small></a></div>
  <div class='col'><a href='/TopicDetail/architecture/saga-failure-scenarios' class='btn btn-outline-primary w-100 text-start'><strong>▸ Failure Scenarios</strong><br/><small class='text-muted'>Handling retries, duplicates, poison messages</small></a></div>
</div>",

        @"<strong>The Saga pattern is THE distributed systems question in architect interviews.</strong>

<ul>
  <li><strong>Always mention compensating transactions.</strong> The saga isn't about the happy path — it's about failure handling. Interviewers want to hear you think about what happens when step 3 of 5 fails.</li>
  <li><strong>Orchestration vs Choreography decision.</strong> State your preference with rationale: 'I prefer orchestration for sagas with more than 3 steps because the flow is explicit and debuggable. Choreography works for simple event-driven reactions.'</li>
  <li><strong>Idempotency is critical.</strong> Messages can be delivered more than once. Every saga step handler must be idempotent — processing the same message twice should produce the same result.</li>
  <li><strong>Tooling in .NET.</strong> Mention MassTransit or NServiceBus — they have built-in saga support with state machines. This shows you've implemented sagas in practice, not just read about them.</li>
</ul>",
        new() {
            "Explain the Saga pattern. Why can't we use distributed transactions in microservices?",
            "Walk me through an order processing saga. What happens when the payment step fails after inventory was reserved?",
            "When would you choose choreography over orchestration and vice versa?",
            "How do you handle a scenario where the compensation itself fails?",
            "How do you ensure saga steps are idempotent?"
        });
    }

    // ─────────────────────────────────────────────────────────────────
    //  CATEGORY 4 — SYSTEM DESIGN
    // ─────────────────────────────────────────────────────────────────
    private static IEnumerable<(string key, string content, string arch, List<string> questions)> SystemDesignContent()
    {

        // ── Load Balancer ────────────────────────────────────────────
        yield return ("system-design/load-balancer",
        @"<h5>What Is a Load Balancer?</h5>
<p>A load balancer distributes incoming network traffic across multiple backend servers (targets), ensuring no single server is overwhelmed. It's the first component in any scalable architecture.</p>

<h5>Types of Load Balancing</h5>
<table class='table table-bordered table-sm'>
  <thead><tr><th>Type</th><th>OSI Layer</th><th>What It Sees</th><th>AWS Service</th></tr></thead>
  <tbody>
    <tr><td><strong>L4 (Transport)</strong></td><td>Layer 4</td><td>IP + Port (TCP/UDP)</td><td>NLB (Network Load Balancer)</td></tr>
    <tr><td><strong>L7 (Application)</strong></td><td>Layer 7</td><td>HTTP headers, URL path, cookies</td><td>ALB (Application Load Balancer)</td></tr>
  </tbody>
</table>

<h5>Load Balancing Algorithms</h5>
<ul>
  <li><strong>Round Robin</strong> — requests go to each server in turn. Simple but ignores server load.</li>
  <li><strong>Least Connections</strong> — sends to the server with fewest active connections. Better for varying request durations.</li>
  <li><strong>Weighted</strong> — servers with more capacity get more traffic. Useful during rolling deployments.</li>
  <li><strong>IP Hash</strong> — same client IP always goes to the same server. Provides session affinity.</li>
  <li><strong>Least Response Time</strong> — routes to the fastest server. Best for heterogeneous server fleets.</li>
</ul>

<h5>Health Checks</h5>
<p>The load balancer periodically checks if targets are healthy. Unhealthy targets are removed from the pool. Types:</p>
<ul>
  <li><strong>TCP check</strong> — can I connect on port 80? (basic)</li>
  <li><strong>HTTP check</strong> — does <code>/health</code> return 200? (recommended)</li>
  <li><strong>Deep check</strong> — does <code>/health/ready</code> confirm database and cache connectivity? (comprehensive)</li>
</ul>

<h5>Key Features</h5>
<ul>
  <li><strong>SSL/TLS Termination</strong> — decrypt HTTPS at the load balancer; backend servers handle plain HTTP.</li>
  <li><strong>Sticky Sessions</strong> — route returning users to the same server. Needed for stateful apps, avoided in stateless designs.</li>
  <li><strong>Cross-Zone</strong> — distribute traffic evenly across availability zones.</li>
  <li><strong>Connection Draining</strong> — allow in-flight requests to complete before removing a target.</li>
</ul>",

        @"<strong>Load balancing is foundational for every system design question.</strong>

<ul>
  <li><strong>Always include it in your architecture diagram.</strong> If you draw a system design without a load balancer, the interviewer will ask why.</li>
  <li><strong>ALB vs NLB decision.</strong> ALB for HTTP APIs (path-based routing, host-based routing). NLB for TCP/UDP, extreme performance, static IPs, or gRPC.</li>
  <li><strong>Cost awareness.</strong> ALBs cost ~$20/month + data processed. At scale, this is significant. A CTO considers: do we need an ALB per microservice or can we use path-based routing on a shared ALB?</li>
  <li><strong>Stateless is the goal.</strong> If you need sticky sessions, your architecture has a problem. Move sessions to Redis and make all servers interchangeable.</li>
</ul>",
        new() {
            "Explain L4 vs L7 load balancing. When would you use each?",
            "How do health checks work? What's the difference between liveness and readiness checks?",
            "You're seeing uneven traffic distribution across 5 servers. What could be wrong?",
            "How would you handle a rolling deployment with zero downtime using a load balancer?",
            "Design the load balancing layer for a system handling 100,000 requests per second."
        });

        // ── CAP Theorem ──────────────────────────────────────────────
        yield return ("system-design/cap-theorem",
        @"<h5>What Is the CAP Theorem?</h5>
<p>The CAP theorem (Eric Brewer, 2000) states that a distributed system can provide at most <strong>two of three guarantees</strong>:</p>
<ul>
  <li><strong>Consistency (C)</strong> — Every read receives the most recent write. All nodes see the same data at the same time.</li>
  <li><strong>Availability (A)</strong> — Every request receives a response (success or failure), even if some nodes are down.</li>
  <li><strong>Partition Tolerance (P)</strong> — The system continues to operate despite network partitions (messages lost or delayed between nodes).</li>
</ul>

<h5>Why You Must Choose</h5>
<p>In any distributed system, <strong>network partitions will happen</strong> (P is non-negotiable). So the real choice is: when a partition occurs, do you sacrifice Consistency or Availability?</p>
<table class='table table-bordered table-sm'>
  <thead><tr><th>Choice</th><th>Behaviour During Partition</th><th>Examples</th></tr></thead>
  <tbody>
    <tr><td><strong>CP (Consistent)</strong></td><td>Refuse requests until partition heals (preserves consistency)</td><td>HBase, MongoDB (default), Redis Cluster, ZooKeeper</td></tr>
    <tr><td><strong>AP (Available)</strong></td><td>Serve requests but data may be stale (preserves availability)</td><td>Cassandra, DynamoDB, CouchDB, DNS</td></tr>
  </tbody>
</table>

<h5>PACELC Extension</h5>
<p>Daniel Abadi extended CAP: <strong>if Partition → choose A or C; Else (normal operation) → choose Latency or Consistency.</strong></p>
<p>This is more practical because partitions are rare. The daily trade-off is consistency vs latency:</p>
<ul>
  <li><strong>PA/EL</strong> — Highly available, low latency (Cassandra, DynamoDB)</li>
  <li><strong>PC/EC</strong> — Always consistent (traditional RDBMS with synchronous replication)</li>
  <li><strong>PA/EC</strong> — Available during partitions, consistent normally (MongoDB, Cosmos DB with strong consistency)</li>
</ul>

<h5>Real-World Applications</h5>
<ul>
  <li><strong>Banking</strong> — CP. A bank balance must be consistent. Brief unavailability is better than showing wrong data.</li>
  <li><strong>Social media feed</strong> — AP. Showing a slightly stale feed is fine; being unavailable is not.</li>
  <li><strong>Shopping cart</strong> — AP. Amazon chose availability — merge conflicts on cart items are resolved at checkout.</li>
  <li><strong>Inventory count</strong> — depends. Low-stock items need CP (prevent overselling); high-stock items can tolerate AP.</li>
</ul>",

        @"<strong>CAP Theorem appears in every system design interview — at every level.</strong>

<ul>
  <li><strong>Don't just recite the definition.</strong> Interviewers want you to apply it. 'We're designing a payment system — which guarantee do we sacrifice and why?'</li>
  <li><strong>Know PACELC.</strong> Mentioning PACELC shows depth beyond the basic CAP. Most daily decisions are about latency vs consistency, not partition behaviour.</li>
  <li><strong>Per-feature decisions.</strong> A system doesn't have to be all CP or all AP. The bank account balance is CP; the transaction history feed can be AP. A good architect makes per-feature trade-offs.</li>
  <li><strong>Tunable consistency.</strong> Modern databases (Cosmos DB, Cassandra) let you tune consistency per query. Show you understand: session consistency, bounded staleness, eventual, strong.</li>
</ul>",
        new() {
            "Explain the CAP theorem. Why is partition tolerance non-negotiable?",
            "Your system needs to be globally distributed. How does CAP influence your database choice?",
            "Design a system that is CP for financial transactions but AP for reporting. How?",
            "What is PACELC and how does it extend CAP for practical system design?",
            "Give an example where you chose AP over CP. What were the consequences?"
        });

        // ── High Availability ────────────────────────────────────────
        yield return ("system-design/high-availability",
        @"<h5>What Is High Availability?</h5>
<p>High Availability (HA) is the ability of a system to remain operational and accessible even when individual components fail. It's measured in <strong>'nines'</strong>:</p>
<table class='table table-bordered table-sm'>
  <thead><tr><th>Availability</th><th>Downtime / Year</th><th>Downtime / Month</th></tr></thead>
  <tbody>
    <tr><td>99% (two nines)</td><td>3.65 days</td><td>7.3 hours</td></tr>
    <tr><td>99.9% (three nines)</td><td>8.76 hours</td><td>43.8 minutes</td></tr>
    <tr><td>99.99% (four nines)</td><td>52.6 minutes</td><td>4.38 minutes</td></tr>
    <tr><td>99.999% (five nines)</td><td>5.26 minutes</td><td>26.3 seconds</td></tr>
  </tbody>
</table>

<h5>SLA / SLO / SLI</h5>
<ul>
  <li><strong>SLI (Service Level Indicator)</strong> — The metric you measure: request latency P99, error rate, uptime.</li>
  <li><strong>SLO (Service Level Objective)</strong> — The target: 'P99 latency < 200ms' or 'uptime ≥ 99.95%'.</li>
  <li><strong>SLA (Service Level Agreement)</strong> — The contract with customers: 'If uptime drops below 99.9%, we credit 10% of monthly fee.'</li>
</ul>

<h5>HA Design Patterns</h5>
<ul>
  <li><strong>Redundancy</strong> — No single points of failure. Multiple instances of every component. At least 2 AZs.</li>
  <li><strong>Active-Active</strong> — All instances serve traffic simultaneously. Better resource utilisation.</li>
  <li><strong>Active-Passive</strong> — Standby instance takes over when the primary fails. Simpler but wastes capacity.</li>
  <li><strong>Auto-healing</strong> — Unhealthy instances automatically replaced (ASG + health checks, Kubernetes pod restarts).</li>
  <li><strong>Multi-AZ</strong> — Deploy across at least 2 Availability Zones. An AZ failure shouldn't affect the system.</li>
  <li><strong>Multi-Region</strong> — For mission-critical systems. Survive an entire region outage (adds significant complexity).</li>
</ul>

<h5>Calculating Composite Availability</h5>
<p>For components in <strong>series</strong> (all must work): multiply availabilities.<br />
Two 99.9% services in series: 0.999 × 0.999 = <strong>99.8%</strong> (worse).</p>
<p>For components in <strong>parallel</strong> (any can serve): 1 − (1 − availability)ⁿ.<br />
Two 99.9% services in parallel: 1 − (0.001 × 0.001) = <strong>99.9999%</strong> (better).</p>

<h5>The Cost of Nines</h5>
<p>Each additional nine roughly <strong>10× the cost</strong>. Going from 99.9% to 99.99% might require multi-AZ databases, automated failover, and extensive testing. A CTO must decide: what's the business value of that extra nine?</p>",

        @"<strong>High availability is a CTO-level topic because it directly impacts cost, complexity, and customer contracts.</strong>

<ul>
  <li><strong>Know your numbers.</strong> If asked 'What availability does your system provide?', you must answer with a specific number and explain what it means in downtime: '99.95% — that's about 22 minutes of downtime per month.'</li>
  <li><strong>The cost conversation.</strong> Moving from 99.9% to 99.99% might double your infrastructure bill. As CTO, you make this trade-off with the business: 'We currently lose $5,000/hour of downtime. Four nines costs $3,000/month more but saves 7 hours of downtime per year = $35,000.'</li>
  <li><strong>Multi-region is rarely necessary.</strong> Most AWS regions have had <1 hour of total outage in 5 years. Multi-region adds enormous complexity (data replication, DNS failover, conflict resolution). Justify it only when compliance or SLA demands it.</li>
  <li><strong>Error budgets.</strong> Borrow from Google's SRE: if your SLO is 99.95%, you have 0.05% error budget per month. Use it for deployments, experiments, and maintenance. When the budget is exhausted, freeze changes.</li>
</ul>",
        new() {
            "What's the difference between SLA, SLO, and SLI? Give examples for a payment API.",
            "Design a system with 99.99% availability on AWS. What components do you need?",
            "How do you calculate composite availability for a system with 5 dependent services?",
            "When is multi-region HA justified and when is it overkill?",
            "Your SLA promises 99.95% but you measured 99.8% last month. What's your action plan?"
        });

        // ── Disaster Recovery ────────────────────────────────────────
        yield return ("system-design/disaster-recovery",
        @"<h5>What Is Disaster Recovery?</h5>
<p>Disaster Recovery (DR) is the strategy for recovering from catastrophic failures — entire region outages, data corruption, ransomware, or natural disasters. It goes beyond HA (which handles component failures) to handle <strong>site-level failures</strong>.</p>

<h5>RPO and RTO — The Two Key Metrics</h5>
<table class='table table-bordered table-sm'>
  <thead><tr><th>Metric</th><th>Question It Answers</th><th>Example</th></tr></thead>
  <tbody>
    <tr><td><strong>RPO (Recovery Point Objective)</strong></td><td>How much data can we afford to lose?</td><td>RPO = 1 hour → backups every hour</td></tr>
    <tr><td><strong>RTO (Recovery Time Objective)</strong></td><td>How long can we be down?</td><td>RTO = 4 hours → must restore within 4 hours</td></tr>
  </tbody>
</table>
<p>RPO = 0 means zero data loss (requires synchronous replication). RTO = 0 means zero downtime (requires active-active multi-region). Both are expensive — business must define acceptable values.</p>

<h5>DR Strategies (Cost vs Recovery Speed)</h5>
<table class='table table-bordered table-sm'>
  <thead><tr><th>Strategy</th><th>RTO</th><th>RPO</th><th>Cost</th><th>Description</th></tr></thead>
  <tbody>
    <tr><td><strong>Backup &amp; Restore</strong></td><td>Hours</td><td>Hours</td><td>$</td><td>Regular backups to S3/Glacier. Restore to a new region when needed.</td></tr>
    <tr><td><strong>Pilot Light</strong></td><td>30–60 min</td><td>Minutes</td><td>$$</td><td>Core infrastructure (DB replicas) always running in DR region. Scale up on failover.</td></tr>
    <tr><td><strong>Warm Standby</strong></td><td>Minutes</td><td>Seconds</td><td>$$$</td><td>Scaled-down copy of production running in DR region. Scale up and switch DNS.</td></tr>
    <tr><td><strong>Multi-Site Active-Active</strong></td><td>~0</td><td>~0</td><td>$$$$</td><td>Full production in multiple regions. Traffic routed to both. Near-zero RPO/RTO.</td></tr>
  </tbody>
</table>

<h5>DR Essentials</h5>
<ul>
  <li><strong>Automated backups</strong> — RDS automated backups, S3 cross-region replication, EBS snapshots.</li>
  <li><strong>Infrastructure as Code</strong> — CloudFormation/Terraform templates to rebuild infrastructure in minutes.</li>
  <li><strong>DR drills</strong> — Test failover quarterly. A plan that hasn't been tested doesn't work.</li>
  <li><strong>Runbooks</strong> — Step-by-step playbooks for each disaster scenario.</li>
  <li><strong>Data replication</strong> — RDS Multi-AZ (synchronous), cross-region read replicas (asynchronous).</li>
</ul>",

        @"<strong>DR is where CTOs earn their salary — it's a business decision, not a technical one.</strong>

<ul>
  <li><strong>Frame it as business risk.</strong> 'What's the cost of 4 hours of downtime? If it's $100K, a $5K/month warm standby pays for itself after one incident.' This is how a CTO thinks.</li>
  <li><strong>RPO/RTO must come from the business.</strong> Don't set technical targets in a vacuum. Sit with stakeholders: 'Can we lose 1 hour of data? Can we be down for 4 hours?' The answers determine the architecture.</li>
  <li><strong>Test, test, test.</strong> 'We have a DR plan but haven't tested it' is the same as 'we don't have a DR plan.' Schedule quarterly DR drills and measure actual RTO.</li>
  <li><strong>Compliance driver.</strong> SOC 2 and ISO 27001 require documented and tested DR plans. For SaaS products targeting enterprise customers, this is non-negotiable.</li>
</ul>",
        new() {
            "Explain RPO and RTO. How do you determine the right values for a business?",
            "Compare the four DR strategies. When would you choose each?",
            "Design a DR strategy for a SaaS product with RPO=5 minutes and RTO=30 minutes on AWS.",
            "How do you test a disaster recovery plan without affecting production?",
            "Your primary region is down. Walk me through the failover process step by step."
        });

        // ── Horizontal Scaling ───────────────────────────────────────
        yield return ("system-design/horizontal-scaling",
        @"<h5>What Is Horizontal Scaling?</h5>
<p>Horizontal scaling (scaling out) adds more servers to handle increased load, rather than upgrading a single server. It's the foundation of cloud-native architecture and enables virtually unlimited capacity.</p>

<h5>Horizontal vs Vertical Scaling</h5>
<table class='table table-bordered table-sm'>
  <thead><tr><th>Aspect</th><th>Horizontal (Scale Out)</th><th>Vertical (Scale Up)</th></tr></thead>
  <tbody>
    <tr><td>How</td><td>Add more servers</td><td>Add more CPU/RAM to existing server</td></tr>
    <tr><td>Limit</td><td>Virtually unlimited</td><td>Hardware maximum</td></tr>
    <tr><td>Downtime</td><td>None (add instances while running)</td><td>Usually requires restart</td></tr>
    <tr><td>Cost</td><td>Linear (pay per instance)</td><td>Exponential (bigger servers cost disproportionately more)</td></tr>
    <tr><td>Complexity</td><td>Higher (state management, load balancing)</td><td>Lower (same code, bigger machine)</td></tr>
    <tr><td>Best for</td><td>Stateless web/API servers</td><td>Databases, single-process workloads</td></tr>
  </tbody>
</table>

<h5>Prerequisites for Horizontal Scaling</h5>
<ol>
  <li><strong>Stateless services</strong> — No in-memory session state. Move sessions to Redis/database.</li>
  <li><strong>External storage</strong> — Files on S3, not local disk. Logs to CloudWatch, not local files.</li>
  <li><strong>Load balancing</strong> — Distribute traffic across instances (ALB, NGINX).</li>
  <li><strong>Database strategy</strong> — The database is usually the bottleneck:
    <ul>
      <li>Read replicas for read scaling</li>
      <li>Connection pooling to manage connections from N app servers</li>
      <li>Caching layer (Redis) to reduce DB load</li>
      <li>Eventually: sharding for write scaling</li>
    </ul>
  </li>
  <li><strong>Shared nothing architecture</strong> — each instance should be independently replaceable.</li>
</ol>

<h5>Auto-Scaling on AWS</h5>
<p>Auto Scaling Groups (ASG) automatically add/remove EC2 instances based on metrics:</p>
<ul>
  <li><strong>Target tracking</strong> — 'Keep average CPU at 60%' — ASG adds/removes instances to maintain the target.</li>
  <li><strong>Step scaling</strong> — 'If CPU > 80% add 2 instances; if CPU > 95% add 5 instances.'</li>
  <li><strong>Scheduled</strong> — 'Add 10 instances at 9am, remove at 6pm' for predictable traffic patterns.</li>
  <li><strong>Predictive</strong> — ML-based scaling that anticipates traffic spikes before they happen.</li>
</ul>

<h5>Common Pitfalls</h5>
<ul>
  <li><strong>Database connection explosion</strong> — 20 app servers × 100 connections each = 2,000 DB connections. Use connection pooling (PgBouncer, RDS Proxy).</li>
  <li><strong>Thundering herd</strong> — all instances hit the cache simultaneously after it expires. Use jittered TTLs.</li>
  <li><strong>Cold start penalty</strong> — new instances need time to warm up. Pre-warm or use readiness checks before receiving traffic.</li>
</ul>",

        @"<strong>Every system design interview involves scaling. You must be fluent in this.</strong>

<ul>
  <li><strong>Default to horizontal for compute, vertical for databases.</strong> App servers scale horizontally easily. Databases are harder — start with vertical (bigger RDS instance), then read replicas, then caching, then sharding only if absolutely necessary.</li>
  <li><strong>Cost modelling.</strong> 'We handle 10K requests/second on 5 c6g.large instances at $300/month. To handle 100K, we need 50 instances at $3,000/month.' A CTO must connect scaling to cost.</li>
  <li><strong>Statelessness is a design choice, not an afterthought.</strong> If you build with sessions in memory, you can't scale horizontally later without refactoring. Design stateless from day one.</li>
  <li><strong>The database is always the bottleneck.</strong> In interviews, after describing horizontal scaling for app servers, always address: 'And here's how we scale the data layer...'</li>
</ul>",
        new() {
            "How do you make a web application horizontally scalable?",
            "What are the prerequisites for horizontal scaling and what breaks when you don't have them?",
            "Your application has 20 instances hitting a single PostgreSQL database. It's slowing down. What do you do?",
            "Design an auto-scaling strategy for an e-commerce site with a Black Friday traffic spike.",
            "Horizontal vs Vertical scaling — when do you use each?"
        });
    }

    // ─────────────────────────────────────────────────────────────────
    //  CATEGORY 2 — .NET ECOSYSTEM
    // ─────────────────────────────────────────────────────────────────
    private static IEnumerable<(string key, string content, string arch, List<string> questions)> DotNetEcosystemContent()
    {

        // ── CLR ──────────────────────────────────────────────────────
        yield return ("dotnet-ecosystem/clr",
        @"<h5>What Is the CLR?</h5>
<p>The Common Language Runtime is the <strong>execution engine</strong> of .NET. When you compile C# code, it becomes Intermediate Language (IL). The CLR loads IL, JIT-compiles it to native machine code, manages memory via garbage collection, handles exceptions, and enforces type safety — all at runtime.</p>

<h5>Key Responsibilities</h5>
<ul>
  <li><strong>JIT Compilation</strong> — Converts IL to native code on first execution. Tiered compilation (Tier 0 → Tier 1) optimises hot paths progressively.</li>
  <li><strong>Garbage Collection</strong> — Automatic memory management with generational collection (Gen0/Gen1/Gen2).</li>
  <li><strong>Type Safety</strong> — Enforces the type system at runtime, preventing invalid casts and memory corruption.</li>
  <li><strong>Exception Handling</strong> — Structured exception handling with stack unwinding across managed code.</li>
  <li><strong>Assembly Loading</strong> — Loads and resolves assemblies, manages versioning, handles assembly binding.</li>
  <li><strong>Thread Management</strong> — ThreadPool, synchronisation primitives, and the async state machine infrastructure.</li>
  <li><strong>Security</strong> — Code Access Security (legacy), assembly signing, and platform invoke (P/Invoke) marshaling.</li>
</ul>

<h5>CoreCLR vs .NET Framework CLR</h5>
<table class='table table-bordered table-sm'>
  <thead><tr><th>Aspect</th><th>.NET Framework CLR</th><th>CoreCLR (.NET 5+)</th></tr></thead>
  <tbody>
    <tr><td>Platform</td><td>Windows only</td><td>Cross-platform (Windows, Linux, macOS)</td></tr>
    <tr><td>Deployment</td><td>Machine-wide install</td><td>Self-contained or framework-dependent</td></tr>
    <tr><td>Source</td><td>Closed</td><td>Open source (github.com/dotnet/runtime)</td></tr>
    <tr><td>Performance</td><td>Mature but frozen</td><td>Continuously improved, significantly faster</td></tr>
    <tr><td>AOT</td><td>NGEN only</td><td>Native AOT, ReadyToRun, tiered compilation</td></tr>
  </tbody>
</table>

<h5>Managed vs Unmanaged Code</h5>
<p>Managed code runs under CLR supervision — GC, type safety, exceptions. Unmanaged code (C/C++ DLLs) runs outside the CLR via P/Invoke or COM Interop. Understanding this boundary is critical for performance-sensitive applications and native library integration.</p>",

        @"<strong>CLR knowledge separates senior .NET developers from architects.</strong>

<ul>
  <li><strong>Performance conversations.</strong> When a team says 'it's slow', an architect who understands tiered compilation, GC pauses, and thread pool starvation can diagnose the root cause — not just profile the symptoms.</li>
  <li><strong>Platform decisions.</strong> Self-contained deployment vs framework-dependent? Native AOT vs JIT? ReadyToRun for faster startup? These are architect-level decisions that require CLR understanding.</li>
  <li><strong>Migration strategy.</strong> Moving from .NET Framework to .NET 8+ requires understanding the CLR differences: assembly loading changes, missing APIs, platform-specific code.</li>
  <li><strong>Debugging production.</strong> Tools like <code>dotnet-dump</code>, <code>dotnet-trace</code>, and <code>dotnet-counters</code> interact with CLR internals. An architect must guide the team in using these.</li>
</ul>",
        new() {
            "Explain how C# code goes from source to execution. What role does the CLR play?",
            "What is tiered compilation and why does .NET use it?",
            "How does the CLR handle exceptions across managed and unmanaged code boundaries?",
            "Compare self-contained deployment vs framework-dependent. When do you choose each?",
            "What is the difference between CoreCLR and the .NET Framework CLR?"
        });

        // ── Dependency Injection ─────────────────────────────────────
        yield return ("dotnet-ecosystem/dependency-injection",
        @"<h5>What Is Dependency Injection?</h5>
<p>Dependency Injection (DI) is a design pattern where a class receives its dependencies from the outside rather than creating them internally. ASP.NET Core has a <strong>built-in DI container</strong> — it's not optional; it's the default way to manage object creation and lifetimes.</p>

<h5>The Three Service Lifetimes</h5>
<table class='table table-bordered table-sm'>
  <thead><tr><th>Lifetime</th><th>Created</th><th>Shared</th><th>Use For</th></tr></thead>
  <tbody>
    <tr><td><strong>Transient</strong></td><td>Every time requested</td><td>Never</td><td>Lightweight, stateless services</td></tr>
    <tr><td><strong>Scoped</strong></td><td>Once per request</td><td>Within the same HTTP request</td><td>DbContext, Unit of Work, per-request state</td></tr>
    <tr><td><strong>Singleton</strong></td><td>Once for application lifetime</td><td>Across all requests</td><td>Configuration, HttpClientFactory, caches</td></tr>
  </tbody>
</table>

<h5>The Captive Dependency Problem</h5>
<p>A <strong>Singleton</strong> service must never depend on a <strong>Scoped</strong> service. The scoped service would be captured in the singleton's lifetime, becoming a de-facto singleton — leading to data leaks across requests. ASP.NET Core throws an <code>InvalidOperationException</code> in Development mode when this happens.</p>
<pre><code>// ❌ WRONG — Scoped DbContext captured in Singleton
services.AddSingleton&lt;ICacheService, CacheService&gt;();  // Singleton
services.AddScoped&lt;AppDbContext&gt;();                     // Scoped
// CacheService constructor takes AppDbContext → CAPTIVE DEPENDENCY

// ✅ FIX — Inject IServiceScopeFactory, create scope when needed
public class CacheService : ICacheService
{
    private readonly IServiceScopeFactory _scopeFactory;
    public CacheService(IServiceScopeFactory factory) => _scopeFactory = factory;

    public async Task RefreshAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService&lt;AppDbContext&gt;();
        // Use db within this scope
    }
}
</code></pre>

<h5>Keyed Services (.NET 8)</h5>
<p>.NET 8 introduced keyed services — register multiple implementations of the same interface with different keys:</p>
<pre><code>builder.Services.AddKeyedSingleton&lt;INotifier, EmailNotifier&gt;(""email"");
builder.Services.AddKeyedSingleton&lt;INotifier, SmsNotifier&gt;(""sms"");

// Resolve by key
public class OrderService([FromKeyedServices(""email"")] INotifier notifier) { }
</code></pre>

<h5>Options Pattern</h5>
<p>Configuration is injected through the Options pattern — strongly-typed settings classes:</p>
<pre><code>builder.Services.Configure&lt;SmtpSettings&gt;(builder.Configuration.GetSection(""Smtp""));

public class EmailService(IOptions&lt;SmtpSettings&gt; options)
{
    private readonly SmtpSettings _settings = options.Value;
}
</code></pre>
<p>Use <code>IOptions&lt;T&gt;</code> for static config, <code>IOptionsSnapshot&lt;T&gt;</code> for per-request reload, <code>IOptionsMonitor&lt;T&gt;</code> for real-time changes.</p>",

        @"<strong>DI is the backbone of testable, maintainable .NET applications. Every architect must master it.</strong>

<ul>
  <li><strong>Lifetime mismatches cause production bugs.</strong> The captive dependency problem is the most common DI bug. In code reviews, always check: does this Singleton depend on a Scoped service?</li>
  <li><strong>DI composition root.</strong> All registrations should be in <code>Program.cs</code> (or extension methods called from there). Never call <code>new</code> on services in business logic — that's the Service Locator anti-pattern.</li>
  <li><strong>Testing advantage.</strong> DI enables replacing real services with fakes in tests: <code>builder.Services.Replace(ServiceDescriptor.Scoped&lt;IPaymentGateway, FakePaymentGateway&gt;())</code>. This is the primary reason for using DI.</li>
  <li><strong>Performance consideration.</strong> Transient services with complex dependency trees can slow startup. Profile with <code>dotnet-trace</code> if DI resolution appears in hot paths.</li>
</ul>",
        new() {
            "Explain the three DI lifetimes. Give a real example for each.",
            "What is the Captive Dependency problem? How do you detect and prevent it?",
            "How do you register and resolve multiple implementations of the same interface?",
            "When would you use IOptions vs IOptionsSnapshot vs IOptionsMonitor?",
            "How do you test a service that has dependencies injected via DI?"
        });

        // ── Middleware ────────────────────────────────────────────────
        yield return ("dotnet-ecosystem/middleware",
        @"<h5>What Is Middleware?</h5>
<p>In ASP.NET Core, middleware components form a <strong>pipeline</strong> that handles HTTP requests and responses. Each middleware can process the request, pass it to the next component, and then process the response on the way back. Think of it as a series of nested Russian dolls.</p>

<h5>The Request Pipeline</h5>
<pre><code>Request → [Exception Handler] → [HTTPS Redirect] → [Static Files] → [Routing] → [Auth] → [Endpoint]
                                                                                              ↓
Response ← [Exception Handler] ← [HTTPS Redirect] ← [Static Files] ← [Routing] ← [Auth] ← [Endpoint]
</code></pre>

<h5>Order Matters</h5>
<p>Middleware executes in the order registered. Common mistakes:</p>
<ul>
  <li>Putting <code>UseAuthentication()</code> after <code>UseEndpoints()</code> → auth never runs.</li>
  <li>Putting <code>UseExceptionHandler()</code> in the middle → exceptions from earlier middleware aren't caught.</li>
</ul>

<h5>Standard Order in ASP.NET Core</h5>
<pre><code>app.UseExceptionHandler(""/Error"");    // 1. Catches all exceptions
app.UseHsts();                          // 2. HTTP Strict Transport Security
app.UseHttpsRedirection();              // 3. Redirect HTTP → HTTPS
app.UseStaticFiles();                   // 4. Serve wwwroot files (short-circuits)
app.UseRouting();                       // 5. Match URL to endpoint
app.UseRateLimiter();                   // 6. Throttle requests
app.UseCors();                          // 7. Cross-Origin headers
app.UseAuthentication();                // 8. Who are you?
app.UseAuthorization();                 // 9. Can you do this?
app.MapControllers();                   // 10. Execute the endpoint
</code></pre>

<h5>Writing Custom Middleware</h5>
<pre><code>public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger&lt;RequestTimingMiddleware&gt; _logger;

    public RequestTimingMiddleware(RequestDelegate next, ILogger&lt;RequestTimingMiddleware&gt; logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var sw = Stopwatch.StartNew();
        await _next(context);                    // Call next middleware
        sw.Stop();
        _logger.LogInformation(""{Method} {Path} completed in {Ms}ms"",
            context.Request.Method, context.Request.Path, sw.ElapsedMilliseconds);
    }
}

// Register: app.UseMiddleware&lt;RequestTimingMiddleware&gt;();
</code></pre>

<h5>Short-Circuiting</h5>
<p>Middleware can <strong>short-circuit</strong> the pipeline by not calling <code>_next(context)</code>. Static Files middleware does this — if the file exists in <code>wwwroot</code>, it serves it directly without hitting routing, auth, or controllers.</p>",

        @"<strong>Middleware is an architect-level topic because pipeline design affects security, performance, and behaviour of every request.</strong>

<ul>
  <li><strong>Order is a security decision.</strong> Exception handling must be first. Authentication before authorisation. CORS before endpoints. Getting the order wrong creates vulnerabilities.</li>
  <li><strong>Custom middleware for cross-cutting concerns.</strong> Request logging, correlation IDs, tenant identification, API key validation — these are middleware responsibilities, not controller concerns.</li>
  <li><strong>Performance impact.</strong> Every middleware runs on every request. Heavy middleware (body logging, request validation) should be scoped to specific paths using <code>MapWhen</code> or endpoint-specific filters.</li>
  <li><strong>Branching.</strong> Use <code>Map</code> and <code>MapWhen</code> to create sub-pipelines for different URL prefixes or conditions. API endpoints might have different middleware than Razor Pages.</li>
</ul>",
        new() {
            "Explain the ASP.NET Core middleware pipeline. Why does order matter?",
            "How would you implement a correlation ID middleware that adds a unique ID to every request?",
            "What's the difference between middleware and action filters? When do you use each?",
            "A middleware is causing a 50ms overhead on every request. How do you diagnose and fix it?",
            "How do you short-circuit the middleware pipeline? Give a practical example."
        });

        // ── EF Core ──────────────────────────────────────────────────
        yield return ("dotnet-ecosystem/ef-core",
        @"<h5>What Is Entity Framework Core?</h5>
<p>EF Core is the default <strong>Object-Relational Mapper (ORM)</strong> for .NET. It maps C# classes to database tables, translates LINQ queries to SQL, tracks entity changes, and manages database migrations.</p>

<h5>DbContext — The Central Class</h5>
<pre><code>public class AppDbContext : DbContext
{
    public DbSet&lt;Order&gt; Orders =&gt; Set&lt;Order&gt;();
    public DbSet&lt;Customer&gt; Customers =&gt; Set&lt;Customer&gt;();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
</code></pre>
<p><code>DbContext</code> is the Unit of Work; <code>DbSet&lt;T&gt;</code> is the Repository. EF Core already implements both patterns — debating whether to wrap them is a common architectural discussion.</p>

<h5>Change Tracking</h5>
<p>EF Core tracks every entity loaded from the database. When you call <code>SaveChangesAsync()</code>, it compares the current state with the original and generates the minimal SQL (INSERT, UPDATE, DELETE). States:</p>
<ul>
  <li><strong>Unchanged</strong> — loaded from DB, no modifications.</li>
  <li><strong>Modified</strong> — a property was changed.</li>
  <li><strong>Added</strong> — new entity, will be INSERTed.</li>
  <li><strong>Deleted</strong> — marked for DELETE.</li>
  <li><strong>Detached</strong> — not tracked (disconnected scenarios, APIs).</li>
</ul>

<h5>Performance Patterns</h5>
<ul>
  <li><strong>No-tracking queries</strong> — <code>.AsNoTracking()</code> for read-only scenarios (50%+ faster for read-heavy APIs).</li>
  <li><strong>Split queries</strong> — <code>.AsSplitQuery()</code> for includes that produce cartesian explosions.</li>
  <li><strong>Compiled queries</strong> — <code>EF.CompileAsyncQuery()</code> to cache the query plan for hot paths.</li>
  <li><strong>Batch operations</strong> — <code>ExecuteUpdateAsync()</code> / <code>ExecuteDeleteAsync()</code> (.NET 7+) for bulk updates without loading entities.</li>
  <li><strong>Raw SQL</strong> — <code>FromSqlInterpolated()</code> when LINQ can't express the query efficiently.</li>
</ul>

<h5>Migrations</h5>
<pre><code>dotnet ef migrations add AddOrderStatus        # Generate migration
dotnet ef database update                        # Apply to DB
dotnet ef migrations script --idempotent         # Generate SQL script for CI/CD
</code></pre>
<p>For production, always use idempotent SQL scripts applied in CI/CD — never run <code>ef database update</code> against production directly.</p>

<h5>Common Pitfalls</h5>
<ul>
  <li><strong>N+1 queries</strong> — Lazy loading triggers a query for each related entity. Use <code>.Include()</code> for eager loading or projection.</li>
  <li><strong>DbContext lifetime</strong> — Scoped per request. Never inject a Scoped DbContext into a Singleton. Never share across threads.</li>
  <li><strong>Over-tracking</strong> — Loading thousands of entities into change tracker. Use <code>.AsNoTracking()</code> for read paths.</li>
</ul>",

        @"<strong>EF Core decisions impact every layer of a .NET application. Architects must guide the team on proper usage.</strong>

<ul>
  <li><strong>Repository wrapper debate.</strong> The #1 EF Core debate: wrap DbContext in repositories or use it directly? Architect's answer: for simple CRUD apps, use DbContext directly. For complex domains with DDD, wrap it — the domain layer shouldn't reference EF Core.</li>
  <li><strong>Migration strategy for CI/CD.</strong> Generate idempotent SQL scripts in your pipeline. Review them before applying. Never auto-migrate in production. Use a 'migrations approval' step in your deployment pipeline.</li>
  <li><strong>Performance at scale.</strong> EF Core is fine for 90% of queries. For the 10% that are performance-critical, use Dapper or raw SQL. The architect defines which paths get the Dapper treatment — don't mix ORMs randomly.</li>
  <li><strong>Connection pooling.</strong> With horizontal scaling, 20 app instances × 100 EF Core connections = 2,000 database connections. Use connection pooling (PgBouncer, RDS Proxy) or reduce pool sizes.</li>
</ul>",
        new() {
            "How does EF Core change tracking work? What are the performance implications?",
            "When would you choose Dapper over EF Core?",
            "How do you handle database migrations in a CI/CD pipeline?",
            "Explain the N+1 query problem. How do you detect and fix it in EF Core?",
            "Should you wrap EF Core in a Repository pattern? Argue both sides.",
            "How do you handle multi-tenant data isolation with EF Core?"
        });

        // ── async/await Internals ────────────────────────────────────
        yield return ("dotnet-ecosystem/async-await-internals",
        @"<h5>What Happens Under the Hood?</h5>
<p>When you write <code>async Task</code> and <code>await</code>, the C# compiler transforms your method into a <strong>state machine</strong>. Each <code>await</code> point becomes a state. The method pauses at each <code>await</code>, releases the thread back to the thread pool, and resumes on an available thread when the awaited operation completes.</p>

<h5>The State Machine</h5>
<pre><code>// What you write:
public async Task&lt;string&gt; GetDataAsync()
{
    var result = await _httpClient.GetStringAsync(""https://api.example.com"");
    var processed = Process(result);
    await _db.SaveAsync(processed);
    return processed;
}

// What the compiler generates (simplified):
// A struct implementing IAsyncStateMachine with:
//   - State field (0, 1, 2...)
//   - MoveNext() method with a switch on state
//   - Awaiter fields for each await point
//   - Local variable fields hoisted to the struct
</code></pre>

<h5>SynchronizationContext</h5>
<p>The <code>SynchronizationContext</code> determines which thread resumes after an <code>await</code>:</p>
<ul>
  <li><strong>ASP.NET Core</strong> — No SynchronizationContext. Resumes on any thread pool thread. This is why ASP.NET Core doesn't deadlock like ASP.NET Framework did.</li>
  <li><strong>WPF / WinForms</strong> — Has a UI SynchronizationContext. Resumes on the UI thread. This can cause deadlocks if you block with <code>.Result</code> or <code>.Wait()</code>.</li>
  <li><strong>ConfigureAwait(false)</strong> — Opts out of capturing the SynchronizationContext. Used in library code to avoid deadlocks. <em>Not needed in ASP.NET Core (no context to capture)</em>, but a best practice for reusable libraries.</li>
</ul>

<h5>ValueTask vs Task</h5>
<table class='table table-bordered table-sm'>
  <thead><tr><th>Type</th><th>Allocation</th><th>Use When</th></tr></thead>
  <tbody>
    <tr><td><code>Task&lt;T&gt;</code></td><td>Always allocates on heap</td><td>Default choice. Results are awaited, retried, or cached.</td></tr>
    <tr><td><code>ValueTask&lt;T&gt;</code></td><td>Zero allocation when result is synchronous</td><td>Hot paths where the result is often already available (cache hits).</td></tr>
  </tbody>
</table>
<p><strong>Rule:</strong> Use <code>ValueTask</code> only when profiling shows <code>Task</code> allocations are a bottleneck. <code>ValueTask</code> can only be awaited once and cannot be cached.</p>

<h5>Thread Pool Starvation</h5>
<p>The most dangerous production issue with async: <strong>blocking async code starves the thread pool.</strong></p>
<pre><code>// ❌ NEVER DO THIS — blocks a thread pool thread waiting for async work
var result = GetDataAsync().Result;    // Synchronous block
var result = GetDataAsync().GetAwaiter().GetResult();  // Same problem

// ✅ ALWAYS await
var result = await GetDataAsync();
</code></pre>
<p>When all thread pool threads are blocked waiting for async operations, no threads are available to complete those operations → deadlock.</p>

<h5>Common Pitfalls</h5>
<ul>
  <li><strong>async void</strong> — Only for event handlers. Exceptions in <code>async void</code> crash the process. Always use <code>async Task</code>.</li>
  <li><strong>Fire-and-forget</strong> — <code>_ = DoWorkAsync();</code> silently swallows exceptions. Use a background service or queue instead.</li>
  <li><strong>Unnecessary async</strong> — If a method just wraps a single async call, pass through the Task instead of awaiting it: <code>return _repo.GetAsync(id);</code> instead of <code>return await _repo.GetAsync(id);</code> (but only when there's no try-catch or using block).</li>
</ul>",

        @"<strong>async/await internals are the most common .NET architect interview deep-dive topic.</strong>

<ul>
  <li><strong>Thread pool starvation is a production killer.</strong> If you've diagnosed and fixed thread pool starvation in production, share that story in interviews. It demonstrates depth that reading alone can't provide.</li>
  <li><strong>Code review focus.</strong> As an architect, your code reviews should catch: <code>.Result</code> calls, <code>async void</code>, fire-and-forget without error handling, and unnecessary <code>async/await</code> overhead.</li>
  <li><strong>Explain ConfigureAwait like an architect.</strong> 'In library code, we use <code>ConfigureAwait(false)</code> to avoid capturing the SynchronizationContext, preventing deadlocks when the library is consumed by UI applications. In ASP.NET Core, it's not needed because there's no SynchronizationContext, but we use it anyway for library portability.'</li>
  <li><strong>ValueTask decision.</strong> Don't prematurely optimise with <code>ValueTask</code>. The architect's rule: measure first, then switch to <code>ValueTask</code> on proven hot paths where profiling shows Task allocation pressure.</li>
</ul>",
        new() {
            "Explain what happens when the compiler encounters an async method with multiple awaits.",
            "What is SynchronizationContext and how does it relate to async deadlocks?",
            "When should you use ValueTask instead of Task?",
            "How does thread pool starvation happen and how do you diagnose it in production?",
            "What's the difference between ConfigureAwait(false) and not using it? When does it matter?"
        });
    }
}
