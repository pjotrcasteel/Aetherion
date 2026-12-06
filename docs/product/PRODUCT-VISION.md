# P02.1 — Product vision proposal

Status: PARTIALLY APPROVED — owner approved V01 and V02 direction on 2026-12-06, plus gate-based Hunt card timing and balance intent under V07. V03–V06, detailed V07 and V08 remain open. No engine decomposition, target platform or technology is approved. The owner authorized entry into P02; all existing [non-negotiables](../memory/NON_NEGOTIABLES.md) remain binding. Historical inspiration and limitations are in the [P01 synthesis](../retrospective/P01-04-EVIDENCE-AND-SYNTHESIS.md) and [product history](../retrospective/P01-03-PRODUCT-HISTORY.md).

## Proposed north star

Aetherion enables games in living, physically coherent worlds where player actions have understandable, lasting consequences and different systems interact naturally. The first game proves that promise through an enjoyable experience rather than a collection of engine demonstrations.

**Approved direction V01:** Two distinct products: Aetherion is the reusable world-simulation and game platform; the first game is its concrete proving ground, with its own rules, content, identity and progression. WyrmForge is now the selected reference game (V02); its old canon is not automatically inherited. Build reusable capabilities against real game needs; do not attempt a universal commercial engine or a generic editor before proving the first game.

## Experience pillars (proposed)

| Pillar | Player promise | Failure to avoid |
| --- | --- | --- |
| Living world | Environment and inhabitants react to changes; the world has a coherent physical and ecological identity. | Scripted scenery pretending to be simulation; unlimited background simulation for its own sake. |
| Meaningful agency | Magic/tools change terrain, objects and tactical opportunities, with readable consequences. | Destruction as a cosmetic effect or an easy way to bypass all objectives. |
| Exploration and discovery | Routes, secrets, landmarks and risks matter; geography tells a story. | Empty procedural scale, disconnected arenas or identical generated layouts. |
| Deep but accessible play | Clear movement and danger, expressive combinations, choices that reward understanding rather than repetitive stat grinding. | Too many controls, unreadable effects or mandatory complexity before fun. |
| Coherent presentation | Visuals, sound, physical interaction and simulation agree; atmosphere supports play. | Beautiful screenshots with unreliable collision or poor real-device readability. |
| Persistent meaning | Durable consequences and progression have clear scope and rules. | Every temporary change accidentally becomes permanent, or persistence costs overwhelm gameplay. |

## First game — WyrmForge (approved direction)

The owner chose to build WyrmForge, emphasizing magic creation and experimentation, satisfying visible growth in power, and overcoming defeat through later success. Hunt cards provide substantial but not overpowered upgrades when the player reaches the gate to the next area, rather than interrupting combat. The precise genre label, setting details and historical canon are not automatically approved. Candidate audience: players who enjoy exploration, experimenting with abilities, tactical environmental interaction and approachable action combat. Start single-player; multiplayer or competitive systems are not presumed.

Example player loop:
1. Prepare a small set of abilities and choose an expedition objective.
2. Enter a coherent environment, observe its inhabitants and find a meaningful route.
3. Fight and explore the area without interrupting combat for card selection; use magic against enemies and the environment where appropriate.
4. Reach the gate to the next area, choose a meaningful Hunt card upgrade, then experience the increased power in subsequent combat.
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
| V02 | First game | **APPROVED DIRECTION — WyrmForge; central magic creation and experimentation; satisfying power growth and earned victories** | Exact lore, combat mechanics, genre label and old canon remain open. |
| V03 | World | Coherent physically interactive regions; meaningful persistent changes where relevant | Fully continuous open world, run-local expeditions, or hybrid; determine persistence semantics and scale. |
| V04 | Visual identity | Explore readable 2.5D stylized presentation with physically 3D world where useful | Full 3D or other style; don't confuse geometry representation with artwork/camera or select renderer here. |
| V05 | Controls | Low-friction movement with deliberate ability choices; optional aiming assist to investigate | Manual action, automatic combat or hybrid; test on real target inputs. |
| V06 | Platforms | Discuss mobile-first vs desktop-first; historical mobile goal is not automatically inherited | Mobile primary with desktop dev/play, desktop primary with mobile later, or both equally; changes technical and UX budget. |
| V07 | Progression | **PARTIALLY APPROVED — substantial but balanced Hunt cards at gates to next areas, not during combat** | Card duration, offer count, stacking, rarity, permanent progression, failure/reward rules and numerical balance remain open. |
| V08 | First proof / non-goals | Small coherent single-player slice before expansive content | Different scope only by explicit owner decision. |

