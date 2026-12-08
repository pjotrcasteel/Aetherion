# ADR-0032 — World generation validation and automatic repair

- Status: Accepted architectural direction (P04.6.9), 2026-12-08.
- Owner approval: [issue #237](https://github.com/pjotrcasteel/Aetherion/issues/237).
- Related: [ADR-0023](ADR-0023-layered-hybrid-world-generation.md), [ADR-0027](ADR-0027-one-way-hunt-progression-constraints.md), [ADR-0028](ADR-0028-graph-based-world-generation.md), [ADR-0029](ADR-0029-deterministic-world-generation.md), [ADR-0030](ADR-0030-seamless-adaptive-world-streaming.md), [ADR-0031](ADR-0031-cross-chunk-consistency.md).

## Decision

Automatically validate generated world candidates before the relevant gameplay activation. Aetherion supplies generic validation, repair and reporting mechanisms; WyrmForge supplies game-specific constraints and content definitions. Validate logical topology and realized voxel geometry: connectivity through required prerequisites, traversability with supported movement, mandatory progression and boundary integrity including destructive bypass risks, entity and material placement, geographic and cross-chunk coherence, supported workload budgets, and reproducibility from versioned inputs. Preserve safe gates, the existing Fire Tier I scope and optional encounters. No world-size or topology-count target is introduced.

Prefer deterministic local repair over unnecessary whole-world regeneration. Revalidate repaired areas and affected dependencies; a local repair must not invalidate previously satisfied mandatory constraints elsewhere. Bound attempts and resource consumption. If no valid candidate can be produced, use bounded deterministic regeneration or a safe validated fallback, or report a controlled failure without activating invalid gameplay. Never silently relax mandatory constraints or loop indefinitely. Exact validation scope, repair ordering, fallback policy, budgets and algorithms remain open. No guarantee that arbitrary inputs can be repaired.

## Streaming, diagnostics and ownership

Validation may be hierarchical: check global progression constraints and local physical realization as appropriate before affected regions become playable. Preserve approved seamless streaming and dependency readiness; do not activate unvalidated required terrain. Do not equate generation repair with rewriting already committed runtime destruction or world state. World Generation owns candidate generation artifacts, Terrain owns committed voxel state, Streaming owns readiness and residency; coordinate through Kernel contracts. No direct engine coupling or shared mutable authority.

Retain reproducible evidence for failures and repairs, including versioned inputs/seed, failed constraint and affected scope, repair/fallback outcome and relevant work metrics. Exact evidence format, retention and tooling remain open. Validate multi-seed suites, deliberately invalid candidates, cross-region repair, deterministic outputs, bounded failure paths, progression integrity and measured target-device cost. Documentation self-review only; no runtime validation or independent review. No production implementation or ChatGPT Work before P10.
