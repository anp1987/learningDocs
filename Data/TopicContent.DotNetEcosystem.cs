namespace learningDocs.Data;

public static partial class TopicContent
{
    // Additional .NET Ecosystem topics beyond the 5 already in TopicContent.cs
    // (CLR, Dependency Injection, Middleware, EF Core, async/await Internals)
    private static IEnumerable<(string key, string content, string arch, List<string> questions)> DotNetEcosystemExtraContent()
    {
        // ── JIT Compilation ─────────────────────────────────────────
        yield return ("dotnet-ecosystem/jit",
        @"<h5>How JIT Compilation Works</h5>
<p>When your .NET application starts, the CLR loads IL (Intermediate Language) code. The JIT (Just-In-Time) compiler converts IL to <strong>native machine code</strong> the first time each method is called. Subsequent calls execute the cached native code directly.</p>

<h5>Tiered Compilation</h5>
<p>.NET uses <strong>tiered compilation</strong> to balance startup speed and peak performance:</p>
<table class='table table-bordered table-sm'>
<thead><tr><th>Tier</th><th>Purpose</th><th>Optimisation Level</th></tr></thead>
<tbody>
<tr><td>Tier 0</td><td>Fast initial compilation for quick startup</td><td>Minimal — no inlining, no loop optimisation</td></tr>
<tr><td>Tier 1</td><td>Re-compiles hot methods with full optimisations</td><td>Full — inlining, dead code elimination, loop unrolling</td></tr>
<tr><td>PGO (Profile-Guided)</td><td>Uses runtime profiling data for even better optimisation</td><td>Maximum — devirtualisation, hot/cold path splitting</td></tr>
</tbody>
</table>

<h5>Key JIT Optimisations</h5>
<ul>
  <li><strong>Inlining</strong> — Small methods are inlined into callers, eliminating call overhead. Keep hot-path methods small.</li>
  <li><strong>Devirtualisation</strong> — If the JIT can prove the concrete type, virtual calls become direct calls.</li>
  <li><strong>Bounds check elimination</strong> — <code>for (int i = 0; i &lt; array.Length; i++)</code> — the JIT removes array bounds checks when it can prove safety.</li>
  <li><strong>Dead code elimination</strong> — Unreachable code is removed from the native output.</li>
</ul>

<h5>ReadyToRun (R2R)</h5>
<p>R2R pre-compiles IL to native code at publish time, reducing startup JIT overhead. The native code is not fully optimised — Tier 1 JIT still runs for hot paths.</p>
<pre><code>&lt;PropertyGroup&gt;
  &lt;PublishReadyToRun&gt;true&lt;/PublishReadyToRun&gt;
&lt;/PropertyGroup&gt;</code></pre>",

        @"<strong>Understanding JIT helps architects make performance decisions at the framework level.</strong>
<ul>
  <li><strong>Startup time matters for serverless.</strong> Lambda functions and container auto-scaling need fast cold starts. Use ReadyToRun or Native AOT to eliminate JIT warmup.</li>
  <li><strong>Method size impacts inlining.</strong> The JIT won't inline methods larger than ~64 IL bytes. This is why small, focused methods perform better in hot paths.</li>
  <li><strong>PGO in production.</strong> Enable Dynamic PGO for production workloads: <code>DOTNET_TieredPGO=1</code>. It provides 10-20% throughput improvements on real workloads.</li>
</ul>",
        new() {
            "Explain tiered compilation in .NET. What are Tier 0 and Tier 1?",
            "What is ReadyToRun and when would you use it?",
            "How does the JIT decide whether to inline a method? How can you influence this?",
            "What is Profile-Guided Optimisation (PGO) and how do you enable it in .NET?"
        });

        // ── Garbage Collection ──────────────────────────────────────
        yield return ("dotnet-ecosystem/gc",
        @"<h5>How .NET Garbage Collection Works</h5>
<p>The GC automatically reclaims memory from objects that are no longer referenced. It uses a <strong>generational model</strong> based on the observation that most objects die young.</p>

<h5>Generations</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>Generation</th><th>Contains</th><th>Collection Frequency</th></tr></thead>
<tbody>
<tr><td>Gen 0</td><td>Newly allocated objects (short-lived)</td><td>Very frequent (~every few ms under load)</td></tr>
<tr><td>Gen 1</td><td>Survived one Gen 0 collection</td><td>Less frequent</td></tr>
<tr><td>Gen 2</td><td>Long-lived objects (singletons, caches)</td><td>Rare (expensive — full collection)</td></tr>
<tr><td>LOH (Large Object Heap)</td><td>Objects ≥ 85,000 bytes</td><td>Collected with Gen 2 (can fragment)</td></tr>
<tr><td>POH (Pinned Object Heap)</td><td>Pinned objects (.NET 5+)</td><td>Reduces LOH fragmentation</td></tr>
</tbody>
</table>

<h5>Server vs Workstation GC</h5>
<pre><code>// In csproj or runtimeconfig.json
&lt;PropertyGroup&gt;
  &lt;ServerGarbageCollection&gt;true&lt;/ServerGarbageCollection&gt;
  &lt;ConcurrentGarbageCollection&gt;true&lt;/ConcurrentGarbageCollection&gt;
&lt;/PropertyGroup&gt;</code></pre>
<ul>
  <li><strong>Server GC</strong> — One heap per CPU core, parallel collection. Use for ASP.NET Core web apps.</li>
  <li><strong>Workstation GC</strong> — Single heap, lower latency. Use for desktop/client apps.</li>
  <li><strong>Concurrent</strong> — Gen 2 collection runs alongside app threads (less pause time).</li>
</ul>

<h5>Common Memory Issues</h5>
<ul>
  <li><strong>LOH fragmentation</strong> — Large arrays allocated/freed repeatedly fragment the LOH. Use <code>ArrayPool&lt;T&gt;</code> to reuse buffers.</li>
  <li><strong>Event handler leaks</strong> — Subscribing to events without unsubscribing keeps objects alive.</li>
  <li><strong>Static references</strong> — Static fields live for the entire application lifetime. A static <code>List&lt;T&gt;</code> that grows without bounds is a classic leak.</li>
  <li><strong>Finalizers</strong> — Objects with finalizers survive an extra GC cycle. Use <code>IDisposable</code> and <code>using</code> blocks instead.</li>
</ul>",

        @"<strong>GC tuning is one of the most impactful performance decisions an architect makes.</strong>
<ul>
  <li><strong>Right GC mode.</strong> Server GC for web workloads (higher throughput), Workstation GC for latency-sensitive (lower pause times). Always verify with load tests.</li>
  <li><strong>Monitor GC metrics.</strong> Track Gen 0/1/2 collection counts, GC pause times, and LOH size in production. High Gen 2 collections indicate a memory problem.</li>
  <li><strong>Allocation budget.</strong> In high-throughput APIs (~10K+ RPS), allocations per request directly impact GC pressure. Use <code>Span&lt;T&gt;</code>, <code>ArrayPool</code>, and struct types to reduce allocations.</li>
</ul>",
        new() {
            "Explain generational garbage collection. Why is it designed this way?",
            "What is the Large Object Heap and why does it matter for performance?",
            "Compare Server GC vs Workstation GC. When do you choose each?",
            "How do you diagnose a memory leak in a .NET application?",
            "What is the difference between IDisposable and a finalizer?"
        });

        // ── Web API ─────────────────────────────────────────────────
        yield return ("dotnet-ecosystem/web-api",
        @"<h5>ASP.NET Core Web API</h5>
<p>Web API is the most common ASP.NET Core workload — building RESTful HTTP services consumed by SPAs, mobile apps, and other services.</p>

<h5>Controller-Based vs Minimal APIs</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>Aspect</th><th>Controller-Based</th><th>Minimal APIs</th></tr></thead>
<tbody>
<tr><td>Structure</td><td>Classes with action methods</td><td>Lambda/method handlers</td></tr>
<tr><td>Best for</td><td>Large APIs, teams familiar with MVC</td><td>Microservices, small APIs</td></tr>
<tr><td>Filters</td><td>Full filter pipeline</td><td>Endpoint filters (.NET 7+)</td></tr>
<tr><td>Model binding</td><td>Rich (FromBody, FromQuery, etc.)</td><td>Simplified parameter binding</td></tr>
</tbody>
</table>

<h5>Best Practices</h5>
<pre><code>[ApiController]
[Route(""api/[controller]"")]
public class OrdersController : ControllerBase
{
    [HttpGet(""{id}"")]
    [ProducesResponseType&lt;OrderDto&gt;(200)]
    [ProducesResponseType(404)]
    public async Task&lt;IActionResult&gt; GetById(int id)
    {
        var order = await _mediator.Send(new GetOrderQuery(id));
        return order is null ? NotFound() : Ok(order);
    }

    [HttpPost]
    [ProducesResponseType&lt;OrderDto&gt;(201)]
    [ProducesResponseType&lt;ValidationProblemDetails&gt;(400)]
    public async Task&lt;IActionResult&gt; Create(CreateOrderRequest request)
    {
        var order = await _mediator.Send(new CreateOrderCommand(request));
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }
}</code></pre>

<h5>Problem Details (RFC 7807)</h5>
<p>Standard format for API error responses:</p>
<pre><code>{
  ""type"": ""https://example.com/errors/validation"",
  ""title"": ""Validation Error"",
  ""status"": 400,
  ""detail"": ""One or more validation errors occurred."",
  ""errors"": { ""email"": [""Invalid email format""] }
}</code></pre>",

        @"<strong>API design is an architectural contract — get it right early.</strong>
<ul>
  <li><strong>API design is a product decision.</strong> Your API shape affects every consumer. Use OpenAPI specs as the contract, review them in design meetings.</li>
  <li><strong>Versioning strategy.</strong> Choose URL versioning (<code>/api/v1/</code>) or header versioning and stick with it.</li>
  <li><strong>Consistent error handling.</strong> Use Problem Details across all APIs. Map domain exceptions to appropriate HTTP status codes.</li>
  <li><strong>Rate limiting.</strong> Every public API needs rate limiting. Use ASP.NET Core's built-in rate limiting middleware (.NET 7+).</li>
</ul>",
        new() {
            "Compare controller-based and minimal APIs. When would you choose each?",
            "How do you implement API versioning in ASP.NET Core?",
            "What is Problem Details (RFC 7807) and how do you implement it?",
            "How do you secure a Web API? Walk through authentication, authorization, and rate limiting."
        });

        // ── Authentication ──────────────────────────────────────────
        yield return ("dotnet-ecosystem/authentication",
        @"<h5>Authentication in ASP.NET Core</h5>
<p>Authentication verifies <strong>who the user is</strong>. ASP.NET Core uses a middleware-based scheme system supporting cookies, JWT, OAuth 2.0, and OpenID Connect.</p>

<h5>Authentication Schemes</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>Scheme</th><th>Use Case</th><th>Token Location</th></tr></thead>
<tbody>
<tr><td>Cookie</td><td>Server-rendered apps (Razor Pages, MVC)</td><td>HTTP cookie</td></tr>
<tr><td>JWT Bearer</td><td>APIs consumed by SPAs and mobile apps</td><td>Authorization header</td></tr>
<tr><td>OAuth 2.0</td><td>Delegated authorization</td><td>Access token</td></tr>
<tr><td>OpenID Connect</td><td>SSO with identity providers (Azure AD, Auth0)</td><td>ID token + access token</td></tr>
</tbody>
</table>

<h5>JWT Bearer Setup</h5>
<pre><code>builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =&gt;
    {
        options.Authority = ""https://login.microsoftonline.com/{tenantId}/v2.0"";
        options.Audience = ""api://your-api-client-id"";
        options.TokenValidationParameters = new()
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(5)
        };
    });</code></pre>

<h5>Identity Framework</h5>
<pre><code>builder.Services.AddIdentity&lt;ApplicationUser, IdentityRole&gt;()
    .AddEntityFrameworkStores&lt;AppDbContext&gt;()
    .AddDefaultTokenProviders();</code></pre>",

