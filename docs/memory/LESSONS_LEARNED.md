# Lessons learned

Initial register plus P01.1 source-backed findings; full retrospective remains open.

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
