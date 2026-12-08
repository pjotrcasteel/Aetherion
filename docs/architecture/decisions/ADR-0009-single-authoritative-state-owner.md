# ADR-0009 — Single authoritative state owner

- Status: Accepted architectural direction (P04.3.1), 2026-12-08.
- Owner approval: [issue #189](https://github.com/pjotrcasteel/Aetherion/issues/189).
- Related: [ADR-0001](ADR-0001-in-process-modular-architecture.md), [ADR-0004](ADR-0004-world-simulation-boundaries.md), [ADR-0006](ADR-0006-presentation-boundaries.md), [ADR-0007](ADR-0007-wyrmforge-game-system-boundaries.md), [ADR-0008](ADR-0008-supporting-infrastructure.md).

## Context

A logical entity participates in several engine responsibilities: physical motion, behavior, health, magic, inventory, presentation and progression. A globally mutable entity or world object would violate independent ownership, enable unintended changes and complicate testing and parallel execution.

## Alternatives

- Shared mutable entity/world model accessed by all systems: simple initial access, weak ownership and coupling.
- Central Kernel owns all domain state: concentrates domain responsibility in the coordinator.
- Owner-local authoritative state linked by identity and accessed through explicit contracts.

## Decision

Accept the third approach and five rules:

1. Single Writer: only the responsible owner may mutate its authoritative state. This is logical authority, not a prescribed threading model.
2. Multiple Readers: other responsibilities obtain relevant read-only information via explicit contracts mediated by the World Kernel.
3. Shared Identity: responsibilities refer to the same logical entity using EntityId rather than sharing a mutable entity object.
4. No Shared Mutable State: no global mutable WorldState or Player model accessible for arbitrary writes. The Kernel does not own domain state.
5. Explicit Mutation Requests: changes to another responsibility's state are requested via Kernel-mediated contracts and decided by the authoritative owner.

A read-only projection, derived cache or presentation state is not a competing authoritative copy. Read-only views, snapshots and buffers may avoid unnecessary copying when ownership, lifetime and consistency are guaranteed. No unrestricted mutable aliases, service locator escape or direct cross-engine implementation calls.

Illustrative example: Physics reports landing/impact facts; WyrmForge Combat applies configured fall-damage rules and relevant progression modifiers, updates health, and emits committed outcomes for presentation. Physics never writes health, and Combat never directly writes physical position. The example is not an approved event sequence, damage formula or new gameplay decision.

## Consequences and validation

- Define a concrete ownership matrix for platform, game and infrastructure state in P04.3.2, including overlapping responsibilities and state lifetimes.
- Resolve identity creation/reuse, entity lifecycle, snapshot versions and validity, read consistency, mutation order, transactions and recovery in subsequent preparation.
- No mandatory ECS, data layout, ID representation, copy strategy, storage engine or synchronization model selected.
- Later verification should prove unauthorized writes cannot occur, reads do not expose mutable authority, shared identity resolves correctly, and owner-mediated mutations preserve invariants. Test details and executed evidence remain pending.
- Documentation self-review only; no runtime validation performed. No production implementation or ChatGPT Work before P10.
