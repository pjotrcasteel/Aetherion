# Main Spell, Research and Arcane Web progression

Status: owner-approved concept continuity, 2026-12-06. Owner confirms upgrading the Main Spell through tier/level 5, gaining mutator capacity, researching mutators and integration with the existing skill-tree concept. The owner explicitly confirmed the latest V1 socket ladder: 0/1/2/3/5 available mutator sockets at signature levels 1–5. No runtime, old numerical balance or full endgame implementation adopted.

## Historical sources

- [V1 canonical magic and combat](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/docs/canon/magic-and-combat.md), especially the 5 November override to signature capacity, sections 3.2 and 3.5, and six-school Arcane Web.
- [V1 grand Arcane Web tiers](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/docs/playtesting/2026-10-22-grand-arcane-web-tiers.md) and [mutation amplifier sockets](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/docs/playtesting/2026-10-22-mutation-amplifier-sockets.md), historical design and implementation evidence, not proof of Aetherion behavior.
- [V1 Arcane Nexus](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/docs/design/arcane-nexus-v1.md) and [Spellcraft](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/docs/design/spellcraft-v1.md), supporting historical research journey and UI notes.

## Preserved product concept

| Responsibility | Purpose | Does not grant |
| --- | --- | --- |
| Main Spell | One persistent signature/core per prepared archetype, upgrade through level 5 using secured materials; equip researched compatible mutators within unlocked capacity | Free mutation knowledge or extra independently castable spells |
| Research | Discover and unlock specific mutators and their properties using found materials, knowledge and appropriate prerequisites | Automatic core levels, extra sockets or skill-tree points |
| Arcane Web | Specialize through learned skill-tree nodes, including mutation-specific amplification of equipped mutators | Free research or extra Main Spell sockets |

Mutators compose into one evolving spell, affecting attributes, behavior and appearance. Player intentionally equips compatible researched choices. Learning, capacity and equipment are distinct; empty sockets are legal. Preserve the prior accepted material rarity rules, Wyrm-only origin of exclusive materials, and pre-Hunt permanent configuration. Hunt Cards support the prepared magic and remain temporary; they cannot increase permanent core level, research mutators or unlock permanent slots. The separately craftable automatic defensive spell remains approved; do not assume it has the same five-slot ladder.

## Socket ladder (approved)

The earlier 20 October 2026 rule was one socket per level. The 5 November owner override in canonical V1 replaced it with the following:

| Signature level | Approved Aetherion capacity (latest V1) | Superseded V1 capacity |
| --- | ---: | ---: |
| 1 | 0 | 1 |
| 2 | 1 | 2 |
| 3 | 2 | 3 |
| 4 | 3 | 4 |
| 5 | 5 | 5 |

Latest V1 starts with a usable unmodified Fireball, opens the first socket after the first paid upgrade, and opens two final sockets at level 5. The owner confirmed this latest V1 ladder for Aetherion on 2026-12-06. The earlier 1/2/3/4/5 rule is superseded. Level 1 has no available slots; level 2 opens the first, levels 3 and 4 open one each, and level 5 opens the final two. Five permanent levels and a maximum of five simultaneously equipped researched compatible mutators are binding product rules. Capacity does not grant knowledge or automatically equip a mutator. The capstone's power balance still requires playtesting. Distinguish signature level, research tier, Wyrm/Hunt tier, mastery and temporary Hunt power. No automatic equivalence between a level-5 spell and a Tier-V Wyrm or mandatory exponential per-level stat formula.

## Historical research and Web details to retain as design references

- Arcane Nexus is one coherent destination for Main Spell, Research and Arcane Web; the historical centerpiece is the same evolving Fireball surrounded by five physical sockets. The old portrait UI and actual effect preview are useful references, not an accepted UI implementation.
- Historical research uses secured specimens/materials, observations, experiments and knowledge; failures provide useful information or bounded progress. Viewing a sample should not silently consume it. Spending rare specimens requires explicit consent; known research is permanent. Re-equipping an unlocked compatible mutator does not require researching it again. Keep one coherent inventory, no duplicate wallets.
- Historical Web is a six-sector interconnected specialization network, with general bonuses and conditional mutation enhancements. Learned conditional bonuses are dormant when their required spell/mutator is not equipped. An amplifier socket references an already equipped compatible mutation and strengthens that effect specifically; it neither grants the mutation nor adds a Main Spell slot. Example historical names: Crown of Ash for Detonation area; Heart of the Furnace for Scorched Earth duration. Their old multipliers, point caps, node costs, refund/school-switch rules and topology are not adopted here.
- Historical V1 example composition: Meteor Heart, Detonation and Scorched Earth, if researched, equipped and compatible, produce a single evolved Fireball with a molten core, burst and persistent burning ground. Historical recipe trial first level upgrade spent one secured Ashfang Essence; later recipes used more Essences plus salvage. Exact old prices, names, effects and rarity ceilings require review, not automatic inheritance. Aetherion's five material rarities and gate-banking rules supersede incompatible historical rules.
- Typed compatible combinations and explicit bounded effects are useful candidate safeguards. Do not silently ignore equipped mutations, allow unearned effects, recursively amplify triggers or misrepresent actual hit areas in cosmetic appearance. Technical contracts and implementation belong to later phases.

