# ADR-0014 — World Kernel responsibilities and communication forms

- Status: Accepted architectural direction (P04.4.1), 2026-12-08.
- Owner approval: [issue #199](https://github.com/pjotrcasteel/Aetherion/issues/199).
- Related: [ADR-0001](ADR-0001-in-process-modular-architecture.md), [ADR-0008](ADR-0008-supporting-infrastructure.md), [ADR-0009](ADR-0009-single-authoritative-state-owner.md), [ADR-0012](ADR-0012-state-lifetimes-and-consistency.md), [ADR-0013](ADR-0013-performance-first.md).

## Context and decision

The central World Kernel coordinates independent platform and game responsibilities without becoming a domain owner or serial bottleneck. Accept the following logical responsibilities, not a required class, project or thread layout.

| Responsibility | Scope |
| --- | --- |
| Engine Registry | Register and validate engines and capabilities |
| Lifecycle Coordinator | Coordinate initialization, activation and shutdown |
| Command Router | Route action requests to their authoritative owner |
| Event Dispatcher | Distribute facts about completed changes or occurrences |
| Query Router | Route read-only information requests |
| Snapshot Coordinator | Coordinate consistent read and save boundaries |
| Execution Coordinator | Coordinate execution order and jobs |
| Diagnostics | Expose communication and execution evidence |

Supporting infrastructure supplies mechanisms; the Kernel coordinates their use. Domain rules, authoritative state and mutation decisions stay with owners. No concrete game dependency or direct inter-engine calls.

## Primary communication forms

| Form | Meaning | Illustrative example |
| --- | --- | --- |
| Command | Request an action or change; owner decides outcome | ApplyForce |
| Event | Report something that actually occurred | TerrainChanged |
| Query | Obtain read-only information | GetEntityPosition |

Use strongly typed in-process C# contracts; callers depend on contracts, not concrete engine implementations. Internal communication does not require serialization, network transport or durable storage for every message. Support synchronous and deferred execution where appropriate; batch high-volume operations and coordinate independent work without violating ownership. These are architectural directions, not selected routing algorithms, queue semantics or fixed API signatures. Central coordination does not imply serial execution. ADR-0013 requires measured performance without weakening correctness.

## Consequences and validation

- Define command outcomes, event visibility/order, query read validity, routing registration, contract versioning and failure semantics in subsequent P04.4 steps; P04.5 resolves scheduling, P04.8 recovery and P04.9/P05 measured performance.
- Later verify route uniqueness where required, subscriber isolation, correct read-only semantics, initialization failures, dependency enforcement and representative batch throughput/latency/allocations.
- No production implementation, new gameplay, selected library, threading model or performance budget. Documentation self-review only; no runtime validation performed. No ChatGPT Work before P10.
