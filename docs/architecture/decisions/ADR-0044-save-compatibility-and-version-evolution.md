# ADR-0044 — Save compatibility and version evolution

- Status: Accepted architectural direction (P04.8.3), 2026-12-08.
- Owner approval: [issue #261](https://github.com/pjotrcasteel/Aetherion/issues/261).
- Related: [ADR-0002](ADR-0002-game-content-and-configuration.md), [ADR-0012](ADR-0012-state-lifetimes-and-consistency.md), [ADR-0017](ADR-0017-failure-handling-and-contract-evolution.md), [ADR-0029](ADR-0029-deterministic-world-generation.md), [ADR-0042](ADR-0042-hybrid-persistence-and-consistent-checkpoints.md), [ADR-0043](ADR-0043-crash-safe-checkpoint-publication-and-recovery.md).

## Context and alternatives

A single monolithic save schema unnecessarily couples unrelated changes; indefinite support of every experimental save slows development; unversioned resets sacrifice player investment. Prefer owner-specific versioned contracts coordinated at the complete checkpoint boundary, with pragmatic explicit compatibility policies.

## Decision

Each participating state owner defines and versions its persistence contract and applicable migrations. Checkpoint metadata identifies required owner contracts and versioned world-generation/content inputs. Independently evolving contracts do not imply independent publication or permission to ignore cross-owner dependencies. The Kernel coordinates compatibility checks, affected-owner migration and coherent restoration without owning domain conversion rules; persistence infrastructure preserves the original valid save until a validated replacement is durably published. Migrate only affected state and necessary dependencies. Rebuild derived data rather than migrating caches where practical.

For supported saves, preserve earned progression, materials, spells, identities and committed Hunt consequences. Content changes, removed definitions, spell balancing and Arcane Web redesign require explicit game-owned compatibility rules, not silent substitutions or loss of investment. New generation recipes may affect new Hunts; existing Hunts must not be reconstructed with incompatible newer generation inputs. Candidate approaches include retaining required generation inputs or materializing sufficient saved geometry. No indefinite legacy generator support is promised. Unsupported or failed migration must not silently reset, overwrite or activate inconsistent state. Recovery preserves the approved no-rewind/no-reroll and reward rules.

## Pragmatic compatibility and performance

Development-only disposable test saves may be explicitly invalidated when appropriate, with clear distinction from player saves. Once real player investment exists, establish a documented supported compatibility window and migration policy before release. No promise of indefinite backward or forward compatibility. Prefer simple migration during preparation/loading where appropriate, preserving the owner's occasional longer loading tolerance without artificial delays. Avoid mandatory migration/version overhead on hot in-process simulation paths. Exact schema/version formats, migration sequence, release support windows and resource budgets remain open; no database, serialization library or migration framework selected.

## Validation and consequences

Use representative saved fixtures from supported versions; validate unaffected-owner data preservation, cross-owner migration invariants, changed or missing definitions, existing Hunt reconstruction after generation changes, interrupted migration/publication and unsupported version handling. Verify original checkpoint protection and no duplicate or lost progression; measure loading, migration, memory and storage costs. No new gameplay or production implementation approved. Documentation self-review only; no runtime validation or independent review. No ChatGPT Work before P10.
