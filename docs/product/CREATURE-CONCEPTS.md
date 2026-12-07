# Preserved WyrmForge creature concepts

Status: owner-approved concept continuity, 2026-12-06. The owner explicitly wants existing mob concepts (e.g. The Hollowed and Ashling) retained, not newly invented substitutes. Historical names and broad roles below are recovered from pinned V1 documentation and catalog, not new enemy implementations or approval of every old mechanic. The historical runtime name is Hollow; the owner calls it The Hollowed. Keep that naming distinction until the final display name is agreed.

Sources: [creatures and encounter ecology](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/docs/canon/creatures-and-encounters.md), [enemy identities](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/src/Wyrmforge.Domain/Combat/Enemies/EnemyKind.cs), [enemy catalog](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/src/Wyrmforge.Domain/Combat/Enemies/EnemyCatalog.cs), [Ashling design brief](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/art/source/enemies/ashling/design-brief.md), [Hollow design brief](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/art/source/enemies/hollow/rigged-poc/design-brief.md). Historical code and assets remain unchanged.

## Fire roster (approved first-playable scope)

| Concept | Historical role |
| --- | --- |
| The Hollowed (historical Hollow) | Direct shambling pressure |
| Ashling | Fast, fragile swarm creature |
| Mire Hound | Flanking and pouncing ambusher |
| Penitent | Heavy shield-bearing guardian |
| Ash Slinger | Ranged ember artillery |
| Ash Priest | Support, healing and Ashling revival |
| Drowned Wraith | Submerged ambusher in suitable habitats |
| The Reliquary | Hidden unique Rare encounter |
| Bell Warden | Named pre-lair miniboss |
| Ashfang | Fire Wyrm |

The Reliquary, Bell Warden and Ashfang are the existing named Fire encounter concepts, not newly proposed monsters. The owner approved all seven ordinary Fire creatures, their simple Elite variants, and these three named special encounters for the first playable on 2026-12-06. The full roster is supported, not necessarily spawned in every Hunt. Mechanics and balance must be reconciled with V08 rather than automatically carrying over historical arena rules. The Rare is not guaranteed in every Hunt. The approved single safe gate precedes the miniboss and Wyrm. On 2026-12-06 the owner explicitly approved Bell Warden as mandatory: defeat it in the current Hunt before accessing Ashfang; alternate routes and destruction must not bypass this milestone. The Reliquary remains optional. Boss mechanics and exact access presentation remain open.

## Enemy terrain interaction (V08.30 approved)

V08.29–30 approved: hybrid boss phase transitions can depend on health, combat events and environmental conditions; Tier I stays relatively predictable, later tiers more dynamic. Ashfang has an aerial sequence: takeoff, fire breath across terrain, then a powerful landing attack aimed at the player with readable counterplay. Enemy attacks can cause real terrain damage, including normal, Elite, Rare (explicitly The Reliquary), miniboss (Bell Warden) and Wyrm encounters; especially powerful bosses reshape the battlefield. Effects depend on attack and terrain; preserve safe gates, reachable mandatory progression, fair readable counterplay and mobile performance. The Reliquary remains optional. Exact attack patterns, thresholds, terrain effects and balance remain open. No phase advancement. The creature-specific attacks remain open; this does not adopt historical runtime behavior. See [product vision](PRODUCT-VISION.md).

## Shared environmental combat consequences (V08.31 approved)

V08.31 approved: environmental combat synergy uses one coherent physical world for players and enemies. Enemies can be affected by physical consequences of their own and other enemies' attacks, subject to resistances and physical properties; players can exploit these interactions. Preserve readable counterplay, safe gates, mandatory progression reachability and Wyrm-exclusive material provenance. Specific hazards, destruction effects, direct friendly-fire rules, kill/XP/loot attribution and performance limits remain open. No scope or phase expansion. No creature-specific immunity or attack is selected here. See [product vision](PRODUCT-VISION.md).

## Creature intelligence and natural behavior (V08.32 approved)

