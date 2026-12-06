# Owner intent

Confirmed through the project discussions, 2026-12-05:

- V1 was a test; its concept is appealing. V2 was a first serious attempt. Its JavaScript implementation was a major mismatch. Prefer learning and starting fresh over repairing V2.
- Aetherion is the new name and repository. WyrmForge no longer captures the full platform ambition.
- One central organ controls and coordinates all engines. Engines are loosely coupled, have no knowledge of one another's implementations, and communicate through that central organ.
- Proceed calmly. Discuss preparation phases together; implementation autonomy begins only within approved boundaries.
- Complete each PR properly. Address discovered issues promptly rather than accumulating unfinished work. Keep the repository clean.
- Cross-chat continuity is a first-class requirement: a new AI session must recover the project direction from durable repository records, not rely on remembered conversations.
- This is a separate personal project. Do not bring other projects' terminology, requirements or technology choices into it.
- Start by recording the project foundation, then undertake a full V1/V2 retrospective before implementation.

The owner authorized P00 documentation setup in the newly created repository. No permission to start production coding or approve all candidate technologies is implied. Record further owner decisions here when received; preserve the rationale and date.

- 2026-12-05: Owner explicitly authorized starting P01 after updating repository settings. Authorization covers retrospective work only; subsequent preparation phases remain gated.

- 2026-12-06: Owner requested continuation of P01 after P01.2. Complete remaining retrospective slices; P02 requires separate acceptance. Historical product decisions are not automatically new requirements.

- 2026-12-06: Owner explicitly requested starting P02 after receiving the completed P01 retrospective. This authorizes progression past the retrospective checkpoint into product-vision discussion, not automatic acceptance of historical product concepts or new proposed features. Record each subsequent approved product choice with its rationale.

- 2026-12-06: V01 approved — owner chose B, Platform + Reference Game, in response to A (game first), B (independent reusable platform demonstrated by one concrete game), C (platform first). Preserve this balance; the reference game proves real engine cooperation. No first-game genre, art, target device, feature list or detailed architecture was approved by this choice.

- 2026-12-06: V02 direction approved — build WyrmForge as Aetherion's first game. Magic creation and experimentation is a major central pillar. The owner wants satisfying, visible power growth (larger explosions, higher damage numbers), challenge, defeat and later success. V07 partial decision: during Hunts players receive meaningful cards to become stronger; card selection happens upon reaching the gate to the next area, not during combat. Cards must be substantial but not overpowered. Exact card mechanics/lifetime, progression balance and world/gate rules are not decided.

- 2026-12-06: V07 refined — magic is fully customizable outside the Hunt through materials the player finds (grind). Hunt cards must not overshadow or fundamentally transform that crafted magic. Cards can give varied support, e.g. aura, health regeneration, armor, more area damage. Owner wants 2–3 cards per gate and small changes that accumulate through stacking. This supersedes large individual card/spell-transformation proposals. Card offer vs acquired count, lifetime, exact balance/stacking and material retention remain open.

- 2026-12-06: V07 further refined — explicitly chose B: acquire 2–3 selected cards per gate from a larger offered pool. Common/Uncommon/Rare are grind materials; only Epic/Legendary may have special properties. Six magic archetypes, with Fire, Frost and Necromancy explicitly named in examples; collect type-specific materials/items and unlock advanced combinations (Fire+Frost, Fire+Necromancy). Example: Fireball killing an enemy may resurrect that enemy with 10% chance. Possible later alchemy converts materials to higher rarity of same type (example 1,000 Rare to 1 Epic). The examples are not fixed numerical rules; precise roster/names, hybrid unlocks, alchemy recipes, card expiry and loot retention remain open.

- 2026-12-06: V03/V07 refinement — gate is a safe point. On interaction the player receives n consecutive one-of-three card choices (3*n total offers; n=2–3, one acquired each round) and sees collected materials. The user mentioned "T interacten"; exact key binding is not confirmed. Common materials may be ordinary physical resources such as rocks/logs, discoverable through exploration. Destroying the world to collect materials must have a meaningful impact. Specific consequences, neutral vs magical resource categories, loot banking/retention, card expiry and world persistence are not decided.

- 2026-12-06: V03 hybrid world approved — option C, regular Hunts reset between runs and a persistent world mode retains changes; owner rationale: more room and freedom. V07 gate UX refinement: swap material and card sections, cards most important and presented first, material overview secondary. Sequential n=2–3 one-of-three picks unchanged. Mode timing, layout, reset/retention semantics, card expiry and detailed UI remain open.

