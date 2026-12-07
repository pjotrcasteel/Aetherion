# Exponential Wyrm progression

Status: owner-approved exponential progression direction, 2026-12-06. This document elaborates V07/V08.7. Exact mathematical calibration, encounter mechanics and economy numbers remain proposals pending balancing and approval. Product design only; no runtime architecture, implementation or phase advancement authorized.

## 1. Binding product rules

- Every archetype has five Wyrm tiers. Tier I is already formidable; Tier V is the pinnacle of that archetype's power.
- Progression is exponential, not linear. Successive tiers must represent increasingly large power differences, rather than equal additive increments. Do not equate this with exponential growth of every individual stat.
- Higher tiers must be qualitatively different encounters as well as stronger ones: increasingly demanding mechanics, stronger archetype expression, meaningful world interaction and mastery requirements. Do not substitute inflated health pools for engaging combat.
- Wyrm-exclusive materials originate only from Wyrms. Reward progression must make higher-tier victories disproportionately valuable through a combination of material value and new spellcraft opportunities. This does not mandate exponential item counts, drop probabilities or special-property strength.
- Preserve permanent crafted magic, supporting temporary Hunt Cards, preconfigured automatic defensive spell activation, readable cooldowns and coherent physical gameplay. Do not make mandatory content depend on an extremely unlikely reward or force one particular build without a separately approved design.
- Keep the 15–25 minute first-Hunt target and single safe gate before Bell Warden and Ashfang. Higher-tier extended expeditions with safe points and eventual Endless Mode remain deferred. No first-slice expansion.

## 2. Quantitative reference curve (provisional)

Let t be the integer Wyrm tier, 1 through 5. Let P(t) = g^(t-1), with g > 1, normalized to Tier I = 1. Use g = 2 as the initial illustrative design reference, not a shipping balance constant.

| Tier | Relative power index | Increment over preceding tier | Intended experience |
| --- | ---: | ---: | --- |
| I | 1 | — | Strong introductory Wyrm; learn readable mechanics and counterplay |
| II | 2 | 1 | Substantial increase in pressure; additional demands |
| III | 4 | 2 | Significant leap; combined mechanics and build mastery |
| IV | 8 | 4 | Endgame challenge; powerful environmental and combat pressure |
| V | 16 | 8 | Pinnacle of the archetype; exceptional mastery and spectacle |

The index is a reference for overall encounter power and challenge design, not a measured unit of difficulty. Neither doubling every stat nor multiplying independent scaling factors is required. Calibrate per-archetype strength, HP, impact, timing, recovery, pressure and available counterplay jointly. Increasing index does not establish a mathematically measured difficulty ratio. Exact growth factor and any mapping from index to gameplay parameters remain open. No hardcoded linear interpolation, automatic conversion to tier rarity, or exponential world size, simulation load or fight duration implied.

## 3. Encounter evolution (candidate design rubric)

| Tier | Mechanics and pressure | Archetype influence | Mastery objective |
| --- | --- | --- | --- |
| I | Clear telegraphs, limited combinations, punish windows | Strong local signature environment | Movement, offensive casting, defensive preparation |
| II | Additional attack patterns and spatial pressure | More pronounced regional hazards | Adapt positioning and cooldown use |
| III | Combined patterns and meaningful interactions | More extensive archetype-driven world changes | Build synergy and anticipation |
| IV | Demanding combinations and tighter but fair recovery windows | Extreme regional transformation | Sustained control and advanced crafted magic |
| V | Distinct pinnacle encounter with layered, readable challenges | Maximum thematic expression within bounded simulation | Mastery of the archetype, movement, build and adaptation |

These are capability targets, not a commitment to a specific attack, add wave, phase count, flight mechanic, terrain hazard or numerical threshold. Existing creature concepts remain authoritative product identities. Every mandatory attack must have intelligible counterplay; higher tiers must not rely on arbitrary unavoidable damage, hidden stat inflation, misleading telegraphs or screen clutter. Mobile readability, physical correctness and measured performance remain non-negotiable. Safe gates remain safe, and destructive effects must not accidentally make mandatory progression impossible.

