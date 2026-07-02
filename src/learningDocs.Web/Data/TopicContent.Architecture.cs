namespace learningDocs.Data;

public static partial class TopicContent
{
    // Additional Architecture topics beyond the 8 already in TopicContent.cs
    private static IEnumerable<(string key, string content, string arch, List<string> questions)> ArchitectureExtraContent()
    {
        // ── SOA ─────────────────────────────────────────────────────
        yield return ("architecture/soa",
        @"<h5>Service-Oriented Architecture (SOA)</h5>
<p>SOA organises application capabilities as <strong>reusable services</strong> with well-defined contracts, typically using an Enterprise Service Bus (ESB) for communication. It was the dominant distributed architecture before microservices.</p>

<h5>SOA vs Microservices</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>Aspect</th><th>SOA</th><th>Microservices</th></tr></thead>
<tbody>
<tr><td>Communication</td><td>ESB (centralised)</td><td>Direct (decentralised)</td></tr>
<tr><td>Service size</td><td>Large, business-capability level</td><td>Small, single responsibility</td></tr>
<tr><td>Data sharing</td><td>Often shared databases</td><td>Database per service</td></tr>
<tr><td>Protocols</td><td>SOAP/WSDL, WS-*</td><td>REST, gRPC, async messaging</td></tr>
<tr><td>Governance</td><td>Centralised, top-down</td><td>Decentralised, team-owned</td></tr>
<tr><td>Reuse focus</td><td>Maximise reuse across enterprise</td><td>Minimise coupling between services</td></tr>
</tbody>
</table>

<h5>Enterprise Service Bus (ESB)</h5>
<p>The ESB is the <strong>central nervous system</strong> of SOA — it handles message routing, transformation, protocol mediation, and orchestration. While powerful, it often becomes a bottleneck and single point of failure.</p>

<h5>When You Still See SOA</h5>
<ul>
  <li><strong>Legacy enterprise systems</strong> — banks, insurance, government running on ESBs (IBM MQ, MuleSoft, BizTalk)</li>
  <li><strong>SOAP-based integrations</strong> — many B2B integrations still use WSDL/SOAP</li>
  <li><strong>Migration to microservices</strong> — understanding SOA is essential to modernise these systems</li>
</ul>",

        @"<strong>Understanding SOA helps you modernise legacy enterprise systems.</strong>
<ul>
  <li><strong>Migration strategy.</strong> Most SOA-to-microservices migrations follow the Strangler Fig pattern — gradually replacing ESB-routed services with direct-communication microservices.</li>
  <li><strong>Don't repeat SOA mistakes.</strong> The biggest SOA failure was the ""smart pipe"" (ESB with too much logic). Microservices correct this with ""smart endpoints, dumb pipes.""</li>
  <li><strong>Enterprise context.</strong> In CTO interviews, demonstrating that you understand why SOA failed and how microservices address those failures shows architectural maturity.</li>
</ul>",
        new() {
            "What are the key differences between SOA and microservices?",
            "What is an ESB and why did it become problematic?",
            "How would you migrate a legacy SOA system to microservices?",
            "What does 'smart endpoints, dumb pipes' mean in microservices context?"
        });

        // ── Event-Driven Architecture ───────────────────────────────
        yield return ("architecture/event-driven",
        @"<h5>Event-Driven Architecture (EDA)</h5>
<p>In EDA, components communicate by <strong>producing and consuming events</strong> rather than direct calls. This enables loose coupling, scalability, and reactive behaviour.</p>

<h5>Event Types</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>Type</th><th>Purpose</th><th>Example</th></tr></thead>
<tbody>
<tr><td>Domain Event</td><td>Something happened in the domain</td><td><code>OrderPlaced</code>, <code>PaymentReceived</code></td></tr>
<tr><td>Integration Event</td><td>Notify other services/bounded contexts</td><td><code>OrderPlacedIntegrationEvent</code> (published to a message broker)</td></tr>
<tr><td>Notification Event</td><td>Inform without expecting action</td><td><code>UserLoggedIn</code> (for audit/analytics)</td></tr>
</tbody>
</table>

<h5>Choreography vs Orchestration</h5>
<ul>
  <li><strong>Choreography</strong> — Each service listens for events and reacts independently. No central coordinator. Simple but harder to debug complex flows.</li>
  <li><strong>Orchestration</strong> — A central orchestrator (saga) directs the flow. Easier to understand and monitor but introduces a coordinator dependency.</li>
</ul>

<h5>Implementation with .NET</h5>
<pre><code>// Domain event
public record OrderPlacedEvent(Guid OrderId, decimal Total, DateTime PlacedAt);

// MediatR notification handler (in-process)
public class SendOrderConfirmation : INotificationHandler&lt;OrderPlacedEvent&gt;
{
    public async Task Handle(OrderPlacedEvent notification, CancellationToken ct)
    {
        await _emailService.SendConfirmationAsync(notification.OrderId);
    }
}

// Integration event via message broker
await _messageBus.PublishAsync(new OrderPlacedIntegrationEvent
{
    OrderId = order.Id,
    CustomerId = order.CustomerId,
    Total = order.Total
});</code></pre>

<h5>Eventual Consistency</h5>
<p>EDA trades <strong>strong consistency for availability and scalability</strong>. When Service A publishes an event, Service B may not process it for seconds or minutes. Your UI and business logic must handle this gracefully.</p>",

        @"<strong>Event-driven architecture is the foundation of scalable distributed systems.</strong>
<ul>
  <li><strong>Start with domain events.</strong> Even in a monolith, publishing domain events via MediatR decouples modules and prepares for future extraction.</li>
  <li><strong>Idempotency is non-negotiable.</strong> Events can be delivered multiple times. Every consumer must handle duplicates gracefully.</li>
  <li><strong>Event schema evolution.</strong> Plan for event versioning from day one — you can't change event schemas without breaking consumers. Use backward-compatible changes only.</li>
  <li><strong>Observability.</strong> Distributed event flows are hard to debug. Invest in correlation IDs, distributed tracing, and event flow visualisation.</li>
</ul>",
        new() {
            "Compare choreography and orchestration. When would you use each?",
            "What is the difference between domain events and integration events?",
            "How do you handle eventual consistency in the UI?",
            "How do you ensure idempotency in event consumers?",
            "What is event schema evolution and why is it important?"
        });

        // ── Serverless ──────────────────────────────────────────────
        yield return ("architecture/serverless",
        @"<h5>Serverless Architecture</h5>
<p>Serverless means the cloud provider manages servers, scaling, and infrastructure. You deploy <strong>functions</strong> that execute in response to events. You pay only for actual execution time.</p>

<h5>Serverless Spectrum</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>Service</th><th>What It Manages</th><th>Example</th></tr></thead>
<tbody>
<tr><td>FaaS (Functions)</td><td>Compute</td><td>AWS Lambda, Azure Functions</td></tr>
<tr><td>Managed Database</td><td>Database + scaling</td><td>DynamoDB, Aurora Serverless</td></tr>
<tr><td>API Gateway</td><td>HTTP routing + auth</td><td>AWS API Gateway</td></tr>
<tr><td>Event Bus</td><td>Event routing</td><td>EventBridge</td></tr>
<tr><td>Storage</td><td>Object storage</td><td>S3</td></tr>
</tbody>
</table>

<h5>AWS Lambda with .NET</h5>
<pre><code>public class Function
{
    public async Task&lt;APIGatewayProxyResponse&gt; Handler(
        APIGatewayProxyRequest request, ILambdaContext context)
    {
        var id = request.PathParameters[""id""];
        var order = await _repository.GetByIdAsync(id);

        return new APIGatewayProxyResponse
        {
            StatusCode = order != null ? 200 : 404,
            Body = JsonSerializer.Serialize(order),
            Headers = new Dictionary&lt;string, string&gt;
            {{ ""Content-Type"", ""application/json"" }}
        };
    }
}</code></pre>

<h5>Cold Starts</h5>
<p>When a Lambda function hasn't been invoked recently, AWS must provision a container and load your code — this is a <strong>cold start</strong>. For .NET, cold starts can be 1-3 seconds. Mitigations:</p>
<ul>
  <li><strong>Native AOT</strong> — Reduces cold starts to ~200ms by eliminating JIT</li>
  <li><strong>Provisioned concurrency</strong> — Pre-warm a minimum number of instances (costs more)</li>
  <li><strong>Smaller deployments</strong> — Less code = faster loading</li>
</ul>",

        @"<strong>Serverless is a powerful tool but not a silver bullet.</strong>
<ul>
  <li><strong>When to go serverless.</strong> Event-driven workloads, variable traffic (0 to peak), simple request-response APIs. NOT for long-running processes, WebSocket-heavy apps, or latency-sensitive services.</li>
  <li><strong>Cost analysis.</strong> Serverless is cheaper at low volume but more expensive at high consistent volume. Above ~1M requests/day, compare Lambda costs with a small ECS Fargate service.</li>
  <li><strong>Vendor lock-in.</strong> Serverless architectures are deeply tied to the cloud provider's ecosystem. This is an acceptable trade-off for most teams but should be a conscious decision.</li>
</ul>",
        new() {
            "When would you choose serverless over containers?",
            "How do cold starts affect .NET Lambda functions? How do you mitigate them?",
            "What are the limitations of serverless architectures?",
            "How do you handle state in a serverless architecture?"
        });

        // ── Onion Architecture ──────────────────────────────────────
        yield return ("architecture/onion-architecture",
        @"<h5>Onion Architecture</h5>
<p>Onion Architecture places the <strong>domain model at the centre</strong> with concentric layers around it. Dependencies point inward — outer layers depend on inner layers, never the reverse.</p>

<h5>Layer Structure</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>Layer</th><th>Contains</th><th>Depends On</th></tr></thead>
<tbody>
<tr><td>Domain Model (centre)</td><td>Entities, Value Objects, Domain Events</td><td>Nothing</td></tr>
<tr><td>Domain Services</td><td>Business logic that spans entities</td><td>Domain Model</td></tr>
<tr><td>Application Services</td><td>Use cases, DTOs, interfaces</td><td>Domain Model, Domain Services</td></tr>
<tr><td>Infrastructure (outer)</td><td>EF Core, APIs, file system, email</td><td>All inner layers</td></tr>
<tr><td>UI / API (outer)</td><td>Controllers, Razor Pages</td><td>Application Services</td></tr>
</tbody>
</table>

<h5>.NET Project Structure</h5>
<pre><code>MyApp.sln
├── MyApp.Domain/           # Entities, Value Objects, Domain Events, Interfaces
├── MyApp.Application/      # Use cases, DTOs, Validators, Interface definitions
├── MyApp.Infrastructure/   # EF Core, Repositories, External APIs, Email
├── MyApp.API/              # Controllers, Middleware, DI registration
└── MyApp.Tests/            # Unit + Integration tests</code></pre>

<h5>vs Clean Architecture</h5>
<p>Onion and Clean Architecture are <strong>very similar</strong> — both enforce the dependency rule (inward dependencies). The main difference is terminology: Clean Architecture calls the outer layer ""Frameworks & Drivers"" while Onion calls it ""Infrastructure."" In practice, most .NET teams use them interchangeably.</p>",

        @"<strong>The specific architecture name matters less than the dependency rule.</strong>
<ul>
  <li><strong>Core principle.</strong> Whether you call it Onion, Clean, or Hexagonal — the key insight is the same: business logic must not depend on infrastructure. Infrastructure depends on business logic.</li>
  <li><strong>Don't over-layer.</strong> For a simple CRUD app, 4 layers is overkill. Start with 2-3 projects and add layers when complexity demands it.</li>
  <li><strong>Pragmatic boundaries.</strong> The layering should help your team, not slow them down. If every feature requires changes in 4 projects, you've over-engineered.</li>
</ul>",
        new() {
            "Explain Onion Architecture. How does it compare to Clean Architecture?",
            "What is the dependency rule and why is it important?",
            "How do you structure a .NET solution following Onion Architecture?",
            "When is Onion/Clean Architecture overkill?"
        });

        // ── Hexagonal Architecture ──────────────────────────────────
        yield return ("architecture/hexagonal-architecture",
        @"<h5>Hexagonal Architecture (Ports and Adapters)</h5>
<p>Created by Alistair Cockburn, Hexagonal Architecture separates the application into an <strong>inner hexagon</strong> (business logic) and <strong>outer adapters</strong> (infrastructure). The application core defines <strong>ports</strong> (interfaces), and the outside world implements <strong>adapters</strong>.</p>

<h5>Ports and Adapters</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>Concept</th><th>Direction</th><th>Example</th></tr></thead>
<tbody>
<tr><td>Primary Port (Driving)</td><td>Outside → Application</td><td><code>IOrderService</code> (called by controllers)</td></tr>
<tr><td>Primary Adapter</td><td>Implements the trigger</td><td>REST Controller, CLI, gRPC service</td></tr>
<tr><td>Secondary Port (Driven)</td><td>Application → Outside</td><td><code>IOrderRepository</code>, <code>IEmailSender</code></td></tr>
<tr><td>Secondary Adapter</td><td>Implements the infrastructure</td><td>EF Core repository, SendGrid adapter</td></tr>
</tbody>
</table>

<h5>Implementation</h5>
<pre><code>// Port (interface in Application layer)
public interface IOrderRepository
{
    Task&lt;Order?&gt; GetByIdAsync(Guid id);
    Task SaveAsync(Order order);
}

// Adapter (implementation in Infrastructure layer)
public class EfCoreOrderRepository : IOrderRepository
{
    private readonly AppDbContext _db;
    public EfCoreOrderRepository(AppDbContext db) =&gt; _db = db;

    public async Task&lt;Order?&gt; GetByIdAsync(Guid id)
        =&gt; await _db.Orders.FindAsync(id);

    public async Task SaveAsync(Order order)
    {
        _db.Orders.Update(order);
        await _db.SaveChangesAsync();
    }
}

// Swap adapter for testing
public class InMemoryOrderRepository : IOrderRepository { /* ... */ }</code></pre>

<h5>Key Benefit</h5>
<p>You can <strong>swap infrastructure</strong> without touching business logic. Replace SQL Server with PostgreSQL, swap SendGrid for Amazon SES, or use an in-memory adapter for tests — all by changing adapters, not domain code.</p>",

        @"<strong>Hexagonal Architecture emphasises technology independence — the most valuable architectural property.</strong>
<ul>
  <li><strong>Testing superpower.</strong> The biggest practical benefit is testability. You can test all business logic with in-memory adapters — no database, no external services, fast test suite.</li>
  <li><strong>Migration safety.</strong> Need to migrate from SQL Server to PostgreSQL? Write a new adapter, run the same tests, deploy. The domain layer doesn't change.</li>
  <li><strong>Same as Clean/Onion at the core.</strong> In interviews, show that you understand these are all expressions of the same dependency inversion principle, not competing architectures.</li>
</ul>",
        new() {
            "What are ports and adapters? Give primary and secondary examples.",
            "How does Hexagonal Architecture enable technology migration?",
            "Compare Hexagonal, Onion, and Clean Architecture. Are they really different?",
            "How do you test business logic in a Hexagonal Architecture?"
        });

        // ── Layered Architecture ────────────────────────────────────
        yield return ("architecture/layered-architecture",
        @"<h5>Layered Architecture</h5>
<p>The classic architecture pattern: <strong>Presentation → Business Logic → Data Access</strong>. Each layer only communicates with the layer directly below it.</p>

<h5>Typical .NET Layered Structure</h5>
<pre><code>MyApp.sln
├── MyApp.Web/          # Controllers, Views, Razor Pages
├── MyApp.Business/     # Services, Business rules, Validation
├── MyApp.Data/         # Repositories, EF Core, Database models
└── MyApp.Shared/       # DTOs, Constants, Cross-cutting</code></pre>

<h5>Strict vs Relaxed Layering</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>Type</th><th>Rule</th><th>Trade-off</th></tr></thead>
<tbody>
<tr><td>Strict</td><td>Each layer only calls the one directly below</td><td>More abstractions, cleaner boundaries</td></tr>
<tr><td>Relaxed</td><td>Any layer can call any lower layer</td><td>Less code, but tighter coupling</td></tr>
</tbody>
</table>

<h5>Limitations</h5>
<ul>
  <li><strong>Database-driven design.</strong> Layered architecture often leads to designing the database first, then building up — the opposite of domain-driven design.</li>
  <li><strong>Anaemic domain model.</strong> Business logic ends up in service classes rather than domain entities.</li>
  <li><strong>All changes are vertical.</strong> Adding a feature requires changes in all layers — controller, service, repository, migration.</li>
  <li><strong>Dependencies point down.</strong> The business layer depends on the data access layer — the opposite of Clean/Onion architecture where infrastructure depends on domain.</li>
</ul>

<h5>When It's Still Right</h5>
<p>Simple CRUD applications, small teams, tutorial projects, and applications where the domain logic is minimal. Don't over-architect a simple admin panel with Clean Architecture.</p>",

        @"<strong>Knowing when layered architecture is sufficient shows architectural maturity.</strong>
<ul>
  <li><strong>Right-sizing.</strong> Many applications don't need Clean/Onion/Hexagonal architecture. A layered CRUD app with 10 entities is perfectly fine.</li>
  <li><strong>Anti-pattern awareness.</strong> If your ""service layer"" is just pass-through methods calling repository methods, you have unnecessary abstraction. Cut the layer.</li>
  <li><strong>Evolution path.</strong> Start layered → identify complex domain areas → refactor those to Clean Architecture. Not everything needs to evolve.</li>
</ul>",
        new() {
            "What are the limitations of layered architecture?",
            "When is layered architecture the right choice over Clean/Onion Architecture?",
            "What is an anaemic domain model and why is it a problem?",
            "How would you evolve a layered architecture into Clean Architecture?"
        });

        // ── Outbox Pattern ──────────────────────────────────────────
        yield return ("architecture/outbox-pattern",
        @"<h5>The Outbox Pattern</h5>
<p>The Outbox Pattern solves a critical distributed systems problem: <strong>how to atomically update the database AND publish a message</strong>. Without it, you risk scenarios where the database is updated but the message is lost (or vice versa).</p>

<h5>The Problem</h5>
<pre><code>// ❌ NOT ATOMIC — if PublishAsync fails, DB is updated but message is lost
await _dbContext.SaveChangesAsync();
await _messageBus.PublishAsync(new OrderPlacedEvent(order.Id));</code></pre>

<h5>The Solution</h5>
<pre><code>// ✅ ATOMIC — event is stored in same transaction as the data change
var order = new Order { /* ... */ };
var outboxMessage = new OutboxMessage
{
    Id = Guid.NewGuid(),
    Type = nameof(OrderPlacedEvent),
    Payload = JsonSerializer.Serialize(new OrderPlacedEvent(order.Id)),
    CreatedAt = DateTime.UtcNow
};

_dbContext.Orders.Add(order);
_dbContext.OutboxMessages.Add(outboxMessage);
await _dbContext.SaveChangesAsync(); // Single transaction

// Background processor picks up and publishes OutboxMessages</code></pre>

<h5>Publisher Options</h5>
<ul>
  <li><strong>Polling Publisher</strong> — A background service polls the Outbox table every N seconds for unpublished messages. Simple but adds latency.</li>
  <li><strong>CDC (Change Data Capture)</strong> — Tools like Debezium monitor the database log and publish changes in near real-time. More complex but lower latency.</li>
</ul>

<h5>Idempotent Consumers</h5>
<p>Since the outbox can result in duplicate message delivery (publisher crashes after publishing but before marking as processed), consumers <strong>must be idempotent</strong> — processing the same message twice should have no adverse effect.</p>",

        @"<strong>The Outbox Pattern is essential knowledge for any architect building distributed systems.</strong>
<ul>
  <li><strong>Default pattern.</strong> Any time you save to a database and publish a message, you need the Outbox Pattern. Make it a standard in your architecture guidelines.</li>
  <li><strong>Library support.</strong> Use MassTransit's built-in Outbox or NServiceBus's Outbox — don't build your own unless you have a specific reason.</li>
  <li><strong>Interview signal.</strong> If a candidate describes a distributed system without mentioning atomicity between DB writes and message publishing, they haven't built one in production.</li>
</ul>",
        new() {
            "What problem does the Outbox Pattern solve?",
            "Explain the dual-write problem in distributed systems.",
            "Compare polling publisher vs CDC for the outbox. When do you use each?",
            "How do you ensure idempotency in message consumers with the Outbox Pattern?"
        });

        // ── Repository Pattern ──────────────────────────────────────
        yield return ("architecture/repository-pattern",
        @"<h5>Repository Pattern</h5>
<p>The Repository Pattern abstracts data access behind a <strong>collection-like interface</strong>, isolating domain logic from database specifics.</p>

<h5>Generic vs Specific Repositories</h5>
<pre><code>// Generic repository (anti-pattern when overused)
public interface IRepository&lt;T&gt; where T : class
{
    Task&lt;T?&gt; GetByIdAsync(Guid id);
    Task&lt;List&lt;T&gt;&gt; GetAllAsync();
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
}

// Specific repository (preferred — domain-meaningful methods)
public interface IOrderRepository
{
    Task&lt;Order?&gt; GetByIdAsync(Guid id);
    Task&lt;List&lt;Order&gt;&gt; GetPendingOrdersAsync();
    Task&lt;List&lt;Order&gt;&gt; GetByCustomerAsync(Guid customerId, int page, int pageSize);
    Task SaveAsync(Order order);
}</code></pre>

<h5>EF Core as Repository</h5>
<p>EF Core's <code>DbContext</code> already implements Repository (DbSet) and Unit of Work (SaveChanges) patterns. Wrapping it in another repository is sometimes unnecessary abstraction.</p>

<h5>When to Use</h5>
<ul>
  <li><strong>Use repositories</strong> — when you need to swap data stores, when you want domain-specific query methods, when you need testability with mocks.</li>
  <li><strong>Skip repositories</strong> — simple CRUD apps, when EF Core's DbContext is sufficient, when repositories become thin wrappers with no added value.</li>
</ul>",

        @"<strong>The repository debate is a common architectural discussion.</strong>
<ul>
  <li><strong>Avoid generic repositories.</strong> <code>IRepository&lt;T&gt;</code> with Get/Add/Update/Delete rarely maps to real domain needs. Specific repositories with meaningful methods are more valuable.</li>
  <li><strong>Pragmatic approach.</strong> If your repository methods are just calling DbContext methods with no additional logic, you're adding abstraction without value. Remove the layer.</li>
  <li><strong>Testing trade-off.</strong> Repositories enable unit testing with mocks, but integration tests with a real database (via Testcontainers) are more valuable.</li>
</ul>",
        new() {
            "Should you use the Repository Pattern with EF Core? Why or why not?",
            "What are the problems with generic repositories?",
            "How does the Repository Pattern enable testability?",
            "When should you skip the Repository Pattern?"
        });

        // ── Unit of Work ────────────────────────────────────────────
        yield return ("architecture/unit-of-work",
        @"<h5>Unit of Work Pattern</h5>
<p>The Unit of Work pattern <strong>tracks all changes</strong> made during a business transaction and commits them as a single atomic operation. It ensures that either all changes are saved or none are.</p>

<h5>EF Core's Built-In Unit of Work</h5>
<p>EF Core's <code>DbContext</code> IS a Unit of Work:</p>
<pre><code>// DbContext tracks changes automatically
var order = await _dbContext.Orders.FindAsync(id);
order.Status = OrderStatus.Completed;           // Change tracked

var payment = new Payment { OrderId = id, Amount = order.Total };
_dbContext.Payments.Add(payment);                // Insert tracked

await _dbContext.SaveChangesAsync();             // All changes committed atomically</code></pre>

<h5>Explicit Unit of Work</h5>
<pre><code>public interface IUnitOfWork : IDisposable
{
    IOrderRepository Orders { get; }
    ICustomerRepository Customers { get; }
    Task&lt;int&gt; SaveChangesAsync(CancellationToken ct = default);
}

// Usage in application service
public class PlaceOrderHandler
{
    public async Task Handle(PlaceOrderCommand cmd)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(cmd.CustomerId);
        var order = customer.PlaceOrder(cmd.Items);
        await _unitOfWork.Orders.SaveAsync(order);
        await _unitOfWork.SaveChangesAsync(); // Commits both
    }
}</code></pre>

<h5>Key Principle</h5>
<p>One Unit of Work per <strong>business transaction</strong>. In ASP.NET Core, the scoped DbContext naturally creates one Unit of Work per HTTP request.</p>",

        @"<strong>Unit of Work boundaries define your transaction scope.</strong>
<ul>
  <li><strong>Don't abstract what's already abstracted.</strong> EF Core's DbContext is already a Unit of Work. Creating a separate IUnitOfWork wrapper is only valuable if you need to coordinate multiple repositories.</li>
  <li><strong>Request = transaction.</strong> In most web apps, one HTTP request = one Unit of Work. This is why DbContext is scoped (one per request) by default.</li>
  <li><strong>Distributed transactions.</strong> Unit of Work doesn't work across microservices. Use the Saga Pattern for distributed business transactions.</li>
</ul>",
        new() {
            "What is the Unit of Work pattern? How does EF Core implement it?",
            "Why is DbContext scoped (per-request) by default in ASP.NET Core?",
            "How do you handle transactions that span multiple repositories?",
            "What are the limitations of Unit of Work in microservices?"
        });

