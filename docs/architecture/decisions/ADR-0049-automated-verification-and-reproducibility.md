# ADR-0049 — Automated verification and reproducibility

- Status: Accepted architectural direction (P04.9.3), 2026-12-08.
- Owner approval: [issue #273](https://github.com/pjotrcasteel/Aetherion/issues/273).
- Related: [ADR-0008](ADR-0008-supporting-infrastructure.md), [ADR-0013](ADR-0013-performance-first.md), [ADR-0016](ADR-0016-contract-registration-and-isolation.md), [ADR-0029](ADR-0029-deterministic-world-generation.md), [ADR-0043](ADR-0043-crash-safe-checkpoint-publication-and-recovery.md), [ADR-0047](ADR-0047-performance-observatory-and-validation-workloads.md), [ADR-0048](ADR-0048-adaptive-device-profiles-and-performance-budgets.md), [quality gates](../../governance/QUALITY_GATES.md).

## Context and alternatives

Documentation and code review alone do not reliably enforce architectural boundaries during ongoing human or AI-assisted development. Testing every change solely through the full graphical game creates slow feedback and difficult reproduction. Prefer executable architectural constraints and layered, reusable verification, with targeted real-device and owner playtests where necessary.

## Decision

Automate enforcement of the C# engine implementation foundation, direct and indirect dependency restrictions, Kernel-mediated communication, contract registration, single authoritative state ownership, simulation/presentation independence and replaceable engine contracts. Detect forbidden references and unauthorized mutation paths where possible; complement static checks with negative tests, runtime contract/integration evidence and review for properties not fully statically provable. Do not equate passing dependency checks with complete architectural correctness.

Use fast unit and architecture tests, owner/engine contract and substitution tests, Kernel-mediated headless integration scenarios, complete Hunt acceptance scenarios and actual device/playtest evidence. Prefer headless execution for suitable correctness tests. Aetherion supplies reusable scenario mechanisms, controlled time, seeded inputs and evidence capture; WyrmForge supplies domain scenarios and expected outcomes. Do not require a separate production test engine or mandate that every test exercise the renderer.

## Reproducibility and diagnostic capture

Capture sufficient relevant versioned context to turn defects into regression scenarios: build and content/configuration identity, initial seed, required owner state, simulation time, relevant inputs and execution/ordering context when needed. A seed alone reproduces initial generation under its approved constraints, not arbitrary runtime interactions. Investigate bounded diagnostic buffers, targeted capture and replay where supported; no mandatory full event sourcing, exhaustive recording or guarantee of bitwise determinism across arbitrary platforms. Specify the relevant equivalence criteria and retain necessary invariants. Test capture overhead, data lifetimes and failures. Reuse existing Diagnostics, Profiler and Testing Framework responsibilities without bypassing authority.

## Consequences and validation

Implementation PRs must supply applicable architecture, behavior, regression, performance and documentation evidence under the future enforced quality gates. Distinguish unrun, failed and passing checks, actual device measurements and synthetic evidence, and self-review from independent review. No claims of absence of all regressions from passing tests. Define concrete test tools, CI policy and numerical thresholds through P05/P07/P08; use representative workloads and preserve required gameplay. P04.9 direction consolidated; P04 architecture review and explicit owner exit approval remain required before P05. Documentation self-review only; no runtime validation, independent review, selected framework, production implementation or ChatGPT Work before P10.