## Broader permanent progression (V08.14)

The owner approved meaningful non-damage permanent upgrades, explicitly percentage XP gain and earned gate health recovery. Gates do not heal without an applicable recovery card or permanent upgrade. See [product vision](PRODUCT-VISION.md). Character progression can offer valuable alternatives to damage optimization; exact XP earning/retention, numerical effects and first-playable breadth remain open; V08.15–16 refine the Arcane Web direction below. Do not conflate general character progression with signature spell levels, research or temporary Hunt Cards.

## Character and school mastery (V08.15–16)

V08.15–16: owner approved school-associated permanent character upgrades with partial Hunt Card overlap and synergy, one shared Arcane Point pool, investment/unlocking through playing the relevant school, general learned bonuses active across archetypes, and spell/mutator-specific bonuses conditional on use. Specialization and diversification should both be viable. Character XP, per-school mastery and death retention are approved in V08.17; exact earning values, school access thresholds, effects, stacking and balance remain open. Fire Tier I first-playable scope unchanged; cross-school gameplay is a future proof, not required in the first playable. See [product vision](PRODUCT-VISION.md) for authoritative detail. Do not equate permanent character level with Main Spell level or grant researched mutators through general character upgrades.

## Experience and investment gates (V08.17)

V08.17 approved: global Character XP/levels award shared Arcane Points; independent School Mastery tracks progress per school and gates deeper Web access. Both forms of earned XP/mastery survive death independently of material banking. Certain deeper nodes also require actual prior Arcane Point investment in the relevant school, not merely playing it. Enemy defeats (normal, Elite, Rare, miniboss, Wyrm) are XP sources; precise awards, other sources, curves, mastery/investment thresholds, detailed respec mechanics (V08.18) and first-playable breadth remain open. Main Spell levels and research remain separate. Fire Tier I scope unchanged. See [product vision](PRODUCT-VISION.md) for authoritative detail.

## Earned Arcane Web respec (V08.18)

V08.18 approved (option C): earned Arcane Web respec outside Hunts costs gathered materials; Character Level and School Mastery persist, and deeper upgrades relock when school investment prerequisites are no longer met. Redistribute earned Arcane Points without duplicating them. Costs should be meaningful without discouraging experimentation. Exact materials, pricing, refund granularity and dependency handling, and inclusion in first playable remain open. No scope or phase expansion. See [product vision](PRODUCT-VISION.md) for authoritative detail.

## Character Level cap and Ascension (V08.19)

V08.19 approved (option C): finite regular Character Level and Arcane Point budget; the entire Arcane Web cannot be active simultaneously. Separate post-cap Ascension supports long-term meaningful permanent progression without erasing build choices. Owner emphasizes keeping players engaged for as long as possible. Ascension is deferred beyond first playable; numerical level cap, budget, progression curve, Ascension mechanics and rewards remain open. No scope or phase expansion. See [product vision](PRODUCT-VISION.md) for authoritative detail.

## Early game progression (V08.20)

V08.20 approved: rapid early Character Level and School Mastery progression, increasing XP requirements and slower later advancement, deeper specialization and cross-school opportunities in mid/late game. The first Arcane Point is attainable during the first Hunt without defeating Ashfang; failed Hunts retain earned XP/mastery. Exact XP formulas, rewards, pacing and thresholds remain open. Preserve finite regular point budget and deferred Ascension, higher Wyrm tiers and Endless Mode; no phase advancement. See [product vision](PRODUCT-VISION.md) for authoritative detail.

## Arcane Web node design (V08.21)

