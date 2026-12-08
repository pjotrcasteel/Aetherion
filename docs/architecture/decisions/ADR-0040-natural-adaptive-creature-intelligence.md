# ADR-0040 — Natural adaptive creature intelligence

- Status: Accepted architectural direction in principle (P04.7.8), subject to naturalness and performance validation, 2026-12-08.
- Owner requirement: "It needs to feel natural without costing too much performance." [issue #253](https://github.com/pjotrcasteel/Aetherion/issues/253).
- Related: [ADR-0005](ADR-0005-intelligence-interaction-boundaries.md), [ADR-0013](ADR-0013-performance-first.md), [ADR-0018](ADR-0018-simulation-clock-and-adaptive-workloads.md), [ADR-0019](ADR-0019-adaptive-performance-controller.md), [ADR-0020](ADR-0020-dependency-aware-workload-scheduling.md), [ADR-0039](ADR-0039-dynamic-traversal-and-navigation.md).

## Direction

Use the simplest reusable behavior mechanisms that achieve believable species-specific behavior at low simulation cost. Perception supplies observations; Intelligence owns behavior decisions and memory; Navigation plans routes; Interaction validates applicable actions; Physics executes physical movement. Game systems own creature definitions, behavior profiles, combat and encounter rules. Coordinate through World Kernel contracts without direct engine dependencies or unrestricted omniscient observation. Wildlife, predators, undead, territorial and pack behavior are examples of configurable profiles, not new first-playable creature requirements. No mandatory machine learning or sophisticated cognitive simulation.

Investigate event-triggered reactions to relevant observations, retained intentions between decisions, staggered routine updates and reusable behavior primitives. Candidate finite-state or utility-based mechanisms and other simple models must be compared by observable outcomes and cost rather than architectural sophistication. Presentation may convey natural motion and variation without requiring more authoritative decisions. Exact behavior representation, sensory queries, memory limits and models remain open.

## Adaptive simulation

Distinguish detailed, reduced and dormant/abstract workloads as conceptual levels, not fixed distance rings or a prescribed state machine. Relevance, visibility, threats, encounter state, environmental hazards and dependencies determine required work; distance alone is insufficient. Anticipate activation before detailed behavior becomes observable or gameplay-relevant. Preserve authoritative identity, position, state, required consequences and creature capabilities across transitions. Do not silently teleport, reset, ignore hazards or skip required combat or ongoing encounter actions. Optimize routine sensory queries, decision cadence and optional replanning within explicit behavior semantics. Adaptive controls are independent where safe, with existing overload and recovery policies. No mandatory exact level count, radius, cadence or numerical budget.

## Validation

Evaluate naturalness and performance together on representative mobile devices. Compare low-cost behavior against representative detailed behavior and assess visible transitions, species distinctions, believable reactions, lost sight, disturbance, terrain change, approaching hazards and boss attacks outside immediate view. Measure AI CPU time, frame-time distribution, allocations, memory, wake latency and sustained thermal behavior across representative creature populations. Select the simplest approach satisfying both perceived naturalness and gameplay correctness within measured budgets. Exact acceptance thresholds and evaluation procedure remain open for P04.9/P05. Documentation self-review only; no runtime validation, independent review or production implementation. No ChatGPT Work before P10.
