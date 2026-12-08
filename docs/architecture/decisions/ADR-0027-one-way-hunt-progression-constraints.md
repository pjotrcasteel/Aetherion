# ADR-0027 — One-way Hunt progression constraints

- Status: Accepted owner constraint (P04.6.5a), 2026-12-08. Concrete graph, landmark and validation architecture pending.
- Owner approval: [issue #225](https://github.com/pjotrcasteel/Aetherion/issues/225).
- Related: [ADR-0023](ADR-0023-layered-hybrid-world-generation.md), [ADR-0026](ADR-0026-geological-and-ecological-distribution.md), [product vision](../../product/PRODUCT-VISION.md).

## Decision

WyrmForge permits local exploration and backtracking within an area but requires forward progression on every main route toward the next gate or mandatory encounter. Crossing a gate commits the transition, depowers it for the remainder of the Hunt and disallows return to prior areas. Required miniboss defeat precedes Wyrm access; alternative physical routes or terrain destruction must not bypass required progression or create permanent softlocks. Optional discovery is not mandatory for progression. No changes to existing gate reward and banking rules, first-playable encounter roster or one-gate Fire Tier I scope.

Owner suggested that Tier V Hunts could have 15–25 nodes in a web of choices, risk/reward and safe points. This is illustrative future scale, not a fixed number of nodes, visited encounters, gates, duration or approved Tier V implementation. Preserve extensibility without building unused higher-tier systems first.

## Architectural constraints and proposed design

WyrmForge owns Hunt progression rules, gate state and encounter prerequisites under existing ownership boundaries. Aetherion supplies generic mechanisms for spatial realization, connectivity constraints, validation and region lifecycle via Kernel contracts. A graph of logical progression separated from physical traversability is a candidate: local spatial connectivity may include cycles, while irreversible progression transitions move forward. No mandatory graph type, UI, node taxonomy or graph generator approved yet. Authored landmarks, procedural connections and bounded repair/rejection await explicit P04.6.5 approval.

A retired region may be eligible for unloading when no required dependencies or outstanding authoritative work remain; gate crossing alone does not guarantee every resource can be released. Preserve committed state, rewards and recovery semantics; exact region retention, persistence, transition atomicity and gate recovery remain open. No game-specific rules in the platform.

## Proposed validation

Verify every reachable main progression choice has a valid forward continuation through required encounters, no unreachable mandatory landmarks or destructive bypass, no return across committed one-way transitions, local exploration where allowed, no duplicate banking/card rewards, and correct recovery on interruption. Validate both logical topology and actual voxel traversal. Future-tier illustrative topology is not an implemented acceptance fixture. Exact algorithms, bounded repair strategy, performance and mobile evidence remain open.

Next: finish P04.6.5 topology/landmark/validation architecture. Documentation self-review only; no runtime validation or independent review. No production implementation or ChatGPT Work before P10.