        // ── Specification Pattern ───────────────────────────────────
        yield return ("architecture/specification-pattern",
        @"<h5>Specification Pattern</h5>
<p>The Specification Pattern encapsulates <strong>query criteria into reusable, composable objects</strong>. Instead of scattering WHERE clauses across repositories, you define specifications that can be combined and reused.</p>

<h5>Implementation</h5>
<pre><code>// Base specification
public abstract class Specification&lt;T&gt;
{
    public abstract Expression&lt;Func&lt;T, bool&gt;&gt; ToExpression();

    public bool IsSatisfiedBy(T entity)
        =&gt; ToExpression().Compile()(entity);
}

// Concrete specifications
public class ActiveOrderSpec : Specification&lt;Order&gt;
{
    public override Expression&lt;Func&lt;Order, bool&gt;&gt; ToExpression()
        =&gt; order =&gt; order.Status == OrderStatus.Active;
}

public class HighValueOrderSpec : Specification&lt;Order&gt;
{
    private readonly decimal _threshold;
    public HighValueOrderSpec(decimal threshold) =&gt; _threshold = threshold;

    public override Expression&lt;Func&lt;Order, bool&gt;&gt; ToExpression()
        =&gt; order =&gt; order.Total &gt;= _threshold;
}

// Compose specifications
var spec = new ActiveOrderSpec().And(new HighValueOrderSpec(1000));
var orders = await _repo.ListAsync(spec);</code></pre>

<h5>Ardalis.Specification Library</h5>
<p>The most popular .NET specification library — integrates with EF Core and includes sorting, paging, and includes:</p>
<pre><code>public class ActiveHighValueOrdersSpec : Specification&lt;Order, OrderDto&gt;
{
    public ActiveHighValueOrdersSpec(decimal minTotal, int page, int pageSize)
    {
        Query
            .Where(o =&gt; o.Status == OrderStatus.Active &amp;&amp; o.Total &gt;= minTotal)
            .Include(o =&gt; o.Customer)
            .OrderByDescending(o =&gt; o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize);

        Query.Select(o =&gt; new OrderDto(o.Id, o.Customer.Name, o.Total));
    }
}</code></pre>",

        @"<strong>Specifications keep query logic in the domain layer where it belongs.</strong>
<ul>
  <li><strong>Reusable business rules.</strong> ""Active high-value orders"" is a business concept — it should be defined once and reused, not duplicated in 5 repository methods.</li>
  <li><strong>Testable.</strong> You can unit test specifications without a database.</li>
  <li><strong>Don't overuse.</strong> For simple queries (GetById), specifications add unnecessary complexity.</li>
</ul>",
        new() {
            "What is the Specification Pattern and when would you use it?",
            "How do you compose specifications together?",
            "Compare repository methods vs specifications for complex queries.",
            "How does the Ardalis.Specification library work with EF Core?"
        });

