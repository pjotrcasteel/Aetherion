# P02.1 — Product vision proposal

Status: PARTIALLY APPROVED — owner approved V01 (Platform + Reference Game) on 2026-12-06; V02–V08 remain proposed/open. No new game feature, engine decomposition, target platform or technology is approved. The owner authorized entry into P02; all existing [non-negotiables](../memory/NON_NEGOTIABLES.md) remain binding. Historical inspiration and limitations are in the [P01 synthesis](../retrospective/P01-04-EVIDENCE-AND-SYNTHESIS.md) and [product history](../retrospective/P01-03-PRODUCT-HISTORY.md).

## Proposed north star

Aetherion enables games in living, physically coherent worlds where player actions have understandable, lasting consequences and different systems interact naturally. The first game proves that promise through an enjoyable experience rather than a collection of engine demonstrations.

**Approved direction V01:** Two distinct products: Aetherion is the reusable world-simulation and game platform; the first game is its concrete proving ground, with its own rules, content, identity and progression. WyrmForge is a historical reference, not the mandated title or exact specification of the first game. Build reusable capabilities against real game needs; do not attempt a universal commercial engine or a generic editor before proving the first game.

## Experience pillars (proposed)

| Pillar | Player promise | Failure to avoid |
| --- | --- | --- |
| Living world | Environment and inhabitants react to changes; the world has a coherent physical and ecological identity. | Scripted scenery pretending to be simulation; unlimited background simulation for its own sake. |
| Meaningful agency | Magic/tools change terrain, objects and tactical opportunities, with readable consequences. | Destruction as a cosmetic effect or an easy way to bypass all objectives. |
| Exploration and discovery | Routes, secrets, landmarks and risks matter; geography tells a story. | Empty procedural scale, disconnected arenas or identical generated layouts. |
| Deep but accessible play | Clear movement and danger, expressive combinations, choices that reward understanding rather than repetitive stat grinding. | Too many controls, unreadable effects or mandatory complexity before fun. |
| Coherent presentation | Visuals, sound, physical interaction and simulation agree; atmosphere supports play. | Beautiful screenshots with unreliable collision or poor real-device readability. |
| Persistent meaning | Durable consequences and progression have clear scope and rules. | Every temporary change accidentally becomes permanent, or persistence costs overwhelm gameplay. |

## First game — discussion baseline

Recommend exploring a dark-fantasy action-adventure/roguelite with spellcraft and connected expeditions, drawing on the strongest WyrmForge concepts without inheriting its old canon wholesale. This is a candidate, not an approved genre or setting. Candidate audience: players who enjoy exploration, experimenting with abilities, tactical environmental interaction and approachable action combat. Start single-player; multiplayer or competitive systems are not presumed.

Example player loop:
1. Prepare a small set of abilities and choose an expedition objective.
2. Enter a coherent environment, observe its inhabitants and find a meaningful route.
3. Encounter a problem with more than one viable response (combat, avoidance, environmental manipulation).
4. Act; the world responds consistently and legibly.
5. Find a discovery or reward, complete or leave the expedition, and retain only the consequences/progression appropriate to that game mode.
6. Make a meaningful improvement and choose the next expedition.

Illustrative moment: an obstacle blocks a route to a ruined crossing. The player can take an alternate path or break destructible material. That change affects physical traversal, possible water flow and enemy path choice if those systems are in scope. Light, sound and effects reflect actual outcomes. The interaction must be useful to the player, not a feature checklist. Mandatory objectives remain completable under documented rules. The world need not simulate every possible reaction, every object or every unloaded region.

## First playable proof (proposed, not implementation milestone approval)

A small complete expedition in one coherent environment: start, movement and exploration, one objective with at least two viable approaches, one understandable ability, one enemy behavior, one meaningful world interaction with actual physical consequences, completion/failure, and restart or return. Use temporary art until the gameplay works; a representative visual/readability slice is still required before claiming product quality. An isolated world demo is not this proof.