V08.21 approved: Arcane Web has Minor (small stackable upgrades), Major (substantial upgrades), Keystone (playstyle effects), Mutator (amplifiers for researched/equipped mutators) and Legendary nodes. School Legendary rewards deep single-school investment; Hybrid Legendary rewards investment in multiple schools and unique synergies. Legendary unlock requires several active surrounding prerequisites (five is an example, not a universal fixed count); loss of prerequisites on respec disables the effect. Exact topology, costs, mastery thresholds, optional Wyrm-tier gates and effects remain open. No first-playable scope expansion. See [product vision](PRODUCT-VISION.md) for authoritative detail.

## Hybrid Arcane Web discovery (V08.22)

V08.22 approved (option C): hybrid Arcane Web discovery. The overall Web structure and six schools are visible; deeper nodes and effects are progressively revealed through School Mastery and actual investment. Some Legendary nodes remain hidden until discovery conditions are met, including cross-school discoveries. Visible nodes provide enough information for informed choices. Discovery is distinct from activation eligibility; exact reveal thresholds, visual treatment and first-playable breadth remain open. No scope or phase expansion. See [product vision](PRODUCT-VISION.md) for authoritative detail.

## Permanent Arcane Web discovery (V08.23)

V08.23 approved: permanent Arcane Web discovery survives death, archetype changes and full respec. Distinguish undiscovered, discovered and activated nodes; knowledge does not confer power or bypass prerequisites. Complete discovery is a long-term attainable objective, while the finite Arcane Point budget prevents simultaneous activation of the entire Web. Discovery progress counts and detailed presentation remain illustrative/open. No first-playable scope expansion. See [product vision](PRODUCT-VISION.md) for authoritative detail.

## First playable Arcane Web and long-term vision (V08.24)

V08.24 approved: first-playable Fire Arcane Web targets approximately 15–25 functional nodes, including Minor, Major, at least one Keystone and at least one Mutator node; Character XP/Level, Fire School Mastery, shared Arcane Points, progressive and permanent discovery, and earned respec. Legendary activation, cross-school gameplay and Ascension are deferred. Owner identifies Path of Exile 1/2 as long-term inspiration for Web scale, depth, routes and build diversity, not a requirement to copy its mechanics or final node count. Exact topology, effects, costs and balance remain open. No phase advancement. See [product vision](PRODUCT-VISION.md) for authoritative detail.

## Defensive Spellcraft customization (V08.25)

V08.25 approved: defensive Spellcraft supports Effect, Trigger and Appearance customization. One configurable material-driven Fire defensive spell is included in first playable; configuration occurs before Hunts, activation is automatic when the configured condition and availability permit, with no manual override. Arcane Web upgrades and temporary Hunt Cards may amplify the spell. Exact effects, trigger options and semantics, recipes, cooldowns, visual options and balance remain open; Flame Barrier is selected in V08.27; its example values remain illustrative. No scope or phase expansion. See [product vision](PRODUCT-VISION.md) for authoritative detail.

## Magical defensive trigger composition (V08.26)

V08.26 approved (option C with owner constraint): defensive activation conditions can eventually be combined, with advanced combinations earned through progression; first playable supports one configurable condition. Configuration must feel like a mage practicing magic, never a developer configuring a rule engine. Pre-Hunt setup and automatic activation without manual override remain binding. Runic Spell Binding, ritual circles, rune names and example combinations are proposed UX concepts, not final approved assets or terminology. First-playable effect and condition are selected in V08.27; parameter ranges, rearming, evaluation semantics and UX remain open. No scope or phase expansion. See [product vision](PRODUCT-VISION.md) for authoritative detail.

## Flame Barrier and Blood Rune (V08.27)

V08.27 approved: Flame Barrier is the first-playable configurable Fire defensive spell, and Blood Rune is its first configurable health-threshold activation rune. Bind the spell to the mage's life force through magical pre-Hunt interaction; activate automatically below the configured health threshold when available, without manual override. One condition in first playable; advanced rune combinations deferred. Exact absorption, duration, cooldown, threshold ranges, damage/trigger ordering, rearming, recipes, appearance and secondary effects remain open. No scope or phase expansion. See [product vision](PRODUCT-VISION.md) for authoritative detail.

## Environmental resistance nodes (V08.48 clarification)

