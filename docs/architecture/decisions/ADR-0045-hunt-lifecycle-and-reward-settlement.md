# ADR-0045 — Hunt lifecycle and reward settlement

- Status: Accepted architectural direction in principle (P04.8.4), 2026-12-08.
- Owner approval: [issue #265](https://github.com/pjotrcasteel/Aetherion/issues/265); owner accepted sanctuary distinction and requested continuation.
- Related: [ADR-0012](ADR-0012-state-lifetimes-and-consistency.md), [ADR-0027](ADR-0027-one-way-hunt-progression-constraints.md), [ADR-0042](ADR-0042-hybrid-persistence-and-consistent-checkpoints.md), [ADR-0043](ADR-0043-crash-safe-checkpoint-publication-and-recovery.md), [ADR-0044](ADR-0044-save-compatibility-and-version-evolution.md).
- Product rules: V08.11/V08.12/V08.17/V08.53 in [product vision](../../product/PRODUCT-VISION.md).

## Context and decision

Avoid embedding material banking in gate-specific persistence or making presentation responsible for reward delivery. Separate permanent progression from temporary Hunt state with explicit coherent settlement across owners. Aetherion supplies generic durable operation, checkpoint and recovery mechanisms; WyrmForge owns eligibility, reward calculation, provenance and lifecycle rules. Kernel coordinates only. No additional persistence engine or enterprise transaction framework mandated.

Give each logical settlement a stable identity; a repeated attempt or recovery must not duplicate material transfers, card acquisitions, XP/mastery, tier unlocks or Wyrm rewards. Preserve distinct legitimate repeated deposits rather than deduplicating by location alone. Transfer only eligible currently unbanked materials, coherently debiting Hunt holdings and crediting permanent holdings, with recoverable settlement outcome. Preserve earned XP/mastery even on failure. Gate arrival banks before card selection; preserve generated offers and committed selections across interruption, no reroll. Gate crossing remains irreversible. Victory secures remaining materials and earned Wyrm rewards at legitimate defeat, before presentation is required; interrupted Essence Absorption restores completed results, not combat or another payout. Death/abandonment loses currently unbanked loot; all definitive endings expire temporary cards. Pausing does not end a Hunt.

## Optional sanctuaries

V08.53 — Optional challenge nodes and sanctuaries (accepted direction, future content): Some Hunt nodes may have high Elite spawn probability and optional mini-quests. Saving a church and unlocking a safe loot deposit location is an owner example, not mandatory content. Sanctuaries provide safety and loot banking but do not grant Hunt Cards, default healing or a one-way progression transition. Gates retain immediate banking and card selection. Death/abandonment loses only currently unbanked loot, including loot collected after the most recent eligible sanctuary deposit; earned XP/mastery and permanent rewards remain. Preserve local exploration and irreversible gate transitions. Exact objectives, probability, safety, deposit/revisit rules and first inclusion remain open. No change to Fire Tier I first-playable scope. [Owner decision #265](https://github.com/pjotrcasteel/Aetherion/issues/265); prior proposal #263.

The reusable banking mechanism must not require a gate transition or card reward. Persist quest completion, sanctuary eligibility and committed deposits if this future feature is included. No mandatory first-playable church or quest system. Exact deposit triggering and revisit policies remain open.

## Validation and consequences

Test interruption at every settlement boundary, repeated recovery, distinct legitimate deposits, gate arrival and card selection, defeat before/after banking, abandonment, victory and interrupted results, provenance, coherent owner state and no rewind/reroll. Test future quest/sanctuary state when included. Compare candidate atomic or recoverable idempotent protocols under bounded storage and gameplay latency; no selected storage technology, concrete contract, numeric threshold or runtime evidence. Documentation self-review only; no independent review, production implementation or ChatGPT Work before P10.
