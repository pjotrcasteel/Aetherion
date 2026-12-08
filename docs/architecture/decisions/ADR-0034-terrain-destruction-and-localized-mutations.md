# ADR-0034 — Terrain destruction and localized mutations

- Status: Accepted architectural direction (P04.7.2), 2026-12-08.
- Owner approval: [issue #241](https://github.com/pjotrcasteel/Aetherion/issues/241).
- Related: [ADR-0004](ADR-0004-world-simulation-boundaries.md), [ADR-0013](ADR-0013-performance-first.md), [ADR-0019](ADR-0019-adaptive-performance-controller.md), [ADR-0031](ADR-0031-cross-chunk-consistency.md), [ADR-0033](ADR-0033-unified-world-interactions.md).

## Decision

Preserve genuine 1:1 source-artwork-pixel-scale voxel terrain and individual voxel state semantics without requiring independent storage objects, rigid bodies or continuous simulation for every voxel. Localize mutation work to affected terrain and dependent regions where possible; expand the affected scope when structural, physical or other relevant consequences extend beyond the initial impact. Avoid unnecessary whole-chunk or whole-world rebuilds. Terrain owns committed voxel state; other engines retain their authoritative responsibilities, coordinate through Kernel contracts and consume appropriate changes. Do not equate render mesh completion with authoritative mutation or collision readiness.

Separate authoritative terrain changes, gameplay-relevant physical fragments and cosmetic particles/fragments. Removed voxels do not automatically become individual physics bodies. Cosmetic detail may scale independently with device pressure; required collision, physical consequences, gameplay outcomes, and actual voxel scale may not silently change. Preserve cross-chunk consistency, mandatory progression, traversal and safe readiness. Do not introduce obsolete collision or invisible barriers through deferred rebuilds. Exact ordering and failure/recovery semantics remain open.

## Optimization candidates and validation

Evaluate sparse storage, compressed uniform regions, greedy meshing, dirty regions, batched mutations, pooling, parallel computation and suitable GPU acceleration. These are candidates, not mandated technologies, and must preserve authoritative voxel semantics and the accepted platform boundaries. Validate localized updates against full reference results, repeated and overlapping impacts, cross-chunk impacts, relevant collision/navigation consistency, large destructive attacks and equivalence of required outcomes under cosmetic scaling. Measure frame times, memory, allocation pressure, update latency and sustained thermal performance on supported devices. Exact representation, synchronization, batching policies, algorithms and quantitative budgets remain open.

Documentation self-review only; no runtime validation or independent review. No new gameplay scope, production implementation or ChatGPT Work before P10.
