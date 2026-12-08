# ADR-0026 — Geological and ecological distribution

- Status: Accepted architectural direction (P04.6.4), 2026-12-08.
- Owner approval: [issue #223](https://github.com/pjotrcasteel/Aetherion/issues/223).
- Related: [ADR-0002](ADR-0002-game-content-and-configuration.md), [ADR-0003](ADR-0003-configurable-material-placement.md), [ADR-0023](ADR-0023-layered-hybrid-world-generation.md), [ADR-0024](ADR-0024-multiscale-landform-generation.md), [ADR-0025](ADR-0025-environmental-fields-and-biome-transitions.md), [terrain research](../../product/TERRAIN-GENERATION-REFERENCES.md).

## Decision

Accept condition-based placement, weighted distribution and natural clustering for initial geological/ecological generation. Eligibility constraints determine where a feature may occur; configurable suitability weights guide variation among eligible placements. Spatially correlated distributions allow ore veins, plant colonies, forests, clearings and other coherent features instead of uniformly independent random placement. These examples are illustrative, not an approved content catalog, spawn probabilities or numeric balance.

Aetherion supplies reusable placement mechanisms, spatial queries and evaluation. WyrmForge provides material and object definitions, geological placement conditions, habitat/encounter requirements and distribution intent. Conditions may include depth, host material, strata, surface orientation, exposure, moisture, temperature, light availability, fertility, custom influence, space and support. Do not hardcode game-specific material names, creatures or school rules. Keep material distribution distinct from resource reward provenance and game encounter authority.

## Determinism and constraints

Seeded generation of initial features must be reproducible for equivalent versioned inputs, independent of chunk request/load order. Candidate techniques include stable feature keys, coordinate-derived random streams, shared regional feature planning and explicit deterministic conflict priorities. Resolve overlaps and cross-boundary features without duplication or dependence on execution order. Exact precedence, default behavior, candidate sampling, weights and bounded repair/rejection policies remain open. Preserve mandatory reachability, progression constraints, valid support/occupancy and actual 1:1 voxel terrain.

Initial generation does not reapply placement rules over changed terrain, respawn collected materials or override authoritative runtime entities. Runtime growth, migration, spawning or ecological simulation require explicit owner contracts and game approval; none is newly authorized here. Terrain and Entity retain their approved state ownership.

## Reference research and validation

Owner suggested Minecraft as an additional reference. Public Bedrock creator documentation describes reusable features and placement rules, biome filtering and scatter/placement passes. Java Edition release notes and community technical documentation describe depth-dependent ore veins and noise-based spatial variation. Community documentation also notes possible chunk-order-dependent feature conflicts; Aetherion must not inherit that limitation. See linked research note for sources. WorldPainter and World Machine remain references. No Minecraft code/assets, proprietary implementation or dependency adopted; no exact algorithms chosen.

- P05 candidates: compare baseline independent placement against clustered/field-based placement, depth and surface rule evaluation, conflict resolution across adjacent chunks, equivalent outputs under varied loading/job order, bounded memory and runtime cost, visual coherence and meaningful exploration. Verify required route/encounter and material provenance constraints.
- Next P04.6.5 addresses authored landmarks, route constraints and validation. Exact content schemas, placement algorithms and budgets remain open. No runtime evidence or independent review; documentation self-review only. No production implementation or ChatGPT Work before P10.