        // ── Mediator Pattern ────────────────────────────────────────
        yield return ("architecture/mediator-pattern",
        @"<h5>Mediator Pattern</h5>
<p>The Mediator Pattern <strong>decouples request senders from handlers</strong>. Instead of a controller calling a service directly, it sends a request object, and the mediator routes it to the appropriate handler.</p>

<h5>MediatR — The .NET Standard</h5>
<pre><code>// Command (request)
public record CreateOrderCommand(Guid CustomerId, List&lt;OrderItem&gt; Items)
    : IRequest&lt;OrderDto&gt;;

// Handler
public class CreateOrderHandler : IRequestHandler&lt;CreateOrderCommand, OrderDto&gt;
{
    public async Task&lt;OrderDto&gt; Handle(CreateOrderCommand cmd, CancellationToken ct)
    {
        var order = new Order(cmd.CustomerId, cmd.Items);
        await _dbContext.Orders.AddAsync(order, ct);
        await _dbContext.SaveChangesAsync(ct);
        return order.ToDto();
    }
}

// Controller (thin — just sends commands)
[HttpPost]
public async Task&lt;IActionResult&gt; Create(CreateOrderRequest request)
{
    var result = await _mediator.Send(new CreateOrderCommand(request.CustomerId, request.Items));
    return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
}</code></pre>

<h5>Pipeline Behaviours</h5>
<p>Behaviours are MediatR's cross-cutting concern mechanism — like middleware for every request:</p>
<pre><code>// Validation behaviour — runs before every handler
public class ValidationBehaviour&lt;TRequest, TResponse&gt;
    : IPipelineBehavior&lt;TRequest, TResponse&gt;
{
    private readonly IEnumerable&lt;IValidator&lt;TRequest&gt;&gt; _validators;

    public async Task&lt;TResponse&gt; Handle(TRequest request,
        RequestHandlerDelegate&lt;TResponse&gt; next, CancellationToken ct)
    {
        var failures = _validators
            .Select(v =&gt; v.Validate(request))
            .SelectMany(r =&gt; r.Errors)
            .Where(f =&gt; f != null)
            .ToList();

        if (failures.Any())
            throw new ValidationException(failures);

        return await next();
    }
}

// Logging, caching, performance monitoring — all as behaviours</code></pre>

<h5>CQRS with MediatR</h5>
<p>MediatR naturally enables CQRS — separate your requests into Commands (write) and Queries (read) with different handlers and potentially different data sources.</p>",

        @"<strong>MediatR is powerful but can be overused.</strong>
<ul>
  <li><strong>Pipeline behaviours are the real value.</strong> Validation, logging, caching, and performance monitoring as composable cross-cutting concerns — this is where MediatR shines.</li>
  <li><strong>Don't use for simple CRUD.</strong> If your handler just calls a repository method, MediatR adds indirection without benefit. Use it when you have real business logic.</li>
  <li><strong>Debugging complexity.</strong> MediatR breaks the direct call chain, making debugging harder. Ensure you have good logging in pipeline behaviours to compensate.</li>
</ul>",
        new() {
            "What is the Mediator Pattern and how does MediatR implement it?",
            "What are pipeline behaviours? How do they compare to middleware?",
            "How do you implement CQRS with MediatR?",
            "When is MediatR overkill? Give examples of when to skip it.",
            "How does MediatR affect debugging and code navigation?"
        });

