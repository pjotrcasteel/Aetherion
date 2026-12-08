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

Current checkpoint: P04 Architecture & Engine Design, explicitly authorized on 2026-12-08 after accepting P03 consolidated identity B01–B08 ([issue #169](https://github.com/pjotrcasteel/Aetherion/issues/169)). P02 accepted on 2026-12-07 ([issue #151](https://github.com/pjotrcasteel/Aetherion/issues/151)). See [product vision](../product/PRODUCT-VISION.md), [Brand Bible](../identity/BRAND-BIBLE.md) and [current state](../memory/CURRENT_STATE.md). P05 requires explicit P04 exit approval; no production implementation or ChatGPT Work before P10.
