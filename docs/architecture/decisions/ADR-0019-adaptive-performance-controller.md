# ADR-0019 — Adaptive Performance Controller

- Status: Accepted architectural direction (P04.5.2), 2026-12-08.
- Owner approval: [issue #209](https://github.com/pjotrcasteel/Aetherion/issues/209).
- Related: [ADR-0013](ADR-0013-performance-first.md), [ADR-0018](ADR-0018-simulation-clock-and-adaptive-workloads.md), [ADR-0006](ADR-0006-presentation-boundaries.md), [ADR-0014](ADR-0014-world-kernel-responsibilities.md).

## Context and decision

Accept a central Adaptive Performance Controller capable of individually adjusting supported workloads rather than relying solely on a global graphics preset. The controller observes available telemetry, analyzes pressure, requests adjustments through Kernel coordination and verifies the response. Owners declare supported controls and safe ranges, and retain responsibility for applying them. The controller owns performance-control coordination state, not domain state. This is a logical responsibility; no additional engine, physical project or specific control algorithm is mandated.

Four accepted principles:

- Selective scaling: prioritize workloads contributing to the measured bottleneck rather than indiscriminate reductions.
- Predictive scaling: anticipate sustained pressure where telemetry and evidence support it; do not assume unavailable sensors or guaranteed forecasts.
- Gradual recovery: restore quality or optional capacity as headroom returns.
- Hysteresis: avoid rapid oscillation between settings.

Observe frame timing, workload timings, CPU/GPU/memory pressure and supported platform thermal signals where available. Missing or unreliable signals require an explicit fallback. Timing proxies are not direct temperature readings. Platform support, especially browsers, requires P05 validation.

Candidate controls include render cadence, lighting/reflections, particles, optional visual remains, prefetch, background concurrency and optional simulation work where contracts allow. Required physics/combat, gameplay-relevant bodies, authoritative timing and actual voxel scale must not be silently degraded. Optional AI work is only adjustable within approved gameplay semantics. No illustrative percentage, pressure tier or workload ordering is a selected numerical budget or device target. A critical overload case that remains after safe scaling requires an explicit policy; never silently skip mandatory authoritative work.

## Consequences and validation

- Define dependency-aware scheduling and execution ordering next (P04.5.3), then overload/catch-up and lifecycle semantics. Resolve numerical budgets and control parameters using P04.9/P05 evidence.
- Validate individual adjustment, bottleneck attribution, stable recovery, bounded resource usage, fallback when telemetry is absent, equivalent required gameplay under presentation scaling, and sustained frame-time/thermal behavior on actual supported devices. Synthetic pressure tests and real device evidence are distinct.
- No technology selection, controller algorithm, numeric budget, new gameplay or production implementation approved. Documentation self-review only; no runtime validation performed. No ChatGPT Work before P10.
