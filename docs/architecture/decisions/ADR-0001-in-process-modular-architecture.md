# ADR-0001 — In-process modular architecture and coordination-only World Kernel

- Status: Accepted architectural direction (P04.1), 2026-12-08.
- Owner approval: [issue #171](https://github.com/pjotrcasteel/Aetherion/issues/171).
- Foundation: F01–F05 and [non-negotiables](../../memory/NON_NEGOTIABLES.md).

## Context

Aetherion must provide reusable game/world simulation capabilities without repeating V1 responsibility concentration or V2 direct implementation coupling. The first target is a mobile-first single-player Fire Tier I Hunt, not a distributed service deployment. The owner requires one central organ coordinating all engines, not owning their domain state.

## Alternatives considered

- Tightly coupled in-process monolith: low communication overhead but weak ownership, isolation and substitution boundaries.
- Distributed engine services: process isolation, but network, serialization, latency and operational costs are unnecessary for the current single-player target.
- In-process modular architecture: explicit boundaries and testability without mandatory process/network communication.

## Decision

Use an in-process modular C# architecture. A host composes the World Kernel and independent engines. All inter-engine coordination is mediated by the Kernel using explicit public contracts. Engine implementations must not reference or invoke other engine implementations or the Kernel implementation, directly or through service locators. Each authoritative state has one owner; no shared mutable world authority. Presentation is independent of simulation, consumes read-only outputs and submits intents through the Kernel rather than mutating simulation state. Engines are independently testable and replaceable within their contracts.

The World Kernel coordinates; engines implement their own domain logic. The Kernel does not calculate damage, generate terrain, choose creature behavior or render graphics. Parallel execution is considered only where safe and demonstrably useful.

## Consequences and validation

- Contract boundaries and ownership require explicit design, including cross-engine consistency, lifecycle, failures and scheduling.
- In-process execution does not guarantee low overhead or determinism. Measure representative workload costs, allocations, queue growth and device performance.
- Prove substitution through contract/integration tests and enforce prohibited dependencies with architecture checks during later phases.
- Exact engine count, project layout, runtime/framework, renderer, transport implementation, fixed-step semantics, job scheduling, persistence/recovery and budgets remain open in P04/P05/P08. No production implementation or ChatGPT Work before P10 approval.

Documentation self-review only; no runtime validation performed.
