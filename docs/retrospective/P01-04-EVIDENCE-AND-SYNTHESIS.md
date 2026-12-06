# P01.4 — Evidence and retrospective synthesis

Status: retrospective delivered; owner explicitly authorized starting P02 on 2026-12-06. This does not resolve the historical evidence limitations. Historical sources remain read-only. This is a bounded evidence-based retrospective, not a release certification, exhaustive source/commit audit or new performance test.

## Scope and reproducibility

- [P01.1 — Baseline and architecture](P01-01-BASELINE.md): complete Git tree inventories; V1 `2b401722164b2d34a0ee4388869d64555e1306c8`, V2 `a2d7713f91d046d374734ce638c297db8be086ad`.
- [P01.2 — Engine audit](P01-02-ENGINE-AUDIT.md): 20 responsibility categories, representative runtime source and test bodies, three detailed integration paths and evidence gaps. Not a complete import graph.
- [P01.3 — Product history](P01-03-PRODUCT-HISTORY.md): historical canon, dated decisions and selected live PR metadata; scoped initial JS experiment permission, not a production-platform decision.
- P01.4: retrieved historical GitHub Actions workflow and job metadata, selected historical performance/device records and their limitations. No new execution, raw device telemetry reconstruction, independent review, exhaustive historical PR inventory or original-chat archive.

## Historical CI evidence — exact commits matter

Retrieved 2026-12-06. These results belong to the historical commit/trigger, not the current Aetherion code or a new test. For pinned main runs, direct Actions run metadata confirmed head SHA, event and date.

