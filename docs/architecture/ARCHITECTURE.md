# Architecture — approved direction, detailed design pending

The owner requires one central organ controlling all engines, with no direct dependencies among engines. We call this organ the World Kernel. Central coordination does not imply central ownership of domain state.

The owner approved an in-process C# modular architecture and coordination-only World Kernel on 2026-12-08 (P04.1; [ADR-0001](decisions/ADR-0001-in-process-modular-architecture.md)). The following is its architectural direction; exact contracts and lifecycle remain to be designed: host composes the Kernel and engines; engines implement contracts; the Kernel mediates command routing, events, queries, snapshots and scheduling. Engine implementation assemblies cannot reference other engine implementations or the Kernel implementation. Engines must not obtain other engines through service locators or indirect concrete references. State is owned by the relevant engine and exposed through explicit read-only contracts or snapshots. Presentation reads simulation output and submits intent through the Kernel.

Potential Kernel responsibilities: lifecycle, routing, fixed-step scheduling, job coordination, snapshot coordination, diagnostics, replay. Potential domains: terrain generation, streaming, voxel state, physics, structural simulation, objects, fluids, environment, navigation, intelligence, combat, magic, encounters, materials, lighting, rendering, effects and audio.

The potential responsibilities and engine inventory above remain design candidates. P04 must resolve ownership, message ordering, consistency, failure modes, state lifetimes, memory and CPU overhead, and prove that the Kernel is not a bottleneck or a domain-logic hub. P05 validates the runtime and renderer. No production implementation or ChatGPT Work is authorized before P10.

P04.2.1 approved: games supply their own content and configure reusable mechanisms (including material breakability) through versioned, validated definitions and content contracts. No game-specific assets or hardcoded game rules in the platform. See [ADR-0002](decisions/ADR-0002-game-content-and-configuration.md) and [game content contracts](GAME-CONTENT-CONTRACTS.md). Exact schemas, pipeline, extension interfaces and engine inventory remain open.

P04.2.2a approved: World Generation includes generic Material Placement & Distribution, evaluating game-provided rules against volumetric geometry, geology and environmental fields. Terrain remains the owner of committed voxel state; initial placement is not automatically reapplied after runtime damage. [ADR-0003](decisions/ADR-0003-configurable-material-placement.md). The remaining World Simulation inventory and detailed algorithms are not yet approved.

See [decisions](decisions/README.md) and [non-negotiables](../memory/NON_NEGOTIABLES.md).
