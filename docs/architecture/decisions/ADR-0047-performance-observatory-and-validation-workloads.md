# ADR-0047 — Performance Observatory and validation workloads

- Status: Accepted architectural direction (P04.9.1), 2026-12-08.
- Owner approval: [issue #269](https://github.com/pjotrcasteel/Aetherion/issues/269).
- Related: [ADR-0008](ADR-0008-supporting-infrastructure.md), [ADR-0013](ADR-0013-performance-first.md), [ADR-0019](ADR-0019-adaptive-performance-controller.md), [ADR-0041](ADR-0041-controlled-cross-engine-chain-reactions.md), [ADR-0046](ADR-0046-bounded-state-retention-and-world-cleanup.md).

## Context and alternatives

Late profiling makes regressions and combined engine costs difficult to diagnose. Always-on exhaustive tracing may itself distort performance. Prefer built-in low-overhead measurement with selectable detail, shared scenario execution and targeted deeper profiling. No additional domain engine or mandatory standalone dashboard project.

## Decision

Provide a central Performance Observatory using the existing Diagnostics, Profiler and Testing Framework responsibilities. Engines expose relevant measurements through explicit contracts; the Kernel remains coordination-only. Capture frame-time distributions and spikes, simulation cadence and update latency, per-engine/workload execution and Kernel overhead, CPU/GPU timings where supported, memory/allocations/GC, resident regions, active bodies/creatures, pending work/queue latency, storage/loading and supported thermal/power signals. Track adaptive workload settings and changes. Overlapping CPU/GPU or worker timings are not additive frame time. Distinguish unavailable measurements from zero values; proxies are not direct temperature readings.

Support lightweight operational diagnostics, developer profiling and targeted expensive tracing. These are conceptual modes, not fixed APIs. Bound collection, buffers and export overhead; measure instrumentation cost against a comparable baseline. Preserve required correctness checks and do not make measurement a second orchestrator or a source of domain authority. No remote telemetry service or collection of personal information is required by this decision.

## Representative workloads and evidence

Use reproducible versioned seeds, content/configuration, inputs and workload definitions. Compare equivalent workloads and required outcomes across changes; record build revision, device/platform/runtime, settings, duration, warmup and measurement conditions. Preserve long frames and identify gaps instead of silently excluding them. Distinguish controlled headless, synthetic stress, desktop/browser preview, physical mobile and owner playtest evidence. No synthetic or desktop result establishes sustained physical-device performance.

Candidate scenarios: peaceful forest baseline, Elite-heavy combat, large voxel destruction and physical fragments, structural collapse, terrain-driven fluid change, environmental propagation, Ashfang combined workloads, long streaming/retirement runs, repeated Hunts and sustained pressure/recovery. Scenarios exercise the reusable platform or existing game scope; examples do not add mandatory dam/fire mechanics or new first-playable content. Evaluate naturalness and correctness alongside speed, including mandatory consequences, progression, real voxel scale and acceptable adaptation transitions.

## Consequences and validation

Validate attribution, recording continuity, instrumentation overhead, repeatability, baseline comparisons, bounded resource usage and adaptive workload observability. Separate individual engine costs from end-to-end frame and gameplay outcomes; report variance and limitations. Exact profiler/runtime technology, dashboard interface, metrics schemas, device profiles, thresholds, budgets and regression gates remain open for P04.9/P05/P08. No measured results are claimed; illustrative dashboard values are not targets. Documentation self-review only; no runtime validation, independent review, production implementation or ChatGPT Work before P10.
