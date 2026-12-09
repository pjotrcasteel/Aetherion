# P05.2a — Verified isometric rendering foundation

Completed 2026-12-09. [PR #290](https://github.com/pjotrcasteel/Aetherion/pull/290) merged at 8a96457e26624377cc8b81315b10a3ded1848045; issue #289 closed, branch deleted. Exact final tested head `5ed74041f32f263850008e362fc89a6a6213bb17`. [Rendering 48294778511](https://github.com/pjotrcasteel/Aetherion/actions/runs/48294778511) and [shared runtime 48294778499](https://github.com/pjotrcasteel/Aetherion/actions/runs/48294778499) passed. Final evidence recorded in PR comment before merging tested code; this documentation-only follow-up avoids a redundant full benchmark.

## Reproducible evidence

| Run | Tested source | Evidence artifact |
| --- | --- | --- |
| [48292881271](https://github.com/pjotrcasteel/Aetherion/actions/runs/48292881271) | c30289e24b019029e12342455fd27ab0010a7159 | [16277713485](https://github.com/pjotrcasteel/Aetherion/actions/runs/48292881271/artifacts/16277713485) |
| [48293018410](https://github.com/pjotrcasteel/Aetherion/actions/runs/48293018410) | 9b951fad1b18d01c7cce67a5379fda125dbe2696 | [16277568785](https://github.com/pjotrcasteel/Aetherion/actions/runs/48293018410/artifacts/16277568785) |
| [48294778511](https://github.com/pjotrcasteel/Aetherion/actions/runs/48294778511) | 5ed74041f32f263850008e362fc89a6a6213bb17 | [16280815371](https://github.com/pjotrcasteel/Aetherion/actions/runs/48294778511/artifacts/16280815371) |

Downloaded archive SHA-256 values matched: first c69e83773eb44ae18ffd395d4bab57b4959f62723bdd864816a039d804eb4b75, second 74612539d54dd359603194a5c4ae0dcaf58388b3561531076149bb5d8428f0df, final 99c23317196f32df23fdffac4750245d275aa33b64111c7139e5c072d224d48f. First two runs' 16 screenshots matched pixel-for-pixel. Final archive source SHA verified. Local offline C# build on restored SDK 10.0.404 passed 27 assertions, zero warnings/errors; four source/project blob hashes matched final tested head (see PR comment). CI repeated 27 assertions, WASM publish and browser execution.

- Deterministic C# voxel fixture, camera projection/inverse, immutable world digest, exposed faces and byte-equivalent reversed batches. Both backends receive same geometry; one packed byte-array transfer per scene/camera change, not per face/frame.
- 12 ordinary pixel probes and 4 reversed-depth tests at two portrait layouts (390x844 DPR 1 and 360x800 DPR 2 CSS viewport; smaller canvas region). Touch tap and drag, resize and immutable world verified.
- Local recheck of final PNGs: WebGL canonical vs reversed entire image identical at both DPRs; Canvas negative control shows far amber, not near green. Controlled overlap only; not a proof of arbitrary occlusion.
- Separate C# 2x2 RGBA texture diagnostic on both Canvas/WebGL surfaces: 16x16 and 32x32 output, all 2560 pixels exactly equal to expected palette. This is nearest sampling API evidence, not textured forest rendering or approved art.
- 18 final raw timing windows (3 per backend/scene, 5s warmup and at least 15s measured), unchanged geometry revision and upload count. 54 windows across all runs. Browser Chromium 143.0.7499.4 / Linux x64 / ANGLE Vulkan SwiftShader software renderer. GPU timer extension present but not instrumented; GPU execution timing unavailable, not zero.

## Final comparison

Median of three per-window medians, milliseconds; p95 is median of per-window p95 values.

| Faces | Canvas p50 | WebGL p50 | Canvas p95 | WebGL p95 | C# preparation (single sample) |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 1228 | 16.7 | 16.7 | 33.4 | 16.7 | 4.9 |
| 12004 | 150 | 16.7 | 166.7 | 16.7 | 47.6 |
| 60972 | 750 | 16.7 | 766.7 | 33.3 | 229.5 |

Final WebGL long intervals >33.333ms: 0/2703, 4/2645, 80/2475 respectively. CPU submission median 0.2, 0.2, 17.8ms; one batched draw instead of per-face Canvas fill calls. Large geometry batch 8,779,968 bytes, upload 10.1ms in final sample (cumulative upload bytes 11,044,224). Do not add CPU submission to frame intervals or treat SwiftShader as physical GPU. Static geometry reused within timing windows; camera motion triggers full preparation/upload and is not included in sustained draw benchmark. Large preparation and transfer are important optimization risks for P05.2c. No release FPS claim or performance threshold. No physical GPU/mobile evidence, final renderer/asset decision, independent review or production implementation. Candidate WebGL for subsequent experimental visual work only; Canvas remains reference.
