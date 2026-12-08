# ADR-0046 — Bounded state retention and world cleanup

- Status: Accepted architectural direction (P04.8.5), 2026-12-08.
- Owner approval: [issue #267](https://github.com/pjotrcasteel/Aetherion/issues/267).
- Related: [ADR-0011](ADR-0011-entity-lifecycle-and-identity.md), [ADR-0012](ADR-0012-state-lifetimes-and-consistency.md), [ADR-0027](ADR-0027-one-way-hunt-progression-constraints.md), [ADR-0030](ADR-0030-seamless-adaptive-world-streaming.md), [ADR-0031](ADR-0031-cross-chunk-consistency.md), [ADR-0042](ADR-0042-hybrid-persistence-and-consistent-checkpoints.md), [ADR-0043](ADR-0043-crash-safe-checkpoint-publication-and-recovery.md), [ADR-0045](ADR-0045-hunt-lifecycle-and-reward-settlement.md).

## Context and alternatives

Retaining every realized region and historical checkpoint indefinitely causes unnecessary memory and storage growth. Deleting regions immediately on gate crossing risks breaking active dependencies, recovery or settlement integrity. Prefer dependency-aware retirement and bounded retention with explicit lifecycle and durable recovery constraints.

## Decision

An irreversible committed gate transition makes inaccessible ordinary-Hunt regions candidates for retirement, not automatic deletion. Each authoritative owner determines which resources and information remain necessary; the World Kernel coordinates readiness and cleanup through contracts. Protect pending mandatory operations, cross-region physical and environmental dependencies, valid readers, retained checkpoint dependencies, reward provenance and progression. Preserve state needed for restoration and any surviving effects in active areas. Release eligible memory independently of durable retention; compact or discard durable region data only after establishing that required recovery and gameplay invariants remain satisfied. Local exploration and future sanctuary eligibility within permitted areas remain intact; no return through depowered gates.

Retain permanent earned progression and required active-Hunt state. After definitive Hunt settlement, discard unnecessary temporary world state while preserving required results, durable rewards and recovery/deduplication evidence. Deduplication history may be compacted only when repeated recovery or older supported checkpoints cannot duplicate payouts. Distinguish reconstructible caches and cosmetic state from authority. Future persistent-world mode requires different game-defined retention policies; do not extend its scope here.

## Bounded maintenance and performance

Investigate bounded checkpoint history, dependency-aware compaction, incremental cleanup and resource recycling. Keep the last valid recovery generation and all data it references until a coherent replacement is durably published and retention policy permits reclamation. Interrupted cleanup must not invalidate recovery. Retention limits are not permission to discard required state. Prefer scheduling eligible maintenance during natural transitions/loading or bounded background opportunities when measured capacity permits; avoid noticeable stalls during normal combat. Apply existing adaptive scheduling and overload principles. Target resource consumption primarily driven by the active simulation and required retained state rather than cumulative visited area count; no guarantee of constant memory or storage under arbitrary workload. Exact retention windows, result history, compaction, cleanup mechanisms and budgets remain open.

## Validation and consequences

Exercise long and repeated Hunts, retirement with active dependencies, unreachable prior regions, interrupted saves/cleanup/compaction, fallback with referenced data, repeated settlement recovery and completion cleanup. Measure peak and steady-state memory, allocations, frame times, storage growth, loading and thermal behavior. Validate that required state and confirmed progression survive optimization. P04.8 direction consolidated; P04.9 defines measurement and validation, with experiments and concrete choices deferred to P05 and later approval gates. Documentation self-review only; no runtime validation, independent review or production implementation. No ChatGPT Work before P10.