| Version and revision | Workflow/run | Result | Interpretation |
| --- | --- | --- | --- |
| V1 pinned main, 9 Nov | [Validate Wyrmforge](https://github.com/pjotrcasteel/Wyrmforge/actions/runs/42683874612) | Failure | validate job failed at Check playtest and collector JavaScript; no assertion about exact underlying error without log review. |
| V1 pinned main, 9 Nov | [Browser smoke](https://github.com/pjotrcasteel/Wyrmforge/actions/runs/42683874500) | Failure | Playable preview succeeded; all four browser regression shards and aggregate browser job failed. Preview is not green acceptance. |
| V1 pinned main, 9 Nov | [Deploy Wyrmforge demo](https://github.com/pjotrcasteel/Wyrmforge/actions/runs/42683874746) | Cancelled | No successful deployment evidence for this exact run; job listing empty. |
| V2 pinned main, 20 Nov | [V2 tests and independent Pages](https://github.com/pjotrcasteel/Wyrmforge-V2/actions/runs/44698755353) | Success | validate, package and deploy jobs all succeeded. The pinned [workflow](https://github.com/pjotrcasteel/Wyrmforge-V2/blob/a2d7713f91d046d374734ce638c297db8be086ad/.github/workflows/pages.yml) specifies Node tests, clean-room audit, GLSL/syntax checks and benchmark scripts. This is successful browser-stack CI/Pages delivery, not C# or hardware acceptance. No independent live URL check performed. |
| V1 PR 499 final head c796d67 | [Validate](https://github.com/pjotrcasteel/Wyrmforge/actions/runs/42468605737), [Browser smoke](https://github.com/pjotrcasteel/Wyrmforge/actions/runs/42468605708) | Mixed | Validate succeeded; browser shard 1/4 and aggregate failed, other shards/preview succeeded. PR was merged on 9 Nov; earlier green checks do not prove all final-head checks passed. |
| V1 earlier Fire checkpoint 52ff279 | [Validate](https://github.com/pjotrcasteel/Wyrmforge/actions/runs/42275917206), [mobile evidence](https://github.com/pjotrcasteel/Wyrmforge/actions/runs/42275917201) | Success | validate and both WebKit/Chromium mobile jobs passed. Earlier [handover](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/docs/handover/2026-11-06-progression-v13-fire-slice.md) distinguishes invalid earlier time-zero captures from corrected combat evidence. Emulated phone widths are not physical phones. |
| V2 PR 143 head 5ce2827 | [V2 tests](https://github.com/pjotrcasteel/Wyrmforge-V2/actions/runs/43491192953) | Success | Historical workflow success for playable movement slice, not whole Hunt or device sign-off. |
| V2 PR 431 head 9b302d7, 19 Nov | [V2 tests](https://github.com/pjotrcasteel/Wyrmforge-V2/actions/runs/44632320126), [desktop water freeze/jitter](https://github.com/pjotrcasteel/Wyrmforge-V2/actions/runs/44632319729) | Mixed | Main validation and eight other returned browser witness workflows succeeded; desktop-longrun job failed at profiling actual Play Hunt stalls/water jitter. Do not infer this failure was introduced by lighting or still occurs at pinned main. |

The historical failure cases are evidence to learn from, not authorization to repair Wyrmforge. Aetherion's future policy must distinguish required gates and explicitly scoped optional experiments; required red checks block merge. No silent bypass or green-summary cherry-picking. Exact failure causes and complete historical run logs were not analyzed in this retrospective.

## Physical-device evidence and limits

Historical reports were read from pinned source, not re-executed or independently validated from raw recordings. [V2 progress, 12 Nov](https://github.com/pjotrcasteel/Wyrmforge-V2/blob/a2d7713f91d046d374734ce638c297db8be086ad/docs/PROGRESS.md#L110-L153) records controlled terrain-only 10-minute runs at build fd5456faf6a22e93d762f13335699267d3a4e752, Hill / seed 7 / 32-cubed chunks, worker meshing:

| Metric | iPhone Safari | Older Android, Firefox 159 |
| --- | ---: | ---: |
| Duration | 600.007 s | 600.024 s |
| Accepted impacts | 605/605 | 594/594 |
| Removed voxels | 8,880 | 8,732 |
| Controlled resets | 9/9 | 9/9 |
| Final rolling p95/p99 | 17 / 17 ms | 41.68 / 41.72 ms |
| Renderer errors reported | None | None |
| End queues | Drained | Drained |

iPhone evidence includes an ~18-second telemetry gap and excludes RAF intervals >=1 second in that sampler; ending percentiles cover last 1,800 frames, not the full session. Earlier rolling p95 reached 34 ms and p99 42 ms. Android sustained approximately 24 FPS from about 2 minutes onward; exact cause unknown (device/browser pacing, thermal/power or workload are possibilities). Android Firefox is not Chrome acceptance. GPU mesh byte estimates returned near baseline, but actual GPU driver/JS heap memory were unavailable. Neither terrain-only run contains a representative full Hunt with enemies, VFX, lighting and structural gravity. These numbers must not be presented as present-day Aetherion performance.

Other historical witnesses:
- V1 [G4 device acceptance](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/docs/engineering/g4-physical-device-acceptance-2026-10-29.md): records owner rejection of near-black iPhone candidate d594948; a nonblack/luminance test is not visual approval. Actual phone signoff and thermals remained open in the cited record.
- V1 [ambush follow-up](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/docs/playtesting/2026-11-09-ambush-performance.md): synthetic painter visits reduced from 960 to 600 (37.5% fewer), not a 37.5% FPS gain; physical iPhone test remained open.
- V1 [Pyromancer phone acceptance](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/docs/playtesting/2026-10-23-pyromancer-phone-acceptance.md): earlier 420-second matched-seed balance study reports promising progression curves but small cohorts and pending human phone feel; no transfer of old balance numbers.
- V2 [visual finish](https://github.com/pjotrcasteel/Wyrmforge-V2/blob/a2d7713f91d046d374734ce638c297db8be086ad/docs/LIGHTING-V2-VISUAL-FINISH.md) records real iPhone feedback on shimmer/canopy/dark grass, targeted fixes and pending named-device endurance. [20 Nov handoff](https://github.com/pjotrcasteel/Wyrmforge-V2/blob/a2d7713f91d046d374734ce638c297db8be086ad/docs/AI-ENCOUNTER-V2-ROADMAP.md) explicitly scoped appearance acceptance to done for now, not full performance.
- V2 [delivery gates](https://github.com/pjotrcasteel/Wyrmforge-V2/blob/a2d7713f91d046d374734ce638c297db8be086ad/docs/VOXEL-V2-DELIVERY-GATES.md) and [README](https://github.com/pjotrcasteel/Wyrmforge-V2/blob/a2d7713f91d046d374734ce638c297db8be086ad/README.md) still distinguish foundation subgates, playable preview, full-game acceptance and eventual controlled V1 cutover. No full-device/full-game release certification established.

## Retrospective conclusion — what worked, what failed, what remains incomplete

| Category | Evidence-backed outcome | Consequence for Aetherion |
| --- | --- | --- |
| V1 product concept | Owner reports an appealing concept; historical gameplay canon and merged Fire slices show meaningful progression and spellcraft direction. | Preserve ideas and ask owner which game pillars carry forward. Not all content shipped. |
| V1 architecture | C# simulation authority exists; shared RunSimulation and presentation entry point concentrate responsibilities. | Preserve C# and simulation/presentation separation; never make Kernel a replacement god object. |
| V1 delivery | Rejected 3D Town and source-skin work closed unmerged; pinned final CI mixed/failing. | Prefer small complete slices and actual player review; no resurrecting rejected work. |
| V2 terrain/world | Source and test bodies demonstrate substantial volumetric terrain, edits, worker jobs, structural transfer, world generation, fluids and streamed gameplay candidate. Historical terrain-only runs demonstrate bounded lifecycle under that scenario. | Preserve algorithmic concepts, not runtime code or historical constants. |
| V2 coupling | Source shows direct implementation imports, concrete registry access, direct structural voxel mutations, terrain subscriber failure handling without visible recovery, host integration and separate save owners. | Explicit ownership, centrally mediated contracts, consistent revision/tick semantics, recovery and substitution proofs. |
| V2 technology | Recorded permission for JS isolated fast-iteration experiment; pinned V2 all-JS engine/game-facing host, no C#. No documented final approval located for a full JS production successor; actual V1 replacement was still future. Owner rejects this direction now. | C# hard gate, experiment exit/promotion approval, no accidental architecture through convenience. |
| V2 delivery/performance | Pinned V2 Pages CI succeeded; older device slowdown, incomplete full mobile acceptance and mixed historical PR witness results. | Verify actual target workload, named devices and complete frame traces; green CI cannot certify device UX. |
| Both projects | Good architecture and handover documents existed, yet some implementation and status drift persisted. | Repository records plus enforceable quality gates and fresh-session recovery exercise. |

### Preserve as design knowledge (not code reuse)
1. Authoritative world state; deterministic recipes and independent random streams.
2. Versioned physical queries, ordered edits, replay/checkpoints, bounded jobs and stale completion rejection.
3. Intent/decision/action result separation for AI; reusable generic profiles rather than enemy-specific engines.
4. Distinct physical and visual material/lighting information, stable identities and explicit one-shot event lifecycles.
5. Real exploration and spell-world interaction, purposeful geography, meaningful build progression and presentation readability, subject to P02.

### Explicit exclusions
- No V1/V2 source code, JS engine runtime, existing technical constants, inherited deployment constraints or old asset pipeline promoted by default.
- No implicit resurrection of the cancelled 3D Town or archived mandatory runtime source-skin experiment; preserve old repositories untouched.
- No automatic requirement for every historical school, mode, ranking, daily quest, art asset, game name or balance value.
- No extrapolation of lab FPS, short synthetic benchmarks or historical test counts into new engine acceptance.

## Candidate gates to carry into later approved phases

| Phase | Question / verification obligation |
| --- | --- |
| P02 Product Vision | Decide platform-vs-first-game emphasis, first playable loop, world interaction depth, visual identity, camera/control, progression scope and target players/devices. Agree explicit non-goals. |
| P04 Architecture | Define engine granularity, single owner and data contracts, Kernel mediation and bounded scheduling, physical coordinate semantics, authoritative-consumer failure/resync, atomic structural transfers, consistent multi-engine checkpoints and lifecycle. Test actual substitution without exposing concrete engines. |
| P05 Technology | C# engine requirement fixed; evaluate framework and rendering candidates on representative hardware. Define spike question, cost boundary, measurable comparison and explicit promotion/retirement decision. Do not lock renderer yet. |
| P06 Continuity | New session starts from repository only; reconstruct current SHA, owner intent, decisions, exclusions and next action, then verify drift detection. |
| P07 Governance | Small PRs, clean closure, required review/check evidence, branch deletion and no silent waivers. |
| P08 Quality Gates | Compile/dependency negative tests, state ownership/integration/regression/replay checks; full-frame timing, edit-to-visible latency, memory, queue, pause/resume, thermal/input/device evidence. Thresholds to be chosen, not copied from V2. |
| P09 Implementation roadmap | One useful complete vertical slice early; integrate real interactions incrementally without taking an experiment as the product. |

## P01 acceptance checklist

- [x] Both historical repository baselines pinned and inventoried.
- [x] Representative technical ownership, coupling, test examples and unverified domains documented.
- [x] Historical product intent, rejected/deferred ideas and technology rationale reconstructed from records.
- [x] Selected actual historical workflow results, job failures, device report limitations and acceptance gaps reconciled.
- [x] Lessons, explicit exclusions and open design questions recorded; no historical repo changes or production code.
- [x] Owner authorized starting P02 on 2026-12-06 after retrospective delivery; treated as acceptance to progress, not certification of historical engines.

Unresolved evidence: full original chat history and commit-by-commit chronology; exhaustive import/call graph; full historical logs/artifacts and raw device reports; executed tests or current real device measurements. None is claimed complete. The owner authorized progression to P02. If deeper historical verification is needed later, agree a focused follow-up. Do not mark the entire historic engine or game accepted.
