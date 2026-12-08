# ADR-0033 — Unified world interactions

- Status: Accepted architectural direction (P04.7.1), 2026-12-08.
- Owner approval: [issue #239](https://github.com/pjotrcasteel/Aetherion/issues/239).
- Related: [ADR-0004](ADR-0004-world-simulation-boundaries.md), [ADR-0006](ADR-0006-presentation-boundaries.md), [ADR-0013](ADR-0013-performance-first.md), [ADR-0019](ADR-0019-adaptive-performance-controller.md), [ADR-0031](ADR-0031-cross-chunk-consistency.md).

## Decision

Use source-independent physical mechanisms for equivalent world interactions originating from spells, creature attacks, falling objects and environmental events. Game systems define intent, eligibility, attribution and game-specific rules; generic engines interpret applicable physical and material properties and own their respective state. World Kernel coordinates through public contracts, does not own domain rules or duplicate authoritative state, and permits no direct engine dependencies. Emergent secondary consequences follow from committed state changes and applicable rules rather than custom source-specific implementations of equivalent physical effects.

For example, a Fireball can damage destructible terrain; lost support can cause a tree to fall, collide with a creature and obstruct a route. The relevant engines determine physical outcomes and navigation consequences; game-owned Combat determines applicable creature damage. The sequence illustrates composition, not a mandatory effect chain, exact processing order or additional first-playable scope. Preserve prior destruction, progression, safety and ownership constraints.

## Performance and correctness

Distinguish gameplay-relevant terrain changes, bodies, collision, damage and navigation from purely cosmetic debris, dust and fragments. The Adaptive Performance Controller may independently adjust optional presentation detail without changing authoritative outcomes. Do not silently drop mandatory work, change the 1:1 source-pixel voxel scale or make required collision dependent on particles or rendering. Bound causal processing and coordinate readiness, cross-region dependencies and failure handling under the existing scheduling direction; exact execution ordering, contracts, depth, resource limits and deferred-work semantics remain open.

## Validation

Compare equivalent physical inputs from different sources with the same applicable properties; validate secondary consequences, single state authority, relevant collision/navigation updates, cross-region interactions and equivalent required outcomes with cosmetic workloads scaled down or disabled. Validate attribution and no duplicate effects, bounded causal chains and representative combined mobile workloads. No selected implementation or new gameplay scope. Documentation self-review only; no runtime validation or independent review. No production implementation or ChatGPT Work before P10.
