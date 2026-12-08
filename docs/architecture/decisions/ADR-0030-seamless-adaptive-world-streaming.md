# ADR-0030 — Seamless adaptive world streaming

- Status: Accepted architectural direction (P04.6.7), 2026-12-08.
- Owner approval: [issue #233](https://github.com/pjotrcasteel/Aetherion/issues/233).
- Related: [ADR-0004](ADR-0004-world-simulation-boundaries.md), [ADR-0013](ADR-0013-performance-first.md), [ADR-0019](ADR-0019-adaptive-performance-controller.md), [ADR-0021](ADR-0021-overload-and-recovery-strategy.md), [ADR-0027](ADR-0027-one-way-hunt-progression-constraints.md), [ADR-0029](ADR-0029-deterministic-world-generation.md).

## Decision

Accept adaptive dependency-aware world streaming, predictive prefetch and independent workload activation. The owner explicitly requires streaming to be imperceptible to the player during normal play. Large worlds should not require all regions and all workloads to remain resident or active simultaneously. Game developers declare requirements through contracts rather than manually orchestrating loading and eviction.

Distinguish logical region/chunk residency from individual workload activation. Active, Resident, Prefetch and Unloaded are illustrative categories, not a mandated state machine or fixed spatial rings. Rendering, physics, intelligence, navigation, audio, structural processing and terrain may have different residency and activation needs. Distance and visibility are useful signals, not sufficient conditions for authoritative simulation. Outstanding interactions, projectiles, entities, support, fluids, navigation and other required dependencies can retain or request resources beyond the visible area. No required gameplay work may be dropped to meet a budget.

Predict upcoming demand using player motion, visibility, eligible routes, transitions, relevant physical activity and available resources. Coordinate bounded prefetch and workload scheduling with the Adaptive Performance Controller. Avoid memory spikes, redundant jobs and eviction/reload thrashing; exact priority, cancellation, hysteresis, capacity and representation are open.

## Seamlessness, readiness and state ownership

Streaming should not cause perceptible pauses, abrupt visible chunk boundaries, missing collision, disappearing relevant entities, audio discontinuities or gameplay changes in normal supported workloads. Prepare required authoritative and presentation data before it is needed. Never treat missing terrain as empty or allow traversal into an unready region. If prediction fails or resource pressure exceeds supported budgets, use the approved safe overload/recovery direction rather than compromising correctness. No claim that imperceptibility is possible under every extreme device condition; validate normal and stress workloads and agree measurable acceptance thresholds. Intentional gate/loading presentation remains permitted, without unnecessary waiting or fabricated progress.

Streaming owns residency/lifecycle; other owners retain authority over their data and operations. Use Kernel-mediated coordination and explicit dependencies/readiness. Unloading does not erase destruction, collected materials, defeated encounters or other committed state. Generation must remain order independent. Restore relevant state before activation; release resources only after required work and dependencies are resolved. No direct engine dependencies or shared mutable state.

Gate-aware preparation can use existing safe card-selection/transition windows where budgets permit. Committed one-way transitions may make earlier areas eligible for retirement, subject to outstanding work and state preservation; no automatic deletion solely because a gate closed. WyrmForge owns gate rules, not the platform. Persistence/recovery details remain P04.8.

## Validation and next step

Proposed evidence: sustained ordinary traversal without noticeable streaming artifacts; rapid movement and direction changes; unpredictable route choice; gate transition readiness and release; cross-region projectiles and terrain interactions; memory pressure and cancellation; restoration of committed changes; bounded residency, generation work and memory. Measure frame-time spikes, readiness misses, latency and resource peaks on relevant mobile devices and obtain playtest evidence. Exact limits, chunk sizes, activation contracts and safe fallback mechanisms remain open.

Next P04.6.8 addresses chunk boundaries and cross-region consistency. Documentation self-review only; no runtime validation or independent review. No selected implementation or production work; no ChatGPT Work before P10.