V08.32 approved (option C): creatures respond to the player, changing terrain, other creatures and environmental hazards according to their species, intelligence and instincts. The owner explicitly requires animals to behave like animals and zombie-like creatures to wander. Natural behavior should be observable outside combat; not all creatures act tactically or intelligently. Species-specific behaviors, awareness limits, ecological interactions and simulation breadth remain open. No full ecosystem or offscreen simulation requirement, scope or phase expansion. See [product vision](PRODUCT-VISION.md) for the approved direction and candidate acceptance. Historical creature roles remain references; exact new behavior is not selected by this note.

## Creature relationships and living ecology (V08.33 approved)

V08.33 approved: creatures have meaningful relationships independent of the player; sharing hostility toward the player does not make all enemies allies. Friendly, neutral, hostile, predator/prey, territorial and fear are candidate relationship or behavior categories. First playable uses a limited meaningful subset among existing Fire creatures; richer ecology is a long-term direction. Exact pairings, behavioral rules, attribution, population effects and simulation breadth remain open. No full ecosystem or continuous offscreen simulation requirement, new creature roster, architecture or phase expansion. See [product vision](PRODUCT-VISION.md) for the approved direction and candidate acceptance. No specific creature pairing is selected here.

## Creature perception (V08.34 approved)

V08.34 approved: creature perception is species-specific; enemies do not automatically know the player's exact location. First playable includes Sight and Hearing, with Scent and Arcane Awareness deferred. Sight considers distance, occlusion and visibility; audible activity including spells, combat and terrain destruction may alert creatures according to their nature. Exact ranges, stimuli, response, propagation, memory and simulation limits remain open. No new roster, architecture or phase expansion. See [product vision](PRODUCT-VISION.md) for the approved direction and candidate acceptance. Exact creature-specific senses remain open.

## Creature awareness and memory (V08.35 approved)

V08.35 approved: creature-specific awareness and memory support investigation, pursuit, search based on last perceived information, possible warnings to other creatures, and natural disengagement or return to ordinary behavior. No omniscient tracking or artificial aggro boundary with immediate full HP restoration. Species-specific memory, pursuit limits, responses to route changes and territory matter. Awareness states are conceptual; exact transitions, durations, warning behavior, legitimate healing and encounter recovery remain open. No architecture or phase expansion. See [product vision](PRODUCT-VISION.md) for the approved direction and candidate acceptance. No specific AI architecture or fixed state machine is selected.

## Simple emergent rewards (V08.36 approved direction)

V08.36 approved with owner simplicity constraint: ordinary creature materials may remain lootable regardless of death cause; XP rewards meaningful direct or indirect player participation, not unrelated creature deaths. Prefer a simple yes/no eligibility rule for first playable, not proportional damage or contribution scoring. Exact participation qualification, drops and balance remain open. Preserve Wyrm-exclusive material provenance and legitimate victory settlement, existing banking and progression. No new complex reward system, architecture or phase expansion. See [product vision](PRODUCT-VISION.md). No creature-specific drop table is selected.

## The Reliquary (V08.43 approved)

V08.43 approved: The Reliquary is a rare, non-guaranteed, optional ritual-based encounter associated with abandoned ruins and discoverable through environmental magical clues. Protective Ritual Wards, Corruption hazards, Deepening ritual escalation, actual terrain damage and valuable distinctive material rewards define its identity. Preserve readable counterplay, optionality, safe gates, mandatory Bell Warden before Ashfang, existing banking and Wyrm-exclusive material provenance. Exact spawn probability, habitat placement, attacks, ward protection, phase thresholds, withdrawal and rewards remain open. No old runtime code, numerical balance, arena rules or phase advancement adopted. See [product vision](PRODUCT-VISION.md) for the approved mechanics and candidate acceptance. The V1 canon remains a historical reference only.

## Future Rare encounter variety (V08.43 clarification)

V08.43 clarification: the owner explicitly intends multiple distinct Rare encounters in the eventual game; The Reliquary is only one of them and the first selected Rare for Fire Tier I first playable, not a limit on the future roster. Additional Rare identities, habitats, mechanics, school distribution, spawn rules and rewards remain open. No new first-playable encounters or phase expansion approved. V08.44 was subsequently approved on 2026-12-07; see the Bell Warden decision. Rare concepts should not be constrained to The Reliquary's ritual mechanics. Multiple Rares within a school are a possible future direction, not a fixed count. See [product vision](PRODUCT-VISION.md).

