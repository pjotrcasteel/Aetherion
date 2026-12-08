# ADR-0028 — Graph-based world generation

- Status: Accepted architectural direction (P04.6.5), 2026-12-08.
- Owner approval: [issue #229](https://github.com/pjotrcasteel/Aetherion/issues/229).
- Related: [ADR-0023](ADR-0023-layered-hybrid-world-generation.md), [ADR-0026](ADR-0026-geological-and-ecological-distribution.md), [ADR-0027](ADR-0027-one-way-hunt-progression-constraints.md), [product vision](../../product/PRODUCT-VISION.md).

## Decision

Separate logical progression from physical terrain generation using configurable graph-based architecture. A logical node may express a region, landmark, transition or encounter intent; edges express required or permitted connections and prerequisites. These are conceptual semantics, not fixed node classes or a mandated graph library. The game specifies topology intent, progression constraints, authored landmark templates and contextual placement conditions. Aetherion supplies generic spatial realization, procedural connectivity and validation mechanisms. WyrmForge Hunt System owns authoritative progression, gate state and route eligibility; Encounter owns encounter state. World Generation owns generation plans and artifacts; Terrain owns committed voxel state; Streaming owns region residency/lifecycle under its approved boundaries. Coordinate through Kernel contracts.

Use authored building blocks with procedural placement, terrain integration and optional variation, retaining their recognizable identity. Support game-defined footprint, foundation, clearance, suitability and connection requirements. Avoid assuming fixed map geometry, linear corridors, fixed tier-to-node mappings or a player-visible graph. No numerical count or range is a product target; actual supported complexity depends on measured resource limits.

## Validation and transition constraints

Validate logical progression and actual realized voxel traversal. Every reachable main progression choice must retain a valid continuation through mandatory prerequisites to the final objective. Local exploration may include cycles, but committed one-way gate transitions must not permit returning to earlier areas. Optional encounters remain optional. Terrain destruction must not bypass mandatory progression or permanently block required completion. Validate physical placement, support, connectivity and relevant traversal capabilities. Invalid generation candidates require bounded repair or rejection rather than unbounded regeneration or silently relaxing requirements. Exact algorithms, fallback behavior, graph representation and runtime safeguards remain open.

Preserve immediate gate banking, existing card selection and reward integrity, no duplicate payouts or rewinds, and one safe gate before Bell Warden and Ashfang in Fire Tier I. No new Tier V content, fixed topology scale or UI approved. Region retirement after committed transitions may release resources only when required dependencies, state preservation and outstanding work permit. No game-specific rules in Aetherion.

## Consequences and validation

- Next P04.6.6 addresses deterministic generation and reproducibility, followed by streaming. P04.8 addresses durable transition/reward recovery.
- Proposed evidence: multi-seed graph reachability and prerequisite checks; actual voxel traversal of each required route; landmark fit and identity; no destructive progression bypass; one-way transitions and interruption recovery; bounded generation/repair; coherent varied layouts and measured mobile cost. Test multiple topology sizes without treating examples as fixed product requirements.
- No exact schema, graph algorithm, pathfinding algorithm, resource limit, runtime implementation or technical evidence selected. Documentation self-review only; no independent review or runtime testing. No production implementation or ChatGPT Work before P10.
