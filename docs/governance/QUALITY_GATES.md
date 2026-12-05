# Quality gates

## P00 documentation acceptance
- Every mandatory context document exists and internal links resolve.
- Owner requirements and proposals are clearly distinguished.
- Recovery, handoff, issue management, scope and stop rules are explicit.
- No production code or claims of unperformed testing.
- Inspect actual PR diff, verify merge and main contents, and reconcile issue/branch state.

## Future implementation gates (design and enforce during preparation)
- C# engine implementation; dependency rules enforced by automated architecture checks.
- No direct or indirect references between engine implementations. No shared mutable authority or presentation-to-simulation mutation.
- Unit, contract and Kernel integration tests for affected behavior; targeted regression tests for defects.
- Determinism/replay checks where applicable, bounded resource usage and measured performance against agreed budgets.
- Relevant target-device verification when platform behavior matters.
- Required CI checks and approvals pass; independent review is accurately labeled.
- All changed documents and acceptance evidence up to date; clean merge and main re-verification.

These future gates are not implemented or passed today. Establish concrete test tools and thresholds during P05–P08. A missing test or approval is a blocker where required, not a reason to invent evidence.
