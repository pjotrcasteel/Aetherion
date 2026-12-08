# ADR-0004 — World Simulation responsibility boundaries

- Status: Accepted architectural direction (P04.2.2), 2026-12-08.
- Owner approval: [issue #179](https://github.com/pjotrcasteel/Aetherion/issues/179).
- Related: [ADR-0001](ADR-0001-in-process-modular-architecture.md), [ADR-0002](ADR-0002-game-content-and-configuration.md), [ADR-0003](ADR-0003-configurable-material-placement.md).

## Context

The reusable platform must generate coherent worlds and simulate physical changes without hardcoded WyrmForge content. Responsibilities must be explicit without prematurely requiring separate assemblies or full physical simulation in the first playable.

## Alternatives

- One world engine with all generation and physical rules: fewer boundaries but conflates distinct responsibilities and complicates isolated testing.
- Separate project for every capability immediately: prematurely fixes physical packaging and feature depth.
- Logical responsibility boundaries now, physical composition and feature depth after detailed design and feasibility.

## Decision

Accept the third approach and the nine logical World Simulation responsibilities below.

| Responsibility | Aetherion mechanism | Game-provided definitions/configuration |
| --- | --- | --- |
| World Generation | Initial landforms, geology, biomes, surface analysis, material placement and object distribution | World recipes, biome/placement rules, object definitions |
| Terrain | Authoritative committed voxel state, material assignments, terrain changes/destruction | Voxel material IDs and destruction policy |
| Streaming | Loading, unloading and prioritizing world regions | World extent and streaming requirements |
| Physics | Collision, gravity, forces and movement | Physical body/collider definitions and physical settings |
| Structural | Support, stability and collapse | Structural material properties and rules |
| Fluid | Fluid state, flow and interactions | Fluid properties and definitions |
| Environment | Temperature, combustion and environmental processes | Environmental properties and configured processes |
| Material | Interpretation of physical material definitions | Material properties and permitted operations |
| Entity | Entity identity, registration and lifecycle | Object/entity definitions |

World Generation creates initial world data. Runtime changes, including damage, fire, collapse and fluid interactions when enabled, arise through simulation rather than regenerating the initial world. Preserve Terrain authority and ADR-0003. All cross-engine communication uses Kernel-mediated contracts; state ownership is singular. No direct engine references or game-specific rules inside Aetherion. Games can configure supported capabilities; feature activation/dependency semantics remain to be designed.

## Consequences and validation

- These are logical responsibilities, not a requirement for nine projects, processes, or full feature implementation for Fire Tier I.
- P04.3 resolves exact state ownership and boundary cases; P04.4–P04.9 resolve contracts, ordering, streaming, interactions, recovery and budgets. P05 validates representative workloads on target devices.
- Verify isolation and substitution, material policy enforcement, initial generation versus runtime mutation, and cross-engine consistency in later tests. Preserve genuine 1:1 source-pixel voxels.
- No new gameplay, algorithms, stack or production implementation approved. Documentation self-review only; no runtime validation performed. No ChatGPT Work before P10.