        // ═══════════════════════════════════════════════════════════════
        //  SAGA PATTERN DEEP DIVE
        // ═══════════════════════════════════════════════════════════════

        // ── Choreography-Based Saga ─────────────────────────────────
        yield return ("architecture/choreography-saga",
        @"<h5>What Is a Choreography-Based Saga?</h5>
<p>In a choreography saga, there is <strong>no central coordinator</strong>. Each service listens for events from other services and reacts by performing its local transaction and publishing its own events. The saga flow emerges from the collective behaviour of all services.</p>

<h5>How It Works</h5>
<pre><code>Order Service                Payment Service              Inventory Service
     │                             │                             │
     ├── OrderCreated ────────────►│                             │
     │                             ├── PaymentCharged ──────────►│
     │                             │                             ├── StockReserved ──►
     │◄─────────────────── OrderConfirmed ◄──────────────────────┤
     │                             │                             │
  (If failure at any step, each service listens for failure events
   and performs its own compensation)</code></pre>

<h5>Implementation with Events</h5>
<pre><code>// Order Service — publishes event after creating order
public class OrderService
{
    public async Task CreateOrder(CreateOrderRequest request)
    {
        var order = new Order(request);
        await _db.Orders.AddAsync(order);
        await _db.SaveChangesAsync();

        await _eventBus.PublishAsync(new OrderCreatedEvent
        {
            OrderId = order.Id,
            CustomerId = request.CustomerId,
            Items = request.Items,
            Total = order.Total
        });
    }
}

// Payment Service — listens for OrderCreated, publishes PaymentCharged
public class OrderCreatedHandler : IConsumer&lt;OrderCreatedEvent&gt;
{
    public async Task Consume(ConsumeContext&lt;OrderCreatedEvent&gt; context)
    {
        try
        {
            await _paymentGateway.ChargeAsync(context.Message.CustomerId,
                context.Message.Total);
            await context.Publish(new PaymentChargedEvent
            {
                OrderId = context.Message.OrderId
            });
        }
        catch (PaymentFailedException)
        {
            await context.Publish(new PaymentFailedEvent
            {
                OrderId = context.Message.OrderId,
                Reason = ""Insufficient funds""
            });
        }
    }
}</code></pre>

<h5>Advantages</h5>
<ul>
  <li><strong>No single point of failure</strong> — no orchestrator to go down</li>
  <li><strong>Maximum decoupling</strong> — services only know about events, not each other</li>
  <li><strong>Simple for 2–3 step flows</strong> — minimal infrastructure needed</li>
  <li><strong>Natural for event-driven architectures</strong> — fits the reactive model</li>
</ul>

<h5>Disadvantages</h5>
<ul>
  <li><strong>Hard to understand the full flow</strong> — no single place shows the complete saga</li>
  <li><strong>Debugging nightmare</strong> — tracing a failure across 5 services requires distributed tracing</li>
  <li><strong>Risk of cyclic dependencies</strong> — Service A reacts to B, B reacts to C, C reacts to A</li>
  <li><strong>Adding steps is risky</strong> — inserting a new step means modifying event chains carefully</li>
</ul>",

        @"<strong>Choreography works well for simple, naturally event-driven flows.</strong>
<ul>
  <li><strong>2–3 steps maximum.</strong> Beyond 3 steps, choreography becomes hard to understand and debug. Switch to orchestration.</li>
  <li><strong>Event naming is critical.</strong> Events should describe what happened (<code>OrderCreated</code>), not what should happen (<code>ProcessPayment</code>). The latter is a command, not an event.</li>
  <li><strong>Invest in observability.</strong> Without a central coordinator, you MUST have distributed tracing (OpenTelemetry + Jaeger) to follow a saga across services.</li>
</ul>",
        new() {
            "How does a choreography-based saga work? Draw the event flow for an order processing scenario.",
            "What are the risks of choreography with more than 3 services?",
            "How do you debug a failed choreography saga across multiple services?",
            "How do you prevent cyclic dependencies in a choreography-based saga?",
            "When would you choose choreography over orchestration?"
        });

