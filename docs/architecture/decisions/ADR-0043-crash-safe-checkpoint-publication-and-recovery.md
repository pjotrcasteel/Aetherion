# ADR-0043 — Crash-safe checkpoint publication and recovery

- Status: Accepted architectural direction (P04.8.2), 2026-12-08.
- Owner approval: [issue #259](https://github.com/pjotrcasteel/Aetherion/issues/259).
- Related: [ADR-0012](ADR-0012-state-lifetimes-and-consistency.md), [ADR-0017](ADR-0017-failure-handling-and-contract-evolution.md), [ADR-0022](ADR-0022-world-lifecycle-and-safe-suspension.md), [ADR-0042](ADR-0042-hybrid-persistence-and-consistent-checkpoints.md).
- Product constraints: V08.11/V08.12 in the [product vision](../../product/PRODUCT-VISION.md).

## Context and alternatives

Mobile interruptions may happen without a shutdown notification or sufficient time to finish a save. Directly overwriting the only valid checkpoint risks losing both old and new state. Persisting every simulation change synchronously can harm gameplay performance. A durable, coherently published checkpoint with a retained valid fallback and explicit critical durability boundaries provides a simpler direction; storage-specific mechanisms must be validated rather than assumed.

## Decision

Preserve the previous valid recoverable checkpoint until its replacement has been fully written, checked for integrity/coherence and durably published. Publication must have atomic recovery semantics: after interruption, select a complete valid committed generation, never a mixture of unrelated owner states or incomplete data. Candidate mechanisms include transactional storage, staged generations and atomic manifest publication; no specific filesystem operation or database selected. Validate platform durability guarantees, not merely successful write return values. Owners retain state authority; Kernel coordinates consistent boundaries and persistence infrastructure owns durable representation/publication.

Recover automatically from the newest coherent valid committed state, using a retained previous generation when safe. Rebuild derived data, preserve required unfinished operations and restore before activating gameplay. Use normal loading presentation for routine successful recovery; surface understandable recovery information if meaningful progress cannot be restored or no safe checkpoint is available. Do not silently reset, overwrite unrecoverable saves, or treat a voluntary quit as permission to rewind/reroll. Fallback must account for durable progression and committed settlements; never blindly restore an older world that reopens a banked gate, resurrects a settled encounter or duplicates rewards.

## Durability and gameplay

Differentiate ordinary recoverable session changes (periodic/incremental checkpoints) from critical permanent progression and gate/encounter/reward consistency. Protect confirmed durable achievements, preserve product rules on gate banking, immediate permanent reward security at successful Wyrm defeat independent of animation, interrupted Essence Absorption/results, earned XP/mastery, temporary cards and abandonment. Exact settlement identity and recovery contracts remain open; idempotent application and consistent transactions are candidates. No arbitrary loss of already durable achievements. Sudden termination may lose not-yet-durable session changes; minimize this window, define it explicitly and validate against the approved same-state resume/no-rewind intent. Do not promise zero loss under arbitrary failure or storage destruction. No new gameplay or cloud synchronization scope.

## Validation and consequences

Inject interruption before/during/after each candidate capture, write, integrity check and publication boundary; test full storage, failed writes, corrupt or incompatible state, interrupted restoration, repeated recovery, fallback with newer durable achievements, reward duplication/loss and gate/encounter consistency. Measure capture cost, I/O, storage overhead, restore latency and frame-time/thermal impact on representative supported platforms. Exact retention, publication, integrity, reconciliation, recovery-window and storage mechanisms remain open for P05/P08. Prefer the simplest reliable implementation meeting measured requirements. Documentation self-review only; no runtime validation, independent review or production implementation. No ChatGPT Work before P10.
