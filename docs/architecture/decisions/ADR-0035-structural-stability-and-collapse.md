# ADR-0035 — Structural stability and collapse

- Status: Accepted architectural direction (P04.7.3), 2026-12-08.
- Owner approval: [issue #243](https://github.com/pjotrcasteel/Aetherion/issues/243).
- Related: [ADR-0004](ADR-0004-world-simulation-boundaries.md), [ADR-0013](ADR-0013-performance-first.md), [ADR-0019](ADR-0019-adaptive-performance-controller.md), [ADR-0031](ADR-0031-cross-chunk-consistency.md), [ADR-0033](ADR-0033-unified-world-interactions.md), [ADR-0034](ADR-0034-terrain-destruction-and-localized-mutations.md).

## Decision

Provide physically believable, configurable stability and collapse rather than engineering-grade continuous structural simulation. Structural behavior depends on relevant material and structure properties, potentially including mass, strength, connectivity, support, anchoring and elasticity. Material owns physical material properties; Structural evaluates stability and support; Physics owns motion and collision; Terrain owns committed voxel state. Coordinate through World Kernel contracts without direct engine dependencies or duplicated authoritative ownership. Wood, rock, soil and crystal responses are illustrative, not additional first-playable requirements or mandated material models.

Prefer event-driven, dependency-aware structural processing. Stable structures should not require unnecessary continuous reevaluation. Relevant changes such as damage, forces or loss of support invalidate affected structural dependencies; reevaluate locally and expand where consequences require it, including across chunk boundaries. Structures may become unstable and produce physical consequences, or return to an inactive stable state. Preserve explicit anchoring and recognizable indestructible or intentionally fixed boundaries. Do not silently leave unsupported gameplay-relevant structures floating because a processing budget was exceeded.

## Candidate techniques and constraints

Investigate connectivity/support analysis for voxel terrain, grouped fragments, simplified rigid bodies for meaningful detached objects, sleeping settled bodies and scalable cosmetic debris. These are candidates rather than selected algorithms or physics libraries. Preserve genuine 1:1 source-pixel voxel semantics, collision consistency, meaningful physical outcomes, mandatory progression and world-boundary rules. Adaptive performance controls may reduce cosmetic work, not silently change authoritative stability outcomes. Exact dependency tracking, activation, collapse ordering, state transitions, overload handling and numerical budgets remain open.

## Validation

Compare localized structural updates with appropriate reference results; test support removal, chains of dependent supports, cross-chunk changes, intentionally anchored structures, material-dependent responses, repeated disturbance and wake-up of settled bodies. Verify no loss or duplication of authoritative state when fragments detach and no invalid progression or collision. Measure localized and worst-case collapse workloads, memory, frame times and sustained thermal performance on representative mobile devices. No additional content scope or production implementation approved. Documentation self-review only; no runtime validation or independent review. No ChatGPT Work before P10.
