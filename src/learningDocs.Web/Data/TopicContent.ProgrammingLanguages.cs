namespace learningDocs.Data;

public static partial class TopicContent
{
    private static IEnumerable<(string key, string content, string arch, List<string> questions)> ProgrammingLanguagesContent()
    {
        // ── C# ──────────────────────────────────────────────────────
        yield return ("programming-languages/csharp",
        @"<h5>Why C# Is Your Primary Weapon</h5>
<p>C# has evolved from a statically-typed OOP language into a <strong>multi-paradigm powerhouse</strong> supporting functional programming, pattern matching, async/await, records, and source generators. It's the backbone of .NET — backend APIs, desktop apps, game development (Unity), cloud-native services, and increasingly AI/ML workloads.</p>

<h5>Modern C# Features (C# 10–12)</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>Feature</th><th>Version</th><th>Why It Matters</th></tr></thead>
<tbody>
<tr><td><code>record</code> types</td><td>C# 9+</td><td>Immutable data carriers with value equality — ideal for DTOs, events, and domain models</td></tr>
<tr><td>Pattern matching</td><td>C# 8–12</td><td>Replaces complex if/else and switch with concise, type-safe matching</td></tr>
<tr><td>Global usings</td><td>C# 10</td><td>Reduce boilerplate by declaring <code>using</code> statements globally</td></tr>
<tr><td>Raw string literals</td><td>C# 11</td><td>Multi-line strings without escape characters — great for SQL, JSON, XML</td></tr>
<tr><td>Primary constructors</td><td>C# 12</td><td>Declare constructor parameters directly on the class — less boilerplate</td></tr>
<tr><td>Collection expressions</td><td>C# 12</td><td><code>[1, 2, 3]</code> syntax for creating collections uniformly</td></tr>
</tbody>
</table>

<h5>Generics Deep Dive</h5>
<p>C# generics are <strong>reified</strong> — the runtime knows the actual type arguments (unlike Java's erasure). This means <code>List&lt;int&gt;</code> stores actual integers, not boxed objects.</p>
<pre><code>// Generic constraint combinations
public class Repository&lt;T&gt; where T : class, IEntity, new()
{
    public T Create() =&gt; new T { Id = Guid.NewGuid() };
}

// Covariance and contravariance
IEnumerable&lt;Animal&gt; animals = new List&lt;Dog&gt;();  // covariant (out)
Action&lt;Dog&gt; handler = (Animal a) =&gt; { };         // contravariant (in)</code></pre>

<h5>async/await Essentials</h5>
<pre><code>// ✅ Correct — async all the way
public async Task&lt;Order&gt; GetOrderAsync(int id)
{
    var order = await _db.Orders.FindAsync(id);
    order.Items = await _db.OrderItems
        .Where(i =&gt; i.OrderId == id)
        .ToListAsync();
    return order;
}

// ❌ Wrong — sync over async causes deadlocks
var order = GetOrderAsync(id).Result; // DEADLOCK in ASP.NET</code></pre>

<h5>LINQ Power Patterns</h5>
<pre><code>// Projection — only fetch what you need
var summaries = await _db.Orders
    .Where(o =&gt; o.Status == OrderStatus.Active)
    .Select(o =&gt; new OrderSummary(o.Id, o.Total, o.CreatedAt))
    .ToListAsync();

// GroupBy with aggregation
var salesByMonth = orders
    .GroupBy(o =&gt; o.CreatedAt.ToString(&quot;yyyy-MM&quot;))
    .Select(g =&gt; new { Month = g.Key, Total = g.Sum(o =&gt; o.Amount) });</code></pre>

<h5>Source Generators</h5>
<p>Source generators run at <strong>compile time</strong> and produce C# code, eliminating reflection overhead. Used by System.Text.Json, Mapperly, and regex compilation.</p>
<pre><code>[JsonSerializable(typeof(WeatherForecast))]
internal partial class AppJsonContext : JsonSerializerContext { }
// Generates optimised serialisation code at compile time — no reflection</code></pre>",

        @"<strong>As an architect, your C# depth sets the technical ceiling for your team.</strong>
<ul>
  <li><strong>Language version adoption.</strong> Decide when your team upgrades. Moving to C# 12 means adopting primary constructors and collection expressions — this changes coding standards and requires team training.</li>
  <li><strong>Performance-aware coding standards.</strong> Mandate <code>Span&lt;T&gt;</code> for parsing, <code>ValueTask</code> for hot paths, and source generators instead of reflection. These decisions compound across millions of requests.</li>
  <li><strong>Record types for domain events.</strong> Records with value equality are perfect for event-driven architectures — immutable, comparable, and serialisation-friendly.</li>
  <li><strong>Interview signal.</strong> Junior developers describe C# features. Senior architects explain <em>when NOT to use them</em> — when <code>record</code> is wrong (mutable state), when LINQ is wrong (hot loops), when async is wrong (CPU-bound work).</li>
</ul>",
        new() {
            "Explain the difference between record class and record struct. When would you choose each?",
            "How does async/await work under the hood? What does the compiler generate?",
            "What is the difference between IEnumerable<T> and IQueryable<T>? Why does it matter for EF Core?",
            "Explain covariance and contravariance with a practical example.",
            "When would you use source generators instead of reflection? Give a real-world scenario.",
            "How do you prevent boxing in performance-critical code?"
        });

        // ── SQL ─────────────────────────────────────────────────────
        yield return ("programming-languages/sql",
        @"<h5>Why SQL Mastery Matters</h5>
<p>Every backend system stores data in a relational database. SQL is not just <code>SELECT * FROM</code> — mastery means writing queries that return results in milliseconds instead of seconds, designing schemas that scale, and understanding execution plans.</p>

<h5>Joins Cheat Sheet</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>Join</th><th>Returns</th><th>Use When</th></tr></thead>
<tbody>
<tr><td><code>INNER JOIN</code></td><td>Matching rows in both tables</td><td>You need data that exists in both</td></tr>
<tr><td><code>LEFT JOIN</code></td><td>All left + matching right (NULLs for no match)</td><td>You want all rows from one side, even without matches</td></tr>
<tr><td><code>CROSS JOIN</code></td><td>Cartesian product</td><td>Generating combinations (date × product)</td></tr>
<tr><td><code>SELF JOIN</code></td><td>Table joined to itself</td><td>Hierarchies (employee → manager)</td></tr>
</tbody>
</table>

<h5>Window Functions</h5>
<p>Window functions compute values across rows <strong>without collapsing them</strong> — unlike GROUP BY.</p>
<pre><code>-- Rank employees by salary within each department
SELECT 
    Name, Department, Salary,
    ROW_NUMBER() OVER (PARTITION BY Department ORDER BY Salary DESC) AS Rank,
    SUM(Salary) OVER (PARTITION BY Department) AS DeptTotal,
    LAG(Salary) OVER (ORDER BY Salary) AS PrevSalary
FROM Employees;</code></pre>

<h5>CTEs (Common Table Expressions)</h5>
<pre><code>-- Recursive CTE: org chart traversal
WITH OrgChart AS (
    SELECT Id, Name, ManagerId, 0 AS Level
    FROM Employees WHERE ManagerId IS NULL
    UNION ALL
    SELECT e.Id, e.Name, e.ManagerId, oc.Level + 1
    FROM Employees e
    INNER JOIN OrgChart oc ON e.ManagerId = oc.Id
)
SELECT * FROM OrgChart ORDER BY Level;</code></pre>

<h5>Indexing Strategy</h5>
<ul>
  <li><strong>Clustered Index</strong> — Determines physical row order. One per table (usually the PK). Choose wisely — it affects every query.</li>
  <li><strong>Non-Clustered Index</strong> — Separate structure pointing to rows. Add for frequently filtered/sorted columns.</li>
  <li><strong>Covering Index</strong> — Includes all columns needed by a query, avoiding key lookups.</li>
  <li><strong>Filtered Index</strong> — Index on a subset of rows: <code>WHERE IsActive = 1</code>.</li>
</ul>
<pre><code>-- Covering index example
CREATE INDEX IX_Orders_CustomerId 
ON Orders (CustomerId) 
INCLUDE (OrderDate, TotalAmount)
WHERE Status = 'Active';</code></pre>

<h5>Query Execution Plans</h5>
<p>Always check execution plans for slow queries. Look for: <strong>Table Scans</strong> (missing index), <strong>Key Lookups</strong> (need covering index), <strong>Sort operations</strong> (add index on ORDER BY column), <strong>Estimated vs Actual rows</strong> (stale statistics).</p>",

        @"<strong>As an architect, SQL performance is often the difference between a system that scales and one that doesn't.</strong>
<ul>
  <li><strong>Database-first design.</strong> Schema design decisions (normalisation level, index strategy, partitioning) are architectural decisions that are expensive to change later.</li>
  <li><strong>ORM is not enough.</strong> EF Core generates SQL. As an architect, you must read the generated SQL and know when to drop to raw Dapper queries for performance-critical paths.</li>
  <li><strong>Query review process.</strong> Establish a practice of reviewing slow query logs weekly. Top 10 slowest queries should be on a dashboard.</li>
  <li><strong>Indexing is a trade-off.</strong> Every index speeds reads but slows writes. On write-heavy tables, fewer indexes. On read-heavy reporting tables, more covering indexes.</li>
</ul>",
        new() {
            "Explain the difference between clustered and non-clustered indexes. How do you decide which columns to index?",
            "Write a SQL query using window functions to find the top 3 earners per department.",
            "How do you read a query execution plan? What red flags do you look for?",
            "Explain isolation levels. When would you use READ COMMITTED vs SERIALIZABLE?",
            "What is a covering index and when would you use one?",
            "How do you optimise a slow query that joins 5 tables with millions of rows?"
        });

        // ── JavaScript ──────────────────────────────────────────────
        yield return ("programming-languages/javascript",
        @"<h5>Why JavaScript Mastery Matters</h5>
<p>JavaScript runs in <strong>every browser</strong> and powers the frontend of virtually every web application. As a full-stack developer, deep understanding of JS ensures you can debug frontend issues, review React/Angular code, and build efficient client-server interactions.</p>

<h5>The Event Loop</h5>
<p>JavaScript is <strong>single-threaded</strong> with an event loop that handles asynchronous operations:</p>
<ol>
  <li><strong>Call Stack</strong> — Executes synchronous code, one frame at a time.</li>
  <li><strong>Web APIs</strong> — Browser handles setTimeout, fetch, DOM events in separate threads.</li>
  <li><strong>Microtask Queue</strong> — Promises and queueMicrotask (processed before macrotasks).</li>
  <li><strong>Macrotask Queue</strong> — setTimeout, setInterval, I/O callbacks.</li>
</ol>
<pre><code>console.log('1');                    // Call stack
setTimeout(() =&gt; console.log('2'), 0); // Macrotask queue
Promise.resolve().then(() =&gt; console.log('3')); // Microtask queue
console.log('4');
// Output: 1, 4, 3, 2</code></pre>

<h5>Closures</h5>
<p>A closure is a function that <strong>remembers its lexical scope</strong> even when executed outside that scope.</p>
<pre><code>function createCounter() {
  let count = 0;
  return {
    increment: () =&gt; ++count,
    getCount: () =&gt; count
  };
}
const counter = createCounter();
counter.increment(); // 1
counter.increment(); // 2 — count is remembered</code></pre>

<h5>ES6+ Features You Must Know</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>Feature</th><th>Example</th></tr></thead>
<tbody>
<tr><td>Destructuring</td><td><code>const { name, age } = user;</code></td></tr>
<tr><td>Spread/Rest</td><td><code>const merged = { ...obj1, ...obj2 };</code></td></tr>
<tr><td>Optional chaining</td><td><code>user?.address?.city</code></td></tr>
<tr><td>Nullish coalescing</td><td><code>value ?? 'default'</code></td></tr>
<tr><td>Template literals</td><td><code>`Hello ${name}`</code></td></tr>
<tr><td>Modules</td><td><code>import { fn } from './module.js';</code></td></tr>
</tbody>
</table>

<h5>Async Patterns</h5>
<pre><code>// async/await — the modern standard
async function fetchUser(id) {
  try {
    const response = await fetch(`/api/users/${id}`);
    if (!response.ok) throw new Error(`HTTP ${response.status}`);
    return await response.json();
  } catch (error) {
    console.error('Failed to fetch user:', error);
    throw error;
  }
}

// Promise.all — parallel requests
const [user, orders, prefs] = await Promise.all([
  fetchUser(id),
  fetchOrders(id),
  fetchPreferences(id)
]);</code></pre>",

        @"<strong>As an architect, you set frontend JavaScript standards even if backend is your primary focus.</strong>
<ul>
  <li><strong>Full-stack awareness.</strong> CTOs who can review React code, diagnose browser performance issues, and understand frontend build pipelines earn respect from full-stack teams.</li>
  <li><strong>TypeScript mandate.</strong> Any serious project should use TypeScript over plain JavaScript. This is an architectural decision — enforce it from day one.</li>
  <li><strong>Performance budget.</strong> Set JavaScript bundle size budgets (e.g., < 200KB gzipped for initial load). Review lighthouse scores in CI/CD.</li>
  <li><strong>API contract ownership.</strong> The architect owns the API contract between frontend and backend. Use OpenAPI specs generated from your ASP.NET Core APIs.</li>
</ul>",
        new() {
            "Explain the JavaScript event loop. What's the difference between microtasks and macrotasks?",
            "What is a closure? Give a practical use case in production code.",
            "How does prototypal inheritance differ from classical inheritance in C#/Java?",
            "Explain the difference between == and ===. Why does JavaScript have both?",
            "What are the different ways to handle async operations in JS? Compare callbacks, promises, and async/await."
        });

        // ── TypeScript ──────────────────────────────────────────────
        yield return ("programming-languages/typescript",
        @"<h5>Why TypeScript Over JavaScript</h5>
<p>TypeScript is JavaScript with <strong>static types</strong>. It catches bugs at compile time, enables better IDE tooling (IntelliSense, refactoring), and makes large codebases maintainable. Every major frontend framework (React, Angular, Vue) has first-class TypeScript support.</p>

<h5>Core Type System</h5>
<pre><code>// Basic types
let name: string = 'Alice';
let age: number = 30;
let isActive: boolean = true;
let items: string[] = ['a', 'b'];

// Interfaces — shape of data
interface User {
  id: number;
  name: string;
  email: string;
  role: 'admin' | 'user' | 'viewer';  // Union literal type
  address?: Address;                    // Optional
}

// Generic function
function firstOrDefault&lt;T&gt;(items: T[], predicate: (item: T) =&gt; boolean): T | undefined {
  return items.find(predicate);
}</code></pre>

<h5>Advanced Types</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>Type</th><th>Example</th><th>Use Case</th></tr></thead>
<tbody>
<tr><td>Union</td><td><code>string | number</code></td><td>Value can be one of several types</td></tr>
<tr><td>Intersection</td><td><code>User &amp; Admin</code></td><td>Combine multiple types</td></tr>
<tr><td>Discriminated Union</td><td><code>{ type: 'success', data: T } | { type: 'error', message: string }</code></td><td>Type-safe result types</td></tr>
<tr><td>Mapped Types</td><td><code>Partial&lt;User&gt;</code>, <code>Required&lt;User&gt;</code></td><td>Transform existing types</td></tr>
<tr><td>Template Literals</td><td><code>`on${Capitalize&lt;string&gt;}`</code></td><td>Dynamic string types</td></tr>
</tbody>
</table>

<h5>Type Guards</h5>
<pre><code>// User-defined type guard
function isUser(obj: unknown): obj is User {
  return typeof obj === 'object' &amp;&amp; obj !== null &amp;&amp; 'id' in obj &amp;&amp; 'name' in obj;
}

// Discriminated union pattern
type ApiResult&lt;T&gt; = 
  | { success: true; data: T }
  | { success: false; error: string };

function handleResult(result: ApiResult&lt;User&gt;) {
  if (result.success) {
    console.log(result.data.name);  // TypeScript knows data exists
  } else {
    console.error(result.error);     // TypeScript knows error exists
  }
}</code></pre>

<h5>Generics with Constraints</h5>
<pre><code>// Constrained generic — T must have an id
function findById&lt;T extends { id: number }&gt;(items: T[], id: number): T | undefined {
  return items.find(item =&gt; item.id === id);
}

// Utility types
type CreateUserDto = Omit&lt;User, 'id' | 'createdAt'&gt;;
type UserUpdate = Partial&lt;Pick&lt;User, 'name' | 'email'&gt;&gt;;</code></pre>",

        @"<strong>TypeScript adoption is an architectural decision with team-wide impact.</strong>
<ul>
  <li><strong>Strict mode from day one.</strong> Set <code>strict: true</code> in tsconfig.json. Relaxing it later is easy; tightening it on an existing codebase is painful.</li>
  <li><strong>Shared types.</strong> If your backend is .NET and frontend is TypeScript, use code generation (NSwag, openapi-generator) to generate TypeScript types from your OpenAPI spec. Never hand-maintain duplicate type definitions.</li>
  <li><strong>Type safety at boundaries.</strong> Use Zod or io-ts to validate data at runtime boundaries (API responses, form inputs). TypeScript types are erased at runtime — you need runtime validation too.</li>
  <li><strong>Monorepo consideration.</strong> In a monorepo (Nx, Turborepo), share TypeScript types between frontend and backend projects — single source of truth.</li>
</ul>",
        new() {
            "What's the difference between interface and type alias in TypeScript? When do you use each?",
            "Explain discriminated unions with a practical example. How do they improve type safety?",
            "How do generics in TypeScript compare to generics in C#?",
            "What are mapped types? Give examples of Partial, Pick, and Omit.",
            "How do you handle null safety in TypeScript? Compare with C# nullable reference types."
        });

        // ── Python ──────────────────────────────────────────────────
        yield return ("programming-languages/python",
        @"<h5>Why Python Matters</h5>
<p>Python dominates <strong>AI/ML, data science, scripting, and automation</strong>. As an architect, you'll encounter Python in data pipelines, ML model training, DevOps scripts, and increasingly in AI agent development. You don't need to master it like C#, but you need working fluency.</p>

<h5>Core Concepts for C# Developers</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>C# Concept</th><th>Python Equivalent</th><th>Key Difference</th></tr></thead>
<tbody>
<tr><td><code>List&lt;T&gt;</code></td><td><code>list</code></td><td>Python lists are dynamically typed — can mix types</td></tr>
<tr><td><code>Dictionary&lt;K,V&gt;</code></td><td><code>dict</code></td><td>Python dicts are ordered (3.7+), support comprehensions</td></tr>
<tr><td><code>class</code></td><td><code>class</code></td><td>Python uses duck typing, multiple inheritance, no interfaces</td></tr>
<tr><td><code>async/await</code></td><td><code>async/await</code></td><td>Python uses <code>asyncio</code> event loop, similar conceptually</td></tr>
<tr><td>NuGet</td><td><code>pip</code></td><td>Virtual environments (<code>venv</code>) isolate dependencies per project</td></tr>
<tr><td>LINQ</td><td>Comprehensions</td><td><code>[x*2 for x in items if x &gt; 0]</code></td></tr>
</tbody>
</table>

<h5>List Comprehensions & Generators</h5>
<pre><code># List comprehension (like LINQ Select + Where)
active_users = [u.name for u in users if u.is_active]

# Dictionary comprehension
user_map = {u.id: u.name for u in users}

# Generator (lazy evaluation like IEnumerable)
def fibonacci():
    a, b = 0, 1
    while True:
        yield a
        a, b = b, a + b</code></pre>

<h5>Key Libraries</h5>
<ul>
  <li><strong>FastAPI</strong> — Modern async web framework (like ASP.NET Minimal APIs)</li>
  <li><strong>pandas</strong> — Data manipulation and analysis</li>
  <li><strong>SQLAlchemy</strong> — ORM (like EF Core for Python)</li>
  <li><strong>pytest</strong> — Testing framework</li>
  <li><strong>LangChain</strong> — AI/LLM application framework</li>
</ul>",

        @"<strong>As an architect, Python literacy is essential for AI/ML initiatives.</strong>
<ul>
  <li><strong>AI/ML stack.</strong> Most AI frameworks (PyTorch, TensorFlow, LangChain) are Python-first. You need to read and review Python code even if your backend is .NET.</li>
  <li><strong>Polyglot architecture.</strong> A common pattern: .NET APIs for business logic, Python services for ML inference. The architect must design the communication (gRPC, message queues) between them.</li>
  <li><strong>Scripting and automation.</strong> Python scripts for data migration, ETL, and infrastructure automation complement your .NET core.</li>
</ul>",
        new() {
            "Compare Python and C# for building a REST API. When would you choose each?",
            "How does Python's GIL (Global Interpreter Lock) affect concurrency? How is it different from .NET?",
            "Explain Python virtual environments. How do they compare to .NET project-level NuGet packages?",
            "When would you use Python in a primarily .NET architecture? Give specific scenarios."
        });

        // ── Java ────────────────────────────────────────────────────
        yield return ("programming-languages/java",
        @"<h5>Why Java Matters</h5>
<p>Java powers <strong>massive enterprise systems</strong> worldwide — banking, insurance, telecoms, e-commerce. Understanding Java helps you integrate with Java-based services, understand Spring-based architectures, and appreciate the patterns that influenced .NET.</p>

<h5>Java vs C# Comparison</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>Concept</th><th>C#</th><th>Java</th></tr></thead>
<tbody>
<tr><td>Runtime</td><td>CLR (.NET)</td><td>JVM</td></tr>
<tr><td>DI Framework</td><td>Built-in</td><td>Spring (external)</td></tr>
<tr><td>ORM</td><td>EF Core</td><td>Hibernate / JPA</td></tr>
<tr><td>Web Framework</td><td>ASP.NET Core</td><td>Spring Boot</td></tr>
<tr><td>Build Tool</td><td>MSBuild / dotnet CLI</td><td>Maven / Gradle</td></tr>
<tr><td>Generics</td><td>Reified (runtime types)</td><td>Erased (compile-time only)</td></tr>
<tr><td>Properties</td><td>Auto-properties</td><td>Getter/Setter methods</td></tr>
<tr><td>Async</td><td>async/await</td><td>CompletableFuture, Virtual Threads (21+)</td></tr>
<tr><td>Value Types</td><td><code>struct</code></td><td>Project Valhalla (upcoming)</td></tr>
</tbody>
</table>

<h5>Spring Boot Basics</h5>
<pre><code>@RestController
@RequestMapping(""/api/users"")
public class UserController {
    @Autowired
    private UserService userService;

    @GetMapping(""/{id}"")
    public ResponseEntity&lt;User&gt; getUser(@PathVariable Long id) {
        return userService.findById(id)
            .map(ResponseEntity::ok)
            .orElse(ResponseEntity.notFound().build());
    }
}</code></pre>

<h5>JVM Architecture</h5>
<p>The JVM (Java Virtual Machine) is Java's equivalent of the CLR. Key concepts:</p>
<ul>
  <li><strong>Bytecode</strong> — Java compiles to bytecode (.class files), like .NET's IL</li>
  <li><strong>JIT Compilation</strong> — HotSpot JVM compiles hot code paths, similar to .NET's tiered compilation</li>
  <li><strong>Garbage Collection</strong> — G1GC (default), ZGC (low-latency), similar options to .NET's GC modes</li>
  <li><strong>Class Loading</strong> — Dynamic class loading, similar to .NET's AssemblyLoadContext</li>
</ul>",

        @"<strong>As an architect, Java knowledge helps you in enterprise integration and team leadership.</strong>
<ul>
  <li><strong>Enterprise integration.</strong> Many organisations run Java backends. As a .NET architect, you'll need to integrate with Spring-based services via REST, gRPC, or messaging.</li>
  <li><strong>Pattern origin.</strong> Many design patterns (Repository, Unit of Work, DDD) were popularised in the Java ecosystem. Understanding their Java roots helps you apply them better in .NET.</li>
  <li><strong>Hiring perspective.</strong> Java developers transitioning to .NET are common. Understanding both helps you assess and onboard them effectively.</li>
</ul>",
        new() {
            "Compare C# and Java generics. Why does Java use type erasure?",
            "What is Spring Boot's @Autowired and how does it compare to .NET's built-in DI?",
            "Compare EF Core and Hibernate/JPA. What are the key differences?",
            "How do Java Virtual Threads (Project Loom) compare to C# async/await?"
        });

        // ── Go ──────────────────────────────────────────────────────
        yield return ("programming-languages/go",
        @"<h5>Why Go Matters</h5>
<p>Go (Golang) was created at Google for building <strong>fast, concurrent, cloud-native services</strong>. Docker, Kubernetes, Terraform, and Prometheus are all written in Go. It's the language of cloud infrastructure.</p>

<h5>Go vs C# — Key Differences</h5>
<table class='table table-bordered table-sm'>
<thead><tr><th>Aspect</th><th>C#</th><th>Go</th></tr></thead>
<tbody>
<tr><td>Typing</td><td>OOP with classes, inheritance</td><td>Structural typing, composition over inheritance</td></tr>
<tr><td>Concurrency</td><td>async/await, Tasks, Threads</td><td>Goroutines + Channels (CSP model)</td></tr>
<tr><td>Error handling</td><td>Exceptions (try/catch)</td><td>Explicit error returns (<code>value, err</code>)</td></tr>
<tr><td>Binary</td><td>Requires .NET runtime</td><td>Single statically-linked binary</td></tr>
<tr><td>Generics</td><td>Since C# 2.0</td><td>Since Go 1.18 (2022) — limited</td></tr>
<tr><td>Startup time</td><td>~100ms (JIT) or fast (AOT)</td><td>~5ms (native binary)</td></tr>
</tbody>
</table>

<h5>Goroutines & Channels</h5>
<pre><code>// Goroutines — lightweight concurrent functions
func fetchAll(urls []string) []string {
    results := make(chan string, len(urls))

    for _, url := range urls {
        go func(u string) {
            resp, _ := http.Get(u)
            body, _ := io.ReadAll(resp.Body)
            results &lt;- string(body)
        }(url)
    }

    var all []string
    for range urls {
        all = append(all, &lt;-results)
    }
    return all
}</code></pre>

<h5>Error Handling Pattern</h5>
<pre><code>// Go's explicit error handling (no exceptions)
func getUser(id int) (*User, error) {
    row := db.QueryRow(""SELECT name FROM users WHERE id = ?"", id)
    var user User
    if err := row.Scan(&amp;user.Name); err != nil {
        return nil, fmt.Errorf(""getUser(%d): %w"", id, err)
    }
    return &amp;user, nil
}

// Caller must check error
user, err := getUser(42)
if err != nil {
    log.Fatal(err)
}</code></pre>

<h5>Why Go for Microservices</h5>
<ul>
  <li><strong>Tiny binaries</strong> — ~10MB static binary, perfect for containers</li>
  <li><strong>Fast startup</strong> — Milliseconds, ideal for auto-scaling and serverless</li>
  <li><strong>Low memory</strong> — Goroutines use ~2KB stack (threads use ~1MB)</li>
  <li><strong>Simple deployment</strong> — Single binary, no runtime dependency</li>
</ul>",

        @"<strong>As an architect, you should know when Go is the right tool over .NET.</strong>
<ul>
  <li><strong>CLI tools and infrastructure.</strong> If you're building internal developer tools, CLI utilities, or infrastructure components, Go's single-binary deployment is unbeatable.</li>
  <li><strong>Polyglot decisions.</strong> In a microservices architecture, some services might benefit from Go (high-concurrency proxies, API gateways) while business logic stays in .NET.</li>
  <li><strong>Team skills.</strong> Go is easy to learn but opinionated. A C# developer can become productive in Go in 2 weeks. Consider it for teams that need fast onboarding.</li>
</ul>",
        new() {
            "Compare goroutines with C# Tasks. How does Go's concurrency model differ from .NET's?",
            "Why does Go use explicit error returns instead of exceptions? What are the trade-offs?",
            "When would you choose Go over .NET for a microservice? Give specific criteria.",
            "How does Go's interface system differ from C#'s? What is structural typing?"
        });
    }
}
