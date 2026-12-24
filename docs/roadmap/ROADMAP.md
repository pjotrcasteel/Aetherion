# Preparation roadmap

Aetherion proceeds deliberately. This is the single preparation sequence; detailed implementation milestones are proposals until P09/P10. Each checkpoint needs owner acceptance before advancing.

| Phase | Deliverable / exit condition |
| --- | --- |
| P00 | Project Foundation: durable intent, constraints, governance, handover and roadmap recorded and verified. |
| P01 | Retrospective: both V1/V2 baselines identified; evidence-backed technical and product lessons, strengths, failures, open wishes and reuse exclusions. |
| P02 | Product Vision: agree intended experience, target audience/platforms, core gameplay and goals. |
| P03 | Identity: confirm branding beyond Aetherion name as needed. |
| P04 | Architecture: engine ownership, Kernel design, contracts, dependency boundaries, failure and scheduling models reviewed. |
| P05 | Technology: validated runtime and rendering candidates, representative performance/platform spikes approved; spikes isolated from production code. |
| P06 | Context Continuity: exercise recovery with a fresh session, refine records and verify the protocol. |
| P07 | Governance: PR, issues, reviews, branch cleanup and approval workflow validated. |
| P08 | Quality Gates: enforce dependency, language, test, evidence and CI rules with agreed thresholds. |
| P09 | Implementation Roadmap: measurable, small slices, first playable early; dependencies and acceptance tests. |
| P10 | Architecture Approval: explicit owner sign-off and authorization to implement. |

Candidate implementation sequence: minimal Kernel + two test engines, diagnostic tooling and renderer feasibility, world foundation, early playable slice, living-world interactions, gameplay/intelligence, persistence/scale, presentation and release verification. Refine during P09; no authorization implied.

Current checkpoint: P05 Technology & Experiments. On 2026-12-08 the owner explicitly approved the consolidated P04 architecture direction (ADR-0001–0049) and authorized entry into P05 Technology & Experiments ([issue #275](https://github.com/pjotrcasteel/Aetherion/issues/275)). Conditional acceptances, unresolved technical details and validation obligations remain binding. No production implementation or ChatGPT Work before P10. P02 accepted on 2026-12-07 ([issue #151](https://github.com/pjotrcasteel/Aetherion/issues/151)); P03 accepted on 2026-12-08 ([issue #169](https://github.com/pjotrcasteel/Aetherion/issues/169)). See [product vision](../product/PRODUCT-VISION.md), [Brand Bible](../identity/BRAND-BIBLE.md), [current state](../memory/CURRENT_STATE.md) and [P05 proposed experiment plan](P05-EXPERIMENTS.md). P05 exit requires separate approval.

## Owner-approved direction — palette-driven procedural materials (2026-12-24)

Evaluate palette/color cycling, phase offsets, directional flow, layered and emissive animation as reusable rendering capabilities for water, lava, fire, magic and environmental effects. Keep authoritative fluid and gameplay simulation independent from presentation; preserve pixel-scale destruction semantics. After the active native-first P05 work, propose a bounded isolated native prototype and compare CPU/GPU frame time, memory, sustained performance and visual quality against a conventional baseline on iOS and Android. Browser preview is not native acceptance evidence. Verify chunk seams and dynamic material changes. Record limitations and defer production scope and sequencing to P09/P10; this approval does not authorize production code or interrupt P05.9.
