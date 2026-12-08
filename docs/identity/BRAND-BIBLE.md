# P03 — Identity and branding

Status: P03 consolidated Brand Bible explicitly accepted by the owner on 2026-12-08; P04 Architecture & Engine Design authorized ([issue #169](https://github.com/pjotrcasteel/Aetherion/issues/169)). B01–B08 accepted direction; B04 remains conditional on feasibility. No final assets, technology or implementation approval.

## B01 — Brand architecture (approved)

- Aetherion is the standalone reusable game and world simulation platform. Its identity is genre-independent, timeless, modern, minimal and oriented toward developers; its central value is simulating a living world.
- WyrmForge is the first standalone reference game, with a distinct magical, mysterious, organic and atmospheric dark-fantasy identity oriented toward players; its central value is experiencing a living world.
- WyrmForge includes a subtle “Powered by Aetherion” endorsement. Other future games can establish independent identities without making Aetherion genre-specific. Exact placement, logo, colors and typography remain open; examples shown in discussion were illustrative only.
- Rationale: preserve platform reuse and creative freedom for each game without erasing platform recognition.

Owner explicitly agreed on 2026-12-07. [Issue #153](https://github.com/pjotrcasteel/Aetherion/issues/153). The [approved product vision](../product/PRODUCT-VISION.md) remains binding.

## B02 — Identity and atmosphere (approved)

Mystical Dark Fantasy: beautiful, living, magical and dangerous rather than uniformly grim or desaturated. The owner explicitly wants a colorful magical forest at the start and colorful volcanic areas. Vivid fire, lava, magical light and warm hues contrast with gray rock, ash and rough stone. The world may be inviting and wondrous, while creatures, ruins and increasing Wyrm influence create mystery and menace. Preserve gradual biome transitions and pixel-art readability. Exact hues, lighting methods and assets remain open.

## B03 — Magic Schools (approved names)

Primal is the owner-approved sixth school name, replacing historical Summoner/Companion working names. It evokes primordial nature, wild creatures and companionship; Conjuring may be a technique concept, not a new approved mechanic. Fire, Frost, Arcane and Necromancy retain existing names. Storm is the approved final school name rather than Lightning. Its thematic identity encompasses lightning and broader atmospheric forces; wind and physical object interactions are illustrative possibilities, not approved gameplay. The canonical roster is Fire, Frost, Storm, Arcane, Necromancy and Primal. Historical records retain the original wording; use this roster for new work. No new school or playable content beyond Fire Tier I; precise school mechanics and final artwork remain open; see B05 for approved color and shape direction.

Owner decisions B02 and B03 (Primal) recorded 2026-12-07, [issue #155](https://github.com/pjotrcasteel/Aetherion/issues/155). Storm and the six-school roster confirmed on 2026-12-07, [issue #157](https://github.com/pjotrcasteel/Aetherion/issues/157).

## B04 — Visual design language (approved direction; feasibility pending)

Modern pixel art over a genuine fine-grained destructible voxel world. Natural, detailed terrain, recognizable pixel-art characters, rich colors, dynamic atmospheric lighting, spatially consistent shadows, spectacular colorful magic, animated water and reflections where feasible, and fluid animation without losing pixel identity. The physical world must retain coherent material and destruction behavior; Hunt-local terrain changes follow the approved lifecycle. A voxel edge corresponds to one source artwork pixel at common world scale, not one display pixel. Isometric 2.5D and mobile-first portrait remain binding.

The owner approved this direction on 2026-12-08 conditional on feasibility ([issue #159](https://github.com/pjotrcasteel/Aetherion/issues/159)). P04/P05 must evaluate representative scenes with lighting, effects, fine-scale destruction and mobile workloads. Visual effects may be scaled or simplified where necessary; no silent increase in voxel size or replacement of genuine destruction. Bring conflicts to the owner. Exact renderer, techniques, asset resolution, effect budgets and performance thresholds remain open. No guarantee that every proposed effect will coexist at target performance; no new gameplay or technology approval.

## B05 — School symbols and color identity (approved direction)

Each Magic School is recognizable across spells, materials, Arcane Web, Hunt Cards, Wyrms and environment through both color and shape, not color alone. The following reference swatches and conceptual symbols guide artwork; exact hues and final assets may be refined while retaining the approved identity.

| School | Reference palette (dark to bright, or grouped) | Shape language and conceptual symbol |
| --- | --- | --- |
| Fire | #8C2018, #DC3826, #FF782D, #FFBD42, #FFF0AE | Flame, sharp points, heat and explosive energy |
| Frost | #173E75, #287DCC, #65CAEF, #B6ECFF, #F0FCFF | Snowflake, crystalline geometry, ice and snow |
| Storm | #51486C, #93721C, #E4BB19, #FFE65C, #FFF9CF | Lightning bolt, angular energy lines, atmospheric energy |
| Arcane | #302052, #6936A3, #A45FE8, #D09CFF, #F4DDFF | Stars/sparks, circles and runes, etheric energy |
| Necromancy | #202B27, #405848, #829B65, #B9C9A2, #DFE5D3 | Skull, bones and ritual forms; cool, pale, desaturated spectral decay |
| Primal | Earth: #49301F, #805032, #B58B53; living green: #236B3B, #38AC52, #80DD68 | Leaf/tree, roots and organic forms; warm, earthy, wild and alive |

Primal explicitly balances approximately half earthy brown (wood, bark, roots, soil; particularly physical manifestations) with half living green (particularly magical energy). This is an overall identity guideline, not an exact per-asset quota. Warm browns and vibrant greens distinguish it from Necromancy's colder, paler spectral colors.

Future hybrid magic may combine the recognizable visual languages of its constituent schools. Fire/Frost, Fire/Necromancy, Storm/Arcane and Primal/Frost were illustrative visual examples, not additional approved gameplay, recipes or first-playable scope. Exact palettes, final icon artwork and legibility in actual mobile scenes require later artwork and testing. Owner approved B05 with the Primal refinement on 2026-12-08 ([issue #161](https://github.com/pjotrcasteel/Aetherion/issues/161)).

## B06 — Naming conventions (approved)

Use English as the primary game language, with room for future localization. Keep technical implementation jargon out of the player-facing interface. Names should be readable, memorable and appropriate to the content's identity; avoid overusing Ancient, Eternal, Legendary and other grand adjectives.

Three naming levels:
- Ordinary: plain recognizable names for everyday materials, basic spells, attributes and progression (e.g. Iron Ore, Oak Wood, Obsidian, Fireball, Flame Barrier, Health, Armor, Cooldown, Character Level, School Mastery).
- Thematic: school-specific evocative names for distinctive materials, spells and upgrades (illustrative examples: Emberheart, Frostshard, Thunderstone, Astral Fragment, Soul Fragment, Heartwood).
- Iconic: distinct memorable names reserved for exceptional creatures, encounters, items and Wyrms. Retain the existing The Bell Warden, The Reliquary and Ashfang identities.

Owner explicitly encourages looking at other RPGs for material inspiration. Later content-catalog design may research established material naming patterns and recognizable resource types, while retaining WyrmForge's own identity and avoiding copying distinctive proprietary content. Example names are not new catalog entries, rarity assignments or approved recipes. Existing P02 constraints remain: Common/Uncommon/Rare are grind resources, only Epic/Legendary may have special properties, and Wyrm-exclusive material provenance is preserved. No new gameplay or first-playable scope.

Approved 2026-12-08 ([issue #163](https://github.com/pjotrcasteel/Aetherion/issues/163)). RPG catalog research is a later content-design input, not completed by this documentation slice.

## B07 — Gothic Mystical UI identity (approved direction)

The owner explicitly selected the original V1 Fireball ritual editor and Gothic Hunt HUD, supplying two actual mobile screenshots and approving preservation and further development of their visual identity on 2026-12-08 ([issue #165](https://github.com/pjotrcasteel/Aetherion/issues/165)). These are the primary visual quality references, superseding the earlier generic Modern Mystical UI sketches and the mistaken selection of the V1 elemental Research circle as the main reference.

- **Arcane Nexus / Spellcraft:** dark stone Gothic chamber, layered bronze/copper frames, warm ivory serif headings, large detailed pixel-art spell centerpiece, tactile metal mutation sockets, clear locked states, diamond progression indicators, contextual upgrade/material panel and school-specific magical lighting.
- **Hunt HUD:** compact ornate bottom HUD with faceted crimson health crystal, dark plum metal chassis, bronze/gold ornament, recognizable central spell slots, visible independent authoritative cooldowns and integrated level/XP bar. Decorative character is retained; interaction remains simple. The purple orb in the historical capture does not authorize a new resource, fake fill or mandatory unused UI space. Its V3 function or omission is a later UX decision.
- **Shared visual language:** dark obsidian and stone, Gothic plum, ancient bronze, warm gold and ivory; use the six approved school palettes for magical accents. Illustrative reference swatches: #161319, #302B35, #39264F, #96623E, #D5A66B, #EFDFC2. Exact colors, typography, artwork and layouts may be refined.
- **Other surfaces:** carry the same material/typographic identity into Research, Arcane Web, material inventory, Hunt Cards and gate UI while preserving their own functions and approved cards-first gate hierarchy. Do not copy the V1 Research interaction merely because it shares a visual language.
- **Mobile:** preserve portrait readability, sufficient touch targets and unobscured world, clear active/locked/available states and accessible readable body text. Quality must be demonstrated on actual mobile builds; screenshots are visual references, not proof of V3 performance or functionality.

### Pinned V1 references

The owner-provided screenshots are IMG_7105.webp (Fireball Lv 1 editor) and IMG_7104.jpeg (ornate Hunt HUD). They were visually inspected in the approval conversation; raw phone screenshots have not been copied into this public repository. Durable source references at the historical V1 baseline:

- [Fireball ritual editor](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/src/Wyrmforge.Presentation.Web/Features/Forge/FireballRitualView.razor), [style](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/src/Wyrmforge.Presentation.Web/Features/Forge/FireballRitualView.razor.css), [ritual chamber art](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/src/Wyrmforge.Presentation.Web/wwwroot/art/arcane-nexus/ritual-chamber.svg), [central Fireball artwork](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/src/Wyrmforge.Presentation.Web/wwwroot/art/fireball-ritual-hero.png), [original ritual editor PR #184](https://github.com/pjotrcasteel/Wyrmforge/pull/184), [style cohesion record](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/docs/playtesting/nexus-style-cohesion-2026-10-22.md).
- [Compact Hunt HUD design](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/docs/playtesting/compact-hunt-hud.md), [layered HUD art contract](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/docs/playtesting/pixel-hunt-hud-layered-assets.md), [ornate chassis artwork](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/src/Wyrmforge.Presentation.Web/wwwroot/art/hunt-hud/nexus-chassis.webp), [ruby artwork](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/src/Wyrmforge.Presentation.Web/wwwroot/art/hunt-hud/nexus-ruby.webp), [ember artwork](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/src/Wyrmforge.Presentation.Web/wwwroot/art/hunt-hud/nexus-ember.webp), [ward artwork](https://github.com/pjotrcasteel/Wyrmforge/blob/2b401722164b2d34a0ee4388869d64555e1306c8/src/Wyrmforge.Presentation.Web/wwwroot/art/hunt-hud/nexus-ward.webp).

These are read-only visual/source references, not authorization to copy runtime code, old gameplay rules, numerical balance, HUD resource semantics or original assets automatically. V3 P02 decisions remain binding, including Main Spell progression and automatic Flame Barrier/Blood Rune behavior. Exact screens, asset provenance/licensing, accessibility, device validation and visual approval remain later work. No implementation or scope expansion.

## B08 — Immersive Mystical Fantasy audio (approved direction)

Audio is a core experiential quality, not background decoration or a late polish task. The owner explicitly emphasizes magical, epic and exceptionally satisfying sound ("eargasm") on 2026-12-08 ([issue #167](https://github.com/pjotrcasteel/Aetherion/issues/167)). Aim for memorable musical peaks, tactile and powerful spell feedback, environmental immersion and meaningful quiet. Epic does not mean continuously loud; preserve contrast, clarity and listening comfort.

| School | Sonic identity (direction, not final assets) |
| --- | --- |
| Fire | Crackling flames, powerful low impacts and explosions |
| Frost | Crystalline tones, cracking and shattering ice |
| Storm | Electrical discharges, sharp energy and thunder |
| Arcane | Ethereal tones and magical resonance |
| Necromancy | Whispers, distorted voices and spectral textures |
| Primal | Deep wooden tones and organic natural resonance |

### Fire Tier I sound journey

- Forest: birds, wind, flowing water and subtle mysterious music; natural ambience supports a colorful magical world.
- Volcanic region: cracking rock, bubbling lava and deep ominous textures, gradually replacing forest ambience as influence and danger increase.
- Gate: recognizable calming musical theme, without changing the existing gate safety/recovery rules.
- The Bell Warden: distant ominous bell tolls foreshadow the encounter and grow more perceptible as the player approaches; preserve the approved creepy identity.
- Ashfang: epic orchestral direction and weighty percussion, with audible presence before visual contact where appropriate.
- Essence Absorption: satisfying musical crescendo and reward feedback, independent of authoritative reward settlement.

### Experience rules

Music adapts gradually to environment and threat. Sound communicates actual world activity and meaningful cues rather than arbitrary ambience alone. Spell sounds convey power and school identity; physical impacts/destruction reflect the contacted material. Important combat cues remain intelligible through dense effects, and silence can contribute to tension. Provide separate music, ambience and effects volume settings; meaningful gameplay information must also remain accessible without audio. Preserve species-specific hearing and the distinction between simulation and presentation: playback does not define gameplay perception. These are experience-level requirements, not selected audio-engine contracts.

Fire Tier I is the only first-playable school/region scope. Other schools are future sonic identity references. Exact compositions, instruments, clips, licensing, spatialization, mixing, playback implementation and measurable device/audio acceptance criteria remain open for later design and testing. Verify representative gameplay with headphones and mobile speakers; no current playback, performance or asset-quality claim. No new gameplay or implementation authorization.

## B09 — Consolidated acceptance (approved)

The owner explicitly accepted the full Brand Bible and authorized P04 on 2026-12-08 ([issue #169](https://github.com/pjotrcasteel/Aetherion/issues/169)). B01–B08 form the approved identity baseline; the modern pixel-art/voxel direction retains its technical feasibility condition. Final logo, slogan, typography, artwork, audio assets, exact UI layouts, accessibility and device validation remain open for their relevant later phases. The illustrative slogan "Magic. Discovery. Power." was not approved as final brand copy. P02 first-playable scope remains binding.

P04 architecture design may begin. No production implementation or ChatGPT Work delegation before all preparation is complete and P10 explicitly approved; authorized P05 experiments are handled jointly.
