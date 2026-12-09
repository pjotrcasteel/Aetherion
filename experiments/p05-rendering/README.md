# P05.2a rendering foundation

[Issue #289](https://github.com/pjotrcasteel/Aetherion/issues/289). Owner approved the bounded experiment and provisional runtime direction. Disposable C# scene, camera, face extraction and immutable fixture; Canvas 2D painter-order reference and WebGL 2 depth-tested batch consume identical packed vertex data. One transfer/upload per scene or camera change; no C#→JS call per face or animation frame. Browser handles only graphics, viewport, timing and pointer transport; input mapping is C#. No authoritative state mutation. Each integer cell corresponds to one source-artwork voxel, not a physical display pixel; camera fitting/DPR affects projection only. Solid-color materials and simple synthetic voxel trees/actor/rock are diagnostic placeholders, not approved assets. Textured sprites, nearest texture sampling and lighting remain later work; this first iteration tests exact interior material color at two DPRs, not texture filtering. Canvas uses approximate painter order; canonical overlap proves controlled occlusion, not arbitrary geometry correctness.

Run `dotnet run --project Checks -c Release` from this folder; `dotnet publish Browser -c Release -o publish`. CI serves the result under /Aetherion/ in actual desktop Chromium; no public deployment. The browser test checks three interior colors and background for two backends, two portrait layouts/DPRs, touch, drag and resize, captures screenshots and collects three alternating 5s warmup/15s windows per backend at three actual face counts. GPU candidate deliberately uses SwiftShader for reproducible CI availability; this is software rendering and not GPU or phone performance. Report frame intervals and CPU submission separately; GPU timing unavailable/not instrumented. Preserve raw intervals/spikes, upload bytes and draw counts. No production code, final renderer selection or Work before P10. Local C# build uses restored SDK; browser CI is required due to accepted local policy restriction. Do not claim validation until actual checks pass.

## Strengthened acceptance

Canonical face submission can be reversed by C# without changing world identity; Canvas negative control must show the farther amber cube, WebGL depth must still show green. Separate 2x2 opaque C# texture on diagnostic Canvas/WebGL surfaces checks every upscaled output pixel at DPR 1 and 2, not textured forest rendering. No final art or shader material pipeline approved.

## P05.2b visual experiment

Use Enchanted grove for a fixed portrait C# clearing with volumetric terrain, trees, rocks, ruin and mage. WebGL visual path adds one nearest-filtered 4x4 RGBA material multiplier texture with C# per-face texel-center UV; optional directional/ambient presentation shading and approximate local Fire lighting plus depth-tested cosmetic flame (eight C# frames). No actual shadow map, volumetric rays, fluid or reflection yet. The optional effect pass does not alter world/geometry or rebuild/upload the mesh. The visual verification preserves P05.2a checks, captures actual off/on screenshots, eight-frame GIF and controlled motion, validates canonical texture colors and compares raw frame windows. Software renderer only, no physical-device claim. Owner reviews actual look before merge.

## Historical artwork refinement

The grove uses six nearest-resampled live tree crops from the V2 tree atlas (see Browser/wwwroot/art/PROVENANCE.md). C# supplies crop, target dimensions and root anchors; the browser adapter prepares a texture once on startup, not per frame. Prepared pixels use the common source-pixel scale. The temporary mage is still hand-authored fixture art; V1's eight-direction mage sheets are candidates for later art work, not imported here. Ground color patches and irregular object placement improve composition without changing voxel resolution. Actual browser captures and owner acceptance remain required.

## Wider, finer forest experiment

224×224 occupied unit floor; larger scene, finer tree artwork crops at common voxel scale and wider camera framing. Four vegetation crop families from V1 replace decorative voxel grass/flowers. C# derives a deterministic single-channel approximate tree ground shade map from tree anchors; the optional material shader samples it and applies world-anchored dappled lighting. No extra draw per tree, no physical shadows or gameplay effects. Off/on uses identical world and geometry. No physical-device performance claim.

## Composition polish

Smaller understory crops, coherent per-voxel grass/dirt blending with sparse grain, clustered planting and less symmetric tree positions. Optional ground shade now includes a contact component and reconstructs terrain sample position from projected depth; slight world-anchored haze remains cosmetic, not volumetric simulation. Same voxel resolution, sprite batch and optional effects boundary. No physical-device claim.

## Final path and placement refinement

Decorative sprites are selected after all elevated stone occupancy is available. The fixture rejects both size-aware footprint proximity and conservative projected artwork bounds intersecting stone, with existing tree clearance and mage clearance. Trail colors use deterministic coherent grass intrusions and a narrow edge transition while preserving the dirt core. This changes neither voxel occupancy resolution nor rendering passes. Headless checks cover overlap rejection, valid placement and edge/core/outer grass coverage. Actual portrait evidence still requires visual review.

## P05.2c — First terrain mutation baseline

Damage lab uses a separate fixed 37×37×8 substrate under the accepted forest surface. Impact removes actual individual occupied cells within a bounded ellipsoidal crater; decorative sprites whose ground is removed are removed, while actor/tree consequences are out of scope. A full reference extraction and a dirty-cell extraction must produce byte-identical geometry and actual browser pixels. The dirty set includes removed cells and negative-axis neighbors, including across nominal region boundaries. State clone, sort, digest, vertex packing and GPU upload still rebuild globally. Candidate-cell counts are not end-to-end speedup claims. CI captures actual before/reference/after/lit images, exact removal and upload counts, and repeat no-op invariance. Later slices must measure chunk culling, reused buffers and dirty GPU uploads before P05.2c acceptance. No collision/physics or production implementation.

Rock impact refinement: same fixed diagnostic impact now extends above ground to carve the adjacent rock and soil. Counts distinguish elevated stone from ground in this fixture; this is not a material-resistance algorithm. Full and localized paths must match including exact stone counts, retained rock cells and pixel equivalence. Actual matching close-up camera captures accompany the overview. No structural collapse or debris simulation.
