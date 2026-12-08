# ADR-0025 — Environmental fields and biome transitions

- Status: Accepted architectural direction (P04.6.3), 2026-12-08.
- Owner approval: [issue #221](https://github.com/pjotrcasteel/Aetherion/issues/221).
- Related: [ADR-0002](ADR-0002-game-content-and-configuration.md), [ADR-0003](ADR-0003-configurable-material-placement.md), [ADR-0004](ADR-0004-world-simulation-boundaries.md), [ADR-0012](ADR-0012-state-lifetimes-and-consistency.md), [ADR-0013](ADR-0013-performance-first.md), [ADR-0023](ADR-0023-layered-hybrid-world-generation.md), [ADR-0024](ADR-0024-multiscale-landform-generation.md), [terrain research](../../product/TERRAIN-GENERATION-REFERENCES.md).

## Context and decision

Accept generic spatial environmental fields, extensible game-defined custom influence fields and continuous biome transitions. Prefer coherent gradual changes in environmental suitability over arbitrary hard biome partitions; meaningful local boundaries (e.g. exposed cliffs or water edges) remain valid. Fields are spatially evaluated inputs, not a requirement to attach every value to every voxel or continuously simulate them.

Illustrative fields: temperature, moisture, elevation, exposure, drainage, fertility, geological composition and custom influence. This is not a fixed schema. Aetherion supplies generic field evaluation mechanisms and configurable mappings; WyrmForge defines archetype and tier-specific influence profiles, applicable material, ecology and presentation rules. No hardcoded Fire, Frost or other schools in Aetherion. One influence can affect multiple outcomes, including geography, materials, vegetation, habitats, lighting and audio, through explicit owner contracts. Preserve approved forest-to-volcano Fire Tier I progression and later extensibility without expanding first-playable scope. Prior illustrative curves, percentages and transition labels are not selected formulas, balance or fixed zones.

## Ownership and performance

World Generation owns initial generation fields/artifacts. Runtime Environment and other relevant owners retain their respective authoritative state under ADR-0004 and ADR-0012; initial fields do not silently overwrite runtime changes. Presentation consumes appropriate read-only data and cannot mutate simulation. Field dependencies and evaluation validity must be explicit; no shared mutable state.

Use consistent world-coordinate inputs and compatible region/chunk evaluation to avoid unintended discontinuities. Precomputation, compact representation, caching, interpolation and local evaluation are candidates subject to measurement, bounded memory and correctness. Distinguish immutable initial data from live environmental state; invalidate or update derived data when its inputs change. Do not recalculate every field per voxel per tick without evidence. Preserve actual pixel-scale volumetric terrain and final traversal validation.

## Consequences and validation

- Next P04.6.4 addresses ecological and material placement. Further work defines constraint validation, reproducibility, streaming and concrete field contracts.
- Proposed evidence: repeatable fields for identical generation inputs, continuous transitions across chunk boundaries, coherent correlated placement, distinct profiles with shared mechanisms, runtime ownership preservation and measured latency/memory. Validate visual coherence and required progression across seeds; no executed runtime evidence.
- Exact field types, units, mapping functions, algorithms, cache strategy, profile parameters and budgets remain open. No new gameplay, selected dependency, production implementation or ChatGPT Work before P10. Documentation self-review only.
