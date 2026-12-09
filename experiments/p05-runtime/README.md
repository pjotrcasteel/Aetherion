# P05.1a — Shared C# runtime feasibility

Disposable experiment, not production implementation or selected stack. [Issue #277](https://github.com/pjotrcasteel/Aetherion/issues/277).

Candidate: .NET 10 SDK 10.0.404, Blazor WebAssembly 10.0.15, ordinary IL browser build (no AOT or browser threads yet). Microsoft documents [standalone static GitHub Pages hosting](https://learn.microsoft.com/en-us/aspnet/core/blazor/host-and-deploy/webassembly/github-pages?view=aspnetcore-10.0), [direct WebAssembly browser host alternative](https://learn.microsoft.com/en-us/aspnet/core/client-side/dotnet-interop/wasm-browser-app?view=aspnetcore-10.0), and [AOT tradeoffs](https://learn.microsoft.com/en-us/aspnet/core/blazor/webassembly-build-tools-and-aot?view=aspnetcore-10.0). Native Android/iOS viability is separate from browser feasibility.

Simulation project is shared without host references. Fixed-step bounded integer movement, seeded xorshift, four scenarios, five measured repetitions after warmup. Expected digests independently calculated in Python before creating code: 1/1/1 f22889b5; 12345/256/120 c21eae02; 12345/4096/240 736e1ef5; 98765/256/120 e5d23c02. These are expected fixtures, not C# execution evidence. Digest equivalence covers only this workload; no cross-platform physics determinism claim.

Run in this directory with the pinned SDK and Python:

```sh
mkdir -p evidence
python oracle.py > evidence/oracle.txt
dotnet --info > evidence/dotnet-info.txt
dotnet build Headless -c Release
dotnet run --project Headless -c Release --no-build > evidence/headless.txt
dotnet publish Browser -c Release -o site-build
mkdir -p site/Aetherion
cp -a site-build/wwwroot/. site/Aetherion/
touch site/Aetherion/.nojekyll
python -m pip install playwright==1.56.0
python -m playwright install chromium
python verify.py
```

The workflow runs a static HTTP server under /Aetherion/ without SPA rewriting or server-side simulation, checks browser output against headless and expected digests, and retains evidence. No public deployment. Managed heap is an estimate, not process RSS or device memory; allocation -1 means unavailable. Startup-to-result includes workload and localhost loading, not cold network startup. Total published bytes includes compression variants, not transfer size. No frame-rate, thermal, device or native claims. Actual GitHub Pages deployment, physical iOS/Android, native host and AOT/direct-WASM comparison remain follow-ups. No benchmark thresholds established.

Environment preflight: current local Linux x86_64 has Node and Chromium but no dotnet executable or SDK at usual locations; attempt to reach official SDK metadata failed DNS resolution. No local C# build/run. Workflow evidence must be inspected at exact PR head before merge. Independent review unavailable. No P05 exit or production authorization.

First run [48161899912](https://github.com/pjotrcasteel/Aetherion/actions/runs/48161899912), head f7de213c84dd36aa0645b65d3cd7b17be824ab11: SDK 10.0.404, Ubuntu 26.04 x64; headless build succeeded with 0 warnings/errors, all 20 expected digests observed. Browser Release publish succeeded; Playwright dependency installation failed before browser execution because Ubuntu 26.04 was unsupported by pinned Playwright 1.56.0. Pin runner to Ubuntu 24.04, enable Bash pipefail, retain independent oracle as reproducible test fixture, and avoid incidental favicon requests. No browser outcome or performance result from first run. Subsequent exact-head validation required.

P05.1a completed: [PR #278](https://github.com/pjotrcasteel/Aetherion/pull/278), [run 48162164291](https://github.com/pjotrcasteel/Aetherion/actions/runs/48162164291), exact tested head 79a9a074136787f6b0dcedb450ba3c8de8873897, raw artifact 16219635055 retrieved and parsed. 20/20 expected digests on each host, native Linux large workload median 4.5937 ms, browser 78.3 ms, startup-to-result 1064.58 ms, uncompressed files 8959994 bytes. Synthetic desktop results only. No final technology selected.

P05.1b: [assistant-side offline bootstrap](LOCAL-BOOTSTRAP.md); local validation pending. The local browser executable may be specified using CHROMIUM_EXECUTABLE.

Owner accepted assistant-side C# builds/tests and assistant-controlled GitHub browser verification on 2026-12-09; local Chromium navigation remains blocked by administrator policy. P05.1b acceptance is limited to this split. Fresh-container recovery actually repeated: all seven part hashes, SDK/cache hashes, SDK 10.0.404, offline restore of both hosts, zero-warning/error headless build, 20/20 expected digests, browser Release publish and independent Python oracle passed. Missing inherited XDG_RUNTIME_DIR (/run/oai) caused NuGet first-run mutex failure; using a private existing mode-0700 runtime directory for the local .NET process resolved it. No browser policy bypass. Next P05.1c: compare IL/Jiterpreter and WASM AOT on the same runner, using the same C# simulation; no final stack selection.
