# ADR-0037 — Material interactions and environmental processes

- Status: Accepted architectural direction (P04.7.5), 2026-12-08.
- Owner approval: [issue #247](https://github.com/pjotrcasteel/Aetherion/issues/247).
- Related: [ADR-0004](ADR-0004-world-simulation-boundaries.md), [ADR-0013](ADR-0013-performance-first.md), [ADR-0019](ADR-0019-adaptive-performance-controller.md), [ADR-0031](ADR-0031-cross-chunk-consistency.md), [ADR-0033](ADR-0033-unified-world-interactions.md), [ADR-0034](ADR-0034-terrain-destruction-and-localized-mutations.md), [ADR-0035](ADR-0035-structural-stability-and-collapse.md), [ADR-0036](ADR-0036-physical-bodies-impacts-and-settling.md).

## Decision

Define configurable physical material properties and reusable environmental processes that operate on relevant properties and authoritative environmental state rather than hardcoding every spell/material pairing. Aetherion supplies mechanisms; WyrmForge defines material content, enabled processes, fictional properties and gameplay rules. Material interprets material definitions; Environment owns environmental process state; Terrain, Structural, Physics and Fluid retain their respective authoritative responsibilities. Coordinate via World Kernel contracts without direct engine dependencies or shared mutable authority. Game systems own spell intent, eligibility, combat and attribution. Equivalent interactions should use the same applicable mechanisms irrespective of source.

Illustrative properties and reactions include combustibility, thermal behavior, electrical conduction, moisture, freezing/melting, heat-induced structural weakening, cooling and extinguishing. For example, an eligible heat source can ignite a tree, propagate heat to nearby eligible material, weaken support and cause collapse; a detached burning object can continue its applicable environmental process. Such outcomes arise through authoritative changes and coordination, not source-specific duplicated logic. Illustrations are not mandatory processes, material definitions or additional first-playable content. Exact process semantics, property models, and cross-engine ordering remain open.

## Performance and correctness

Prefer sparse and localized environmental state and event-driven activation. Investigate shared baseline values, individual overrides where required, propagation fronts, independent workload scheduling and inactivity when processes stabilize. Preserve meaningful local variation and true 1:1 source-pixel voxel semantics; efficient representation is not permission to erase authoritative detail. Expand affected regions when dependencies require it, including across chunk boundaries, and preserve relevant state during streaming, detachment, representation changes and reactivation.

Configure meaningful propagation limits as part of explicit process/game rules; distinguish them from computational budgets and safe overload policies. Do not silently drop mandatory propagation or alter gameplay outcomes under resource pressure. Optional presentation may scale independently. Optimization should be imperceptible during normal supported play. Exact activation, propagation algorithms, granularity, scheduling, resource budgets and overload mechanisms remain open.

## Validation

Test equivalent interactions from multiple sources, eligible and ineligible materials, chain reactions and structural consequences, detached objects, cross-chunk propagation, stable inactivity and subsequent wake-up, persistence of environmental state, and bounded workloads without duplicate or lost authoritative consequences. Verify equivalent gameplay outcomes under cosmetic scaling and representative mobile frame-time, memory and thermal performance. No runtime validation or independent review performed. Documentation self-review only; no new gameplay scope, production implementation or ChatGPT Work before P10.
