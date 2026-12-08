# ADR-0017 — Failure handling and contract evolution

- Status: Accepted architectural direction (P04.4.4), 2026-12-08.
- Owner approval: [issue #205](https://github.com/pjotrcasteel/Aetherion/issues/205).
- Related: [ADR-0002](ADR-0002-game-content-and-configuration.md), [ADR-0009](ADR-0009-single-authoritative-state-owner.md), [ADR-0011](ADR-0011-entity-lifecycle-and-identity.md), [ADR-0012](ADR-0012-state-lifetimes-and-consistency.md), [ADR-0013](ADR-0013-performance-first.md), [ADR-0015](ADR-0015-communication-contract-semantics.md), [ADR-0016](ADR-0016-contract-registration-and-isolation.md).

## Context and decision

Failure severity depends on consequences for authoritative state and required contracts, not only on the originating engine. Handle expected domain outcomes explicitly; isolate recoverable optional presentation failures; never continue authoritative simulation in an unknown inconsistent state.

| Illustrative situation | Required direction |
| --- | --- |
| Optional audio or particle playback fails | Record diagnostics; continue if required simulation and presentation contracts remain satisfied |
| Navigation finds no route | Return a controlled outcome to the requesting behavior system |
| Invalid command | Reject without committing an unauthorized state change |
| Entity initialization fails | Abort activation and coordinate cleanup of participating owners |
| Terrain state becomes inconsistent | Stop affected simulation safely; stop the whole world when consistency cannot be isolated |
| Save fails | Preserve the previous valid save; do not report a successful save |

These examples do not define a final exception taxonomy or imply a universal retry, rollback or isolation mechanism. In-process failures after partial work require explicit owner and coordination protocols. No committed fact may be fabricated, and required gameplay work must not silently disappear. Diagnostics are proportional and performance-aware. Concrete startup/shutdown, cancellation, recovery, cross-owner consistency and persistence mechanisms remain to be designed.

## Contract evolution

Internal typed contracts are normally built and released together. Do not mandate a version envelope, serialization or compatibility adapter on every in-process message. Apply explicit versioning and compatibility validation at real compatibility boundaries, especially persisted savegames, game/content packs and public engine contracts. Detect incompatible required contracts before activation. Exact version scheme, migration policy, compatibility window and release tooling remain open; no promise of indefinite backward compatibility.

## Consequences and validation

- P04.4 foundational Kernel and contract direction is consolidated. P04.5 addresses simulation lifecycle and scheduling; P04.8 addresses durability/recovery; P04.9/P05 measure overhead. Concrete APIs and error/compatibility protocols require later design.
- Proposed evidence: rejected invalid commands, expected no-route outcomes, optional presentation failure isolation, partial initialization cleanup, fault containment, save failure preserving last valid data, incompatible content/contract rejection. No executed evidence yet.
- No new gameplay, selected storage/versioning technology or production implementation. Documentation self-review only. No ChatGPT Work before P10.
