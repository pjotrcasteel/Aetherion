# P05.1 runtime assessment and P05.2 rendering proposal

Status: provisional experimental runtime direction and P05.2a approved by owner 2026-12-09 ([issue #289](https://github.com/pjotrcasteel/Aetherion/issues/289)); P05.2b–e remain proposals. [Issue #287](https://github.com/pjotrcasteel/Aetherion/issues/287). P05 remains active; no final stack, new product scope, production implementation or ChatGPT Work before P10. All native and browser evidence below concerns a small synthetic integer-state workload, not WyrmForge gameplay.

## Runtime evidence and recommended experimental foundation

| Host | Verified result | Limitation |
| --- | --- | --- |
| Headless .NET 10 | 20/20 expected outcomes; recoverable offline local SDK | Local container not persistent; restore before new compilation |
| Browser IL/Jiterpreter | 60/60 in controlled comparison | Desktop Chromium, not actual mobile or deployed Pages |
| Browser AOT | 60/60; large workload 90.6 to 5.9 ms, 15.36x ratio; uncompressed publish 8.925 to 18.957 MB | CPU-only synthetic comparison; download, render and mobile costs not established |
| Android | 20/20 on x64 emulator, repeated final head; signed x64/ARM64 APK | ARM64 packaged, not executed; no physical device |
| iOS | 20/20 on ARM64 simulator, repeated final head | Simulator build only, not device build, physical execution or production signing |

Sources: [local](P05-LOCAL-EVIDENCE.md), [AOT](P05-AOT-EVIDENCE.md), [Android](P05-ANDROID-EVIDENCE.md), [iOS](P05-IOS-EVIDENCE.md). Final iOS run [48286091692](https://github.com/pjotrcasteel/Aetherion/actions/runs/48286091692) and [shared regression 48286091688](https://github.com/pjotrcasteel/Aetherion/actions/runs/48286091688) passed on exact head 8bc4ef705507ff6c011e4b0688f5e11abc0b6ed0; merged in 43cd90b9bb35edebeff4abb762bf58f309192650, issue #285 closed. Do not rank native and browser performance using different machines. Local Chromium navigation blocked by policy; existing accepted split uses assistant-side C# builds and GitHub browser verification. Actual Pages deployment, native device builds/runs, sustained thermal/power behavior, representative rendering, final renderer/runtime selection and independent review remain open.

Recommendation for experiments only: keep shared .NET 10 C# libraries with headless verification, Blazor WASM IL for rapid iteration and AOT as a measured CPU-heavy preview candidate; retain native .NET Android/iOS hosts for native graphics integration tests. No requirement to use Blazor components in the high-frequency rendering path. Reassess direct WASM hosting if the measured overhead warrants it. No duplicated simulation, no final runtime commitment.

## P05.2 objectives and constraints

Respect [Brand Bible](../identity/BRAND-BIBLE.md), [presentation boundaries](../architecture/decisions/ADR-0006-presentation-boundaries.md), [performance-first](../architecture/decisions/ADR-0013-performance-first.md), [Performance Observatory](../architecture/decisions/ADR-0047-performance-observatory-and-validation-workloads.md) and [adaptive profiles](../architecture/decisions/ADR-0048-adaptive-device-profiles-and-performance-budgets.md). Mystical Dark Fantasy: vivid magical forest, rich colors, coherent isometric depth, readable modern pixel art and expressive lighting. Portrait-first. Actual voxel edge equals one source artwork pixel at common world scale, not a physical display pixel; camera zoom, render scale, mesh batching and culling do not change authoritative voxel resolution. Visual quality settings cannot alter gameplay. All experiments disposable under experiments/, no reuse of prior game runtime. Rendering observes immutable committed fixture state and returns input intents; no production Kernel or engine coupling.

## Proposed bounded sequence

| Slice | Purpose and evidence |
| --- | --- |
| P05.2a | Browser rendering baseline: deterministic C# scene and camera/projection, reference Canvas 2D and batched WebGL 2 draw paths using identical face/sprite descriptors and materials. Confirm real rendered pixels, visible depth/occlusion, nearest-neighbor pixel identity, correct projection, resize and touch mapping; capture screenshots and frame timings. |
| P05.2b | Representative visual quality: layered trees/rocks/ruins, forest color, one emissive spell, ambient/directional shading, optional shadows and effects. Compare optional effects on/off with same underlying world and input trace. Evaluate composition on portrait view; owner visual review before treating assets/look as accepted. |
| P05.2c | Scaling and rendering mutations: visible-face batching, frustum culling, reused buffers and incremental dirty-region mesh uploads against simple baseline; fixture edit removes actual single voxels and updates visible geometry. P05.4 retains authoritative voxel storage/destruction/collision architecture experiments; no production physics here. |
| P05.2d | Native graphics integration: compare viable renderer backends (e.g. Android GLES/Vulkan and Apple Metal or a portable binding with demonstrated support) using same C# presentation descriptors, not necessarily identical shaders. Native simulator correctness and actual physical devices distinguished; test portrait touch, resource lifecycle, context loss/recovery, quality transitions. |
| P05.2e | Comparative assessment and shareable preview feasibility: verify static subpath assets and browser input; actual GitHub Pages deployment only with explicit authorization. Capture evidence and remaining device risks; propose renderer direction for review. |

Sequence can be shortened or adjusted with evidence and owner approval. Do not build multiple full engines. Start with one common scene and one focused renderer PR, no production implementation.

## P05.2a proposed experiment contract

- Deterministic C# fixture: genuine tiny integer-grid occupancy, exposed faces, few vertical blocks, tree/rock silhouettes and a small actor; no AI, physics, world generation, progression, HUD framework or final assets. Use synthetic artwork and provisional forest colors; no imagery or product art approval implied.
- C# owns fixture data, face extraction, projection/camera transforms, stable draw ordering and input-to-intent mapping. Canvas 2D reference draws projected polygons/sprites for controlled fixture; GPU candidate draws equivalent geometry using depth buffer, nearest textures, typed vertex/index/instance data and batched submissions. Painter-order limitations are measured rather than hidden. Compare canonical small scenes, geometry/digest, selected interior pixel probes (avoid antialiased edge equality), deterministic camera pans and occlusion. Browser adapter may handle browser events, requestAnimationFrame, resource upload, API calls and GLSL shader execution; no JS simulation, domain decisions, procedural scene generation or duplicated camera/geometry ownership. Narrow interop boundary, no call per voxel; record copies/bytes and call counts.
- Test fixed portrait CSS sizes 390x844 and 360x800, selected device pixel ratios, resize and pointer/touch cases; source-pixel scale preserved independently of display DPR. Fixtures with fixed increasing visible-face counts, e.g. 1k/10k/50k, diagnostic stress points only, not gameplay estimates or required production budgets. Record actual submitted counts. Compare both backends only for equivalent valid inputs/scene features; record unsupported features or context failure explicitly.
- Real headless Chromium rendering and screenshots in GitHub CI; report software vs hardware renderer, context capabilities, exact revision, viewport, build mode, warmup and repeated sample windows (e.g. 5 s warmup, 3 x 15 s capture). Collect frame interval p50/p95/p99, long-frame counts, C# preparation latency, JS submission time, upload bytes/calls, draw counts, memory indicators and GPU timings if supported; unavailable GPU timing is not zero. Do not infer physical-device FPS from CI, do not add overlapping timings. Provisional 60 FPS aspiration / stable 30 FPS fallback remain validation directions, not enforced release gates.
- Acceptance: same deterministic fixture/required geometry, actual browser rendering verified by nonblank screenshots and meaningful expected pixel probes; correct occlusion/projection and input-to-intent behavior; reproducible measurements including failures; no state mutation by presentation; shared runtime regression stays green. C# logic locally testable (restore toolchain as needed); browser execution on CI while local navigation is blocked. No required speedup claimed before evidence, and no physical-device approval from desktop output. Stop if rendering approach violates pixel-scale state or C# constraint.

## Why these candidates

[MDN WebGL best practices](https://developer.mozilla.org/en-US/docs/Web/API/WebGL_API/WebGL_best_practices) and [WebGL 2 instancing](https://developer.mozilla.org/en-US/docs/Web/API/WebGL2RenderingContext/drawElementsInstanced) support investigating batched GPU draws; [Microsoft .NET 10 JS interop](https://learn.microsoft.com/en-us/aspnet/core/blazor/javascript-interoperability/call-javascript-from-dotnet?view=aspnetcore-10.0) documents optimized byte-array interop. Canvas reference offers a deliberately simple control, not a production commitment. [Godot C# documentation](https://docs.godotengine.org/en/stable/tutorials/scripting/c_sharp/c_sharp_basics.html) says Godot 4 C# web export is unsupported; [MonoGame platform overview](https://docs.monogame.net/articles/getting_started/) lists Web as coming soon. This limits their suitability as a single already-proven browser/native host today, not their value as native candidates. No full framework rejected permanently. Recheck evolving support before any commitment. No dependency added.

## Owner review gate

Owner approved the provisional experimental runtime direction and P05.2a scope on 2026-12-09. P05.2a completed with [verified evidence](P05-RENDERING-EVIDENCE.md) and merged PR #290; subsequent slices remain proposals. Approval is not final stack selection, physical mobile acceptance, public deployment or P05 exit. P05.2b–e remain proposals. No production implementation or Work before P10. P05.2a controlled rendering benchmarks executed; independent review and physical-device performance remain outstanding. See the [bounded P05.2b proposal](P05-VISUAL-PROPOSAL.md) for the next owner approval.

## P05.2c technical assessment (2026-12-09)

[Verified P05.2c mutation and scaling evidence](P05-MUTATION-EVIDENCE.md): bounded objectives demonstrated; owner acceptance and merge pending. No physical-device performance or final renderer decision. P05.2d remains proposed.

## P05.2d native graphics evidence and remaining gate (2026-12-11)

[PR #298](https://github.com/pjotrcasteel/Aetherion/pull/298): all four CI checks passed at `6a2713b834dd0d9665450e5e00635a754099c4b4`. Native iOS [run 48672225963](https://github.com/pjotrcasteel/Aetherion/actions/runs/48672225963) and [artifact 16469480820](https://github.com/pjotrcasteel/Aetherion/actions/runs/48672225963/artifacts/16469480820) independently checked. Same shared geometry and prepared atlas as Android; exact native depth reversal, repeated render, resource recreation and quality restoration on each backend. Android uses actual emulator touch and context recreation, iOS has a preview gesture but no automated touch evidence; cold process relaunch test pending, not equivalent to OS suspension. Actual device performance, continuous native rendering, thermal behavior and independent review remain open; no cross-runner FPS comparison. Static browser subpath/input feasibility already exercised by browser CI; actual Pages deployment requires authorization. No final backend choice or P05 exit yet.


## P05.2e — Comparative assessment (2026-12-12)

Owner accepted P05.2d and progression towards P05.3. [PR #298](https://github.com/pjotrcasteel/Aetherion/pull/298) merged as `b52d7414ab965235e95a3542889c5bffbf9daa77`, issue #297 closed, branch deleted. Exact tested head `7eaa84b11b8a0e1f847b1a5e394732813d98cc7f`, identical merge tree. All four checks passed: [iOS 48903700258](https://github.com/pjotrcasteel/Aetherion/actions/runs/48903700258), [Android 48903700406](https://github.com/pjotrcasteel/Aetherion/actions/runs/48903700406), [browser 48903700350](https://github.com/pjotrcasteel/Aetherion/actions/runs/48903700350), [runtime 48903700248](https://github.com/pjotrcasteel/Aetherion/actions/runs/48903700248). 117 headless assertions. iOS artifact 16584834861, SHA256 b0457edcdcfa7cd58794317be0b15d15c7d1f2051df87cc0bcd154c957677323; nine exact cold-relaunch frame comparisons and real screen checks. See final PR evidence comment. Independent review unavailable, self-review and server merge gate used.

| Candidate | Verified evidence | Limitations |
| --- | --- | --- |
| Canvas 2D reference | Same C# geometry, portrait input, negative depth control | Painter ordering and high face-count cost |
| WebGL 2 | Depth, textures, lighting, local mutation/culling/packing; actual static HTTP /Aetherion/ and touch/resize | Desktop software renderer, substantial mutation latency; no public Pages deployment |
| Android GLES | Shared 51,584-face grove, 174 sprites, nearest textures, cosmetic lighting and context reconstruction | x64 emulator; ARM64 packaged not physically run |
| iOS Metal | Shared geometry/atlas, depth reversal, lighting toggle, exact resource recreation and cold process relaunch | ARM64 simulator/offscreen diagnostic, not continuous gameplay renderer |

Retain .NET 10 shared C# and these backend candidates for experiments; no final production commitment or FPS ranking across unlike runners. Actual physical-device, thermal/sustained performance, iOS automated touch and suspension/resumption explicitly deferred by owner to P05.9 (or earlier if blocker); public Pages deployment separately authorized only. Comparative feasibility record complete for bounded experiment, not final technology selection. P05.3 now authorized: [issue #299](https://github.com/pjotrcasteel/Aetherion/issues/299). No production code/Work until explicit P10.
