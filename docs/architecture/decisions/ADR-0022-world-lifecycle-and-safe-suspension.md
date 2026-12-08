# ADR-0022 — World lifecycle and safe suspension

- Status: Accepted architectural direction (P04.5.5), 2026-12-08; immersive loading-screen design wish recorded, exact presentation pending.
- Owner approval: [issue #215](https://github.com/pjotrcasteel/Aetherion/issues/215).
- Related: [ADR-0006](ADR-0006-presentation-boundaries.md), [ADR-0011](ADR-0011-entity-lifecycle-and-identity.md), [ADR-0017](ADR-0017-failure-handling-and-contract-evolution.md), [ADR-0018](ADR-0018-simulation-clock-and-adaptive-workloads.md), [ADR-0021](ADR-0021-overload-and-recovery-strategy.md).

## Decision

Accept a generic world lifecycle, distinct from individual entity lifecycle and game-specific Hunt progression.

| Lifecycle state | Meaning |
| --- | --- |
| Initializing | Initialize and validate engines, content and contracts |
| Preparing | Generate or restore required world state |
| Running | Active authoritative simulation |
| Paused | Simulation time frozen; presentation may remain active |
| Suspended | Simulation time frozen; release eligible resources where safe |
| Stopping | Coordinate completion or cancellation of work and cleanup |
| Disposed | World-scoped resources released |

Kernel coordinates lifecycle transitions; engines own their state and resources. Pause and suspension freeze simulation-time gameplay, including combat and cooldowns. Paused presentation/audio may remain active according to policy; suspension interrupts presentation and completes or cancels background work where safe. No normal simulation work during pause/suspension; explicitly permitted maintenance may run without advancing gameplay. Preserve required consistent state and accepted work, and do not resume before required capabilities/resources are ready.

Mobile interruption, lock, backgrounding and platform lifecycle events require safe handling. Do not accrue simulation debt for inactive wall time or replay minutes of missed ticks on return. No assumption that OS provides sufficient time for a final save or cleanup. Unexpected process termination can only recover from valid durable state; P04.8 defines recovery semantics. Exact transition protocol, input rules, idempotency, job interruption, resource restoration, checkpoint policy and platform behavior remain open.

## Owner design wish — immersive loading screens

Owner expressed interest in unique, enjoyable loading screens with tips and tricks. Preserve this as a WyrmForge presentation design wish. Aetherion supplies generic preparation/loading lifecycle and progress information through public contracts; the game provides its content, styling and selection policy. Candidate content includes spellcraft tips, school/world lore, discovered creature information, survival and exploration tips, with game-authored artwork and audio. These examples are proposals, not a final content catalog or required new mechanics.

Do not prolong loading solely to show content, fabricate progress, expose undiscovered secrets or introduce substantial resource contention during recovery. Loading screens must not determine authoritative gameplay progression or bypass lifecycle safety. Exact layouts, selection rules, asset budgets, accessibility and performance remain to be designed and approved. No final artwork or audio selected.

## Consequences and validation

- P04.5 foundational simulation clock, adaptation, scheduling, overload and lifecycle decisions consolidated. Next P04.6 World Generation & Streaming.
- Proposed evidence: safe initialization and disposal, pause/resume with unchanged simulation time, suspended resource restoration, no inactive-wall-time catch-up, interrupted work cleanup, correct state after unexpected termination according to P04.8, truthful loading progress and bounded presentation overhead. Device lifecycle tests require P05/P08 validation.
- No executed runtime evidence, selected technology, new gameplay, production implementation or ChatGPT Work before P10. Documentation self-review only.
