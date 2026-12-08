# ADR-0007 — WyrmForge game system boundaries

- Status: Accepted architectural direction (P04.2.5), 2026-12-08.
- Owner approval: [issue #185](https://github.com/pjotrcasteel/Aetherion/issues/185).
- Related: [ADR-0001](ADR-0001-in-process-modular-architecture.md), [ADR-0002](ADR-0002-game-content-and-configuration.md), [ADR-0004](ADR-0004-world-simulation-boundaries.md), [ADR-0005](ADR-0005-intelligence-interaction-boundaries.md), [ADR-0006](ADR-0006-presentation-boundaries.md), [Product Vision](../../product/PRODUCT-VISION.md).

## Context

Aetherion has nineteen accepted generic simulation, intelligence and presentation responsibilities. WyrmForge supplies the first game's rules and content. Its game-specific logic must not leak into the platform. Potentially reusable RPG mechanics should not be generalized prematurely.

## Alternatives

- Put all RPG mechanics into Aetherion now: speculative generalization and potential game-specific coupling.
- One undifferentiated WyrmForge game module: fewer initial boundaries but unclear responsibilities.
- Explicit game-owned logical systems, coordinated through the Kernel; extract reusable mechanisms when evidence supports doing so.

## Decision

Accept the third approach.

| System | WyrmForge responsibility |
| --- | --- |
| Magic | Spellcraft, Schools, spells, mutators and cooldowns |
| Combat | Health, damage, defenses and status effects |
| Encounter | Creature/Elite/Rare/miniboss/Wyrm encounter rules |
| Hunt | Hunt lifecycle, gates, temporary cards and results |
| Progression | XP, Arcane Web, School Mastery and permanent upgrades |
| Inventory | Loot, materials, stock and material transactions |

Game systems cooperate through Kernel-mediated public contracts, with single authoritative state ownership and no direct implementation calls. Game rules may request generic physical and environmental operations; the simulation owners enforce applicable physical policies. Presentation consumes committed outcomes, never independently causes gameplay outcomes. Exact allocation of overlapping state and operations (including spell modifiers, progression, encounter/reward lifecycle, material costs, banked/unbanked loot and settlement) is deferred to P04.3 and subsequent consistency/recovery design. The table defines responsibilities, not a finalized execution order or transaction protocol.

Keep these systems game-owned initially, even when some mechanisms might be useful elsewhere. Design for reuse, extract on evidence. A future extraction requires demonstrated generic applicability, contract review and explicit owner approval, without introducing WyrmForge dependencies into Aetherion. No second full game is required for architecture validation.

## Consequences and validation

- Nineteen platform and six game logical responsibilities are accepted so far; supporting responsibilities are still to be resolved. This does not mandate twenty-five C# projects.
- Preserve approved Fire Tier I first-playable scope, including Spellcraft, automatic defensive behavior, gate-card choices, progression and reward provenance. No additional content or mechanics approved.
- P04.3–P04.9 resolve ownership, contracts, scheduling, physical interactions, consistency, settlement/recovery and budgets. Later headless integration tests should demonstrate game-system cooperation and no platform dependencies on WyrmForge.
- Documentation self-review only; no runtime validation performed. No production implementation or ChatGPT Work before P10.
