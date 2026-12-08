# ADR-0002 — Game content and configuration boundary

- Status: Accepted architectural direction (P04.2.1), 2026-12-08.
- Owner approval: [issue #175](https://github.com/pjotrcasteel/Aetherion/issues/175).
- Related: [ADR-0001](ADR-0001-in-process-modular-architecture.md), [game content contracts](../GAME-CONTENT-CONTRACTS.md).

## Context

Aetherion must support different games without engine changes for ordinary variations. A game may define stone as indestructible while another makes it mineable; it supplies its own visual materials, geometry, animation clips and audio. WyrmForge is the first reference game, not a dependency of the platform.

## Alternatives

- Hardcode game-specific rules/assets in the platform: convenient initially but defeats reuse.
- Arbitrary game scripts for every mechanism: flexible but weakens validation, predictable behavior and authoritative boundaries.
- Typed declarative definitions with explicit extension contracts for distinct behavior: separates normal configuration from deliberate logic changes.

## Decision

Use the third approach. Aetherion owns reusable mechanisms and interprets typed definitions; each game owns its content, configuration and game-specific systems. Supply versioned Game Definition and Content Pack contracts, validate content and compatibility before activation, and provide only relevant definitions to each engine. Content cannot bypass single state ownership or Kernel-mediated coordination. No hardcoded WyrmForge-specific behavior or assets in the platform. Prefer declarative values; genuinely different behavior uses a game-owned system or approved typed policy/extension contract. Physical and visual materials remain distinct and linked explicitly. Presentation cannot independently mutate authoritative simulation state.

## Consequences and validation

- Define identifiers, units, schemas, feature support, compatibility/versioning, overrides, validation errors and extension interfaces in subsequent preparation.
- Choose actual file formats and import/build pipeline after feasibility validation. No prescribed JSON/C# format or project layout yet.
- Prove reuse using two small test configurations on the same engine build: different material breakability, visual swaps preserving physical behavior, different models/animations using generic playback, and invalid content rejected. No second full game required.
- The illustrative stone policies do not change WyrmForge product requirements. Preserve genuine pixel-scale destructible terrain and first-playable scope.
- Documentation self-review only; no runtime validation performed. No production implementation or ChatGPT Work before P10.
