# Architecture decision register

The following foundation decisions are accepted direction from owner discussion (2026-12-05); detailed ADRs follow in P04/P05. A proposal is not an approval.

| ID | Status | Decision and rationale |
| --- | --- | --- |
| F01 | Accepted direction | Start Aetherion as a new project. Preserve V1/V2 and use their lessons rather than repairing V2. |
| F02 | Accepted direction | C# engine implementation; avoid the V2 JavaScript mismatch. |
| F03 | Accepted direction | One World Kernel mediates all inter-engine coordination. No direct engine dependencies; one owner per state. |
| F04 | Accepted direction | Independent simulation and presentation, independent engine tests, measured performance. |
| F05 | Accepted direction | Preparation and approval before implementation; persistent repository context and complete PRs. |
| [ADR-0001](ADR-0001-in-process-modular-architecture.md) | Accepted (P04.1) | In-process modular C# architecture; coordination-only World Kernel, independent engines and single state ownership. |
| [ADR-0002](ADR-0002-game-content-and-configuration.md) | Accepted (P04.2.1) | Reusable mechanisms separated from game-defined policy, configuration and assets; versioned validated content contracts. |
| [ADR-0003](ADR-0003-configurable-material-placement.md) | Accepted (P04.2.2a) | Generic Material Placement & Distribution within World Generation; game-provided rules; distinct runtime terrain mutation lifecycle. |
| [ADR-0004](ADR-0004-world-simulation-boundaries.md) | Accepted (P04.2.2) | Nine World Simulation responsibility boundaries; initial generation distinct from ongoing simulation. |
| [ADR-0005](ADR-0005-intelligence-interaction-boundaries.md) | Accepted (P04.2.3) | Four Intelligence & Interaction responsibility boundaries; observation, intent, route planning and execution separated. |
| [ADR-0006](ADR-0006-presentation-boundaries.md) | Accepted (P04.2.4) | Six Presentation responsibility boundaries, headless simulation and quality scaling independent of gameplay. |
| [ADR-0007](ADR-0007-wyrmforge-game-system-boundaries.md) | Accepted (P04.2.5) | Six WyrmForge game system boundaries; design for reuse and extract only with evidence. |
| [ADR-0008](ADR-0008-supporting-infrastructure.md) | Accepted (P04.2.6) | Nine supporting infrastructure responsibilities; observability, reproducible testing and consolidated logical inventory. |
| [ADR-0009](ADR-0009-single-authoritative-state-owner.md) | Accepted (P04.3.1) | Single authoritative owner, read-only contracts, shared identity and explicit Kernel-mediated mutations. |
| [ADR-0010](ADR-0010-state-ownership-matrix.md) | Accepted (P04.3.2) | State ownership matrix; authoritative state distinct from derived, presentation and stored copies. |
| [ADR-0011](ADR-0011-entity-lifecycle-and-identity.md) | Accepted (P04.3.3) | Entity definitions and instances, capability composition, lifecycle and identity; scalable post-death retention requirement. |
| [ADR-0012](ADR-0012-state-lifetimes-and-consistency.md) | Accepted (P04.3.4) | State lifetime categories and versioned committed state; explicit read validity and cross-owner consistency. |
| [ADR-0013](ADR-0013-performance-first.md) | Accepted requirement (P04.4.1a) | Performance-first across all engines and Kernel; optimization freedom within correctness and approved boundaries. |
| [ADR-0014](ADR-0014-world-kernel-responsibilities.md) | Accepted (P04.4.1) | Eight Kernel responsibilities; commands, events and queries; low-overhead typed in-process communication. |
| [ADR-0015](ADR-0015-communication-contract-semantics.md) | Accepted (P04.4.2) | Command/event/query semantics, first-class batching, lightweight contracts and bounded event cascades. |
| [ADR-0016](ADR-0016-contract-registration-and-isolation.md) | Accepted (P04.4.3) | Explicit registration, contract isolation, fail-fast validation, precomputed routing and automated boundary enforcement. |
| [ADR-0017](ADR-0017-failure-handling-and-contract-evolution.md) | Accepted (P04.4.4) | Impact-based failure handling and pragmatic versioning at compatibility boundaries. |
| [ADR-0018](ADR-0018-simulation-clock-and-adaptive-workloads.md) | Accepted (P04.5.1) | Fixed simulation timestep, independent presentation and per-workload adaptation for thermal pressure and lag. |
| [ADR-0019](ADR-0019-adaptive-performance-controller.md) | Accepted (P04.5.2) | Adaptive Performance Controller, workload-specific controls and stable recovery. |
| [ADR-0020](ADR-0020-dependency-aware-workload-scheduling.md) | Accepted (P04.5.3) | Dependency-aware workload scheduling, explicit declarations, priorities and bounded execution capacity. |
| [ADR-0021](ADR-0021-overload-and-recovery-strategy.md) | Accepted (P04.5.4) | Graceful degradation, bounded catch-up and recovery; gameplay-integrated recovery windows remain a candidate. |
| [ADR-0022](ADR-0022-world-lifecycle-and-safe-suspension.md) | Accepted (P04.5.5) | World lifecycle, pause/suspension and consistent resumption; immersive loading-screen design wish. |
| [ADR-0023](ADR-0023-layered-hybrid-world-generation.md) | Accepted (P04.6.1) | Layered hybrid procedural generation, game-authored recipes and final voxel-world validation. |
| [ADR-0024](ADR-0024-multiscale-landform-generation.md) | Accepted (P04.6.2) | Multi-scale landforms and composable generic terrain operators; volumetric voxel realization retained. |
| [ADR-0025](ADR-0025-environmental-fields-and-biome-transitions.md) | Accepted (P04.6.3) | Generic environmental fields, custom influence fields and continuous biome transitions. |
| [ADR-0026](ADR-0026-geological-and-ecological-distribution.md) | Accepted (P04.6.4) | Conditional, weighted and clustered material/ecological placement; order-independent generation; Minecraft research reference. |
| [ADR-0027](ADR-0027-one-way-hunt-progression-constraints.md) | Accepted constraint (P04.6.5a) | One-way gate progression, mandatory encounter reachability and variable route-web intent; see ADR-0028. |
| [ADR-0028](ADR-0028-graph-based-world-generation.md) | Accepted (P04.6.5) | Configurable progression graphs, authored landmarks, procedural connectivity and bounded validation. |
| [ADR-0029](ADR-0029-deterministic-world-generation.md) | Accepted (P04.6.6) | Hierarchical seeds, order-independent generation and versioned reproducibility. |
| [ADR-0030](ADR-0030-seamless-adaptive-world-streaming.md) | Accepted (P04.6.7) | Seamless adaptive streaming, predictive prefetch and independent workload activation. |
| [ADR-0031](ADR-0031-cross-chunk-consistency.md) | Accepted (P04.6.8) | Transparent world-space interactions across technical chunks, Kernel-mediated execution and coherent authoritative state; natural physical boundaries may conceal streaming and must communicate destructibility. Exact protocols, visual conventions and budgets remain open. |
| [ADR-0032](ADR-0032-world-generation-validation-and-repair.md) | Accepted (P04.6.9) | Automatic validation of generated worlds against physical, gameplay and supported workload constraints; deterministic bounded local repair, revalidation and safe fallback. Exact algorithms, thresholds and fallback policies remain open. |
| [ADR-0033](ADR-0033-unified-world-interactions.md) | Accepted (P04.7.1) | Source-independent physical interactions and emergent consequences via Kernel-mediated owner contracts; authoritative gameplay effects separated from scalable cosmetic detail. Exact contracts, ordering, simulation depth and budgets remain open. |
| [ADR-0034](ADR-0034-terrain-destruction-and-localized-mutations.md) | Accepted (P04.7.2) | Genuine pixel-scale terrain destruction with localized dependency-aware mutation processing; authoritative voxels and gameplay-relevant fragments separated from scalable cosmetic debris. Exact representation, batching, synchronization, algorithms and budgets remain open. |
| [ADR-0035](ADR-0035-structural-stability-and-collapse.md) | Accepted (P04.7.3) | Configurable, physically believable structural stability and event-driven dependency-aware collapse; stable structures require no unnecessary reevaluation, with explicit anchoring and scalable cosmetic effects. Exact models, algorithms and budgets remain open. |
| [ADR-0036](ADR-0036-physical-bodies-impacts-and-settling.md) | Accepted (P04.7.4) | Generic physical bodies, impacts, sleeping/reactivation and candidate efficient settled representations; preserve meaningful interaction and imperceptible optimization transitions during normal play. Exact models, lifetimes, algorithms and budgets remain open. |
| [ADR-0037](ADR-0037-material-interactions-and-environmental-processes.md) | Accepted (P04.7.5) | Configurable material properties and emergent environmental processes, localized dependency-aware activation and propagation, stable inactivity and safe overload handling. Exact models, enabled processes, algorithms and budgets remain open. |
| [ADR-0038](ADR-0038-hybrid-fluid-simulation.md) | Accepted (P04.7.6) | Configurable, terrain-responsive fluids with hybrid stable/dynamic/cosmetic representations, localized processing and imperceptible transitions; Timberborn is an explicit P05 research reference. Exact algorithms, enabled capabilities, conservation rules and budgets remain open. |
| [ADR-0039](ADR-0039-dynamic-traversal-and-navigation.md) | Accepted (P04.7.7) | Intuitive automatic traversal, capability-based movement and localized dependency-aware navigation updates in changing worlds; preserve fall consequences, physical correctness and imperceptible optimization. Exact algorithms, movement thresholds and budgets remain open. |
| [ADR-0040](ADR-0040-natural-adaptive-creature-intelligence.md) | Accepted direction (P04.7.8), validation pending | Natural creature behavior at low simulation cost: lightweight configurable profiles, observation-based decisions, relevance-aware workloads and predictive activation. Exact AI models, budgets and naturalness evidence remain open. |
| [ADR-0041](ADR-0041-controlled-cross-engine-chain-reactions.md) | Accepted (P04.7.9) | Bounded cross-engine chain reactions using semantic batching, dependency/deadline-aware scheduling, safe deferral and optional scaling without losing mandatory consequences. Exact algorithms, queue semantics, budgets and recovery boundaries remain open. |
| [ADR-0042](ADR-0042-hybrid-persistence-and-consistent-checkpoints.md) | Accepted (P04.8.1) | Hybrid persistence with owner-defined durable state, Kernel-coordinated consistent checkpoints, versioned generation plus changes or snapshots, and bounded background saving. Occasional loading waits around 30 seconds are acceptable to the owner, not a target. Concrete technologies and budgets remain open for experiments. |
| P01 | Proposed | Specific .NET version, test and profiling libraries, fixed timestep design, native renderer, deployment targets and full engine inventory. Validate in the relevant phase before approval. |

Future ADRs include date, status, context, alternatives, decision, consequences, validation evidence and explicit owner approval. Do not revise accepted direction silently.
