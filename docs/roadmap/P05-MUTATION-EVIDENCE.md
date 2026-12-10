# P05.2c — Rendering mutation and scaling assessment

Status: technical evidence complete for bounded experiment; owner acceptance and merge pending. No P05.2d implementation, final stack selection or production authorization implied.

## Reproducible evidence

- Exact tested head: `e4fbeb65fbaa714e2d3322478bd0e1656048dd20`. [Rendering run 48417268921](https://github.com/pjotrcasteel/Aetherion/actions/runs/48417268921) and [runtime run 48417268957](https://github.com/pjotrcasteel/Aetherion/actions/runs/48417268957) passed.
- [Artifact 16340099502](https://github.com/pjotrcasteel/Aetherion/actions/runs/48417268921/artifacts/16340099502); archive SHA-256 `2e5a9cc26f8577edc51d98c35c1485f3d9c263057d4f551965a31a90db8be03d`. Downloaded archive and source-sha.txt matched exact head; 111 headless PASS assertions.
- Self-review independently decoded and compared 22 screenshot pairs from the archive, all RGB-pixel-identical: two portrait layouts (390×844, 360×800), four culling comparisons per layout, panned culling, full/local and combined impact, and four reference/direct packing comparisons. Actual rendered images, not generated artwork.
- Browser: desktop Chromium with SwiftShader software renderer; not physical hardware.

## Measured bounded workload

| Metric | Reference | Candidate | Reduction |
| --- | ---: | ---: | ---: |
| Candidate cells in face extraction | 61,543 | 3,293 | 94.65% |
| Terrain faces submitted, overview | 52,374 | 28,758 | 45.09% |
| Terrain faces submitted, close-up | 52,374 | 12,432 | 76.26% |
| Geometry payload, unculled patch | 10,089,408 B | 1,458,048 B | 85.55% |
| Geometry payload, combined culling and patch | 10,089,408 B | 695,040 B | 93.11% |
| Region descriptors rebuilt versus cold build | 196 | 6 | 96.94% |
| Full packing median headless allocations | 35,264,000 B | 10,090,352 B | 71.39% |
| Full packing median headless preparation | 37.6449 ms | 18.6116 ms | 50.56% |

Actual removed voxels: 2,630 (619 elevated stone, 2,011 ground/substrate). Second overlapping headless impact reused 191 of 196 region descriptors. Repeated impacts no-op; retained rock and distant occupancy verified. Region caches preserve prior immutable snapshot; one terrain draw, all sprite descriptors preserved. The direct packer retains the two-pass reference and matches byte/digest equality.

## Direct packing paired browser medians (ms)

Three alternating trials per implementation/condition at each portrait, same scene and camera. These are preparation timings, not frame intervals.

| Layout | Camera | Culling | Reference | Direct |
| --- | --- | --- | ---: | ---: |
| 390 | Overview | Off | 711.6 | 436.2 |
| 390 | Overview | On | 413.7999 | 264.2999 |
| 390 | Close-up | Off | 700.6 | 433.5 |
| 390 | Close-up | On | 186.0999 | 122.6 |
| 360 | Overview | Off | 720.7 | 447.4 |
| 360 | Overview | On | 427.0999 | 284.5999 |
| 360 | Close-up | Off | 716.1 | 439.7 |
| 360 | Close-up | On | 198.9999 | 144.5 |

Headless full packing: five alternating samples per implementation; allocation count covers current thread, not total process heap. Browser preparation reduction about 27–39%. Do not combine headless and browser timings as if measured on same hardware.

## Risks and negative evidence

- Unculled patch uses 10,485,760-byte reserved VBO, 2,823,936-byte scratch capacity and 5,647,872 bytes of internal GPU copies. External payload reduction is not total bandwidth or FPS gain.
- Actual single-shot C# mutation times in browser 476.3→427.8 ms (390), 489.7999→461 ms (360). Separate JS upload+draw submission timings 7.7→6.1 and 7.9→3.4 ms. These are not repeated end-to-end combat latency measurements. Large browser preparation/impact latency remains a risk.
- Existing static unculled forest frame windows (3×10 s per light condition, 3 s warmup) p50 33.3 ms unlit, 49.9 ms lit; p95 50–66.6 ms unlit, 50.1–83.3 ms lit; p99 up to 83.4 ms. Two draws unlit/three lit, 51,587 faces; GPU execution timing unavailable. No claim of stable 30/60 FPS or performance improvement versus earlier runner.
- Global occupancy copy, sort, digest, selection and visible projected vertex packing remain. Region cache is descriptor/bounds cache, not persistent packed chunk meshes. Further local packing, batching, world-space GPU projection or AOT require targeted evidence and scope approval.
- No physical device, thermal, resource-lifecycle/context recovery, collision, traversal, materials/hardness, structural collapse or debris simulation tested. No production runtime decision. Independent review unavailable; this is explicitly self-review.

## Recommendation and gate

Bounded P05.2c rendering feasibility objectives demonstrated: real pixel-sized voxel removal, equivalent local extraction, visible-face selection, buffer reuse and incremental upload. Retain optimized candidate and executable reference for the next experiment, subject to owner acceptance. Do not equate feasibility with shipping readiness. PR #296 and issue #295 remain open until owner acceptance and reviewed-head merge gate; do not begin P05.2d implementation without owner approval. Next proposed slice is native graphics integration using same C# presentation descriptors, Android/iOS hosts and bounded parity/resource-lifecycle tests; no new final backend commitment.
