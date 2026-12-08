# ADR-0012 — State lifetimes and versioned committed state

- Status: Accepted architectural direction (P04.3.4), 2026-12-08.
- Owner approval: [issue #195](https://github.com/pjotrcasteel/Aetherion/issues/195).
- Related: [ADR-0009](ADR-0009-single-authoritative-state-owner.md), [ADR-0010](ADR-0010-state-ownership-matrix.md), [ADR-0011](ADR-0011-entity-lifecycle-and-identity.md), [ADR-0008](ADR-0008-supporting-infrastructure.md).

## Context

Owner-local state has different lifetimes and read requirements. Consumers must not observe partially updated state or commit obsolete calculations over newer authoritative facts. Avoid unnecessary copies and storage without sacrificing correctness.

## Alternatives

- Expose mutable state as calculations proceed: fast access but inconsistent reads and ownership violations.
- Copy the entire world for every simulation tick: clear isolation but potentially unacceptable memory and CPU cost.
- Expose versioned committed owner state through explicit read contracts, choosing efficient representation and consistency boundaries later.

## Decision

Accept the third approach and the five logical state categories below.

| Category | Examples and intent |
| --- | --- |
| Definition | Game-provided material/spell definitions and creature profiles; validated content shared as appropriate |
| Persistent | Permanent XP, Arcane Web, spell upgrades and banked materials |
| Session | Hunt lifecycle, terrain damage, creatures and selected Hunt Cards |
| Transient | Temporary calculations, collision contacts and intermediate results |
| Derived | Render buffers, navigation caches and derived data |

Categories describe retention and derivation concerns, not a mandatory mutually exclusive storage classification. Derived state can have a session or shorter lifetime; session state may require durable storage for recovery. Whether and how Hunt state is checkpointed remains a P04.8 decision. The established product reward/progression rules remain binding.

### Versioned committed state

1. Only the authoritative owner commits changes to its state.
2. Readers never observe partially applied owner changes.
3. Read data has a defined version and validity lifetime.
4. Stale calculations cannot overwrite newer state without an explicit validation/reconciliation rule.
5. Derived state can be reconstructed from required source data; it is not an alternative authority.
6. Cross-owner invariants require explicit consistency agreements.

For example, Physics computes a new position privately and publishes a consistent committed version; Rendering, Navigation and Perception consume read-only facts according to their respective contracts. The example tick numbers do not mandate global tick-wide atomic commits or same-tick visibility for every consumer. Logical commit is not synonymous with durable disk persistence.

No mandatory full-world copies. Dirty tracking, double buffering, incremental snapshots and scoped read-only buffers are candidates, not selected implementations. A read-only view must not expose an alias that can mutate authority or be invalidated while a valid reader uses it.

## Consequences and validation

- P04.3 foundational ownership direction is consolidated. P04.4 defines versioned public contracts and read/mutation semantics; P04.5 resolves scheduling, ordering and visibility boundaries; P04.8 handles durability and recovery; P04.9/P05 address measured memory/CPU trade-offs.
- Later verification should cover partial-write isolation, stale-result rejection, safe read lifetimes, derived rebuild, coherent cross-owner outcomes and recovery preserving permanent and Hunt-specific invariants. Test details and executed evidence remain pending.
- No new gameplay, storage format, threading model, concrete snapshot implementation or technology selected. Documentation self-review only; no runtime validation performed. No production implementation or ChatGPT Work before P10.
