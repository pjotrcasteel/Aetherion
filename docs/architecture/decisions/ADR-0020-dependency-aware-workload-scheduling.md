# ADR-0020 — Dependency-aware workload scheduling

- Status: Accepted architectural direction (P04.5.3), 2026-12-08.
- Owner approval: [issue #211](https://github.com/pjotrcasteel/Aetherion/issues/211).
- Related: [ADR-0008](ADR-0008-supporting-infrastructure.md), [ADR-0012](ADR-0012-state-lifetimes-and-consistency.md), [ADR-0013](ADR-0013-performance-first.md), [ADR-0014](ADR-0014-world-kernel-responsibilities.md), [ADR-0018](ADR-0018-simulation-clock-and-adaptive-workloads.md), [ADR-0019](ADR-0019-adaptive-performance-controller.md).

## Context and decision

Accept dependency-aware, priority-based scheduling at workload level, rather than requiring every engine to execute sequentially each tick or assigning a dedicated thread per engine. The Kernel coordinates declared workloads and the Job Scheduler supplies execution mechanisms. Independent jobs, including jobs within an engine, may execute concurrently when dependency, read validity, ownership, write-conflict and resource constraints permit. Sequential execution remains necessary where correctness requires it. Owners alone commit their authoritative changes. Parallel completion order must not silently alter required outcomes or bypass declared consistency boundaries.

## Workload declarations

| Property | Meaning |
| --- | --- |
| Priority | Importance of the work |
| Dependencies | Results or conditions required before execution |
| Frequency | Required or supported cadence |
| Read requirements | Required state versions and validity |
| Write scope | Owner-local state affected by the workload |
| Budget | Resource allocation or constraints |
| Interruptibility | Whether interruption, cancellation or resumption is safe |
| Deadline | When a result is required |

These are logical scheduling inputs, not a mandatory object layout or per-job allocation. Dependencies describe work and contracts, not concrete references between engines. No implicit permission to mutate another owner's state. Validate dependency definitions and protect required work from starvation or uncontrolled cascades; exact runtime detection and handling remain open.

## Priority direction

Illustrative categories: Critical (input, required physics/combat), High (relevant AI and necessary terrain work), Normal (non-urgent navigation or environment work), Low (prefetch/background generation), Optional (extra presentation or nonessential calculations). Priority depends on the specific workload and its consequences, not its engine name; terrain work may be critical if required for collision correctness. Dependencies and required deadlines constrain priority ordering. The examples are not fixed assignments or a final priority taxonomy.

## Execution capacity and adaptation

Use shared bounded execution capacity instead of mandating one thread per engine. Adaptive Performance Controller can coordinate supported adjustments to capacity and workload budgets within owner-declared safe ranges. Preserve fixed authoritative time, required gameplay, pixel-scale voxel state and explicit committed-read semantics. No mandatory work may be silently dropped. Support platforms with limited or no worker parallelism through compatible execution semantics. No specific thread pool, graph algorithm, worker count, CPU/GPU allocation, job representation or deadline values are selected.

## Consequences and validation

- Next P04.5.4 defines overload/catch-up policy; remaining P04.5 work addresses lifecycle and concrete scheduling boundaries. P04.9/P05 measure execution strategies and resource budgets.
- Proposed evidence: dependency ordering, conflict prevention, read-version validity, equivalent required outcomes with sequential and parallel execution where applicable, bounded concurrency and queue use, priority/deadline handling and no starvation of required work. Compare measured throughput, overhead and device behavior. No executed evidence yet.
- No new gameplay, selected technology, production implementation or ChatGPT Work before P10. Documentation self-review only.
