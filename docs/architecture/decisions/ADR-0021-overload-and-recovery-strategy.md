# ADR-0021 — Overload and recovery strategy

- Status: Accepted architectural direction (P04.5.4), 2026-12-08; gameplay-integrated recovery windows are proposed, not accepted mechanics.
- Owner approval: [issue #213](https://github.com/pjotrcasteel/Aetherion/issues/213).
- Related: [ADR-0013](ADR-0013-performance-first.md), [ADR-0017](ADR-0017-failure-handling-and-contract-evolution.md), [ADR-0018](ADR-0018-simulation-clock-and-adaptive-workloads.md), [ADR-0019](ADR-0019-adaptive-performance-controller.md), [ADR-0020](ADR-0020-dependency-aware-workload-scheduling.md).

## Decision

Accept graceful degradation, bounded catch-up and gradual automatic recovery. When safe workload adjustment cannot maintain capacity, defer eligible work and reduce optional presentation; bound catch-up to avoid an escalating backlog. Under critical pressure, allow controlled simulation slowdown relative to elapsed real time or a safe pause without changing the fixed timestep or skipping mandatory authoritative work. Preserve collision correctness, combat, loot/progression, owner boundaries and actual 1:1 voxel scale. Protect valid committed state. Resume and restore optional quality gradually with hysteresis.

Illustrative escalation: normal, pressure, overload, severe overload, critical. These are conceptual tiers, not selected thresholds, performance targets or a fixed state machine. Prioritize according to dependencies and required outcomes. Bounded catch-up is not authorization to discard accepted inputs or required gameplay operations. Input acceptance, time accounting, safe pause boundaries, backlog capacity, resumability and critical thermal/OS suspension handling require explicit protocols. Do not promise that all workloads can meet real-time deadlines under arbitrary load.

## Owner proposal — gameplay-integrated recovery windows

Owner suggested clever gameplay moments functioning as a natural pause, for example an abrupt Wyrm fly-up. Preserve this idea for later investigation. Candidate examples include using existing aerial phases, gate transitions, Essence Absorption, area transitions or other naturally quieter moments to schedule eligible work, prepare chunks, clean resources or complete a save. These moments are not guaranteed to be low-cost; verify actual CPU/GPU/memory headroom and avoid increasing sustained thermal pressure by maximizing work during recovery.

Aetherion may expose generic capacity-pressure/recovery-window signals through contracts. WyrmForge owns encounter rules and determines whether any game-specific adaptation is allowed. No automatic device-driven attack, boss phase, cooldown, damage, loot or difficulty change is approved. Prefer existing gameplay windows before considering new mechanics. Any gameplay change requires separate explicit owner approval, fair and coherent outcomes, and validation; do not make safe overload recovery depend on a window being available. No game-specific knowledge in the Kernel. Exact signal, timing, eligibility, determinism and presentation behavior remain open.

## Consequences and validation

- Next P04.5.5 defines world/simulation lifecycle and safe suspension. Persistence/recovery is elaborated in P04.8; workload measurements and thresholds in P04.9/P05.
- Verify bounded backlog and catch-up, correct fixed-step progression, input and reward consistency, safe pause/resume, gradual recovery without oscillation, and required outcomes under pressure. Test candidate recovery windows for measurable headroom and gameplay integrity before adoption. No executed evidence.
- No new gameplay, selected technology, numerical budgets, production implementation or ChatGPT Work before P10. Documentation self-review only.