- 2026-12-06: V07 loot security approved — owner answered “Ja” to permanently securing gathered materials at each gate; upon death lose temporary Hunt Cards and only materials collected since the last secured gate. Previously secured loot and crafted spells are preserved. Successful/voluntary exit details, exact banking timing and persistent-world adaptation remain open.

- 2026-12-06: V03 Hunt structure approved — B (branching) with the looks of C (open expedition). Before beginning a Hunt, select a region of the world tied to a magic archetype; corresponding materials are obtainable there. Exact biomes, region count, material exclusivity, geographic/route layout, transitions and access rules remain open. Prior hybrid-world persistence, safe gates and progression decisions remain binding.

- 2026-12-06: V06 approved direction — option A, mobile-first; preferably a shareable playable GitHub Pages test version for the owner and other testers. The page must always simulate the mobile experience, including on desktop with keyboard and mouse. C# engine foundation remains binding; exact browser/native host technology, mobile orientation/device profiles, touch controls, deployment cadence and physical-device performance validation remain open.

- 2026-12-06: V04/V06 orientation approved — owner chose A (portrait). Primary mobile game and its GitHub Pages mobile preview present portrait, with desktop keyboard/mouse support retained. Exact aspect ratios, safe areas, camera, HUD and landscape support remain open.

- 2026-12-06: V05 approved direction — owner chose C (hybrid combat): automatic casting baseline, manual aiming/activation and environmental targeting. Spell cooldown must be clearly visible and understandable. Exact HUD, slots, targeting priorities, input mappings, auto/manual timing and cooldown values remain open.

- 2026-12-06: V04 approved direction — owner chose C, isometric 2.5D pixel art, citing existing free content and clearer depth. Portrait remains primary; exact assets/licenses, projection and renderer are open.
- 2026-12-06: V08 first-playable scope direction — owner wants the first slice through the Wyrm, including the rare and miniboss, with one gate before miniboss and Wyrm. Define the detailed scope together. Rare enemy/encounter is an interpretation to confirm; archetype, counts, encounter specifics, spellcraft depth, rewards and acceptance remain open.

- 2026-12-06: V08 refinement proposed by owner — include the map generator in the first playable Hunt so each Hunt feels different yet handcrafted, while automatically generated. Treat as desired scope for joint V08 acceptance; specific generation approach, quality thresholds and map details are open.

- 2026-12-06: V03/V08 — Fire first archetype approved. Every Hunt starts from a forest path; increasingly visible archetype influence toward Wyrm. Fire volcano ascent, Ice/Frost snowy mountain, Companion primeval forest are owner examples. Companion naming is not a confirmed rename of Summoner. Exact generation and transition rules remain open.

- 2026-12-06: Owner suggested studying Minecraft WorldPainter and World Machine to achieve realistic-looking generated landscapes. Research direction only; no dependency or algorithm approved. See [terrain generation references](../product/TERRAIN-GENERATION-REFERENCES.md).

- 2026-12-06: V08.2 approved — Rare encounters are hidden and random (not guaranteed in every Hunt); optional discovery through exploration. Ordinary mobs can occasionally spawn as Elite variants, inspired by Diablo. First playable supports both; exact spawn rates, modifiers, rewards and placement remain open.

- 2026-12-06: V08.2 owner requires preservation of existing mob concepts (The Hollowed, Ashling etc.). Every normal mob can have an Elite variant using the same base model initially, optionally larger or glowing. Old animations are inadequate and must be remade over time. See [creature concepts](../product/CREATURE-CONCEPTS.md); exact assets, balance and first-playable breadth remain open.

- 2026-12-06: V08.3 owner approved the complete existing Fire roster for the first playable: all seven ordinary mobs with simple Elite variants, optional chance-based The Reliquary, Bell Warden and Ashfang. This is content scope, not a guarantee of all enemies appearing in every Hunt or approval of historical mechanics, stats or assets.

- 2026-12-06: V08.4 owner chose B, 15–25 minutes for now (first Hunt). Late-game Hunts may be about four times longer with safe points, and eventually Endless Mode. Later modes are deferred; target is not a hard timer or fixed stage split.

- 2026-12-06: V08.5 owner approved all three spellcraft dimensions (attributes, behavior, appearance) for the first playable, with spectacular late-game magic as a long-term ambition, and requires one craftable defensive spell. Exact spells, activation, modifiers, recipes, appearance controls and balance remain open.