        // ── Orchestration-Based Saga ────────────────────────────────
        yield return ("architecture/orchestration-saga",
        @"<h5>What Is an Orchestration-Based Saga?</h5>
<p>An orchestration saga uses a <strong>central orchestrator</strong> (saga coordinator) that explicitly directs each step. The orchestrator sends commands to services, waits for responses, and decides the next step based on success or failure.</p>

<h5>How It Works</h5>
<pre><code>                    ┌──────────────────┐
                    │  Saga Orchestrator │
                    │  (Order Saga)      │
                    └─────────┬────────┘
                              │
           ┌──────────────────┼──────────────────┐
           ▼                  ▼                  ▼
    ┌─────────────┐  ┌──────────────┐  ┌──────────────┐
    │   Payment   │  │  Inventory   │  │   Shipping   │
    │   Service   │  │   Service    │  │   Service    │
    └─────────────┘  └──────────────┘  └──────────────┘

1. Orchestrator → Payment: ""Charge $100""
2. Payment → Orchestrator: ""Success""
3. Orchestrator → Inventory: ""Reserve 2x Widget""
4. Inventory → Orchestrator: ""Failed — out of stock""
5. Orchestrator → Payment: ""Refund $100"" (compensation)</code></pre>

<h5>MassTransit State Machine Implementation</h5>
<pre><code>public class OrderSaga : MassTransitStateMachine&lt;OrderSagaState&gt;
{
    public State PaymentPending { get; private set; }
    public State InventoryPending { get; private set; }
    public State Completed { get; private set; }
    public State Failed { get; private set; }

    public Event&lt;OrderSubmitted&gt; OrderSubmitted { get; private set; }
    public Event&lt;PaymentCompleted&gt; PaymentCompleted { get; private set; }
    public Event&lt;PaymentFailed&gt; PaymentFailed { get; private set; }
    public Event&lt;InventoryReserved&gt; InventoryReserved { get; private set; }

    public OrderSaga()
    {
        InstanceState(x =&gt; x.CurrentState);

        Initially(
            When(OrderSubmitted)
                .Then(ctx =&gt; ctx.Saga.OrderId = ctx.Message.OrderId)
                .Send(new Uri(""queue:payment""),
                    ctx =&gt; new ChargePayment(ctx.Saga.OrderId, ctx.Message.Total))
                .TransitionTo(PaymentPending));

        During(PaymentPending,
            When(PaymentCompleted)
                .Send(new Uri(""queue:inventory""),
                    ctx =&gt; new ReserveStock(ctx.Saga.OrderId, ctx.Message.Items))
                .TransitionTo(InventoryPending),
            When(PaymentFailed)
                .Then(ctx =&gt; ctx.Saga.FailureReason = ctx.Message.Reason)
                .TransitionTo(Failed));

        During(InventoryPending,
            When(InventoryReserved)
                .TransitionTo(Completed));
    }
}</code></pre>

<h5>Advantages</h5>
<ul>
  <li><strong>Clear, visible flow</strong> — the entire saga logic is in one place</li>
  <li><strong>Easy to add/modify steps</strong> — change the orchestrator, not every service</li>
  <li><strong>Centralised error handling</strong> — all failure logic in one place</li>
  <li><strong>Better for complex flows</strong> — 4+ steps, branching, parallel execution</li>
</ul>

<h5>Disadvantages</h5>
<ul>
  <li><strong>Single point of failure</strong> — if the orchestrator goes down, sagas stall</li>
  <li><strong>Coupling risk</strong> — orchestrator knows about all services</li>
  <li><strong>Can become a ""god service""</strong> — resist putting business logic in the orchestrator</li>
</ul>",

        @"<strong>Orchestration is the preferred approach for most production sagas.</strong>
<ul>
  <li><strong>State machine is the gold standard.</strong> Model your saga as a finite state machine. Libraries like MassTransit Automatonymous and NServiceBus Saga handle persistence, concurrency, and timeout.</li>
  <li><strong>Keep the orchestrator thin.</strong> It should coordinate, not contain business logic. Each service owns its domain rules — the orchestrator just sequences them.</li>
  <li><strong>Persistence matters.</strong> Saga state must be persisted (database, not in-memory). If the orchestrator restarts, it must resume from the last known state.</li>
</ul>",
        new() {
            "How does an orchestration-based saga differ from choreography?",
            "Walk through implementing an order processing saga with MassTransit.",
            "How do you handle the orchestrator being a single point of failure?",
            "What should the orchestrator contain vs what should be in the services?",
            "How do you persist saga state across service restarts?"
        });

