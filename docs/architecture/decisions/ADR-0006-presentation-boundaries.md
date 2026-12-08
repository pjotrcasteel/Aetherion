# ADR-0006 — Presentation responsibility boundaries

- Status: Accepted architectural direction (P04.2.4), 2026-12-08.
- Owner approval: [issue #183](https://github.com/pjotrcasteel/Aetherion/issues/183).
- Related: [ADR-0001](ADR-0001-in-process-modular-architecture.md), [ADR-0002](ADR-0002-game-content-and-configuration.md), [ADR-0004](ADR-0004-world-simulation-boundaries.md), [ADR-0005](ADR-0005-intelligence-interaction-boundaries.md), [Brand Bible](../../identity/BRAND-BIBLE.md).

## Context

The platform must provide reusable presentation mechanisms while games own their content and identity. WyrmForge requires modern pixel art, genuinely destructible pixel-scale voxels, atmospheric lighting, Gothic Mystical UI and immersive epic audio. Simulation must remain correct independent of presentation and device quality.

## Alternatives

- Couple gameplay execution to rendering, animation playback and audio: convenient for effects but undermines headless testing and authoritative state.
- Build unique presentation mechanisms for each game: duplicates reusable capabilities.
- Separate reusable presentation responsibilities consuming authoritative simulation outputs, with game-defined assets and profiles.

## Decision

Accept the third approach.

| Responsibility | Aetherion mechanism | Game-provided definitions/assets |
| --- | --- | --- |
| Rendering | Camera, projection, geometry rendering, shaders and visibility | Models, sprites and textures; game presentation settings |
| Lighting | Light calculation, shadows, emission and reflections | Visual material maps and light profiles |
| Animation | Playback, blending, transitions and layering | Clips, rigs where applicable and animation profiles |
| VFX | Particles, trails, emitters and visual effects | Effect definitions and artwork |
| Audio | Spatial audio, mixing, playback and musical transitions | Music, sound assets and audio profiles |
| UI | Layout, widgets, interaction and state presentation | HUD and screen definitions, fonts and styling |

These are logical responsibilities, not six mandatory projects. Material-map interpretation is a presentation mechanism; maps do not automatically define physical collision, strength or damage. Albedo, normal, roughness, emissive, height and metallic maps are illustrative candidates, not a mandatory map set. Animation mixing should support combining compatible motions where feasible; exact sprite/model formats and layer techniques require P05 validation.

Simulation is the source of truth. Terrain owns voxel changes; physical motion and structural outcomes come from simulation; game-specific combat and magic systems determine their outcomes, subject to subsequent ownership design. Presentation observes committed state/events, may maintain local presentation state, and submits intent through the Kernel. It never directly mutates authoritative simulation state. Animation and audio completion, rendering visibility or effect quality must not independently determine gameplay outcomes. Simulation hearing remains separate from playback. Any gameplay timing or root-motion semantics require explicit authoritative contracts.

The first playable must be testable headlessly without graphics/audio. Presentation quality can scale on mobile (e.g. optional particle density, reflections or shadow complexity) without changing gameplay, physical collision, destruction or the 1:1 source-pixel voxel requirement. Audio remains a core experience quality, not deferred polish. The approved visual direction remains conditional on measured feasibility.

## Consequences and validation

- Exact runtime, renderer, shader/material-map support, animation formats, audio pipeline, UI framework, state/output contracts and budgets remain open.
- Later verification should compare authoritative results for identical controlled simulation inputs with presentation enabled/disabled or different quality settings, including damage, collision and terrain changes; evaluate compatible animation layering and representative mobile visual/audio workloads. Test design, device criteria and executed evidence remain pending.
- No new gameplay, asset selections, technology or production implementation approved. Documentation self-review only; no runtime validation performed. No ChatGPT Work before P10.
