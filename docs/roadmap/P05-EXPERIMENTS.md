# P05 — Technology and experiments

Status: P05 entry authorized, detailed experiment sequence proposed, 2026-12-08. [Owner approval #275](https://github.com/pjotrcasteel/Aetherion/issues/275). P04 design direction approved; P05 must supply real evidence rather than treating design choices as measured results.

## Constraints

C# engine implementation; World Kernel-only inter-engine coordination; singular authoritative state; independent presentation/headless simulation; genuine 1:1 source-pixel destructible voxel semantics; mobile-first portrait, shareable GitHub Pages preview subject to feasibility; approved Fire Tier I scope unchanged. No mandatory production reuse of experiment code, final technology selection, production implementation or ChatGPT Work before P10. Experiments are isolated from production code, handled jointly, bounded and individually reviewed. If a candidate conflicts with a non-negotiable, stop and surface the tradeoff.

## Proposed risk-driven sequence

| Experiment | Evidence to obtain |
| --- | --- |
| P05.1 Runtime | C# simulation executed headlessly and under a static browser host; viable intended native mobile runtime path, actual platform limitations and reproducible builds. |
| P05.2 Rendering | Representative portrait isometric pixel art, lighting and input/presentation feasibility; actual device evidence. |
| P05.3 World Kernel | Typed routing, batching, ownership, substitution and bounded scheduling overhead against simple baselines. |
| P05.4 Voxel architecture | Pixel-scale occupancy and mutation, meshing, collision, storage and resource scaling. |
| P05.5 World generation | Seed reproducibility, natural-looking terrain, mandatory route reachability, repair and streaming. |
| P05.6 Physical simulation | Representative destruction, collapse, traversal, fluid and environmental interactions with bounded costs; no scope expansion. |
| P05.7 Creature intelligence | Natural behavior and relevance-based workload control, correctness and measured overhead. |
| P05.8 Persistence | Coherent checkpoints, interrupted writes, repeatable reward settlement, retention and restore costs. |
| P05.9 Combined performance | Sustained representative combined workloads on native iOS and Android, physical-device measurements, adaptive presentation performance, lifecycle and repeatable evidence. Browser evidence is secondary.  |

Sequence and groupings may change with evidence and explicit owner review. Earlier prototypes do not establish later feasibility.

## First bounded experiment proposal: P05.1

Prove that a small, presentation-independent C# simulation can execute with the same versioned scenario and required outcomes in a headless host and a static-host-compatible browser build. Investigate candidate native mobile host compatibility without promising identical browser/native features. Use a minimal deterministic test workload rather than game features: fixed-step movement/state update, seeded inputs, state digest and elapsed workload timings. Keep experimental code isolated and avoid a JavaScript simulation fallback. Browser glue, if required, does not own simulation or gameplay. A simple portrait preview with keyboard/mouse and a touch interaction probe can be added if needed to verify the hosting constraint; rendering quality belongs to P05.2.

Record exact SDK/runtime/compiler options, build commands, artifact size, startup timing, workload timings, scenario identity, required outcome equivalence, platform limitations and test environment. Static deployment, real mobile execution and browser/native comparison require explicit evidence; do not infer them from headless tests or desktop viewport emulation. No new public deployment assumed by this document. No final SDK, runtime, renderer or testing framework selected. A failed or blocked experiment is valid evidence, not a pass. Exact candidate matrix and execution steps follow P05.1 investigation.

## Exit

Record experiment evidence and limitations, select or reject candidate technologies with owner approval, preserve unresolved risks and define subsequent work. P05 exit requires separate owner approval; P06–P10 remain gated. See [architecture](../architecture/ARCHITECTURE.md), [ADR register](../architecture/decisions/README.md), [non-negotiables](../memory/NON_NEGOTIABLES.md) and [quality gates](../governance/QUALITY_GATES.md). Headless, desktop Chromium IL/AOT, Android x64 emulator and iOS ARM64 simulator runtime evidence is available; actual physical-device validation and final stack choice remain open. See [runtime evidence](P05-IOS-EVIDENCE.md), [Android evidence](P05-ANDROID-EVIDENCE.md), [AOT evidence](P05-AOT-EVIDENCE.md) and [local bootstrap evidence](P05-LOCAL-EVIDENCE.md).

## P05.1 assessment / P05.2 proposed experiment detail

See [runtime and rendering proposal](P05-RUNTIME-RENDERING-PROPOSAL.md). This records completed runtime feasibility evidence and proposed bounded rendering experiments, pending owner review. No final technology commitment or new implementation authorization.


P05.2 bounded rendering feasibility accepted; see [comparative assessment](P05-RUNTIME-RENDERING-PROPOSAL.md#p052e--comparative-assessment-2026-12-12). P05.3 authorized, issue #299; first slice typed routing/batching; remaining experiments and P05 exit separately gated. Physical-device validation and iOS automated touch/suspend deferred to P05.9 with owner approval.


### Native-first scope gate (owner reaffirmed 2026-12-20)

Native-first product direction is binding: native iOS and Android are the intended application platforms. Browser execution is secondary preview/testing. Preserve existing browser functionality and evidence; do not extend Safari, Blazor or browser-specific presentation optimization for native acceptance. Required physical native-device performance and lifecycle evidence cannot be replaced with headless, browser, emulator or simulator measurements. This is not final technology selection. Before each experiment reconcile proposed work and evidence against the approved native product direction. P05.9 reuses P05.2d Metal/Android candidates with the shared combined C# workload.
