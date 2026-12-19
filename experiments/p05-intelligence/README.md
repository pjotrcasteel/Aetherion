# P05.7 — isolated creature intelligence scheduling probe

Compare a per-tick scan against bounded round-robin routine visits and reduced/dormant cadence, retaining intentions and handling explicit mandatory observations before optional work. This is a deliberately small deterministic policy model, not an actual perception, navigation, combat or physics engine. Position updates are observed external input; the policy does not move creatures. Hazard/encounter counts are proxies for processing required inputs, not executed combat. The reference and adaptive implementations share decision semantics and use the same event stream.

Run `dotnet run --project IntelligenceChecks.csproj -c Release -- evidence`. The output includes stepwise state traces and 30 paired measured samples after two warmup pairs per population. Timing excludes construction, verification and serialization; count the entire routine visit scan as well as policy calls. The rotating optional budget bounds visits, not total work or a real-time deadline. Mandatory inputs are intentionally uncapped in this probe; overload admission remains outside it. Exact-head CI and independent review are required before acceptance.

Naturalness, visible motion, sensory-query cost, realistic encounters, movement, actual device/thermal measurements and final workload policy are not established by this prototype.
