# ADR-0005 — Intelligence & Interaction responsibility boundaries

- Status: Accepted architectural direction (P04.2.3), 2026-12-08.
- Owner approval: [issue #181](https://github.com/pjotrcasteel/Aetherion/issues/181).
- Related: [ADR-0001](ADR-0001-in-process-modular-architecture.md), [ADR-0002](ADR-0002-game-content-and-configuration.md), [ADR-0004](ADR-0004-world-simulation-boundaries.md).

## Context

Creatures must behave according to their species and configured goals in a changing physical world. WyrmForge-specific creatures and behaviors must not become platform dependencies. Perception, decision-making, route planning and authoritative execution should remain distinguishable.

## Alternatives

- Monolithic creature AI that directly queries and mutates other engines: simple initially but violates ownership and dependency boundaries.
- Game-specific implementation for every creature: duplicates general mechanisms.
- Generic logical responsibilities, configured by the game and coordinated through the Kernel: separates concerns and supports reuse.

## Decision

Accept the third approach.

| Responsibility | Aetherion mechanism | Game-provided definitions/configuration |
| --- | --- | --- |
| Perception | Sight, hearing and observations based on simulation facts | Sensory capabilities, ranges and sensitivities |
| Intelligence | Decisions, behavioral execution and memory; emits intentions | Behavior profiles, goals and priorities |
| Navigation | Reachability and route planning over current world geometry | Locomotion capabilities and traversal constraints |
| Interaction | Generic interaction validation and coordination of requested actions | Available actions and interaction rules |

Perception observes; Intelligence decides; Navigation plans; Physics executes physical movement. Intelligence consumes observations rather than assuming unrestricted world knowledge. Navigation must respond to committed terrain changes and actor-specific movement capabilities; stale routes cannot override physical constraints. Avoid full-world navigation rebuild per changed voxel; the invalidation/update strategy remains to be designed and measured. Interaction must not independently mutate state owned by another responsibility or bypass game-specific rules. Effects and results are communicated through the World Kernel under explicit contracts.

Audio playback and animation present outcomes; simulation hearing is distinct from presentation audio. Animal flight, wandering undead and territorial creatures illustrate profiles, not new content or mandatory behavior for any named creature. No hardcoded game-specific logic in Aetherion.

## Consequences and validation

- Logical responsibilities do not mandate four physical projects or full simulation feature depth for Fire Tier I.
- Exact behavior model, observation semantics, state ownership, routes and invalidation, action protocols, scheduling and performance budgets remain open in P04.3–P04.9/P05.
- Later validation should demonstrate different behavior profiles using the same mechanisms, occluded or unavailable observations, route updates after destructible-terrain changes, actor-specific traversability, and rejected interactions without unauthorized mutation. Test designs and actual results are pending.
- Documentation self-review only; no runtime validation performed. No production implementation or ChatGPT Work before P10.
