# ADR-0010 — State ownership matrix

- Status: Accepted architectural direction (P04.3.2), 2026-12-08.
- Owner approval: [issue #191](https://github.com/pjotrcasteel/Aetherion/issues/191).
- Related: [ADR-0009](ADR-0009-single-authoritative-state-owner.md), [ADR-0004](ADR-0004-world-simulation-boundaries.md), [ADR-0005](ADR-0005-intelligence-interaction-boundaries.md), [ADR-0006](ADR-0006-presentation-boundaries.md), [ADR-0007](ADR-0007-wyrmforge-game-system-boundaries.md), [ADR-0008](ADR-0008-supporting-infrastructure.md).

## Context

The five ownership rules require concrete responsibility assignments. A logical entity participates in multiple engines without sharing a mutable entity object. Derived state must not become an alternative source of truth.

## Alternatives

- Leave ownership implicit in the engine inventory, risking overlapping mutation rights.
- Centralize state in the Kernel, violating the coordination-only boundary.
- Record a logical owner matrix before selecting storage, data layout and consistency protocols.

## Decision

Accept the third approach. The following assignments define ownership boundaries, not complete field schemas or physical data layouts.

### Aetherion — World Simulation

| Owner | Own state |
| --- | --- |
| World Generation | Generation seed, generation plan and intermediate results |
| Terrain | Voxel occupancy, material assignments and terrain damage |
| Streaming | Chunk lifecycle, loading state and priorities |
| Physics | Physical position, rotation, velocity, bodies and colliders |
| Structural | Structural connections, support and stability results |
| Fluid | Fluid volume, flow and distribution |
| Environment | Temperature, combustion and environmental conditions |
| Material | Validated physical material definitions supplied by the game |
| Entity | EntityId, type reference and entity lifecycle |

### Aetherion — Intelligence & Interaction

| Owner | Own state |
| --- | --- |
| Perception | Current observations |
| Intelligence | Behavior state, goals, memory and intentions |
| Navigation | Navigation data, routes and reachability |
| Interaction | Status of requested interactions |

### Aetherion — Presentation

| Owner | Own presentation state |
| --- | --- |
| Rendering | Camera, render buffers and visual transforms |
| Lighting | Light sources and lighting data for rendering |
| Animation | Active clips, blends and playback progress |
| VFX | Particles, emitters and effect state |
| Audio | Playback, channels and mixing |
| UI | Screen navigation and local UI state |

Presentation state never becomes simulation authority. Physical transforms, gameplay-relevant facts and committed outcomes are read through contracts. Derived structural, navigation, perception and presentation data remain derived from authoritative inputs where applicable; owning a cache or calculation result does not confer ownership of those inputs.

### WyrmForge — Game Systems

| Owner | Own state |
| --- | --- |
| Magic | Spells, levels, mutators, research and cooldowns |
| Combat | Health, shields, armor and active status effects |
| Encounter | Encounter status, encounter phases and spawn rules |
| Hunt | Hunt status, gates, selected cards and results |
| Progression | XP, character level, School Mastery and Arcane Web |
| Inventory | Materials, banked/unbanked loot and material transactions |

Game systems may observe each other's facts through Kernel-mediated contracts. For example Magic may evaluate its defensive activation condition from Combat health but cannot directly mutate health or shields. Exact activation/settlement ordering remains open. Approved product rules remain binding.

### Supporting infrastructure and Kernel

Supporting components may own their operational state (pending jobs, clock, random generator state, diagnostics and stored snapshots). Persistence stores and retrieves owner-provided state, but does not gain domain authority. The Kernel owns coordination state only. No support-service bypass of ADR-0009 is permitted. Exact operational state assignment, snapshot/recovery protocols and consistency boundaries require subsequent design.

## Consequences and validation

- All assignments are logical; no prescribed project split, storage technology, ECS or data structure.
- P04.3.3 resolves entity identity and lifecycle; further preparation addresses read/snapshot semantics, ordering, cross-owner invariants, settlement, recovery, and performance.
- Later tests should verify that only the designated owner commits changes, consumers cannot mutate authoritative state, derived data follows source changes, and persistence restores owner state through controlled contracts. Evidence is not yet available.
- Documentation self-review only; no runtime validation performed. No new gameplay, production implementation or ChatGPT Work before P10.
