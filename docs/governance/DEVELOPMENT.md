# Development governance

Work at a deliberate pace. One active scoped issue and corresponding PR at a time unless the owner explicitly agrees otherwise.

1. Reconcile context and authorization. Define acceptance criteria and scope in the issue.
2. Inspect baseline and applicable decisions. Create a small branch from current main.
3. Implement only the approved scope. Record discovered defects; fix in the same PR if truly in scope, otherwise create a focused follow-up and prioritize blocking defects before advancing.
4. Run relevant checks and inspect the actual diff; obtain independent review where available/required. Self-review is not independent review. Resolve findings.
5. Update relevant documentation, evidence and handover before merge. Check CI results and required approvals; never bypass failing checks or claim unrun tests.
6. Merge the reviewed head only if authorized and gates are satisfied. Verify main and issue state; close only completed issues. Delete the merged branch when supported, otherwise report cleanup as pending.
7. Record verification references and next authorized action. Do not advance to a new preparation phase without owner approval.

P00 is documentation-only bootstrap; check content, links, scope and repository state. No runtime tests are applicable. The initial empty repository requires a minimal first commit before a PR can exist. Automated enforcement and independent-review policy are not yet installed; report that limitation honestly.

Avoid permanent workarounds, broad unrelated fixes, speculative abstractions, unnecessary files and parallel unfinished PRs. No production code until the preparation gate is satisfied.