- 2026-12-06: V08.6 owner chose fully preconfigured automatic defensive spell activation, explicitly no manual override. Configure before Hunt; preserve hybrid offensive casting and visible cooldown. Exact trigger conditions and defensive effects remain open.

- 2026-12-06: V07/V08.7 owner confirmed five Wyrm tiers, Tier I strong and Tier V the pinnacle of its archetype; special Wyrm-exclusive materials drop only from Wyrms. Historical independent lineage ladder is a reference; exact unlocks, tier-exclusive material rules, rarity, payout, settlement and first playable Tier I confirmation remain open.

- 2026-12-06: V07/V08.7 owner explicitly corrected linear Wyrm progression to exponential and approved concrete documentation. [Exponential progression rules](../product/WYRM-PROGRESSION.md) define power, qualitative encounter growth and reward direction; 1/2/4/8/16 is a provisional reference, not final tuning. No extra first-playable tiers authorized.

- 2026-12-06: V07/V08.8 owner confirms five Main Spell levels/tiers, mutator capacity, research and skill-tree integration, retaining the existing WyrmForge concept. [Spellcraft progression](../product/SPELLCRAFT-PROGRESSION.md) recovers V1 canon. Confirm exact socket ladder: latest historical 0/1/2/3/5 versus older 1/2/3/4/5 and current wording. No spell exponential stat formula, old costs or full endgame content approved.

- 2026-12-06: V07/V08.8 owner explicitly confirmed the latest V1 Main Spell socket ladder: levels 1–5 unlock 0/1/2/3/5 sockets. Level 1 unmodified; first paid upgrade opens one; level 5 opens the final two. Research and skill-tree progression remain separate. Exact costs and capstone power balance remain open.

- 2026-12-06: V08.9 owner approved independent same-archetype tier progression, preceding-tier victory unlocks next tier, replay of completed tiers for materials, deferred archetype-specific Endless unlocked after Tier V, and first playable exclusively complete Fire Tier I with first Main Spell upgrade, mutator research and initial Arcane Web. Exact settlement, recipes, research/Web content and detailed acceptance remain open.

- 2026-12-06: V08.10 owner wants a mage Essence Absorption ritual after Wyrm defeat, randomized animation variants differing by archetype and tier. Owner approved option C: partly visualize earned rewards during absorption, then fully confirm them in the result screen. Exact animation variants/count/timing and durable settlement remain open; no separate approval of voluntary exit or final banking inferred.

- 2026-12-06: V08.11 owner approved immediate permanent security of remaining collected materials and earned Wyrm loot on successful Wyrm defeat, independent of Essence Absorption; closing the app during absorption preserves rewards, with result-screen viewing on reopening. Animation replay must never grant duplicate rewards. Technical persistence and pre-victory/voluntary exit rules remain open.

- 2026-12-06: V08.12 owner approved app closure pausing the Hunt and reopening resuming the same world/combat state without rewind or reroll; abandonment retains only banked materials; gate arrival banks collected materials before card selection; death ends the Hunt and loses unbanked loot; victory secures earned materials; all definitive endings expire temporary Hunt Cards. Technical persistence/recovery and future mode details remain open.

- 2026-12-06: V08.13 owner approved mandatory Bell Warden defeat before accessing Ashfang after the safe gate, no alternate-route or destructive bypass. The Reliquary remains optional. Owner further expects players may not defeat a Wyrm immediately, and higher tiers typically require longer preparation to become sufficiently strong, apart from player skill. No fixed attempt counts, required failures, time gates or numeric readiness thresholds approved.

- 2026-12-06: V08.14 owner rejected default gate healing; without an applicable Hunt Card or permanent upgrade, reaching a gate restores no HP. Permanent progression must include valuable non-damage upgrades, explicitly percentage XP gain and recovery. Exact XP rules, allocation, healing mechanics and values remain open.

- 2026-12-06: V08.15–16: owner approved school-associated permanent character upgrades with partial Hunt Card overlap and synergy, one shared Arcane Point pool, investment/unlocking through playing the relevant school, general learned bonuses active across archetypes, and spell/mutator-specific bonuses conditional on use. Specialization and diversification should both be viable. Character XP, per-school mastery and death retention are approved in V08.17; exact earning values, school access thresholds, effects, stacking and balance remain open. Fire Tier I first-playable scope unchanged; cross-school gameplay is a future proof, not required in the first playable.

