# ADR-0018 — Simulation clock and adaptive workloads

- Status: Accepted architectural direction and owner requirement (P04.5.1), 2026-12-08.
- Owner approval: [issue #207](https://github.com/pjotrcasteel/Aetherion/issues/207).
- Related: [ADR-0006](ADR-0006-presentation-boundaries.md), [ADR-0008](ADR-0008-supporting-infrastructure.md), [ADR-0012](ADR-0012-state-lifetimes-and-consistency.md), [ADR-0013](ADR-0013-performance-first.md), [ADR-0014](ADR-0014-world-kernel-responsibilities.md).

## Context and decision

Accept a fixed authoritative simulation timestep, rendering independent of simulation cadence, and differentiated execution frequencies per responsibility. Separate elapsed real time, authoritative simulation time and presentation time. Simulation Clock provides time semantics; Kernel coordinates execution; owners retain domain authority. Presentation may interpolate committed states without becoming simulation authority.

Physics can run at a fixed simulation cadence; Intelligence and Perception can run at less frequent approved intervals; Navigation, Structural, Terrain and World Generation can respond to relevant work requests or changes. Fluid and other workloads may use adaptive scheduling when their contracts permit. Previously illustrated 60 Hz and 5–20 Hz values are candidates only, not selected frequencies. Do not equate every responsibility's execution frequency with the authoritative timestep. No rendering FPS dependence of damage, cooldowns or other authoritative gameplay outcomes.

## Owner requirement: individually adaptive workloads

The owner additionally requires the system to control workloads individually when the device becomes hot or lag occurs. Treat this as a cross-cutting performance requirement under ADR-0013, not merely a global graphics preset. A coordinated mechanism must be able to allocate or adjust workload-specific resources and request supported adjustments within declared safe ranges. Engines retain authority over their implementation and validate relevant limits; no direct state mutations by a performance controller.

Candidate controls include presentation effect density, shadow/reflection quality, render cadence, streaming/prefetch budgets, non-critical background job concurrency and batch size, and simulation work scheduling where domain contracts allow. Avoid silently reducing required collision accuracy, changing damage/cooldowns, changing fixed authoritative timestep, enlarging actual terrain voxels or dropping mandatory actions to maintain FPS. Workload adaptation that changes gameplay semantics requires explicit owner review. Optional visual effects may scale independently.

Observe frame-time spikes, sustained workload cost, queue backlog and available platform thermal-pressure signals. Thermal telemetry availability is platform-dependent; timing or throttling proxies are not direct temperature measurements. Do not assume browser access to device temperature. Determine platform capabilities during P05. Controller design, workload priorities, safe ranges, thermal thresholds, hysteresis, recovery behavior and resource budgets are subsequent design candidates, not selected implementations.

When simulation cannot keep up, catch-up work must be bounded and a controlled overload policy defined; no silent loss of authoritative work or unbounded spiral of debt. Exact pause/slowdown/recovery behavior and presentation interpolation semantics remain open.

## Consequences and validation

- Next P04.5.2 resolves adaptive scheduling and resource budgets; further P04.5 work defines lifecycle, dependency ordering, catch-up and overload semantics. P04.9/P05/P08 establish measured performance and device-specific validation/gates.
- Proposed evidence: equal authoritative outcomes under differing frame rates for equivalent simulation inputs, bounded execution under load, individual workload adaptation under synthetic pressure and real supported device signals, recovery without rapid oscillation, stable memory, sustained device frame-time and thermal behavior. Validate required gameplay and pixel-scale voxel invariants under all approved quality settings.
- No executed benchmark, device measurement, fixed rate, selected controller, library or production implementation. Documentation self-review only. No ChatGPT Work before P10.
