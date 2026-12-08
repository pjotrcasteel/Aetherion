# ADR-0023 — Layered hybrid procedural world generation

- Status: Accepted architectural direction (P04.6.1), 2026-12-08.
- Owner approval: [issue #217](https://github.com/pjotrcasteel/Aetherion/issues/217).
- Related: [ADR-0002](ADR-0002-game-content-and-configuration.md), [ADR-0003](ADR-0003-configurable-material-placement.md), [ADR-0004](ADR-0004-world-simulation-boundaries.md), [ADR-0013](ADR-0013-performance-first.md), [terrain research](../../product/TERRAIN-GENERATION-REFERENCES.md).

## Context and alternatives

V08.37–42 require hybrid procedural geography, meaningful exploration, recognizable landmarks, gradual archetype influence, coherent geology/ecology, reachability, reproducibility and mobile performance. Unconstrained random terrain risks generic or unplayable worlds; completely fixed maps sacrifice procedural variety. Accept layered hybrid generation using authored intent and procedural realization.

## Decision

| Logical responsibility | Scope |
| --- | --- |
| World Recipe | Seed, geographic intent, game-provided definitions and constraints |
| Macro Geography | Mountains, valleys, rivers and large-scale landforms |
| Environmental Fields | Temperature, moisture and archetype influence |
| Terrain Formation | Relief, weathering/erosion, caves, cliffs and overhangs |
| Material Distribution | Geologically coherent placement using game-provided physical material definitions and rules |
| Ecology | Vegetation, natural objects and habitats |
| Landmarks & Encounters | Authored building blocks, gates, routes and encounter locations |
| Validation | Required reachability, physical consistency and game constraints |
| Voxel Realization | Realization at approved pixel-scale voxel resolution |

These are logical generation responsibilities, not mandatory separate engines or an immutable linear pipeline. Stages may iterate, exchange typed generation artifacts, validate intermediate results and repair or reject invalid candidates. Validate final voxel realization and actual traversal, not merely a coarse layout. World Generation owns its recipe/seed/plan/artifacts; Terrain owns committed voxel state; other owners receive relevant initialization requests via Kernel contracts. Do not silently regenerate runtime damage or override owner state.

Aetherion provides reusable algorithms, field evaluation, material/object placement, constraint validation and voxel realization mechanisms. WyrmForge supplies geographic intent, school/tier influence profiles, material rules and content, landmarks and Hunt-specific constraints. No hardcoded WyrmForge rules in Aetherion. Preserve Fire Tier I first-playable scope, forest-to-volcano transition, required safe gate, Bell Warden before Ashfang, optional Reliquary and required reachability. No new mechanics, higher-tier content or editor tooling approved.

## Consequences and validation

- Next P04.6.2 investigates natural landforms and candidate terrain techniques; WorldPainter and World Machine remain high-priority conceptual references, not adopted dependencies. No proprietary algorithm reconstruction or code/asset reuse assumed.
- Determine reproducible seed/version inputs, global/regional/local generation dependencies, bounded generation/repair, streaming readiness, coherent chunk boundaries and mobile cost in subsequent design and P05.
- Preserve real 1:1 voxel destruction. Heightfields or other compact intermediate representations may be evaluated but cannot replace the authoritative volumetric world. Exact representation, sequence, numerical parameters and algorithms remain open.
- Proposed evidence: automated multi-seed geography/constraint/traversal checks, final voxel consistency, reproducibility, visual review and playtests, measured mobile generation latency and memory. No executed evidence.
- Documentation self-review only. No production implementation or ChatGPT Work before P10.
