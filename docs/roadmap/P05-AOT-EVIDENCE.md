# P05.1c — Verified WASM AOT comparison (2026-12-09)

Merged experimental PR [#282](https://github.com/pjotrcasteel/Aetherion/pull/282). Exact tested source 8c1351d785482a198d5369fbb4e3f319b889e0f1; merge 7520cb0a010ff8d050eebc5aa4f626fa4a5263ca. Both [runtime 48249273651](https://github.com/pjotrcasteel/Aetherion/actions/runs/48249273651) and [comparison 48249273787](https://github.com/pjotrcasteel/Aetherion/actions/runs/48249273787) passed. Downloaded evidence [artifact 16258293116](https://github.com/pjotrcasteel/Aetherion/actions/runs/48249273787/artifacts/16258293116), SHA-256 6a020c42378f54ad91ab5069158aa31df2113c06d31eb2a32b3c87cbbbc2814b matched. Source SHA and all six trials inspected. Publish log confirms AOT'ing 34 assemblies and bitcode/native compilation. Chromium 141.0.7390.37, Linux x64 Ubuntu 24.04, .NET SDK 10.0.404, wasm-tools installed for both modes.

| Measure | IL | AOT |
| --- | ---: | ---: |
| 983,040 update workload median ms | 90.6 | 5.9 |
| Large workload range ms | 89.4–91.9 | 5.8–6.0 |
| Small workload median ms | 2.8999 | 0.2999 |
| Alternate seed median ms | 2.7999 | 0.2 |
| Correct browser samples | 60/60 | 60/60 |
| Median startup-to-result ms | 1081.411575 | 500.668106 |
| Uncompressed published bytes | 8925179 | 18957208 |
| Total published bytes incl. compressed variants | 14968511 | 29814744 |
| Publish seconds | 30.41132 | 110.07696 |
| Large case median managed allocated bytes | 32784 | 32784 |

15.3559x ratio of large-workload median durations; 2.1240x uncompressed size. Three browser processes per mode, five repetitions per case. Minimal case below useful browser timer resolution; no ratio. Startup includes benchmark execution and localhost loading, not cold internet downloads. Build timing order/cache-sensitive. Synthetic integer CPU workload, not FPS, mobile or representative gameplay. Local restored SDK confirmed headless build 0 warnings/errors and 20/20 expected outcomes; no local browser/AOT workload execution. Candidate IL for iteration/AOT for performance previews remains provisional. Native mobile, actual Pages and direct WASM host alternative remain open. No independent review, final stack selection, production code or Work before P10.