        // ── Compensating Transactions ───────────────────────────────
        yield return ("architecture/compensating-transactions",
        @"<h5>What Are Compensating Transactions?</h5>
<p>A compensating transaction is a <strong>semantic undo</strong> — a new forward action that reverses the business effect of a completed step. Unlike database rollbacks, compensations are new transactions that must be explicitly designed for each step.</p>

<h5>Compensation Is NOT Rollback</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>Original Action</th><th>Rollback (can't do)</th><th>Compensation (what you do)</th></tr></thead>
<tbody>
<tr><td>Charge $100</td><td>""Un-charge"" (impossible)</td><td>Issue refund of $100 (new transaction)</td></tr>
<tr><td>Send confirmation email</td><td>""Un-send"" (impossible)</td><td>Send cancellation email</td></tr>
<tr><td>Reserve inventory</td><td>""Un-reserve"" (possible but different)</td><td>Release reserved stock</td></tr>
<tr><td>Ship package</td><td>""Un-ship"" (impossible)</td><td>Issue return label, schedule pickup</td></tr>
<tr><td>Create invoice</td><td>""Un-create"" (audit violation)</td><td>Create credit note</td></tr>
</tbody>
</table>

<h5>Design Rules</h5>
<ol>
  <li><strong>Every step needs a compensation</strong> — if you can't design one, reconsider the saga boundary.</li>
  <li><strong>Compensations must be idempotent</strong> — they may be called multiple times if the saga retries.</li>
  <li><strong>Execute in reverse order</strong> — compensate the most recent step first, working backwards.</li>
  <li><strong>Not all steps need compensation</strong> — read-only steps or steps that haven't executed don't need it.</li>
</ol>

<h5>Implementation Pattern</h5>
<pre><code>public interface ISagaStep
{
    Task ExecuteAsync(SagaContext context);
    Task CompensateAsync(SagaContext context);
}

public class ChargePaymentStep : ISagaStep
{
    public async Task ExecuteAsync(SagaContext context)
    {
        var transactionId = await _paymentGateway.ChargeAsync(
            context.CustomerId, context.Amount);
        context.Set(""PaymentTransactionId"", transactionId);
    }

    public async Task CompensateAsync(SagaContext context)
    {
        var transactionId = context.Get&lt;string&gt;(""PaymentTransactionId"");
        await _paymentGateway.RefundAsync(transactionId, context.Amount);
        // Refund is a NEW financial transaction, not an undo
    }
}

// Saga executor runs compensations in reverse on failure
public async Task ExecuteSagaAsync(List&lt;ISagaStep&gt; steps, SagaContext context)
{
    var completedSteps = new Stack&lt;ISagaStep&gt;();
    foreach (var step in steps)
    {
        try
        {
            await step.ExecuteAsync(context);
            completedSteps.Push(step);
        }
        catch
        {
            // Compensate in reverse order
            while (completedSteps.Count &gt; 0)
                await completedSteps.Pop().CompensateAsync(context);
            throw;
        }
    }
}</code></pre>",

        @"<strong>Compensating transactions are the hardest part of saga design — and the most commonly overlooked.</strong>
<ul>
  <li><strong>Design compensations first.</strong> Before implementing a saga, list every step's compensation. If you can't define one, your service boundary is wrong.</li>
  <li><strong>Financial systems are the acid test.</strong> In fintech, compensations must be precise — a refund creates a new ledger entry, not a deletion. Auditors will check.</li>
  <li><strong>Testing compensations.</strong> Test the failure path as thoroughly as the happy path. In production, failures happen — your compensations must work correctly.</li>
  <li><strong>Partial compensation.</strong> Sometimes you can only partially compensate. A shipped package can be returned, but the shipping cost may not be recoverable.</li>
</ul>",
        new() {
            "Why can't you just 'rollback' in a distributed saga? Explain with an example.",
            "Design compensating transactions for an e-commerce order saga (payment, inventory, shipping).",
            "How do you handle a compensation that itself fails?",
            "What happens when a step has side effects that can't be compensated (e.g., email sent)?",
            "How do you test compensating transactions?"
        });

        // ── Saga Timeout Handling ───────────────────────────────────
        yield return ("architecture/saga-timeout-handling",
        @"<h5>Why Timeouts Matter in Sagas</h5>
<p>In a distributed system, a service might be <strong>slow, unresponsive, or permanently down</strong>. Without timeouts, a saga can hang indefinitely — holding resources, blocking other operations, and creating orphaned state.</p>

<h5>Types of Timeouts</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>Timeout Type</th><th>Scope</th><th>Action on Timeout</th></tr></thead>
<tbody>
<tr><td>Step timeout</td><td>Individual saga step</td><td>Retry the step, then compensate if retries exhausted</td></tr>
<tr><td>Saga timeout</td><td>Entire saga lifecycle</td><td>Compensate all completed steps and mark saga as failed</td></tr>
<tr><td>Idle timeout</td><td>Time since last state change</td><td>Alert/investigate — saga may be stuck</td></tr>
</tbody>
</table>

<h5>MassTransit Timeout Configuration</h5>
<pre><code>public class OrderSaga : MassTransitStateMachine&lt;OrderSagaState&gt;
{
    public Schedule&lt;OrderSagaState, PaymentTimeoutExpired&gt; PaymentTimeout { get; private set; }

    public OrderSaga()
    {
        Schedule(() =&gt; PaymentTimeout, x =&gt; x.PaymentTimeoutTokenId,
            s =&gt; s.Delay = TimeSpan.FromMinutes(5));

        During(PaymentPending,
            When(PaymentCompleted)
                .Unschedule(PaymentTimeout)  // Cancel timeout
                .TransitionTo(InventoryPending),

            When(PaymentTimeout.Received)    // Timeout fired
                .Then(ctx =&gt; ctx.Saga.FailureReason = ""Payment timed out"")
                .Send(ctx =&gt; new CancelOrder(ctx.Saga.OrderId))
                .TransitionTo(Compensating));

        // On entering PaymentPending, schedule the timeout
        WhenEnter(PaymentPending,
            x =&gt; x.Schedule(PaymentTimeout,
                ctx =&gt; new PaymentTimeoutExpired { OrderId = ctx.Saga.OrderId }));
    }
}</code></pre>

<h5>Retry Before Timeout</h5>
<ul>
  <li><strong>Immediate retry (1-2 times)</strong> — handles transient network blips</li>
  <li><strong>Exponential backoff</strong> — 1s, 4s, 16s — handles temporary overload</li>
  <li><strong>Timeout after max retries</strong> — if all retries fail, trigger compensation</li>
  <li><strong>Circuit breaker</strong> — if a service is consistently failing, stop calling it</li>
</ul>

<h5>Monitoring Stale Sagas</h5>
<pre><code>// Background job to detect stuck sagas
public class StaleSagaMonitor : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            var staleSagas = await _db.SagaStates
                .Where(s =&gt; s.CurrentState != ""Completed""
                    &amp;&amp; s.CurrentState != ""Failed""
                    &amp;&amp; s.UpdatedAt &lt; DateTime.UtcNow.AddMinutes(-30))
                .ToListAsync(ct);

            foreach (var saga in staleSagas)
                _logger.LogWarning(""Stale saga detected: {SagaId} in state {State}"",
                    saga.CorrelationId, saga.CurrentState);

            await Task.Delay(TimeSpan.FromMinutes(5), ct);
        }
    }
}</code></pre>",

        @"<strong>Timeout handling separates production-quality sagas from tutorial-level implementations.</strong>