## The Bell Warden (V08.44 approved)

V08.44 approved: The Bell Warden is the mandatory monumental pre-lair guardian in Fire Tier I, with an explicitly creepy, ominous atmosphere. Distant bell tolls and increasingly perceptible vibrations foreshadow its presence; Bell Smash, physical shockwaves, magical Toll, Rally supporting creatures, cracked-bell attack escalation and actual terrain destruction define combat. Its defeat silences the bell and unlocks access to Ashfang. Preserve readable counterplay, safe gate, mandatory progression reachability and Wyrm-exclusive material provenance. Exact attack patterns, phase thresholds, sound/vibration presentation, terrain effects, supporting creatures and rewards remain open. No old runtime code, numerical balance, arena rules or phase advancement adopted. See [product vision](PRODUCT-VISION.md) for approved mechanics and candidate acceptance. V1 canon remains historical reference only.

## Ashfang (V08.45 approved)

V08.45 approved: Ashfang is the Fire Tier I climax, with Ground Combat (claws, tail, fire breath and heavy strikes), Aerial Combat (takeoff, landscape fire breath and telegraphed landing attack aimed at the player), and Volcanic Fury (increased aggression, destruction and volcanic hazards). Battlefield changes result from real attacks and physical interactions, not solely scripted presentation. Survivability must allow signature mechanics to be experienced without making combat a tedious DPS check. Exact attacks, transitions, timings, balance and hazard mechanics remain open. V08.46 owner requirement: retain destructible voxel terrain and its pixel-art identity; one voxel edge corresponds to one source artwork pixel at the intended common world scale (1:1), not one physical display pixel. The owner observed in V2 that damaged voxel terrain sometimes made climbing difficult; this is a playtest observation, not a diagnosed root cause. Account for traversal of damaged terrain without increasing voxel size or discarding voxel destruction. Keep meaningful obstacles, physical consistency, fair counterplay and mandatory progression reachability. Exact movement, climb/step thresholds, collision, support, navigation updates, recovery, world units and technical solution remain open for P04/P05. Fire Tier I scope unchanged; no phase advancement. See [product vision](PRODUCT-VISION.md) for the approved encounter and candidate acceptance.

## Other recovered concepts (not first-slice expansion)

| Region | Ordinary creatures | Special encounters |
| --- | --- | --- |
| Frost | Frostling Packling, Shardcaster, Whitefang Stalker, Cairn Sentinel, Hoarfrost Cantor, Mirror Wisp | Reliquary of Glass (Rare), Bell of Winter (pre-lair set piece), Rimeclaw (Wyrm) |

The historical ecology also names Stormcoil and Voidweaver as Wyrms. This is a bounded recovery from the pinned canon and typed catalog, not an exhaustive audit of every past concept, draft or asset. Preserve other established concepts when recovered; do not invent missing roster entries. Ritual wards and false images (Reliquary Ward, Mirror Double, Crystal Ward, Glass False Form) are not ordinary creatures.

## Elite and asset rules

- Every normal mob is eligible to have an Elite variant. Use the same base model initially; subtle increased size or glow are allowed examples of visual distinction. No separate Elite art set required at first. The exact visual treatment, stats, modifiers, spawn probabilities and rewards remain open.
- Preserve creature concepts and recognizable identities. The owner judges historical animations inadequate and wants all of them redone over time. Existing assets may be considered temporary references/placeholders, not final approved art. Asset reuse, compatibility, provenance and licenses still require review. No old runtime code, numeric IDs, sprite pipeline or balance values adopted.
- Candidate future art acceptance: readable silhouettes on a portrait screen, grounded movement, attack anticipation and impact aligned with simulation timing, coherent hit reactions and death; Elite status recognizable without relying solely on color. Final animation production and asset selection follow later approved phases.

Return to [product vision](PRODUCT-VISION.md). The complete Fire roster is approved product scope; no architecture or implementation approved by this note; follow the explicitly approved encounter directions above and in the product vision.
