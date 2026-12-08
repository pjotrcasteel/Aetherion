# ADR-0042 — Hybrid persistence and consistent checkpoints

- Status: Accepted architectural direction (P04.8.1), 2026-12-08.
- Owner approval: [issue #257](https://github.com/pjotrcasteel/Aetherion/issues/257).
- Related: [ADR-0012](ADR-0012-state-lifetimes-and-consistency.md), [ADR-0013](ADR-0013-performance-first.md), [ADR-0021](ADR-0021-overload-and-recovery-strategy.md), [ADR-0022](ADR-0022-world-lifecycle-and-safe-suspension.md), [ADR-0029](ADR-0029-deterministic-world-generation.md), [ADR-0041](ADR-0041-controlled-cross-engine-chain-reactions.md).

## Decision

Use hybrid persistence while preserving singular authoritative state ownership. Owners define required durable state, valid capture and restoration semantics; World Kernel coordinates consistent checkpoints across participating owners; persistence infrastructure writes and reads durable representations. No engine directly saves another engine's mutable state; no new domain authority in the Kernel or storage layer. A checkpoint must represent a coherent recoverable world boundary, including pending mandatory operations where necessary for correctness. Logical commits remain distinct from durable commits. Exact cross-owner capture/publication protocols remain open.

Preserve permanent progression, acquired materials, spell definitions/upgrades and relevant Hunt state, including committed gate/encounter outcomes, destruction, collected resources, entities and environmental changes as required by approved game rules. Distinguish required durable information from reconstructible derived state and disposable cosmetic state. Investigate versioned deterministic initial generation plus authoritative changes, with compressed region snapshots where more efficient, and interchangeable representations behind owner/persistence contracts. Reconstruction cannot resurrect defeated encounters, reroll loot or undo committed progression. Do not assume compatibility with an arbitrary newer generator. Full event sourcing is not mandated. Avoid unnecessary full-world copies or persistence of rebuildable caches.

## Saving and loading performance

Prefer bounded incremental background checkpoints and use natural safe opportunities (Hunt start, gates, encounter outcomes, Essence Absorption, menu and loading transitions) for larger eligible work. Critical durable progression and reward confirmation must remain consistent; no loss or duplication of confirmed durable rewards. Do not rely solely on mobile shutdown notifications. Investigate dirty tracking, incremental capture, asynchronous storage writes, compression and periodic consolidation; measure capture, serialization, memory and I/O costs rather than assuming asynchronous writes alone remove stalls. Distinguish gameplay performance from preparation latency.

Owner explicitly considers occasional loading waits around 30 seconds acceptable and delegates concrete technical choices to evidence-driven selection. This is a tolerance, not a target, a universal deadline, or authorization for recurring interruptions. Do not artificially prolong loading. Preserve simple development, flexible representations, reliable recovery and smooth normal gameplay. Exact storage engine, serialization format, checkpoint cadence, recovery window, compatibility policy, publication and restoration protocols, thresholds and budgets remain open. No new gameplay or cloud synchronization scope approved.

## Validation

Compare representative incremental changes and full/sparse region snapshots, verify deterministic restoration with versioned inputs, coherent cross-owner state, no reward duplication, no stale gate or terrain state, rebuild of derived data and interruption during save/restore. Measure checkpoint capture latency, frame-time distribution, allocations, memory, storage size, I/O, loading time and sustained device pressure. Choose the simplest approach satisfying reliability and measured performance; P05 experiments remain joint and P10 implementation approval remains required. Documentation self-review only; no runtime validation, independent review or production implementation. No ChatGPT Work before P10.