        @"<strong>Authentication architecture is a high-risk decision — get it wrong and you have a security breach.</strong>
<ul>
  <li><strong>Never build your own auth.</strong> Use established providers (Azure AD, Auth0, Cognito) or ASP.NET Core Identity.</li>
  <li><strong>Token strategy.</strong> Short-lived access tokens (15-60 min) + refresh tokens. Store refresh tokens securely (HttpOnly cookies).</li>
  <li><strong>Multi-tenant auth.</strong> Tenant identification at the auth level (tenant claim in JWT) prevents data leakage.</li>
</ul>",
        new() {
            "Compare cookie-based and JWT-based authentication. When do you use each?",
            "How do you implement refresh token rotation?",
            "Explain the OAuth 2.0 Authorization Code flow with PKCE.",
            "How do you secure a multi-tenant SaaS application's authentication?"
        });

        // ── SignalR ─────────────────────────────────────────────────
        yield return ("dotnet-ecosystem/signalr",
        @"<h5>Real-Time with SignalR</h5>
<p>SignalR enables <strong>real-time, bidirectional communication</strong> between server and clients. It abstracts WebSockets with automatic fallback and provides a hub-based programming model.</p>

<h5>Hub Pattern</h5>
<pre><code>public class ChatHub : Hub
{
    public async Task SendMessage(string user, string message)
    {
        await Clients.All.SendAsync(""ReceiveMessage"", user, message);
    }

    public async Task JoinRoom(string roomName)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, roomName);
        await Clients.Group(roomName).SendAsync(""UserJoined"", Context.User?.Identity?.Name);
    }
}