## 4. Reward evolution (candidate design rubric)

| Tier | Wyrm-exclusive reward purpose |
| --- | --- |
| I | First legitimate Wyrm materials; meaningful early permanent crafting possibilities |
| II | Distinct advanced ingredients and more valuable customization options |
| III | Significant spellcraft capabilities and stronger combinations |
| IV | Rare build-defining opportunities |
| V | Pinnacle materials and high-end mastery rewards |

Use distinct meaningful reward opportunities rather than simply multiplying ordinary material quantities. If a numerical reward-value budget is later introduced, use an exponential reference R(t) = R(1) * r^(t-1), r > 1, calibrated independently of the power index. No factor r or economic unit is selected. Reward value must be evaluated against expected acquisition effort, recipe costs, duplicates, tier-specific exclusivity, replay motivation and player power. No direct conversion of reward value into drop count or rarity. Common/Uncommon/Rare remain grind materials; only Epic/Legendary may have special inherent properties. Wyrm-exclusive source is separate from rarity and does not guarantee a special property. Exact material identities, guaranteed versus chance-based drops, first-clear rewards, source rules and settlement remain open. Do not leak exclusive materials into ordinary gathering or non-Wyrm drop tables.

## 5. Balancing and verification candidates

- Validate that configured power reference values increase with a constant ratio greater than one and increasingly large absolute differences. Use the provisional 1/2/4/8/16 series only in design examples until tuning is approved.
- Assess each tier with representative intended-progression builds and multiple player skill levels, not an overpowered test build. Record defeat/clear rates, active fight time, damage and avoidance, recovery opportunities, mechanic comprehension, defensive trigger effectiveness and spellcraft diversity. Establish acceptance thresholds in later phases.
- Compare adjacent tiers in reproducible scenarios. Verify that higher tiers introduce meaningful challenge differences, not just larger health bars or unavoidable damage. Distinguish observed playtest results from nominal indices.
- Check material provenance, eligibility, no duplicate payout, and legitimate settlement; evaluate expected crafting effort and reward value. Prevent reward inflation and mandatory rare-drop progression bottlenecks.
- Measure representative mobile performance, visual readability and world-interaction correctness. Bound runtime work independently of the exponential power curve. Tier V must not require sixteen times the active entities, particles, memory, or world size.
- Approved first playable remains Fire Tier I with the already agreed complete Hunt and spellcraft scope. Only validate actual available content; do not claim Tiers II–V implemented or tested based on this design.

## 6. Approved tier unlocks and replay (2026-12-06)

Each archetype progresses independently. A legitimate victory in the preceding tier unlocks the next tier of the same archetype, without advancing another. Completed tiers remain replayable for materials. Tier V victory unlocks the future Endless Mode for that archetype. Only Fire Tier I is in first-playable scope; higher tiers and Endless remain deferred. Victory reward security at successful defeat is approved in V08.11; technical settlement mechanics and replay/first-clear reward eligibility remain open. No old balance or persistent-mode coupling inherited.

## 7. Essence Absorption (approved presentation direction)

Every Wyrm victory has a mage Essence Absorption ritual with archetype/tier-specific randomized animation variants and increasing spectacle at higher tiers. Owner chose partial visual reward communication during absorption and complete confirmation in the result screen (option C). See [V08.10 product vision](PRODUCT-VISION.md). Cosmetic variation does not determine reward value, rarity or unlock eligibility. Exact animation repertoire remains open. Earned rewards are secured at successful defeat, independently of presentation; interrupted absorption allows later result viewing, without duplicate grants.

## 8. Readiness and earned victory (approved direction)

