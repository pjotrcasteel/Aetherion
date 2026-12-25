# Lessons learned

Historical register consolidated through P01.4; P02 authorized with evidence limitations retained.

| ID | Observation / evidence | Prevention |
| --- | --- | --- |
| L01 | V1 demonstrated an appealing concept (owner report). | Preserve the useful product ideas; identify them in P01. |
| L02 | V2's engine implementation in JS was unacceptable to the owner; V2 main README describes WebGL2 and Node tests. | Enforce C# engine implementation through project structure and CI before production development. |
| L03 | V2 records engine boundaries in documentation; enforcement and actual dependency compliance are not yet audited. | Verify actual references and add architectural dependency gates. |
| L04 | Owner reports context loss across AI sessions and project drift. | Persist intent, decision rationale, evidence and next authorized action in Git; reconcile on every session. |
| L05 | Owner wants clean PR/issue completion rather than accumulation. | One active scoped change; verify, merge, close and clean before moving on. |
| L06 | V2 documentation distinguishes lab/CI results from physical device acceptance. | Preserve explicit evidence tiers; never equate a demo with product readiness. |

Source: [V2 README](https://github.com/pjotrcasteel/Wyrmforge-V2/blob/main/README.md), [architecture decisions](https://github.com/pjotrcasteel/Wyrmforge-V2/blob/main/docs/ARCHITECTURE-DECISIONS.md), [engine boundaries](https://github.com/pjotrcasteel/Wyrmforge-V2/blob/main/docs/ENGINE-BOUNDARIES.md), and owner statements. Add root causes and concrete source references in P01. Do not turn hypotheses into confirmed defects.

## P01.1 confirmed additions

See [pinned baseline and detailed sources](../retrospective/P01-01-BASELINE.md).

| ID | Observation | Prevention |
| --- | --- | --- |
| L07 | V1 retained C# gameplay state but concentrated several responsibilities in RunSimulation. | Separate authoritative domain state; Kernel coordinates only. |
| L08 | V2 Pages CI explicitly packages Play Hunt using the external terrain lab module; the host contains many concrete subsystem imports. | Separate diagnostic spikes from the product host; require explicit runtime promotion and technology gates. |
| L09 | V2 engine-runtime exposes concrete registered objects, hardcodes terrain consumers; woodland objects import actor implementation constants. | Contract-only mediation, no concrete registry escape, substitution tests and negative dependency tests. |
| L10 | V2 repository isolation audit is not engine ownership enforcement. | Distinct executable language and ownership gates, including indirect dependencies. |
| L11 | V1 and V2 both contained valuable governance rules. | Verify actual adherence and evidence, not document presence alone. |

Do not infer the original reasons for the JS choice without reviewing historical decisions. No current runtime or device test was run.

## P01.2 engine audit additions

Source-backed examples and test inventory: [engine audit](../retrospective/P01-02-ENGINE-AUDIT.md).

| ID | Observation | Prevention candidate |
| --- | --- | --- |
| L12 | V1 terrain is a heightfield; V2 volumetric occupancy and micro-surfaces introduce different physical semantics. | Explicit geometry authority, distinguish unknown from empty and validate physical queries. |
| L13 | V2 port commits before synchronous notifications; listener exceptions are recorded, not rolled back; fluids subscribe directly. | Kernel-mediated committed events and explicit recovery/resync policy, bounded delivery. |
| L14 | Structural handoff directly clears/restores world cells; cluster physics imports handoff and actor. | Define ownership transfer and revision checks, conservation and cross-owner recovery. |
| L15 | V2 horde constructs navigation/steering/spatial adapter and mixes waves, contacts and movement. V1 AgentRuntime has action request/results. | Preserve intent/execution separation and generic contracts. |
| L16 | Camera and physical queries, object art and actor constants, rendering and lab shader helpers are coupled in representative modules. | Keep camera, material descriptors, physical data and renderer backend boundaries explicit. |
| L17 | V1 has stable emitter snapshots, profile-driven animation and audio delta tests; V2 has distinct terrain and fluid saves. | Use stable identities, transient event vs snapshot semantics and consistent multi-owner checkpoints. |
| L18 | Isolated test modules already exist for several good patterns; their presence does not establish integration or runtime success. | Test actual composition, substitution and integrated scenarios; record real evidence. |

No new architectural decisions are approved by this audit. No historical runtime tests executed.

## P01.3 product and history additions

See [product history](../retrospective/P01-03-PRODUCT-HISTORY.md).

| ID | Observation | Prevention |
| --- | --- | --- |
| L19 | 9 Nov V1 experiment record explicitly permits HTML/JS for rapid standalone iteration, not production replacement; V2 expanded the browser path into game-facing candidate. | Explicit experiment exit/promotion decision; language gates before production. |
| L20 | Closed-unmerged V1 Town and source-skin PRs were explicitly cancelled/archived; stale handover called merged PR 499 draft. | Record rejected decisions and reconcile actual Git metadata rather than resurrecting old work. |
| L21 | V1 Fire-first design and V2 full-expedition correction prioritize actual player experience over laboratory scope. | First complete fun slice; separate content ambition and engine acceptance. |
| L22 | Historical lighting acceptance was appearance-only with device gates deferred. | Explicit evidence tiers and residual limits; no implied full acceptance. |

No new Aetherion product or technology decisions approved.

## P01.4 evidence and synthesis additions

See [retrospective synthesis](../retrospective/P01-04-EVIDENCE-AND-SYNTHESIS.md).

| ID | Observation | Prevention |
| --- | --- | --- |
| L23 | Pinned V1 main validation and browser workflows failed; deployment cancelled. Earlier Fire PR had passing validation but failing browser smoke. | Exact SHA/trigger and required checks; no merging red required gates or claiming earlier success as current. |
| L24 | Pinned V2 Pages validate/package/deploy succeeded; selected earlier lighting PR had failed desktop water longrun witness. | Distinguish scope and actual job outcomes; CI success is not hardware readiness. |
| L25 | Historical terrain-only iPhone soak ended near 17 ms rolling p95 but omitted long frame intervals and had a telemetry gap; Android Firefox sustained ~24 FPS. | Full-session timing continuity, named hardware/browser and representative workload; do not infer thermal cause or transfer old targets. |
| L26 | V1 synthetic painter visits reduced 37.5%, not a measured phone FPS gain; real visual acceptance rejected near-black scene. | Separate operation counts, real device frame/thermal evidence and owner visual/gameplay acceptance. |

P01 retrospective delivered and owner authorized P02. No new product/architecture decisions were made during P01; no executed tests or raw device verification during P01.

## P02 owner-reported traversal lesson

| ID | Observation / evidence | Prevention candidate |
| --- | --- | --- |
| L27 | Owner observed in V2 that damaged voxel terrain sometimes became difficult to climb. No reproduction or technical root cause established in this session. | Retain pixel-scale voxels; reproduce representative damaged-terrain traversal scenarios, evaluate movement and navigation against actual occupancy, preserve meaningful obstacles and required reachability. Validate on mobile (V08.46). |


- 2026-12-20: Target-platform alignment is mandatory before implementation. P05.9 browser measurements and calibration gave portability/replay evidence, not native graphics performance; optimizing the convenient browser host was a diversion from approved native iOS/Android targets. Preserve useful evidence, stop browser optimization and reuse P05.2d. Unavailable native tooling must never silently redefine acceptance.
