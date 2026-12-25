# Aetherion — mandatory contributor instructions

Aetherion is an independent personal game and simulation project. Do not import assumptions, terminology, code or requirements from unrelated projects.

## Start every session here
1. Establish access to this repository (pjotrcasteel/Aetherion). Read the current main commit, open issues and pull requests; verify actual branch status.
2. Read and reconcile [active orchestration checkpoint](docs/orchestration/ORCHESTRATION.md) when present; the active Orchestrator updates it after meaningful implementation, verification, review and recovery checkpoints. Read [owner intent](docs/memory/OWNER_INTENT.md), [non-negotiables](docs/memory/NON_NEGOTIABLES.md), [project context](docs/memory/PROJECT_CONTEXT.md), [current state](docs/memory/CURRENT_STATE.md), [handover](docs/memory/HANDOVER.md), [lessons](docs/memory/LESSONS_LEARNED.md) and [open questions](docs/memory/OPEN_QUESTIONS.md).
3. Read the [roadmap](docs/roadmap/ROADMAP.md), [architecture principles](docs/architecture/ARCHITECTURE.md), [decisions](docs/architecture/decisions/README.md), [development procedure](docs/governance/DEVELOPMENT.md), [quality gates](docs/governance/QUALITY_GATES.md) and [handover protocol](docs/governance/HANDOVER_PROTOCOL.md).
4. Reconcile written status with actual GitHub state and evidence. State the active phase, next authorized action, restrictions and blockers before making changes.
5. Before each milestone (including resumed milestones), verify the planned implementation and acceptance evidence against approved product direction and target platforms. Reuse prior experiments; record alignment and correct scope drift before implementation. Read the latest current-state/handover entry; newer owner reaffirmations supersede conflicting historical plans.
6. If required information or access is missing, do not invent it. Recover evidence or stop at the relevant approval gate.

## Hard rules
- C# engine implementation; no JavaScript engine runtime. No production implementation or delegation to ChatGPT Work until all preparation phases are complete and P10 is explicitly approved. Any P05 experiments are jointly handled during preparation.
- **Native-first is binding:** Native-first product direction is binding: native iOS and Android are the intended application platforms. Browser execution is secondary preview/testing. Preserve existing browser functionality and evidence; do not extend Safari, Blazor or browser-specific presentation optimization for native acceptance. Required physical native-device performance and lifecycle evidence cannot be replaced with headless, browser, emulator or simulator measurements. This is not final technology selection.
- Engines never reference or call one another directly. All coordination goes through the World Kernel using public contracts. State has one authoritative owner.
- Kernel coordinates; it does not implement engine-specific rules. No shared mutable world state. Presentation cannot mutate simulation state.
- Scope one issue and one small PR at a time; resolve defects promptly, verify the result, merge only when authorized and gates are satisfied, close completed issues and clean up branches.
- Update persistent project knowledge during work and before handoff. Never assume a new session inherits chat context.
- No autonomous architecture, technology, scope or phase changes. Record proposals separately from approved decisions. Do not claim tests, reviews, device runs or merges that have not actually occurred.
- Preserve V1 and V2. Learn from them; do not copy runtime code or alter their repositories as part of Aetherion.
