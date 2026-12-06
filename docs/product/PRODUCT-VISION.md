# P02.1 — Product vision proposal

Status: PARTIALLY APPROVED — owner approved V01 and V02 direction on 2026-12-06, plus material-driven spellcraft outside Hunts and cumulative gate-based Hunt cards under V07. V03–V06, detailed V07 and V08 remain open. No engine decomposition, target platform or technology is approved. The owner authorized entry into P02; all existing [non-negotiables](../memory/NON_NEGOTIABLES.md) remain binding. Historical inspiration and limitations are in the [P01 synthesis](../retrospective/P01-04-EVIDENCE-AND-SYNTHESIS.md) and [product history](../retrospective/P01-03-PRODUCT-HISTORY.md).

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

The owner chose to build WyrmForge, emphasizing magic creation and experimentation, satisfying visible growth in power, and overcoming defeat through later success. Hunt cards provide smaller, stackable upgrades when the player reaches the gate to the next area, rather than interrupting combat. The cumulative gains are substantial but must not overshadow the player's own crafted magic. The precise genre label, setting details and historical canon are not automatically approved. Candidate audience: players who enjoy exploration, experimenting with abilities, tactical environmental interaction and approachable action combat. Start single-player; multiplayer or competitive systems are not presumed.

Example player loop:
1. Create and customize magic outside the Hunt using found materials; prepare the build and choose an expedition objective.
2. Enter a coherent environment, observe its inhabitants and find a meaningful route.
3. Fight and explore the area without interrupting combat for card selection; use magic against enemies and the environment where appropriate.
4. Reach the gate to the next area for 2–3 cards (offer versus granted count to clarify), then experience cumulative increases in power in subsequent combat.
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
| V07 | Progression | **PARTIALLY APPROVED — material-driven spell customization outside Hunts; 2–3 smaller stackable cards per gate; cards support, not replace, crafted magic** | Whether 2–3 means offers or acquired cards, card lifetime, exact stacking, rarity, material retention, failure/reward rules and numerical balance remain open. |
| V08 | First proof / non-goals | Small coherent single-player slice before expansive content | Different scope only by explicit owner decision. |

## Proposed non-goals for first proof

Not a general-purpose engine marketplace/editor, MMO, multiplayer service, competitive seasons, giant world, six complete schools, universal destructibility, full ecosystem simulation, photorealism, cinematic campaign or all historical features. These are deferred/not assumed, not permanently forbidden. No browser engine implementation, old runtime reuse, or renderer choice; no architecture/technology approval in P02.

## P02 sequence and exit

P02.1: record this proposal and owner authorization to enter P02. P02.2: resolve owner choices on first game, world/agency and progression. P02.3: agree audience, platforms, controls, visual identity and first-playable scope/acceptance. P02.4: consolidate approved vision and explicit exclusions, record rationale and obtain owner approval before P03. Slices may be adjusted with owner agreement. No product proposal becomes canon merely because this document is merged.

## V01 — approved rationale and consequences

Owner response: “Eens, B” to the explicit three-option discussion (A game first; B platform + reference game; C platform first). B balances independent reusable engines with real gameplay evidence. This rationale describes the agreed option, not additional owner statements. Keep game rules, content and identity separate from reusable engine capabilities; evolve capabilities against actual needs of the reference game. A second game, generic editor or all engine domains are not prerequisites for the first playable proof. Engine granularity, contracts, implementation order and stack remain later decisions. The selection does not approve the proposed genre, art, gameplay, controls, devices or persistence.

## V02 and V07 — owner direction, 2026-12-06

The owner wants WyrmForge rather than a different reference game. Magic creation and experimentation must be a major central pillar, not a peripheral crafting feature. The owner emphasizes the satisfaction of larger explosions, higher damage numbers, becoming stronger, being defeated and later overcoming the challenge. World simulation serves enjoyable play rather than replacing that goal. During a Hunt, cards make the player stronger; move card decisions from combat to the moment the gate to the next area has been reached. Cards must be substantial upgrades but not overpowered. These are approved directions, not fixed balance values.

### V07 refinement — owner direction, 2026-12-06

The owner clarified that the player can fully customize magic outside Hunts, with customization earned through finding materials (grind). Material acquisition and spell creation are a major long-term motivation. Hunt cards must not be so cool or powerful that the player's own spell is overshadowed; they should not fundamentally change the magic. Cards may provide varied supporting benefits, such as auras, health regeneration, armor and increased area damage. The owner wants 2–3 cards per gate and smaller changes that add up through stacking. This supersedes the earlier emphasis on large individual card upgrades and the proposed spell-transforming additional projectile/burning-ground cards. Substantial power growth should arise cumulatively, while preserving the player's crafted spell identity. Do not silently interpret the requested 2–3 cards as either the number offered or the number acquired.

### Proposed design for discussion — not approved

- Spellcraft owns a spell's identity, mechanics and authored design. Cards supply run modifiers or bounded supporting effects; auras may be independent supporting effects, not replacements for the primary magic. Specific material recipes, visual customization rules, and the degree of customization are later design work; "fully customize" is a product intent, not unlimited arbitrary implementation.
- Gate rhythm: fight/explore → reach gate → safe card reward/choice → enter next area and experience cumulative power growth. Gate safety, number of offers versus actual awards and whether all gates reward cards are open.
- Prefer small readable buffs with meaningful cumulative impact; no card should make the player's material-earned spell feel obsolete. Candidate modifiers include magic damage, area radius, health, regeneration, armor, cast speed, movement and critical effects. These are examples, not an approved catalog. Avoid runaway multiplication and mandatory picks; ensure defenses cannot trivially become invulnerability.
- Example only: eight additive +8% damage cards on a 100-damage spell give 164 damage. This illustrates stacking rather than selecting a balance value. Per-stat stacking rules and caps require evidence and owner approval.
- Candidate material loop: find ingredients in expeditions, return, experiment with a spell, test it in the next Hunt. Avoid making material acquisition solely repetitive or dependent on an unbeatable encounter. Material sources, drop rates, recipes, losses on defeat, and whether secured materials persist are open.
- Proposed verification: compare before/after cards against the same enemies; test cumulative and cross-stat combinations; confirm crafted spell behavior and identity remain recognizable; evaluate whether upgrades feel rewarding, cards don't dominate crafting, and defeat leads to learning. Use deterministic simulations and real playtests; numerical limits are later balancing work.
- Card expiry at Hunt end is a recommendation, not yet approved. The owner distinguished outside-Hunt crafting from inside-Hunt rewards but did not explicitly approve expiry/retention rules.

Next discussion: clarify whether 2–3 cards per gate means cards to choose from or cards actually acquired. Then resolve card lifetime, material retention on success/failure, and V03 world/gate structure. Do not select art, controls, targets, architecture or first playable scope by implication.
