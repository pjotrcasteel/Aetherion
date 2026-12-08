# ADR-0039 — Dynamic traversal and navigation

- Status: Accepted architectural direction (P04.7.7), 2026-12-08.
- Owner approval: [issue #251](https://github.com/pjotrcasteel/Aetherion/issues/251).
- Related: [ADR-0005](ADR-0005-intelligence-interaction-boundaries.md), [ADR-0013](ADR-0013-performance-first.md), [ADR-0019](ADR-0019-adaptive-performance-controller.md), [ADR-0027](ADR-0027-one-way-hunt-progression-constraints.md), [ADR-0031](ADR-0031-cross-chunk-consistency.md), [ADR-0034](ADR-0034-terrain-destruction-and-localized-mutations.md), [ADR-0036](ADR-0036-physical-bodies-impacts-and-settling.md), [ADR-0038](ADR-0038-hybrid-fluid-simulation.md).

## Decision

Preserve simple player movement input with automatic selection of eligible traversal actions based on actual geometry, contact conditions and actor capabilities. Illustrative actions include stepping, vaulting, climbing, controlled descent, falling and stopping at impassable surfaces. Distinguish intentional supported descent from uncontrolled loss of support; automatic traversal must not eliminate legitimate falls or fall damage. Preserve readable movement, meaningful physical constraints, one-way gate and required encounter progression. Exact transition rules, reach, thresholds, control behavior and damage models remain open.

Configure locomotion capability profiles rather than hardcoding species behavior in Aetherion. Walking, limited or advanced climbing, flight and fluid-based movement illustrate possible capabilities, not mandatory first-playable features. Navigation owns derived reachability and route planning; Physics owns authoritative movement and collision; Terrain and other world owners provide relevant committed state; Intelligence chooses creature intentions. WyrmForge supplies actor capability definitions and game rules. Use Kernel-mediated contracts and preserve singular state ownership.

## Dynamic navigation and performance

Invalidate and reevaluate only affected navigation data and dependent routes where possible when terrain, physical obstacles or fluid state changes. Expand the affected region when dependencies require it, including cross-chunk effects. Investigate hierarchical pathfinding, cached routes, shared navigation representations, spatial indexing and batched invalidation; no specific algorithm or representation selected. Stale routes must not authorize movement through missing support, obstacles or unavailable regions. Coordinate safe readiness with authoritative collision and existing streaming policies. Avoid full-world rebuilds for local changes.

Prioritize navigation work based on gameplay relevance, urgency and dependencies; distant peaceful creatures may need less frequent planning than active pursuit. Preserve meaningful behavior and actor capabilities, no silent removal of mandatory work, and imperceptible optimization during normal supported play. Exact scheduling, cache validity, fallback, replanning limits and device budgets remain open.

## Validation

Test damaged terrain traversal, deep craters, controlled descent and involuntary falls, distinct capability profiles, moving or settled obstacles, localized and cross-region invalidation, route reuse and stale route rejection, progression constraints, unavailable destinations and representative concurrent creature navigation. Measure update latency, frame times, memory and thermal behavior on supported devices. No new gameplay scope or production implementation approved. Documentation self-review only; no runtime validation or independent review. No ChatGPT Work before P10.