The owner expects that first attempts at Wyrms may fail, and progressively higher tiers typically require longer preparation to become strong enough, apart from player skill. Access unlock is not a readiness guarantee. Preserve meaningful repeat-Hunt material acquisition, permanent spellcraft and Arcane Web specialization. Do not prescribe mandatory losses, fixed attempt counts, compulsory time gates or minimum spell levels for tier access. No guarantee that the next tier can be cleared immediately with the previous build. Candidate balance checks should measure preparation effort across Hunts separately from individual Hunt duration, assess varied player skill and build diversity, and verify that players can make meaningful progress after defeat without circular boss-material prerequisites. Exact progression costs, reward eligibility and numerical targets remain open. Bell Warden is mandatory before Ashfang in Fire Tier I; see V08.13 in [product vision](PRODUCT-VISION.md).

## 9. Hybrid encounter philosophy (V08.28 approved)

V08.28 approved (option C): hybrid boss encounters combine character progression and build strength, crafted magic, player skill, positioning, timing, unique readable mechanics and meaningful dynamic/destructible-world interaction. Higher Wyrm tiers increase overall power exponentially and add qualitative mechanical complexity, not merely larger HP pools. Preserve fair counterplay, Fire Tier I first-playable scope, mandatory Bell Warden before Ashfang, and no forced losses or mandatory build. Specific attacks, phases, terrain changes, tier patterns and numerical balance remain open. No scope or phase expansion. The existing tier rubric in section 3 remains conceptual; no individual attack or terrain hazard is selected. See [product vision](PRODUCT-VISION.md).

## 10. Dynamic phases and enemy terrain destruction (V08.29–30 approved)

V08.29–30 approved: hybrid boss phase transitions can depend on health, combat events and environmental conditions; Tier I stays relatively predictable, later tiers more dynamic. Ashfang has an aerial sequence: takeoff, fire breath across terrain, then a powerful landing attack aimed at the player with readable counterplay. Enemy attacks can cause real terrain damage, including normal, Elite, Rare (explicitly The Reliquary), miniboss (Bell Warden) and Wyrm encounters; especially powerful bosses reshape the battlefield. Effects depend on attack and terrain; preserve safe gates, reachable mandatory progression, fair readable counterplay and mobile performance. The Reliquary remains optional. Exact attack patterns, thresholds, terrain effects and balance remain open. No phase advancement. See [product vision](PRODUCT-VISION.md) for the approved direction and candidate acceptance.

## 11. Environmental combat synergy (V08.31 approved)

V08.31 approved: environmental combat synergy uses one coherent physical world for players and enemies. Enemies can be affected by physical consequences of their own and other enemies' attacks, subject to resistances and physical properties; players can exploit these interactions. Preserve readable counterplay, safe gates, mandatory progression reachability and Wyrm-exclusive material provenance. Specific hazards, destruction effects, direct friendly-fire rules, kill/XP/loot attribution and performance limits remain open. No scope or phase expansion. See [product vision](PRODUCT-VISION.md).

## 12. Simple emergent rewards (V08.36 approved direction)

V08.36 approved with owner simplicity constraint: ordinary creature materials may remain lootable regardless of death cause; XP rewards meaningful direct or indirect player participation, not unrelated creature deaths. Prefer a simple yes/no eligibility rule for first playable, not proportional damage or contribution scoring. Exact participation qualification, drops and balance remain open. Preserve Wyrm-exclusive material provenance and legitimate victory settlement, existing banking and progression. No new complex reward system, architecture or phase expansion. Ordinary loot eligibility must not be confused with Wyrm victory eligibility. See [product vision](PRODUCT-VISION.md).

## 13. Environmental influence per Wyrm tier (V08.39 approved)