<ul>
  <li><strong>Every step needs a timeout.</strong> No exceptions. A step without a timeout is a potential system hang waiting to happen.</li>
  <li><strong>Choose timeout values carefully.</strong> Too short = false failures and unnecessary compensations. Too long = blocked resources and poor user experience. Start with 2x the P99 response time.</li>
  <li><strong>Alert on stale sagas.</strong> A saga stuck in a non-terminal state for more than N minutes should trigger an alert. This is a production health indicator.</li>
</ul>",
        new() {
            "How do you implement timeouts in an orchestration saga?",
            "What happens when a saga step times out but the service processes the request late?",
            "How do you choose appropriate timeout values for saga steps?",
            "How do you monitor and alert on stale/stuck sagas in production?"
        });

        // ── Saga State Machine ──────────────────────────────────────
        yield return ("architecture/saga-state-machine",
        @"<h5>Why Model Sagas as State Machines?</h5>
<p>A state machine makes the saga's <strong>states, transitions, and failure paths explicit and testable</strong>. Instead of implicit flow through event chains, every possible state and transition is declared upfront.</p>

<h5>State Machine Concepts</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>Concept</th><th>Description</th><th>Example</th></tr></thead>
<tbody>
<tr><td>State</td><td>Current position in the saga</td><td><code>PaymentPending</code>, <code>InventoryReserving</code></td></tr>
<tr><td>Event</td><td>Something that happened</td><td><code>PaymentCompleted</code>, <code>StockUnavailable</code></td></tr>
<tr><td>Transition</td><td>State A + Event → State B</td><td><code>PaymentPending</code> + <code>PaymentCompleted</code> → <code>InventoryReserving</code></td></tr>
<tr><td>Guard</td><td>Condition that must be true for transition</td><td>""Only transition if amount > 0""</td></tr>
<tr><td>Action</td><td>Side effect during transition</td><td>Send command, log, update state</td></tr>
</tbody>
</table>

<h5>Order Saga State Diagram</h5>
<pre><code>  [Initial] ──OrderSubmitted──► [PaymentPending]
                                       │
                    PaymentFailed───────┤───────PaymentCompleted
                         │                           │
                    [Compensating]          [InventoryReserving]
                         │                      │          │
                    [Failed]        StockUnavailable   StockReserved
                                        │                │
                                   [Compensating]   [ShippingPending]
                                        │                │
                                   [Failed]         [Completed]</code></pre>

<h5>NServiceBus Saga Implementation</h5>
<pre><code>public class OrderSaga : Saga&lt;OrderSagaData&gt;,
    IAmStartedBy&lt;OrderSubmitted&gt;,
    IHandleMessages&lt;PaymentCompleted&gt;,
    IHandleMessages&lt;PaymentFailed&gt;,
    IHandleMessages&lt;InventoryReserved&gt;,
    IHandleTimeouts&lt;PaymentTimeout&gt;
{
    protected override void ConfigureHowToFindSaga(SagaPropertyMapper&lt;OrderSagaData&gt; mapper)
    {
        mapper.MapSaga(s =&gt; s.OrderId)
              .ToMessage&lt;OrderSubmitted&gt;(m =&gt; m.OrderId)
              .ToMessage&lt;PaymentCompleted&gt;(m =&gt; m.OrderId)
              .ToMessage&lt;PaymentFailed&gt;(m =&gt; m.OrderId)
              .ToMessage&lt;InventoryReserved&gt;(m =&gt; m.OrderId);
    }

    public async Task Handle(OrderSubmitted message, IMessageHandlerContext ctx)
    {
        Data.OrderId = message.OrderId;
        Data.Total = message.Total;

        await ctx.Send(new ChargePayment(message.OrderId, message.Total));
        await RequestTimeout&lt;PaymentTimeout&gt;(ctx, TimeSpan.FromMinutes(5));
    }

    public async Task Handle(PaymentCompleted message, IMessageHandlerContext ctx)
    {
        Data.PaymentTransactionId = message.TransactionId;
        await ctx.Send(new ReserveInventory(Data.OrderId, Data.Items));
    }

    public async Task Handle(PaymentFailed message, IMessageHandlerContext ctx)
    {
        await ctx.Send(new CancelOrder(Data.OrderId));
        MarkAsComplete();
    }
}</code></pre>

<h5>State Persistence</h5>
<p>Saga state must be <strong>persisted to a database</strong> (SQL Server, PostgreSQL, MongoDB). If the service restarts, it loads the saga state and continues from where it left off. MassTransit and NServiceBus handle this automatically.</p>",

        @"<strong>State machines make sagas predictable, testable, and maintainable.</strong>
<ul>
  <li><strong>Draw the state diagram first.</strong> Before writing code, draw every state and transition on a whiteboard. This reveals missing failure paths that code-first approaches miss.</li>
  <li><strong>Every state must have an exit.</strong> A state with no outgoing transition is a deadlock. Timeouts provide the escape hatch for states waiting on external responses.</li>
  <li><strong>Test every transition.</strong> State machines are highly testable — each transition is a unit test: given state X and event Y, assert state Z and side effects.</li>
  <li><strong>Concurrency.</strong> Two events arriving simultaneously for the same saga must be handled. Use optimistic concurrency (row version) or pessimistic locking.</li>
</ul>",
        new() {
            "Why model a saga as a state machine instead of procedural code?",
            "Draw a state machine for an order processing saga with payment, inventory, and shipping.",
            "How do you handle two events arriving simultaneously for the same saga?",
            "How is saga state persisted and recovered after a service restart?",
            "Compare MassTransit and NServiceBus approaches to saga state machines."
        });

        // ── Saga Failure Scenarios ──────────────────────────────────
        yield return ("architecture/saga-failure-scenarios",
        @"<h5>Real-World Failure Scenarios</h5>
<p>Production sagas encounter failures that tutorial examples never show. Understanding and handling these scenarios is what separates a working prototype from a production system.</p>

<h5>Failure Taxonomy</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>Failure Type</th><th>Example</th><th>Handling Strategy</th></tr></thead>
<tbody>
<tr><td>Transient failure</td><td>Network timeout, HTTP 503</td><td>Retry with exponential backoff</td></tr>
<tr><td>Business failure</td><td>Insufficient funds, out of stock</td><td>Compensate — this is expected</td></tr>
<tr><td>Permanent failure</td><td>Invalid data, service permanently down</td><td>Compensate + alert for investigation</td></tr>
<tr><td>Compensation failure</td><td>Refund API returns error</td><td>Retry compensation, then manual intervention</td></tr>
<tr><td>Duplicate message</td><td>Same event processed twice</td><td>Idempotent handlers (check if already processed)</td></tr>
<tr><td>Out-of-order events</td><td>PaymentCompleted arrives before OrderCreated</td><td>Buffer and reprocess, or reject with retry</td></tr>
<tr><td>Poison message</td><td>Malformed event that always fails</td><td>Dead letter queue after max retries</td></tr>
</tbody>
</table>

<h5>Compensation Failure — The Hardest Problem</h5>
<pre><code>// What if the refund fails?
public async Task CompensatePayment(Guid transactionId, decimal amount)
{
    for (int attempt = 1; attempt &lt;= 5; attempt++)
    {
        try
        {
            await _paymentGateway.RefundAsync(transactionId, amount);
            return; // Success
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, ""Refund attempt {Attempt} failed for {TxId}"",
                attempt, transactionId);

            if (attempt == 5)
            {
                // All retries exhausted — escalate to manual intervention
                await _alertService.SendCriticalAlertAsync(
                    $""MANUAL INTERVENTION: Refund failed for transaction {transactionId}"");

                // Store in a ""stuck compensations"" table for manual processing
                await _db.StuckCompensations.AddAsync(new StuckCompensation
                {
                    TransactionId = transactionId,
                    Amount = amount,
                    FailedAt = DateTime.UtcNow,
                    LastError = ex.Message
                });
                await _db.SaveChangesAsync();
            }

            await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)));
        }
    }
}</code></pre>

