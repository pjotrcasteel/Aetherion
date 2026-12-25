# P05.9 orchestration checkpoint

2026-12-25 — NOT READY. Active Orchestrator owns this rolling checkpoint; update after implementation, verification, review and recovery. Existing memory and governance documents remain authoritative for historical decisions; link rather than duplicate them.

## Scope and revisions
Issue [311](https://github.com/pjotrcasteel/Aetherion/issues/311), PR [312](https://github.com/pjotrcasteel/Aetherion/pull/312), branch experiment/p05-combined. Baseline main recorded by PR: be135160fecc0553ea3b6a400c3e2bac7b1dbc0c. Tested code revision 36a01778ce9efbdc731a72e84b90c52fc98aa8ac; recovery/p05-native-first checkpoint f5439998adb2b59111c93930704b540e17c19c47. Reconcile current refs before edits. Preserve native Android GLES and iOS Metal, no browser optimization, no production implementation, merge, P05 exit or P06/P10 without owner approval. PR #313 remains draft; preserve palette-driven material experiment and explicitly require game-defined resolution independence.

## Evidence and tasks
- PASS historical combined 7540 and native 415 assertions; exact code head combined run [50859374623](https://github.com/pjotrcasteel/Aetherion/actions/runs/50859374623).
- Native run [50859375167](https://github.com/pjotrcasteel/Aetherion/actions/runs/50859375167) completed FAILURE: checks and Android jobs passed; iOS build/setup step passed, Execute iOS simulator step failed. Root cause not yet recovered; do not infer it. Prior iOS simulator success at 6c942a5e981c5746bd96287993d2360475fe9a31 is not current-head runtime acceptance.
- Android physical candidate artifact [17462989062](https://github.com/pjotrcasteel/Aetherion/actions/runs/50859375167/artifacts/17462989062), APK SHA256 e071dc3b55b6c33df1a6c66f2457ad8b63432b176cf89a58cd10f97daf02d628. Emulator export 104982 bytes, exact replay 270 submissions/277 ticks/9.257305 active seconds. Preserve candidate.
- Pending: recover iOS failure logs and remediate; verify game-defined 32/64/128 and mixed resolution, pixels per world unit, independent presentation and 1:1 source-pixel voxels; physical Android/iOS 300 active seconds, touch, lifecycle, pacing, CPU/GPU where measurable, memory, thermal and adaptive recovery. Use existing thresholds and native README; no new thresholds.
- Historical review fixed Android insets and premature export. Final exact-head independent review pending; no new independent agent activated.

## Responsibilities and recovery
Orchestrator: reconcile refs, maintain this checkpoint, coordinate evidence and gates. Builder: diagnose iOS smoke failure, implement bounded corrections and resolution checks, execute local tests. Independent Reviewer: review exact revision, evidence and scope, require remediation. Actual Builder/Reviewer agents not available in current chat; do not claim activation.

Next executable action: inspect failed iOS simulator step logs and artifact from run 50859375167; reproduce the failure on authorized Mac/Xcode environment before modifying native source. In parallel run shared checks using .NET 10.0.404: from experiments/p05-native-combined run `dotnet run --project Checks -c Release -- evidence/checks`. Follow [native README](../../experiments/p05-native-combined/README.md) for physical procedure and replay. Read [handover](../memory/HANDOVER.md), [current state](../memory/CURRENT_STATE.md), [roadmap](../roadmap/ROADMAP.md), [quality gates](../governance/QUALITY_GATES.md). Keep physical and virtual evidence separate. No unnecessary hosted CI. Owner approval gates unchanged.