Proposed acceptance questions:
- Can a new player understand what to do and how to move without developer assistance?
- Do the two routes create a meaningful choice rather than a cosmetic variation?
- Does the environmental action change authoritative traversal and relevant actor behavior, with understandable feedback?
- Can the expedition reach its outcome without developer-only controls, and can it be repeated without corrupted state?
- Is the interaction responsive and readable on the eventual target device, under representative workload?
- Would the owner want to play again? Record qualitative feedback and blockers separately from automated correctness.

No fixed map dimensions, enemy count, session duration, frame rate or exact control scheme approved here. P02 subsequent slices define measurable experience criteria; P04/P05/P08/P09 refine architecture, target budgets, technical validation and milestones.

## Decision register

| ID | Topic | Recommendation for discussion | Alternatives / consequence |
| --- | --- | --- | --- |
| V01 | Platform vs product | **APPROVED — B: Platform + Reference Game (2026-12-06)** | Independent reusable engines proven in one concrete game; avoid both game-specific engine lock-in and years of speculative platform-only development. |
| V02 | First game | Dark-fantasy action-adventure/roguelite with spellcraft and expeditions | Different genre/setting, open-world sandbox, or different core loop; affects world needs. |
| V03 | World | Coherent physically interactive regions; meaningful persistent changes where relevant | Fully continuous open world, run-local expeditions, or hybrid; determine persistence semantics and scale. |
| V04 | Visual identity | Explore readable 2.5D stylized presentation with physically 3D world where useful | Full 3D or other style; don't confuse geometry representation with artwork/camera or select renderer here. |
| V05 | Controls | Low-friction movement with deliberate ability choices; optional aiming assist to investigate | Manual action, automatic combat or hybrid; test on real target inputs. |
| V06 | Platforms | Discuss mobile-first vs desktop-first; historical mobile goal is not automatically inherited | Mobile primary with desktop dev/play, desktop primary with mobile later, or both equally; changes technical and UX budget. |
| V07 | Progression | Meaningful new capabilities and discoveries, with explicit temporary/permanent boundaries | Persistent RPG, roguelite resets, or hybrid; decide failure/reward meaning. |
| V08 | First proof / non-goals | Small coherent single-player slice before expansive content | Different scope only by explicit owner decision. |

## Proposed non-goals for first proof

Not a general-purpose engine marketplace/editor, MMO, multiplayer service, competitive seasons, giant world, six complete schools, universal destructibility, full ecosystem simulation, photorealism, cinematic campaign or all historical features. These are deferred/not assumed, not permanently forbidden. No browser engine implementation, old runtime reuse, or renderer choice; no architecture/technology approval in P02.

## P02 sequence and exit

P02.1: record this proposal and owner authorization to enter P02. P02.2: resolve owner choices on first game, world/agency and progression. P02.3: agree audience, platforms, controls, visual identity and first-playable scope/acceptance. P02.4: consolidate approved vision and explicit exclusions, record rationale and obtain owner approval before P03. Slices may be adjusted with owner agreement. No product proposal becomes canon merely because this document is merged.

## V01 — approved rationale and consequences

Owner response: “Eens, B” to the explicit three-option discussion (A game first; B platform + reference game; C platform first). B balances independent reusable engines with real gameplay evidence. This rationale describes the agreed option, not additional owner statements. Keep game rules, content and identity separate from reusable engine capabilities; evolve capabilities against actual needs of the reference game. A second game, generic editor or all engine domains are not prerequisites for the first playable proof. Engine granularity, contracts, implementation order and stack remain later decisions. The selection does not approve the proposed genre, art, gameplay, controls, devices or persistence.

Next discussion: V02 — first game direction. Compare retaining the WyrmForge gameplay concept with a new setting using similar gameplay principles, or a substantially new gameplay concept. Recommend retaining the strongest dark-fantasy spellcraft/exploration ideas if the owner still wants them, with no automatic inheritance of old canon. Record the owner's choice before moving to world and progression.