V08.39 approved: stronger Wyrm tiers exert stronger archetype-specific environmental influence, with meaningful differences in generated landscapes, visual identity, environmental hazards and material gathering opportunities, not merely stronger enemies. Preserve exponential overall Wyrm power (V08.7), hybrid procedural generation and gradual transitions (V08.37–38), safe gates, mandatory progression reachability and Wyrm-exclusive material provenance. Reusing the procedural generator with tier-specific influence profiles is the intended direction, not a selected architecture. Illustrative tier progression is not numeric balance. Fire Tier I first playable only; higher-tier profiles, hazards, distributions and implementation remain open. No scope or phase expansion. See [product vision](PRODUCT-VISION.md).

## 14. Ashfang and damaged terrain (V08.45–46 approved)

V08.45 approved: Ashfang is the Fire Tier I climax, with Ground Combat (claws, tail, fire breath and heavy strikes), Aerial Combat (takeoff, landscape fire breath and telegraphed landing attack aimed at the player), and Volcanic Fury (increased aggression, destruction and volcanic hazards). Battlefield changes result from real attacks and physical interactions, not solely scripted presentation. Survivability must allow signature mechanics to be experienced without making combat a tedious DPS check. Exact attacks, transitions, timings, balance and hazard mechanics remain open. V08.46 owner requirement: retain destructible voxel terrain and its pixel-art identity; one voxel edge corresponds to one source artwork pixel at the intended common world scale (1:1), not one physical display pixel. The owner observed in V2 that damaged voxel terrain sometimes made climbing difficult; this is a playtest observation, not a diagnosed root cause. Account for traversal of damaged terrain without increasing voxel size or discarding voxel destruction. Keep meaningful obstacles, physical consistency, fair counterplay and mandatory progression reachability. Exact movement, climb/step thresholds, collision, support, navigation updates, recovery, world units and technical solution remain open for P04/P05. Fire Tier I scope unchanged; no phase advancement. See [product vision](PRODUCT-VISION.md).

## 15. Consolidated first playable (V08.50 approved)

V08.50 approved: consolidated first-playable scope is a complete replayable Fire Tier I Hunt, from preparation through procedural woodland-to-volcanic exploration and combat, optional chance-based Reliquary, one safe gate, mandatory Bell Warden, Ashfang, Essence Absorption/results and permanent progression into another Hunt. Preserve all earlier approved roster, spellcraft, Arcane Web, lifecycle, destructible pixel-scale voxels, traversal, pacing and mobile-first requirements. Illustrative locations do not prescribe fixed map stages or arenas. No new major gameplay systems or scope expansion; detailed balance, defensive semantics and acceptance remain open. No implementation or phase advancement. See [product vision](PRODUCT-VISION.md). No playable higher tiers or changes to victory settlement and material provenance.

## 16. Reward and preparation balance (V08.51 approved)

V08.51 approved: meaningful earned permanent progression should result from most seriously played Hunts, including failures; early upgrades are relatively attainable, a fresh-build Ashfang victory is possible but challenging, higher tiers typically require increasing preparation, and player skill can accelerate progress. No forced losses, compulsory grind or artificial time gates. Preserve earned XP/mastery, gate and victory material banking, loss of unbanked loot on failure, exclusive Wyrm reward provenance, temporary card lifecycle and the Fire Tier I scope. Exact XP curves, drop rates, recipes, upgrade prices and difficulty balance require playable builds and playtests; no guaranteed reward for every attempt or new progression system. No implementation or phase advancement. See [product vision](PRODUCT-VISION.md). Preserve independent legitimate tier unlock and Wyrm-exclusive reward provenance.

## 17. Decisions still needed

Exact growth factors and mapping of power to stats; per-tier mechanics and environment profiles; material catalog, reward economy and drop guarantees; technical victory settlement/recovery and replay reward eligibility; technical lifecycle persistence/recovery (approved pause/resume, abandonment and gate banking in V08.12); deferred Endless and longer-expedition rules. Follow [product vision](PRODUCT-VISION.md) and approved phase boundaries. Do not inherit historical numerical balance or introduce a new implementation architecture here.