## Proposed non-goals for first proof

Not a general-purpose engine marketplace/editor, MMO, multiplayer service, competitive seasons, giant world, six complete schools, universal destructibility, full ecosystem simulation, photorealism, cinematic campaign or all historical features. These are deferred/not assumed, not permanently forbidden. No browser engine implementation, old runtime reuse, or renderer choice; no architecture/technology approval in P02.

## P02 sequence and exit

P02.1: record this proposal and owner authorization to enter P02. P02.2: resolve owner choices on first game, world/agency and progression. P02.3: agree audience, platforms, controls, visual identity and first-playable scope/acceptance. P02.4: consolidate approved vision and explicit exclusions, record rationale and obtain owner approval before P03. Slices may be adjusted with owner agreement. No product proposal becomes canon merely because this document is merged.

## V01 — approved rationale and consequences

Owner response: “Eens, B” to the explicit three-option discussion (A game first; B platform + reference game; C platform first). B balances independent reusable engines with real gameplay evidence. This rationale describes the agreed option, not additional owner statements. Keep game rules, content and identity separate from reusable engine capabilities; evolve capabilities against actual needs of the reference game. A second game, generic editor or all engine domains are not prerequisites for the first playable proof. Engine granularity, contracts, implementation order and stack remain later decisions. The selection does not approve the proposed genre, art, gameplay, controls, devices or persistence.

## V02 and V07 — owner direction, 2026-12-06

The owner wants WyrmForge rather than a different reference game. Magic creation and experimentation must be a major central pillar, not a peripheral crafting feature. The owner emphasizes the satisfaction of larger explosions, higher damage numbers, becoming stronger, being defeated and later overcoming the challenge. World simulation serves enjoyable play rather than replacing that goal. During a Hunt, cards make the player stronger; move card decisions from combat to the moment the gate to the next area has been reached. Cards must be substantial upgrades but not overpowered. These are approved directions, not fixed balance values.

### Proposed design for discussion — not approved

- Two complementary layers: player-designed spells outside the Hunt, with Hunt card upgrades modifying the build during the journey. Whether card effects expire on exit/death or unlock lasting research remains open.
- Gate rhythm: fight/explore → reach gate → safe card choice → enter next area and experience the upgrade. The exact gate safety/pause/activation rules and whether all gates reward cards are open.
- Cards should create visibly noticeable changes (impact size, damage, extra projectiles, secondary effects, etc.), not tiny invisible increments. Offer viable alternatives appropriate to the existing spell build; avoid mandatory picks, runaway multiplicative stacking and unlimited chained procs. Preserve readable telegraphs, meaningful challenge and attainable recovery. No exact percentages, offer count or rarity design approved.
- Example candidate cards: larger blast with higher damage; additional smaller projectile; burning ground after impact. These illustrate different upgrade identities, not final mechanics or stats. Avoid turning every upgrade into a mandatory penalty or scaling opponents so tightly that the player never feels stronger.
- Proposed verification: compare before/after cards against the same enemies; test build combinations and repeated offers; evaluate whether upgrades feel impactful and defeat leads to learning rather than arbitrary difficulty. Use deterministic simulations and real playtests; numerical limits are later balancing work.

Next discussion: V07 card lifetime and the relationship between permanent spellcraft and in-Hunt power; V03 world/gate structure remains open. Do not select the art, controls, targets, architecture or first playable scope by implication.
