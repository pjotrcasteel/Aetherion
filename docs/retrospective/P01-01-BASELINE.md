# P01.1 — Source baseline and architecture foundations

Status: first retrospective slice, not final P01 acceptance. Historical repositories are read-only references.

## Reproducible scope

| Version | Repository | Pinned main SHA | Tracked files | C# | JavaScript modules |
| --- | --- | --- | ---: | ---: | ---: |
| V1 | [Wyrmforge](https://github.com/pjotrcasteel/Wyrmforge/tree/2b401722164b2d34a0ee4388869d64555e1306c8) | `2b401722164b2d34a0ee4388869d64555e1306c8` | 11,406 | 723 .cs | 147 .js + 144 .mjs |
| V2 | [Wyrmforge-V2](https://github.com/pjotrcasteel/Wyrmforge-V2/tree/a2d7713f91d046d374734ce638c297db8be086ad) | `a2d7713f91d046d374734ce638c297db8be086ad` | 495 | 0 .cs | 403 .mjs |

Counts are tracked Git tree blobs by extension, including tests/tools/assets where applicable, not runtime LOC or quality measures. Both recursive tree responses reported truncated=false. V1 contains thousands of art assets; no need to download the entire asset history for source review. Neither historical project was modified. Current investigation reads representative source and historical documentation; no full import graph, test execution, game session or device benchmark has been performed.

## Confirmed technical findings

### R01 — V1 had C# authority, not a pure JS game
[Solution](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/Wyrmforge.slnx) contains Domain, Application, Infrastructure, Bootstrap, Web Presentation, BalanceLab and two test projects. [Web project](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/src/Wyrmforge.Presentation.Web/Wyrmforge.Presentation.Web.csproj) uses Blazor WebAssembly and references Application and Bootstrap. [RunSimulation](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/src/Wyrmforge.Application/Runs/Simulation/RunSimulation.cs) stores map, player, enemies, projectiles, progression, spells, loot, extraction and lighting-related state in one partial class. [arena.js](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/src/Wyrmforge.Presentation.Web/wwwroot/js/arena.js) imports many presentation, effects, input, terrain and diagnostics modules; its GPU initialization preserves a Canvas fallback.

Lesson: preserve the distinction between simulation authority and presentation, but do not replicate a broad state-owning simulation class or a feature-heavy presentation entry point. Prove engine ownership and contract substitution in P04/P08. The existence of partial classes is not itself a defect; their responsibility concentration is the risk.

### R02 — V2's browser-first implementation became the actual runtime
The full pinned tree has no C# files. [V2 CI](https://github.com/pjotrcasteel/Wyrmforge-V2/blob/a2d7713f91d046d374734ce638c297db8be086ad/.github/workflows/pages.yml) builds around Node 22, JS tests, syntax checks, GLSL compilation and Pages artifacts. The packaging check explicitly verifies that Play Hunt loads external-terrain-lab.mjs. [Host imports](https://github.com/pjotrcasteel/Wyrmforge-V2/blob/a2d7713f91d046d374734ce638c297db8be086ad/external-terrain-lab.mjs#L1-L115) confirm the same module combines concrete generation, rendering, fluid, terrain, movement, lighting, game and diagnostic imports.

This supports a technical mechanism for drift: the lab/deployment path became a gameplay path and CI rewarded that stack. The owner considers the JS engine implementation unacceptable. We have not yet audited the original technology decision chronology or whether earlier explicit C# instructions were present at the time V2 began. Do not invent a root cause or condemn JS as inherently incapable.

Prevention: approve language/toolchain and separation of experimental hosts from runtime early; use positive and negative architecture checks before production code. A diagnostic spike cannot silently become the platform.

### R03 — V2 intended replaceability, but implementation enforcement was incomplete
[ADR-0001](https://github.com/pjotrcasteel/Wyrmforge-V2/blob/a2d7713f91d046d374734ce638c297db8be086ad/docs/architecture/ADR-0001-replaceable-engines.md) specifies stable versioned contracts, composition, owned state, bounded work and substitution. [Engine runtime](https://github.com/pjotrcasteel/Wyrmforge-V2/blob/a2d7713f91d046d374734ce638c297db8be086ad/src/engine-runtime.mjs) implements start/stop/dispose, terrain subscriptions and startup rollback. It has a fixed engine-kind list, hardcoded terrain consumers, terrain required, and returns concrete registered objects from get(kind). It is not a general mediation boundary.

[Woodland objects](https://github.com/pjotrcasteel/Wyrmforge-V2/blob/a2d7713f91d046d374734ce638c297db8be086ad/src/hunt-woodland-objects.mjs#L1-L38) imports actor shape constants directly from terrain-actor.mjs. [Hunt runtime](https://github.com/pjotrcasteel/Wyrmforge-V2/blob/a2d7713f91d046d374734ce638c297db8be086ad/src/hunt-play-runtime.mjs) imports terrain actor functions and accepts a concrete objects-shaped collaborator. These are source-observed examples of implementation dependence, not proof every V2 module is coupled. [Dependency audit](https://github.com/pjotrcasteel/Wyrmforge-V2/blob/a2d7713f91d046d374734ce638c297db8be086ad/scripts/audit-v2-dependencies.mjs) checks repository isolation, V1 avoidance and local references; it is not an engine ownership gate.

[Historical coupling review](https://github.com/pjotrcasteel/Wyrmforge-V2/blob/a2d7713f91d046d374734ce638c297db8be086ad/docs/ENGINE-COUPLING-REVIEW.md) at 4000e4a reported 148 runtime modules / 214 edges / no cycles, yet described duplicate presentation palettes, shader ABI coupling, host responsibilities and structural support semantics. Those counts and findings describe its historical baseline; current status must be rechecked per engine. No cycles does not mean loose coupling.

Prevention: central orchestration without domain ownership; no implementation object escape via registry/service locator; explicit cross-engine contracts; prove replacement with unrelated engines absent, not merely a green import-cycle audit.

### R04 — V1 had governance and evidence rules already
[V1 AGENTS](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/AGENTS.md) requires canonical design, one engine per responsibility, C# gameplay authority, frequent remote checkpoints and real mobile visual gates. [October consolidation audit](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/docs/engineering/engine-consolidation-audit-2026-10-29.md) records parallel demos/fallbacks, staged migration and multiple active workstreams. It warns against treating isolated CI as device acceptance. V2 [ADR-0001](https://github.com/pjotrcasteel/Wyrmforge-V2/blob/a2d7713f91d046d374734ce638c297db8be086ad/docs/architecture/ADR-0001-replaceable-engines.md) similarly specifies substitution and lifecycle tests.

Lesson: documentation alone is not enforcement; do not assume past documented approvals were implemented. Preserve a single roadmap and repository checkpoints; implement executable gates and small integrated evidence slices. Avoid simultaneous competing implementation paths unless a bounded experiment has an exit criterion.

## Product concepts worth revisiting (historical, not Aetherion approval)
- V1 [canonical vision](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/docs/canon/vision-and-story.md) describes pixel-first mobile 2.5D Gothic dark fantasy; low-control combat, readable danger, exploration, progression and spellcraft. Its historic loop is preparation → Hunt → combat and temporary power → choices/discovery → extraction → persistent research/upgrades.
- V1 has different progression modes (ordinary Hunts, ranked expedition, arena, Eternal Hunt); do not inherit all modes automatically. Historical mood/art rules are useful inputs but require owner discussion.
- V2 [world target](https://github.com/pjotrcasteel/Wyrmforge-V2/blob/a2d7713f91d046d374734ce638c297db8be086ad/docs/WYRMFORGE-HUNT-WORLD-TARGET.md) distinguishes volumetric terrain from 2.5D presentation; seeded geography, connected expeditions, meaningful exploration, destructible objects and extraction. Diagnostic arenas are not target world scale.
- Potential design tension: V1's October pixel-first runtime restriction and V2's volumetric terrain are not identical architectural requirements. Separate simulation dimensionality from visual identity; settle the future target with the owner in P02/P04.
- V2's useful technical ideas include versioned terrain edits, epochs/revisions, bounded worker workloads, independent fluid solver, snapshots and physical device evidence. Their actual behavior and implementation gaps are next-slice audit subjects, not acceptance claims.

## Remaining work / suggested P01 slices
- P01.2: engine-by-engine source review across both versions; inventory authorities, coupling and representative call chains; map test coverage and failure paths, including terrain, physics, world generation, streaming, fluids, objects, AI, gameplay, rendering, lighting, materials, animation, audio and persistence.
- P01.3: product requirements and history — reconstruct canonical versus obsolete desires, owner-approved/unfinished/rejected features, actual gameplay loops, and technology decision history. Compare documentation with source and linked PR evidence.
- P01.4: verification and synthesis — review historical CI/device/performance evidence against pinned revisions; distinguish actual runs from intended tests, identify blockers and unknowns, consolidate lessons and owner questions. If execution/device access is unavailable, state that explicitly. Obtain owner retrospective acceptance before P02.

Only P01.1 is covered here. The remaining P01 work is authorized in principle by the owner's request to start P01; no later phase or production coding is authorized.