V08.48 clarification: owner wants Arcane Web nodes to modify environmental and physical consequences, explicitly suggesting reduced fall damage for Lightning (Storm is the historical working school name; final naming remains open). Such general learned bonuses can benefit a mage using another school under the established cross-school investment and activation rules. Baseline movement, climbing and safe descent must remain available without node investment. Exact node types, effects, values, school distribution, prerequisites and temporary Hunt Card overlap remain open. Fire Tier I first-playable scope unchanged; Lightning and cross-school gameplay remain deferred. This extends the existing general learned bonus model; baseline traversal is not a progression unlock. See [product vision](PRODUCT-VISION.md) for the distinction between uncontrolled falls and safe descent. No node count or values approved.

## Environmental progression synergy (V08.49 approved)

V08.49 approved: selected environmental Arcane Web upgrades may overlap with temporary Hunt Cards and reinforce each other, making environmental survivability a meaningful alternative to pure damage investment. Preserve the existing cross-school investment and activation rules, temporary card lifecycle, accessible baseline traversal, uncontrolled-fall rules and finite permanent point budget. Avoid a separate resistance stat for every conceivable hazard. Lightning fall damage reduction is an illustrative future example; exact effects, values, stacking formulas, caps, costs and first-playable selections remain open. Fire Tier I unchanged; no implementation or phase advancement. See [product vision](PRODUCT-VISION.md). No new progression subsystem or required first-playable node/card.

## Reward and preparation balance (V08.51 approved)

V08.51 approved: meaningful earned permanent progression should result from most seriously played Hunts, including failures; early upgrades are relatively attainable, a fresh-build Ashfang victory is possible but challenging, higher tiers typically require increasing preparation, and player skill can accelerate progress. No forced losses, compulsory grind or artificial time gates. Preserve earned XP/mastery, gate and victory material banking, loss of unbanked loot on failure, exclusive Wyrm reward provenance, temporary card lifecycle and the Fire Tier I scope. Exact XP curves, drop rates, recipes, upgrade prices and difficulty balance require playable builds and playtests; no guaranteed reward for every attempt or new progression system. No implementation or phase advancement. See [product vision](PRODUCT-VISION.md). Progression costs and numerical balance must be validated with playable builds and playtests.

## Defensive magic behaviour (V08.52 approved)

V08.52 approved: Flame Barrier activates automatically below the configured Blood Rune HP threshold when available and the mage is alive; an active barrier absorbs damage up to its capacity or duration. No new activation during cooldown; when cooldown expires, automatically reactivate if the condition remains true and the spell is available. Fatal damage before activation cannot be retroactively prevented. Preserve pre-Hunt magical configuration, no manual cast or override, material-driven crafting, Arcane Web/Hunt Card amplification and simple controls. Exact capacity, duration, cooldown, threshold ranges, damage ordering within a simulation step, cooldown start and other numeric/technical details remain open for later design and playtests. No scope or phase expansion. See [product vision](PRODUCT-VISION.md) for the approved behaviour and candidate acceptance. No extra defensive spell, rune or slot selected.

## Approved first-playable scope and candidate proof

V08.50 confirms the complete replayable Fire Tier I Hunt and earned improvement in a subsequent Hunt. See [consolidated first playable scope](PRODUCT-VISION.md#v0850--the-first-playable-hunt-approved-consolidated-scope). Preserve V08.24 and V08.27; detailed costs, balance, defensive numerical/technical details and acceptance remain open; V08.52 resolves the core behaviour.

Fire signature, secured material reward, one meaningful core upgrade and slot unlock, research and equip a compatible mutator, demonstrate its actual attributes/behavior/appearance in a subsequent Hunt, and show a small meaningful Web specialization or conditional mutation amplifier. Include the already approved defensive spell. The owner approved Fire Tier I with the first Main Spell upgrade (level 1 to 2), mutator research and an initial Arcane Web portion on 2026-12-06. Equipping and observing the earned spell change on a subsequent Hunt completes the intended progression loop. The exact demonstration and acceptance tests below remain candidates; this is not an approval to implement all five levels, ten historical mutation targets, a full six-school Web, or higher Wyrm tiers in the first playable. Test that capacity alone does not grant knowledge, locked/unresearched/incompatible choices cannot be equipped, removing a mutation also removes conditional enhancement, research persists across ordinary Hunt endings and temporary cards cannot bypass permanent progression. Exact progression costs, point earning, research steps, detailed first-playable research/Web breadth, school eligibility thresholds, upgrade curve, and acceptance remain open.

Return to [product vision](PRODUCT-VISION.md) and [Wyrm progression](WYRM-PROGRESSION.md).
