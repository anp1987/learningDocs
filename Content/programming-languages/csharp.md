---
slug: csharp
title: "C#"
category: programming-languages
level: Master
why: >
  C# is the backbone of the .NET ecosystem. As your primary language, deep mastery
  lets you write performant, type-safe, enterprise-grade applications.
when: >
  Every day — it's your main language for backend, APIs, desktop, and cloud applications.
keyPoints:
  - Type system and generics
  - async/await and Task-based patterns
  - LINQ
  - Pattern matching
  - Records and value types
  - Source generators
interviewQuestions:
  - Explain the difference between value types and reference types in C#.
  - How does async/await work under the hood?
  - What are source generators and when would you use them?
  - Explain pattern matching in C# with examples.
  - What are records and when should you prefer them over classes?
architectPerspective: |
  <strong>C# mastery is your competitive advantage as a .NET architect.</strong>
  <ul>
    <li><strong>Language features drive architecture.</strong> Records enable immutable domain models. Pattern matching simplifies complex business rules. Source generators eliminate reflection at startup.</li>
    <li><strong>Stay current.</strong> Each C# version brings features that change how you design systems — nullable reference types improved null safety, required properties simplified DTOs.</li>
    <li><strong>Performance awareness.</strong> Know when to use Span&lt;T&gt;, stackalloc, and value types to eliminate allocations in hot paths.</li>
  </ul>
---

<h5>C# — Your Primary Language</h5>
<p>C# is a modern, multi-paradigm language that supports object-oriented, functional, and data-driven programming. It's the primary language for the .NET ecosystem.</p>

<h5>Key Features for Mastery</h5>
<ul>
  <li><strong>Type System</strong> — generics, constraints, covariance/contravariance, nullable reference types</li>
  <li><strong>Async/Await</strong> — Task-based Asynchronous Pattern, ValueTask, IAsyncEnumerable</li>
  <li><strong>LINQ</strong> — query syntax, method syntax, expression trees, custom providers</li>
  <li><strong>Pattern Matching</strong> — switch expressions, property patterns, list patterns (C# 11+)</li>
  <li><strong>Records</strong> — immutable data types, with-expressions, positional syntax</li>
  <li><strong>Source Generators</strong> — compile-time code generation, replacing reflection</li>
</ul>

<h5>Modern C# (11/12/13) Highlights</h5>
<pre><code>// Records for immutable domain models
public record Money(decimal Amount, string Currency);

// Pattern matching with switch expressions
var discount = customer switch
{
    { Tier: "Gold", OrderCount: > 100 } => 0.20m,
    { Tier: "Silver" } => 0.10m,
    _ => 0m
};

// Collection expressions (C# 12)
int[] numbers = [1, 2, 3, 4, 5];

// Primary constructors (C# 12)
public class OrderService(IOrderRepository repo, ILogger&lt;OrderService&gt; logger)
{
    public async Task&lt;Order&gt; GetAsync(Guid id) =&gt; await repo.FindAsync(id);
}</code></pre>
