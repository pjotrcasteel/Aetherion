# Terrain generation references — research note

Status: owner-suggested research direction, 2026-12-06; reaffirmed as high-priority research for approved V08.37 hybrid procedural world generation. Public documentation inspected; no source-code audit, hands-on tool experiment, dependency selection or implementation approval.

## WorldPainter

[Concepts](https://www.worldpainter.net/trac/wiki/Manual/Concepts) describes a compact world recipe: per-coordinate elevation, terrain, water level and layers, converted to Minecraft blocks on export. [Custom brushes](https://www.worldpainter.net/trac/wiki/CustomBrushes) use grayscale imagery to control landform shapes. [Scripting API](https://www.worldpainter.net/trac/wiki/Scripting/API) supports applying maps/layers with filters, including slope. [Populate](https://www.worldpainter.net/trac/wiki/Populate) explains density-dependent vegetation layers.

Candidate lesson: separate designer intent (landforms, paths, landmark locations and material/vegetation distributions) from generated physical terrain. A reusable recipe with parameterized shapes and masks may express the handcrafted feel without requiring a fixed map or a full editor. WorldPainter is primarily an interactive authoring tool; its Java implementation and Minecraft export model are not selected for Aetherion.

## World Machine

[Introduction](https://help.world-machine.com/topic/chapter-1-an-introduction-to-world-machine/) describes procedural device networks. [Layout Generator](https://help.world-machine.com/topic/layout-generator/) combines authored shapes and masks with procedural processing. [Erosion](https://help.world-machine.com/topic/device-erosion/) describes water-driven erosion and outputs representing flow, wear, sediment deposition and soil. [Select Height](https://help.world-machine.com/topic/device-heightselector/) derives elevation masks. These documented capabilities are reference ideas, not a reconstruction of proprietary algorithms.

Candidate lesson: build a coherent large-scale landform, add varied relief, then use selective weathering and terrain-derived distributions to make slopes, ridges and valleys read naturally. Place vegetation and resources according to environmental conditions, not independent uniform randomness. Evaluate erosion cost; simplified or offline-derived patterns may be preferable for mobile runtime generation.

## Approved product direction (V08.37)

V08.37 approved with explicit owner priority: hybrid procedural world generation is a core product quality. Natural landforms, vegetation, geologically coherent resources, creature habitats and branching Hunt routes vary procedurally; authored building blocks give ruins, landmarks and boss arenas recognizable identity with variable placement or terrain. First playable Fire Hunt preserves forest entry, increasing volcanic influence, safe gate, mandatory Bell Warden before Ashfang, optional The Reliquary and guaranteed required reachability. WorldPainter and World Machine are explicit high-priority research references for P04/P05. Exact feature depth, algorithms, representation, parameters and performance thresholds remain open; no external dependency, architecture or phase advancement. This raises the research priority without selecting a method or advancing P02. See [product vision](PRODUCT-VISION.md).

## Continuous biome transitions (V08.38 approved)

V08.38 approved: continuous biome transitions through gradually increasing archetype influence across a coherent landscape, from the forest entry toward the Wyrm domain. Influence affects terrain/geology, temperature and vegetation, water/lava and hazards, creature habitats, materials, atmosphere, lighting and ambient audio. Fire Tier I is the first application; the philosophy extends to all six schools later. Illustrative stages are not fixed zones. Preserve hybrid procedural variation, safe gate and mandatory progression reachability. Exact influence profiles, generation fields, feature depth and performance thresholds remain open. No scope or phase expansion. Investigate candidate smooth influence fields and terrain-derived distributions in the authorized P04/P05 research; no fixed distance formula, zone count, algorithm or simulation architecture selected. See [product vision](PRODUCT-VISION.md).

## Proposed investigation for Aetherion

- Begin with approved hybrid procedural Fire Hunt intent: recognizable forest-path entry, meaningful branching routes, increasing volcanic influence, volcano ascent and final Wyrm. Preserve rare encounter and one gate before miniboss and Wyrm. A layout recipe may express required landmarks and traversable corridors.
- Candidate generation fields: elevation, slope, archetype influence, surface material, moisture/drainage and vegetation/resource density. Derive a smooth regional transition using route progression and geography; no prescribed distance formula. Treat generated fields as recipe inputs/outputs, not shared mutable state or a final engine contract.
- Candidate landform pipeline: coarse terrain shapes and ridges; multiscale detail; selective weathering/erosion; spatial masks for materials and vegetation; landmarks, resources and encounters; validate terrain and actual traversal together. Actual ordering and iterative constraints need experimentation. Do not flatten all interesting slopes into generic paths or let erosion destroy required progression.
- Heightfields may efficiently describe initial surface relief but cannot alone represent arbitrary overhangs, tunnels or volumetric destruction. Investigate a conversion or other representation compatible with the approved physical-world experience; do not make a heightfield the mandated runtime terrain store.
- Geological preprocessing differs from live fire, fluids, destruction and structural simulation. Do not run costly geological erosion continuously merely to make the terrain appear natural.
- P04/P05 candidates: compare simple multi-scale noise versus shaped/masked terrain and lightweight erosion; evaluate route constraints, seed reproducibility, generation latency, memory, mobile/browser feasibility and physical interactions. Compare several Fire maps for meaningful diversity, coherent geography and perceived handcrafted quality; no numeric thresholds selected.
- Preserve C# implementation, World Kernel mediation and independent engine state ownership. Neither product is a runtime dependency; no code or assets imported, no licenses assessed. If later reuse is proposed, review licensing, compatibility and benchmarks first. No mandatory visual node editor, commercial tool purchase or architecture choice.

Return to [product vision](PRODUCT-VISION.md) for approved gameplay scope. Research during P04/P05 remains subject to phase authorization.
