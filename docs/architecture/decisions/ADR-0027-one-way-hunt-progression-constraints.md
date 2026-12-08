# ADR-0027 — One-way Hunt progression constraints

- Status: Accepted owner constraint (P04.6.5a), 2026-12-08. Subsequent architectural direction accepted in [ADR-0028](ADR-0028-graph-based-world-generation.md); exact implementation remains open.
- Owner approval: [issue #225](https://github.com/pjotrcasteel/Aetherion/issues/225).
- Related: [ADR-0023](ADR-0023-layered-hybrid-world-generation.md), [ADR-0026](ADR-0026-geological-and-ecological-distribution.md), [product vision](../../product/PRODUCT-VISION.md).

## Decision

WyrmForge permits local exploration and backtracking within an area but requires forward progression on every main route toward the next gate or mandatory encounter. Crossing a gate commits the transition, depowers it for the remainder of the Hunt and disallows return to prior areas. Required miniboss defeat precedes Wyrm access; alternative physical routes or terrain destruction must not bypass required progression or create permanent softlocks. Optional discovery is not mandatory for progression. No changes to existing gate reward and banking rules, first-playable encounter roster or one-gate Fire Tier I scope.

Owner clarified ([issue #227](https://github.com/pjotrcasteel/Aetherion/issues/227)) that the point is variable, scalable Hunt topology: a web of meaningful choices, risk/reward and safe points. All previously mentioned node counts are examples only, not targets, ranges, ceilings, tier-to-count mappings or acceptance criteria. The game specifies topology intent and constraints; the platform must not hardcode a tier or node count. Actual supported scale remains subject to measured resource budgets. No fixed count of visited encounters, gates or duration, and no Tier V implementation commitment. Preserve extensibility without building unused higher-tier systems first.

## Architectural constraints and proposed design

WyrmForge owns Hunt progression rules, gate state and encounter prerequisites under existing ownership boundaries. Aetherion supplies generic mechanisms for spatial realization, connectivity constraints, validation and region lifecycle via Kernel contracts. A graph of logical progression separated from physical traversability was subsequently accepted in ADR-0028, with authored landmarks, procedural connectivity and bounded validation/repair direction. Local spatial connectivity may include cycles while irreversible progression transitions move forward. No mandatory concrete graph type, UI, node taxonomy or generation algorithm selected.

A retired region may be eligible for unloading when no required dependencies or outstanding authoritative work remain; gate crossing alone does not guarantee every resource can be released. Preserve committed state, rewards and recovery semantics; exact region retention, persistence, transition atomicity and gate recovery remain open. No game-specific rules in the platform.

## Proposed validation

Verify every reachable main progression choice has a valid forward continuation through required encounters, no unreachable mandatory landmarks or destructive bypass, no return across committed one-way transitions, local exploration where allowed, no duplicate banking/card rewards, and correct recovery on interruption. Validate both logical topology and actual voxel traversal. Future-tier illustrative topology is not an implemented acceptance fixture. Exact algorithms, bounded repair strategy, performance and mobile evidence remain open.

See ADR-0028 for the accepted topology/landmark/validation direction and remaining implementation questions. Documentation self-review only; no runtime validation or independent review. No production implementation or ChatGPT Work before P10.
