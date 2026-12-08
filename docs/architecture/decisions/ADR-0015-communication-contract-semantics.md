# ADR-0015 — Communication contract semantics and batching

- Status: Accepted architectural direction (P04.4.2), 2026-12-08.
- Owner approval: [issue #201](https://github.com/pjotrcasteel/Aetherion/issues/201).
- Related: [ADR-0014](ADR-0014-world-kernel-responsibilities.md), [ADR-0013](ADR-0013-performance-first.md), [ADR-0012](ADR-0012-state-lifetimes-and-consistency.md), [ADR-0009](ADR-0009-single-authoritative-state-owner.md).

## Context and decision

Communication is in-process, typed, mediated by the World Kernel, and optimized for simulation workloads. Avoid importing the cost of a distributed enterprise message bus without a demonstrated requirement. Preserve owner authority and explicit read validity.

| Property | Command | Event | Query |
| --- | --- | --- | --- |
| Purpose | Request an action | Report an occurred fact | Read information |
| Recipients | One authoritative owner | Zero or more subscribers | One authoritative owner |
| Mutation | Owner decides and commits | Subscribers may request further actions under their own contracts | None to authoritative state |
| Result | Explicit outcome | No direct business result to publisher | Read-only data |
| Execution | Direct or scheduled | Controlled dispatch | Direct or scheduled |

Distinguish acceptance/scheduling from completed execution. Illustrative outcomes are Completed, Rejected, Scheduled and Failed; exact result types, completion notification and failure semantics remain to be designed. A scheduled request must not be reported as completed. Events about state changes are published only after those changes commit. Subscribers cannot alter another owner's state or mutate an already published fact.

## First-class batch communication

Support grouped operations through owner contracts so that high-volume simulation work does not require routing one message per voxel. A hypothetical 10,000-voxel damage request could be represented as one batch when consistency and resource limits allow. This is an example, not a benchmark, a mandated batch size or a guarantee of all-or-nothing processing. Owners determine efficient internal execution. Batch atomicity, partial outcomes, capacity, ordering and cancellation require explicit semantics.

## Lightweight contracts

- Avoid unnecessary serialization and reflection on hot paths.
- Minimize allocations; prefer pre-registered typed handlers as a candidate.
- Support controlled read-only buffers for large payloads, with explicit ownership and valid lifetime; no mutable aliases or premature reuse.
- Use asynchronous execution only where it provides value; synchronous execution must respect scheduling and reentrancy rules.
- Diagnostics overhead must be configurable without disabling required correctness checks.

These are approved design principles, not selected concrete routing, pooling or threading implementations. Measure gains against representative baselines.

## Bounded communication

Prevent uncontrolled recursive event chains and unbounded queues/work. Kernel must provide traceability and explicit execution boundaries. Cycles, scheduling, ordering, backpressure and failure handling must have defined policies; mandatory gameplay outcomes must not silently disappear under load. No specific limit or algorithm is selected here.

## Consequences and validation

- Next P04.4.3 defines contract registration and dependency boundaries. Further P04.4/P04.5 work defines interfaces, delivery, ordering, failure and execution semantics; P04.8 covers durable recovery and P04.9/P05 measured performance.
- Later tests should cover unique ownership, committed event visibility, scheduled versus completed outcomes, read-only lifetime enforcement, batch semantics, bounded cascades and equivalent required outcomes under optimized execution. Measure latency, throughput and allocations with representative workloads.
- No new gameplay, selected library, fixed API or production implementation. Documentation self-review only; no runtime validation performed. No ChatGPT Work before P10.
