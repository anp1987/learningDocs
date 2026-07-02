---
slug: event-driven
title: Event-Driven Architecture
category: architecture
level: Essential
why: >
  In EDA, components communicate by producing and consuming events rather than
  direct calls. This enables loose coupling, scalability, and reactive behaviour.
when: >
  Building scalable distributed systems, decoupling microservices, implementing
  real-time features, and handling asynchronous workflows.
keyPoints:
  - Components communicate via events, not direct calls
  - Enables loose coupling and independent scalability
  - Supports choreography and orchestration patterns
  - Foundation for CQRS and Event Sourcing
  - Requires idempotent consumers
  - Eventual consistency is the trade-off
interviewQuestions:
  - Compare choreography and orchestration. When would you use each?
  - What is the difference between domain events and integration events?
  - How do you handle eventual consistency in the UI?
  - How do you ensure idempotency in event consumers?
  - What is event schema evolution and why is it important?
architectPerspective: |
  <strong>Event-driven architecture is the foundation of scalable distributed systems.</strong>
  <ul>
    <li><strong>Start with domain events.</strong> Even in a monolith, publishing domain events via MediatR decouples modules and prepares for future extraction.</li>
    <li><strong>Idempotency is non-negotiable.</strong> Events can be delivered multiple times. Every consumer must handle duplicates gracefully.</li>
    <li><strong>Event schema evolution.</strong> Plan for event versioning from day one — you can't change event schemas without breaking consumers. Use backward-compatible changes only.</li>
    <li><strong>Observability.</strong> Distributed event flows are hard to debug. Invest in correlation IDs, distributed tracing, and event flow visualisation.</li>
  </ul>
---

<h5>Event-Driven Architecture (EDA)</h5>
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
<p>EDA trades <strong>strong consistency for availability and scalability</strong>. When Service A publishes an event, Service B may not process it for seconds or minutes. Your UI and business logic must handle this gracefully.</p>
