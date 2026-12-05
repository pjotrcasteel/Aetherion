# Mandatory cross-session handover

## Start / recovery gate
1. Identify repository and current main SHA. Check open PRs, issues, active branches, latest merged work and CI evidence. If access is missing, report it; do not reconstruct from imagination.
2. Read AGENTS.md and all linked mandatory project records. Recover owner intent, non-negotiables, approved vs proposed decisions, current phase and next authorized task.
3. Compare handover and current state with source and GitHub. Inspect the active issue, relevant diffs and actual test results. Treat stale records as stale; never guess that a PR merged.
4. Summarize recovered context (baseline SHA, phase, issue, key constraints, known blockers, next action). If conflict affects scope or architecture, resolve it with owner before modifying that area. Do not silently advance a phase.
5. Resume only the authorized task.

## During work / checkpoint
- Record new owner requirements immediately in the relevant durable file; record their rationale and status. Update ADRs only for approved changes; list proposals separately.
- At each PR, update current state and handover with evidence, issue/PR references, actual changes, remaining work and next authorized action. Keep them compact; archive history in Git/ADRs/issues.
- Before a session ends, persist unfinished work to a scoped branch/PR when appropriate, including exact head SHA and test status. Never invent completion to make the handover neat.
- After merge, verify main and issue state. A file cannot contain its own final commit SHA; use live Git metadata and linked PR evidence instead. Record exact checked SHA in PR/issue evidence or a subsequent checkpoint.

## Handover minimum
Repository, branch/verified baseline, active phase/issue, completed work, evidence and unrun checks, decisions and reasons, new owner requirements, blockers, open PRs, exact next authorized action and prohibited actions.

## Authority
Most recent explicit owner decisions define intent; approved architecture and non-negotiables constrain work; roadmap and issue acceptance define scope; handover and chat summaries are contextual aids. Source, commit history, actual PR state and test output establish implementation facts. Conflicts require reconciliation, not silent reinterpretation. Avoid duplicate authoritative trackers.

## New chat prompt
Resume https://github.com/pjotrcasteel/Aetherion. Read AGENTS.md and execute the mandatory recovery procedure in docs/governance/HANDOVER_PROTOCOL.md. Verify repository state against the project memory and resume only the next authorized action. Do not change architecture, technology, scope or preparation phase without owner approval.

Success means a fresh session with repository access can resume without prior chat history.
