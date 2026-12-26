# Banners of Hollowmere: game context for AI models

This is the reference that AI models read before they propose anything for the game, most often through the AI council dashboard (`dashboard/dashboard.html`). It describes every mechanic and concept that exists in the game as of **0.96.6**, how they fit together, and the design rules behind them.

**What it's for:** proposals have to build on what is really in the game. If an idea needs a mechanic that isn't listed here, it is a **new mechanic**. Say so plainly, and the proposal has to add it. Never write code or design text that assumes it already exists.

The player-facing [README.md](README.md) is the full source of truth, with every number. This file summarizes it for models and adds what the README doesn't cover: canonical names, internal ids, code layout, and a list of things that do **not** exist. When the two disagree, the README and `index.html` win, and this file should be fixed.

**Unity version:** `unity/` holds a separate, partial PC version (see "Unity version (PC)" in the README). This file describes the browser game only. Don't assume a mechanic listed here exists in the Unity version.

## Rules for models using this document

1. **Only use mechanics, names and numbers from this document, the README or the code excerpts you were given.** Don't invent resources, buildings, units, items, spells, skills, controls or UI. If you aren't sure something exists, say so and ask, or label it NEW.
2. **Label anything new.** Write "NEW:" in front of every mechanic, building, unit, item, skill, stat or UI element that doesn't exist yet. Say what it needs: data, code, UI, art, README text.
3. **Use the canonical names** (see [Glossary](#glossary-canonical-names)). For example, it's "Crown Keep", not "castle"; "Pathfinder", not "ranger"; "gnarlings", not "orcs".
4. **Respect indirect control.** The player never commands heroes. Anything that lets the player order a hero directly breaks the core design (see [Design pillars](#design-pillars)).
5. **Gold is the only currency.** No other resource exists.
6. **Keep the conventions.** Every change updates README.md, and CHANGELOG.md gets a new entry for the next version (see [Code map and conventions](#code-map-and-conventions)).
7. **Check the "does not exist" list** before proposing something that sounds standard for the genre (see [Things that do not exist](#things-that-do-not-exist)).

## Design pillars

- **Indirect control.** You build a town and hire proud, greedy heroes, but you never command them. You steer them with **gold bounties**, the **buildings** you raise, **shops** and the items you research, and costly **god powers**. Heroes decide for themselves what to fight, when to flee, what to buy and where to go.
- **Heroes are people, not units.** Every hero has rolled ability scores, a hidden personality, hidden loyalty, opinions of other heroes, its own purse and its own judgment of danger. Their behaviour should feel readable but surprising.
- **The town is alive.** Houses, decorations, Taverns and sewer grates appear on their own. Peasants build and repair, tax collectors carry gold, and peasants with coin wander about. The player places only the important buildings.
- **Gold has to travel.** Tax goes into building coffers, and gold only reaches the treasury when a tax collector carries it to the Keep. Thieves and monsters can intercept it.
- **The wilds push back.** Lairs, goblin villages, wandering bands and true wanderers grow stronger over time (game-time scaling, veteran spawns, levelling, evolution), so a player who sits still falls behind.
- **Readable systems with real numbers.** Mechanics come with concrete, tunable numbers, documented in the README in plain words. Balance changes are tested with headless sims (`tools/sim/`, `tools/tests/`).
- **One self-contained HTML file.** The whole game is `index.html`: painted sprite sheets embedded in the page, ground, trees and effects drawn in code, and every sound synthesized live. It has no build step and no server. It plays on desktop and on phones.
- **God powers swing fights.** They're expensive on purpose and shouldn't become the main way to kill monsters.

## Glossary (canonical names)

| Use | Not | Notes |
|---|---|---|
| Crown Keep (the Keep) | castle, base, HQ | Collectors bank gold here. It does not shoot. Lose if it falls |
| hero | unit, soldier, champion | Hired from guilds, never commanded |
| guild / guild hall (the building type) | barracks | Sellsword Hall, Pathfinder Lodge, Thieves' Guild, Hexwright Spire and the faith temples. **Guild Hall** is a separate building for parties |
| Sellsword, Pathfinder, Thief, Hexwright | warrior, ranger, rogue, wizard | Hollowmere's own class names |
| peasants (builders) | workers, villagers | Build, upgrade and repair. Free and respawn |
| tax collectors | couriers | Carry coffer gold to the Keep |
| peasants with coin | merchants | Carry 10 gold from a house to a building's coffer |
| Keep guards, watchtower guards | militia | Free town defenders |
| townsfolk | civilians | Peasants, collectors, peasants with coin |
| coffer | storage | A building's uncollected tax, capped at 250 |
| treasury | bank | The player's gold |
| bounty | quest, mission | Gold the player posts on a target or on unexplored land |
| lair | spawner, base | The 8 wilderness lairs are the win condition |
| town spawners | | Sewer Grates and the Heroes' Graveyard, both indestructible |
| gnarlings / goblins | orcs | Same family; "goblin" for villages, scouts, towers, War Leader |
| wandering bands | neutral creeps | Belong to no lair |
| true wanderers | bosses | Fetchling, Ossuary Crawler, Oathless Rider, Dirgehounds, Cairnback |
| places in the wilds | points of interest | Old Ruin, Wayside Shrine, Sunken Library, Barrow Hoard, hamlets |
| faith | religion, pantheon | The Star Gods, the Earth Gods, the Forgotten Ones |
| god powers (spells) | abilities | Cast by the player from temples, for gold |
| skills | talents, perks | Learned by heroes from a class or subclass pool |
| signature | ultimate | Each class's unique mechanic |
| Power (region) | difficulty | Multiplier on monster health and damage |
| nerve | courage stat | Class value that fights fear; not an ability score |
| greed | | Class value: how strongly a big reward keeps a hero from fleeing its bounty target. Bounty appeal is the class's `bm` and `bs` leaning in `CAI` |
| loyalty | morale | Hidden 0 to 1 value per hero |

## Core loop, winning and losing

1. Pick a region (or Random) and press **Raise the banners**.
2. Build guilds. Peasants construct them. Recruit heroes: each trains for 20 s, and each guild holds 4.
3. Heroes go out on their own: they fight, scout, shop, rest, drink and form parties.
4. Post bounties to steer them. Houses and shops pay tax, and collectors bring it home.
5. Upgrade the Keep (tiers 1 to 3) to unlock buildings. At tier 2 you choose a faith.
6. **Win:** destroy all **eight wilderness lairs** in the region. Town spawners and goblin outbuildings don't count.
7. **Lose:** the Crown Keep falls.
8. **End screen:** days survived, time played, heroes hired and fallen, highest-level hero, most kills, most gold earned (fallen heroes count too).

The game has **no saving or loading**. Each game is one session.

## Map, regions and fog

- The map is 180 × 135 tiles (5,760 × 4,320 px) and starts under fog. Heroes, guards and buildings reveal it.
- **Fading fog:** explored land that nothing has watched for 3 minutes dims. Terrain and buildings stay visible there, but monsters are hidden (not on the minimap, not clickable). Unexplored land stays black.

| Region | Look | Lairs (8) | Power |
|---|---|---|---|
| Hollowmere Vale | Meadows, flowers, round oaks | Gnarling villages, Bog Hulk Mires, Ash Cairns | ×1 |
| Frostfang Reach | Snowfields, frozen ponds, snowy pines | Gnarling villages, Troll Dens, Rime Spires | ×1 |
| Emberscar | Scorched badlands, lava, dead trees | Ember Rifts, Ash Cairns | ×1.3 |
| Gloomweald | Dark forest, toadstools, glowing fungus, webs | Spider Nests, Bog Hulk Mires | ×1.25 |

- **Lair rings:** swarm lairs (gnarlings, imps, spiders) are closest to the Keep, brutes (hulks, trolls) in the middle, casters (wraiths, wisps) furthest out. Each lair has its own compass slice.
- **Far lairs:** 3 sit 1,850 to 2,300 px out. They don't raid, and their events stay quiet for the first 10 minutes.
- Only **Hollowmere Vale** and **Frostfang Reach** have goblin villages (and so goblin scouts and the War Leader).
- Region "weather" is visual. The only weather-like mechanics are the **ash storms** (Ash Cairn) and **blizzards** (Rime Spire) lair events, plus day and night.

## Gold and the economy

- **Starting gold:** 1,000.
- **Coffers:** every 30 s each taxed building pays tax into its own coffer, capped at 250. Gold only reaches the treasury when a **tax collector** carries it to the Keep.
- **Tax collectors:** 1, plus 1 per 10 buildings other than the Keep, up to 6. Speed 36, 45 health, they ignore monsters. A killed collector loses its gold, and a replacement comes after 75 s. A slider (50 to 600, default 150) sets how much they gather before walking home.
- **Tax rates (gold per second, paid every 30 s):** Marketplace 0.4, House 0.35, Blacksmith 0.2, Magic Store 0.2, Shrine of Renewal 0.1, Watchtower 0.1.
- **Guild tax:** guilds keep 25% of everything their heroes earn (loot, bounties, spoils), plus a 5 gold rest fee.
- **Shop tax:** 40% of each item sale goes to the nearest Marketplace's coffer (or the shop's own).
- **Tavern share:** 30% of hero spending at a Tavern goes into its coffer. The other 70% is gone.
- **Peasants with coin:** every 8 to 16 s a peasant may leave a house with 10 gold, stroll past 5 to 15 buildings, then drop the gold into a building's coffer. At most 1 + 1 per 8 houses are out at once, up to 5. They have 30 health and run from monsters within 110 px.
- **Bounties** are paid up front from the treasury and refunded if cancelled, or if the target dies to something other than a hero.
- **Heroes have their own purses.** They earn loot, bounties, spoils, ruin and hoard gold, and hamlet rewards. They spend it on shops, the Tavern and rest fees. The player can't touch a hero's purse.

## The town

Peasants build everything the player places. A new building starts at 10% health and only rises while peasants work on it (up to 3 at once). **Buildings slowly mend on their own**: once a standing building has gone 20 s without taking damage and isn't burning, it regains 0.4% of its health a second (2.8 health a second for a 700-health Sellsword Hall, 9.6 for the Keep), until it is full. Any damage starts the 20 s over. That is about a tenth of what one peasant repairs, so peasants are still the real way to fix a town after a raid. Ruins and unfinished buildings don't mend: peasants have to rebuild or finish them. While a building is mending, its info panel reads "Standing, mending on its own". Peasants repair much faster (`MEND_DELAY`, `MEND_RATE`, `mendTick` in `index.html`). Any building except the Keep can be demolished.

### Buildings the player can place

| Building | Internal id | Cost | Health | Keep tier | Purpose |
|---|---|---|---|---|---|
| Sellsword Hall | `hall` | 220 | 700 | 1 | Hires Sellswords |
| Pathfinder Lodge | `lodge` | 220 | 600 | 1 | Hires Pathfinders |
| Thieves' Guild | `thief` | 240 | 520 | 1 | Hires Thieves |
| Blacksmith | `smithy` | 260 | 600 | 1 | Weapons, armor, off-hands |
| Marketplace | `market` | 180 | 500 | 1 | Consumables |
| Watchtower | `tower` | 150 (+50% each) | 450 | 1 | 2 guards; shoots only after archers are posted (120 gold) |
| Hexwright Spire | `spire` | 320 | 550 | 2 | Hires Hexwrights |
| Magic Store | `magic` | 300 | 450 | 2 | Rings (heroes wear up to two) |
| Guild Hall | `guildhall` | 300 | 800 | 2 | Parties |
| Faith temples | `friary`, `tidetemple`, `observatory`, `earthhall`, `grove`, `ossuary`, `drowned`, `voidspire`, `pallid` | 260 to 340 | 550 to 900 | 2 or 3 | Hire faith heroes, cast god powers |
| Shrine of Renewal | `shrine` | 350 | 500 | 3 | Heals heroes and townsfolk within 150 px by 3% per second |
| Statue of the Crown | `statue` | 200, +150 per statue owned | 400 | 3 | +0.05 loyalty for every hero (up to 0.30) |

These are all of them (the `BUILD` array). The **Crown Keep** (2,400 health, +800 per tier, 50% armor, 35% magic resist, doesn't shoot) is there from the start.

- **Guild pricing:** each guild owned makes other guild types 20% dearer, and the same type 40% dearer. Each guild houses at most 4 heroes.
- **Watchtowers:** 2 guards patrol about 130 px and chase within about 280 px. Fallen guards return after 60 s. Archers fire 9 damage every 1.1 s within 190 px.
- **Upgrades are work orders:** the player pays up front, then peasants build on site with scaffolding. The gold is lost if the building is destroyed mid-upgrade. Keep tier 2 costs 500 (80 crew-seconds), Keep tier 3 1,000 (120). Shop tier 2 costs 300 (45), shop tier 3 600 (70). Temple level 2 costs 250 (45), level 3 500 (70).

### Buildings the town makes on its own (the player can't place these)

- **Houses** (220 health): the town starts with 6 and adds one every 22 to 32 s while it has fewer than 6 + 0.9 × heroes + 0.7 × other buildings. Each goes 34 to 110 px from an existing building. A destroyed house becomes a **ruin** that pays nothing and is ignored by monsters, and peasants rebuild it.
- **Tavern** (420 health): the first opens at 10 houses, then one per 25 more houses, up to 3.
- **Town decorations**, scenery only, with no tax and no use: Vegetable Garden, Market Stalls, Town Well, Notice Board, Windmill, Bakery. They appear by house count. Monsters can wreck them, and peasants rebuild them.
- **Sewer Grates** and the **Heroes' Graveyard** (see [Town spawners](#town-spawners)).

### Keep tiers and townsfolk

| Keep tier | Keep guards | Peasants | Unlocks |
|---|---|---|---|
| 1 | 2 | 2 | Sellsword Hall, Pathfinder Lodge, Thieves' Guild, Marketplace, Blacksmith, Watchtower |
| 2 | 3 | 3 | Hexwright Spire, Magic Store, Guild Hall, the faith choice and its first two temples, shop tier 2, temple level 2 |
| 3 | 4 | 4 | Shrine of Renewal, Statue of the Crown, the third temple, shop tier 3, temple level 3 |

- **Peasants:** free, respawn after 40 s, ignore monsters. They work in this order: (1) upgrades and repairs on standing main buildings (the Keep and everything the player places), (2) main buildings still to be built, (3) houses, Taverns and decorations (building, rebuilding, repairs). Within a step they go for near jobs with few workers and, for repairs, the worst damage. Up to 3 work on one job before the others move on to the next, even if it is less important. A busy peasant leaves its job only for one from an earlier step, and unfinished work keeps its progress. Each repairs 14 + 8 × Keep tier health per second.
- **Keep guards:** free, respawn after 60 s. 80 + 30 × (tier − 1) health, 20% + 5% per tier armor, 6 × (1 + 0.2 × (tier − 1)) damage. They patrol between houses and fight within 110 px of town. They buy time and aren't meant to win fights.

## Faiths and god powers

At Keep tier 2 the game pauses and the player picks a faith. They can also pick later from the Keep's panel. The choice is **permanent**. Each faith has three temples: two at tier 2 and one at tier 3. Temples are guilds and count toward guild pricing. The faith recolours the town and adds ornaments.

| Faith | Theme | Temples (tier, cost) → hero |
|---|---|---|
| The Star Gods | Sun, Moon, Stars: healing light, tides, starfire | Temple of the Sun (2, 280) → Sun Friar; Temple of the Moon (2, 280) → Tidecaller; Star Observatory (3, 340) → Starseer |
| The Earth Gods | Stone, Forest, Death | Hall of the Mountain (2, 260) → Stonewarden; Sacred Grove (2, 260) → Grovekeeper; Ossuary of the Last Rite (3, 320) → Gravebinder |
| The Forgotten Ones | The Sleeper Below, the Outer Dark, the Pallid King | Drowned Chapel (2, 280) → Deepcaller; Spire of the Outer Dark (2, 320) → Voidseer; Court of the Pallid King (3, 340) → Pallid Mask |

**God powers:** each temple has 3 spells, unlocked by temple level (1 to 3, each needing that Keep tier). The player pays gold per cast and picks where it lands. Level 1 spells cost about 150 to 220, level 2 about 420 to 550, and level 3 about 850 to 950. Cooldowns run per temple, and spell damage scales with game time. Most need explored land; Moonlit Path and Starsight work in fog. Helpful powers raise the target hero's loyalty by 0.03 (King's Bargain by 0.09).

| Temple | Level 1 | Level 2 | Level 3 |
|---|---|---|---|
| Temple of the Sun | Dawn's Mercy (area heal 30%) | Blinding Noon (area damage, most to undead, 50% slow 5 s) | Solar Lance (small-area scorch) |
| Temple of the Moon | Moonlit Path (reveal, even in fog) | Undertow (drag to centre, chill) | High Tide (12 s: heals heroes, batters monsters) |
| Star Observatory | Starsight (reveal, mark: +25% damage taken, 12 s) | Falling Star (delayed crush, 40% slow 4 s) | Constellation (heroes +60% damage, 20 s) |
| Hall of the Mountain | Stoneskin (heroes −30% damage taken, 10 s) | Tremor (area damage, 50% slow 5 s) | Mountain's Mend (fully repair buildings, raise ruins) |
| Sacred Grove | Bloom (heal 25%, cure afflictions) | Grasping Roots (area damage, 60% slow 8 s) | Thornstorm (12 s shredding, slowing whirl) |
| Ossuary of the Last Rite | Grave Whisper (monsters flee home, or away from heroes who are near that spot) | Soul Harvest (kill the badly wounded, drain the rest) | Deathless (heroes can't die, 12 s) |
| Drowned Chapel | Brine Surge (hurl monsters away) | Deep Hunger (tear 40% from the strongest monster) | Drowning Dream (area damage, 60% slow and +60% damage taken, 10 s) |
| Spire of the Outer Dark | Whispers (up to 5 monsters turn on each other) | Unmaking (one monster loses half its remaining health) | Star-Eater (7 s devouring rift) |
| Court of the Pallid King | Royal Decree (heroes stop fleeing, +20% damage, 10 s) | King's Bargain (one hero gains a level) | Masque of Blood (heroes heal 50% of damage dealt, 20 s) |

These 27 spells are the whole list (`SPELLS`).

## Heroes

- **Hiring:** select a finished guild, recruit, wait 20 s. Each guild holds 4. Heroes can't be commanded, equipped or controlled.
- **Ability scores:** STR, DEX, CON, INT, WIS, CHA, rolled 4d6-drop-lowest and dealt down the class's priority order. Every class has 2 primary stats; the first is the **main stat**, which drives damage.
  - Main stat: +5% damage per point above 10.
  - CON: +4% health and +1.2% nerve per point.
  - DEX: faster attacks and movement (capped).
  - INT: reads danger more sharply in the flee test, and judges potions better.
  - WIS: +0.8% nerve per point, and healers heal 4% more.
  - CHA: 2% shop discount per point (up to 50%), +0.8% nerve, and better odds of leading a party.
- **Levels:** XP for the next level is 20 + 20 × level + 4 × level². Each level gives 3 stat points (1 primary, 2 random), +8% health and +4% damage. There is no level cap in the README. Monsters cap at 8.
- **XP sources** (every one goes through `gainXp`, which multiplies it by `HERO_XP_MULT` = 1.15, so heroes get 15% more than the base numbers below; King's Bargain passes `raw` and still grants exactly one level):
  - **Kills.** Shared with every hero within 200 px, and the killer gets 1.5× a helper's share. Kills by guards, towers, the Keep, god powers or a hero who has since died are split evenly among heroes within 200 px, or go to the nearest living hero if none is that close.
  - **Kill gold** is shared with the same heroes: half is split evenly between killer and helpers, and the killer keeps the other half (`shareKillGold`). Bounties and a Thief's extra loot are not shared. Town and god power kills pay heroes no gold; a fallen hero's kill pays its gold to the heroes who get the experience.
  - **Rule: every kill pays someone.** A hero gets XP or gold, or a monster gets XP (`monHeir` picks the nearest living kin when the killer is dead, a tower or a fire). New ways to kill must keep to it.
  - **Attacks.** 0.5 XP per attack on a monster or lair.
  - **Other.** Destroying lairs, healing allies, Sunken Library lessons and King's Bargain.
- **Skills:** five in all, each picked at random from three. Levels 1 and 5 come from the class pool, and levels 10, 15 and 20 from the subclass pool.
- **Subclass at level 10:** each class has exactly two subclasses. The pick is random, weighted by the square of each subclass's key stat. The hero gets a new look, new stats and a new skill pool.
- **Death is permanent.** A dead hero goes to the Heroes' Graveyard. The only way back from death is the **Elixir of Life** consumable (one revive at half health). The Deathless god power prevents death for 12 s.

### Classes

| Class | Guild | Cost | Health | Damage | Attack | Range | Speed | Armor / MR | Primary | Nerve | Greed | Base loyalty |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Sellsword | Sellsword Hall | 120 | 150 | 12 phys | 0.9 s | melee | 62 | 25/5 | STR, CON | 0.9 | 1 | 0.55 |
| Pathfinder | Pathfinder Lodge | 130 | 95 | 10 phys | 0.85 s | 170 | 80 | 10/10 | DEX, CON | 0.45 | 1 | 0.55 |
| Thief | Thieves' Guild | 150 | 105 | 13 phys | 0.8 s | melee (crossbow at range) | 74 | 12/12 | DEX, STR | 0.45 | 1.6 | 0.20 |
| Hexwright | Hexwright Spire | 170 | 72 | 20 magic | 1.5 s | 150 | 54 | 5/25 | INT, WIS | 0.25 | 1.25 | 0.50 |
| Sun Friar | Temple of the Sun | 150 | 115 | 7 magic | 1 s | melee | 58 | 15/30 | WIS, STR | 0.55 | 0.75 | 0.85 |
| Tidecaller | Temple of the Moon | 160 | 95 | 13 magic | 1.3 s | 140 | 60 | 10/25 | WIS, INT | 0.4 | 0.9 | 0.65 |
| Starseer | Star Observatory | 190 | 70 | 18 magic | 1.6 s | 190 | 56 | 5/30 | INT, WIS | 0.3 | 1.1 | 0.60 |
| Stonewarden | Hall of the Mountain | 150 | 190 | 11 phys | 1.2 s | melee | 50 | 40/10 | STR, CON | 1 | 0.8 | 0.85 |
| Grovekeeper | Sacred Grove | 150 | 100 | 11 magic | 1.2 s | 130 | 64 | 10/20 | WIS, STR | 0.5 | 0.8 | 0.60 |
| Gravebinder | Ossuary of the Last Rite | 180 | 80 | 16 magic | 1.4 s | 140 | 56 | 5/30 | INT, CHA | 0.35 | 1.2 | 0.40 |
| Deepcaller | Drowned Chapel | 170 | 170 | 13 phys | 1.1 s | melee | 55 | 30/15 | STR, CON | 1.1 | 1 | 0.35 |
| Voidseer | Spire of the Outer Dark | 200 | 75 | 19 magic | 1.5 s | 160 | 54 | 5/35 | INT, WIS | 0.2 | 1.3 | 0.30 |
| Pallid Mask | Court of the Pallid King | 180 | 105 | 14 phys | 0.75 s | melee | 72 | 15/20 | DEX, CHA | 0.6 | 1.4 | 0.30 |

These 13 classes are the whole roster. There are no other hero classes, no hybrid classes and no multiclassing.

### Signatures and subclasses

| Class | Signature (unique mechanic) | Subclasses (key stat) |
|---|---|---|
| Sellsword | **Momentum:** each kill makes it hit harder and faster until the fight ends | Blademaster (STR), Bulwark (CON) |
| Hexwright | **Hex stacks:** hexes pile up on a target until they burst; the Hexwright gets the kills | Stormcaller (INT), Runeward (WIS) |
| Pathfinder | **Hunter's Mark:** marked targets take more damage from every hero. Best scout | Deadeye (DEX), Thornwarden (CON) |
| Thief | **Backstab:** hits hardest on monsters busy fighting someone else. Crossbow at range, daggers up close, extra loot | Assassin (STR), Shadowshot (DEX) |
| Sun Friar | **Radiance:** burns nearby undead and wraiths while it heals the most hurt hero nearby | Dawnkeeper (WIS), Battle Friar (STR) |
| Tidecaller | **Tides:** hits heal allies at high tide and slow foes at low tide | Stormtide (INT), Moonwell (WIS) |
| Starseer | **Starfall:** every few attacks a falling star hits the crowd. Longest range | Astromancer (INT), Starward (WIS) |
| Stonewarden | **Guardian:** takes some damage meant for nearby heroes, while it has 30% health or more | Mountainheart (CON), Quakefist (STR) |
| Grovekeeper | **Shapeshifting:** bear form when monsters close in, spirit wolves, heals | Packcaller (WIS), Wildshaper (STR) |
| Gravebinder | **Necromancy:** raises skeletons from corpses, curses with afflictions | Bonecaller (CHA), Plaguebringer (INT) |
| Deepcaller | **Mutation:** grows permanent mutations on itself and nearby allies | Leviathan Spawn (CON), Abyssal Maw (STR) |
| Voidseer | **Madness:** hits can drive monsters mad so they attack each other | Outer Herald (INT), Mindwarden (WIS) |
| Pallid Mask | **Execution:** instantly kills badly wounded monsters, gains speed from each | Masked Duelist (DEX), Tattered Saint (CHA) |

A new signature has to stay unique to its class.

### Skill pools (names only)

The classes learn skills from these pools (`SK` for classes, `SUBSK` for subclasses). A proposal that mentions a hero skill must use one of these names or label it NEW. Monster pools are listed under [Monsters](#monsters).

- **Sellsword:** level 1: Heavy Arm, Shield Training, Battle Rhythm. Level 5: Cleave, Second Wind, Taunting Roar.
- **Hexwright:** level 1: Searing Mind, Frost Skin, Volatile Hexes. Level 5: Fireburst, Blink, Mana Ward.
- **Pathfinder:** level 1: Steady Aim, Quick Feet, Hunter's Eye. Level 5: Multishot, Pinning Arrow, Eagle Eye.
- **Thief:** level 1: Nimble, Quick Reload, Dirty Fighting. Level 5: Poisoned Dagger, Caltrops, Smoke Bomb.
- **Sun Friar:** level 1: Gentle Light, Righteous Arm, Searing Light. Level 5: Sanctuary, Lantern Flash, Prayer of Vigor.
- **Tidecaller:** level 1: Tidal Grace, Ebb and Flow, Moon Phases. Level 5: Riptide, Healing Rain, Undertow.
- **Starseer:** level 1: Starlit Eye, Far Sight, Shooting Stars. Level 5: Falling Star, Star Lance, Twinkle.
- **Stonewarden:** level 1: Granite Skin, Rooted, Shieldbearer. Level 5: Boulder Toss, Stone Wall, Tremor.
- **Grovekeeper:** level 1: Barkskin, Nature's Bounty, Feral Instinct. Level 5: Entangle, Rejuvenate, Call of the Wild.
- **Gravebinder:** level 1: Grave Pact, Lingering Rot, Bone Collector. Level 5: Soul Bolt, Curse of Rot, Bone Shield.
- **Deepcaller:** level 1: Brine Hide, Pressure of the Deep, Unstable Flesh. Level 5: Tentacle Lash, Grasp of the Deep, Ink Cloud.
- **Voidseer:** level 1: Whispers, Unseen Ward, Whispering Madness. Level 5: Void Bolt, Madness, Fold Space.
- **Pallid Mask:** level 1: Pale Mask, Tattered Silk, Cruel Mercy. Level 5: Yellow Sign, Flurry, Fade Away.
- **Blademaster:** Riposte, Blade Dance, Keen Edge, Bladestorm, Duelist, Sunder, Thousand Cuts, Sword Saint, Deathblow. **Bulwark:** Shield Wall, Challenge, Thick Plate, Bulwark Slam, Iron Will, Brace, Fortress, Rally the Line, Unyielding.
- **Stormcaller:** Thunderclap, Static Charge, Ball Lightning, Lightning Storm, Storm Speed, Sky Bolt, Tempest, Eye of the Storm, Chain Storm. **Runeward:** Rune of Warding, Runed Skin, Glyph Bolt, Rune Prison, Sigil Shield, Inscribed, Grand Ward, Runic Mastery, Rune Burst.
- **Deadeye:** Headshot, Steady Breath, Crippling Shot, Sniper, Ricochet, Explosive Arrow, Killshot, Eagle Spirit, Barrage. **Thornwarden:** Thorn Volley, Bramble Hide, Snare Trap, Wild Spirit, Thicket, Splinter Shot, Forest Wrath, Warden of the Wood, Strangleroot.
- **Assassin:** Garrote, Killer Instinct, Twin Fangs, Death Mark, Cold Blood, Throat Slit, Thousand Cuts, Perfect Kill, Assassinate. **Shadowshot:** Steady Aim, Barbed Bolt, Tumble, Repeating Crossbow, Eagle Eye, Crippling Shot, Hail of Bolts, Deadshot, Ballista Bolt.
- **Dawnkeeper:** Dawnlight, Radiance, Morning Ward, Sunrise, Halo, Blinding Dawn, Eternal Day, Saint of Dawn, Resurrection. **Battle Friar:** Sun Hammer, Zeal, Holy Fervor, Solar Flare, Crusader Plate, Righteous Charge, Wrath of the Sun, Avatar of Light, Blazing Smite.
- **Stormtide:** Breaker, Undertow Pull, Salt Spray, Tsunami, Storm Surge, Hailstorm, Drowning Deep, Wrath of the Sea, Typhoon. **Moonwell:** Moonlight, Silver Tide, Lunar Veil, Full Moon, Pale Light, Moonbeam, Eclipse Rite, Mother Moon, Tidal Blessing.
- **Astromancer:** Meteor Shard, Starfire, Gravity Well, Comet Rain, Orbit, Star Collapse, Big Bang, Cosmic Mind, Meteor Storm. **Starward:** Starlight Ward, Nebula Cloak, Guiding Star, Polaris, Astral Body, Star Bind, Celestial Aegis, Heavenly Guard, Starfall Shield.
- **Mountainheart:** Stoneskin, Deep Roots, Granite Taunt, Landslide, Ore Veins, Cairn Guard, Mountain Form, Immovable, Peak Fortress. **Quakefist:** Seismic Punch, Fault Line, Rock Knuckles, Shockwave, Momentum, Boulder Smash, Cataclysm, Earthbreaker, Meteor Fist.
- **Packcaller:** Pack Howl, Alpha Bond, Mending Pack, Thicket Guardians, Hunt Together, Spirit Swarm, Lord of Beasts, Stampede, Eternal Grove. **Wildshaper:** Ursine Might, Rend, Thick Hide, Savage Roar, Feral Frenzy, Pounce, Avatar of the Wild, Rampage, Primal Regeneration.
- **Bonecaller:** Bone Wall, Grave Call, Marrow Feast, Command the Dead, Ossuary Lord, Bone Spear, Army of the Dead, Death Knight Vow, Requiem. **Plaguebringer:** Blight, Festering Wounds, Enfeeble, Pestilence, Virulence, Contagion, Black Death, Plague Lord, Rotting Nova.
- **Leviathan Spawn:** Barnacle Hide, Crushing Coil, Abyss Roar, Tidal Bulk, Sunken Shield, Undertow Grip, Kraken Form, Depths Rise, Endless Regrowth. **Abyssal Maw:** Rend, Rows of Teeth, Frenzy of the Deep, Devour, Feeding Frenzy, Blood in the Water, Swallow Whole, Maw of the Sleeper, Thrashing Horror.
- **Outer Herald:** Star Rift, Herald Voice, Shriek, Unmaking, Void Tendrils, Cosmic Dread, The Stars Are Right, Herald Ascendant, Gate of a Thousand Eyes. **Mindwarden:** Mind Shield, Iron Sanity, Psychic Lance, Mass Calm, Thoughtwall, Lucid, Mind Fortress, Unbroken Mind, Psychic Storm.
- **Masked Duelist:** Lunge, Feint, Disarm, Whirling Silk, Perfect Form, Riposte of Masks, Death of a Thousand Masks, Grand Duelist, Coup de Grace. **Tattered Saint:** Rag Blessing, Holy Tatters, Martyr, Pallid Sanctuary, Faded Grace, Veil of Rags, Saintly Revel, Pallid Sainthood, Last Rites.

A class pool has only two tiers, for levels 1 and 5. Every hero has a subclass from level 10, so class skills for levels 10, 15 and 20 could never be learned and were removed in 0.93.2. Do not propose class skills above level 5: put them in a subclass pool.

**Skill building blocks** (in code: `Ac(type, cooldown, params)` for actives, `Pa(params)` for passives). The active types include `strike`, `cleave`, `volley`, `buff`, `taunt`, `shield`, `selfheal` and `blink`. Passive keys include `atk`, `hp`, `ar` (armor), `mr` (magic resist), `dodge`, `crit`, `ls` (life steal), `cd` (cooldown or attack time multiplier), `spd`, `rng`, `vis`, `regen`, `brave`, `heal` and `cap` (minion cap). A new skill should be built from these where it can. Read the code excerpt to see exactly which types and keys exist before you use one.

### Minions and mutations

- **Grovekeeper:** 1 minion + 1 per 10 levels (Packcaller +2), at most 7. It calls one every 20 s while fighting: Spirit Wolves, and for Packcallers Dire Wolves and Treants.
- **Gravebinder:** 1 + 1 per 4 levels (Bonecaller +2), at most 9. It raises the nearest monster corpse within 230 px every 2.5 s (corpses last 30 s): Skeletons, and for Bonecallers Skeleton Archers (from ranged monsters) and Bone Knights (from big ones).
- **How minions behave:** they follow their summoner and fight its foe, wait outside the guild while it rests, and die with the summoner. Their kills count for the summoner.
- **Deepcaller mutations** (permanent, on itself and nearby allies): Barnacle Plates (armor), Extra Tentacle (faster attacks), Dorsal Fin (speed), Anglerfish Lure (crits), Chitin Shell (health), Hungry Maw (life steal), Scaled Skin (magic resist), Many Eyes (dodge), Ink Burst (active area damage and slow). Leviathan Spawn holds one extra mutation, and Abyssal Maw's mutations are 25% stronger.

## How heroes think (hero AI)

**Each class has a job** (0.96.0), set by its profile in `CAI` and kept by its subclasses. New hero ideas should respect it:

- **Sellsword: town defender.** Walks a watch around the outer buildings, notices raids from further away, takes on bigger foes and draws nearby heroes into those fights. Rarely explores, hunts or scouts.
- **Pathfinder: explorer.** Scouts, re-visits faded land and picks off strays weaker than itself. Wary of lairs and big threats, rarely in town, seldom joins parties. Likes scouting bounties only.
- **Thief: bounty hunter.** Likes every bounty and is bolder against its target. Robs the town, drinks, loafs, has mostly bad personalities, and other heroes are never neutral about it.
- The other ten classes use the general profile `CAI_DEF` and differ in nerve, greed, loyalty and bounty leaning.

**Where to go** is a weighted roll (`goScore`, `goPick`): 2.5 × unexplored − distance ÷ 450 + 1.5 × room from others of its class, drawn at random with better spots likelier. Heroes leave well-covered distant monsters to others of any class (`covered`), avoid lairs others of their class are on and rarely tag along behind their own class.

**Heroes are meant to be imperfect.** Each hero misjudges danger for 40 to 80 s at a time (`gut(h)`), and sometimes loafs for 8 to 18 s.

Each hero re-thinks every 1.2 to 2 s and takes the **first** of these that applies:

1. **Rest** in its guild until full (about 7% per second).
2. **Flee** from what scared it, drifting toward the Keep.
3. **Retreat to heal** below 45% − 25% × nerve health. Sellswords and Stonewardens also have a 40% chance per second to fall back below 30%. Pure melee heroes take 35% less damage while falling back. While retreating or fleeing below half health, a hero drinks a tonic if something can still reach it; 1 time in 10 it forgets for 15 s. Unity 0.9.17: a hero that thinks it is losing, or is about to run, weighs every mix of its tonic, Haste Potion and Giant's Brew or Bravery Draught, counting every tonic it carries but drinking them one at a time below half health, drinks the fewest that win by its gut feeling (more accurate with INT) and fights on, with no fright for 10 s; if none would win, or it would still be too hurt or frightened, it runs; one that drinks on the run keeps running until it has rested. While retreating or fleeing it still uses `blink` skills (Blink, Fold Space, Smoke Bomb, Tumble, Ink Cloud, Fade Away, Twinkle) when an enemy is within 45 px. No other skill is used or recharges on the run.
4. **Heal** a hurt ally (healers). Healers won't heal heroes they hate.
5. **Fight** the nearest visible monster within its alert radius (90 + 110 × nerve px), or monsters raiding town. A hero gives up a chase past 420 px. Next it targets Goblin Watchtowers in range. It runs the flee test before taking a new foe.
6. **Follow its bounty**, or pick the best one on offer. With nothing on, it may loaf.
7. **Shop** for an affordable upgrade. Within 600 px of the shop, better gear (not consumables) comes before step 6 and before following a party leader.
8. **Visit the Tavern** if it has spare gold.
9. **Attack a lair or hunt a monster** it thinks it can beat. Goblin Watchtowers look 1.8× as appealing.
10. **Visit places in the wilds**, **scout** unexplored land (chances per class in `CAI`) or **patrol** to a spot outside town.
11. **Stay about town** if nothing else came up. Sellswords walk the watch.

Steps 9 and 10 need `mayLeave(h)`: the defenders left behind must still meet the hero director's wanted defence. Otherwise the hero stays about town or drifts back. Pathfinders are exempt unless the town is under attack.

Then the rules that feed those decisions:

- **Strength in numbers:**
  - Each nearby ally (weighted by how much the hero likes it; guards count half) makes a hero feel 25% stronger, up to double. Enemies are counted the same way.
  - Each standing Goblin Watchtower within 215 px of a foe adds 1 threat.
  - On home ground the town counts as extra allies, monsters inside town look up to 40% less dangerous, and a hero that decides to stand holds for 20 s.
- **The flee test:** danger = (foe threat × foe's health %) ÷ hero power. The flee score is danger × judgment × 0.9 + (share of health missing) × 0.7 − nerve. Above 0.15, the hero flees with that probability (up to 90%). High INT runs sooner. A **Bravery Draught** is drunk instead of fleeing.
- **Bounties:**
  - Worth = share of the gold (reward ÷ 80 ÷ takers) − danger (target's strength ÷ strength of everyone going) + class (±0.68) + personality (±0.4) − wealth and level − distance (1 per 1,000 px) + waiting − thin town. A hero goes at 0.5 or more. Code: `btyScore`, `btyPick`, `btyRecheck`.
  - A taker holds for 15 s, gives up below 0, and then ignores that bounty for 60 s unless it is raised.
  - At most half the heroes chase bounties outside town at once.
  - From 75 to 400 gold, the reward also makes a hero less likely to flee from its target.
  - Bounties can be posted on monsters, lairs (and goblin outbuildings) and unexplored land (scouting). Pathfinders like scouting bounties best.
- **Hidden personalities (10):** Reckless, Craven, Greedy, Dutiful, Glory-seeker, Wanderer, Spendthrift (carries 3 of each potion instead of 2), Prudent, Companion, Idler. Each only nudges a few decisions.
- **Loyalty (hidden, 0 to 1):**
  - It starts at the class base (see the class table), plus a personality shift (Dutiful +0.30 down to Greedy and Idler −0.15), plus a small random roll.
  - Statues add +0.05 each, up to 0.30.
  - Bounty posting drifts it: +0.006 every 10 s with 300+ gold posted recently, +0.003 with 120+, and −0.003 with no bounties. The drift is capped at ±0.30.
  - Helpful god powers raise it.
  - Loyal heroes rarely visit the Tavern, and loyal Thieves rarely rob.
- **Thieves robbing the town:**
  - A disloyal Thief may skim 20 to 40% of the richest coffer, or of a collector's purse, within 800 px (at least 20 gold, at most 200 per robbery).
  - It robs at most about every 1.5 to 2.5 minutes.
  - Loyal witnesses within 220 px lose opinion of the Thief.
- **Relationships:**
  - Every hero has an opinion of every other hero, from −100 to 100. First impressions, chatting, shared kills, rescues, heals, shared spoils, stolen bounties and desertion shape it.
  - Friends help each other in fights and tag along on hunts.
  - Rivals may **brawl** at half damage until one yields. Rarely, a feud ends in a fight to the death.
- **The Tavern:**
  - A hero with at least 15 gold, at least half its health and no party sometimes goes. Its loyalty scales how often.
  - It stays 8 to 14 s, heals 15% in total and spends 25 to 50% of its purse. It gets nothing else.
  - It won't go again for 45 to 90 s.
- **Parties (needs a Guild Hall):**
  - Up to 4 heroes per party, and 4 parties per hall.
  - Heroes near the Keep may join or start one.
  - The leader is weighted toward CHA and approval, and makes every call: the members fight what the leader fights and flee when it flees.
  - The cycle: split up to shop and rest, gather at the Guild Hall, adventure for 100 to 200 s, come home.
  - Members leave a disliked or much lower-level leader.

## Shops and items

There are three shops, each with 3 tiers. To put an item on sale, the shop must be at its tier and the item must be **researched**: pay its research cost and wait 15 + 15 × tier seconds, one item per shop type at a time. The Healing Tonic is researched for free at the start. Heroes buy with their own gold, picking the best upgrade they can afford, with a CHA discount. **Consumables are used automatically**, only when they would turn a loss into a win, or as a tonic on the run (see [How heroes think](#how-heroes-think-hero-ai)). Heroes carry up to 2 of each (Spendthrift heroes 3). Gear shows on the hero model.

| Shop | Tier 1 | Tier 2 | Tier 3 |
|---|---|---|---|
| Blacksmith (weapon, armor, off-hand slots) | Iron Blade, Padded Armor, Buckler | Steel Blade, Chainmail, Kite Shield | Runed Blade, Plate Armor, Aegis |
| Marketplace (consumables) | Healing Tonic, Trail Rations, Throwing Knives | Greater Tonic, Bravery Draught, Fire Flask | Elixir of Life, Haste Potion, Giant's Brew |
| Magic Store (2 ring slots) | Ring of Warding, Ring of Might, Ring of Vigor | Ring of Spellguard, Ring of Swiftness, Ring of Mending | Ring of the Archon, Ring of Fireblast, Ring of Lifebinding |

These 27 items are the whole list (`IT`). The README lists their prices and effects.

## Combat

- **Armor** reduces physical damage and **magic resist** reduces magic damage, by their percentage, up to 85%. There are exactly two damage types: physical and magic.
- **Dodge** avoids a hit and every effect that comes with it, **critical hits** deal double damage, and **life steal** heals the attacker.
- **Skill effects** (work on heroes and monsters alike): slow, bleed, weaken, expose, knockback, drag, daze, terrify, drain, chain, execute, shields, haste, stun. **A stun only ever hits one target** (since 0.96.4): anything that hits an area does damage, with a slow at most. Gravebinders add **afflictions** (curses and rot) that Bloom cures.
- **Overlapping effects:** boosts, damage cuts, shields, marks and afflictions each keep their own strength and end (`layEff`, `eff`). Of several of one kind the strongest counts and the next takes over when it ends. They don't add up. A new stun never shortens a longer one.
- **Resurrection** (Dawnkeeper) never picks a minion.
- Ranged attackers fire projectiles, and splash hits everything nearby.
- Units push gently apart instead of stacking.
- **Healing:** no unit regenerates by default. Heroes heal by resting, healers, potions, Shrine of Renewal, Wayside Shrines, the Tavern, god powers and some skills or rings. Bog Hulks regenerate.

## Monsters

- **Levelling:** monsters level up by fighting, up to level 8. Each level gives +8% health and +4% damage, the hero rate, for every type (0.95.0; was +15% and +12%), and they learn skills at levels 3, 5 and 7. **Design rule:** a level 1 monster against a level 1 hero should go about like a level 5 one against a level 5 hero; only evolving into another type is a real jump. Threat grows with √(health × damage), and monster healing by 8% a level. A Fetchling uses the same rates for the level of the hero it copies. Code: `MON_HP_LVL`, `MON_ATK_LVL`, read by `monHpK`, `monAtkK` and `monThrK`. Check changes with `tools/sim/level-sim.mjs`.
- **Mire Titan regen (0.90.6):** two rates that don't change with level: full out of combat (3%/s plus skill regen), a quarter of that in combat (has a foe, falling back, or hit in the last 5 s), with no ×3 while falling back. Code: `soft:{inC}` on the monster type, read by `monRegK` and `monInC`.
- **Evolution:** some evolve at a set level, but only after 20 s out of combat.
- **Game-time scaling:** ×(1 + minutes ÷ 20) on all monsters.
- **Veteran spawns:** lairs and town spawners hatch +1 level every 8 minutes (rounded at random), up to level 5. Wandering bands aren't affected.
- **Unity 0.9.18 differs:** every monster has a category (swarm, group, solo, party, multi-party, raid) and a number of heroes it takes, which its health, damage and threat follow (`HEROES` and `TUNED` in `tools/unity/pace.mjs`). Levels follow the clock, evolved goblins need level 5, growth stops at 30 minutes, and town attacks share one clock and are sized in heroes (`World.Attacks.cs`). See "Monster categories" and "Town attacks" in the README.
- **Region Power** multiplies health and damage.
- **Targeting rules:**
  - **Leash:** a monster gives up a chase that goes too far, walks back, and ignores that enemy for 4 to 7 s.
  - **Committing to a target:** a monster takes no target while falling back, and doesn't take up enemies more than about 380 px away (some kinds have their own limits).
  - **Nearest enemy first,** with family exceptions: wraiths take the weakest hero, spiders the most isolated, and imps and undead go for buildings.
  - A monster smashing a building often turns on a defender who hits it.
  - **Fighting back:** a monster walking back after a chase, or shaken after falling back, still turns on an enemy that hits it from within 260 px (not one it is ignoring), and then holds its nerve for 4 s.
- **Morale:**
  - About twice a second, a monster checks health fraction × (0.5 + its family's share of nearby strength), with a bonus near a family leader.
  - Below its family's threshold it falls back for 3 to 6 s and stays **shaken** afterwards.
  - Undead, trolls, the Oathless Rider, the Cairnback and goblin warbands never break this way. A warband routs as a group.
- **Calling for help:** a hit monster calls lair-mates within 180 px. A lair that is hit calls its own monsters within 300 px.
- **Movement:** melee monsters walk straight at their target. Ranged monsters stand and shoot, and only Web Spinners kite.
- **Goblins against everyone:** goblins and all other monsters are enemies and fight each other. Town vermin, marching warbands and War Leader armies, and the spawners themselves, don't join in.

| Family | Monsters (evolves into, level) | Behaviour | Monster skill pool |
|---|---|---|---|
| Gnarlings / goblins | Cutter (Brute, 3), Slinger (Sharpeye, 4), Hexer (Elder Hexer, 4), Brute (Warchief, 6), Warchief (Goblin War Leader, 8 from its own kills; one per map) | Pack fighters, at most 4 on one target at first. Hexers heal. The Warchief boosts damage | Dirty Fighter, Twitchy, Scavenger, Pack Tactics, Sneaky, Gnarl Grit, War Drum, Smoke Bomb, Frenzy, Warlord's Shout, Bloodfury, Gang Up |
| Bog Hulks | Bog Hulk (Mire Titan, 4) | Submerge in ambush near the mire and lunge. Regenerate. A hungry hulk smashes houses | Crushing Weight, Mud Hide, Bog Regrowth, Swamp Grasp, Thick Moss, Belly Flop, Quagmire, Bog Rage, Rotting Spores, Earthquake, Primordial, Swallow |
| Ash Wraiths | Ash Wraith (Ash Revenant, 4) | Ranged; hunt the weakest hero. Ash storms | Ashen Heart, Fade, Chill Aura, Wail, Ember Volley, Drain, Cinder Storm, Phase Shift, Haunting, Pyre, Soul Rend, Wraithform |
| Frost | Frost Troll (Frost Giant, 4), Rime Wisp (Rime Specter, 4) | Trolls charge, never retreat and rage below half health. Wisps flock, slow, burst on death, blink away. Blizzards | Frozen Hide, Cold Blood, Glacial Bulk, Frost Breath, Ice Shards, Thick Fur, Avalanche, Winter's Fury, Shatter, Blizzard, Ice Tomb, Permafrost |
| Imps | Cinder Imp, Flamecaller Imp (both Magma Fiend, 5) | Burn buildings and spread fire. The rift erupts in waves | Hot Blood, Flicker, Ember Skin, Fire Spit, Kindle, Scorch, Firebomb, Cackle, Blink Fire, Eruption, Hellfire Pact, Infernal |
| Spiders | Broodling (Widow Hunter, 3), Web Spinner (Broodmother, 5), Widow Hunter (Broodmother, 6) | Spinners web and kite. Others hunt isolated or webbed heroes. Hunting parties | Venom Fangs, Skitter, Chitin, Web Shot, Pounce, Many Eyes, Venom Spray, Brood Call, Leech Bite, Cocoon, Neurotoxin, Queen's Brood |
| Sewer vermin (town only) | Sewer Rat (Plague Rat, 3), Plague Rat (Rat King, 6), Gutter Roach, Sewer Ooze | Swarm. The Rat King rallies them | Sharp Teeth, Scurry, Diseased Bite, Plague Cloud, Swarm Call, Tough Hide, Frenzied Bite, Rabid, Burrow, King's Decree, Pestilence, Gnawing Horde |
| Undead (Heroes' Graveyard) | Bonewalker (Grave Knight, 4), Bone Archer, Grave Ghoul | March on buildings, never retreat. Bonewalkers reassemble once | Heavy Bones, Brittle Armor, Grave Chill, Rattle, Marrow Mend, Hollow, Bone Spear, Death March, Dread Aura, Soul Reap, Unholy Bulwark, Necrotic Wave |
| True wanderers | Fetchling, Ossuary Crawler (Ossuary Wyrm, 5), Oathless Rider, Dirgehound, Cairnback | Each has its own rules (see below) | Their own behaviour, not a pool |

These are all the monsters in the game. Level 1 stats for every monster are in the README's Monster stats table.

## Lairs

Lairs release monsters on a timer that speeds up over time, up to a home cap. At least 2 stay as **guards**, and the rest **roam** up to 950 px (goblins only 260 px). Destroying a lair pays **spoils**: about half to the killing blow, and the rest shared by heroes within 220 px.

| Lair | Health | Spawns | Home cap | Interval | Event |
|---|---|---|---|---|---|
| Gnarling village (Warchief's seat) | 450 to 1,900 | Gnarlings | 6 to 18 | 18 s | Grows, sends warbands and scouts, raises a Warchief |
| Bog Hulk Mire | 900 | Bog Hulks | 3 | 38 s | A hungry hulk smashes a house |
| Ash Cairn | 800 | Ash Wraiths | 3 | 30 s | Ash storm: every wraith hunts heroes |
| Troll Den | 900 | Frost Trolls | 3 | 38 s | A hungry troll smashes a house |
| Rime Spire | 800 | Rime Wisps | 3 | 30 s | Blizzard: every wisp hunts heroes |
| Ember Rift | 520 | Cinder and Flamecaller Imps | 8 | 15 s | Erupts in one wave at the town |
| Spider Nest | 560 | Broodlings, Web Spinners | 9 | 14 s | Ambushes, hunting parties |

### The monster director

One system (`S.dir`) measures monster strength, starts every attack and sets spawn rates. All its controls are neutral today: **nothing in the game changes them yet**, so there is no adaptive difficulty. A pacing system that does would be NEW, and should steer these controls instead of adding timers.

- **Strength** = threat (`m.thr`) × remaining health share, summed twice a second into `S.dir.str`: `total`, `fam[family]`, `base` (attacking within 240 px of a building), `coming` (raiders on the way), `attack` (= base + coming), `hunt` (hunting heroes away from town).
- **Attacks** are the entries of `DIR_EV`: `warband`, `warlord`, `hulkraid`, `trollraid`, `blizzard`, `ashstorm`, `eruption`, `spiderhunt`, `vermin`, `undead`. A new attack belongs in this table, never in a lair's own timer.
- **Controls:** `attack`, `ev[event]` (attack speed), `spawn`, `fam[family or 'wild']` (spawn speed), `maxAtk` (hold new attacks at this attacking strength), `gap` (seconds between attacks), `holdTill` (no attacks before this time). Helpers: `dirPressure(k)` (0 to 4, attacks and spawning together), `dirSend(event)` (start one now).
- **History:** `S.dir.n` (sent per event), `S.dir.log` (the last 40, with time, size and strength), `S.dir.last` (time of the last one, rat swarms excluded).
- **M** toggles a read-out for testing.

### The hero director

One system (`S.hdir`) measures hero strength and the town's defence. Its figures decide whether a hero may leave town to explore or hunt (`mayLeave`). **Nothing in the game moves its other controls yet**; a system that does would be NEW, and should steer them.

- **Strength** = `power(h)` × remaining health share, on the same scale as monster threat, summed twice a second into `S.hdir.str`: `total` = `away` + `town` (within 240 px of a building); `town` = `ready` + `rest` (indoors, fleeing, falling back); `idle` (part of ready, nothing to do); `coming` (called home, not there yet).
- **Defence:** `def` = `ready` + `guards` + `towers`. `want` = max(`min` × total, `margin` × `S.dir.str.attack`), with `min` 0.25 and `margin` 1.25. `lack` = strength missing, `spare` = idle strength that could leave.
- **State:** `thin` (def below want), `idle` (spare above `idleMax` = 30% of total) or `even`. `S.hdir.time` holds the seconds spent in each.
- **History:** `S.hdir.hist` holds `{t, def, atk}` points for the whole game, drawn as the graph at the top of the **M** read-out.
- **Controls:** `roam` (urge to leave town), `duty` (range at which heroes notice raiders), `hdirCall(str, secs)` (bring heroes home and keep them there; never those on a bounty or in a fight with a monster), `hdirPush(str)` (send idle heroes out).

### Goblin villages, warbands and the War Leader

- **Growth:** a village grows through 5 sizes on its own, at about 4½, 10, 14 and 18 minutes. The sizes are Gnarling Camp, Village, Town, Stronghold and Warcity. Each size adds seat health, home cap, spawn speed, new goblin types and outbuildings.
- **Outbuildings:** each village starts with 2 Goblin Watchtowers and rebuilds lost outbuildings. They can be attacked and bountied, but don't count toward victory, and they collapse when the seat falls.
  - **Goblin Hut** (220 health): +2 garrison and a goblin every 40 to 60 s.
  - **Goblin Watchtower** (300 health): shoots heroes within 175 px for 8 + 3 × size damage.
  - **War Totem** (180 health): goblins within 130 px heal 2% per second and deal +15% damage.
  - Each outbuilding (except the starting towers) adds 0.4 to the hatch level, up to 5.
- **Warbands:** once a Warchief rises and the village is full, a warband marches on the town, but only if it's at least 70% as strong as your defenders. It is routed if half the band falls or the defenders get twice its strength.
- **Warchief's death:** when the Warchief (or War Leader) dies, his band and any goblin within 300 px deal 30% less damage for 15 s. The band fights on and leaves one goblin at a time, in random order, over 20 s. Goblins take no morale penalty from his death. Code: `GN_SHOCK`, `GN_SHOCK_T`, `GN_SHOCK_R`, `GN_LEAVE_T`, `gnShock(c)`, `gnLeaderless(b)`.
- **Post-raid lull:** while a warband is out and for 150 s after it is routed, its village's spawning, Goblin Huts and scout bands run at min(35%, 0.8 ÷ difficulty) speed, so heroes have time to counter-attack. A War Leader's march brings the lull to every village. Code: `GN_LULL`, `GN_LULL_SP`, `GN_LULL_K`, `gnLull(l)`, `gnLullStart(l)`.
- **Goblin War Leader:** a Warchief at level 8 can evolve into him (one per map). Only levels earned from kills count, not the levels goblins hatch with from their village's size. He tours the villages, gathers an army, and marches it on the town.
- **Scouts:** every village sends a scout band (5 or 6 goblins at 78% strength) every 2½ to 4 minutes, from about 4 minutes in. They hunt wandering monsters within 1,500 px and avoid big beasts. They mostly die, which feeds the wanderers XP.

## Wandering monsters

- **Wandering bands:** they belong to no lair, never attack buildings, and stay away from the town.
  - 12 bands at the start, then a new one every 22 to 38 s while fewer than 14 wanderers are alive. They appear up to 2× as fast at night.
  - Any lair kind can wander into any region, but kinds with lairs on the map make up about 60 to 70% of bands.
  - For the first 15 minutes, only the two weakest kinds of each lair wander.
  - They avoid trolls, hulks, the Cairnback and goblin villages.
- **True wanderers** (every region, from the start):
  - **Fetchling** copies the first hero it meets: range, damage type, armor and one skill.
  - **Ossuary Crawler** eats corpses to heal and level, and becomes an Ossuary Wyrm at level 5.
  - **Oathless Rider** challenges the highest-level hero it can see. It is the only monster with threat memory, and it rides off to recover.
  - **Dirgehounds** (3 to 4) track a hero by scent. Their howl calls wanderers within 500 px.
  - **Cairnback** is a huge, slow beast that only fights back, hurts and slows with slams, and pays spoils like a lair.

## Places in the wilds

There are 12 to 16 places at least 750 px from the Keep, plus 3 or 4 hamlets 900 to 1,700 px out. Heroes visit places they've seen, one hero per place (except hamlets).

| Place | What it gives |
|---|---|
| Old Ruin | One-time 60 to 150 gold |
| Wayside Shrine | Full heal and +0.05 loyalty for wounded heroes. Recharges after 2 minutes |
| Sunken Library | One-time 40 to 60% of the reader's next level in XP |
| Barrow Hoard | One-time 150 to 300 gold, guarded by 2 or 3 guardians |
| Hamlet | Held by a monster band. Freeing it splits 200 gold among nearby heroes. It can be overrun again. It pays no tax |

Gold from ruins and hoards scales with game time (×2 at 30 minutes) and pays guild tax.

## Day and night

- A day is 3 minutes: about 1¾ minutes of daylight, then dusk, about 45 s of night, then dawn.
- At night, hero vision is up to 35% shorter and wandering bands appear up to 2× as fast. Buildings, heroes, guards and ready shrines give off light pools.
- **Night creatures:** undead hit 25% harder, move 15% faster, and their lairs spawn 50% faster. Wraiths hit 30% harder and notice heroes 40% further. Spiders move 20% faster and notice heroes 50% further. Dirgehounds move 15% faster and notice heroes 50% further. Sewer vermin move 20% faster. Wisps notice heroes 30% further.
- **Gnarlings and goblins are drowsy at night:** 15% softer, 15% slower, and their spawns are 40% slower.
- Trolls, hulks, imps and the true wanderers (except Dirgehounds) don't change at night.

## Town spawners

These are indestructible: the only answer is to kill what comes out.

- **Sewer Grate:** the first opens when you hire your first hero, then one more per 6 new houses. It spawns rats, roaches and ooze that burst out toward houses.
- **Heroes' Graveyard:** appears after 5 heroes have died. It sends undead waves every 3.5 to 4.5 minutes, growing with the graves. It lists every fallen hero: class, level, day of death and what killed them. It holds 20 heroes, and a new graveyard appears when it's full.

## Interface and controls

- **Controls:**
  - Drag, WASD or the arrow keys pan the map. The wheel or the +/− buttons zoom.
  - Click selects. B opens the bounty tool. M shows the hero and monster directors' read-out. Space pauses. Esc cancels.
  - Speed buttons: pause, 1x, 2x, 3x. There's a sound button and a volume slider.
  - Touch: one-finger pan, pinch zoom, tap to select, tap-to-place outlines for buildings and area powers.
- **Panels:**
  - Hero panels have **Overview** and **Inventory & stats** tabs.
  - Guild panels have **Recruit & upgrade** and **Heroes** tabs.
  - The Guild Hall has party tabs.
  - **Follow** keeps the camera on a hero, and **Pin camera** opens up to 3 small live views.
  - Minimap. Log and toasts.
  - The top bar shows the treasury, heroes, lairs left, the day with a sun or moon, and the game clock.
  - The bottom bar shows building pages by Keep tier, the bounty tool and the Powers row.
- **Phones:** a full-screen layout with a bottom-sheet info panel.
- **Caught errors:** the game keeps running and logs a red "Error caught" line.

## Things that do not exist

These are often assumed for the genre, but **none of them are in the game**. A proposal that needs one has to label it NEW and add it:

- **Direct control of heroes:** no move or attack orders, no selecting a group to command, no rally points, no hero formations, no player-chosen hero gear or skills, no choosing a hero's subclass. (God powers aimed at a hero, like King's Bargain or Unmaking, don't command anyone.)
- **Resources other than gold:** no wood, stone, food, mana, faith points, population cap, upkeep or wages.
- **Player-built houses, walls, gates, roads, farms, mines, lumber camps, barracks or traps.** The player places only the 20 buildings in `BUILD`. Houses, Taverns, decorations and spawners come on their own.
- **Building upgrades beyond those listed:** Keep tiers 1 to 3, shop tiers 1 to 3, temple levels 1 to 3, and watchtower archers. Guilds, houses and the Guild Hall have no tiers.
- **Defensive structures that shoot**, other than Watchtowers with archers. The Keep doesn't shoot.
- **Hero revival** (other than the Elixir of Life), resurrection shrines, hero retirement, or hero-to-hero trading.
- **More than one faith per game**, or switching faith.
- **Hero classes, subclasses, items, spells or monsters beyond those listed here.**
- **Crafting, item drops on the ground, an inventory the player manages, or item rarity tiers.** Heroes buy researched shop items with their own gold.
- **Taxes the player sets** (rates are fixed), loans, or a market economy.
- **Diplomacy or alliances** with monsters or goblins, or capturing lairs.
- **Weather that changes gameplay**, other than the ash storm and blizzard lair events and the day and night cycle. There are no seasons.
- **Naval units, mounts for heroes, or flying units** with special rules.
- **Saving and loading, campaigns, levels or missions, multiplayer, difficulty settings or a tech tree.** Each game is one region from a fresh start.
- **Hero dialogue choices, quests from NPCs, or story events with choices.** Hero "thoughts" and idle lines are flavour text only.

## Code map and conventions

- **`index.html` is the whole game**, about 3,700 lines in one `<script>`, with painted sprite sheets embedded as data. There is no build step and no dependencies.
- **Game state:** a single global `S` created in `newGame()`. Its main fields:
  - Entities: `S.bld` (buildings), `S.her` (heroes), `S.mon` (monsters), `S.lairs`, `S.proj` (projectiles), `S.fx`.
  - Player and economy: `S.bty` (bounties), `S.gold`, `S.banked`, `S.keepTier`, `S.tier` (shop tiers), `S.res` (researched items), `S.cols` (tax collectors), `S.town` (townsfolk).
  - Time and map: `S.t` (game seconds), `S.ex` (explored tiles), `S.lit`.
  - Graveyard: `S.tombs`, `S.fallen`.
- **Data tables** (uppercase constants near the top of the file):
  - Town and faith: `BUILD` (placeable buildings) and the building definitions, `FAITH` (faiths and temples), `SPELLS` (god powers).
  - Heroes: `HC` (hero classes, their stats and `sub` subclasses), `SK` (skill pools), `SUBSK` (subclass skill pools), `SIG` (signatures), `MUTS` (Deepcaller mutations), `CAI` (class habits), `PERS` (personalities), `PERS_LOYAL` and `CLS_LOYAL` (loyalty).
  - Items: `IT`.
  - Monsters and the wilds: `MT` (monster types), `LT` (lair types), `POI` (places in the wilds), `NIGHT_FAM` (night creatures), `DIR_EV` (attacks and lair events), `WILD_KINDS` (wanderers).
  - Tuning constants such as `GUILD_TAX`, `SHOP_CUT`, `LEASH`, `MORALE`, `DAY_LEN` and `REST_HEAL`.
- **Main functions:**
  - The game loop: `update` (per frame) → `step` → `tick`.
  - Thinking: `think` (hero AI), `monThink` (monsters), `wildThink` (wandering bands), `scoutThink` (goblin scouts), `memberThink` (party members), `colThink` (tax collectors), `riderThink` (Oathless Rider), `houndThink` (Dirgehounds) and `scavThink` (Ossuary Crawlers).
  - New game: `newGame`.
- **Conventions for every change:**
  - Mark changed code with a short comment like `/* 0.90.4: what changed */`.
  - Add a CHANGELOG.md entry at the top, `## x.y.z — Short title`, in the existing style, ending with a "README: … updated." line.
  - **Always update README.md** in plain, player-facing words, in the section the change belongs to.
  - Update this file when a mechanic is added, changed or removed.
- **Tests:** `tools/tests/*.test.mjs`, run with `node --test --test-concurrency=1 tools/tests/*.test.mjs` (Playwright). They play the real game headless with a seeded random generator. Balance sims are in `tools/sim/`.
- **Art:** the units and buildings are painted sprite sheets (see MODELS.md, redrawn with `tools/models/render.sh`). A new unit or building needs art, or must reuse existing art.

## Keeping this document current

Update this file in the same change whenever a mechanic, building, class, skill, item, spell, monster or rule is added, changed or removed. Also update the version line at the top. The dashboard sends this file to every model, so an out-of-date entry here leads straight to wrong proposals.
