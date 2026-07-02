---
slug: monolith
title: Monolith
category: architecture
level: Essential
why: >
  A monolithic architecture deploys the entire application as a single unit.
  Understanding monoliths is essential because most applications start here,
  and knowing when to stay vs. when to migrate is a critical architectural decision.
when: >
  Starting new projects, maintaining existing monoliths, evaluating whether to move
  to microservices.
keyPoints:
  - Single deployable unit
  - Shared database and process
  - In-process communication
  - Simpler operations and debugging
  - Can scale vertically or with multiple instances
  - Modular monolith is the modern best practice
interviewQuestions:
  - What are the advantages and disadvantages of a monolithic architecture?
  - When would you choose a monolith over microservices?
  - What is a modular monolith and how does it differ from a traditional monolith?
  - How do you scale a monolithic application?
  - What patterns help maintain a monolith as the codebase grows?
architectPerspective: |
  <strong>Start monolith, extract later — this is the pragmatic default.</strong>
  <ul>
    <li><strong>Modular monolith first.</strong> Enforce module boundaries with separate projects/assemblies even inside one deployment unit. This gives you microservice-like separation without the operational cost.</li>
    <li><strong>Premature decomposition is expensive.</strong> Splitting too early means you'll get service boundaries wrong, then spend months refactoring distributed systems — far harder than refactoring a monolith.</li>
    <li><strong>Scale the team, then the architecture.</strong> Microservices solve team scaling problems more than technical ones. A 5-person team almost never needs microservices.</li>
  </ul>
---

<h5>What Is a Monolith?</h5>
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
  <li><strong>Deployment coupling</strong> — a one-line change requires redeploying the entire application.</li>
  <li><strong>Scaling granularity</strong> — you can't scale a single module independently.</li>
  <li><strong>Technology lock-in</strong> — the whole app shares one tech stack.</li>
  <li><strong>Team coupling</strong> — large teams step on each other's toes with merge conflicts and shared code.</li>
</ul>

<h5>The Modern Monolith (Modular Monolith)</h5>
<p>A modular monolith enforces <strong>strict module boundaries</strong> while remaining a single deployment unit. Each module has its own project, domain model, and data access — but they deploy together.</p>
<pre><code>Solution/
├── src/
│   ├── Web/              (thin host — routing, DI wiring)
│   ├── Modules/
│   │   ├── Orders/       (Orders.Domain, Orders.Application, Orders.Infrastructure)
│   │   ├── Inventory/
│   │   └── Payments/
│   └── Shared/           (cross-cutting: auth, logging, events)
</code></pre>
