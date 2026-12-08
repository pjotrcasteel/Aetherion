# ADR-0013 — Performance-first architecture

- Status: Accepted owner requirement (P04.4.1a), 2026-12-08.
- Owner requirement: [issue #197](https://github.com/pjotrcasteel/Aetherion/issues/197).
- Related: [ADR-0001](ADR-0001-in-process-modular-architecture.md), [ADR-0006](ADR-0006-presentation-boundaries.md), [ADR-0008](ADR-0008-supporting-infrastructure.md), [ADR-0009](ADR-0009-single-authoritative-state-owner.md), [ADR-0012](ADR-0012-state-lifetimes-and-consistency.md).

## Context and decision

The owner states performance must be central and every optimization trick may be used. Treat performance as a first-class cross-cutting architecture requirement, not a polish task. Consider all useful techniques, including specialized low-level implementations, rather than imposing unnecessary abstraction, serialization, allocation or copying overhead on high-frequency paths.

Central coordination is a logical boundary, not a requirement for serial execution, a global lock, or one message per voxel. Optimize inside the established contracts: typed in-process routing, batching, bounded reusable buffers, and scheduling independent work are candidate approaches. Engine internals may be data-oriented; sparse/chunked voxel storage, SIMD, incremental updates, sleeping inactive bodies, GPU acceleration and presentation quality scaling are further candidates. These are illustrative, not selected technologies or approved mandatory implementations. Use a simple baseline where suitable and measure meaningful gains before retaining complex optimizations.

Correctness, authoritative ownership, Kernel-mediated communication, headless simulation, real pixel-scale destructible terrain and approved game rules remain binding. Do not trade them away silently. A conflict with an accepted requirement must be surfaced for explicit owner resolution. Adaptive presentation may reduce optional effects, not change authoritative gameplay. Device-specific implementation choices must preserve contract semantics.

## Validation direction

Define representative workloads and measure Kernel overhead, simulation/update latency, frame-time distribution and spikes, CPU/GPU, memory/allocations/GC, load/streaming, sustained thermal/power behavior and scaling with voxel changes and entity counts. Compare controlled baselines and optimized implementations, verify unchanged required outcomes, and measure on actual target mobile devices in addition to headless scenarios. Exact metrics, budgets, hardware, methods and regression gates require P04.9/P05/P08 approval. No benchmark or implementation has been executed.

## Scope

This decision records the owner performance requirement only. P04.4.1 proposed Kernel responsibilities (registry, lifecycle, command routing, event dispatch, query routing, snapshot coordination, execution coordination and diagnostics) and communication forms (commands, events, queries) are pending explicit confirmation. No technology selection, gameplay change, production implementation or ChatGPT Work before P10. Documentation self-review only.
