# P05.1b — Local execution evidence (2026-12-09)

Status: accepted split execution model; [issue #279](https://github.com/pjotrcasteel/Aetherion/issues/279), [PR #280](https://github.com/pjotrcasteel/Aetherion/pull/280) acceptance recorded; see live GitHub state. Exact source head `2ae9b404464b9013fc6de26a9ef3a34bfa609dd7`. No final technology selection, production implementation, native/physical mobile proof or independent review.

## Verified execution

- GitHub [runtime run 48231268755](https://github.com/pjotrcasteel/Aetherion/actions/runs/48231268755) and [export run 48231268884](https://github.com/pjotrcasteel/Aetherion/actions/runs/48231268884) both completed successfully at tested head.
- Downloaded nine artifact ZIPs via connected GitHub action and materialized into assistant execution container. All seven part SHA-256 checks, official SDK SHA-512 and isolated NuGet cache SHA-256 passed. Exact source archive identifies tested head.
- Local Debian 13 Linux x64; SDK 10.0.404 / host 10.0.15; system Chromium 144.0.7559.96, Python Playwright 1.57.0. SDK extracted into `/mnt/data/aetherion-local/work/dotnet`; packages into sibling `packages`. Paths are session-local and must be checked before reuse.
- Restored Headless and Browser using empty local package source, exported cache and NuGetAudit disabled for offline restore only. Headless Release build: zero warnings/errors; all 20 expected digests match. Browser Release publish succeeded: 127 files including .nojekyll, 15081399 total bytes, 8959994 bytes excluding compressed variants.
- Local median workload ms: minimal 0.0001; small seed 12345 0.1477; large 4096 entities × 240 ticks 4.4035; alternate seed 98765 0.1514. Synthetic CPU workload only.
- Local Chromium launched successfully but both static HTTP preflight and actual published app navigation returned `net::ERR_BLOCKED_BY_ADMINISTRATOR`. Local browser comparison did not execute; do not claim a pass or circumvent policy. Use already validated GitHub browser runner for browser evidence unless a permitted local browser is available. Owner subsequently accepted remote automated browser verification instead of direct local browser navigation.
- Local evidence archive created in the conversation container; exact numerical outcomes above persist here. No actual Pages deployment or physical-device measurements.

## Recover the toolchain

Exact run 48231268884; artifacts expire 2027-03-09 UTC and may be deleted earlier. If still available, use GitHub download_workflow_artifact and file materialization into local container. Validate checksums and tested source SHA. Artifact IDs:

| Artifact | ID |
| --- | --- |
| Source and preview | 16249383943 |
| Parts manifest | 16249613759 |
| Part 00 | 16250481438 |
| Part 01 | 16250655868 |
| Part 02 | 16248504791 |
| Part 03 | 16249433109 |
| Part 04 | 16249103545 |
| Part 05 | 16248803994 |
| Part 06 | 16249048724 |

Extract part ZIPs into one directory, check `sha256sum -c parts.sha256`, assemble `cat part-* > transfer.tar`, extract and check `sha512sum -c sdk.sha512` and `sha256sum -c packages.sha256`. Extract SDK/cache and source. Follow [bootstrap instructions](../../experiments/p05-runtime/LOCAL-BOOTSTRAP.md); the final local browser step is blocked under current policy, not a headless failure. For local builds export DOTNET_ROOT, PATH, NUGET_PACKAGES, DOTNET_CLI_HOME to the extracted paths, use empty local source and `--no-restore` after offline restore. Regenerate artifacts with scoped export workflow if needed; no persistent local runtime guaranteed. Do not copy secrets or unrelated caches. Evidence-only documentation changes after the tested source head do not change experiment source; verify actual PR state before merge.

## Owner acceptance and repeated recovery

Owner accepted assistant-side C# builds/tests and assistant-controlled GitHub browser verification on 2026-12-09; local Chromium navigation remains blocked by administrator policy. P05.1b acceptance is limited to this split. Fresh-container recovery actually repeated: all seven part hashes, SDK/cache hashes, SDK 10.0.404, offline restore of both hosts, zero-warning/error headless build, 20/20 expected digests, browser Release publish and independent Python oracle passed. Missing inherited XDG_RUNTIME_DIR (/run/oai) caused NuGet first-run mutex failure; using a private existing mode-0700 runtime directory for the local .NET process resolved it. No browser policy bypass. Next P05.1c: compare IL/Jiterpreter and WASM AOT on the same runner, using the same C# simulation; no final stack selection.

Latest pre-acceptance head `921b8ed9d5516d7136ebe91e749a2780c36fcbfd`: both [runtime](https://github.com/pjotrcasteel/Aetherion/actions/runs/48231912350) and [export](https://github.com/pjotrcasteel/Aetherion/actions/runs/48231912482) passed. Local repeat used the earlier exact exported source head listed above; large median 5.6977 ms on the fresh container, not a regression comparison across machines.
