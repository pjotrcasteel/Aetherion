# P04.2 — Game content and configuration contracts

Status: owner requirement recorded in [issue #173](https://github.com/pjotrcasteel/Aetherion/issues/173); platform/game boundary and content-contract direction accepted on 2026-12-08 ([issue #175](https://github.com/pjotrcasteel/Aetherion/issues/175), [ADR-0002](decisions/ADR-0002-game-content-and-configuration.md)). Detailed design and implementation remain open.

## Owner requirement

Aetherion provides reusable mechanisms, including voxel behavior and fracture calculation, lighting and interpretation of normal and other material maps, animation playback and blending. A game provides its own textures, maps, models, objects, animation clips and other content, and defines game-specific physical and gameplay policy. For example, one game must be able to make a stone material indestructible while another makes it mineable without changing Aetherion. These examples do not approve a particular WyrmForge material rule, a new game, or changes to its existing pixel-scale voxel destruction requirement.

## Approved separation

| Layer | Responsibility |
| --- | --- |
| Aetherion | Generic simulation, validated interpretation of definitions, collision, forces, material failure, rendering and map semantics, animation playback/blending, audio and navigation mechanisms. No WyrmForge-specific content IDs or game rule branches. |
| Game rules/configuration | Material values and permitted operations, world/biome definitions, actor profiles, animation state graphs/transitions, game-specific mechanics and policies. |
| Game content | Texture/maps, geometry/models, rig/skeleton, animation clips, sound/music, object definitions and other authored assets. |

Physical material and visual material are separate concerns linked by explicit identifiers; a normal map affects shading, not collision or strength. Animation playback does not independently move an authoritative simulation body or apply damage. Any root motion or gameplay animation markers require explicit contracts with the authoritative owner. Engines communicate only through the Kernel; game-specific logic must not bypass ownership.

## Approved delivery direction; details pending

A versioned Game Definition / Content Pack contract supplies typed definitions and asset references to a host/content loader. The host validates compatibility, identifiers, references, required fields, ranges/units, asset metadata and supported features before activation. Engines receive only their relevant definitions via contracts, not game implementation objects. Immutable configuration snapshots and stable IDs are candidates; version/migration policy, override precedence, deterministic identity and checkpoint compatibility require design. Source data format (e.g. JSON, C# authored definitions, imported assets), packaging and build pipeline are not selected.

Prefer declarative values for ordinary variation. If a game needs genuinely different logic, use an explicit game-owned system or approved typed policy/extension contract rather than game-specific conditionals inside Aetherion. Avoid arbitrary code execution from content and preserve single authoritative ownership.

Illustrative material definitions (not real schema or balance):

| Definition | Game A | Game B |
| --- | --- | --- |
| Material ID | stone | stone |
| Breakable | false | true |
| Fracture resistance | not applicable | example 120 (units TBD) |
| Visual material | game-owned stone assets | game-owned stone assets |

Aetherion evaluates the same generic destruction mechanism with these different definitions; permission and physical resistance are distinct. All damage routes must respect the configured policy according to the eventual contract. Game B is hypothetical; Game A is not an approved WyrmForge design change.

## World generation material placement (approved direction)

[ADR-0003](decisions/ADR-0003-configurable-material-placement.md) records owner acceptance of generic terrain analysis and configurable Material Placement & Distribution within World Generation. Games define the material IDs and placement conditions; Aetherion determines where they apply. Rules can use volumetric surface orientation, slope, depth/exposure, geological strata, elevation, moisture, temperature and erosion-derived fields. Priority, variation and transitions are explicit configuration concerns. Initial generation supplies proposed voxel material assignments; Terrain owns committed voxel state. Runtime exposure after destruction must not automatically reapply surface placement rules. Exact predicates, conflict/default behavior, field definitions and formats remain open in P04.4/P04.6.

## Pending decisions and acceptance evidence

- P04.2/3: exact engine/game ownership of definitions and state, content loading/validation responsibility, game policies and allowed extension points.
- P04.4: public contract schemas, capability negotiation/versioning, identifiers, units, defaults, overrides, validation and error semantics.
- P04.6/7: voxel and material behavior, generation inputs, animation/physics and cross-engine consistency.
- P05: actual asset pipeline, runtime formats and measured feasibility.
- P08/P09: prove the same engine build can run two small test configurations with different stone-breakability behavior, swap assets without altering physical behavior, and use different animation clips/models without changing generic blending. Validate invalid content, stable identity, deterministic behavior and absence of game-specific engine dependencies. These are accepted validation directions; exact test design remains open and no tests have been executed.

No production implementation, new game, final file format or stack selection. No Work before P10.
