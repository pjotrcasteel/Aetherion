# ADR-0003 — Configurable material placement within World Generation

- Status: Accepted architectural direction (P04.2.2a), 2026-12-08.
- Owner approval: [issue #177](https://github.com/pjotrcasteel/Aetherion/issues/177).
- Related: [ADR-0002](ADR-0002-game-content-and-configuration.md), [terrain research](../../product/TERRAIN-GENERATION-REFERENCES.md).

## Context

A game supplies material definitions and textures but does not know the location of procedural cliffs, overhangs or strata. Aetherion knows generated geometry but must not depend on game-specific material identities. WyrmForge requires natural landforms and coherent geology with genuine pixel-scale destructible voxels.

## Alternatives

- Hardcode grass/dirt/stone placement: breaks platform reuse.
- Game-specific generation implementations for ordinary variation: unnecessarily duplicates generic spatial analysis.
- Generic material placement within World Generation with validated game-defined rules: separates geometric knowledge from content identity.

## Decision

Use the third approach. World Generation includes Material Placement & Distribution as an explicit logical responsibility, not necessarily a separate engine/project. Evaluate game-defined rules against generic volumetric geometric features (surface orientation, slope, depth, exposure), geological strata and environmental fields (elevation, moisture, temperature and erosion-derived information where available). Rules include priorities, distributions and material transitions. Geometry must accommodate cliffs, overhangs and cavities rather than assuming every column has a single upward surface. The game specifies material IDs and conditions, not every generated coordinate. No hardcoded grass/dirt/stone logic.

Conceptual flow: generate shape and geological features, analyze surfaces and environmental fields, assign materials according to configured rules, distribute objects according to definitions, deliver generated terrain through Kernel-mediated contracts. This is a conceptual responsibility flow, not a mandated algorithm or fixed pass sequence. Terrain is the authoritative owner of committed voxel state.

Initial generation and runtime simulation are distinct. Destruction exposes existing materials; it must not automatically reapply initial surface-cover rules (e.g. exposed stone does not instantly become grass). Any configured natural processes such as deposition, erosion or regrowth request explicit state changes through the authoritative owner. Streaming and recovery must preserve existing changes according to the agreed world lifecycle.

## Consequences and validation

- Define rule priority, conflict handling, defaults, depth/orientation/exposure semantics, deterministic variation, transitions and boundary consistency in P04.4/P04.6.
- Validate representative cliffs, overhangs, strata, caves and smooth biome transitions. Proposed witnesses: identical generator with different material catalogs; expected placement on upward, vertical and downward surfaces; excavation revealing underlying assigned materials; chunk boundary continuity; repeated generation with equivalent inputs and seeds; mobile feasibility.
- Preserve earlier WorldPainter/World Machine research direction and 1:1 source-pixel voxels. Exact algorithms, material types, thresholds, implementation and budgets remain open. No new gameplay or second game authorized.
- Remaining World Simulation engine inventory requires explicit approval. Documentation self-review only; no runtime validation performed. No production implementation or ChatGPT Work before P10.
