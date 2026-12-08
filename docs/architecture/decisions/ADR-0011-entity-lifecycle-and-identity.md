# ADR-0011 — Entity lifecycle and identity management

- Status: Accepted architectural direction (P04.3.3), 2026-12-08.
- Owner approval: [issue #193](https://github.com/pjotrcasteel/Aetherion/issues/193).
- Related: [ADR-0002](ADR-0002-game-content-and-configuration.md), [ADR-0006](ADR-0006-presentation-boundaries.md), [ADR-0009](ADR-0009-single-authoritative-state-owner.md), [ADR-0010](ADR-0010-state-ownership-matrix.md).

## Context

Multiple instances share game-authored content but require distinct runtime identity and owner-local state. Entity creation, suspension and removal must preserve ownership and avoid incomplete activation, leaked state or stale references. Gameplay death is not necessarily technical removal. The owner additionally requires temporary retention of defeated entities to scale with performance.

## Alternatives

- A shared mutable entity object with all possible components: violates ownership and incurs unnecessary state.
- Immediate deletion on every death: conflates gameplay and technical lifecycle and precludes temporary visual retention.
- Shared validated definitions, capability-based instances, explicit lifecycle and separate gameplay outcomes, with scalable retention.

## Decision

Accept the third approach.

Entity definitions describe game-authored content and capabilities. Instances reference these definitions and have their own identity and owner-local runtime state. Immutable definitions and assets can be shared; an instance need not participate in every engine. Capability requirements and optional presentation participants must support headless execution.

The Entity responsibility owns the generic lifecycle; the World Kernel coordinates participating owners. Each owner initializes and removes only its own state.

| Lifecycle state | Meaning |
| --- | --- |
| Created | Unique identity allocated |
| Initializing | Participating owners initialize their required state |
| Active | Entity participates according to its capabilities and game rules |
| Suspended | Temporarily inactive; identity and required state retained |
| Removing | New normal actions blocked; participating owners clean up |
| Removed | Technical removal completed |

Suspension and resumption preserve identity. An incompletely initialized entity must not become active; failure cleanup and transition protocols remain to be designed. Identity is stable over the logical instance lifetime, including suspension and restoration. Internal handles or storage slots may be reused only if stale references cannot target a different entity. Terrain voxels remain Terrain-owned data, not individually registered entities by default.

Gameplay death is a game-specific outcome owned according to ADR-0010, not an automatic Entity removal. Combat owns health; Encounter owns defeat/encounter outcomes; Inventory owns material awards; Animation owns presentation of death. These are responsibility boundaries, not a mandatory event order or a change to reward rules. Death can stop ordinary living behavior while a corpse remains temporarily.

### Owner requirement: scalable post-death retention

Defeated entities may remain visible temporarily. The retention cost must be scalable across devices and encounter loads. Preserve authoritative gameplay consequences, existing reward semantics and simulation/presentation independence. Presentation settings must not decide whether a gameplay-relevant body exists, blocks movement, can be targeted, or participates in a game mechanic. No new corpse interaction or resurrection mechanic is approved here.

Candidate approaches for later design, not selected implementations: disable unneeded living behavior/perception/navigation; let physics sleep settled bodies where valid; use a cheaper visual representation or frozen pose; bound optional visual residue by configurable lifetime, distance, count or measured resource budgets. If gameplay still requires a body, its necessary authoritative state must be retained regardless of presentation simplification. Only explicit owner-approved gameplay policy may change gameplay-relevant retention or removal. Avoid unbounded retained state and duplicate reward settlement.

## Consequences and validation

- Define lifecycle transition, failure cleanup, capability requirements, identity generation and stale-reference rejection contracts in P04.3/P04.4; exact ID representation, state layout and storage remain open.
- Design retention policies, cleanup, interaction constraints and scheduling/performance mechanisms in P04.7–P04.9/P05. Exact corpse durations, counts, representation and device budgets are not selected.
- Later tests should cover partial initialization failure, suspension/resumption, stale references, repeated removal, correct post-death rewards and bounded resource use under many defeated entities. Compare gameplay outcomes under different optional visual quality settings and headless execution. No executed evidence yet.
- Documentation self-review only; no runtime validation performed. No production implementation or ChatGPT Work before P10.
