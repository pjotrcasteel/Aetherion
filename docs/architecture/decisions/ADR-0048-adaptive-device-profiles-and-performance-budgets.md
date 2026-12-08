# ADR-0048 — Adaptive device profiles and performance budgets

- Status: Accepted architectural direction (P04.9.2), 2026-12-08.
- Owner approval: [issue #271](https://github.com/pjotrcasteel/Aetherion/issues/271).
- Related: [ADR-0013](ADR-0013-performance-first.md), [ADR-0019](ADR-0019-adaptive-performance-controller.md), [ADR-0020](ADR-0020-dependency-aware-workload-scheduling.md), [ADR-0021](ADR-0021-overload-and-recovery-strategy.md), [ADR-0047](ADR-0047-performance-observatory-and-validation-workloads.md).

## Context and alternatives

A fixed flagship-only quality configuration unnecessarily restricts mobile accessibility. A static device-model list alone cannot represent sustained thermal or resource pressure. A single global quality switch cannot isolate bottlenecks. Prefer capability-driven profiles combined with the existing selective adaptive workload controller.

## Decision

Investigate deriving usable device capabilities from available platform information, measured workloads and runtime telemetry. Limited, balanced and high-capacity profiles are illustrative, not fixed tiers or a mandatory device taxonomy. Runtime pressure may differ from nominal capability; adapt independently within owner-declared safe workload ranges. Preserve protected authoritative simulation, fixed simulation-time semantics, required collision/combat, meaningful creature behavior, genuine 1:1 pixel-scale voxel state, progression and reward integrity. Keep the approved overload/recovery policy when safe scaling is insufficient. No universal guarantee of imperceptible recovery under arbitrary overload.

Aim provisionally for sustained 60 FPS presentation where feasible (approximately 16.67 ms between frames), with stable 30 FPS fallback (approximately 33.33 ms) on less capable supported devices. These are aspirational validation candidates, not achieved measurements, release guarantees, minimum device specifications or fixed simulation frequencies. Choose achievable pacing compatible with the supported display/runtime. Favor stable frame pacing, responsiveness and sustained play over high short-duration average FPS. Do not equate elapsed frame intervals with additive CPU/GPU workload budgets.

## Measurement and consequences

Use the Performance Observatory and reproducible scenarios to measure frame-time distribution and spikes, input responsiveness, sustained memory and allocations, CPU/GPU costs, streaming, supported thermal/power signals and adaptation transitions across full and repeated Hunts. Record actual physical devices and runtime conditions; missing telemetry is not zero pressure or direct temperature evidence. Verify equivalent required gameplay outcomes across profiles. Assess instrumentation overhead, stable adaptation/recovery and naturalness of optional workload scaling. Select minimum supported devices, frame-rate commitments, memory limits, per-workload budgets, thermal/power criteria, control ranges and regression gates based on P05 evidence and later approval. Exact profiling method, device list, algorithms and budgets remain open. No gameplay expansion, final stack selection or production implementation.

## Validation evidence

Documentation self-review only; no runtime validation, physical-device measurements or independent review performed. P05 remains subject to explicit P04 exit approval. No ChatGPT Work or production implementation before P10.