<h5>Idempotency — Handling Duplicate Messages</h5>
<pre><code>public class ReserveStockHandler : IConsumer&lt;ReserveStock&gt;
{
    public async Task Consume(ConsumeContext&lt;ReserveStock&gt; context)
    {
        // Check if already processed (idempotency key)
        var existing = await _db.ProcessedMessages
            .FindAsync(context.MessageId);

        if (existing != null)
        {
            _logger.LogInformation(""Duplicate message {Id}, skipping"", context.MessageId);
            return; // Already processed — skip
        }

        // Process the reservation
        await _inventoryService.ReserveAsync(context.Message.Items);

        // Record that we processed this message
        _db.ProcessedMessages.Add(new ProcessedMessage
        {
            MessageId = context.MessageId!.Value,
            ProcessedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();
    }
}</code></pre>

<h5>Dead Letter Queue for Poison Messages</h5>
<p>After N failed processing attempts, move the message to a <strong>Dead Letter Queue (DLQ)</strong>. Don't let a single bad message block the entire queue. Monitor the DLQ and investigate manually.</p>",

        @"<strong>Failure handling is what makes a saga production-ready.</strong>
<ul>
  <li><strong>The happy path is 20% of the work.</strong> 80% of saga development is handling failures, retries, timeouts, duplicates, and edge cases.</li>
  <li><strong>Manual intervention queue.</strong> Every production saga needs an escape hatch — a table/queue where stuck sagas land for human review. Not everything can be automated.</li>
  <li><strong>Chaos testing.</strong> Inject failures deliberately during testing: kill services mid-saga, introduce network partitions, send duplicate messages. If your saga survives, it's production-ready.</li>
  <li><strong>Interview gold.</strong> Describing how you handled a compensation failure in production — with specific details about retry policies, dead letter queues, and manual intervention — demonstrates real-world experience that interviewers value highly.</li>
</ul>",
        new() {
            "What happens when a compensating transaction fails? How do you handle it?",
            "How do you ensure idempotency in saga step handlers?",
            "What is a poison message and how do you handle it?",
            "Describe a real-world saga failure scenario and how you would resolve it.",
            "How do you handle out-of-order event delivery in a saga?"
        });
    }
}