// Strongly-typed hub
public interface IChatClient
{
    Task ReceiveMessage(string user, string message);
}

public class TypedChatHub : Hub&lt;IChatClient&gt;
{
    public async Task SendMessage(string user, string message)
        =&gt; await Clients.All.ReceiveMessage(user, message);
}</code></pre>

<h5>Scale-Out with Redis Backplane</h5>
<pre><code>builder.Services.AddSignalR()
    .AddStackExchangeRedis(""localhost:6379"");</code></pre>",

        @"<strong>SignalR architecture decisions affect scalability and cost significantly.</strong>
<ul>
  <li><strong>Connection limits.</strong> Plan for concurrent connections — 10K connections per server is a reasonable baseline.</li>
  <li><strong>Backplane is mandatory.</strong> In any multi-instance deployment, you need Redis or Azure SignalR Service as a backplane.</li>
  <li><strong>Azure SignalR Service.</strong> For production, consider Azure SignalR Service — it offloads connection management and scales to millions.</li>
</ul>",
        new() {
            "How does SignalR handle transport negotiation?",
            "How do you scale SignalR in a load-balanced environment?",
            "Compare SignalR with raw WebSockets. When would you use each?",
            "How do you handle authentication in SignalR connections?"
        });

        // ── Dapper ──────────────────────────────────────────────────
        yield return ("dotnet-ecosystem/dapper",
        @"<h5>What Is Dapper?</h5>
<p>Dapper is a <strong>micro-ORM</strong> — a thin layer over ADO.NET that maps SQL results to C# objects. It's the fastest .NET ORM because it does minimal abstraction.</p>

<h5>When Dapper vs EF Core</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>Use Dapper When</th><th>Use EF Core When</th></tr></thead>
<tbody>
<tr><td>Performance-critical queries</td><td>Standard CRUD operations</td></tr>
<tr><td>Complex SQL that doesn't map to LINQ</td><td>You want change tracking</td></tr>
<tr><td>Stored procedure calls</td><td>You need migrations</td></tr>
<tr><td>Read-heavy reporting queries</td><td>Rapid development is priority</td></tr>
</tbody>
</table>

<h5>Core Usage</h5>
<pre><code>using var connection = new NpgsqlConnection(connectionString);

// Query
var orders = await connection.QueryAsync&lt;OrderDto&gt;(
    ""SELECT Id, CustomerId, Total FROM Orders WHERE CustomerId = @Id"",
    new { Id = customerId });

// Multi-mapping (joins)
var orderWithCustomer = await connection.QueryAsync&lt;Order, Customer, Order&gt;(
    @""SELECT o.*, c.* FROM Orders o 
      INNER JOIN Customers c ON o.CustomerId = c.Id WHERE o.Id = @Id"",
    (order, customer) =&gt; { order.Customer = customer; return order; },
    new { Id = orderId }, splitOn: ""Id"");

// Execute
var affected = await connection.ExecuteAsync(
    ""UPDATE Orders SET Status = @Status WHERE Id = @Id"",
    new { Status = ""Completed"", Id = orderId });</code></pre>",

        @"<strong>Knowing when to use Dapper vs EF Core is a key architectural decision.</strong>
<ul>
  <li><strong>Both in the same project.</strong> Use EF Core for CRUD and Dapper for reporting/complex queries. They coexist well.</li>
  <li><strong>CQRS natural fit.</strong> Write side uses EF Core (change tracking). Read side uses Dapper (raw SQL, optimised projections).</li>
  <li><strong>Performance baseline.</strong> Dapper is ~10x faster than EF Core for simple queries. For hot-path APIs, Dapper makes the difference.</li>
</ul>",
        new() {
            "When would you choose Dapper over EF Core?",
            "How do you handle multi-mapping (joins) in Dapper?",
            "Can you use Dapper and EF Core in the same project? How?",
            "How do you prevent SQL injection when using Dapper?"
        });

        // ── LINQ ────────────────────────────────────────────────────
        yield return ("dotnet-ecosystem/linq",
        @"<h5>LINQ — Language Integrated Query</h5>
<p>LINQ provides a <strong>unified query syntax</strong> for any data source — collections, databases (EF Core), XML, JSON.</p>

<h5>IEnumerable vs IQueryable — Critical Difference</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>Aspect</th><th>IEnumerable&lt;T&gt;</th><th>IQueryable&lt;T&gt;</th></tr></thead>
<tbody>
<tr><td>Execution</td><td>In-memory (client-side)</td><td>Translated to SQL (server-side)</td></tr>
<tr><td>Provider</td><td>LINQ to Objects</td><td>LINQ to Entities (EF Core)</td></tr>
<tr><td>Performance trap</td><td>Loads all data first, then filters</td><td>Filters in the database</td></tr>
</tbody>
</table>
<pre><code>// ❌ BAD — loads ALL orders, then filters in memory
IEnumerable&lt;Order&gt; orders = _db.Orders;  // loads entire table!
var filtered = orders.Where(o =&gt; o.Total &gt; 100);

// ✅ GOOD — translates to SQL WHERE clause
IQueryable&lt;Order&gt; orders = _db.Orders;   // no query yet
var filtered = orders.Where(o =&gt; o.Total &gt; 100); // SQL: WHERE Total &gt; 100</code></pre>

<h5>Power Patterns</h5>
<pre><code>// GroupBy with aggregation
var salesByMonth = orders
    .GroupBy(o =&gt; o.CreatedAt.ToString(""yyyy-MM""))
    .Select(g =&gt; new { Month = g.Key, Total = g.Sum(o =&gt; o.Amount) });

// SelectMany (flatten nested collections)
var allItems = orders.SelectMany(o =&gt; o.Items);

// Chunk (.NET 6+) — process in batches
foreach (var batch in largeList.Chunk(100))
    await ProcessBatchAsync(batch);</code></pre>",

        @"<strong>LINQ misuse is the #1 performance problem in .NET applications.</strong>
<ul>
  <li><strong>IQueryable vs IEnumerable.</strong> In code reviews, flag any repository returning <code>IEnumerable&lt;T&gt;</code> from a database query — it should be <code>IQueryable&lt;T&gt;</code> or materialised.</li>
  <li><strong>N+1 queries.</strong> LINQ's lazy loading can generate hundreds of SQL queries. Use <code>.Include()</code> or projection (<code>.Select()</code>).</li>
  <li><strong>Expression trees.</strong> Understanding that <code>IQueryable</code> uses expression trees explains why some C# methods can't be translated to SQL.</li>
</ul>",
        new() {
            "What is the difference between IEnumerable<T> and IQueryable<T>? Why is it critical for EF Core?",
            "Explain deferred execution in LINQ. How can it cause bugs?",
            "What is the N+1 problem and how do you solve it?",
            "How do expression trees work in LINQ?"
        });

        // ── Minimal APIs ────────────────────────────────────────────
        yield return ("dotnet-ecosystem/minimal-apis",
        @"<h5>Minimal APIs in ASP.NET Core</h5>
<p>Minimal APIs provide a <strong>lightweight alternative to controllers</strong>. Introduced in .NET 6, they reduce boilerplate and are ideal for microservices.</p>

<h5>Basic Patterns</h5>
<pre><code>var app = builder.Build();

app.MapGet(""/api/products"", async (AppDbContext db) =&gt;
    await db.Products.ToListAsync());

app.MapGet(""/api/products/{id}"", async (int id, AppDbContext db) =&gt;
    await db.Products.FindAsync(id) is Product p
        ? Results.Ok(p)
        : Results.NotFound());

app.MapPost(""/api/products"", async (CreateProductRequest req, AppDbContext db) =&gt;
{
    var product = new Product { Name = req.Name, Price = req.Price };
    db.Products.Add(product);
    await db.SaveChangesAsync();
    return Results.Created($""/api/products/{product.Id}"", product);
});</code></pre>

<h5>Route Groups (.NET 7+)</h5>
<pre><code>var products = app.MapGroup(""/api/products"")
    .RequireAuthorization()
    .AddEndpointFilter&lt;ValidationFilter&gt;();

products.MapGet(""/"", GetAll);
products.MapGet(""/{id}"", GetById);
products.MapPost(""/"", Create);</code></pre>",

        @"<strong>Minimal APIs vs Controllers is an architectural decision affecting team productivity.</strong>
<ul>
  <li><strong>Microservices.</strong> Minimal APIs shine for small, focused services with 5-15 endpoints.</li>
  <li><strong>Large APIs.</strong> For 50+ endpoints, controllers provide better organisation.</li>
  <li><strong>Team preference.</strong> Discuss with the team before mandating one style.</li>
</ul>",
        new() {
            "Compare minimal APIs and controller-based APIs. When do you use each?",
            "How do endpoint filters work in minimal APIs?",
            "How do you organise minimal API endpoints as the application grows?"
        });

        // ── Health Checks ───────────────────────────────────────────
        yield return ("dotnet-ecosystem/health-checks",
        @"<h5>Health Checks in ASP.NET Core</h5>
<p>Health checks tell load balancers and orchestrators whether your service is <strong>alive and ready</strong>.</p>

<h5>Liveness vs Readiness</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>Probe</th><th>Question</th><th>If Unhealthy</th></tr></thead>
<tbody>
<tr><td>Liveness</td><td>Is the process running?</td><td>Container is restarted</td></tr>
<tr><td>Readiness</td><td>Can it handle requests?</td><td>Removed from load balancer</td></tr>
<tr><td>Startup</td><td>Has initial setup completed?</td><td>Wait — don't kill yet</td></tr>
</tbody>
</table>

<pre><code>builder.Services.AddHealthChecks()
    .AddNpgSql(connectionString, name: ""database"")
    .AddRedis(redisConnectionString, name: ""redis"")
    .AddCheck&lt;ExternalApiHealthCheck&gt;(""external-api"");

app.MapHealthChecks(""/health/live"", new() { Predicate = _ =&gt; false });
app.MapHealthChecks(""/health/ready"", new()
{
    Predicate = check =&gt; check.Tags.Contains(""ready""),
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});</code></pre>",

        @"<strong>Health checks are the foundation of self-healing infrastructure.</strong>
<ul>
  <li><strong>Separate liveness and readiness.</strong> A service can be alive but not ready (migration running). Kubernetes needs both probes.</li>
  <li><strong>Don't over-check.</strong> Liveness should be cheap. Expensive checks cause cascading failures.</li>
</ul>",
        new() {
            "What is the difference between liveness and readiness health checks?",
            "How do you implement health checks for database, Redis, and external API dependencies?",
            "How do Kubernetes probes use health check endpoints?"
        });
    }
}