- 2026-12-06: V08.17 approved: global Character XP/levels award shared Arcane Points; independent School Mastery tracks progress per school and gates deeper Web access. Both forms of earned XP/mastery survive death independently of material banking. Certain deeper nodes also require actual prior Arcane Point investment in the relevant school, not merely playing it. Enemy defeats (normal, Elite, Rare, miniboss, Wyrm) are XP sources; precise awards, other sources, curves, mastery/investment thresholds, detailed respec mechanics (V08.18) and first-playable breadth remain open. Main Spell levels and research remain separate. Fire Tier I scope unchanged.

- 2026-12-06: V08.18 approved (option C): earned Arcane Web respec outside Hunts costs gathered materials; Character Level and School Mastery persist, and deeper upgrades relock when school investment prerequisites are no longer met. Redistribute earned Arcane Points without duplicating them. Costs should be meaningful without discouraging experimentation. Exact materials, pricing, refund granularity and dependency handling, and inclusion in first playable remain open. No scope or phase expansion.

- 2026-12-06: V08.19 approved (option C): finite regular Character Level and Arcane Point budget; the entire Arcane Web cannot be active simultaneously. Separate post-cap Ascension supports long-term meaningful permanent progression without erasing build choices. Owner emphasizes keeping players engaged for as long as possible. Ascension is deferred beyond first playable; numerical level cap, budget, progression curve, Ascension mechanics and rewards remain open. No scope or phase expansion.

- 2026-12-06: V08.20 approved: rapid early Character Level and School Mastery progression, increasing XP requirements and slower later advancement, deeper specialization and cross-school opportunities in mid/late game. The first Arcane Point is attainable during the first Hunt without defeating Ashfang; failed Hunts retain earned XP/mastery. Exact XP formulas, rewards, pacing and thresholds remain open. Preserve finite regular point budget and deferred Ascension, higher Wyrm tiers and Endless Mode; no phase advancement.

- 2026-12-06: V08.21 approved: Arcane Web has Minor (small stackable upgrades), Major (substantial upgrades), Keystone (playstyle effects), Mutator (amplifiers for researched/equipped mutators) and Legendary nodes. School Legendary rewards deep single-school investment; Hybrid Legendary rewards investment in multiple schools and unique synergies. Legendary unlock requires several active surrounding prerequisites (five is an example, not a universal fixed count); loss of prerequisites on respec disables the effect. Exact topology, costs, mastery thresholds, optional Wyrm-tier gates and effects remain open. No first-playable scope expansion.

- 2026-12-06: V08.22 approved (option C): hybrid Arcane Web discovery. The overall Web structure and six schools are visible; deeper nodes and effects are progressively revealed through School Mastery and actual investment. Some Legendary nodes remain hidden until discovery conditions are met, including cross-school discoveries. Visible nodes provide enough information for informed choices. Discovery is distinct from activation eligibility; exact reveal thresholds, visual treatment and first-playable breadth remain open. No scope or phase expansion.

- 2026-12-06: V08.23 approved: permanent Arcane Web discovery survives death, archetype changes and full respec. Distinguish undiscovered, discovered and activated nodes; knowledge does not confer power or bypass prerequisites. Complete discovery is a long-term attainable objective, while the finite Arcane Point budget prevents simultaneous activation of the entire Web. Discovery progress counts and detailed presentation remain illustrative/open. No first-playable scope expansion.

- 2026-12-06: V08.24 approved: first-playable Fire Arcane Web targets approximately 15–25 functional nodes, including Minor, Major, at least one Keystone and at least one Mutator node; Character XP/Level, Fire School Mastery, shared Arcane Points, progressive and permanent discovery, and earned respec. Legendary activation, cross-school gameplay and Ascension are deferred. Owner identifies Path of Exile 1/2 as long-term inspiration for Web scale, depth, routes and build diversity, not a requirement to copy its mechanics or final node count. Exact topology, effects, costs and balance remain open. No phase advancement.

- 2026-12-06: V08.25 approved: defensive Spellcraft supports Effect, Trigger and Appearance customization. One configurable material-driven Fire defensive spell is included in first playable; configuration occurs before Hunts, activation is automatic when the configured condition and availability permit, with no manual override. Arcane Web upgrades and temporary Hunt Cards may amplify the spell. Exact effects, trigger options and semantics, recipes, cooldowns, visual options and balance remain open; Flame Barrier and its example values are illustrative. No scope or phase expansion.
