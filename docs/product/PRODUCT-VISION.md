# P02 — Product vision and decision history

Status: **P02 accepted by the owner on 2026-12-07; P03 authorized.** This current overview consolidates the individual approved decisions through V08.52. Detailed decisions and their qualifications below remain authoritative; older proposals and examples are historical where superseded. The owner explicitly approved the audience, single-player first-playable scope, exclusions and A01–A10 acceptance outcomes on 2026-12-07 ([issue #151](https://github.com/pjotrcasteel/Aetherion/issues/151)). These outcomes are requirements for future verification, not completed tests. No production implementation, new architecture or technology choice is authorized.

## P02.4 — Consolidated product vision (owner accepted)

### Purpose and audience

Aetherion is a reusable C# world-simulation and game platform, proven through WyrmForge as its first reference game (V01–02). Build reusable capabilities against actual game requirements, not a speculative universal engine. WyrmForge centers on magical experimentation, exploration, visible power growth, earned victory and physical world interactions. Approved audience: players who enjoy accessible action combat, build experimentation, environmental tactics and replayable exploration. First playable is a single-player experience; multiplayer and competitive systems are outside its scope. The audience wording and explicit first-playable exclusions were approved at P02 exit.

### Approved product direction

| Area | Consolidated direction | Decision references |
| --- | --- | --- |
| Presentation and access | Isometric 2.5D pixel art in a physically spatial world; mobile-first portrait, readable cooldowns and simple controls. Shareable GitHub Pages playtest always uses mobile layout, including desktop keyboard/mouse; feasibility must be demonstrated without changing C# engine requirements. | V04–06, V08.46–48 |
| World and agency | Ordinary Hunts reset between runs; a distinct persistent-world mode is a later direction. Select an archetype-associated region, explore branching routes in an open-looking coherent landscape. Gather tangible resources; destruction changes the actual world. | V03, V07, V08.37–42 |
| Terrain | Hybrid procedural natural geography with authored landmarks, coherent geology/ecology and progressive school/tier influence. Same seed, generation version and inputs reproduce the initial world. WorldPainter/World Machine are research references only. Destructible voxels remain at 1:1 source-pixel scale; no enlargement to fix traversal. | V08.37–42, V08.46 |
| Movement and combat | Automatic offensive baseline plus manual aiming/casting and environmental targeting. Automatic step, vault, climb and safe descent where physically possible, without complex controls. Uncontrolled falls may cause impact damage; creatures follow consistent physical principles. | V05, V08.28–31, V08.46–48 |
| Living world | Creature-specific perception, awareness, movement, memory, relationships and meaningful environmental interaction; ordinary rewards and earned XP use simple eligibility rules. Enemies including Rares and bosses can damage terrain; fair counterplay and progression remain intact. | V08.29–36 |
| Hunt choices | Environmental clues and optional risk/reward exploration, no artificial deadline or mandatory grind. One safe gate before mandatory Bell Warden and Ashfang in Fire Tier I; optional chance-based Reliquary; typical completed Hunt 15–25 minutes. | V08.2–4, V08.13–14, V08.37–45, V08.50–51 |
| Magic and crafting | Material-driven permanent attributes, behaviour and appearance. Six schools as long-term direction; final naming open. Common/Uncommon/Rare are crafting inputs without special inherent properties; only Epic/Legendary may have special properties. Advanced cross-school magic later. | V07, V08.5–8, V08.25–27 |
| Permanent progression | Main Spell levels 1–5 with 0/1/2/3/5 mutator sockets; research and equipping separate. Character XP/level award shared Arcane Points; independent School Mastery and actual investment govern deeper Web access. Permanent node discovery, earned material-cost respec, finite regular point budget, general cross-school bonuses and conditional spell/mutator effects. Minor/Major/Keystone/Mutator/Legendary types; school and hybrid Legendaries later. | V08.8–9, V08.15–24, V08.48–49 |
| Temporary progression | At the safe gate, immediately bank collected materials, then two or three sequential one-of-three card picks. Cards-first UI; smaller cumulative bonuses support rather than replace crafted magic. No default gate healing; recovery requires applicable earned effects. Selected permanent and card effects reinforce one another, including environmental resilience. | V07, V08.12, V08.14–16, V08.49 |
| Wyrm progression | Five independent tiers per school, increasingly powerful and challenging; exponential power direction, not fixed numerical multiplier. Legitimate victory unlocks next tier of same school; earlier tiers replayable. Wyrm-exclusive material origin preserved. Essence Absorption variants communicate part of rewards, full result screen confirms them. | V08.7–11, V08.13, V08.28–30, V08.39 |
| Lifecycle | Pause/resume same Hunt and state, no rewind or reroll. Death or abandonment loses unbanked loot and temporary cards; earned XP/mastery and secured progression remain. Legitimate Wyrm defeat immediately secures remaining materials and earned Wyrm rewards independently of presentation. No duplicated payouts. | V08.10–12, V08.17, V08.23, V08.51 |



### Owner refinement — one-way Hunt progression (2026-12-08)

Accepted: freedom to explore and locally backtrack inside an area; every main progression route leads forward toward the next gate or required encounter. Once the player crosses a gate into the next area, the gate depowers for that Hunt and return to previous areas is forbidden. Required miniboss defeat remains a prerequisite for the final Wyrm, including under terrain destruction. Existing banking/card rules and reward integrity remain binding. Fire Tier I still has exactly one safe gate before Bell Warden and Ashfang; the chance-based Reliquary remains optional. Extend A05/A06/A07 with one-way transition, no progression bypass and restoration of the committed transition on recovery. No mandatory exploration of every optional route.

Future higher tiers: owner wants variable, scalable webs of meaningful choices, risk/reward and safe points. Owner clarified ([issue #227](https://github.com/pjotrcasteel/Aetherion/issues/227)) that all mentioned node counts are merely examples, not a target, range, ceiling or fixed tier-to-count mapping. Actual supported scale requires measured resource budgets. No fixed duration, gate count, UI or implementation commitment. Higher-tier content remains outside the first playable. Concrete route semantics and graph architecture require approval. See [ADR-0027](../architecture/decisions/ADR-0027-one-way-hunt-progression-constraints.md) and [issue #225](https://github.com/pjotrcasteel/Aetherion/issues/225).

### First playable — Fire Tier I (approved scope, V08.50–52)

A complete replayable Hunt, not an engine demo. Start on a forest path and gradually approach volcanic terrain. Preparation includes material-driven offensive magic and Flame Barrier bound to a configurable Blood Rune before the Hunt. When alive and below the threshold, the barrier activates automatically if available, absorbs damage until capacity or duration expires, and can reactivate after cooldown if the condition remains true. No manual override or retroactive rescue from fatal damage before activation.

Explore and gather, use deliberate environmental attacks and normal/Elite combat. Support all seven Fire creatures (The Hollowed, Ashling, Mire Hound, Penitent, Ash Slinger, Ash Priest, Drowned Wraith), each Elite-eligible using its base model. The Reliquary is a rare optional ritual encounter (wards, corruption, escalating rites, physical destruction); support both Hunts with and without it. Safe gate banks materials and provides card choices. Mandatory Bell Warden (ominous tolling, physical smash/shockwave, magical Toll, Rally and cracked-bell escalation) must be defeated before Ashfang (ground/aerial combat and volcanic fury). No destructive progression bypass; retain fair counterplay and reachable required objectives. Legitimate victory triggers Essence Absorption and the result/return flow. The generated geography and encounter order beyond required milestones remain variable, not a fixed map or script.

The permanent loop includes the Main Spell level 1→2 upgrade and first socket, research and equip a compatible mutator, and approximately 15–25 functional Fire Web nodes including Minor, Major, at least one Keystone and at least one Mutator. Earned XP/mastery, first Arcane Point attainable before Wyrm victory, permanent discovery and material-cost respec are in scope. Demonstrate earned build improvements in a later Hunt. A fresh-build victory is possible but challenging; meaningful failed Hunts can still advance the mage. No compulsory losses, arbitrary spell-level entry locks or guaranteed upgrade every attempt.

### First-playable acceptance checklist (owner approved)

These are product outcomes to verify later, not completed tests or a release commitment. Exact sampling, quantitative tolerances, device profiles, tools and performance thresholds belong to P04/P05/P08/P09.

| ID | Evidence to obtain |
| --- | --- |
| A01 | A new player understands portrait controls, cooldowns and preparation, completes a Hunt without developer controls and can repeat it. Actual mobile touch/readability and performance, plus representative desktop mobile-layout preview. |
| A02 | Multiple reproducible initial Fire worlds show meaningful differences, coherent landforms/resources/habitats, gradual volcanic influence, optional detours and environmental clues. Evaluate all nine V08.42 criteria through automated checks, visual review, playtests and representative device measurements. |
| A03 | Real gathering/destruction, collision, actor response and physical consequences agree. Traverse small steps, slopes, low obstacles and climbable deep craters with ordinary movement; contrast safe descent with collapse/knockback-induced falls. Preserve 1:1 voxel scale, impassable surfaces and meaningful hazards. |
| A04 | Exercise all seven creature roles and Elite eligibility, representative perception/memory/ecology and enemy terrain destruction. Show optional Reliquary presence/absence, distinct ritual mechanics and eligible rewards. |
| A05 | Exactly one safe gate before Bell Warden and Ashfang. Immediate one-time banking, two or three sequential choices, correct temporary stacking and no default healing. Exercise earned recovery under its agreed later effect rules. |
| A06 | Mandatory Bell Warden defeat enables Ashfang access; alternate routes/destruction cannot bypass it or permanently block required progression. Distinct bosses, recognizable signature mechanics, physical damage and fair counterplay. |
| A07 | Failure before/after gate, abandonment, pause/resume during combat and card selection, and interruption during Essence Absorption preserve the approved lifecycle and reward outcomes without rewind/reroll/duplication. Verify Wyrm-exclusive provenance and legitimate tier unlock, not playable Tier II. |
| A08 | Craft and bind Flame Barrier; verify eligible automatic activation, bounded absorption, expiry, cooldown, low-health reactivation and no retroactive rescue. Readable feedback and no manual override. |
| A09 | Earn first Arcane Point without victory, retain earned progress after death, unlock level 2 and a socket, research/equip a compatible mutator, make meaningful Fire Web choices and earned respec; observe an earned improvement in a later Hunt. No bypass of research, prerequisites or point budget. |
| A10 | Representative fresh and improved builds demonstrate achievable but challenging victory, meaningful earned progress and optional risk/reward. Assess typical 15–25 minute completion pacing, satisfaction, replay motivation and balance via owner/tester playtests. No fixed attempt count or artificial timer. |

### Explicit exclusions and future direction (owner approved)

First playable is Fire Tier I only. Defer playable higher tiers and other schools, advanced hybrid spellcraft and rune combinations, Legendary activation, Ascension, longer expeditions and Endless Mode, separate persistent-world mode and possible alchemy. Future Rare variety is intended; no fixed per-school roster quota. No requirement for full geological/ecological simulation, universal destructibility, multiplayer/competitive services, a universal editor or all historical features. Deferred does not mean rejected. Historical V1/V2 code, numerical balance, asset licenses, arena rules and implementation are not adopted.

### Remaining design and verification work

The current [open questions](../memory/OPEN_QUESTIONS.md) distinguish pending approval, later product detail, technology, architecture and validation. Numerical balance, specific recipes, node/card contents, creature parameters, visual/audio assets, final naming, exact inputs, runtime contracts and physical device evidence are not decided by this consolidation. The [non-negotiables](../memory/NON_NEGOTIABLES.md) and [architecture direction](../architecture/ARCHITECTURE.md) remain binding. P03 requires explicit owner approval; P10 remains the production implementation gate.

Detailed supporting documents: [creature concepts](CREATURE-CONCEPTS.md), [terrain generation references](TERRAIN-GENERATION-REFERENCES.md), [spellcraft progression](SPELLCRAFT-PROGRESSION.md), [Wyrm progression](WYRM-PROGRESSION.md).

---

## Historical P02.1–P02.3 decision record

The original discussion record follows. Its dated approvals remain valid; earlier proposed scope, open items and sequencing statements must be read in light of later approved decisions. P02.4 does not erase the detailed record or settle unapproved examples.

### Original P02.1 proposal status (historical)

Status: PARTIALLY APPROVED — owner approved V01 and V02 direction on 2026-12-06, plus material-driven archetype spellcraft outside Hunts, rarity properties, advanced hybrid magic and cumulative multi-pick Hunt cards under V07. V03 partially approved (hybrid world, archetype-region selection before Hunts, branching Hunts with an open-world appearance, safe gates, exploration and consequential resource gathering); gate UX prioritizes cards before the material overview, and gates permanently secure gathered materials; death loses only unbanked loot and temporary Hunt Cards; V06 mobile-first and GitHub Pages playtest direction approved; portrait primary orientation approved under V04/V06; V05 hybrid combat with clearly visible spell cooldowns approved; V04 isometric 2.5D pixel-art direction approved; V08 complete first Hunt with support for optional hidden chance-based Rare encounters, occasional Elite variants of normal enemies, a miniboss and final Wyrm with one gate before miniboss and Wyrm approved as scope direction; owner additionally proposes procedural generation with a handcrafted feel in the first Hunt; Fire-first approved, every Hunt starts on a forest path and increasingly reflects its archetype toward the Wyrm; detailed V03–V08 decisions and final P02 acceptance remain open. No engine decomposition, runtime or renderer technology is approved. The owner authorized entry into P02; all existing [non-negotiables](../memory/NON_NEGOTIABLES.md) remain binding. Historical inspiration and limitations are in the [P01 synthesis](../retrospective/P01-04-EVIDENCE-AND-SYNTHESIS.md) and [product history](../retrospective/P01-03-PRODUCT-HISTORY.md).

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
1. Create and customize magic outside the Hunt using found materials; prepare the build and choose a world region associated with a magic archetype before starting the Hunt.
2. Enter the selected region, find its archetype-associated materials, observe its inhabitants and explore meaningful branching routes in an open-looking, coherent environment.
3. Fight and explore the area without interrupting combat for card selection; use magic against enemies and the environment where appropriate.
4. Reach the safe gate, interact to complete n sequential card selections (n=2–3; three offers and one acquired card per round), review gathered materials and secure them permanently at the gate, then choose the next route/area and proceed with cumulative increases in power.
5. Find a discovery or reward, complete or leave the expedition, and retain only the consequences/progression appropriate to that game mode.
6. Make a meaningful improvement and choose the next expedition.

Illustrative moment: an obstacle blocks a route to a ruined crossing. The player can take an alternate path or break destructible material. That change affects physical traversal, possible water flow and enemy path choice if those systems are in scope. Light, sound and effects reflect actual outcomes. The interaction must be useful to the player, not a feature checklist. Mandatory objectives remain completable under documented rules. The world need not simulate every possible reaction, every object or every unloaded region.

## First playable proof (owner scope direction; detailed design proposed, not implementation authorization)

The first playable proof must cover a complete small Hunt through the final Wyrm, including support for a rare encounter, occasional Elite variants of normal enemies and a miniboss, with one safe gate before the miniboss and Wyrm (owner direction). The owner subsequently confirmed that Rare encounters are hidden and chance-based, not guaranteed; normal enemies can occasionally spawn as Elite variants. A compact end-to-end progression loop, not an isolated engine demo or a Hunt ending at the gate, is required. Proposed content: one coherent archetype-associated region, branching exploration, normal combat, meaningful harvesting/destruction, material-driven spell customization, hybrid combat and readable cooldown, gate card picks and loot security, miniboss, Wyrm, outcome and return/retry. Exact content counts and acceptance remain for owner discussion in V08. Temporary art may support early work; representative isometric pixel-art presentation and mobile readability are required before claiming product quality.

Proposed acceptance questions:
- Can a new player understand what to do and how to move without developer assistance?
- Do the two routes create a meaningful choice rather than a cosmetic variation?
- Does the environmental action change authoritative traversal and relevant actor behavior, with understandable feedback?
- Can the expedition reach its outcome without developer-only controls, and can it be repeated without corrupted state?
- Is the interaction responsive and readable on the eventual target device, under representative workload?
- Would the owner want to play again? Record qualitative feedback and blockers separately from automated correctness.

No fixed map dimensions, enemy count, frame rate or exact control scheme approved here. The first-Hunt pacing target is approved in V08.4 below. P02 subsequent slices define measurable experience criteria; P04/P05/P08/P09 refine architecture, target budgets, technical validation and milestones.

## Decision register

| ID | Topic | Recommendation for discussion | Alternatives / consequence |
| --- | --- | --- | --- |
| V01 | Platform vs product | **APPROVED — B: Platform + Reference Game (2026-12-06)** | Independent reusable engines proven in one concrete game; avoid both game-specific engine lock-in and years of speculative platform-only development. |
| V02 | First game | **APPROVED DIRECTION — WyrmForge; central magic creation and experimentation; satisfying power growth and earned victories** | Exact lore, combat mechanics, genre label and old canon remain open. |
| V03 | World | **PARTIALLY APPROVED — C: hybrid world; B branching Hunt structure with C open-expedition appearance; select archetype-associated region before Hunt, find matching materials; safe gates and consequential gathering** | Detailed region layout/counts, route rules, transitions, reset/generation semantics, persistent-mode scope, gathering and gate safety rules remain open. |
| V04 | Visual identity | **APPROVED DIRECTION — C: isometric 2.5D pixel art, physically 3D world, portrait primary orientation** | Exact projection/camera settings, assets and licenses, palette, aspect ratios and optional landscape support remain open; no renderer selection. |
| V05 | Controls | **APPROVED DIRECTION — C: automatic casting with manual aiming/casting and deliberate environmental targeting; clearly visible spell cooldowns** | Exact spell slots, targeting priority, cooldown timing, input mappings, auto/manual interaction and HUD treatment remain open. |
| V06 | Platforms | **APPROVED DIRECTION — A: mobile-first; shareable GitHub Pages playable preview always presents portrait mobile game layout, including desktop keyboard/mouse input** | Exact mobile OS support, viewport profiles, optional landscape support, touch controls, browser host/build feasibility, performance targets and delivery cadence remain open. |
| V07 | Progression | **PARTIALLY APPROVED — material-driven archetype spellcraft outside Hunts; choose/acquire 2–3 smaller stackable cards per gate, sequentially one of three offers per round; cards support, not replace, crafted magic; only Epic/Legendary materials have special properties; advanced cross-archetype combinations** | Criteria for two vs three rounds, duplicate/offer rules, stacking balance, recipes, rarity rates, technical lifecycle recovery, hybrid unlock criteria and alchemy remain open. Death consequences and gate loot security are approved below. |
| V08 | First proof / non-goals | **PARTIALLY APPROVED — complete first Hunt with chance-based hidden Rare encounters, occasional Elite variants, miniboss and final Wyrm; one safe gate before miniboss and Wyrm** | Owner additionally proposes a map generator with handcrafted feel. Fire-first approved; confirm generation scope, encounter probabilities and details, detailed region design, spellcraft depth, content counts, boss mechanics, completion rewards and acceptance; no implementation authorization. |

## Proposed non-goals for first proof

Not a general-purpose engine marketplace/editor, MMO, multiplayer service, competitive seasons, giant world, six complete schools, universal destructibility, full ecosystem simulation, photorealism, cinematic campaign or all historical features. These are deferred/not assumed, not permanently forbidden. No browser engine implementation, old runtime reuse, or renderer choice; no architecture/technology approval in P02.

## P02 sequence and exit

P02.1: record this proposal and owner authorization to enter P02. P02.2: resolve owner choices on first game, world/agency and progression. P02.3: agree audience, platforms, controls, visual identity and first-playable scope/acceptance. P02.4: consolidate approved vision and explicit exclusions, record rationale and obtain owner approval before P03. Slices may be adjusted with owner agreement. No product proposal becomes canon merely because this document is merged.

## V01 — approved rationale and consequences

Owner response: “Eens, B” to the explicit three-option discussion (A game first; B platform + reference game; C platform first). B balances independent reusable engines with real gameplay evidence. This rationale describes the agreed option, not additional owner statements. Keep game rules, content and identity separate from reusable engine capabilities; evolve capabilities against actual needs of the reference game. A second game, generic editor or all engine domains are not prerequisites for the first playable proof. Engine granularity, contracts, implementation order and stack remain later decisions. The selection does not approve the proposed genre, art, gameplay, controls, devices or persistence.

## V02 and V07 — owner direction, 2026-12-06

The owner wants WyrmForge rather than a different reference game. Magic creation and experimentation must be a major central pillar, not a peripheral crafting feature. The owner emphasizes the satisfaction of larger explosions, higher damage numbers, becoming stronger, being defeated and later overcoming the challenge. World simulation serves enjoyable play rather than replacing that goal. During a Hunt, cards make the player stronger; move card decisions from combat to the moment the gate to the next area has been reached. Cards must be substantial upgrades but not overpowered. These are approved directions, not fixed balance values.

### V07 refinement — owner direction, 2026-12-06

The owner clarified that the player can fully customize magic outside Hunts, with customization earned through finding materials (grind). Material acquisition and spell creation are a major long-term motivation. Hunt cards must not be so cool or powerful that the player's own spell is overshadowed; they should not fundamentally change the magic. Cards may provide varied supporting benefits, such as auras, health regeneration, armor and increased area damage. The owner wants 2–3 cards per gate and smaller changes that add up through stacking. This supersedes the earlier emphasis on large individual card upgrades and the proposed spell-transforming additional projectile/burning-ground cards. Substantial power growth should arise cumulatively, while preserving the player's crafted spell identity. Subsequently clarified by owner: option B, acquire 2–3 chosen cards; further refinement specifies sequential one-of-three rounds.

### Proposed design for discussion — not approved

- Spellcraft owns a spell's identity, mechanics and authored design. Cards supply run modifiers or bounded supporting effects; auras may be independent supporting effects, not replacements for the primary magic. Specific material recipes, visual customization rules, and the degree of customization are later design work; "fully customize" is a product intent, not unlimited arbitrary implementation.
- Gate rhythm: fight/explore → reach gate → safe card reward/choice → enter next area and experience cumulative power growth. Gate is a safe point and each round offers three cards (approved below); exact safety boundaries, rules determining two versus three rounds and whether all gates reward cards are open.
- Prefer small readable buffs with meaningful cumulative impact; no card should make the player's material-earned spell feel obsolete. Candidate modifiers include magic damage, area radius, health, regeneration, armor, cast speed, movement and critical effects. These are examples, not an approved catalog. Avoid runaway multiplication and mandatory picks; ensure defenses cannot trivially become invulnerability.
- Example only: eight additive +8% damage cards on a 100-damage spell give 164 damage. This illustrates stacking rather than selecting a balance value. Per-stat stacking rules and caps require evidence and owner approval.
- Candidate material loop: find ingredients in expeditions, return, experiment with a spell, test it in the next Hunt. Avoid making material acquisition solely repetitive or dependent on an unbeatable encounter. Material sources, drop rates and recipes remain open; gate security and death consequences are approved below.
- Proposed verification: compare before/after cards against the same enemies; test cumulative and cross-stat combinations; confirm crafted spell behavior and identity remain recognizable; evaluate whether upgrades feel rewarding, cards don't dominate crafting, and defeat leads to learning. Use deterministic simulations and real playtests; numerical limits are later balancing work.
- Cards are temporary Hunt upgrades and are lost on death (approved below). All definitive Hunt endings expire temporary cards; pause/resume retains the active Hunt (V08.12).

## V07 further refinement — archetypes, rarity and hybrid magic (2026-12-06)

### Owner decisions

- Option B explicitly approved: the player chooses and acquires two or three cards per gate from a larger set of offers. Preserve smaller cumulative buffs and the crafted spell's identity. Later refinement: three offers per round, one acquired, n=2–3 rounds. Duplicate rules, criteria for two versus three rounds remain open. Card expiry on all definitive endings is approved in V08.12.
- Magic is organized into six selectable archetypes. Fire and Frost are explicit examples; the owner also names Necromancy in the hybrid example. The other historical archetypes from V1 are Storm, Arcane and Summoner; these are the working historical names, not a separately confirmed final naming roster. Players collect items/materials associated with their magic type.
- Common, Uncommon and Rare materials are grind materials, not sources of special inherent properties. Only Epic and Legendary materials may have special properties used in spell creation. Lower-rarity resources remain valuable as crafting inputs. Specific material recipes, modifiers, rarity odds and whether every Epic/Legendary has a property are open.
- Cross-archetype spellcraft is an advanced progression direction, earned outside Hunts, rather than a Hunt card transforming a spell. The owner gives Fire+Frost and Fire+Necromancy examples. A Fireball that kills an enemy could have a 10% chance to resurrect that enemy (illustrative, not final balance). The exact effect, resurrected enemy behavior, duration, trigger eligibility and limits need design.
- Potential later alchemy: convert lower rarity materials into higher rarity materials of the same type; owner example 1,000 Rare → 1 Epic of the same type. This is a future concept, not an approved conversion ratio, guarantee, release requirement or final recipe.

### Design proposals, not approved

- Separate material archetype and rarity. A material can be Fire/Rare or Frost/Epic; rare-tier materials fund creation without introducing unique magical properties. A special property on an Epic or Legendary opens a deliberate spellcraft option, not an automatic new power just because the item was found.
- Keep a primary archetype recognizable. A hybrid introduces an earned secondary mechanic (e.g. burning impact with a chilling secondary effect, Fireball on-kill raising a temporary ally). Do not require that every pair has a bespoke named spell or that all combinations ship at once. Six archetypes permit 15 unordered two-type pairs; ordered primary/secondary combinations are a different design question. The hybrid unlock model, mixing restrictions, catalysts and exact school roster are unresolved.
- To keep authored magic valuable, gate cards may amplify existing attributes or grant supporting buffs; advanced spellcraft (not cards) supplies new fundamental mechanics. Consider bounded triggers, explicit ownership/eligibility and finite summoned populations for resurrection mechanics; never assume resurrected minion kills recursively create more minions. Numbers and limits require balancing.
- Potential alchemy could serve as a deterministic route toward a desired material tier alongside direct loot, without trivializing rare discoveries. Define the same-type guarantee, output property selection and conversion costs later.
- Candidate progression: choose a school → collect type-specific materials → create and refine spells → earn unusual properties → unlock advanced combinations. Make acquisition rewarding without requiring unbounded repetition. Do not lock classes, restrict a character to one school permanently, set rarity/drop rates or promise all six schools in the first playable proof by implication.

## V03/V07 refinement — safe gates and consequential gathering (2026-12-06)

### Owner decisions

- A gate is a safe point. On interacting with it, the player receives n sequential rounds of three offered cards (3*n offers in total, one chosen/acquired per round, n=2 or 3 as previously agreed). The player sees what has been collected. This supersedes any interpretation of a single simultaneous large pool. The user's reference to "T interacten" is recorded as interaction; whether T is a literal desktop binding is not confirmed, and control mapping remains V05.
- Materials are not exclusively monster loot or magical crystals. Common resources can be rocks, logs and other tangible resources found by looking around/exploring the world. The previous restriction of special properties to Epic/Legendary still applies. Ordinary world materials need not be magical; whether neutral materials have a separate type/category or feed multiple schools remains open.
- Destroying the environment to collect materials must have an impact on the world. Harvesting and destruction are real world actions, not simply visual animations spawning rewards while the source remains unchanged. The owner has not specified exact ecological, physical, enemy, or persistence consequences.

### Proposed gate experience (not approved beyond the decisions above)

1. Reach the safe gate; interact explicitly, outside combat. Prioritize card selection (owner-approved UI hierarchy): present three cards, acquire one, then present the next three; repeat until n picks are complete. Show current build/stacked bonuses as a proposed supporting detail. Exact randomness, repeat eligibility, whether later offers respond to earlier picks, rerolls and n determination remain open.
2. Display the collected-material overview below/after the card section, including mundane resources. Rarity, quantity and type are proposed presentation details. Distinguish the currently gathered haul from permanently secured materials; gate banking is approved below.
3. Review the chosen cards and haul, then continue to the next area. V08.12 approves banking on gate arrival before card selection, pause/resume and abandonment; safety boundaries, technical saving/recovery and revisiting behavior require detailed design. Gate recovery requires an applicable card or permanent upgrade (V08.14); no default healing.

### Proposed consequential resource gathering (not approved detailed mechanics)

| Resource or action | Possible meaningful consequence |
| --- | --- |
| Pick up loose rock or fallen log | Finite resource removed; non-destructive gathering remains useful. |
| Fell or break a tree for wood | Loss of cover/occlusion; trunk/debris may block or open traversal depending on physical outcome. |
| Break a rock for stone or ore | Physical shape/collision changes; may uncover a route or deposit, or cause a hazard. |
| Harvest a magical deposit | Depleted resource, with material type and rarity consistent with its provenance. |
| Use widespread destruction to harvest quickly | Possible reduced yield from damaged resources, noise attracting enemies or changed local traversal; these are candidates, not mandated punishment systems. |

Make exploration rewarding without requiring clearing every object. Resource source, actual depletion, collected quantity, drops and consequences should agree; no duplicate harvest from the same depleted source by revisiting/reloading, unless explicit regeneration rules permit it. Destructive effects should be understandable and proportionate; avoid automatic punishment for using powerful magic. Test gathering, combat-driven destruction, changed physical state, and reward correctness together when these mechanics are approved. Preserve the separation between WyrmForge reward rules and generic Aetherion physical simulation. No engine decomposition or implementation requirements are approved by this design discussion.

## V03/V07 refinement — hybrid world and cards-first gates (2026-12-06)

### Owner decisions

- The owner approved option C (Hybrid World) over A (reset-only) and B (persistent-only), explicitly for more room and freedom. Regular Hunts reset their world state between runs; a distinct persistent-world mode retains world changes. Consequential gathering and destruction apply within both contexts. Do not equate reset with loss of earned character progress or assume a fresh procedural seed on every run. World layout, backtracking/streaming, procedural generation, regeneration, persistent-world storage/lifecycle and the interaction between modes are still open.
- In the gate UI, cards are the most important element. Swap the previous material-first visual ordering: present the sequential card choices as the primary section, with the collected-material overview below/after them. Retain the safe-point and n=2–3 sequential one-of-three rules. No exact art direction, layout dimensions, key mapping, modal/tab interaction or balance values approved.

### Design implications (proposals)

- Develop ordinary Hunt gameplay first as a candidate first playable scope; the persistent mode is a later product direction, not a commitment to ship both modes together. Reuse generic world capabilities without requiring a distinct engine implementation for each mode; P04/P05 determine technical design.
- Keep world reset policy separate from character inventory, spellcraft and progression policy. Persistent mode should not inadvertently regenerate destroyed objects on reload; ordinary Hunt reset should not accidentally carry damage into a new run. These are future verification concerns, not a selected persistence technology.
- Keep card choices visually dominant, with a compact material summary secondary; no extra reward screens required by this decision. Detailed UX review follows P02.3.

## V07 refinement — gate loot security (2026-12-06)

Owner confirmed "Ja" to the proposal that every gate definitively secures collected materials, and that death loses temporary Hunt Cards and only the materials gathered since the last gate. Previously secured resources remain available for permanent spellcraft; dying does not erase the player's crafted spells or secured inventory. Before the first gate, collected Hunt materials are unbanked. This is the ordinary Hunt product rule; its exact adaptation to the distinct persistent-world mode remains open.

Proposed acceptance examples (not fixed quantities): a player gathers 100 wood, secures it at gate I, gathers 40 more in the next area and dies. Keep 100 wood, lose the subsequent 40 and all active Hunt Cards. Apply the same retention principle to all material rarities, including Epic/Legendary. A gate must not grant the same loot or card rewards twice through repeated interaction. Show which loot is secured versus at risk, with cards remaining visually primary. V08.12 approves immediate gate banking before card selection, voluntary abandonment retaining only banked materials and same-state pause/resume. Technical save/recovery details remain unresolved. Final victory banking is approved in V08.11. No persistence technology or implementation strategy is approved.

## V03 refinement — archetype regions and natural branching Hunts (2026-12-06)

### Owner decisions

- Choose B (branching Hunt) with the looks of C (open expedition). The Hunt has branching progression and route decisions rather than a single mandatory sequence, while the actual world should look and feel like a natural, coherent place, not merely a diagram of disconnected combat arenas. The approved visual direction here concerns world structure/appearance, not camera projection, art style, streaming technology or a guarantee of seamless backtracking.
- Before a Hunt begins, the player selects a region of the world. The region is associated with a magic archetype, and materials of that archetype can be found there. This lets the player deliberately pursue ingredients for crafting or advanced hybrid magic. The number of regions per archetype, whether materials are exclusive or merely prevalent there, region unlocks, exact geographic layout and cross-region travel remain open.
- Preserve the existing safe gates, sequential card choices (n=2–3 one-of-three), cards-first UI, permanent gate loot security, material exploration and consequential destruction. The previous hybrid world decision remains unchanged: regular Hunts reset, persistent world mode retains changes.

### Illustrative design proposals (not approved details)

- Candidate world selection: Fire volcanic landscape, Frost frozen mountains, Storm stormy highlands, Arcane ancient ruins, Necromancy cursed lands, Summoner primeval forest. These are sample biomes and historical working school names, not an approved map, region count or naming roster.
- Mundane resources such as rocks and logs may be available across multiple regions. The selected region determines the expected magical material opportunities, but exact exclusivity, rarity rates and resource distribution are not decided.
- Within a selected region, branches can offer different geography, encounters and material opportunities while retaining its regional identity. A Frost region might offer a frozen forest route and an ice cave route; the player selects between them at a safe gate. A natural landscape may communicate these routes with landmarks and paths instead of isolated arena boxes. Exact gate/route selection UI, required objectives, reconvergence, backtracking and area streaming remain open.
- A player seeking Fire+Frost crafting ingredients can deliberately undertake Hunts in relevant regions. Whether every region is accessible regardless of the character's current archetype, how difficulty unlocks work and whether cross-archetype material acquisition has restrictions remain open; the example is not an approval of those rules.
- Proposed verification: selected region supplies its associated material opportunities; branching choices have meaningful consequences; world presentation is coherent; gate reward and banking rules remain correct. No implementation strategy or engine boundary is selected.

## V06 — mobile-first and shareable playtest preview (2026-12-06)

### Owner decisions

- Option A, mobile-first, is approved. Mobile is the primary product target. Desktop support for the playable test experience is required, not a desktop-first game design or commitment to a separately shipped native desktop client.
- Prefer a publicly shareable GitHub Pages playable build that the owner and other people can use for testing. The preview must always simulate/present the mobile game experience, including when opened on a desktop computer; desktop testers use keyboard and mouse.
- This is a product and playtest requirement, not authorization to choose a browser runtime or replace the C# engine implementation. Existing non-negotiables remain binding.

### Proposed design and later validation

- Treat the preview as a host of the same game behavior, not a separate browser-only game or independent JavaScript implementation. Preserve mobile viewport/layout, camera framing, HUD, card selection and readable interaction scale even on a large desktop display. Keyboard/mouse is an alternative input mapping; actual touch interaction must be validated on mobile hardware. Portrait is the approved primary orientation; exact dimensions, device profiles, scaling and mapping remain V04/V05/P05 decisions.
- P05 must demonstrate that a representative C# simulation and presentation host can run under GitHub Pages static-hosting constraints, with feasible browser performance and deployment. WebAssembly is a candidate, not an approved stack. Do not select or rewrite engines for preview convenience, and do not assume the browser host is identical to a native mobile build. If the requirement cannot be satisfied, bring the tradeoff back to the owner rather than silently changing the engine language or hosting requirement.
- A desktop mobile-sized viewport proves presentation/layout behavior only. It does not emulate real mobile CPU/GPU, memory, thermal limits, input latency or touch ergonomics. Physical-device validation and representative workload evidence remain required; thresholds and device support to be agreed in P05/P08.
- Candidate delivery practice: maintain an identifiable, verified playable build on GitHub Pages once the playable implementation exists, with build/commit information and reproducible feedback. Deployment timing, public test data/storage, feedback collection and CI policy remain open. No live page or deployment is claimed or authorized by this documentation slice.

## V04/V06 refinement — portrait-first presentation (2026-12-06)

Owner selected A (portrait) in the explicit portrait-versus-landscape discussion. The primary mobile experience and mobile-layout GitHub Pages preview use portrait, including desktop keyboard/mouse testing. Maintain a representative mobile visible play area rather than expanding into a desktop-wide gameplay viewport. Exact aspect ratios, safe-area handling, camera framing, HUD/control placement, scaling and optional landscape support remain open. No renderer or art style approved.

## V05 — hybrid combat and readable spell cooldowns (2026-12-06)

### Owner decisions

- Option C is approved: automatic casting as the baseline, with the player able to manually aim, activate magic and attack environmental targets. This supports both approachable mobile combat and deliberate gathering/destruction, including when no enemy is present.
- The owner explicitly requires the cooldown of a spell to be clear to the player. The player must be able to understand when a spell is available and when it will become available again. Keep this legible during combat on the portrait mobile screen and its desktop preview.

### Proposed design for discussion — not approved details

- A visible spell indicator can show the spell icon, remaining cooldown in seconds, a radial progress overlay and a distinct ready state. Example: a five-second cooldown with 2.4 seconds remaining. Numeric precision, placement, visual/audio feedback and number of indicators remain open.
- Use the same cooldown for automatic and manual casts of the same spell, so manual control does not circumvent recovery. A valid manual aim can override automatic target selection; the exact priority, casting/hold behavior, target reservation and interruption rules need agreement. Cooldown and target availability are different states; a ready spell may lack a valid target.
- Mobile touch and desktop keyboard/mouse map to the same gameplay intentions. A possible mapping is movement joystick/WASD and deliberate aiming via touch/mouse; no final control mapping or spell count approved. Whether auto-cast can be toggled, how manual aim interacts with a pending automatic cast, and whether an ability uses a charge system are open.
- Derive cooldown display from authoritative simulation state; do not run a separate UI timer as a competing source of truth. This is a candidate verification principle consistent with the accepted simulation/presentation boundary, not a new engine contract or implementation choice.
- Verify that cooldown feedback matches actual availability, is readable during heavy effects, and that environmental targeting works without an enemy. Exact cooldown values, balance, device performance and acceptance thresholds remain later work.

## V04 — isometric 2.5D pixel art (owner decision)

The owner chose option C with the isometric variant, citing available free content and easier visual communication of depth. Maintain the earlier portrait mobile-first direction, a genuinely spatial/physical world and a readable pixel-art presentation. Isometric presentation is a visual direction, not a selected renderer, projection math, engine framework or mandatory asset pack. Free assets are a candidate for efficient prototyping; verify each license and suitability before use. Exact art identity, lighting style, asset sources and camera details remain open.

## V08 — complete first playable Hunt (owner scope direction)

The owner wants the first slice to reach the Wyrm and contain all principal encounter elements, explicitly the rare and miniboss, with one gate before proceeding to the miniboss and Wyrm. Do not truncate the first playable at the gate or replace the Wyrm with a miniboss. The owner wants to define the details together. The owner subsequently confirmed hidden chance-based Rare encounters and occasional Elite variants of ordinary enemies. Rare is optional and not guaranteed in a given Hunt.

### Historical candidate first Hunt — discussion draft (see V08.50 and later approvals)

| Stage | Candidate playable experience |
| --- | --- |
| Preparation | Select the Fire region (approved first archetype) and prepare/customize a spell using a small material inventory (proposed). |
| Exploration and normal combat | Start on a forest path; traverse a coherent isometric landscape whose Fire influence becomes increasingly visible toward the Wyrm. Discover at least two meaningful routes, fight ordinary enemies (with occasional Elite variants) and collect mundane and region-associated magical materials (proposed details). |
| Rare encounter | When present, the Rare is a hidden optional encounter discovered through exploration. Its absence cannot block progression. Distinct mechanics and worthwhile material opportunities are proposals. |
| Safe gate | Exactly one progression gate before miniboss and Wyrm; two or three sequential one-of-three card picks, cards visually primary, collected loot shown and permanently secured. |
| Miniboss | A distinct encounter that tests movement, cooldown awareness and the strengthened build. |
| Wyrm | A real final encounter, with readable attacks and an achievable win condition. Do not assume flight, complex phases or a particular species. |
| Result and next Hunt | Win or die, apply loot security and temporary-card rules, return to preparation and use materials for a meaningful spellcraft improvement, then start another Hunt. Final-success reward security and voluntary exit are approved in V08.11–12. |

Proposed minimal breadth: one region/archetype, one configurable offensive spell family and one craftable defensive spell, with material-driven attributes, behavior and appearance customization approved below, common gathering and region-specific resources, one example of a special Epic/Legendary property if feasible and accepted, all seven existing ordinary Fire creatures with Elite variant support, The Reliquary (optional Rare, not guaranteed per Hunt), Bell Warden (miniboss) and Ashfang (Wyrm), as approved below, one consequential physical interaction, branching route choice, one gate, readable cooldowns and hybrid control, portrait isometric presentation and shareable GitHub Pages playtest subject to P05 feasibility. The Fire roster is approved as product scope; other proposed counts and example special-property depth remain open. This is not implementation authorization. No requirement for six complete schools, all hybrid combinations, alchemy, a full persistent-world mode, a vast world or comprehensive ecosystem simulation in this first proof. Deferred does not mean rejected.

### Candidate acceptance evidence — discussion draft

- A new tester can enter the chosen region, explore, understand the controls and complete the full Hunt without debug commands.
- At least one resource can be collected through exploration and one through meaningful world alteration; physical state and rewards agree.
- Normal and Elite variants are recognizable; when present, the Rare is a distinct optional encounter. The miniboss and Wyrm remain distinct encounters, with the Wyrm the final challenge. Validate Hunts both with and without a Rare.
- The one safe gate provides exactly the intended number of sequential card selections, meaningful cumulative buffs, and secure material retention; repeat interaction does not duplicate rewards.
- Death after the gate preserves secured resources and crafted magic, loses unbanked loot and Hunt Cards; demonstrate failure and successful retry. Verify approved victory reward security and lifecycle rules.
- A material-earned spell change is observable in a subsequent Hunt; temporary card power does not overwrite that authored spell identity.
- Controls, actual cooldown feedback and the isometric portrait view remain readable during representative combat. Browser preview supports keyboard/mouse; physical mobile validation remains required. Performance budgets follow P05/P08.
- Owner/tester feedback on combat satisfaction, exploration, pacing and replay motivation is recorded alongside reproducible correctness evidence. Numerical balance and detailed acceptance thresholds are not selected here; see V08.4 for the approved session-duration target.

## V08 refinement — procedural Hunts with a handcrafted feel

The owner proposes including a map generator in the first playable slice so each Hunt feels different, as if handcrafted, but is automatically generated. This is a desired first-slice direction for joint V08 acceptance, not approval of any generation technology, algorithm, map dimensions, seed format or performance budget.

### Candidate experience and acceptance (proposals)

- Generate coherent regional landscapes with deliberate-looking paths, elevation, landmarks, resource distribution and encounter placement, rather than uniform scatter or disconnected arenas. Preserve the selected archetype's regional identity.
- Vary meaningful navigation choices, exploration, resource opportunities and encounter context across Hunts. Cosmetic variation alone is insufficient. Reusable authored landmarks or layout motifs may support the handcrafted feel; a fixed authored map or a chosen generation technique is not mandated.
- Preserve the approved first-Hunt progression: optional chance-based hidden Rare encounters, occasional Elite variants, one safe progression gate before miniboss and final Wyrm, correct sequential card rewards and loot security. Rare is optional and not guaranteed; exact placement and probabilities remain open. Generated terrain and consequential destruction must not accidentally make mandatory progression impossible; exact traversal and recovery rules require design.
- Propose validation of representative generated layouts for reachable mandatory objectives, meaningful branching routes, safe gate access, appropriate resources and encounter space. Verify generation and harvesting together with real physical/traversal state. Consider reproducible seeds for defect reports and repeatable tests; do not require unique maps forever or claim a seed alone guarantees deterministic simulation.
- Compare multiple playable Hunts with actual testers for variation, coherent geography, readability and replay motivation. Define numerical sample counts, quality criteria, time and memory budgets later. P04/P05 determine generation ownership/contracts and technology, P08/P09 define measurable gates and implementation slices. Do not select algorithms or enlarge the first proof to all archetypes or persistent mode by implication.

## V03/V08 — Fire-first and progressive archetype landscape influence

### Owner decisions

- Fire is the first playable archetype.
- Every Hunt starts from a forest path. As the player approaches the Wyrm, the influence of the selected archetype becomes increasingly visible in the landscape. Owner examples: Fire involves climbing a volcano; Ice/Frost a snow-covered mountain; Companion a primeval forest. Companion is the owner's wording in this example, not a confirmed rename of the historical Summoner archetype.
- Retain the procedural map proposal with handcrafted feel, branching progression and a coherent open-looking landscape. The first playable supports optional chance-based hidden Rare encounters and occasional Elite variants, with one safe gate before the miniboss and final Wyrm, with existing card and loot-security rules.

### Candidate experience (proposals)

- Fire: ordinary woodland path, increasingly scorched vegetation and volcanic foothills, then a volcano ascent to the Wyrm. Use gradual environmental transitions rather than abrupt biome boundaries.
- Frost and Companion illustrate future reusable regional progression; they are not additions to first playable content scope. Archetype-specific landmarks, resources, weather, lighting and hazards may communicate increasing influence. Exact environmental transitions, resource availability and hazards require design.
- The generator should preserve a recognizable forest-path entry and readable landscape progression on different maps. Avoid interpreting distance to the Wyrm as a mandated Euclidean-distance formula; meaningful route progression may better support branching. Confirm how backtracking, alternate paths and physical changes affect the experience later.
- Candidate acceptance: across representative Fire Hunts, every starting area reads as a forest path, players perceive increasingly volcanic surroundings and reach the Wyrm via a coherent ascent. Test meaningful map variation and progression without prescribing identical layouts. Exact generation approach, metrics, elevation, route shape and asset selection remain open.

The owner suggested WorldPainter and World Machine as research references for natural landscapes. See [terrain generation references](TERRAIN-GENERATION-REFERENCES.md) for documented concepts and candidate investigations. No generation algorithm, runtime terrain representation or dependency is selected.

## V08.2 — Hidden Rare encounters and Elite variants

Owner chose a combination of hidden and random Rare encounters: a Rare is not guaranteed to be present in a Hunt. If present, it is discoverable through exploration rather than required for progress. The owner also wants ordinary mobs to occasionally spawn as Elite variants, inspired by Diablo. This updates earlier references to the Rare as part of the first playable: support the encounter type, not a mandatory Rare in every generated Hunt. Support both features in the first playable direction.

### Candidate details (not approved balance or mechanics)

- Normal: ordinary enemies. Elite: a recognizable stronger variant of a normal enemy; candidate additional health/damage and one readable modifier (e.g. fiery aura or faster movement). Exact modifiers, stats, spawn rates, pack behavior and reward scaling are open.
- Rare: a distinct optional enemy/encounter that may be absent from an entire Hunt; discovery through exploration, possibly a hidden cave or landmark. Do not equate Rare encounter with Rare material rarity. Exact probability, encounter count, concealment, unique behavior and loot table are open.
- Miniboss and Wyrm: mandatory progression after the single safe gate approved in V08.13. Bell Warden must be defeated before reaching Ashfang. Detailed boss behavior remains open.
- Candidate acceptance: generated Hunts with and without a Rare can be completed; present Rares are discoverable and reachable; Elite variants can appear among normal enemies, are identifiable and fair; encounter randomness does not compromise safe gates or required traversal. Use controlled reproducible scenarios to exercise both outcomes, without prescribing a generation algorithm or balancing numbers.
- Better loot from Elite and Rare encounters is a proposal, not an approved reward guarantee. Special inherent material properties remain restricted to Epic/Legendary.

## V08.2 refinement — preserve established creature concepts

Owner confirmed that existing WyrmForge mobs, including The Hollowed and Ashling, must retain their concepts; do not replace them with newly invented enemies. Every normal mob can have an Elite variant using the same base model initially, with optional slightly larger scale or glow. Historical animations are inadequate and must be redone over time; old assets are not final-quality art. See [preserved creature concepts](CREATURE-CONCEPTS.md) for the recovered Fire/Frost roster and pinned sources, including The Reliquary, Bell Warden and Ashfang. This preserves concept identity without adopting old runtime code, exact stats or animation pipeline. First-playable Fire roster breadth is approved below; boss mechanics, display naming and asset production remain open.

## V08.3 — Complete Fire roster (approved)

The owner accepted the full existing Fire roster for the first playable: The Hollowed (historical Hollow), Ashling, Mire Hound, Penitent, Ash Slinger, Ash Priest and Drowned Wraith, each eligible for a simple Elite variant using the same base model initially. Include The Reliquary as the hidden chance-based optional Rare encounter, Bell Warden as miniboss, and Ashfang as final Wyrm. See [creature concepts](CREATURE-CONCEPTS.md) for historical identities and broad roles.

All these concepts must be supported by the first playable; this does not guarantee every normal creature or Elite appears in every generated Hunt. Preserve suitable habitats and distinct creature identities; the historical combat implementation, numerical stats, animation pipeline and arena rules are not adopted. Frost and other archetype rosters are not added to the first slice by this decision. Detailed mechanics, habitat requirements, reward tables and art remain open. Candidate acceptance: exercise all seven ordinary creatures and their Elite eligibility in controlled scenarios, show readable species-specific roles, verify Hunts with and without The Reliquary, and demonstrate Bell Warden and Ashfang encounters. Mandatory boss progression is approved in V08.13; detailed encounter mechanics and acceptance criteria remain for joint agreement.

## V08.4 — Hunt pacing (approved first-playable direction)

Owner chose option B: target a typical completed first Hunt of 15–25 minutes. This is an experience and pacing target, not a mandatory timer or fixed per-stage duration. The previous illustrative 20-minute split is not a commitment. Exploration, optional Rare encounters, player skill and choices can change elapsed time. The first playable retains one safe gate before Bell Warden and Ashfang, with the approved card selection and material security rules.

The owner also expressed future ambitions for late-game expeditions potentially four times as long (illustratively 60–100 minutes relative to the 15–25 minute target), with safe points, and eventually an Endless Mode. These are deferred product directions, not first-playable requirements or fixed duration commitments. Safe-point frequency, pause/resume, persistence and recovery, scaling, completion/extraction rules and Endless Mode design remain open. No implication of an infinite map, unbounded memory or reuse of the persistent-world mode.

Candidate validation: measure representative successful first Hunts with real testers, separating active play, gate interaction, optional exploration and repeated attempts; assess pacing, legibility, meaningful decisions and whether the target is comfortable on mobile. Do not select map size or encounter counts from duration alone. No numerical performance targets or technology selected.

## V08.5 — Spellcraft dimensions and defensive magic (approved)

The owner approved all three spellcraft dimensions for the first playable: attributes (e.g. damage, cooldown, projectile speed and impact radius), behavior (e.g. piercing, splitting, bouncing, homing or persistent ground effects), and appearance (e.g. color, shape, size, particles, trail and impact effects). The listed modifiers are examples rather than a commitment to implement each one. The owner additionally requires the player to be able to create one defensive spell. Spellcraft must become spectacular in late game; this ambition is not a requirement to implement advanced combinations in the first slice.

Retain material-driven permanent spellcraft outside Hunts and supporting temporary Hunt Cards. The first playable should demonstrate offensive customization and a craftable defensive spell. Defensive activation is approved in V08.6 below; exact defensive effects, trigger conditions, cooldown values, number of equipped offensive slots, material recipes, modifiers and visual authoring technology remain open. One defensive spell is the approved first-playable scope, not a decision about every later loadout. Keep real hit areas, behavior and visuals coherent; cosmetic settings must not misrepresent gameplay. Existing rarity policy remains unchanged: Common/Uncommon/Rare grind materials, only Epic/Legendary may have special inherent properties.

Candidate acceptance: craft a meaningful attribute change, behavior change and appearance change using materials; observe each in a subsequent Hunt, create and use a defensive spell with understandable cooldown feedback, and demonstrate that temporary cards support rather than replace the authored spells. Exact combinations, balance and performance limits require later agreement.

## V08.6 — Preconfigured automatic defensive magic (approved)

The owner selected configurable automatic activation for the defensive spell, explicitly rejecting manual override. The player fully configures its activation conditions before entering the Hunt. During the Hunt the spell activates automatically according to those conditions and its availability; there is no manual defensive cast or override. This is a deliberate exception to V05's general hybrid casting direction; offensive magic retains hybrid casting. Preserve visible, simulation-authoritative cooldown feedback and the material-driven craftable defensive spell approved in V08.5. Do not equate automatic activation with an always-active effect or automatic survival.

Candidate examples, not selected mechanics: activate a shield below a configurable health threshold, or activate protection when a specified combat condition is met. Exact available triggers, unlocks, threshold ranges, condition combinations, effect types, duration, trigger evaluation order, rearming, cooldown interactions and failure semantics remain open. No live trigger editing during a Hunt is intended under the preconfigured-only direction. Do not assume a general-purpose scripting language or unlimited rule combinations.

Candidate acceptance: configure a defensive spell before the Hunt; observe automatic activation only when the configured condition and spell availability permit it; verify that no manual input can cast or override it and that its displayed cooldown agrees with actual availability. Test repeated conditions and cooldown boundaries once the trigger semantics are agreed. Preserve hybrid offensive controls.

## V07/V08.7 — Five Wyrm tiers and exclusive materials (approved direction)

The owner confirmed five Wyrm tiers per archetype: Tier I is already a strong challenge; Tier V is the pinnacle of power of that archetype. Wyrms drop special materials that only Wyrms drop. These are exclusive by source, not merely better odds on the same ordinary loot table. Preserve the existing rarity policy: only Epic/Legendary materials may carry special inherent properties; Wyrm-exclusive origin does not itself assign a rarity or property. Ordinary exploration and other encounter rewards remain separate; exact ordinary loot eligibility is not approved by this decision.

Historical continuity: [V1 Hunts and world](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/docs/canon/hunts-and-world.md) and [modes and progression](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/docs/canon/modes-and-progression.md) record a lineage-specific Tier I–V ladder, explicit lineage/tier selection, same-lineage unlocks through successful clears and a later Endless frontier. They also document tier-aligned loot and Wyrm Essence. These are useful references, not adoption of old rarity ceilings, tier names, reward quantities, refuge rules, mode coupling, or code. The current gate-banking and death rules supersede incompatible historical cargo rules.

Approved first playable (V08.9 below): Fire Tier I, culminating in Ashfang and a legitimate Wyrm-exclusive material reward. Defer playable Tiers II–V and Endless Mode; leave room for their progression in later design. Approved long-term direction: each archetype has its own ladder; higher tiers increase encounter complexity as well as strength, and Wyrm-exclusive materials may enable earned spellcraft possibilities. Exact technical persistence/recovery mechanism, boss variants, source exclusivity by tier/lineage, names and rarity of materials, guaranteed versus chance-based quantities, first-clear rewards, recipes, and detailed reward eligibility remain open. Final victory banking is approved in V08.11. No guarantee that every Wyrm material drops on every victory. Candidate acceptance for Tier I: verify exclusive material provenance from legitimate Wyrm defeat, no acquisition from ordinary drops or gathering, no duplicate payout, and approved final victory settlement.

### Exponential progression refinement (approved direction)

The owner explicitly rejects linear Wyrm-tier scaling and requests exponential progression across power, mechanics, archetype influence, rewards and prestige. See [Exponential Wyrm progression](WYRM-PROGRESSION.md) for product rules, a provisional 1/2/4/8/16 power reference, tier-by-tier design rubric, separate reward-value progression and verification candidates. The illustrative factor 2 and examples are not final numerical tuning. Do not multiply every stat, entity count or runtime resource by the index; higher tiers must offer meaningful, readable differences and fair counterplay. Higher-tier rewards grow in value and unlock possibilities, not necessarily quantity or rarity. Existing source-exclusivity and rarity rules remain binding.

## V07/V08.8 — Main Spell, Research and Arcane Web continuity

Owner confirms the Main Spell can be upgraded through level/tier 5, with mutator capacity, research-gated mutators and skill-tree integration; retain the established WyrmForge concept. See [spellcraft progression](SPELLCRAFT-PROGRESSION.md) for recovered V1 canonical sources, separated progression responsibilities, historical research and conditional Web amplifiers, and first-playable candidates. Owner confirmed the latest V1 5 November capacity override for Aetherion: 0/1/2/3/5 sockets at levels 1–5, superseding 1/2/3/4/5. Level 1 is unmodified, the first paid upgrade opens one slot, and level 5 opens the final two. Capstone power balance remains open. No old costs, point caps, numerical balance or runtime adopted. Signature level is not Wyrm tier, research tier or temporary Hunt power; no automatic exponential stat scaling of spells approved.

## V08.9 — Independent tier progression and first-playable loop (approved)

Owner approved independent Tier I–V progression per archetype. Successfully defeating the preceding tier unlocks the next tier of that same archetype; clearing Fire does not advance Frost or another archetype. Previously completed tiers remain replayable to acquire materials. Defeating Tier V unlocks that archetype's future Endless Mode. Endless implementation and playable Tiers II–V are deferred. Exact persistence, replay reward eligibility, first-clear rewards and technical settlement mechanics remain open; the unlock must reflect a legitimate completed victory.

The first playable is exclusively Fire Tier I, with the full previously agreed Hunt and permanent progression loop. It includes the first Main Spell upgrade (level 1 to 2, opening one socket), research and equipping of a mutator, and an initial meaningful portion of the Arcane Web. The player can observe their earned spell improvement in a subsequent Hunt. Preserve all earlier approved Fire roster, defensive spell, one safe gate, card selection, banking, pacing, isometric portrait and mobile-first requirements. This approves product breadth, not production implementation, old recipes, all five playable spell levels, exact Web nodes or numerical balance. Detailed procedural scope and acceptance are still to be consolidated.

## V08.10 — Essence Absorption and victory presentation (approved)

Every Wyrm victory culminates in a recognizable Essence Absorption ritual in which the mage absorbs the defeated Wyrm's essence. The owner requires archetype-specific and tier-sensitive animations, with randomized variants so repeat victories do not always look identical. Higher tiers should express increasing power and spectacle. Variant selection must preserve the identity of the defeated archetype and tier; it does not change loot or progression eligibility. Fire Tier I is the initial scope direction, with later archetypes and tiers deferred.

The owner selected option C: communicate rewards partly through the absorption animation, then provide full confirmation in the result screen. The player-facing flow is Wyrm defeat, a clear victory moment, Essence Absorption, complete result screen, and return to town. Present earned materials, Wyrm-exclusive rewards and applicable unlocks clearly. Absorption is a celebration and visual communication of victory, not an additional combat ability or an automatic Main Spell upgrade.

Candidate examples: Fire Tier I flame spiral, ember implosion or molten pulse; stronger later tiers may use more impressive compositions. No exact variant count, art, timing, camera behavior, effect budget, reward-specific visual glyphs or skip policy is approved. Keep the sequence readable on portrait mobile. Random cosmetic variants must not affect authoritative reward outcomes. V08.11 approves immediate reward security at successful Wyrm defeat, independent of presentation, recoverable results after interruption and no duplicate rewards on replay. Technical recovery rules remain open. Option C specifies presentation, not a particular persistence transaction or a requirement to wait for animation completion before securing rewards.

## V08.11 — Victory reward security (approved)

A legitimate successful Wyrm defeat immediately and permanently secures all remaining collected, previously unbanked materials and earned Wyrm loot. Previously secured materials must not be paid again. This product outcome is independent of Essence Absorption, animation completion, result-screen interaction or return to town. Closing the app during the absorption sequence must not lose earned rewards; on reopening, the player can view the result screen. Replaying or retrying presentation must never duplicate rewards. Preserve legitimate victory and its associated progression eligibility.

Option C remains the presentation rule: partial reward visualization during absorption, full confirmation in the result screen. Presentation is not the authority for granting rewards. The precise durable write/recovery mechanism, failure handling and persistence technology belong to later architecture decisions. Candidate acceptance includes normal victory, interruption during absorption, reopening to the same earned result, repeated result-screen access, animation replay and verification of no loss or duplication. Existing gate banking and death rules remain unchanged.

## V08.12 — Hunt lifecycle, pause/resume and abandonment (approved)

For ordinary Hunts, closing the app pauses the Hunt; reopening resumes the same Hunt with the same world and combat state. Players may stop at any moment. Pausing and resuming must not rewind combat, reroll loot, regenerate the world or reset an encounter for another attempt. The following product outcomes are approved:

| Situation | Outcome |
| --- | --- |
| App closed during an active Hunt | Pause; retain the active Hunt and its state |
| App reopened | Resume the same Hunt, without rewind or reroll |
| Voluntary abandonment | End the Hunt; retain only permanently banked materials |
| Gate reached | Immediately secure collected materials before card selection |
| Death | End the Hunt; lose unbanked materials |
| Successful Wyrm defeat | Immediately secure all remaining collected materials and earned Wyrm loot (V08.11) |

Temporary Hunt Cards expire whenever a Hunt definitively ends, whether by death, abandonment or victory. Pausing is not ending a Hunt: active card effects and pending gate selection progress remain associated with the same run. Reaching a gate again or resuming an interrupted card selection must not duplicate material grants or card acquisitions. A new Hunt after a definitive ending starts a new ordinary Hunt under the approved world reset rules; permanent progression remains. If the Wyrm was already defeated before app closure, V08.11 applies: recover the completed result rather than resume combat.

The approved behavior applies to the complete first Fire Tier I playable and provides a product foundation for future longer expeditions and Endless Mode, without approving those modes' detailed persistence or retreat mechanics. Candidate acceptance: interrupt mid-combat and during gate selection; resume with equivalent gameplay state and no new loot or card offers from interruption; abandon after a gate; die with unbanked loot; complete a victory and reopen the result screen. Verify that every definitive ending expires temporary cards. Technical persistence, recovery guarantees and save format are later architecture decisions; no specific implementation is selected.

## V08.13 — Earned boss progression and readiness (approved)

Bell Warden is a mandatory miniboss after the single safe gate. The player must defeat Bell Warden in the current Hunt before gaining access to Ashfang. Neither alternate routes nor terrain destruction may bypass this progression milestone. The Reliquary remains a hidden, chance-based optional encounter. Preserve meaningful branching exploration and physical freedom outside mandatory progression constraints, with understandable access requirements and reachable required objectives. Exact presentation, mechanics and physical constraints remain open; no particular barrier technology is selected.

The owner also expects that players may fail to defeat a Wyrm on their first attempt. As tiers increase, the time and effort typically required to develop a sufficiently strong permanent build should increase, apart from differences in player skill. Unlocking a tier grants access to its challenge, not a guarantee of readiness or victory. Repeated Hunts, material gathering, Main Spell upgrades, researched mutations and Arcane Web specialization are meaningful ways to prepare for a later successful attempt. Preserve the approved exponential Wyrm progression direction and rewarding earned success.

This is an experience and balancing direction, not a mandatory number of failed attempts, fixed grind duration, artificial time gate, minimum spell-level access lock or requirement that every player must lose first. Skillful players should have room to overcome a stronger challenge earlier. Ensure attainable progression even without an immediate Wyrm victory: candidate design is meaningful bankable pre-boss loot and accessible research/specialization opportunities, alongside replay of previously completed tiers. Exact recipes, source eligibility, difficulty calibration and progression effort remain open. No implication that Wyrm-exclusive materials can be acquired without defeating a Wyrm, or that a reward obtainable only from a particular boss must be earned before the first legitimate defeat of that boss.

Candidate acceptance: verify that Ashfang cannot be accessed through a route or destructive bypass before legitimate Bell Warden defeat, that the optional Rare is never required, and that mandatory progression remains reachable. Assess representative fresh-save attempts, failure/recovery, meaningful preparation after failure, varied skill levels and eventual victory without artificial grind gates. Distinguish active Hunt duration (15–25 minute first-Hunt target) from the time across multiple Hunts needed to become ready. No required attempt count or numerical readiness threshold is selected.

## V08.14 — Earned gate recovery and broad permanent progression (approved)

The owner rejected automatic health restoration at a safe gate. A gate provides safety, immediate material banking and the approved sequential Hunt Card choices; it does not restore HP by default. Health recovery at a gate must be earned through an applicable Hunt Card or permanent progression upgrade. Without an applicable effect, reaching the gate restores zero HP. This does not prohibit independently earned regeneration or other valid recovery effects. Exact healing amounts, immediate versus ongoing card effects, activation timing, stacking, repeat-visit behavior and caps remain open. No free recovery through reopening, revisiting or replaying a gate.

Permanent progression must include valuable non-damage upgrades, not merely damage or signature-spell mutation improvements. The owner explicitly identifies percentage experience gain as an example, alongside earned health recovery. This broadens the character-build choices and supports different preparation strategies. Candidate categories include offensive power, defensive stats, recovery, experience gain, mobility and gathering efficiency; examples beyond gate recovery and XP gain are not approved mechanics or numerical values. The XP sources, progression recipient and earning/retention rules, allocation costs, upgrade availability in the first playable and exact relationship to Arcane Web or other permanent progression are open. Preserve temporary Hunt Cards versus permanent upgrades, separate spell capacity and research, and preconfigured defensive spell rules. Avoid automatic full healing, mandatory recovery picks, runaway scaling or forced investment in a single build.

Candidate acceptance: reach a gate with missing HP and no applicable recovery effect; verify unchanged HP while banking and card selection remain functional. Exercise an earned recovery card and permanent upgrade according to their later agreed effect rules, including resume/revisit without unintended repeat grants. Demonstrate that meaningful non-offensive permanent investment can support the player's progression. Do not select exact percentages or XP mechanics here.

## V08.15 — Character progression and cross-school mastery (approved direction)

The owner wants permanent character upgrades associated with particular schools of magic, with some of the same benefits obtainable as temporary Hunt Cards. A permanent upgrade and its corresponding card can reinforce each other. Example identities: Frost offers HP/armor, Arcane offers experience gain, and Fire may offer offensive benefits. These are illustrative identities, not an exhaustive allocation or fixed values. Cards support crafted magic and expire at definitive Hunt endings. The exact stacking formula, diminishing returns, caps, XP acceleration and balance remain open; the illustrative 100 × 1.20 × 1.25 armor calculation is not an approved formula.

The progression loop is approved in V08.17 below: earn character XP during Hunts, gain permanent character levels, earn Arcane Points and invest in the original connected Arcane Web. Earned XP survives death independently of material banking. Character progression remains separate from Main Spell levels, mutator research and temporary cards.

## V08.16 — Cross-school investment (approved)

The owner explicitly approved requiring actual play and development of the relevant school before investing in or unlocking its Arcane Web progression. One shared Arcane Point pool serves the schools. General learned character bonuses remain effective when switching active archetype; spell- and mutator-specific bonuses apply only when the relevant magic is used. A Fire specialist can gain Frost defensive or Arcane XP benefits by developing those schools. Deep specialization and broad diversification must both be viable; no mandatory all-school grind, exact mastery thresholds, respec rules or numerical balance approved.

Candidate acceptance: distinguish permanent general bonuses from conditional school/mutator effects and temporary cards; demonstrate complementary permanent/card effects and no free gate recovery. Later, verify cross-school investment eligibility, shared point accounting and persistence of general learned bonuses on switching. First playable remains Fire Tier I with initial Web progression only; no requirement to implement other playable schools or a full Web now.

## V08.17 — Experience, School Mastery and investment gates (approved)

The owner approved two independent experience tracks: global Character XP and permanent Character Level, which awards Arcane Points to the shared pool, and School Mastery, which develops individually through playing the relevant school and governs access to deeper parts of that school's Arcane Web. Both earned Character XP and School Mastery persist when a Hunt ends in death, independently of unbanked material loss and temporary card expiry. Defeating normal enemies, Elites, Rares, minibosses and Wyrms contributes to XP; precise awards, additional sources, level curves and mastery attribution rules are open.

The owner additionally requires actual prior investment in the relevant school to unlock certain deeper portions of the Web. Playing a school or accumulating unspent Arcane Points alone is insufficient for those nodes. School Mastery, point availability and school-specific prior investment are distinct requirements; exact thresholds and prerequisites remain open; V08.18 defines respec and relocking direction. Preserve global learned general bonuses and conditional spell/mutator effects. Do not equate Character Level or School Mastery with Main Spell Level or automatically grant research.

Candidate acceptance: show a failed Hunt retains legitimately earned XP/mastery while losing only unbanked materials and temporary cards as already agreed; show earned levels provide Arcane Points and actual school investment opens eligible deeper nodes only when prerequisites are met. Cross-school gameplay remains deferred beyond Fire Tier I first playable. No exact cap, rate, cost or additional first-playable school is approved.

## V08.18 — Earned Arcane Web respec (approved)

The owner selected C: allow Arcane Point redistribution outside Hunts at a material cost. Character Level and School Mastery are retained. Deeper upgrades relock when the revised investment in their school no longer satisfies prerequisites; invalid bonuses cannot remain active. Preserve the shared earned-point budget, without point duplication or permanent loss of character progression. This supports magic experimentation while keeping investment meaningful; costs must be attainable without discouraging build exploration. Exact materials, quantities, pricing curve, partial versus full respec, dependency/refund handling and availability in the first playable remain open. No free unlimited respec and no irreversible investment policy.

Candidate acceptance: demonstrate an eligible paid respec outside a Hunt, reject an unaffordable or in-Hunt attempt, preserve levels/mastery and total earned Arcane Points, and prevent retention of invalidated deeper effects. The detailed interaction and numerical costs require later design. No additional first-playable scope approved here.

## V08.19 — Character Level cap and Ascension (approved)

The owner agreed to option C: a finite regular Character Level cap and limited Arcane Point budget so the entire Arcane Web cannot be active simultaneously. Respec remains available under V08.18. After reaching the regular cap, a separate endgame Ascension progression system supports continued meaningful permanent development. The owner emphasizes long-term player engagement. Preserve distinct builds and meaningful choices; Ascension must not circumvent the finite Web allocation budget. The desired retention direction is continued challenges and experimentation rather than merely higher numbers or grind.

The numerical cap, total points, earning curve, Ascension eligibility, progression, rewards and limits require subsequent design. Ascension is explicitly deferred beyond the first playable; no extra school, Wyrm tier or mode is added to its scope.

Candidate later acceptance: verify that regular progression stops awarding points at the agreed cap, the full Web cannot be activated simultaneously, and post-cap progression remains meaningful without bypassing investment prerequisites. No specific Ascension implementation or balance approved.

## V08.20 — Early game progression (approved)

The owner approved an initially fast, gradually slowing advancement pace for Character Level and School Mastery, with increasing XP requirements for subsequent levels or mastery milestones. Early game should provide frequent meaningful progress, mid game should broaden specialization and cross-school options, and late game should require greater effort toward advanced upgrades. The exact curve shape, numerical rates, rewards and thresholds are balancing decisions, not approved formulas.

The first Arcane Point must be attainable during the first Hunt without requiring an Ashfang victory. This is a reachable progression target, not a guaranteed point for every possible short or abandoned attempt. Failed Hunts retain legitimately earned Character XP and School Mastery under V08.17. Preserve the finite regular point budget and separate deferred Ascension system. Higher Wyrm tiers and Endless Mode remain deferred beyond first playable.

Candidate acceptance: demonstrate a fresh character earning a first Arcane Point before defeating Ashfang in a representative first Hunt, retaining the earned progression after failure and subsequently investing outside the Hunt. Validate early pace against actual playtesting; do not mandate a particular XP amount, duration, level count or endgame implementation.

## V08.21 — Arcane Web node design and Legendary hybrids (approved)

The owner approved five distinct node categories:

- Minor: small, stackable improvements.
- Major: more substantial improvements requiring prior investment.
- Keystone: distinctive effects that influence playstyle and require meaningful school development.
- Mutator: conditional amplifiers of already researched and equipped mutators; no automatic research or additional Main Spell capacity.
- Legendary: exceptional effects with multiple active surrounding prerequisite nodes. Five surrounding nodes is the owner's illustrative example, not a fixed universal count.

Both School Legendary nodes, rewarding deep specialization in a single school, and Hybrid Legendary nodes, rewarding investment in multiple schools through unique cross-school synergies, are approved. Preserve finite regular Arcane Point budget and meaningful build choices. On respec, a Legendary effect must cease when its prerequisites are no longer met. Mastery and investment thresholds and possible Wyrm-tier requirements are design candidates; exact rules, node placement, activation cost, number, visual treatment and effects remain open. Thermal Shock (Burn plus Chill) is an illustrative hybrid effect, not an approved combat mechanic.

Candidate acceptance: distinguish node types and prerequisites, prevent premature Legendary activation and retain the shared point budget; demonstrate school and hybrid paths later and invalidate effects after a prerequisite-breaking respec. First playable remains the agreed initial Fire Tier I Arcane Web slice; no requirement to implement every node category or hybrid path in it.

## V08.22 — Hybrid Arcane Web discovery (approved)

The owner selected C: show the overall Web structure and Schools of Magic while progressively revealing deeper nodes and their effects through School Mastery and actual investment. Some Legendary nodes remain hidden until specific discovery conditions are met, including Hybrid Legendary nodes revealed by development across multiple schools. Discovery of magic itself is a long-term gameplay reward. Visible nodes must communicate sufficient effects and prerequisites for informed investment choices; avoid requiring blind investment.

Distinguish revealing a node from meeting its activation prerequisites, paying its cost and applying its effects. V08.18 respec and V08.21 Legendary prerequisite rules remain binding; discovering a node does not bypass investment or mastery requirements. Exact reveal thresholds, hinting and visual treatment, and first-playable breadth remain open; V08.23 confirms permanent discovery.

Candidate acceptance: demonstrate a visible overview, progressively revealed deeper information and informed choices; later verify hidden school and hybrid Legendary discoveries without premature activation. First playable remains the agreed initial Fire Tier I Web slice; no requirement to implement every school, hidden Legendary or the full Web.

## V08.23 — Permanent Arcane Web discovery (approved)

The owner approved permanent knowledge of discovered nodes, including after a full respec. Distinguish three player-facing states:

- Undiscovered: effect and exact prerequisites are not yet known.
- Discovered: knowledge is retained, whether or not activation prerequisites are currently satisfied.
- Activated: purchased, currently eligible node; effects apply subject to any conditional spell/mutator requirements.

Discovery survives death, archetype changes and respec; activation is still governed by the finite Arcane Point budget and current prerequisites. The player can ultimately discover 100% of the Web without activating 100% simultaneously. Discovery progress and breakdowns by node category are proposed presentation directions; the example counts and percentages are illustrative only.

Design principle: **Knowledge is permanent. Power is a choice.**

Candidate acceptance: reveal a node, retain its knowledge across respec and other relevant lifecycle changes, remove its effect when activation prerequisites no longer hold, and prevent discovery from granting unearned power. Exact progress UI, disclosure rules and first-playable breadth remain open. No scope or phase expansion.

## V08.24 — First playable Arcane Web and long-term vision (approved)

The owner approved a small but functional Fire sector for the first playable, targeting approximately 15–25 functional nodes. Include Character XP and Level, Fire School Mastery, shared Arcane Points, Minor and Major nodes, at least one Keystone and one Mutator node, progressive and permanent discovery, and earned material-cost respec. Legendary activation, cross-school investment/gameplay and Ascension remain deferred. The full Web need not be implemented to demonstrate the approved concepts; do not present nonfunctional placeholders as working gameplay.

The owner identifies Path of Exile 1 and 2 as long-term inspiration for a large interconnected skill network, meaningful routes, specializations and build diversity. This is a product-experience reference, not approval to copy the games' specific rules, content, visual assets or technology. Aetherion retains its six-school magic identity, mastery/investment prerequisites, permanent discovery, researched mutator integration, card synergy and School/Hybrid Legendary ambitions. No final node count is approved.

Candidate acceptance: earn a first Arcane Point before Ashfang victory, retain earned progress after death, make distinct meaningful Fire build choices, reveal and permanently discover nodes, apply a researched/equipped mutator amplifier, and perform an earned respec without retaining invalid effects or losing discovered knowledge. Observe differences in later Hunts. Exact Fire node list, topology, thresholds, effects, costs and balance remain open. First playable remains Fire Tier I; no phase advancement.

## V08.25 — Defensive Spellcraft customization (approved)

The owner approved three dimensions of defensive Spellcraft: Effect (defensive behavior and its attributes), Trigger (preconfigured automatic activation condition), and Appearance (material-driven visual customization consistent with actual gameplay). Include one fully functional configurable Fire defensive spell in the first playable. Preserve V08.5 and V08.6: configuration occurs before a Hunt; activation is automatic only when the configured condition and availability permit it, without manual cast or override. Offensive hybrid controls are unchanged. Materials determine available permanent properties; Arcane Web upgrades and temporary Hunt Cards can amplify the prepared defensive magic without replacing authored fundamental mechanics or granting unearned permanent upgrades.

Illustrative candidates, not selected effects or rules: damage absorption, reduction, knockback, defensive fire burst; health threshold, heavy incoming attack or nearby enemy count; color, shape, intensity and particles. Flame Barrier with 100 HP absorption, five-second duration, 30-second cooldown, below-30% health trigger and nearby Burn is an example, not an approved recipe or balance commitment. Exact effects, trigger options and evaluation/rearming semantics, threshold ranges, recipes, cooldowns, visual options and numerical balance remain open. No assumption of multiple defensive slots, a defensive Main Spell level ladder, or a scripting system.

Candidate acceptance: craft and configure the Fire defensive spell before a Hunt; demonstrate the selected effect, trigger and readable appearance, observe automatic activation only when eligible, accurate cooldown feedback and no manual override, and verify any supporting Web/Card upgrades respect permanent/temporary boundaries. Final effect and trigger selection is recorded in V08.27. No phase advancement.

## V08.26 — Magical defensive trigger composition (approved direction)

The owner agreed to configurable defensive conditions and later combinations (option C), with an explicit requirement: the experience must be magical, immersive and exciting, not a developer-oriented rule editor. First playable supports one configurable condition; more advanced combinations can be earned through research and permanent progression later. Preserve pre-Hunt configuration, automatic activation only when eligible, and no manual override. Do not expose programming syntax, Boolean operators or a technical rule-builder interface as the primary player experience. Magical presentation must still communicate the actual activation conditions clearly.

Proposed UX concept: Runic Spell Binding, where the mage binds symbolic runes to a spell in a ritual circle. Example Blood, Peril and Impact runes represent health, surrounding danger and a powerful attack; example Convergence and Echo runes represent combined or alternative conditions. Blood Rune and Flame Barrier are selected in V08.27; other names, visuals, sockets, rituals and exact combinations remain proposals. Parameters, evaluation ordering, cooldown/rearming and discovery/research requirements remain open. No general-purpose scripting or unlimited rule composition is approved.

Candidate acceptance: configure one condition before a Hunt through an understandable magical interaction; show actual activation only when the condition and availability allow, readable cooldown feedback and no manual override. Later prove that advanced combined conditions are earned, accurately explained and evaluated, without turning Spellcraft into a programming interface. First-playable scope and preparation phase remain unchanged.

## V08.27 — Flame Barrier and Blood Rune (approved)

The owner selected Flame Barrier as the first-playable defensive spell and Blood Rune as the first configurable activation rune. The Fire mage crafts a protective fire barrier and binds it to their life force before a Hunt through a magical interaction. The barrier activates automatically when health is below the configured threshold and the spell is available; manual casting or override remains excluded. First playable supports one configurable condition. Further runes and combinations are deferred under V08.26.

Flame Barrier and Blood Rune are selected concepts and names for first playable, not approval of the earlier illustrative numbers or secondary Burn effect. Exact damage absorption, duration, cooldown, threshold ranges, evaluation relative to incoming damage, rearming, recipes, visual customization and secondary effects remain open. Preserve earned recovery rules, readable cooldowns, material-driven crafting and supporting Arcane Web/Hunt Card synergy.

Candidate acceptance: craft Flame Barrier, bind and configure Blood Rune outside a Hunt via an understandable magical interaction, observe eligible automatic activation and real protection, verify no activation above the threshold or when unavailable, and verify accurate cooldown feedback and absence of manual override. Test repeated conditions and damage ordering once detailed semantics are agreed. First playable remains Fire Tier I; no phase advancement.

## V08.28 — Hybrid boss encounter philosophy (approved)

The owner selected C: combine permanent character progression, authored offensive and defensive magic, player skill, positioning, timing, distinctive boss mechanics and meaningful interaction with the dynamic/destructible environment. Bosses must not merely be ordinary enemies with inflated HP. Their challenge should reward both preparation and the ability to use a build. Readable counterplay, mobile clarity and physical consistency remain binding. World interactions must not bypass or permanently obstruct mandatory progression.

Higher Wyrm tiers increase overall encounter power exponentially under V08.7 and introduce qualitatively more demanding mechanics. The illustrative progression is Tier I foundational mechanics, Tier II expanded patterns, Tier III combined mechanics, Tier IV complex environmental interactions and Tier V a pinnacle test of build and player skill. This is a conceptual rubric, not a selected per-tier attack list or a requirement to scale every individual stat exponentially. Wyrms changing terrain or creating hazards during combat are candidate mechanics; exact attacks, phases, telegraphs, counterplay, terrain changes and numeric balance require design.

First playable remains Fire Tier I: mandatory Bell Warden before Ashfang, after the single safe gate; The Reliquary remains optional. Preserve readiness philosophy (no forced losses, artificial grind gates or mandatory single build). Candidate acceptance: demonstrate distinguishable boss roles, intelligible attack patterns and meaningful movement, spellcraft and world interaction; later compare adjacent tiers for meaningful mechanical differences as well as overall power. Exact first-playable mechanics and acceptance remain open. No phase advancement.

## V08.29 — Dynamic boss phases (approved)

The owner selected C: phase transitions may combine remaining HP, combat events and environmental conditions. Tier I should remain relatively predictable while higher tiers introduce more dynamic transitions. The owner explicitly requests an Ashfang aerial phase: the Wyrm takes off, breathes fire over the terrain and then lands in a powerful attack aimed at the player. Provide readable anticipation and an opportunity to evade; the attack may reshape terrain rather than merely play cosmetic effects. Exact phase order, timing, health thresholds, targeting lock, attack geometry and balance remain open. Awakening, Eruption, Inferno and Skyfire are illustrative names and not a final phase list.

## V08.30 — Enemy terrain destruction (approved)

Enemy attacks must be capable of causing actual terrain damage; destructibility is a world property, not exclusive to the player. The owner explicitly extends the direction to ordinary enemies, Elites, Rare encounters (including The Reliquary), minibosses (including Bell Warden) and Wyrms. Bosses in particular must have the potential for substantial terrain destruction consistent with their strength. Potential impact varies with attack, enemy and terrain properties. Ordinary enemies generally have local effects, stronger attacks can cause larger changes, and Rare encounters may have distinctive terrain interactions; do not infer a fixed universal power hierarchy or identical abilities for every creature.

Preserve meaningful positional counterplay and mobile readability. Terrain changes must be physically coherent and affect gameplay, without accidentally making required objectives unreachable, bypassing Bell Warden, eliminating all viable counterplay or compromising safe gates. The Reliquary remains hidden, chance-based and optional. Specific terrain transformations, attack mechanics, destruction limits, recovery semantics and performance budgets are open; no implementation architecture selected.

Candidate first-playable acceptance: demonstrate enemy-caused terrain damage beyond cosmetic effects, distinct terrain interactions for The Reliquary, Bell Warden and Ashfang, Ashfang's readable aerial sequence with terrain-directed fire breath and player-targeted landing attack, and continued valid traversal and mandatory progression. Verify varied arena states and preserve optional Rare encounters. No higher-tier gameplay or implementation authorized.

## V08.31 — Environmental combat synergy (approved)

The owner approved one coherent physical world in which both players and enemies can experience consequences of combat-driven environmental changes. Enemies may be affected by physical consequences of their own attacks and attacks by other enemies, depending on resistances and properties. Players may deliberately use those interactions to their advantage. Shared physical rules do not imply identical resistances, vulnerabilities, or direct friendly-fire targeting policies for every entity.

Design principle: **One world. Shared physics. Emergent combat.**

Illustrative interactions include Ashfang exposing hidden resources through rock destruction, Bell Warden collapsing a pillar whose debris damages enemies, The Reliquary exposing a hidden passage, Ash Slinger igniting vegetation that spreads fire, and a Wyrm opening a fissure that allows lava to flow. These are candidate examples, not mandatory first-playable mechanics, approved loot sources or commitments to specific simulation features. Wyrm-exclusive materials still originate only from legitimate Wyrm victories. Preserve V08.13 and V08.30: optional Rare encounters, safe gates, mandatory Bell Warden progression, readable counterplay and viable traversal.

Candidate first-playable acceptance: demonstrate at least one meaningful enemy-caused environmental consequence that can affect another enemy or the originating enemy where its properties permit, and demonstrate deliberate player use of the interaction. Exact hazards, material provenance for exposed ordinary resources, resistance and direct friendly-fire rules, kill/XP/loot attribution, simulation limits and performance acceptance remain open. No implementation architecture or scope expansion authorized.

## V08.32 — Enemy intelligence and environmental awareness (approved)

The owner selected C: creature behavior responds to the player, terrain changes, other creatures and environmental hazards, according to the creature's nature, intelligence and instincts. The owner explicitly requires animals to behave like animals and zombie-like creatures to wander. Creatures inhabit the world rather than existing solely as attackers; recognizable noncombat behavior is part of the intended experience. A creature need not act intelligently or optimize survival. Preserve existing creature identities and the shared physical consequences approved in V08.31.

Illustrative behavior directions (not selected per-species mechanics): animals hunting, resting, fleeing or defending territory; pack animals coordinating; undead aimlessly wandering and responding to stimuli; intelligent creatures patrolling or cooperating; Rare creatures exhibiting identity-specific behavior; Wyrms interacting with and defending their habitat. The Hollowed wandering, Mire Hound flanking and Ash Priest seeking protection illustrate recognizable differences. No requirement to simulate every example, add new creatures, or implement a comprehensive ecosystem or continuous offscreen simulation in first playable.

Candidate first-playable acceptance: demonstrate recognizable noncombat wandering for an undead creature and contrasting animal-like behavior for an existing animal-like creature; demonstrate behavior responding appropriately to a changed route or hazard where the creature's nature permits it. Preserve readable combat, optional Rare encounters, safe gates and mandatory progression reachability. Exact behavior sets, perception ranges, tactical decisions, habitat and ecological rules, navigation/recovery and simulation budgets remain open. No architecture, implementation or phase advancement authorized.

## V08.33 — Creature relationships and living ecology (approved)

The owner approved creatures having relationships and interactions independent of the player. Creatures that are hostile toward the player are not automatically allied with one another. Relationships should complement species identity, intelligence, instincts and environmental awareness (V08.32), and the shared physical world (V08.31).

Candidate relationship and behavior categories: friendly (acceptance or support), neutral (mostly ignore), hostile (potential combat), predator/prey (hunting or escape), territorial (habitat defense) and fear (avoidance of more threatening creatures). These are conceptual categories, not a final taxonomy, relationship matrix or requirement that all six be supported in first playable. Illustrative emergent situations include Mire Hounds hunting other creatures, The Hollowed wandering nearby, and animals fleeing a Wyrm while undead remain unaffected by fear. Exact creature pairings and reactions remain proposals.

Design principle: **The player is part of the world, not its center.**

First playable includes a limited meaningful subset of relationships among existing Fire creatures. Candidate acceptance: observe at least one recognizable creature-to-creature interaction not initiated by the player and a contrasting relationship, with behavior coherent with creature identity and environmental state. Preserve optional Rare encounters, safe gates, mandatory Bell Warden progression before Ashfang, and legitimate Wyrm victory settlement. Exact species pairings, perception and behavior rules, kill/XP/loot attribution, population safeguards, simulation scope and performance budgets remain open. A full ecosystem, population dynamics, continuous offscreen simulation or new creature roster is not required in the first playable. No architecture, implementation or phase advancement authorized.

## V08.34 — Creature perception system (approved)

The owner approved creature-specific senses rather than automatic knowledge of the player's exact location. Perception supports natural behavior, relationships and environmental awareness under V08.32–33. First playable includes Sight and Hearing. Sight considers distance, obstacles and visibility; hearing can respond to footsteps, explosions, spells, combat and terrain destruction as appropriate to the creature. A powerful spell may unintentionally attract nearby creatures. Not every creature needs identical senses or responses.

Scent (particularly for animals) and Arcane Awareness (particularly for magical creatures) are approved long-term directions, deferred from first playable. Examples of a Mire Hound tracking scent, a Hollowed responding to sound and a Wyrm sensing magic illustrate future distinctions; exact species assignments and detection capabilities are not selected here.

Design principle: **Perception, not omniscience.**

Candidate first-playable acceptance: demonstrate sight-based detection with relevant occlusion and distance, a creature reacting to an audible event without direct sight of its source, and lack of automatic exact player-position knowledge when the player is not perceived. Demonstrate different creature responses as appropriate to identity, and preserve readable combat, safe gates and mandatory progression reachability. Exact perception ranges, stimulus strength, sound propagation and occlusion, alert/search behavior, memory, special encounter awareness and simulation budgets remain open. No architecture, implementation or phase advancement authorized.

## V08.35 — Creature awareness and memory (approved)

The owner approved natural creature-specific awareness, memory and disengagement following V08.34 perception. Losing sight of the player does not necessarily erase knowledge of a prior observation. Creatures may investigate stimuli, pursue a perceived threat, search its last known location, warn other creatures where appropriate, and eventually return to natural behavior. Renewed perception can change their response. They must not acquire the player's exact current location merely through memory. Differences in intelligence, instinct, memory duration, pursuit range, territory and response to blocked or destroyed routes preserve creature identity.

Conceptual awareness cycle: Unaware, Suspicious, Alerted, Searching and Disengaged, with transitions depending on perception and creature-specific behavior. This is a product behavior illustration, not a mandatory sequential state machine, implementation choice or required identical state set for each creature. The Hollowed searching less purposefully than a Mire Hound is illustrative.

Reject artificial aggro boundaries that cause an enemy to abruptly turn around and immediately restore all HP. Natural disengagement, appropriate territorial constraints, legitimate healing and encounter-specific recovery are not excluded; their rules remain open. Preserve safe gates, readable counterplay, optional Rare encounters and mandatory Bell Warden progression. Do not infer unlimited pursuit, permanent knowledge or a new persistent world simulation requirement.

Candidate first-playable acceptance: demonstrate awareness retained after losing sight, a search using last known information rather than live hidden player coordinates, meaningful differences in pursuit/disengagement between existing creatures, and absence of an artificial boundary-triggered instant full health reset. Exact memory durations, perception confidence, state transitions, warning propagation, pursuit limits, healing/recovery and simulation budgets remain open. No architecture, implementation or phase advancement authorized.

## V08.36 — Simple emergent rewards (approved direction)

The owner agreed to emergent rewards provided they do not become too complicated. Ordinary creature materials may remain available regardless of whether death results from the player, other creatures or the environment. The player earns XP for meaningful direct or indirect contribution to defeat, not unrelated autonomous creature deaths. Deliberately causing environmental damage or luring a creature into a hazard can qualify; do not make XP depend solely on the final hit.

Prefer a simple binary eligibility rule for first playable; no contribution percentages, proportional damage-based XP accounting or elaborate scoring system. The precise minimum participation rule and how intentional indirect contributions are recognized remain open. The earlier scenario table is illustrative, not a requirement for separate award algorithms or guaranteed loot on every death.

Preserve legitimate Wyrm victory and exclusive material provenance, existing reward banking, and the distinction between permanent XP and material security. Ordinary environmental deaths must not silently award Wyrm progression or bypass mandatory encounter milestones. Exact loot eligibility, XP amounts, school mastery attribution, repeat/revival safeguards and settlement remain open.

Candidate acceptance: ordinary loot can be obtained after an environmental death, meaningful direct or indirect player participation can grant XP, and unrelated deaths do not grant player XP. Verify no duplicate reward and no progression bypass. Keep the rules understandable and implementation proportionate. No architecture, implementation or phase advancement authorized.

## V08.37 — Hybrid procedural world generation (approved, high priority)

The owner approved the hybrid approach and explicitly emphasized the importance of terrain generation, explaining that this motivated the earlier WorldPainter and World Machine references. Procedural world generation is a core product quality, not an incidental feature. Design principle: **Procedurally generated, handcrafted in feeling.**

Generate natural landforms (mountains, valleys, rivers), vegetation, resources coherent with geology, creature habitats coherent with ecological rules, and branching Hunt routes. Combine these with authored building blocks for ruins and distinctive locations, placed variably, and boss arenas with recognizable identity and variable terrain. These are approved generation directions, not a commitment to full geological/ecological simulation or identical feature breadth in every first-playable seed.

First playable: Fire Hunt with recognizable forest-path entry, increasing volcanic influence toward the volcano and Ashfang, meaningful variation between Hunts, the approved single safe gate before Bell Warden and Ashfang, mandatory Bell Warden progression, optional chance-based The Reliquary, and reachable mandatory objectives. Preserve physical consistency and meaningful terrain destruction; procedural layout and later combat damage must not accidentally bypass or permanently block required progression.

WorldPainter and World Machine are high-priority research references. See [terrain generation references](TERRAIN-GENERATION-REFERENCES.md) for documented authoring concepts, layout/masks, erosion and terrain-derived distributions. Study and evaluate relevant techniques during authorized P04/P05 work. Do not equate inspiration with adopting their runtime, code, proprietary algorithms, editor, assets or dependencies.

Candidate first-playable acceptance: inspect several reproducible generated Fire Hunts for distinct routes, coherent natural relief, material and vegetation distributions, recognizable landmark identity, and valid mandatory progression; evaluate perceived handcrafted quality and generation cost on the intended platforms. Exact generation feature depth, map dimensions, route topology, algorithm, terrain representation, seed lifecycle, quantitative quality/performance thresholds and technical validation remain open. No architecture, implementation or phase advancement authorized.

## V08.38 — Continuous biome transitions (approved)

The owner approved gradual archetype influence across one coherent landscape rather than abrupt transitions between disconnected biome zones. The influence of the selected School of Magic becomes increasingly apparent as the player approaches the Wyrm's domain. It affects terrain and geology, temperature and vegetation, water, lava and other environmental phenomena, creature habitats, available materials, atmosphere, lighting and ambient audio. The player should feel the Wyrm's influence before encountering it.

Fire Tier I is the first application. A healthy woodland entry, scorched woodland, volcanic foothills and Ashfang's volcanic domain illustrate increasing influence; these are not fixed zones, a mandatory sequence of four named areas, selected assets or numerical boundaries. The same philosophy extends to all six Schools of Magic over time; no additional school is included in first playable.

Preserve V08.37 hybrid procedural generation, recognizable forest-path entry, meaningful route variation, geology and ecology coherent with the environment, the single safe gate before mandatory Bell Warden and Ashfang, optional The Reliquary and guaranteed required reachability. Natural local discontinuities such as cliffs or riverbanks are compatible with coherent transitions; do not require uniform monotonic change at every coordinate. WorldPainter and World Machine remain high-priority research references.

Candidate first-playable acceptance: compare several generated Fire Hunts and observe recognizable, gradual changes in terrain, vegetation, atmosphere and relevant gameplay distributions as the player approaches Ashfang, without artificial biome seams or loss of required reachability. Exact influence profiles, generation fields, environmental feature depth, presentation parameters and measurable acceptance thresholds remain open. No new simulation systems, architecture, dependencies or phase advancement authorized.

## V08.39 — Environmental influence per Wyrm tier (approved)

The owner approved increasing environmental influence with Wyrm tier. Higher-tier Hunts should reflect the power of the Wyrm in the landscape itself, not just stronger enemies. Different tiers should offer meaningful differences in natural terrain, visual identity and atmosphere, environmental hazards and material gathering opportunities, consistent with the relevant School of Magic.

Illustrative progression: Tier I local archetype influence, Tier II stronger regional influence, Tier III substantial landscape changes, Tier IV extreme environmental conditions, Tier V a landscape dominated by magic. These are qualitative illustrations, not fixed thresholds, required spatial extents, exact mechanics or selected numerical values. Preserve V08.7 exponential overall Wyrm power; this does not mandate exponential scaling of every environmental parameter.

The intended product direction is a shared procedural generation capability with different school/tier influence profiles, rather than five separately authored fixed maps. Preserve V08.37 hybrid procedural generation and V08.38 gradual transitions; maintain recognizable forest-path entry, meaningful variation, safe gates, required encounter reachability, optional Rare encounters and readable counterplay. New gathering opportunities do not alter the exclusive provenance of Wyrm materials or legitimate victory requirements. Exact profile parameters, distribution, hazards and implementation remain open; no algorithm, architecture or dependency selected.

First playable remains Fire Tier I. Demonstrating adjacent-tier differences is a future acceptance candidate when higher tiers are authorized; do not require higher-tier content, a fixed five-profile implementation, or higher-tier runtime tests for first playable. Preserve Tier I generation acceptance and research the extensibility of the generation direction in the authorized P04/P05 phases. No phase advancement.

## V08.40 — Exploration and environmental storytelling (approved)

The owner approved curiosity-driven exploration: the world itself provides meaningful visual and auditory clues to discoveries rather than relying on ubiquitous objective markers, minimap icons or arrows. Exploration should be rewarded and procedural generation must place clues coherently with the actual landscape, material distributions, habitats and encounters, not merely scatter arbitrary hints.

Illustrative clues include burnt or fallen trees indicating creature activity, unusual rock coloration suggesting a deposit, ruins inviting investigation, creature sounds, large claw marks suggesting proximity to a Wyrm, and unusual magical phenomena suggesting a possible Rare encounter. These are candidate examples, not mandatory features or guaranteed reward signals.

Candidate distinction: generated environmental clues associated with actual world features; emergent clues resulting from Hunt events such as creature-caused destruction; atmospheric details that need not signal a reward. This is a conceptual distinction, not a required three-part implementation or new tracking system. Preserve the approved living world, destructibility, continuous biome transitions and tier-dependent environmental influence (V08.30–39).

Fire Tier I remains the first playable. Preserve recognizable entry, mandatory encounter reachability, optional chance-based The Reliquary, safe gate, Bell Warden before Ashfang, and Wyrm-exclusive material provenance. Avoid making essential information depend solely on sound or color; exact accessibility and navigation aids remain open rather than prohibiting minimaps or all UI guidance.

Candidate first-playable acceptance: demonstrate meaningful environmental clues that guide discovery of actual world features on varied generated Hunts, without requiring pervasive objective markers. Exact clue types, density, presentation, discovery rewards and validation criteria remain open. No new quest system, architecture, dependency, production implementation or phase advancement authorized.

## V08.41 — Meaningful exploration and risk versus reward (approved)

The owner approved meaningful optional exploration during a Hunt, with natural trade-offs between risk, preparation and reward. Longer detours may yield additional materials and XP, while combat and environmental hazards can cost health and make the eventual Wyrm encounter more challenging. A shorter route can reduce preparation opportunities without imposing a mandatory grind or preventing a skilled player from progressing. Special encounters may offer valuable rewards but remain optional where previously defined as such.

An illustrative branching woodland route may offer a relatively safer path, a detour toward ruins, or a more dangerous optional Rare encounter, before converging toward the safe gate, Bell Warden and Ashfang. This is not a mandatory three-branch topology, fixed map, guaranteed Rare, explicit route-selection menu or requirement to classify routes with UI labels. Exploration should arise naturally from V08.37–40 procedural variation and environmental clues.

No artificial Hunt timer or compulsory grinding. Preserve the typical duration as a pacing target rather than a deadline, the mandatory Bell Warden before Ashfang, the single approved safe gate in Fire Tier I, optional chance-based The Reliquary, existing material banking, earned permanent XP, simple reward attribution (V08.36), no forced losses and legitimate Wyrm victory settlement. The safe route is relative, not guaranteed risk-free; additional exploration is not guaranteed to improve immediate combat readiness.

Candidate first-playable acceptance: demonstrate materially different optional routes or detours with understandable risk/reward differences, potential benefit from exploration and valid mandatory progression without completing optional encounters. Exact route topology, resource and encounter distribution, reward amounts, preparation/readiness and health balance, and pacing validation remain open. No new progression system, architecture, dependency, production implementation or phase advancement authorized.

## V08.42 — World generation quality (approved)

The owner approved technical correctness, visually convincing terrain and interesting gameplay as necessary quality dimensions for procedural generation. A technically valid but uninteresting world is insufficient.

| Criterion | Intended quality |
| --- | --- |
| Natural Geography | Convincing mountains, valleys and watercourses. |
| Geological Consistency | Materials and resource deposits fit the geology. |
| Ecological Consistency | Creatures and vegetation fit their habitats. |
| Replayability | Meaningful variation across Hunts. |
| Exploration | Interesting locations and optional alternate routes. |
| Accessibility | Required encounters and progression remain reachable. |
| Physical Consistency | Terrain supports the approved destruction and physical interactions. |
| Performance | Suitable for target mobile devices. |
| Reproducibility | The same seed and generation version reproduce the initial world for the same generation inputs. |

Acceptance must combine automated tests with actual visual assessment and playtesting across multiple generated worlds. Mobile performance requires representative device evidence, not inference from desktop results. Technical, visual and gameplay quality all need to be acceptable; no weighted score, numerical target or fixed sample count is selected. Reproducibility concerns initial generation, not identical subsequent player actions or every runtime state; additional inputs, versioning and cross-platform determinism semantics require technical definition.

Preserve approved hybrid procedural generation, continuous transitions, tier-dependent environmental influence, meaningful environmental clues, optional exploration and risk/reward (V08.37–41), safe gates and mandatory progression. Fire Tier I remains the first playable. Carry these product-quality criteria into authorized research and later quality-gate design; exact metrics, devices, evaluation rubric, sampling, test tools and technical enforcement remain open. No world-generation implementation, architecture, dependency or phase advancement is authorized by this decision.

## V08.43 — The Reliquary: Rare encounter (approved)

The owner approved preserving The Reliquary's rare ritual-based identity and extending it into Aetherion's physical world. It is associated with abandoned ruins and dark rituals; environmental magical clues can reveal its presence. It is not guaranteed in every Hunt and the player may decline the encounter without losing access to required progression.

| Mechanic | Approved direction |
| --- | --- |
| Discovery | Rare, not guaranteed per Hunt; discoverable through meaningful environmental clues. |
| Ritual Wards | Protect The Reliquary while present. |
| Corruption | Creates dangerous areas on the terrain. |
| Deepening | Rituals grow more powerful as combat progresses. |
| Destruction | Attacks can cause actual environmental damage. |
| Rewards | Valuable, distinctive materials. |

Historical reference: [V1 creature canon, section 12](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/docs/canon/creatures-and-encounters.md). The historical Ward, Corruption, Seal and Deepening design informs this direction; the old spawn percentage, node rules, numerical stats, fixed rite cycle, withdrawal conditions, art and runtime code are not adopted. Seal is a historical reference, not a separately approved new attack requirement.

Preserve readable counterplay, shared physical consequences, existing reward banking, optional risk/reward and Wyrm-exclusive material provenance. Distinctive Rare rewards must not grant Wyrm-exclusive materials or bypass mandatory Bell Warden progression. Exact reward exclusivity, rarity, payout, ward effects, phase transitions, terrain damage and encounter engagement/disengagement remain open.

Candidate first-playable acceptance: demonstrate a discoverable optional Reliquary encounter with protective wards, corruption, recognizable ritual escalation and meaningful environmental damage; demonstrate that players can avoid it and still complete required progression, and that eligible defeat yields the intended reward once. Validate rarity and balance across multiple generated Hunts later. Fire Tier I remains the first playable. No architecture, implementation or phase advancement authorized.

### V08.43 clarification — Future Rare encounter variety (owner intent)

V08.43 clarification: the owner explicitly intends multiple distinct Rare encounters in the eventual game; The Reliquary is only one of them and the first selected Rare for Fire Tier I first playable, not a limit on the future roster. Additional Rare identities, habitats, mechanics, school distribution, spawn rules and rewards remain open. No new first-playable encounters or phase expansion approved. V08.44 was subsequently approved on 2026-12-07; see the Bell Warden decision. Preserve the distinction between ordinary creatures, Elite variants, optional Rares, minibosses and Wyrms. Future Rares may have their own recognizable identities, habitats, encounter mechanics and distinctive rewards, including potentially multiple Rares within one school; this is a design direction, not a selected roster or per-school quota. The Reliquary's ritual mechanics are specific to its identity, not mandatory for all Rares. Preserve optionality, existing banking and Wyrm-exclusive material provenance.

## V08.44 — The Bell Warden (approved)

The owner approved The Bell Warden's design and explicitly welcomed its creepy atmosphere. It is the last monumental guardian before Ashfang, not an optional Rare. Its presence is foreshadowed by a distant heavy bell; tolls and environmental vibrations become more perceptible as the player approaches. After its defeat the bell falls silent and the path to Ashfang becomes accessible. The contrast between ominous sound and silence is an intended experiential beat, not a requirement for excessive audio volume or mandatory device vibration.

| Mechanic | Approved direction |
| --- | --- |
| Bell Smash | Powerful impact capable of producing a crater. |
| Shockwave | Physical wave through the landscape. |
| Toll | Powerful magical attack originating from the bell. |
| Rally | Calls supporting creatures. |
| The Bell Cracks | The damaged bell changes the Warden's attacks as combat escalates. |
| Destruction | Attacks destroy obstacles and reshape the battlefield. |

Historical reference: [V1 creature canon, section 13](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/docs/canon/creatures-and-encounters.md). Preserve its recognizable Smash, Toll, Rally and Crack identity while reconciling mechanics with the physical world and procedural terrain. Historical timing, health multipliers, numerical damage, fixed attack cycles, add caps, phase thresholds, node/arena rules, art and runtime code are not adopted.

Preserve the single approved safe gate before the mandatory miniboss and Wyrm, readable attack anticipation and counterplay, creature/environment interactions, material banking and legitimate Wyrm reward settlement. Terrain destruction or alternate routes must not bypass the required defeat or permanently block the route to Ashfang. The Warden is not a source of Wyrm-exclusive materials. Exact attack shapes, shockwave behavior, phase triggers, add identities and behavior, damage, rewards, audio attenuation and accessibility presentation remain open. Essential progression and combat information must not depend solely on sound.

Candidate first-playable acceptance: recognize the Warden's presence before seeing it, experience its distinct attacks and changed behavior after the bell cracks, observe meaningful terrain damage with fair counterplay, and verify that defeat silences the bell and enables Ashfang access without allowing progression bypass. Validate across representative generated terrain. Fire Tier I remains the first playable. No architecture, implementation or phase advancement authorized.

## V08.45 — Ashfang, the Fire Wyrm (approved)

V08.45 approved: Ashfang is the Fire Tier I climax, with Ground Combat (claws, tail, fire breath and heavy strikes), Aerial Combat (takeoff, landscape fire breath and telegraphed landing attack aimed at the player), and Volcanic Fury (increased aggression, destruction and volcanic hazards). Battlefield changes result from real attacks and physical interactions, not solely scripted presentation. Survivability must allow signature mechanics to be experienced without making combat a tedious DPS check. Exact attacks, transitions, timings, balance and hazard mechanics remain open.

The three combat forms are approved behavioral directions, not a mandatory three-phase state machine or fixed sequence. Preserve the earlier V08.28–31 hybrid encounter and phase-transition principles, including readable counterplay and more predictable Tier I behavior. Cover can disappear, hazards can develop, and previously safe positions can become unsafe because of physical world changes. Preserve player agency, the mandatory Bell Warden milestone, safe gate, existing material banking and legitimate Wyrm-exclusive victory rewards.

Candidate first-playable acceptance: experience recognizable ground and aerial combat, volcanic escalation and actual consequential terrain destruction; avoid the landing attack using readable warning and available movement; verify the encounter remains playable after destruction and sufficiently long to exhibit its identity. No fixed health multipliers, guaranteed attack count, invulnerability gates or old runtime code adopted.

## V08.46 — Voxel integrity and terrain traversal (explicit owner requirement)

V08.46 owner requirement: retain destructible voxel terrain and its pixel-art identity; one voxel edge corresponds to one source artwork pixel at the intended common world scale (1:1), not one physical display pixel. The owner observed in V2 that damaged voxel terrain sometimes made climbing difficult; this is a playtest observation, not a diagnosed root cause. Account for traversal of damaged terrain without increasing voxel size or discarding voxel destruction. Keep meaningful obstacles, physical consistency, fair counterplay and mandatory progression reachability. Exact movement, climb/step thresholds, collision, support, navigation updates, recovery, world units and technical solution remain open for P04/P05. Fire Tier I scope unchanged; no phase advancement.

Voxel scale is an artistic and physical-world requirement, not a commitment to V2's storage, chunking, renderer or locomotion implementation. The pixel reference is the source pixel-art scale in world space; screen scaling, zoom, device resolution and projected isometric appearance do not redefine voxel dimensions. Exact asset calibration and world-unit conversion must be specified and validated later.

Destruction should remain meaningful: cliffs, craters, collapsed structures and rubble may obstruct movement where physically appropriate. Small, otherwise traversable voxel irregularities must not create frustrating locomotion failures or accidental permanent traps. Do not solve the reported problem by silently enlarging voxels, removing destructibility, or allowing arbitrary traversal through solid material. Candidate technical investigations (not selected designs) include step-up/step-down behavior, slope and support queries, actor clearance, revision-aware navigation, and recovery from unintended traps. Preserve one authoritative terrain state and Kernel-mediated engine boundaries.

Candidate acceptance: compare intact and damaged pixel-scale voxel terrain; demonstrate ordinary traversal over representative small irregularities, traversable slopes and crater rims without repeated snagging; demonstrate genuine impassable obstacles remain meaningful, physical collision matches the world, and required progression remains reachable after representative player and enemy destruction. Validate movement and camera readability on mobile, including during Ashfang combat. Capture seeds, terrain changes and movement evidence to reproduce defects. Exact allowable step height, slope, actor geometry, recovery behavior and acceptance metrics remain open. No production implementation or architecture selection authorized; carry the explicit scale constraint into P04/P05 and test design into P08.

## V08.47 — Natural terrain traversal (approved)

V08.47 approved: intuitive natural terrain traversal through ordinary movement input; automatically step over small height differences, vault suitable low obstacles and climb eligible high walls, including deep destruction craters with walls taller than the player. No separate climbing button, complex controls or climbing stamina management. Preserve vulnerability during climbing, meaningful impassable surfaces, physical collision, 1:1 voxel/pixel scale, actual destructibility and required progression reachability. Exact surface eligibility, movement limits, descent and cancellation semantics, recovery, collision and navigation design remain open for P04/P05. Fire Tier I unchanged; no implementation or phase advancement.

The player expresses ordinary movement intent; traversal selects an appropriate action from the physical situation, without separate climbing controls. Auto Step, Vaulting and Climbing are approved movement capabilities, not prescribed software states or algorithms. A deep crater created by Ashfang may have walls taller than the player; a physically climbable wall must offer an intuitive exit even if ordinary step-up is insufficient. Climbing is not invulnerability or instant teleportation. Keep exposure to attacks and terrain hazards. Overhangs, material properties and lava are illustrative constraints, not finalized climbability rules. Controlled descent was subsequently approved in V08.48; exact physical limits and implementation remain open.

Preserve V08.46 and non-negotiable 11. Do not remove voxel detail, resize voxels, flatten the world, ignore collision or make every wall traversable to solve movement. No complex stamina system or mandatory new control gesture. Exact climb duration, speed, reachable ledges, actor clearance, interrupted movement and recovery from unintended traps require design and testing.

Candidate acceptance: use the same basic directional input on intact and damaged pixel-scale terrain to traverse small steps, vault a suitable obstacle and climb out of a representative crater deeper than actor height. Demonstrate that meaningful impassable surfaces and hazards remain effective; verify physical consistency and progression reachability after destruction. Test interruptions during climbing and mobile usability. A dedicated damaged-terrain traversal test scene is a candidate verification tool for later authorized phases, not an implementation commitment. No architecture selection or phase advancement.

## V08.48 — Controlled descent and fall damage (approved, revised)

V08.48 approved (revised): normal directional movement uses safe controlled descent when physically possible; ordinary traversal and controlled descent do not cause fall damage. Uncontrolled falls caused by destruction, loss of climbing support, knockback or explosions may cause impact-dependent damage. Apply consistent physical principles to creatures according to their properties. Preserve simple controls, pixel-scale destructible voxels, meaningful physical hazards, readable counterplay and mandatory progression reachability. Exact impact thresholds, damage, water mitigation, actor-specific responses and recovery remain open. No scope or phase expansion.

This decision resolves the controlled-descent candidate in V08.47: ordinary movement should use controlled descent where physically possible, without requiring an additional input or a complex climbing system. A controlled descent is not an uncontrolled fall. The player should not receive fall damage merely for using normal movement on traversable terrain. Genuine impassable surfaces remain meaningful; no guaranteed safe descent through arbitrary terrain, teleportation or invulnerability is implied.

An uncontrolled fall can occur when terrain beneath an actor collapses, a climbing surface loses support, an enemy knocks an actor over a ledge or an explosion displaces it. Fall damage is a possible physical consequence of landing impact, not an automatic penalty for elevation differences. Small impacts may be harmless; sufficiently severe impacts may be damaging or fatal. Water mitigation is a candidate from the initial proposal, not a finalized rule or a new fluid system requirement. Apply the same physical principles to creatures, allowing their locomotion, flight and other physical properties to influence outcomes.

Candidate first-playable acceptance: contrast normal automatic descent without fall damage with destruction-induced loss of support, interrupted climbing and forced displacement; demonstrate coherent impact consequences for the mage and representative creatures, without duplicate damage or loss of required reachability. Exact thresholds, impact calculation, surface responses, damage attribution, recovery and test metrics remain open for later design. No new implementation, architecture or phase advancement authorized.

### V08.48 clarification — Environmental resistance nodes (owner direction)

V08.48 clarification: owner wants Arcane Web nodes to modify environmental and physical consequences, explicitly suggesting reduced fall damage for Lightning (Storm is the historical working school name; final naming remains open). Such general learned bonuses can benefit a mage using another school under the established cross-school investment and activation rules. Baseline movement, climbing and safe descent must remain available without node investment. Exact node types, effects, values, school distribution, prerequisites and temporary Hunt Card overlap remain open. Fire Tier I first-playable scope unchanged; Lightning and cross-school gameplay remain deferred.

Extend the existing V08.15–24 progression direction to meaningful physical-world outcomes, not only spell output and conventional combat stats. Reduced fall damage modifies damage from uncontrolled falls as defined by V08.48; it does not make normal descent damaging, change physical collision, grant unrestricted movement, or require a new active control. Respect the shared finite Arcane Point budget, permanent discovery, earned activation prerequisites and respec rules. General activated bonuses may apply across currently equipped schools; spell-specific effects remain conditional.

Illustrative additional node ideas (not separately approved): Lightning recovery after a fall, Frost knockback resistance, Fire heat resistance and Necromancy corruption resistance. Existing Arcane XP/cooldown examples remain illustrative. No new school, final school name, damage formula, node tree, card or mandatory first-playable effect selected. No architecture, implementation or phase advancement.

## V08.49 — Environmental progression (approved)

V08.49 approved: selected environmental Arcane Web upgrades may overlap with temporary Hunt Cards and reinforce each other, making environmental survivability a meaningful alternative to pure damage investment. Preserve the existing cross-school investment and activation rules, temporary card lifecycle, accessible baseline traversal, uncontrolled-fall rules and finite permanent point budget. Avoid a separate resistance stat for every conceivable hazard. Lightning fall damage reduction is an illustrative future example; exact effects, values, stacking formulas, caps, costs and first-playable selections remain open. Fire Tier I unchanged; no implementation or phase advancement.

The player can invest in lasting resilience through activated Arcane Web nodes and reinforce selected effects during a Hunt through temporary cards. Both should produce meaningful, understandable benefits in the physical world. Overlap is selective, not a requirement for every node or hazard to have a corresponding card. This extends V08.15–24 and V08.48 without creating an additional progression system.

Illustrative Lightning example: a permanent 20% fall damage reduction and a temporary 15% reduction would combine to 35% under an additive model. This is an example, not an approved value, stacking formula, cap, specific node, card or first-playable effect. Preserve meaningful danger, ordinary movement and controlled descent without investment, existing reward banking and card expiration at definitive Hunt endings. Balance additive or other stacking, limits and effect categories during later design and testing. Lightning and cross-school gameplay remain deferred.

## V08.50 — The first playable Hunt (approved consolidated scope)

V08.50 approved: consolidated first-playable scope is a complete replayable Fire Tier I Hunt, from preparation through procedural woodland-to-volcanic exploration and combat, optional chance-based Reliquary, one safe gate, mandatory Bell Warden, Ashfang, Essence Absorption/results and permanent progression into another Hunt. Preserve all earlier approved roster, spellcraft, Arcane Web, lifecycle, destructible pixel-scale voxels, traversal, pacing and mobile-first requirements. Illustrative locations do not prescribe fixed map stages or arenas. No new major gameplay systems or scope expansion; detailed balance, defensive semantics and acceptance remain open. No implementation or phase advancement.

| Stage | Approved experience |
| --- | --- |
| Preparation | Prepare offensive and defensive magic and allocate available Arcane Points; begin a Fire Tier I Hunt. |
| Woodland | Begin on a forest path, explore meaningful alternate routes, gather materials and encounter ordinary creatures and possible Elite variants. |
| Increasing Fire influence | Gradually transition into scorched and volcanic surroundings, with optional detours and possible discovery of The Reliquary. |
| Safe gate | Exactly one before the miniboss and Wyrm; bank collected materials immediately, then two or three sequential one-of-three Hunt Card selections. No default HP restoration. |
| The Bell Warden | Mandatory pre-lair guardian; defeat it before accessing Ashfang. Its ominous tolling and physical combat retain the approved V08.44 identity. |
| Ashfang | Fire Wyrm climax on the volcano; ground and aerial combat, volcanic fury, real consequential terrain destruction and readable counterplay. |
| Victory and next Hunt | Legitimate defeat immediately secures remaining materials and earned Wyrm loot; Essence Absorption, full result screen and return to preparation. Use earned progression to improve the build and experience it in a subsequent Hunt. |

The labels describe an illustrative experience, not seven fixed physical areas, required intermediate stops, a fixed map or a fixed encounter script. Preserve the typical 15–25 minute completed Hunt target, with no timer. All seven approved ordinary Fire creatures and Elite eligibility are supported, not guaranteed to spawn in every Hunt. The Reliquary is optional and not guaranteed. Preserve safe gate protection, meaningful risk/reward, mandatory reachability and no destructive bypass of Bell Warden. Retain the approved 1:1 source-pixel voxel scale, simple automatic traversal, controlled descent and impact-dependent uncontrolled falls.

Permanent progression includes the first Main Spell upgrade (level 1 to 2), research and equip a compatible mutator, a functional initial Fire Arcane Web (approximately 15–25 nodes, per V08.24), character XP/level, Fire mastery, earned respec, and the approved preconfigured automatic Flame Barrier/Blood Rune. A tester must experience an earned improvement in a later Hunt. Preserve immediate victory banking, no duplicate payouts, pause/resume without rewind, abandonment/death losing unbanked loot, permanent XP/mastery retention and temporary cards expiring on definitive Hunt endings. Failure may lead to further preparation; no forced loss, required Rare, arbitrary minimum spell-level lock or mandatory grind.

The goal is a small complete game experience that motivates another Hunt, not a collection of engine demonstrations. The early V08 discussion draft is historical; this consolidated scope and later specific approved decisions govern where they differ. Specific numerical values, recipes, content distributions, exact defensive timing and measurable test thresholds remain open. Higher playable Wyrm tiers, other schools, cross-school play, Legendary activation, Ascension, longer expeditions, Endless and persistent-world mode remain deferred. No P03 or production implementation authorized.

## V08.51 — Reward and preparation balance (approved)

V08.51 approved: meaningful earned permanent progression should result from most seriously played Hunts, including failures; early upgrades are relatively attainable, a fresh-build Ashfang victory is possible but challenging, higher tiers typically require increasing preparation, and player skill can accelerate progress. No forced losses, compulsory grind or artificial time gates. Preserve earned XP/mastery, gate and victory material banking, loss of unbanked loot on failure, exclusive Wyrm reward provenance, temporary card lifecycle and the Fire Tier I scope. Exact XP curves, drop rates, recipes, upgrade prices and difficulty balance require playable builds and playtests; no guaranteed reward for every attempt or new progression system. No implementation or phase advancement.

| Outcome | Retained progress |
| --- | --- |
| Death before the gate | Earned character XP and School Mastery; unbanked materials are lost. |
| Death after the gate | Earned XP and mastery plus already secured materials; subsequent unbanked materials are lost. |
| Defeat The Reliquary | Earned XP/mastery and eligible distinctive materials subject to the existing banking rules; no Wyrm-exclusive material payout. |
| Defeat Ashfang | Earned XP/mastery, immediate permanent security of remaining collected materials and earned Wyrm rewards, and legitimate tier unlock under V08.9–11. Previously banked materials are not paid twice. |

Preserve V08.12–20, V08.36 and V08.41: failure does not erase earned permanent progress, temporary Hunt Cards expire on definitive endings, and optional exploration may improve preparation without guaranteeing it. A skilled fresh-build player should have a fair opportunity to defeat Ashfang; neither prior defeat nor a prescribed upgrade is required for entry or victory. Increasing preparation for later tiers is a long-term balance direction, not playable higher-tier scope. Early Arcane Point attainment and meaningful permanent build options follow the existing rules. No default gate healing or reward for inactivity.

Balance must be validated on playable builds with representative fresh and improved characters, successful and failed Hunts, and different player skill levels. Assess earned improvement across Hunts, typical Hunt duration, boss counterplay and whether repeated play is intrinsically rewarding rather than compulsory. Exact numerical targets, drop tables, costs, XP curves and difficulty parameters remain open for later design and testing. This is not a guarantee of victory, loot, or a permanent upgrade on every run.

## V08.52 — Defensive magic behaviour (approved)

V08.52 approved: Flame Barrier activates automatically below the configured Blood Rune HP threshold when available and the mage is alive; an active barrier absorbs damage up to its capacity or duration. No new activation during cooldown; when cooldown expires, automatically reactivate if the condition remains true and the spell is available. Fatal damage before activation cannot be retroactively prevented. Preserve pre-Hunt magical configuration, no manual cast or override, material-driven crafting, Arcane Web/Hunt Card amplification and simple controls. Exact capacity, duration, cooldown, threshold ranges, damage ordering within a simulation step, cooldown start and other numeric/technical details remain open for later design and playtests. No scope or phase expansion.

| Situation | Approved behaviour |
| --- | --- |
| Living mage below configured HP threshold | Automatically activate Flame Barrier if available. |
| Barrier active | Absorb damage until capacity is exhausted or duration expires. |
| Cooldown active | No new activation. |
| Cooldown expired while HP remains below threshold | Automatically activate again when available; crossing the threshold again is not required. |
| Fatal attack before activation | No retroactive rescue or resurrection. |

The condition is strictly below the configured threshold, as in V08.27. An already active barrier may protect against otherwise fatal damage according to its remaining capacity; the death rule concerns damage that is fatal before activation. Exact same-step ordering, cooldown start, concurrent-hit resolution, threshold calculation, absorption eligibility, visual feedback and numerical limits remain open. No example percentage, duration, secondary Burn effect or new rune is selected. Preserve V08.25–27, earned recovery rules and the temporary/permanent progression boundary.

Candidate acceptance: craft and bind Flame Barrier before the Hunt, observe activation below threshold and no activation at or above threshold or while unavailable; exercise absorption depletion and duration expiry; test cooldown expiry while health remains low, recovery above threshold, fatal damage before activation, interruption/resume without reset or duplicate effect, and accurate cooldown feedback. Confirm no manual override. Numerical balance is determined with playable builds and playtests.

Current next action: owner reviews the P02.4 consolidation above. No P03 or production implementation until the appropriate explicit approvals.

## V08.53 — Optional challenge nodes and sanctuaries

V08.53 — Optional challenge nodes and sanctuaries (accepted direction, future content): Some Hunt nodes may have high Elite spawn probability and optional mini-quests. Saving a church and unlocking a safe loot deposit location is an owner example, not mandatory content. Sanctuaries provide safety and loot banking but do not grant Hunt Cards, default healing or a one-way progression transition. Gates retain immediate banking and card selection. Death/abandonment loses only currently unbanked loot, including loot collected after the most recent eligible sanctuary deposit; earned XP/mastery and permanent rewards remain. Preserve local exploration and irreversible gate transitions. Exact objectives, probability, safety, deposit/revisit rules and first inclusion remain open. No change to Fire Tier I first-playable scope. [Owner decision #265](https://github.com/pjotrcasteel/Aetherion/issues/265); prior proposal #263.
