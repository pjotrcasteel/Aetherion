# ADR-0024 — Multi-scale landform generation

- Status: Accepted architectural direction (P04.6.2), 2026-12-08.
- Owner approval: [issue #219](https://github.com/pjotrcasteel/Aetherion/issues/219).
- Related: [ADR-0002](ADR-0002-game-content-and-configuration.md), [ADR-0003](ADR-0003-configurable-material-placement.md), [ADR-0013](ADR-0013-performance-first.md), [ADR-0023](ADR-0023-layered-hybrid-world-generation.md), [terrain research](../../product/TERRAIN-GENERATION-REFERENCES.md).

## Context and decision

Accept multi-scale generation to create geographically coherent landscapes with natural variation rather than independent uniform noise or entirely fixed maps. Macro scale establishes large landforms and drainage context; meso scale adds ridges, ravines, terraces, cliffs and variation; micro scale adds small features and individual voxel detail. These are logical scales, not fixed resolutions, storage levels or required sequential passes.

Use composable reusable terrain operations configured through game-provided recipes. Illustrative operators: Raise, Carve, Ridge, Terrace, Distort, Erode, Smooth, Mask and Blend. The specific operator catalog, execution order, composition semantics, parameters, determinism and extension interface remain open. Aetherion supplies mechanisms; WyrmForge owns landform intent, material/content definitions and Hunt constraints. No game-specific rules in the platform.

## Performance and representation

Evaluate compact coarse fields for geographic planning, selective approximate erosion and local volumetric realization rather than simulating geological processes per voxel or continuously during play. Heightfields alone cannot describe arbitrary caves or overhangs; they may be intermediate inputs only. Preserve actual destructible 1:1 pixel-scale voxel occupancy and validate final realized terrain and actor traversal. Coarse generation or visual simplification does not authorize coarsening authoritative voxels. Preserve required landmarks, route reachability and procedural variety across seeds. Terrain owns committed voxel state; generation artifacts are not shared mutable world authority.

WorldPainter brushes/layers and World Machine procedural operators/erosion/masks are conceptual references documented in the terrain research note. No source code or assets adopted, no external dependency, no final algorithm or editor tooling selected.

## Consequences and validation

- Next P04.6.3 defines environmental fields and continuous biome transitions; subsequent work addresses material/ecological placement, constraints, deterministic generation and streaming.
- Compare a simple multi-scale noise baseline with shaped/masked generation and bounded erosion candidates during authorized P05 experiments. Evaluate coherent geography, actual volumetric features, route reachability, seed reproducibility, chunk-boundary continuity, generation latency and memory on relevant platforms. Visual assessment and playtesting complement automated checks.
- Exact algorithms, operator contracts, scale resolutions, budgets and technical validation remain open. No benchmark or runtime test executed; documentation self-review only. No new gameplay, production implementation or ChatGPT Work before P10.
