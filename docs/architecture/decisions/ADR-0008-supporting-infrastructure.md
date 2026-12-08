# ADR-0008 — Supporting infrastructure and consolidated responsibility inventory

- Status: Accepted architectural direction (P04.2.6), 2026-12-08.
- Owner approval: [issue #187](https://github.com/pjotrcasteel/Aetherion/issues/187).
- Related: [ADR-0001](ADR-0001-in-process-modular-architecture.md), [ADR-0002](ADR-0002-game-content-and-configuration.md), [ADR-0004](ADR-0004-world-simulation-boundaries.md), [ADR-0005](ADR-0005-intelligence-interaction-boundaries.md), [ADR-0006](ADR-0006-presentation-boundaries.md), [ADR-0007](ADR-0007-wyrmforge-game-system-boundaries.md).

## Context

The engine inventory needs supporting mechanisms for device input, content validation, time, persistence, execution and verification. These should be reusable without turning infrastructure into a second orchestrator or a shared mutable world authority. V1/V2 lessons favor measured performance and reproducible evidence.

## Alternatives

- Embed support functionality separately inside every engine: duplication and inconsistent semantics.
- Classify every supporting capability as a domain engine or force its implementation into the Kernel: unnecessary boundaries or an oversized Kernel.
- Distinguish logical infrastructure responsibilities from domain engines, with explicit boundaries and controlled access.

## Decision

Accept the third approach.

| Supporting responsibility | Scope |
| --- | --- |
| Input | Touch, keyboard, mouse and mapping device input to actions/intents |
| Content Pipeline | Importing, loading and validating game content |
| Persistence | Save/load, snapshot storage and recovery mechanisms |
| Diagnostics | Logging, tracing and failure diagnostics |
| Profiler | CPU, GPU, memory and per-engine performance evidence |
| Job Scheduler | Controlled parallel execution |
| Simulation Clock | Simulation time, ticks and time scaling |
| Randomness | Reproducible seeded random mechanisms |
| Testing Framework | Headless simulation, scenario execution and contract testing |

Supporting services do not provide a backdoor for direct inter-engine calls, unauthorized mutations or game-specific policy. Kernel coordinates engine lifecycle and execution; supporting components provide mechanisms, not a second domain coordinator. Persistence handles storage and restoration mechanisms, not independent authority over domain state. Exact boundaries, ownership, scheduling/clock semantics and random stream isolation remain to be designed.

Include observability from the beginning, with per-engine execution and relevant resource/queue measurements. Illustrative dashboard numbers are not measured results or approved budgets. Aetherion supplies reusable headless test mechanisms; WyrmForge supplies game-specific scenarios. An illustrative scenario generates a seeded world, places actors, submits a spell intent, verifies damage and terrain changes, saves/restores and checks outcomes without rendering/audio. Exact test protocols and deterministic equivalence guarantees remain open.

## Consolidated P04.2 inventory

| Group | Logical responsibilities |
| --- | --- |
| World Simulation (9) | World Generation (including material placement/distribution), Terrain, Streaming, Physics, Structural, Fluid, Environment, Material, Entity |
| Intelligence & Interaction (4) | Perception, Intelligence, Navigation, Interaction |
| Presentation (6) | Rendering, Lighting, Animation, VFX, Audio, UI |
| WyrmForge game systems (6) | Magic, Combat, Encounter, Hunt, Progression, Inventory |
| Supporting infrastructure (9) | Input, Content Pipeline, Persistence, Diagnostics, Profiler, Job Scheduler, Simulation Clock, Randomness, Testing Framework |
| World Kernel | Coordination-only central organ |

This consolidates earlier accepted directions, not a new technology choice, a fixed number of projects or a mandate to implement every capability at full depth for Fire Tier I. P04.2 is complete; P04.3 State Ownership is next, within P04.

## Consequences and validation

- Define exact ownership, public contracts, scheduling, persistence/recovery, randomness semantics, performance budgets and supporting technology during the relevant preparation steps.
- Later verification should cover content validation, reproducible controlled inputs, headless scenarios, save/restore, diagnostics and measured scheduling overhead, without bypassing authority or direct dependency restrictions.
- Documentation self-review only; no runtime validation performed. No production implementation or ChatGPT Work before P10.
