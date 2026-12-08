# ADR-0016 — Contract registration and dependency boundaries

- Status: Accepted architectural direction (P04.4.3), 2026-12-08.
- Owner approval: [issue #203](https://github.com/pjotrcasteel/Aetherion/issues/203).
- Related: [ADR-0001](ADR-0001-in-process-modular-architecture.md), [ADR-0002](ADR-0002-game-content-and-configuration.md), [ADR-0013](ADR-0013-performance-first.md), [ADR-0014](ADR-0014-world-kernel-responsibilities.md), [ADR-0015](ADR-0015-communication-contract-semantics.md).

## Context and decision

Accept explicit registration, contract isolation, fail-fast validation, precomputed routing direction and automated architecture enforcement. The host composes implementations; engines depend on public contracts rather than other engine implementations or the Kernel implementation. The Kernel mediates all inter-engine calls and does not depend on concrete game systems. Aetherion must not depend on WyrmForge. Game-specific contracts must not introduce a reverse platform dependency. No shared mutable authority or service-locator escape.

Each participating engine declares supported command/query handlers, published events, subscriptions and required/provided capabilities. Validate the composed configuration before activating the world.

| Registration condition | Outcome |
| --- | --- |
| Ambiguous command or query ownership | Reject initialization |
| Required handler or capability missing | Reject initialization |
| Incompatible required contract | Reject initialization |
| Event with zero subscribers | Allowed |
| Optional engine absent | Allowed if remaining required contracts are satisfied |

Registration and routing should be resolved ahead of hot-path execution where appropriate. Source generation, typed delegates and compact dispatch tables are candidates, not selected implementations. Measure routing throughput, latency, allocations and startup cost. No mandatory reflection, serialization or network transport in hot paths.

## Enforcement and replacement

Use automated architecture checks to prevent direct or indirect implementation dependencies, platform-to-game dependencies, circular project dependencies, presentation mutation of authoritative simulation state and access to other owners' internals. Enforce applicable checks in CI when established. Static checks alone cannot prove runtime ownership: supplement with contract and integration tests. Exact assemblies, tools, checks and CI wiring remain P07/P08 work.

Contract-compatible engines may be substituted at composition time for testing or platform-specific execution. Optional presentation participants must support headless testing without changing gameplay. Reference/optimized variants are optional where evidence justifies them, not a requirement to build every engine twice. No live hot swapping requirement approved. Contract compatibility rules, lifecycle and resource cleanup protocols remain to be designed.

## Consequences and validation

- Next P04.4.4 resolves contract evolution, failure and lifecycle semantics; P04.5 scheduling, P04.9/P05 measured performance, P07/P08 enforcement follow.
- Proposed evidence: missing/duplicate handler and incompatible capability startup rejection, valid optional absence, equivalent substitute behavior, negative dependency tests, headless composition, routing benchmarks. No executed evidence yet.
- Preserve first-playable scope and all non-negotiables. Logical responsibility boundaries are not a mandate for separate projects or full feature depth. No technology selection, production implementation or ChatGPT Work before P10. Documentation self-review only.
