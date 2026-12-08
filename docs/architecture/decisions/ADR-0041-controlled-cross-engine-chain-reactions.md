# ADR-0041 — Controlled cross-engine chain reactions

- Status: Accepted architectural direction (P04.7.9), 2026-12-08.
- Owner approval: [issue #255](https://github.com/pjotrcasteel/Aetherion/issues/255).
- Related: [ADR-0012](ADR-0012-state-lifetimes-and-consistency.md), [ADR-0015](ADR-0015-communication-contract-semantics.md), [ADR-0020](ADR-0020-dependency-aware-workload-scheduling.md), [ADR-0021](ADR-0021-overload-and-recovery-strategy.md), [ADR-0033](ADR-0033-unified-world-interactions.md), [ADR-0034](ADR-0034-terrain-destruction-and-localized-mutations.md), [ADR-0037](ADR-0037-material-interactions-and-environmental-processes.md), [ADR-0039](ADR-0039-dynamic-traversal-and-navigation.md), [ADR-0040](ADR-0040-natural-adaptive-creature-intelligence.md).

## Decision

Preserve emergent, legitimate gameplay chain reactions while bounding the computational work arising from cross-engine interactions. Owners define domain semantics, required consequences, dependencies and deadlines; the World Kernel coordinates contract dispatch and scheduling without taking ownership of domain state. Extend the accepted in-process batching, dependency-aware scheduling and overload principles to combined living-world interactions. Do not introduce an enterprise message bus or a new mandatory engine.

Investigate compatible event/work batching, semantic deduplication, spatial grouping, change detection, dependency ordering, eligible deferred processing and unintended cycle detection. Coalesce derived work only when equivalent results are preserved; never conflate legitimately distinct damage, impacts, rewards or other authoritative changes. Preserve causal identity, attribution and committed fact semantics. Feedback that produces a meaningful state change may be legitimate; do not suppress all recurring events or physical propagation as cycles. No unbounded recursive dispatch, queue growth or catch-up. Exact causal tracking, coalescing rules, cycle detection and queue representation remain open.

## Deadlines and capacity

Distinguish deadline-critical consequences, safely batched/deferred work and independently scalable optional presentation. Classification is workload- and dependency-specific, not assigned permanently by engine. Relevant collision and hazards must be ready before dependent actions consume them; deferred navigation or structural work cannot override physical correctness. Preserve fixed authoritative time, required outcomes, voxel scale, progression, cross-chunk consistency and normal-play continuity. A computational budget is not a gameplay rule or permission to discard accepted mandatory work. Use bounded admission, backpressure, eligible deferral, optional quality scaling and the approved overload/recovery direction when capacity is exhausted. Exact limits, deadlines, pause and recovery boundaries remain open; no guarantee of unlimited real-time computation.

## Consolidation and validation

P04.7 design direction is consolidated in ADR-0033 through ADR-0041, retaining all prior criteria, including natural creature behavior at low cost. P04.8 elaborates durable consistency and recovery; P04.9/P05 define and measure representative budgets. Validate cross-engine cascades, distinct repeated effects, batch equivalence, intentionally legitimate feedback, unintended loops, deadline and dependency correctness, bounded resource use, overload handling, and equivalent mandatory outcomes under optional scaling. Measure combined destructive attacks, environmental propagation, structural collapse, physics and navigation on target devices. No fixed algorithm, numerical target, new gameplay scope or production implementation approved. Documentation self-review only; no runtime validation or independent review. No ChatGPT Work before P10.
