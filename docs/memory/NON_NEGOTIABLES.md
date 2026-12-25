# Non-negotiables

1. C# is the engine implementation foundation; do not substitute JavaScript for convenience. Final framework/runtime and presentation technology require validation and approval.
2. Engines do not directly reference, invoke or depend on one another's implementation. All inter-engine coordination is mediated by the World Kernel via contracts.
3. Each engine owns its state. No shared mutable world state; the Kernel is not a domain-logic dumping ground.
4. Simulation and presentation are independent. Engines are independently testable and replaceable within their contracts.
5. Keep the project isolated from unrelated work. Preserve V1/V2 as historical references; do not modify or reuse their runtime code by default.
6. Favor correctness, simplicity, reproducible evidence, measurable performance and small complete changes over speed or volume.
7. Do not leave completed PRs/issues open; do not close unresolved issues to make metrics look good.
8. Persist owner intent, decisions, current state and handover. Never rely on chat memory.
9. Do not change architecture, technology, scope or advance a preparation approval gate without explicit owner approval.
10. No production implementation until preparation and architecture are approved.
11. Preserve destructible voxel terrain and its pixel-art identity: one voxel edge corresponds to one source artwork pixel at the common world scale (1:1). Address traversal on damaged terrain without enlarging voxels or discarding voxel destruction. Exact world-unit calibration and technical solution require P04/P05 validation (V08.46).

12. Do not delegate to ChatGPT Work until all preparation phases P00–P10 are complete and P10 explicitly approved. Any authorized P05 experiments are handled jointly during preparation.

13. Performance is a cross-cutting architectural priority from the outset. Consider all useful optimization techniques; retain measured improvements within approved correctness, state ownership, simulation/presentation, pixel-scale voxel and preparation constraints. No optimization may silently change accepted gameplay or bypass an architectural boundary. See [ADR-0013](../architecture/decisions/ADR-0013-performance-first.md).

14. Native-first product direction is binding: native iOS and Android are the intended application platforms. Browser execution is secondary preview/testing. Preserve existing browser functionality and evidence; do not extend Safari, Blazor or browser-specific presentation optimization for native acceptance. Required physical native-device performance and lifecycle evidence cannot be replaced with headless, browser, emulator or simulator measurements. This is not final technology selection. Verify alignment before every milestone.

If a conflict arises, record it and resolve it with the owner before changing the affected boundary. These requirements may not be silently weakened by an AI.
