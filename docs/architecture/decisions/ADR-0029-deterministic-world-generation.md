# ADR-0029 — Deterministic world generation

- Status: Accepted architectural direction (P04.6.6), 2026-12-08.
- Owner approval: [issue #231](https://github.com/pjotrcasteel/Aetherion/issues/231).
- Related: [ADR-0008](ADR-0008-supporting-infrastructure.md), [ADR-0012](ADR-0012-state-lifetimes-and-consistency.md), [ADR-0013](ADR-0013-performance-first.md), [ADR-0026](ADR-0026-geological-and-ecological-distribution.md), [ADR-0028](ADR-0028-graph-based-world-generation.md).

## Decision

Use hierarchical independent random streams derived from stable world generation inputs, not a single mutable random generator shared by unrelated concurrent workloads. A master seed and versioned recipe/content/configuration inputs identify the initial generation. Logical domains (topology, geography, geology, ecology, landmarks, encounter placement) and stable region/chunk/feature identities provide candidate derivation scopes. The scope names are illustrative, not a mandatory schema. Changes to unrelated random consumption should not shift independent streams; genuine input dependencies may change outcomes.

Equivalent versioned inputs must reproduce equivalent initial authoritative generation regardless of chunk request order, worker count, permitted scheduling differences or presentation quality. Use stable feature identity and deterministic overlap/conflict resolution. No dependence on unstable process hashes, arbitrary collection iteration or job completion order. Select exact PRNG, seed derivation, coordinate representation, comparison semantics and supported platform equivalence after validation. A different seed enables variation, not a mathematical guarantee of a unique output. No guarantee of bitwise cross-platform floating point identity or full gameplay replay is established here.

## State and recovery

Separate original generation from committed runtime state. Loading a previously visited region must preserve destruction, resource collection, entity state, gate progression and other relevant changes. Regeneration is not authorization to reroll, duplicate rewards or resurrect defeated encounters. Seed plus authoritative changes is a candidate compact persistence strategy, with snapshots where appropriate. Preserve all relevant non-derivable owner state. P04.8 determines persistence representation, version compatibility, migration/fallback and recovery protocols; no indefinite support for older generators or automatic reconstruction using a newer incompatible generator is promised.

## Developer experience and validation

Owner emphasizes easier, better and faster development. Make generation defects reproducible from captured versioned inputs and relevant failure context; turn reproducible cases into focused regression fixtures. Initial generation reproduction does not reproduce arbitrary runtime defects without additional state, inputs and relevant execution evidence. Avoid unnecessary machinery; choose measured techniques within existing architecture constraints.

Proposed evidence: equivalent initial authoritative outputs under varied chunk/job order and worker counts; independence of unrelated random streams; multiple seed variety and required constraints; coherent cross-boundary features; restoration preserving modifications; captured defect inputs reproduce failures; measured generation latency and memory. Cross-platform equivalence, compatibility and exact test thresholds require P05/P08 validation.

Next P04.6.7 world streaming and region residency. No selected algorithm, storage format, production implementation, runtime evidence or independent review. Documentation self-review only; no ChatGPT Work before P10.
