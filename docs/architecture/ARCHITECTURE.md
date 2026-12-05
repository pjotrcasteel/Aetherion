# Architecture — approved direction, detailed design pending

The owner requires one central organ controlling all engines, with no direct dependencies among engines. We call this organ the World Kernel. Central coordination does not imply central ownership of domain state.

The candidate architecture is an in-process C# modular system: host composes the Kernel and engines; engines implement contracts; the Kernel mediates command routing, events, queries, snapshots and scheduling. Engine implementation assemblies cannot reference other engine implementations or the Kernel implementation. Engines must not obtain other engines through service locators or indirect concrete references. State is owned by the relevant engine and exposed through explicit read-only contracts or snapshots. Presentation reads simulation output and submits intent through the Kernel.

Potential Kernel responsibilities: lifecycle, routing, fixed-step scheduling, job coordination, snapshot coordination, diagnostics, replay. Potential domains: terrain generation, streaming, voxel state, physics, structural simulation, objects, fluids, environment, navigation, intelligence, combat, magic, encounters, materials, lighting, rendering, effects and audio.

These details are design candidates. P04 must resolve ownership, message ordering, consistency, failure modes, state lifetimes, memory and CPU overhead, and prove that the Kernel is not a bottleneck or a domain-logic hub. P05 validates the runtime and renderer. No engine implementation is authorized at P00.

See [decisions](decisions/README.md) and [non-negotiables](../memory/NON_NEGOTIABLES.md).
