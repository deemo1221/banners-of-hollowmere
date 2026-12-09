# Banners of Hollowmere
A fantasy kingdom sim with **indirect control**, played in the browser. You build a town, hire proud and greedy heroes from guild halls, and steer them only with gold bounties. The map is seen from straight above. Heroes, monsters, guards and buildings are hand-painted models embedded in the page, and the ground, trees and effects are drawn in code. All sound is synthesized live. The whole game is one HTML file.
**Play:** open `index.html` in any modern browser, or visit this repository's GitHub Pages site.
See [CHANGELOG.md](CHANGELOG.md) for the full history of changes.

![Hollowmere mid-game: the Crown Keep, guild halls, shops, a watchtower and the sprawling houses](models/screenshot-town.png)

![The painted heroes: Sellsword, Stonewarden, Thief, Hexwright, Pathfinder, Tidecaller, Starseer, Grovekeeper and Sun Friar](models/screenshot-heroes.png)

![A goblin warband on the march: scouts already in town, the Warchief in the middle and the rest straggling behind](models/screenshot-warband.png)
## Contents

1. [Controls](#controls)
2. [Goal](#goal) and [Regions](#regions)
3. [Economy](#economy)
4. [Buildings](#buildings)
5. [Keep tiers, peasants and guards](#keep-tiers-peasants-and-guards)
6. [Heroes](#heroes)
7. [Class guide](#class-guide)
8. [Faiths](#faiths)
9. [Hero AI](#hero-ai)
10. [Hidden personalities](#hidden-personalities)
11. [Hero relationships](#hero-relationships)
12. [Parties and the Guild Hall](#parties-and-the-guild-hall)
13. [Hero stat ranges](#hero-stat-ranges)
14. [Hero skills](#hero-skills)
15. [Subclass skills](#subclass-skills)
16. [Shops, research and items](#shops-research-and-items)
17. [Combat](#combat)
18. [Monsters](#monsters)
19. [Monster stat ranges](#monster-stat-ranges)
20. [Monster skills](#monster-skills)
21. [Spawners and lairs](#spawners-and-lairs)
22. [The town grows](#the-town-grows)
23. [Death and the Heroes' Graveyard](#death-and-the-heroes-graveyard)
24. [Interface](#interface)

Pictures of every hero, monster, building and lair are in [MODELS.md](MODELS.md).
## Controls

| Input | Action |
|---|---|
| Drag, WASD or arrow keys | Pan the map |
| Mouse wheel or +/− buttons | Zoom |
| Click | Select a hero, building, monster, lair or bounty |
| B | Bounty tool |
| Space | Pause / resume |
| Esc | Cancel the current tool and selection |
| Speed buttons | Pause, 1x, 2x, 3x |
| Sound button and slider | Mute and set volume (sound starts after your first click) |
## Goal

Destroy all eight wilderness lairs to win (which lairs depends on the [region](#regions)). If the Crown Keep falls, the realm falls and you lose. Town spawners (sewer grates and graveyards) do not count toward victory.
## Regions

Before each game you **choose your region** on the start screen: one of the four below, or **Random**. Picking a region builds that map behind the start card so you can see it, and Random rolls one when you raise the banners. **Play again** brings the picker back, with your last choice still selected.

![The region picker on the start screen](models/screenshot-region-select.png)

 Every region has its own ground, trees and weather, its own eight wilderness lairs, and its own monsters. They are tuned to about the same difficulty: regions with weaker monsters get more of them, and their monsters get a strength bonus (**Power** below, which multiplies health and damage). Swarm lairs sit closest to the Keep, brutes in the middle ring and casters furthest out. Each lair gets its own slice of the compass around the Keep, so they ring the town instead of bunching on one side.

| Region | Look | Lairs | Far lairs | Monsters | Power |
|---|---|---|---|---|---|
| Hollowmere Vale | Green meadows, flowers and round oaks. | 2 Gnarling Towns, 2 Bog Hulk Mires, 1 Ash Cairn | Mire, Ash Cairn, Gnarling Town | Gnarlings, Bog Hulks, Ash Wraiths | ×1 |
| Frostfang Reach | Snowfields, frozen ponds and snowy pines. | 1 Gnarling Town, 2 Troll Dens, 2 Rime Spires | Troll Den, Rime Spire, Gnarling Town | Gnarlings, Frost Trolls, Rime Wisps | ×1 |
| Emberscar | Scorched badlands, lava rivers and dead trees. | 3 Ember Rifts, 2 Ash Cairns | Ember Rift, 2 Ash Cairns | Cinder Imps, Flamecallers, Magma Fiends, Ash Wraiths | ×1.3 |
| Gloomweald | A dark, dense forest with toadstools, glowing fungus and webs. | 3 Spider Nests, 2 Bog Hulk Mires | Spider Nest, 2 Bog Hulk Mires | Broodlings, Web Spinners, Widow Hunters, Broodmothers, Bog Hulks | ×1.25 |

**Far lairs.** The three far lairs sit near the edge of the map, about 1,600 to 2,300 px from the Keep. For the first **10 minutes** they don't raid your town and their lair events stay quiet, though they still defend themselves. At the 10-minute mark the log and a toast warn that they have stirred.

The map is 180 × 135 tiles (5,760 × 4,320 px). The minimap shows the whole map with the same layout as the main view.

The town lairs (sewer grates and graveyards) appear in every region.

![The four regions: Hollowmere Vale, Frostfang Reach, Emberscar and Gloomweald](models/regions.png)

## Economy

**The only way gold reaches your treasury is a tax collector dropping it off at the Keep.** You start with 1000 gold.

- **Coffers.** Houses don't trickle tax every second: every 30 seconds each house pays a lump of tax (its rate × 30) into its own coffer, capped at 250 gold. Houses start at random points in that cycle, so payments are spread out. The Keep raises no tax of its own; it is only where collectors bank gold.
- **Tax collectors** walk to the fullest coffers, collect everything, and walk back to the Keep. You get 1 collector, plus 1 per 10 non-Keep buildings, up to 6. They move at speed 36 (slower than every monster) and have 45 health. They ignore monsters completely. A killed collector loses everything it carried, and a free replacement arrives 75 seconds later.
- **Guild tax.** Guild halls take 25% of everything their heroes earn (monster loot, bounties, spoils) into the hall's coffer. Heroes resting at home also pay a 5 gold fee into the hall's coffer.
- **Shop tax.** 40% of every item sale is paid into the town market: the coffer of the nearest Marketplace (or the shop's own coffer if no Marketplace stands). Collectors carry it to the Keep like any other tax.
- **Bounties** are paid from your treasury when posted. If the target dies to something other than a hero, or you cancel it, the gold comes back.
- Building panels only show the gold currently waiting in each coffer, not tax rates.

| Building | Tax per second (paid in 30-second lumps) |
|---|---|
| Marketplace | 0.4 |
| Blacksmith | 0.2 |
| Magic Store | 0.2 |
| Shrine of Renewal | 0.1 |
| Watchtower | 0.1 |
| House | 0.35 |

## Buildings

All buildings are placed near your town and then **built by peasants**: a new building starts at 10% health and only rises while peasants work on it (up to 3 at once). Buildings never heal on their own; only peasants repair them. Select any building except the Keep to demolish it.

| Building | Cost | Health | Needs Keep tier | Purpose |
|---|---|---|---|---|
| Crown Keep | — | 2400 | 1 | Heart of the realm. Tax collectors bring all your gold here. It raises no tax of its own and has no archers, so guard it well. If it falls, the realm falls. |
| Sellsword Hall | 220 | 700 | 1 | Hires Sellswords: tough melee fighters who stand their ground. |
| Hexwright Spire | 320 | 550 | 2 | Hires Hexwrights: fragile casters whose hex bolts burst on impact. |
| Thieves' Guild | 240 | 520 | 1 | A crooked, shuttered townhouse behind a coin-purse sign. Hires Thieves: greedy rogues who stab with daggers up close and snipe with crossbows from afar. |
| Pathfinder Lodge | 220 | 600 | 1 | Hires Pathfinders: fast archers who love scouting unknown land. |
| Temple of the Moon | 280 | 600 | 2 | Hires Tidecallers: water mages whose waves splash and who heal a little. |
| Star Observatory | 340 | 550 | 3 | Star temple. Hires Starseers: long-range star mages who call down comets. |
| Hall of the Mountain | 260 | 900 | 2 | Earth temple. Hires Stonewardens: slow, armored hammer-wielders who hold the line. |
| Sacred Grove | 260 | 600 | 2 | Forest temple. Hires Grovekeepers: shapeshifting druids who heal and sling thorns at range, turn into a bear when foes close in, and keep a few spirit wolves at their side. |
| Ossuary of the Last Rite | 320 | 650 | 3 | Death temple. Hires Gravebinders: necromancers who raise skeletons from fallen monsters and rot, weaken and slow their foes with afflictions. |
| Drowned Chapel | 280 | 700 | 2 | Shrine to the Sleeper below. Hires Deepcallers: tentacled brutes who mutate themselves and their allies. |
| Spire of the Outer Dark | 320 | 550 | 2 | Shrine to what waits beyond the stars. Hires Voidseers: casters of madness and rifts. |
| Court of the Pallid King | 340 | 600 | 3 | Tattered court of a masked king. Hires Pallid Masks: fast, cruel duelists. |
| Temple of the Sun | 280 | 650 | 2 | Sun temple. Hires Sun Friars: healers who mend heroes around them with sunlight. |
| Marketplace | 180 | 500 | 1 | Sells consumables: tonics, rations, throwing knives and more. Research new goods and upgrade its tier to unlock better ones. |
| Blacksmith | 260 | 600 | 1 | Forges weapons, armor and shields for heroes. Research new gear and upgrade its tier to unlock better pieces. |
| Magic Store | 300 | 450 | 2 | Sells enchanted rings: magic resistance, stat boosts and rings with spells. Heroes wear up to two. |
| Guild Hall | 300 | 800 | 2 | Where heroes band together into parties of up to 4 that meet here, set out under a leader and split up again in town. See [Parties and the Guild Hall](#parties-and-the-guild-hall). |
| Shrine of Renewal | 350 | 500 | 3 | Heroes and townsfolk near the shrine heal 3% of their health every second. |
| Watchtower | 150 | 450 | 1 | Houses 2 guards who patrol around it. It only shoots at monsters once you pay to post archers in it. Each watchtower you own makes the next one 50% dearer. |
| House | — | 220 | — | Townsfolk move in as the realm grows. Houses pay most of your taxes. |

**Guild pricing.** Each guild hall you own makes every *other* guild type 20% more expensive and another guild *of the same type* 40% more expensive (of base cost, rounded to 10). Demolishing a guild lowers prices again. Each guild houses at most 4 heroes.

**Watchtowers.** Each Watchtower you own makes the next one 50% more expensive (150, 230, 300, ...). Every finished tower houses 2 guards who patrol within about 130 px and chase monsters within about 280 px of it; they respawn 60 s after dying while the tower stands. **A tower does not shoot** until you pay 120 gold to post archers in it, which peasants then build (20 crew-seconds). Armed towers fire a 9 damage bolt every 1.1 s at monsters within 190 px.

**The Crown Keep** has 2400 health, 50% armor and 35% magic resist, and **does not shoot**. Each Keep tier adds 800 health.

**Shrine of Renewal** heals heroes, guards, peasants and collectors within 150 px for 3% of their health per second.

**Upgrades show on the map.** The Keep, shops and armed Watchtowers change appearance at each tier.

**Upgrades are work orders.** Shop tiers, Keep tiers and tower archers are paid up front, then peasants build them on site. Up to 3 peasants work at once; the building shows scaffolding and a progress bar, and its panel shows progress and whether peasants are at work. If the building is destroyed mid-upgrade, the gold is lost.

| Upgrade | Cost | Work (crew-seconds) |
|---|---|---|
| Keep tier 2 | 500 | 80 |
| Keep tier 3 | 1000 | 120 |
| Shop tier 2 | 300 | 45 |
| Shop tier 3 | 600 | 70 |
| Watchtower archers | 120 | 20 |

## Keep tiers, peasants and guards

Peasants and town guards are free, never touch gold, and respawn on a timer (guards 60 s, peasants 40 s).

| Keep tier | Keep guards | Peasants | Unlocks |
|---|---|---|---|
| 1 | 2 | 2 | Sellsword Hall, Pathfinder Lodge, Thieves' Guild, Blacksmith, Marketplace, Watchtower; tier 1 shop items |
| 2 | 3 | 3 | Hexwright Spire, your faith's first two temples, Magic Store; tier 2 shop upgrades |
| 3 | 4 | 4 | Shrine of Renewal, your faith's third temple; tier 3 shop upgrades |

- **Peasants** pick the nearest job with the fewest workers: construction and upgrades first, then repairs (badly damaged buildings first). Repair rate is 14 + 8 × Keep tier health per second per peasant. They ignore monsters and keep working.
- **Keep guards** have 80 + 30 × (tier − 1) health. Their ground is the town: anywhere within 110 px of a house or the Keep. They engage visible monsters inside that ground (spotted within 300 px of the guard) and give up the chase once the monster is more than 170 px from every house and the Keep, so they cover the whole town as it grows but never run far out.
- **Patrols.** When not fighting, Keep guards patrol. The town is split into one slice per guard by direction from the Keep, and each guard walks house to house through its slice and back again, pausing 1.5–4 s at each to look around. About one stop in eight is a check-in at the Keep instead.
- Keep guards hit for 6 × (1 + 0.2 × (tier − 1)) and have 20% + 5% per tier armor. They are meant to buy time, not to win fights.
- **Watchtower guards.** Each standing watchtower houses **2 guards** of its own who patrol around it, on top of the Keep's guards. Fallen guards are replaced after 60 s and keep their post. If a tower is destroyed, its guards join the Keep only if the Keep is short of guards; otherwise they leave town. The tower only shoots once you pay to post archers in it.

## Heroes

You cannot command heroes. Recruit them from a finished guild hall (select the hall). A recruit **trains for 20 seconds** before stepping out. Each hall holds 4 heroes.

| Class | Hall | Recruit cost | Role | Damage | Base health | Base damage | Attack every | Range | Speed | Armor | Magic resist | Primary stats | Nerve |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Sellsword | Sellsword Hall | 120 | Melee fighter | Physical | 150 | 12 | 0.9 s | Melee | 62 | 25% | 5% | STR, CON | 0.9 |
| Hexwright | Hexwright Spire | 170 | Fragile caster, splash hexes | Magic | 72 | 20 | 1.5 s | 150 | 54 | 5% | 25% | INT, WIS | 0.25 |
| Pathfinder | Pathfinder Lodge | 130 | Fast archer and scout | Physical | 95 | 10 | 0.85 s | 170 | 80 | 10% | 10% | DEX, CON | 0.45 |
| Tidecaller | Temple of the Moon | 160 | Water caster, splash and light healing (Star Gods) | Magic | 95 | 13 | 1.3 s | 140 | 60 | 10% | 25% | WIS, INT | 0.4 |
| Starseer | Star Observatory | 190 | Long-range star caster (Star Gods) | Magic | 70 | 18 | 1.6 s | 190 | 56 | 5% | 30% | INT, WIS | 0.3 |
| Stonewarden | Hall of the Mountain | 150 | Armored hammer tank (Earth Gods) | Physical | 190 | 11 | 1.2 s | Melee | 50 | 40% | 10% | STR, CON | 1 |
| Grovekeeper | Sacred Grove | 150 | Druid: thorns and healing (Earth Gods) | Magic | 100 | 11 | 1.2 s | 130 | 64 | 10% | 20% | WIS, STR | 0.5 |
| Gravebinder | Ossuary of the Last Rite | 180 | Necromancer, splash and life drain (Earth Gods) | Magic | 80 | 16 | 1.4 s | 140 | 56 | 5% | 30% | INT, CHA | 0.35 |
| Deepcaller | Drowned Chapel | 170 | Tentacled brute (Forgotten Ones) | Physical | 170 | 13 | 1.1 s | Melee | 55 | 30% | 15% | STR, CON | 1.1 |
| Voidseer | Spire of the Outer Dark | 200 | Madness caster, big splash (Forgotten Ones) | Magic | 75 | 19 | 1.5 s | 160 | 54 | 5% | 35% | INT, WIS | 0.2 |
| Thief | Thieves' Guild | 150 | Dagger and crossbow rogue, backstabs | Physical | 105 | 13 | 0.8 s | Melee | 74 | 12% | 12% | DEX, STR | 0.45 |
| Pallid Mask | Court of the Pallid King | 180 | Fast masked duelist (Forgotten Ones) | Physical | 105 | 14 | 0.75 s | Melee | 72 | 15% | 20% | DEX, CHA | 0.6 |
| Sun Friar | Temple of the Sun | 150 | Healer and melee (Star Gods) | Magic | 115 | 7 | 1 s | Melee | 58 | 15% | 30% | WIS, STR | 0.55 |

### Ability scores (D&D style rolls, custom scaling)

- On hire, six scores are rolled as **4d6, drop the lowest** (3–18 each), sorted from best to worst, and dealt down the class's priority order. Neighbouring stats have a 20% chance to swap, so no two heroes are alike but each still fits its class.
- Priority orders: Sellsword: STR > CON > DEX > WIS > CHA > INT; Hexwright: INT > DEX > CON > WIS > CHA > STR; Pathfinder: DEX > WIS > CON > STR > INT > CHA; Tidecaller: WIS > INT > CON > DEX > CHA > STR; Starseer: INT > WIS > DEX > CHA > CON > STR; Stonewarden: STR > CON > WIS > DEX > CHA > INT; Grovekeeper: WIS > CON > DEX > INT > CHA > STR; Gravebinder: INT > CON > WIS > DEX > CHA > STR; Deepcaller: STR > CON > WIS > INT > DEX > CHA; Voidseer: INT > WIS > CHA > DEX > CON > STR; Thief: DEX > CHA > INT > CON > STR > WIS; Pallid Mask: DEX > CHA > STR > CON > INT > WIS; Sun Friar: WIS > CON > STR > CHA > INT > DEX.
- **Primary stats:** every class has two primary stats, the two its level 10 paths are weighted on. The first one listed is the class's **main stat**, which drives damage.
- **Levelling:** each level gives **3 points**: 1 in one of the class's two primary stats (picked at random) and 2 in random stats. Experience needed for the next level is 20 + 20 × level + 4 × level².
- **Scaling** is custom and linear. Each stat's modifier is (score − 10), including item bonuses:

| Stat | Effect |
|---|---|
| Main stat (STR / INT / DEX / WIS) | +5% damage per point (healing for Friars uses WIS at +4% per point) |
| CON | +4% max health per point; +1.2% nerve per point |
| DEX | 1.5% faster attacks per point (capped); +1% move speed per point (capped) |
| INT | Better at judging danger: flee decisions use 0.75 + 5% per point of INT |
| WIS | +0.8% nerve per point; Friar healing +4% per point |
| CHA | 2% shop discount per point (up to 50%); +0.8% nerve per point |

- Health also grows 8% per level, damage 4% per level, Friar healing 6% per level.

### Behaviour

Heroes act entirely on their own. See [Hero AI](#hero-ai) for exactly how they decide what to do.

### Minions, beast forms and afflictions

**Minions.** Grovekeepers and Gravebinders keep minions that **last until their summoner dies**. Minions follow their summoner, attack its foe (or the nearest monster within 150 px), and wait beside its guild while it rests indoors. Kills by minions count for their summoner. Each summoner has a **minion limit**:

- **Gravebinder:** 1 + 1 per 4 levels, +2 for Bonecaller, + skills (at most 9).
- **Grovekeeper:** 1 + 1 per 10 levels, +2 for Packcaller, + skills (at most 7).

| Summoner | How it gets minions | Minion | Health | Damage |
|---|---|---|---|---|
| Grovekeeper | Calls one every 20 s while fighting, if under its limit | Spirit Wolf | 40 + 7/level | 4 + 1.1/level |
| Packcaller | same | Dire Wolf, or a Treant (35% armor, slow) | 70 + 10/level / 140 + 16/level | 6 + 1.6/level / 5 + 1.2/level |
| Gravebinder | **Only from corpses**: every 2.5 s, if under its limit, it raises the nearest monster corpse within 230 px (corpses last 30 s) | Raised Skeleton | 35 + 6/level | 4 + 1.1/level |
| Bonecaller | same, but the corpse decides the minion | Skeleton Archer from ranged monsters; Bone Knight (45% armor) from big ones; otherwise a Skeleton | 28 + 5/level / 80 + 11/level | 4 + 1.2/level / 5 + 1.3/level |

**Beast forms (Grovekeeper).** When a monster comes within 80 px (110 for Wildshapers) and the druid is above 25% health, it shifts into **bear form**: melee range, +30% damage, 30% less damage taken, and no healing. It changes back 3 seconds after the fight, or when it drops to 25% health. **Wildshapers** fight as a **panther** while above 60% health (+50% damage, 25% faster attacks and movement) and as a horned **dire bear** when hurt. "Beast form power" skills add to the form's damage.

**Afflictions (Gravebinder).** Every hit a Gravebinder lands rots the target, and its curses spread afflictions over an area. Afflicted monsters show colored motes.

| Affliction | Effect | Gravebinder | Plaguebringer |
|---|---|---|---|
| Rot | Damage every second, ignoring armor | 25% of the hit per second for 4 s | 40% per second for 6 s; spreads to monsters within 90 px when the victim dies |
| Wither | The monster deals less damage | 25% chance on hit, −20% | 50% chance, stronger |
| Frailty | The monster takes more damage | curses only | 35% chance on hit, +20% |
| Grave Chill | The monster moves slower | curses only | 35% chance on hit, −25% |

"Affliction strength" skills raise all of these; debuffs are capped at 60%.

### Subclasses

At **level 10** every hero evolves into one of two subclasses, and gets a new look to match. The choice is random, weighted by the square of the two relevant stats. **The game does not tell you the options in advance.**

| Class | Subclass | Leans on | Effect |
|---|---|---|---|
| Sellsword | Blademaster | STR | Hits far harder and faster. |
| Sellsword | Bulwark | CON | Huge health, shrugs off 30% of damage. |
| Hexwright | Stormcaller | INT | Wider, deadlier hex bursts. |
| Hexwright | Runeward | WIS | Warded skin and steadier nerves. |
| Pathfinder | Deadeye | DEX | Longer range, brutal arrows. |
| Pathfinder | Thornwarden | CON | Looses two arrows at once. |
| Tidecaller | Stormtide | INT | Crashing waves hit harder and wider. |
| Tidecaller | Moonwell | WIS | Heals every hero nearby at once. |
| Starseer | Astromancer | INT | Longer range and brighter starfire. |
| Starseer | Starward | WIS | Wrapped in a ward of starlight. |
| Stonewarden | Mountainheart | CON | Huge health, shrugs off 35% of damage. |
| Stonewarden | Quakefist | STR | Earth-shaking blows. |
| Grovekeeper | Packcaller | WIS | Leads a pack: +2 summons, calling dire wolves and treants. |
| Grovekeeper | Wildshaper | STR | Master of beast forms: a dire bear when hurt, a swift panther when healthy. |
| Gravebinder | Bonecaller | CHA | Commands a larger army of the dead: +2 minions, raised as archers and bone knights. |
| Gravebinder | Plaguebringer | INT | Stronger, longer afflictions that spread when a victim dies. |
| Deepcaller | Leviathan Spawn | CON | Massive, barnacled and hard to kill. |
| Deepcaller | Abyssal Maw | STR | Tears foes apart. |
| Voidseer | Outer Herald | INT | Rifts that swallow whole crowds. |
| Voidseer | Mindwarden | WIS | A mind that madness cannot break. |
| Thief | Assassin | STR | Lives for the knife: closes in fast and only reaches for the crossbow when badly hurt or the prey is far away. |
| Thief | Shadowshot | DEX | Crossbow specialist: longer range and heavier bolts, steps back from anything that closes in. |
| Pallid Mask | Masked Duelist | DEX | Faster, deadlier blade work. |
| Pallid Mask | Tattered Saint | CHA | Draped in ragged holy cloth. |
| Sun Friar | Dawnkeeper | WIS | Heals every hero nearby at once. |
| Sun Friar | Battle Friar | STR | Swings a heavy lantern-mace. |

## Class guide

What each class and subclass is like to own. Every class has a **signature mechanic** no other class shares, and its level-up skills build on it (for example, Sellswords learn skills that raise their Momentum cap, and Starseers learn skills that strengthen their falling stars). The signature is also shown in each hero's panel. Every hero picks its subclass at level 10, weighted by the two subclasses' key stats, and the game doesn't tell you which one in advance.

### Sellsword

*Sellsword Hall · Open to every faith*

A hired blade in plate and a plumed helm, with a broadsword and a round shield. The Sellsword is the backbone of any early town: sturdy, brave and simple. It walks straight up to monsters and trades blows, holds its ground longer than anyone else of its tier, and rarely runs. It is a melee fighter with no tricks, so it suffers against swarms and ranged foes it can't reach, but it is the most reliable bounty hunter for anything with a body to hit. Its main stat is STR.

**Signature: Momentum.** Each kill adds a Momentum stack: +6% damage and 4% faster attacks per stack (up to 5). Stacks fade 8 seconds after the fight.

- **Blademaster:** Swaps the round shield for a two-handed greatsword and fights with reckless speed. Hits much harder and faster, and its skill pool is all about cleaving crowds and finishing blows (Bladestorm, Thousand Cuts, Deathblow). Best for clearing packs and killing big targets fast.
- **Bulwark:** Carries a tower shield and a closed great-helm. Takes much less damage and pulls monsters onto itself (Challenge, Shield Wall, Rally the Line), protecting the heroes around it. Best as the front line that keeps casters alive.

### Hexwright

*Hexwright Spire · Open to every faith (needs Keep tier 2)*

A robed spellcaster in a crooked wide-brimmed hat, with an orb staff and runes orbiting its body. It stays at range and lobs slow hex bolts that splash on impact. Its damage is magical, so it cuts through armored foes, but it is fragile and cowardly: it flees early and dies fast if anything reaches it. It is also the greediest hero and spends a lot in shops. Its main stat is INT.

**Signature: Hex stacks.** Each hex bolt marks its target. The third mark detonates for 120% bonus magic damage to everything within 45 px.

- **Stormcaller:** Calls a storm cloud overhead and channels lightning. Deals more damage over a wider splash, and its skill pool is chain lightning, thunderclaps and storms that hit whole groups.
- **Runeward:** Wraps itself in protective runes. Becomes much tougher and braver, and its skill pool shields and buffs allies (Rune of Warding, Grand Ward) and locks enemies down with rune prisons.

### Pathfinder

*Pathfinder Lodge · Open to every faith*

A lean archer in a green hooded cloak, with a longbow and a quiver. It is fast, shoots from long range and is the best scout in the game: when idle it explores the fog, finds lairs and reveals the map. It is fragile up close but kites well. Its main stat is DEX.

**Signature: Hunter's Mark.** Marks whatever it is fighting. Marked monsters take +20% damage from every hero and minion for 6 seconds.

- **Deadeye:** A sniper with a red headband and a huge bow. Gets more range and much bigger hits, and its skill pool is headshots, explosive arrows and the Killshot finisher. Best at killing single dangerous targets from safety.
- **Thornwarden:** A woodland ranger crowned with leaves and wrapped in vines. Tougher, braver and fires a second arrow at a nearby foe. Its skill pool mixes thorn volleys, snares and protective thickets.

### Sun Friar

*Temple of the Sun · The Star Gods (Keep tier 2)*

A tonsured friar in a cream habit with a sun disc behind its head and a sun lantern on a pole. It is the Star Gods' healer: every 2.2 seconds it heals the most injured hero within 140 px, and it fights in melee with its lantern when it has to. It has good magic resist and stays near the other heroes. Its main stat is WIS.

**Signature: Radiance.** Burns undead and ash wraiths within 90 px every second, on top of its healing.

- **Dawnkeeper:** Crowned with a halo and radiating light. Heals every hurt hero nearby at once, and its skill pool is big group heals (Sunrise, Eternal Day) and Resurrection, which saves an ally about to fall.
- **Battle Friar:** Puts on a helm and pauldrons and takes up a flanged mace. Hits much harder and is far tougher. Its skill pool is holy smites, solar flares and zeal buffs for the heroes around it.

### Tidecaller

*Temple of the Moon · The Star Gods (Keep tier 2)*

A hooded water mage of the Moon, with a trident, dripping robes and a crescent emblem. It throws bolts of water that splash on impact and quietly heals nearby heroes as it fights. It is a flexible mid-range support caster: some damage, some healing, and crowd control (Undertow, Whirlpool). Its main stat is WIS.

**Signature: Tides.** Its power ebbs and flows every 10 seconds. At high tide its hits heal nearby heroes for 25% of the damage; at low tide they chill and slow the target.

- **Stormtide:** Wears a crown of seafoam and leans into destruction. Its waves hit harder and splash wider, and its skill pool is tsunamis, hailstorms and the Drowning Deep.
- **Moonwell:** Crowned with a silver halo. Heals every hero nearby at once, and its skill pool is moonlight heals, lunar wards and Eclipse Rite, which saves a falling ally.

### Starseer

*Star Observatory · The Star Gods (Keep tier 3)*

A star-robed astrologer in a tall pointed hat, with a staff of starlight and tiny stars circling it. It has the longest range of any hero and calls down comets and falling stars on distant groups. It is very fragile and timid, so it needs a front line. Its main stat is INT.

**Signature: Starfall.** Every 5th attack calls down a falling star that hits everything within 70 px of the target for 200% damage.

- **Astromancer:** Watched over by a floating star-eye. Gets even more range and damage, and its skill pool is meteors, gravity wells and the Big Bang, the biggest area attack in the game.
- **Starward:** Grows wings of starlight. Becomes much tougher and braver, and its skill pool shields and protects allies (Starlight Ward, Polaris, Celestial Aegis).

### Stonewarden

*Hall of the Mountain · The Earth Gods (Keep tier 2)*

A slow, heavily armored warden in a crested helm, swinging a great stone hammer. It has the most health and armor of any base class and is very brave. It hits hard but slowly and is easy to outrun. It is the Earth Gods' tank. Its main stat is STR.

**Signature: Guardian.** Takes 25% of the damage dealt to any hero within 90 px onto itself.

- **Mountainheart:** Grows stone horns and becomes nearly unbreakable: huge health and 35% less damage taken. Its skill pool is stoneskin, taunts and walls that protect the whole party.
- **Quakefist:** Wreathed in an aura of dust. Attacks faster and much harder, and its skill pool is earth-shaking blows: shockwaves, landslides and Cataclysm.

### Grovekeeper

*Sacred Grove · The Earth Gods (Keep tier 2)*

An antlered druid with a living staff, trailing falling leaves. It is a shapeshifter. At range it throws thorny leaves and heals nearby heroes. When a monster comes within reach it turns into a bear (tougher, takes 30% less damage, fights in melee) and changes back a few seconds after the fight. In combat it also calls Spirit Wolves to its side, up to a small limit; they stay until the druid falls. Its main stat is WIS.

**Signature: Shapeshifting.** Turns into a bear when monsters close in, and keeps a small pack of spirit wolves.

- **Packcaller:** Crowned with green leaves, the leader of a pack. It can keep 2 extra beasts and calls Dire Wolves and Treants instead of Spirit Wolves. Its skill pool buffs and heals the pack (Pack Howl, Hunt Together, Lord of Beasts). Best if you want an army of animals.
- **Wildshaper:** Grows horns and lives in beast form. It shifts sooner and fights as a swift panther (faster attacks and movement, +50% damage) while healthy, and as a horned dire bear when hurt. Its skill pool strengthens its forms and adds savage melee attacks (Rend, Pounce, Rampage). Best as a self-healing melee brawler.

### Gravebinder

*Ossuary of the Last Rite · The Earth Gods (Keep tier 3)*

A skull-masked necromancer with a scythe, circled by souls. It raises skeletons only from corpses: when a monster dies within about 230 px it can turn the body into a minion, up to a limit that grows with level. Its minions serve until it falls. Every hit it lands also afflicts the target with rot (damage over time), and sometimes with wither (weaker attacks). Its curses spread rot, wither, frailty and grave chill over whole groups. Its main stat is INT.

**Signature: Necromancy.** Raises skeletons from corpses and rots, withers, weakens and slows foes with afflictions.

- **Bonecaller:** Wears a bone crown and commands the largest army of the dead: +2 minions, and it raises Skeleton Archers from ranged monsters and Bone Knights from big ones. Its skill pool buffs and grows the army (Command the Dead, Army of the Dead).
- **Plaguebringer:** Surrounded by a green plague aura. Its afflictions are about 30% stronger and last longer. Its hits can also cause frailty and grave chill, and rot jumps to nearby monsters when a victim dies. Its skill pool is all curses (Blight, Pestilence, Black Death).

### Deepcaller

*Drowned Chapel · The Forgotten Ones (Keep tier 2)*

A barnacled, grey-skinned brute with a tentacled face and glowing eyes, raking with claws. It serves the Sleeper below. It is a tough, fearless melee fighter who spreads the gifts of the deep: it **mutates itself and the heroes around it**, growing fins, shells, extra tentacles, glowing lures and more, each with a buff or a new skill. Its main stat is STR.

**Signature: Mutation.** Every 40 seconds it reshapes itself or a nearby ally hero (within 160 px, whoever has the fewest mutations) with a random permanent mutation that changes their body and gives a buff or a new skill. The Deepcaller holds up to 3 mutations itself. It can keep only **2 lasting mutations on allies** in total (both on one ally, or one each on two), and each ally holds at most 2; a slot frees up when that ally dies. Mutations: Barnacle Plates (+12% armor), Extra Tentacle (+15% attack speed), Dorsal Fin (+15% speed), Anglerfish Lure (+12% crit), Chitin Shell (+20% health), Hungry Maw (+12% life steal), Scaled Skin (+12% magic resist), Many Eyes (+10% dodge), Ink Burst (new skill: stunning ink cloud) and Venom Spines (new skill: 3-spine volley). Skills can raise the rate, its own slots and the strength. **Forced Evolution** mutates the Deepcaller and gives every ally nearby a **temporary** mutation for 25 seconds that counts toward no limit. Mutations grow to fit the hero who gets them, in that class's colours and material: steel spikes and riveted shells on a Sellsword, violet arcane growths on a Hexwright, thorny bark and leaf fins on a Grovekeeper, bone ribs and spurs on a Gravebinder, starlit crystal on a Starseer, golden rays on a Sun Friar, and so on. Extra limbs, fins, spines and shells sprout behind the body.

![Mutated heroes](models/mutations.png)

- **Leviathan Spawn:** Grows great horns and becomes a sea monster: huge health and 30% less damage taken. Its own body takes one extra mutation (4 in all). Its skill pool is coils, regrowth and Kraken Form.
- **Abyssal Maw:** Grows a third eye and a hunger. Attacks faster and much harder, and the mutations it gives allies are 25% stronger. Its skill pool is rending bites, feeding frenzies and Swallow Whole.

### Voidseer

*Spire of the Outer Dark · The Forgotten Ones (Keep tier 2)*

A shadow-robed seer whose hood hides many violet eyes, holding a floating orb of the void. It hurls rifts that splash widely and drives monsters mad (Madness stuns). It is fragile and cowardly but deals some of the highest area damage in the game. Its main stat is INT.

**Signature: Madness.** Its hits have a 12% chance to drive a monster mad for 4 seconds, making it attack other monsters.

- **Outer Herald:** A great eye opens above it. Its rifts hit harder and swallow bigger crowds, and its skill pool is star rifts, void tendrils and The Stars Are Right.
- **Mindwarden:** Crowned with a violet halo. Becomes much tougher and braver, and its skill pool shields allies' minds (Mind Shield, Thoughtwall) and calms the wounded.

### Thief

*Thieves' Guild · None (available from the start)*

A hooded rogue in a dark cowl and scarf, with twin daggers on its belt and a hand crossbow. It switches weapons as the fight changes: it shoots monsters from range with the crossbow and pulls its daggers when something closes within about 60 px. Dagger hits on a monster that is busy fighting someone else are backstabs. It is quick, fairly fragile and the greediest class after the Pallid Mask: it loves gold and pockets extra loot from every kill. Its main stat is DEX.

**Signature: Backstab.** Dagger hits on a monster that is fighting someone else deal +60% damage (skills raise this). Every kill pockets 2 to 6 gold of extra loot. Its Vanish skill makes every monster fighting it lose track of it for 3 seconds, hidden in smoke, and turns its next dagger strike into a double backstab.

- **Assassin:** Wears a blood-red scarf and has red-glinting eyes. A melee specialist: much harder dagger hits and faster attacks. It only reaches for the crossbow when badly hurt or when its prey is far away. Its skill pool is bleeding and executing strikes (Garrote, Throat Slit, Assassinate).
- **Shadowshot:** Wears a wide feathered hat and a quiver of bolts. A crossbow specialist: 40 px more range, heavier and faster bolts, and it steps back from monsters that close in on it. It only draws a dagger point-blank. Its skill pool is volleys and crippling shots (Repeating Crossbow, Hail of Bolts, Ballista Bolt).

### Pallid Mask

*Court of the Pallid King · The Forgotten Ones (Keep tier 3)*

A swift duelist in tattered yellow robes and a pale expressionless mask, with a slender blade. It serves the Pallid King. It is the fastest melee hero, with quick attacks, dodges and cruel critical hits, but it is the greediest of all. Its main stat is DEX.

**Signature: Execution.** Instantly kills any monster it hits below 12% health, and each execution gives it a burst of speed.

- **Masked Duelist:** Wears a golden crown. Attacks faster and harder, and its skill pool is lunges, feints, perfect form and Coup de Grace.
- **Tattered Saint:** Grows wings of pale cloth. Becomes tougher and braver, and its skill pool heals and shelters allies (Rag Blessing, Pallid Sanctuary, Last Rites).


## Faiths

When the Keep reaches **tier 2** the game pauses and you choose one of three faiths (you can also choose later from the Keep's panel). **The choice is permanent.** Each faith unlocks its own three temples: two at Keep tier 2 and the third at Keep tier 3. Temples are guilds: they hire that faith's heroes and count toward the rising guild prices. The Sellsword Hall, Hexwright Spire and Pathfinder Lodge are open to every faith.

| Faith | Theme | Temples (Keep tier) | Heroes |
|---|---|---|---|
| **The Star Gods** | Sun, Moon and Stars. Healing light, tidal magic and long-range starfire. | Temple of the Sun (2), Temple of the Moon (2), Star Observatory (3) | Sun Friar, Tidecaller, Starseer |
| **The Earth Gods** | Stone, Forest and Death. Unbreakable wardens, druids and necromancers. | Hall of the Mountain (2), Sacred Grove (2), Ossuary of the Last Rite (3) | Stonewarden, Grovekeeper, Gravebinder |
| **The Forgotten Ones** | The Sleeper Below, the Outer Dark and the Pallid King. Horrors that grant terrible power. | Drowned Chapel (2), Spire of the Outer Dark (2), Court of the Pallid King (3) | Deepcaller, Voidseer, Pallid Mask |

**Your town changes with your faith.** Once you choose, every non-temple building is recoloured in the pantheon's palette and gets its own ornament (temples keep their own look):

| Building | The Star Gods | The Earth Gods | The Forgotten Ones |
|---|---|---|---|
| Crown Keep | Blazing sun over the keep, gold stars on the towers, white banners | Ivy draping every wall, an oak beside the walls, green banners | Two giant tentacles gripping the towers, an eye over the gate and a great eye above |
| Sellsword Hall | Sun shield on the gable, gold and blue banners | Boar skull with tusks on the gable, ivy on the walls | Eye sigil on the gable, hanging chains, a tentacle at the door |
| Pathfinder Lodge | Crescent moon and stars over the roof, a star lantern | An oak growing beside it, toadstools, a mossy roof | Bone and violet fetishes, a tentacle at the corner, a watching eye |
| Hexwright Spire | Crescent moon and orbiting stars at the tip | Roots gripping the base, a vine climbing the tower | A crackling void rift with an eye at the tip, a tentacle at the base |
| Marketplace | Blue and gold awning, strings of star lanterns | Green awning, baskets of produce, ivy | Dark awning with eye patterns, ghostly green lanterns |
| Blacksmith | Sun emblem on the chimney, golden star sparks | A ring of mossy standing stones, ivy on the chimney | Violet forge glow, a rune circle, a tentacle from the chimney |
| Magic Store | Orbiting stars and a crescent moon | Planters of glowing mushrooms, vines over the dome | A floating tome with an eye, a rune circle |
| Watchtower | A golden beacon fire on top | A vine spiralling up, a bird's nest on top | A giant eye on top, a tentacle wrapped around it |
| Shrine and Bastion | A sun disc and a gold banner | Ivy and an oak | A watching eye and a tentacle |
| Houses | Blue roofs, gold star finials, moon windows | Sod roofs with flowers, ivy, toadstools | Dark roofs, glowing eye windows, a tentacle by the door |

![Every building under each faith](models/faith-buildings.png)

![The town with no faith, and under each faith](models/faith-towns.png)

## Hero AI

You never give heroes orders. Each hero re-thinks every 1.2–2 seconds (so it commits to a plan instead of flip-flopping) and works through the list below **in priority order**, taking the first thing that applies. Every rule is driven by the hero's stats, class, level, gear and health, so two heroes of the same class can behave very differently.

### Strength in numbers

Heroes count the allies around them: every other hero within 160 px counts as 1 (more or less, depending on how much they like each other; see [Hero relationships](#hero-relationships)) and every Keep or tower guard as 0.5, up to 4. Each ally makes the hero feel 25% stronger (up to double) when it decides whether to flee from a monster, whether a lair or a monster is worth attacking, and whether a monster bounty is worth taking. With allies within 120 px it also holds its ground longer before retreating (4% less health needed per ally, up to 3), and when it weighs a potion it counts allies within 140 px as helping it kill (+60% damage per ally). A lone hero is cautious; a group of four will charge things none of them would face alone.

They count enemy numbers the same way. When a hero sizes up a monster (to fight or flee, take its bounty, or hunt it), it adds the threat of every other visible monster within 150 px of that monster at 85% each, all scaled by their remaining health. A lone gnarling looks easy; the same gnarling with four friends behind it does not. When judging a lair, a hero counts every monster within 200 px of it: the lair's own guards in full and other monsters (roamers from elsewhere, wanderers) at 85%. In a fight, monsters within 110 px that haven't joined in yet count at half weight towards the damage the hero expects to take.

### Defending the town

Heroes fight harder for their own town. A hero is on **home ground** within 380 px of the Keep (full strength) or within 160 px of the edge of any other standing building (70%). On home ground the Keep counts as 1 more ally, each watchtower or Bastion as 0.5 and every other building as 0.15 (buildings add at most 1.5 in all), and the ally cap rises from 4 to 6.

When a hero weighs a monster that is in the town (near the Keep or a building), or a raider while the hero itself is on home ground, the flee test changes:

- Danger is cut by up to 40% (walls, guards and friends at its back).
- Nerve gets up to +0.35 on top (+0.53 for a Dutiful hero, +0.18 for a Craven one).
- Once the hero decides to stand, it holds for 20 seconds instead of re-weighing the odds every few seconds. Only a hopeless fight (flee score 0.9 or more) breaks it. Being badly hurt still sends it home to heal as usual.

Heroes rushing in from outside the walls to meet monsters already in the town get the same courage. Green heroes facing a big raid still run sometimes.

In a headless test (60 raids of each kind on all four maps, 6 heroes of levels 1 to 4 in a town with four guild halls), the share of heroes in town that fled at least once went from 77% to 30% against a gnarling warband of 7 with its Warchief, from 64% to 18% against two Bog Hulks, from 40% to 8% against 7 imps and from 15% to 2% against 3 risen dead. Level 1 to 2 heroes still fled the warband about half the time.

Each hero also has a hidden personality; see [Hidden personalities](#hidden-personalities).

### Key numbers behind every decision

| Value | Formula | What raises it |
|---|---|---|
| **Power** (how strong the hero thinks it is) | level × (1 + 2.5% per point of main stat + CON above 10) × (1 + 5% per tier of each equipped item) × 1.3 after evolving | Levels, main stat, CON, better gear, subclass |
| **Nerve** (courage) | class nerve + 1.2% per CON point + 0.8% per WIS point + 0.8% per CHA point above 10, + subclass and skill bonuses, capped 0–1.3 | High CON/WIS/CHA, Bulwark/Runeward/Thornwarden/Battle Friar, Last Stand, Bravery Draught |
| **Judgment** (how well it reads danger) | 0.75 + 5% per INT point above 10 (minimum 0.3) | INT |
| **Greed** | class value: "+', '.join(f"{h['n']} {h['greed']}" for h in sorted(HC.values(),key=lambda h:-h['greed']))+" | Class only |
| **Alert radius** | 90 + 110 × nerve pixels | Nerve |

Class nerve: "+', '.join(f"{h['n']} {h['brave']}" for h in sorted(HC.values(),key=lambda h:-h['brave']))+".

### The decision list

1. **Resting.** A hero inside its guild hall heals 12% of max health per second and only comes out at full health.
2. **Fleeing in fear.** A frightened hero runs away from the threat (drifting toward the Keep) for 4–7 seconds, or until it is 300 px away.
3. **Retreating to heal.** If health drops below **45% − 25% × nerve** (about 22% for a fearless Sellsword, about 39% for a skittish Hexwright), the hero drops everything and walks home. **Sellswords and Stonewardens** are also cautious below **30% health**: each second they have a 40% chance to decide to fall back, and once they decide they stick with it until healed. While falling back they raise their guard and take 35% less damage. It goes inside the guild hall (or the Keep if its hall is gone or unfinished) and pays a 5 gold fee into the hall's coffer.
4. **Healing.** Healer classes (Sun Friar, Tidecaller, Grovekeeper) heal the most injured hero within 140 px (below 92% health) every 2.2 seconds. Dawnkeepers and Moonwells heal everyone nearby at once. Grovekeepers don't heal while in beast form.
5. **Second thoughts mid-fight.** While fighting a monster, there is a 12% chance on each think to re-check whether to flee (see the flee test below).
6. **Threats nearby.** The hero targets the closest visible monster within its alert radius. If there is none, it looks for monsters raiding the town (near any building) within 420 + 300 × nerve px. Before engaging a **new** foe it runs the flee test.
7. **Its current bounty.** A hero that has accepted a bounty walks to the target (or the scouting spot) and attacks once it is within alert radius + 60 px.
8. **Choosing a bounty.** It scores every posted bounty and takes the best one if it scores above 26 (formula below).
9. **Shopping.** If it can afford an upgrade it wants (keeping 5 gold in reserve), it walks to the nearest shop that sells it.
10. **Lairs and hunting.** With a 50% chance it sizes up every lair it has seen within 450 + 120 × level px: the lair's own threat (less when it is damaged) plus the threat of every monster guarding it within 220 px. If its power (scaled by courage) beats that, it marches on the most worthwhile one and tears it down, so lightly guarded lairs get cleared at any level. Otherwise, with a 35% chance, it goes after a visible monster it thinks it can beat (threat ≤ 1.1 × power) within 260 + 90 × level px. Indestructible spawners are ignored.
11. **Scouting.** Pathfinders, 70% of the time, head for a random unexplored spot up to 700 px away.
12. **Patrolling.** Otherwise it usually (40% plus up to 25% for courage) heads out past the town edge, 320 to 520 + 90 × level px from the Keep (braver heroes go further), steering clear of lairs it can't handle. The rest of the time it wanders around a random building, ranging farther as it levels (170 + 60 × level px).

Once engaged, a hero walks into range and attacks on its cooldown, using its active skills whenever their cooldowns are ready and their conditions are met. A target that dies or gets more than 420 px away is dropped.

### The flee test

Danger = (foe threat × foe's health %) ÷ hero power.

Flee score = danger × judgment × 0.9 + (fraction of health missing) × 0.7 − nerve.

If the score is above 0.15, the hero flees with probability equal to the score (capped at 90%). So:

- **Smart heroes (high INT) weigh danger more heavily** and run sooner, which is why Hexwrights often run even from fights they could win.
- **Brave heroes (high nerve) subtract more**, so Sellswords and Bulwarks hold their ground.
- **Hurt heroes are more likely to run**, and wounded foes look less scary.
- A hero carrying a **Bravery Draught** drinks it instead of fleeing, and fights on with +20% damage for 10 seconds.
- Against monsters in the town, heroes see less danger, get extra nerve and hold once they choose to stand; see [Defending the town](#defending-the-town).

### How heroes score bounties

Score = reward × greed ÷ (1 + distance ÷ 500).

- **Bounty on a target:** the hero refuses outright if its power is below threat × (1.25 − 0.7 × nerve) × (0.6 + 0.4 × judgment). Otherwise the score is multiplied by min(1, power ÷ threat) × (0.7 + 0.4 × nerve) × (0.5 + (1 − the target's armor, or magic resist for magic users)). Heroes prefer targets their damage type is good against.
- **Scouting bounty** on unexplored land: Pathfinders score it 60% higher.
- Raising the reward, posting closer to heroes, and posting on targets that are weak to a class's damage all attract more takers. Greedy Hexwrights chase gold hardest; Friars care least.

### Shopping

The hero picks the single most valuable thing it can afford from researched items in open shops:

- **Weapon, armor or off-hand:** only if it is a higher tier than what it has (valued at 1.2 × price).
- **Rings:** fills empty ring slots first, then replaces its cheapest ring with a pricier one.
- **Consumables:** carries up to 2 of each; healing tonics are valued most highly.
- CHA lowers prices by 2% per point above 10 (up to 50% off).

### Using consumables (automatic)

| Item | When it is used |
|---|---|
| Healing Tonic / Greater Tonic | In a fight and missing over 25% health. The hero runs the potion check below, trying the cheaper tonic first. |
| Trail Rations | Out of combat and below 70% health |
| Throwing Knives / Fire Flask | In a fight, about 60% chance per second when the foe is in reach |
| Giant's Brew | Potion check with +50% damage; against a lair, when smashing it would take over 8 seconds |
| Haste Potion | Potion check with attacks 35% faster |

**Potion check.** Twice a second in a fight, a hero estimates its odds: how long it would last (its health against the damage per second of every monster on it) divided by how long it needs to kill them (their health against its damage per second). It then asks three questions:

- **Can I win without the potion?** If yes, it keeps the potion.
- **Can I win only with it?** If yes, it drinks.
- **Will I lose even with it?** Then it doesn't waste the potion.

At the start of each fight the hero forms one gut read, which is off by a random factor. The higher its INT, the smaller the error (about ±55% at average INT, down to ±12% at best). Even the smartest hero can misjudge.
| Bravery Draught | Instead of fleeing |
| Elixir of Life | On death: revives once at 50% health |

### Levelling and growth

Experience comes from kills (scaled by the monster's level), destroying spawners, Friar heals, and fighting itself: every attack on a monster or lair gives 0.5 XP. **Kill XP is shared** between the killer and every hero within 200 px of the kill. The total stays the monster's XP, and the killer's share is 1.5 times a helper's (two heroes on a 20 XP monster get 12 and 8). When a Keep guard, a watchtower or the Keep itself makes the kill, the heroes within 200 px split the XP evenly, so heroes fighting beside the town's defenders still learn from the fight. Each level gives 3 stat points (1 in a primary stat, 2 random), a full heal, and every few levels a new skill, so heroes get braver, stronger and better at judging fights as they grow.


## Hidden personalities

Every hero is hired with one of ten personalities, picked at random, on top of its class. The game never shows it: you have to work it out from how the hero behaves. Class still decides most things (base courage, greed, range and so on); a personality only nudges a few of the decisions below by a set amount.

The numbers it can change:

- **Flee score**: a hero flees from a monster when (danger x smartness x 0.9 + how hurt it is x 0.7 - courage) is above 0.15. Personality adds to or takes from that score.
- **Retreat point**: a hero runs home to heal below 45% - 25% x courage of its health. Personality moves that point up or down.
- **Hunting chance**: each time it thinks, a hero has a 50% chance to size up lairs and a 35% chance to look for a monster to hunt. Personality multiplies both.
- **Fight range**: how close a monster has to be before the hero engages, normally 90 + 110 x courage px.
- **Bounty value**: how much a bounty is worth to it. Personality can change all bounties, only monster bounties, or only scouting bounties, and can raise the minimum a bounty must be worth.
- **Shopping**: how much of its gold it is willing to spend, and how many of each potion it carries (normally 2).
- **Potion timing**: a hero drinks when it thinks it would lose without the potion (odds below 1). Personality moves that line.

| Personality | What it changes |
|---|---|
| **Reckless** | Flee score -0.10, retreats 5% of health later, hunts 40% more often, engages from 15% further away, drinks potions later (only when its odds drop below 0.85). |
| **Craven** | Flee score +0.10, gets only half the extra nerve when defending the town, retreats 6% of health earlier, hunts 40% less often, engages only when monsters are 10% closer, values monster bounties 20% less. |
| **Greedy** | Values every bounty 30% more and scouting bounties a further 15% more. Keeps a cash reserve: only buys an item costing 70% of its gold or less. |
| **Dutiful** | Rushes to defend the town from 50% further away (420 + 300 x courage px becomes 1.5 times that), gets 50% more extra nerve when defending the town, values bounties 15% less, retreats 3% of health later. |
| **Glory-seeker** | Values monster bounties 30% more and scouting bounties 30% less, hunts 30% more often, flee score -0.05. |
| **Wanderer** | 20% extra chance to explore unseen land each time it is idle (any class), 20% more likely to patrol out of town, values scouting bounties 30% more, hunts 10% more often. |
| **Spendthrift** | Carries up to 3 of each potion instead of 2, values bounties 10% more. |
| **Prudent** | Drinks potions early (as soon as its odds drop below 1.3), retreats 4% of health earlier, flee score +0.04, values monster bounties 10% less. |
| **Companion** | Joins any fight a hero within 280 px is in, unless it rates that hero below −20 or would flee from that monster, wanders near other heroes 60% of the time, flee score -0.04. |
| **Idler** | Thinks 25% more slowly, only takes bounties worth 40% more than usual, values bounties 10% less, hunts 30% less often, patrols out of town 20% less, and keeps its walks closer (60% of the usual distance). |


## Hero relationships

Every hero keeps a hidden score from **−100 to 100** for each other hero it has met. Scores are one-sided: Hale can like Wren while Wren can't stand Hale. You can see where a hero stands on its Overview tab, which lists its closest **Friends** and worst **Rivals** in words (close friend, friend, on good terms, neutral, dislikes, rival, bitter enemy).

### First impressions

The first time two heroes are near each other, each forms an opinion: a random roll from −40 to +30, plus 10 if they belong to the same guild hall, plus 5 if they share a class, plus 1.5 per point of the other hero's CHA above 10, plus a nudge for how their personalities fit (below).

### What changes a score

| Event | Change |
|---|---|
| Idle talk: two heroes within 160 px, out of combat, chat about 12% of seconds | Each side: personality fit × 2, plus a random −2.5 to +2.5 |
| Fighting the same monster when one of them kills it | +2 both ways (a Greedy or Glory-seeker who lost the kill instead feels −3 towards the killer) |
| A hero kills the monster that was attacking you | +5 towards your rescuer |
| Sharing the spoils of a destroyed lair | +4 both ways |
| Being healed by a Friar, Tidecaller or Grovekeeper | +1.5 towards the healer per heal (the healer gains +0.3) |
| Someone else claims a bounty you had taken | −5 towards them (−10 if you are Greedy or a Glory-seeker) |
| An ally runs away from a monster you were both fighting | −4 towards the deserter (−7 if you are a Companion or Dutiful) |
| Watching someone start a brawl within 160 px | −2 towards the hothead |
| A brawl ends with one side yielding | Winner +15 towards the loser; the loser either gains grudging respect (+25) or sulks (−5), 50/50 |
| A brawl fizzles out | +15 both ways: they got it out of their system |
| A hero kills someone you counted as a friend (30+) in a feud | −40 towards the killer |

**Personality fit.** Some personalities warm to each other over time and some grate. Companions get on with everyone (+2). Clashes (−2 to −3 per chat): Craven and Reckless, two Glory-seekers, two Greedy heroes, Dutiful and Idler, Prudent and Reckless or Spendthrift. Good matches (+1 to +2): two Dutiful, two Wanderers, two Idlers, Craven and Prudent. Most other pairs are neutral and drift at random.

### What a score does

- **Courage.** In the strength-in-numbers count, a nearby hero now counts by how much this hero likes it: **1.25** for a close friend (60+), **1** if liked (15+), **0.6** if neutral, **0** if disliked (−15 or lower), and **−0.25** for a bitter enemy (−50 or lower), who is a worry rather than a help. Guards still count 0.5. This feeds the flee test, the retreat point, potion decisions and how big a fight a hero will take on.
- **Helping in a fight.** A hero with nothing else to do joins a fight another hero is in within 220 px only if its score for that hero is at least **25**, with a 40% chance plus 1% per point above that, and only if it wouldn't flee from that monster itself. Companions help anyone they rate −20 or better, from 280 px, every time.
- **Healing.** Healers won't heal a hero they rate −50 or lower.
- **Following to hunt.** When a hero takes a monster bounty, marches on a lair or goes hunting, each idle, healthy hero within 240 px that rates it **40+** (Companions: 15+) may tag along: a 35% chance plus about 1% per point above that. A follower sticks with its friend for 25 to 45 seconds, fights whatever the friend fights (unless it would flee from it) and stops following if its opinion drops below 0.
- **Brawls.** A hero out of combat, above 60% health, with no bounty and no monster within 220 px, may pick a fist fight with a hero it rates **−50 or lower** standing within 140 px: a 4% chance per think, plus 0.3% per point below −50. Brawlers trade blows at half damage (armor counts half). A brawl ends when one side **yields** below 35% health, after 8 to 14 seconds, or as soon as a monster comes within 160 px or hits either of them. Each brawler then won't start another for 90 to 150 seconds.
- **Feuds to the death (rare).** Only when the instigator rates the other −75 or lower and the other rates back −50 or lower is there a 12% chance the fight is to the death. A feud lasts up to 25 to 40 seconds and nobody yields. The loser is buried in the Heroes' Graveyard as "Killed by … in a feud" (an Elixir of Life still saves them).

In 64 headless test games (15 minutes each, 10 heroes, all four regions, with no player input), heroes started 44 brawls: 31 ended with someone yielding, 9 were broken up by monsters, 3 fizzled out, and 1 was a feud to the death, which ended in a killing.

## Parties and the Guild Hall

The **Guild Hall** (300 gold, Keep tier 2, 800 health) lets heroes band together into parties of up to **4**. Each finished Guild Hall can hold **2 parties** at a time; once they exist, heroes can still join an open party but can't start a new one. It hires nobody itself; its panel shows how many parties there are out of the limit, and lists every party, its members and leader, and what it is doing. If it is destroyed or demolished, every party breaks up.

### Joining

Every 4 seconds, each hero without a party, out of combat and within 650 px of the Keep, has a chance to look for one: 12% times its **party appetite** (personality × class).

| Personality | Appetite | | Class | Appetite |
|---|---|---|---|---|
| Companion | ×1.6 | | Sun Friar | ×1.3 |
| Dutiful | ×1.25 | | Stonewarden, Tidecaller | ×1.2 |
| Craven | ×1.2 | | Sellsword | ×1.15 |
| Prudent | ×1.1 | | Grovekeeper | ×1.1 |
| Glory-seeker, Spendthrift | ×1 | | Pathfinder, Hexwright, Starseer, Deepcaller | ×0.9 |
| Reckless | ×0.9 | | Gravebinder | ×0.8 |
| Wanderer | ×0.7 | | Voidseer, Pallid Mask | ×0.7 |
| Greedy | ×0.6 | | Thief | ×0.6 |
| Idler | ×0.55 | | | |

It joins the open party (fewer than 4, not out adventuring) it likes best, scored as its average opinion of the members plus half its opinion of the leader, minus 8 per level it is more than 2 above the leader. The score must be over 10, and no member may rate the newcomer below −15. If no party fits and the Guild Hall has room for another party, it starts a new one with the hero within 400 px it gets on with best, provided both rate each other above 15 (the other also has to pass its own appetite roll).

### The leader

The leader is picked at random, weighted by **1.18 to the power of (CHA − 10)**, so a CHA 16 hero is about 2.7 times as likely as a CHA 10 one. The weight is also scaled by how much the other members like the candidate (from ×0.25 to ×2), and Glory-seekers get ×1.3. At each re-check the sitting leader's weight is multiplied by **5**, so leadership rarely changes hands unless the leader is disliked or dies.

### A party's day

1. **Split up in town** for 40 to 90 seconds (20 to 40 for a new party). Members shop, rest and wander on their own.
2. **Gather** at the Guild Hall. The party sets out once everyone who will follow is within reach of the hall, or after 30 seconds.
3. **Out adventuring** for 100 to 200 seconds. The leader always patrols out past the town edge and makes every call: which bounty, lair or monster to go for, and when to run. Members stay close, fight whatever the leader fights (and anything that attacks them), and **flee when the leader flees**, without running their own flee test. They still retreat home on their own when badly hurt.
4. **Home.** When the outing timer runs out the leader leads everyone back to the Keep. The outing also ends early if the leader retreats to heal. Back in town, the party **re-evaluates** (below) and starts again at step 1.

### Staying together

- A member that rates the leader below **−10** won't follow: it ignores the party's plans and does its own thing.
- Out in the wilds, a member that rates the leader below **−35** may walk out at any time (about a 2% chance per second for the party).
- On each return to town every member, the leader included, rolls to leave: 5% base, plus 1.25% per point of dislike for the leader, plus 0.8% per point of average dislike for the rest of the party, plus **12% for each level it is above the leader beyond the first 2** (a much stronger hero sees the leader as weak), plus up to 25% for heroes with a low party appetite, minus a little for liking the group. Capped at 90%. Then the leader is re-picked.
- A party of one breaks up. When the leader dies or leaves, a new one is picked at once.

### What parties change

Party members spend a lot of time together, so they build friendships (and occasionally feuds) faster, and they count each other in every strength-in-numbers check. A member still judges for itself any fight the leader didn't pick.

In 32 headless test games with a Guild Hall standing from the start, heroes averaged 26.5 deaths and 1.7 lairs destroyed per 15-minute game, against 27.4 deaths and 1.9 lairs in 64 games on the previous build (0.77). Both differences are within the run-to-run noise, so parties change how heroes behave more than how strong they are.


## Hero stat ranges

Sampled from 3000 freshly hired level 1 heroes of each class using the game's own code. Ranges show the absolute min – max seen, with the typical 10th–90th percentile in brackets. Damage, health and speed include the random level 1 passive skill.

| Class | STR | DEX | CON | INT | WIS | CHA |
|---|---|---|---|---|---|---|
| Sellsword | 9–18 (13–17) | 4–18 (11–15) | 4–18 (12–16) | 3–15 (6–11) | 4–16 (10–14) | 3–16 (8–13) |
| Hexwright | 3–15 (6–11) | 6–18 (12–16) | 4–18 (11–15) | 7–18 (13–17) | 4–16 (9–14) | 3–16 (8–13) |
| Pathfinder | 4–16 (9–14) | 8–18 (13–17) | 3–18 (11–15) | 3–16 (8–13) | 6–18 (12–16) | 3–15 (6–12) |
| Tidecaller | 3–15 (6–11) | 3–17 (9–14) | 5–18 (11–15) | 6–18 (12–16) | 9–18 (13–17) | 3–16 (8–13) |
| Starseer | 3–15 (6–11) | 5–18 (11–15) | 3–16 (8–13) | 5–18 (13–17) | 3–18 (12–16) | 3–17 (10–14) |
| Stonewarden | 8–18 (13–17) | 4–17 (10–14) | 6–18 (12–16) | 3–15 (6–11) | 5–18 (11–15) | 3–17 (8–13) |
| Grovekeeper | 3–15 (6–11) | 4–18 (11–15) | 7–18 (12–16) | 4–17 (9–14) | 8–18 (13–17) | 3–16 (8–13) |
| Gravebinder | 3–15 (6–11) | 4–17 (10–14) | 7–18 (12–16) | 8–18 (13–17) | 6–18 (11–15) | 3–17 (8–13) |
| Deepcaller | 9–18 (13–17) | 3–16 (8–13) | 6–18 (12–16) | 4–16 (9–14) | 6–18 (11–15) | 3–14 (6–11) |
| Voidseer | 3–15 (6–11) | 4–17 (9–14) | 3–16 (8–13) | 9–18 (13–17) | 6–18 (12–16) | 3–18 (11–15) |
| Thief | 3–16 (8–13) | 7–18 (13–17) | 3–17 (9–14) | 6–18 (11–15) | 3–16 (6–12) | 8–18 (12–16) |
| Pallid Mask | 5–18 (11–15) | 7–18 (13–17) | 3–17 (9–14) | 3–16 (8–13) | 3–16 (6–11) | 5–18 (12–16) |
| Sun Friar | 4–18 (11–15) | 3–16 (6–12) | 6–18 (12–16) | 3–16 (8–13) | 8–18 (13–17) | 4–17 (9–14) |

| Class | Health | Damage per hit | Attacks per second | Range | Move speed | Nerve |
|---|---|---|---|---|---|---|
| Sellsword | 114 – 198 (typical 162–186) | 11.4 – 19.3 (typical 14.4–18.6) | 1.02 – 1.26 (typical 1.13–1.2) | 6 | 58 – 67 (typical 63–65) | 0.82 – 1.08 (typical 0.92–1.02) |
| Hexwright | 55 – 95 (typical 75–86) | 17 – 30.8 (typical 24–28.6) | 0.63 – 0.76 (typical 0.69–0.73) | 150 | 52 – 58 (typical 55–57) | 0.17 – 0.43 (typical 0.25–0.35) |
| Pathfinder | 68 – 125 (typical 99–114) | 9.5 – 15.1 (typical 12–14) | 1.14 – 1.34 (typical 1.23–1.31) | 170 – 190 (typical 170–190) | 78 – 99 (typical 83–98) | 0.36 – 0.63 (typical 0.46–0.56) |
| Tidecaller | 76 – 125 (typical 99–114) | 12.3 – 18.2 (typical 14.9–17.6) | 0.71 – 0.95 (typical 0.77–0.89) | 140 | 56 – 64 (typical 59–62) | 0.36 – 0.58 (typical 0.44–0.53) |
| Starseer | 50 – 87 (typical 64–78) | 13.5 – 25.2 (typical 20.7–24.3) | 0.58 – 0.71 (typical 0.63–0.68) | 190 – 220 (typical 190–220) | 53 – 60 (typical 57–59) | 0.18 – 0.48 (typical 0.3–0.4) |
| Stonewarden | 167 – 288 (typical 205–262) | 9.9 – 15.4 (typical 12.6–14.9) | 0.76 – 0.93 (typical 0.83–0.89) | 7 | 47 – 54 (typical 50–52) | 0.93 – 1.3 (typical 1.04–1.3) |
| Grovekeeper | 88 – 132 (typical 108–124) | 9.9 – 15.4 (typical 12.6–14.9) | 0.76 – 0.95 (typical 0.85–0.9) | 130 | 60 – 69 (typical 65–67) | 0.45 – 0.7 (typical 0.55–0.64) |
| Gravebinder | 70 – 106 (typical 86–99) | 14.4 – 22.4 (typical 18.4–21.6) | 0.66 – 0.8 (typical 0.71–0.76) | 140 | 53 – 60 (typical 56–58) | 0.26 – 0.55 (typical 0.38–0.47) |
| Deepcaller | 143 – 236 (typical 184–218) | 13 – 20.9 (typical 15.6–19.4) | 0.82 – 1 (typical 0.88–0.95) | 8 | 51 – 58 (typical 54–57) | 1.02 – 1.27 (typical 1.12–1.21) |
| Voidseer | 54 – 93 (typical 69–84) | 18.1 – 29.8 (typical 22.8–27.7) | 0.61 – 0.74 (typical 0.66–0.71) | 160 | 51 – 58 (typical 53–56) | 0.13 – 0.38 (typical 0.21–0.31) |
| Thief | 76 – 134 (typical 101–122) | 11 – 18.2 (typical 14.9–17.6) | 1.21 – 1.58 (typical 1.33–1.53) | 7 | 72 – 80 (typical 76–79) | 0.35 – 0.63 (typical 0.45–0.54) |
| Pallid Mask | 76 – 134 (typical 101–122) | 11.9 – 19.6 (typical 16.1–18.9) | 1.28 – 1.52 (typical 1.4–1.49) | 6 | 71 – 87 (typical 75–85) | 0.52 – 0.79 (typical 0.6–0.69) |
| Sun Friar | 97 – 152 (typical 124–143) | 6.3 – 11.3 (typical 8.4–10.9) | 0.9 – 1.1 (typical 0.94–1.03) | 6 | 54 – 61 (typical 56–59) | 0.51 – 0.75 (typical 0.61–0.7) |

## Hero skills

Heroes learn a skill at levels **1, 5, 10, 15 and 20**. Each time, one of three options is picked at random. Levels 1 and 5 draw from the class pool below; **levels 10, 15 and 20 draw from the hero's subclass pool** (see [Subclass skills](#subclass-skills)), so every subclass plays differently. **Level 1 skills are always passives**; active skills come later. Every ability has its own animation and sound. The Ring of Fireblast also grants an active spell.

### Sellsword

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 1 | **Heavy Arm**: Passive: +15% damage | **Shield Training**: Passive: +8% armor, +5% dodge | **Battle Rhythm**: Passive: +2 max Momentum stacks |
| 5 | **Cleave**: Strikes everything around it for 102% damage; bleeds for 25% damage per second for 5s (every 7s) | **Second Wind**: Below 40% health, heals 35% of max health (every 30s) | **Taunting Roar**: Pulls nearby monsters onto itself (every 12s) |
| 10 | **Whirlwind**: Strikes everything around it for 144% damage; knocks foes back (every 10s) | **Iron Skin**: Passive: +15% armor, +10% magic resist | **Bloodlust**: Passive: +2 max Momentum stacks, +10% damage |
| 15 | **Executioner**: Hits for 263% damage; +100% damage to foes below 30% health (every 10s) | **Rallying Banner**: Allies nearby get +30% damage for 8s (every 25s) | **War Cry**: Gains 3 Momentum at once (every 20s) |
| 20 | **Titan's Grip**: Passive: +35% damage | **Earthshaker**: Strikes everything around it for 250% damage, stunning for 2s (every 18s) | **Unstoppable**: Passive: +4 max Momentum stacks, +15% health |

### Hexwright

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 1 | **Searing Mind**: Passive: +10% damage, +8% critical hit chance | **Frost Skin**: Passive: +12% magic resist, +5% armor | **Volatile Hexes**: Passive: +40% hex detonation damage |
| 5 | **Fireburst**: Blasts the target area for 111% damage; bleeds for 30% damage per second for 5s (every 8s) | **Blink**: Leaps away when an enemy gets close (every 12s) | **Mana Ward**: Passive: +25% magic resist |
| 10 | **Chain Lightning**: Fires 4 shots at different foes for 70% each; chains to 3 more foes for 70% (every 9s) | **Hexed Ground**: Blasts the target area for 30% damage, stunning for 3s (every 14s) | **Hex Mastery**: Passive: +60% hex detonation damage, +10% damage |
| 15 | **Meteor**: Blasts the target area for 240% damage, stunning for 1s; knocks foes back (every 18s) | **Mirror Image**: Passive: +25% dodge | **Unravel**: Detonates every hex mark within 150 px (every 16s) |
| 20 | **Arcane Storm**: Fires 8 shots at different foes for 127% each; weakens (−25% damage) for 5s, exposes (+15% damage taken) for 5s (every 16s) | **Time Stop**: Blasts the target area for 20% damage, stunning for 3s (every 30s) | **Cataclysmic Hex**: Passive: +120% hex detonation damage |

### Pathfinder

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 1 | **Steady Aim**: Passive: +20 range, +8% damage | **Quick Feet**: Passive: +15% speed, +10% dodge | **Hunter's Eye**: Passive: +10% mark damage bonus |
| 5 | **Multishot**: Fires 3 shots at different foes for 68% each; slows by 25% for 4s (every 7s) | **Pinning Arrow**: Hits for 100% damage, stunning for 1.5s (every 8s) | **Eagle Eye**: Passive: +40 range, +3 sight |
| 10 | **Rain of Arrows**: Blasts the target area for 102% damage; slows by 30% for 3s (every 12s) | **Evasive Roll**: Leaps away when an enemy gets close (every 10s) | **Predator**: Passive: +15% mark damage bonus, +10% critical hit chance |
| 15 | **Piercing Shot**: Hits for 298% damage; exposes (+25% damage taken) for 5s (every 9s) | **Camouflage**: Passive: +25% dodge | **Hunting Party**: Marks every monster within 200 px (every 18s) |
| 20 | **Arrowstorm**: Fires 10 shots at different foes for 102% each; delays their next attack by 0.8s (every 15s) | **Deadly Precision**: Passive: +40% critical hit chance | **Apex Hunter**: Passive: +25% mark damage bonus, +20 range |

### Sun Friar

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 1 | **Gentle Light**: Passive: +20% healing | **Righteous Arm**: Passive: +15% damage | **Searing Light**: Passive: +50% Radiance damage |
| 5 | **Sanctuary**: Allies nearby get 30% less damage taken for 5s (every 20s) | **Lantern Flash**: Strikes everything around it for 30% damage, stunning for 2s (every 14s) | **Prayer of Vigor**: Allies nearby get +25% damage for 8s (every 22s) |
| 10 | **Holy Nova**: Strikes everything around it for 150% damage, healing allies 20 (every 12s) | **Renewal**: Passive: +40% healing | **Dawn Aura**: Passive: +60% Radiance damage, +10% healing |
| 15 | **Divine Intervention**: Fully heals an ally about to fall (every 45s) | **Radiant Shield**: Passive: +20% armor, +20% magic resist | **Solar Flare**: A burst of sunlight burns every monster within 120 px (triple against the undead) and heals nearby heroes; terrifies them for 2.5s (every 18s) |
| 20 | **Miracle**: Heals hurt allies nearby for 140 (every 40s) | **Avatar of Dawn**: Passive: +40% damage, +30% healing, +20% health | **Sunburst Aura**: Passive: +120% Radiance damage |

### Tidecaller

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 1 | **Tidal Grace**: Passive: +15% healing, +5% magic resist | **Ebb and Flow**: Passive: +10% attack speed | **Moon Phases**: Passive: +40% tide power |
| 5 | **Riptide**: Hits for 180% damage, stunning for 1s (every 7s) | **Healing Rain**: Heals hurt allies nearby for 30 (every 12s) | **Undertow**: Blasts the target area for 60% damage, stunning for 1.5s (every 12s) |
| 10 | **Tidal Wave**: Strikes everything around it for 136% damage; knocks foes back (every 14s) | **Moonwell Spring**: Passive: +30% healing, +1% health regen per second | **Spring Tide**: Passive: +50% tide power, +10% healing |
| 15 | **Crashing Surf**: Fires 4 shots at different foes for 94% each; knocks foes back, slows by 35% for 4s (every 10s) | **Lunar Ward**: Allies nearby get 30% less damage taken for 6s (every 22s) | **Turn the Tide**: Flips the tide at once and sends out a wave that hits foes within 90 px (every 16s) |
| 20 | **Moonfall**: Blasts the target area for 240% damage; shields allies nearby for 3s (every 24s) | **High Tide**: Heals hurt allies nearby for 120 (every 30s) | **Ocean's Rhythm**: Passive: +100% tide power |

### Starseer

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 1 | **Starlit Eye**: Passive: +12% critical hit chance | **Far Sight**: Passive: +30 range, +3 sight | **Shooting Stars**: Passive: +60% falling star damage |
| 5 | **Falling Star**: Blasts the target area for 136% damage; delays their next attack by 0.8s (every 10s) | **Star Lance**: Hits for 204% damage; exposes (+25% damage taken) for 5s (every 7s) | **Twinkle**: Leaps away when an enemy gets close (every 12s) |
| 10 | **Constellation**: Fires 5 shots at different foes for 70% each; chains to 2 more foes for 70% (every 10s) | **Nova Burst**: Strikes everything around it for 140% damage, stunning for 1s (every 14s) | **Starfall**: Passive: +80% falling star damage, +20 range |
| 15 | **Comet**: Blasts the target area for 221% damage; knocks foes back (every 16s) | **Starshield**: Below 40% health, takes 50% less damage for 5s (every 30s) | **Comet**: Calls a falling star on its target right away; knocks foes back (every 14s) |
| 20 | **Supernova**: Blasts the target area for 280% damage; terrifies them for 3s (every 28s) | **Galaxy**: Fires 10 shots at different foes for 119% each; drags foes in, slows by 30% for 4s (every 18s) | **Rain of Heaven**: Passive: +150% falling star damage |

### Stonewarden

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 1 | **Granite Skin**: Passive: +12% armor | **Rooted**: Passive: +15% health, +courage | **Shieldbearer**: Passive: +10% Guardian share |
| 5 | **Boulder Toss**: Hits for 200% damage, stunning for 1s (every 8s) | **Stone Wall**: Below 50% health, takes 50% less damage for 5s (every 25s) | **Tremor**: Strikes everything around it for 90% damage, stunning for 1s (every 10s) |
| 10 | **Avalanche**: Strikes everything around it for 160% damage, stunning for 1s (every 14s) | **Mountain's Roar**: Pulls nearby monsters onto itself (every 12s) | **Living Wall**: Passive: +15% Guardian share, +10% armor |
| 15 | **Earthsplitter**: Blasts the target area for 220% damage, stunning for 1.5s (every 16s) | **Living Stone**: Passive: +2% health regen per second, +15% health | **Stone Bastion**: For 6 s takes 60% of the damage dealt to nearby heroes, with 50% damage reduction, and pulls monsters onto itself (every 24s) |
| 20 | **Titan's Fist**: Hits for 500% damage, stunning for 2s (every 14s) | **Mountain Heart**: Passive: +40% health, +15% armor | **Unbreakable Oath**: Passive: +20% Guardian share, +20% health |

### Grovekeeper

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 1 | **Barkskin**: Passive: +10% armor | **Nature's Bounty**: Passive: +20% healing | **Feral Instinct**: Passive: +15% beast form power |
| 5 | **Entangle**: Hits for 80% damage, stunning for 2s (every 9s) | **Rejuvenate**: Heals hurt allies nearby for 30 (every 12s) | **Call of the Wild**: Passive: +1 minion limit |
| 10 | **Thornburst**: Blasts the target area for 119% damage; bleeds for 35% damage per second for 5s (every 12s) | **Wild Growth**: Allies nearby get +20% damage and 15% less damage taken for 8s (every 20s) | **Maul**: Hits for 187% damage; bleeds for 20% damage per second for 5s, delays their next attack by 1s (every 8s) |
| 15 | **Briar Wall**: Blasts the target area for 40% damage, stunning for 2.5s (every 16s) | **Tranquility**: Heals hurt allies nearby for 90 (every 28s) | **Heart of the Oak**: Passive: +25% health, +1% health regen per second |
| 20 | **Wrath of the Wild**: Fires 8 shots at different foes for 119% each; drags foes in (every 18s) | **World Tree**: Fully heals an ally about to fall (every 40s) | **Primal Avatar**: Passive: +40% beast form power, +20% health |

### Gravebinder

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 1 | **Grave Pact**: Passive: +8% life steal | **Lingering Rot**: Passive: +20% affliction strength | **Bone Collector**: Passive: +1 minion limit |
| 5 | **Soul Bolt**: Hits for 179% damage; heals itself for 40% of the damage (every 6s) | **Curse of Rot**: Curses foes in an area with rot (120% damage per second) for 5s (every 10s) | **Bone Shield**: Below 45% health, takes 40% less damage for 5s (every 25s) |
| 10 | **Corpse Explosion**: Blasts the target area for 144% damage; knocks foes back, weakens (−20% damage) for 5s (every 14s) | **Withering Curse**: Curses foes in an area with wither (−30% damage) for 6s (every 12s) | **Drain Life**: Passive: +15% life steal |
| 15 | **Plague Cloud**: Curses foes in an area with rot (80% damage per second), grave chill (−30% speed) for 6s; bleeds for 30% damage per second for 5s (every 16s) | **Unholy Pact**: Allies nearby get +30% damage for 8s (every 22s) | **Dark Legion**: Passive: +1 minion limit, +10% affliction strength |
| 20 | **Reaper's Harvest**: Strikes everything around it for 195% damage; +100% damage to foes below 30% health, heals itself for 25% of the damage (every 24s) | **Lich Form**: Passive: +30% damage, +20% magic resist | **Doom**: Curses foes in an area with rot (150% damage per second), wither (−30% damage), frailty (+30% damage taken) for 8s (every 24s) |

### Deepcaller

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 1 | **Brine Hide**: Passive: +10% armor, +5% health | **Pressure of the Deep**: Passive: +15% damage | **Unstable Flesh**: Passive: +40% mutation rate |
| 5 | **Tentacle Lash**: Hits for 190% damage, stunning for 0.8s (every 7s) | **Grasp of the Deep**: Strikes everything around it for 60% damage, stunning for 1.5s (every 12s) | **Ink Cloud**: Leaps away when an enemy gets close (every 12s) |
| 10 | **Crushing Depths**: Strikes everything around it for 127% damage; drags foes in, slows by 35% for 4s (every 14s) | **Regrowth**: Below 40% health, heals 40% of max health (every 25s) | **Spread the Gift**: Passive: +1 own mutation slot, +20% mutation rate |
| 15 | **Maelstrom**: Blasts the target area for 180% damage, stunning for 1.5s (every 18s) | **Scaled Flesh**: Passive: +15% armor, +10% magic resist | **Forced Evolution**: Mutates itself (if it has a free slot) and gives every ally hero within 160 px a temporary mutation for 25 s that does not count toward any limit (every 45s) |
| 20 | **Call of the Sleeper**: Strikes everything around it for 280% damage, stunning for 2s (every 26s) | **Abyssal Form**: Passive: +40% health, +20% damage | **Perfect Form**: Passive: +50% mutation strength, +1 own mutation slot |

### Voidseer

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 1 | **Whispers**: Passive: +12% damage | **Unseen Ward**: Passive: +15% magic resist | **Whispering Madness**: Passive: +8% madness chance |
| 5 | **Void Bolt**: Hits for 187% damage; exposes (+20% damage taken) for 5s (every 6s) | **Madness**: Blasts the target area for 40% damage, stunning for 2s (every 14s) | **Fold Space**: Leaps away when an enemy gets close (every 10s) |
| 10 | **Eldritch Blast**: Fires 4 shots at different foes for 94% each; delays their next attack by 0.6s (every 10s) | **Gaze of the Outer Dark**: Hits for 280% damage, stunning for 1s (every 10s) | **Fractured Minds**: Passive: +10% madness chance, +10% damage |
| 15 | **Rift**: Blasts the target area for 187% damage; drags foes in (every 16s) | **Shroud of Night**: Below 40% health, takes 50% less damage for 5s (every 30s) | **Mass Hysteria**: Drives every monster within 120 px mad for 5 s (every 20s) |
| 20 | **Open the Gate**: Blasts the target area for 350% damage, stunning for 2s (every 30s) | **Thousand Eyes**: Fires 10 shots at different foes for 111% each; terrifies them for 2s (every 18s) | **Total Insanity**: Passive: +20% madness chance |

### Pallid Mask

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 1 | **Pale Mask**: Passive: +10% dodge | **Tattered Silk**: Passive: +12% speed | **Cruel Mercy**: Passive: +5% execute threshold |
| 5 | **Yellow Sign**: Hits for 160% damage, stunning for 1.5s (every 8s) | **Flurry**: Hits for 144% damage; cuts its other cooldowns by 2s (every 5s) | **Fade Away**: Leaps away when an enemy gets close (every 10s) |
| 10 | **Masque of Blades**: Strikes everything around it for 119% damage; bleeds for 30% damage per second for 5s (every 12s) | **Dreaming City**: Allies nearby get +25% damage for 8s (every 20s) | **Final Curtain**: Passive: +6% execute threshold, +8% critical hit chance |
| 15 | **Final Act**: Hits for 300% damage; +120% damage to foes below 30% health (every 12s) | **Pallid Veil**: Passive: +20% dodge | **Unmasking**: Executes its target outright if it is below 35% health, otherwise strikes for 250%; exposes (+30% damage taken) for 5s (every 14s) |
| 20 | **The King Arrives**: Strikes everything around it for 280% damage, stunning for 2s (every 24s) | **Unmasking**: Hits for 510% damage; exposes (+30% damage taken) for 5s (every 16s) | **The King in Tatters**: Passive: +10% execute threshold, +10% speed |

### Thief

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 1 | **Nimble**: Passive: +10% dodge | **Quick Reload**: Passive: +10% attack speed | **Dirty Fighting**: Passive: +30% backstab damage |
| 5 | **Poisoned Dagger**: Hits for 140% damage; bleeds for 35% damage per second for 5s (every 6s) | **Caltrops**: Blasts the target area for 50% damage; slows by 35% for 3s (every 12s) | **Smoke Bomb**: Leaps away when an enemy gets close (every 12s) |
| 10 | **Pinning Bolt**: Hits for 160% damage; slows by 50% for 2.5s (every 9s) | **Cutpurse**: Passive: +200% loot, +8% speed | **Knife in the Dark**: Passive: +40% backstab damage, +8% critical hit chance |
| 15 | **Bolt Volley**: Fires 4 shots at different foes for 100% each; exposes (+15% damage taken) for 5s (every 12s) | **Shadowstep**: Passive: +15% dodge, +10% speed | **Vanish**: Vanishes in smoke: every monster fighting it loses track of it, and its next dagger strike is a backstab for double the usual backstab damage (every 16s) |
| 20 | **Heartseeker**: Hits for 450% damage; +100% damage to foes below 30% health (every 16s) | **Rain of Bolts**: Fires 8 shots at different foes for 130% each (every 18s) | **Master Thief**: Passive: +80% backstab damage, +300% loot |

## Subclass skills

From level 10 on, a hero's skill picks come from its subclass's own pool: one of three at each of levels 10, 15 and 20.

### Blademaster (Sellsword)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Riposte**: Hits for 204% damage; then attacks 35% faster for 4s (every 6s) | **Blade Dance**: Strikes everything around it for 127% damage; cuts its other cooldowns by 2s (every 10s) | **Keen Edge**: Passive: +15% critical hit chance |
| 15 | **Bladestorm**: Strikes everything around it for 176% damage; knocks foes back, bleeds for 20% damage per second for 5s (every 14s) | **Duelist**: Passive: +15% attack speed, +8% dodge | **Sunder**: Hits for 300% damage, stunning for 1s (every 10s) |
| 20 | **Thousand Cuts**: Fires 6 shots at different foes for 105% each; bleeds for 50% damage per second for 5s (every 14s) | **Sword Saint**: Passive: +40% damage, +15% critical hit chance | **Deathblow**: Hits for 488% damage; +120% damage to foes below 30% health (every 18s) |

### Bulwark (Sellsword)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Shield Wall**: Allies nearby get 30% less damage taken for 6s (every 20s) | **Challenge**: Pulls nearby monsters onto itself (every 10s) | **Thick Plate**: Passive: +12% armor |
| 15 | **Bulwark Slam**: Strikes everything around it for 120% damage, stunning for 1.5s (every 12s) | **Iron Will**: Passive: +15% magic resist, +courage | **Brace**: Below 50% health, takes 60% less damage for 5s (every 25s) |
| 20 | **Fortress**: Passive: +35% health, +15% armor | **Rally the Line**: Allies nearby get +20% damage and 35% less damage taken for 8s (every 28s) | **Unyielding**: Below 35% health, heals 50% of max health (every 30s) |

### Stormcaller (Hexwright)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Thunderclap**: Strikes everything around it for 130% damage, stunning for 1s (every 12s) | **Static Charge**: Passive: +12% critical hit chance | **Ball Lightning**: Fires 3 shots at different foes for 83% each; chains to 2 more foes for 70% (every 9s) |
| 15 | **Lightning Storm**: Blasts the target area for 170% damage; delays their next attack by 0.8s (every 16s) | **Storm Speed**: Passive: +15% attack speed, +10% speed | **Sky Bolt**: Hits for 224% damage; chains to 3 more foes for 70% (every 10s) |
| 20 | **Tempest**: Blasts the target area for 320% damage, stunning for 1.5s (every 26s) | **Eye of the Storm**: Passive: +40% damage | **Chain Storm**: Fires 10 shots at different foes for 98% each; chains to 4 more foes for 70% (every 16s) |

### Runeward (Hexwright)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Rune of Warding**: Allies nearby get 25% less damage taken for 6s (every 20s) | **Runed Skin**: Passive: +15% magic resist, +8% armor | **Glyph Bolt**: Hits for 170% damage; weakens (−30% damage) for 5s (every 7s) |
| 15 | **Rune Prison**: Blasts the target area for 40% damage, stunning for 3s (every 16s) | **Sigil Shield**: Below 50% health, takes 50% less damage for 6s (every 25s) | **Inscribed**: Passive: +20% health, +1% health regen per second |
| 20 | **Grand Ward**: Allies nearby get 40% less damage taken for 8s (every 30s) | **Runic Mastery**: Passive: +30% damage, +15% magic resist | **Rune Burst**: Strikes everything around it for 240% damage, stunning for 1.5s (every 20s) |

### Deadeye (Pathfinder)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Headshot**: Hits for 240% damage; +100% damage to foes below 30% health (every 8s) | **Steady Breath**: Passive: +15% critical hit chance, +20 range | **Crippling Shot**: Hits for 120% damage, stunning for 2s (every 9s) |
| 15 | **Sniper**: Passive: +25% damage, +30 range | **Ricochet**: Fires 3 shots at different foes for 112% each; chains to 3 more foes for 70% (every 10s) | **Explosive Arrow**: Blasts the target area for 170% damage; knocks foes back (every 14s) |
| 20 | **Killshot**: Hits for 490% damage; +150% damage to foes below 30% health (every 16s) | **Eagle Spirit**: Passive: +30% critical hit chance | **Barrage**: Fires 8 shots at different foes for 160% each (every 16s) |

### Thornwarden (Pathfinder)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Thorn Volley**: Fires 4 shots at different foes for 77% each; bleeds for 25% damage per second for 5s (every 8s) | **Bramble Hide**: Passive: +12% armor | **Snare Trap**: Blasts the target area for 50% damage, stunning for 2s (every 12s) |
| 15 | **Wild Spirit**: Passive: +20% health, +1% health regen per second | **Thicket**: Allies nearby get 25% less damage taken for 6s (every 22s) | **Splinter Shot**: Blasts the target area for 136% damage; slows by 30% for 4s (every 12s) |
| 20 | **Forest Wrath**: Fires 10 shots at different foes for 104% each; drags foes in, bleeds for 20% damage per second for 5s (every 16s) | **Warden of the Wood**: Passive: +30% damage, +20% health | **Strangleroot**: Blasts the target area for 150% damage, stunning for 3s (every 22s) |

### Stormtide (Tidecaller)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Breaker**: Strikes everything around it for 119% damage; knocks foes back (every 12s) | **Undertow Pull**: Blasts the target area for 60% damage, stunning for 2s (every 14s) | **Salt Spray**: Passive: +12% critical hit chance |
| 15 | **Tsunami**: Blasts the target area for 176% damage; knocks foes back (every 18s) | **Storm Surge**: Passive: +25% damage | **Hailstorm**: Fires 6 shots at different foes for 94% each; slows by 40% for 4s (every 12s) |
| 20 | **Drowning Deep**: Blasts the target area for 300% damage, stunning for 2s (every 26s) | **Wrath of the Sea**: Passive: +40% damage, +15% attack speed | **Typhoon**: Fires 10 shots at different foes for 112% each; drags foes in, slows by 25% for 4s (every 18s) |

### Moonwell (Tidecaller)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Moonlight**: Heals hurt allies nearby for 40 (every 10s) | **Silver Tide**: Passive: +25% healing | **Lunar Veil**: Allies nearby get 25% less damage taken for 6s (every 20s) |
| 15 | **Full Moon**: Heals hurt allies nearby for 80 (every 20s) | **Pale Light**: Passive: +20% magic resist, +1% health regen per second | **Moonbeam**: Hits for 221% damage; shields allies nearby for 3s (every 10s) |
| 20 | **Eclipse Rite**: Fully heals an ally about to fall (every 35s) | **Mother Moon**: Passive: +50% healing | **Tidal Blessing**: Heals hurt allies nearby for 160 (every 35s) |

### Astromancer (Starseer)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Meteor Shard**: Blasts the target area for 153% damage; delays their next attack by 0.6s (every 10s) | **Starfire**: Passive: +20% damage | **Gravity Well**: Blasts the target area for 40% damage, stunning for 2.5s (every 14s) |
| 15 | **Comet Rain**: Fires 6 shots at different foes for 111% each; slows by 25% for 4s (every 12s) | **Orbit**: Passive: +15% attack speed, +20 range | **Star Collapse**: Hits for 288% damage; drags foes in (every 12s) |
| 20 | **Big Bang**: Blasts the target area for 400% damage (every 30s) | **Cosmic Mind**: Passive: +45% damage, +10% critical hit chance | **Meteor Storm**: Fires 12 shots at different foes for 136% each; knocks foes back (every 20s) |

### Starward (Starseer)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Starlight Ward**: Allies nearby get 30% less damage taken for 6s (every 20s) | **Nebula Cloak**: Passive: +20% magic resist, +8% dodge | **Guiding Star**: Heals hurt allies nearby for 30 (every 14s) |
| 15 | **Polaris**: Below 50% health, takes 55% less damage for 6s (every 25s) | **Astral Body**: Passive: +25% health, +1% health regen per second | **Star Bind**: Blasts the target area for 50% damage, stunning for 3s (every 16s) |
| 20 | **Celestial Aegis**: Allies nearby get 40% less damage taken for 8s (every 30s) | **Heavenly Guard**: Passive: +15% armor, +15% magic resist | **Starfall Shield**: Strikes everything around it for 200% damage, stunning for 1.5s (every 22s) |

### Mountainheart (Stonewarden)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Stoneskin**: Below 55% health, takes 55% less damage for 5s (every 22s) | **Deep Roots**: Passive: +20% health | **Granite Taunt**: Pulls nearby monsters onto itself (every 10s) |
| 15 | **Landslide**: Strikes everything around it for 140% damage, stunning for 1.5s (every 14s) | **Ore Veins**: Passive: +15% armor, +1% health regen per second | **Cairn Guard**: Allies nearby get 30% less damage taken for 6s (every 22s) |
| 20 | **Mountain Form**: Passive: +40% health, +15% armor | **Immovable**: Below 35% health, takes 70% less damage for 6s (every 35s) | **Peak Fortress**: Allies nearby get 40% less damage taken for 8s (every 30s) |

### Quakefist (Stonewarden)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Seismic Punch**: Hits for 240% damage, stunning for 1s (every 7s) | **Fault Line**: Blasts the target area for 127% damage; slows by 40% for 4s (every 12s) | **Rock Knuckles**: Passive: +15% damage |
| 15 | **Shockwave**: Strikes everything around it for 180% damage, stunning for 1s (every 14s) | **Momentum**: Passive: +15% attack speed | **Boulder Smash**: Hits for 289% damage; knocks foes back, delays their next attack by 1s (every 12s) |
| 20 | **Cataclysm**: Strikes everything around it for 300% damage, stunning for 2s (every 26s) | **Earthbreaker**: Passive: +45% damage | **Meteor Fist**: Hits for 650% damage, stunning for 2s (every 18s) |

### Packcaller (Grovekeeper)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Pack Howl**: Allies nearby get +30% damage for 8s (every 18s) | **Alpha Bond**: Passive: +1 minion limit | **Mending Pack**: Heals hurt allies nearby for 40 (every 14s) |
| 15 | **Thicket Guardians**: Passive: +1 minion limit, +10% health | **Hunt Together**: Allies nearby get +35% damage and 15% less damage taken for 8s (every 22s) | **Spirit Swarm**: Fires 5 shots at different foes for 85% each; slows by 25% for 4s (every 10s) |
| 20 | **Lord of Beasts**: Passive: +2 minion limit | **Stampede**: Blasts the target area for 240% damage, stunning for 1s (every 20s) | **Eternal Grove**: Heals hurt allies nearby for 120 (every 30s) |

### Wildshaper (Grovekeeper)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Ursine Might**: Passive: +30% beast form power, +10% armor | **Rend**: Hits for 192% damage; bleeds for 40% damage per second for 5s (every 6s) | **Thick Hide**: Below 50% health, takes 50% less damage for 5s (every 22s) |
| 15 | **Savage Roar**: Pulls nearby monsters onto itself (every 12s) | **Feral Frenzy**: Passive: +15% attack speed, +20% beast form power | **Pounce**: Hits for 298% damage, stunning for 1s; delays their next attack by 1s (every 12s) |
| 20 | **Avatar of the Wild**: Passive: +60% beast form power, +25% health | **Rampage**: Strikes everything around it for 238% damage; knocks foes back, then attacks 35% faster for 4s (every 20s) | **Primal Regeneration**: Below 35% health, heals 60% of max health (every 28s) |

### Bonecaller (Gravebinder)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Bone Wall**: Below 50% health, takes 50% less damage for 5s (every 22s) | **Grave Call**: Passive: +1 minion limit | **Marrow Feast**: Below 40% health, heals 40% of max health (every 24s) |
| 15 | **Command the Dead**: Allies nearby get +30% damage and 20% less damage taken for 8s (every 20s) | **Ossuary Lord**: Passive: +1 minion limit, +15% health | **Bone Spear**: Fires 4 shots at different foes for 102% each; exposes (+20% damage taken) for 5s (every 10s) |
| 20 | **Army of the Dead**: Passive: +2 minion limit | **Death Knight Vow**: Passive: +30% damage, +15% health | **Requiem**: Blasts the target area for 204% damage; terrifies them for 2.5s (every 22s) |

### Plaguebringer (Gravebinder)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Blight**: Curses foes in an area with rot (140% damage per second) for 6s (every 10s) | **Festering Wounds**: Passive: +30% affliction strength | **Enfeeble**: Curses foes in an area with wither (−35% damage), frailty (+25% damage taken) for 6s (every 12s) |
| 15 | **Pestilence**: Curses foes in an area with rot (100% damage per second), grave chill (−35% speed) for 8s; weakens (−25% damage) for 5s (every 14s) | **Virulence**: Passive: +40% affliction strength, +10% critical hit chance | **Contagion**: Passive: +20% affliction strength, +10% life steal |
| 20 | **Black Death**: Curses foes in an area with rot (200% damage per second), wither (−30% damage), frailty (+30% damage taken) for 10s (every 24s) | **Plague Lord**: Passive: +60% affliction strength, +20% damage | **Rotting Nova**: Strikes everything around it for 187% damage; weakens (−30% damage) for 5s (every 18s) |

### Leviathan Spawn (Deepcaller)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Barnacle Hide**: Passive: +15% armor | **Crushing Coil**: Strikes everything around it for 120% damage, stunning for 1.5s (every 12s) | **Abyss Roar**: Pulls nearby monsters onto itself (every 10s) |
| 15 | **Tidal Bulk**: Passive: +30% health, +1% health regen per second | **Sunken Shield**: Below 50% health, takes 55% less damage for 6s (every 25s) | **Undertow Grip**: Strikes everything around it for 60% damage, stunning for 2.5s (every 16s) |
| 20 | **Kraken Form**: Passive: +40% health, +15% armor | **Depths Rise**: Strikes everything around it for 260% damage, stunning for 2s (every 26s) | **Endless Regrowth**: Below 35% health, heals 70% of max health (every 30s) |

### Abyssal Maw (Deepcaller)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Rend**: Hits for 184% damage; bleeds for 40% damage per second for 5s (every 6s) | **Rows of Teeth**: Passive: +12% life steal | **Frenzy of the Deep**: Passive: +12% attack speed |
| 15 | **Devour**: Hits for 280% damage; heals itself for 50% of the damage (every 12s) | **Feeding Frenzy**: Strikes everything around it for 153% damage; heals itself for 20% of the damage (every 14s) | **Blood in the Water**: Passive: +15% critical hit chance |
| 20 | **Swallow Whole**: Hits for 700% damage (every 18s) | **Maw of the Sleeper**: Passive: +45% damage | **Thrashing Horror**: Strikes everything around it for 224% damage; terrifies them for 2.5s (every 22s) |

### Outer Herald (Voidseer)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Star Rift**: Blasts the target area for 136% damage; drags foes in (every 12s) | **Herald Voice**: Passive: +20% damage | **Shriek**: Strikes everything around it for 50% damage, stunning for 2s (every 14s) |
| 15 | **Unmaking**: Hits for 288% damage; exposes (+35% damage taken) for 5s (every 12s) | **Void Tendrils**: Fires 6 shots at different foes for 102% each; slows by 30% for 4s (every 12s) | **Cosmic Dread**: Passive: +15% critical hit chance |
| 20 | **The Stars Are Right**: Blasts the target area for 400% damage (every 30s) | **Herald Ascendant**: Passive: +45% damage | **Gate of a Thousand Eyes**: Fires 12 shots at different foes for 136% each; terrifies them for 3s (every 20s) |

### Mindwarden (Voidseer)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Mind Shield**: Allies nearby get 30% less damage taken for 6s (every 20s) | **Iron Sanity**: Passive: +20% magic resist, +courage | **Psychic Lance**: Hits for 220% damage, stunning for 1s (every 8s) |
| 15 | **Mass Calm**: Heals hurt allies nearby for 50 (every 18s) | **Thoughtwall**: Below 50% health, takes 55% less damage for 6s (every 25s) | **Lucid**: Passive: +25% health |
| 20 | **Mind Fortress**: Allies nearby get 40% less damage taken for 8s (every 30s) | **Unbroken Mind**: Passive: +25% magic resist, +10% armor | **Psychic Storm**: Strikes everything around it for 200% damage, stunning for 2s (every 22s) |

### Assassin (Thief)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Garrote**: Hits for 160% damage; delays their next attack by 1.5s (every 8s) | **Killer Instinct**: Passive: +15% critical hit chance | **Twin Fangs**: Hits for 200% damage; bleeds for 30% damage per second for 5s (every 5s) |
| 15 | **Death Mark**: Hits for 200% damage; exposes (+30% damage taken) for 5s (every 12s) | **Cold Blood**: Passive: +50% backstab damage, +10% damage | **Throat Slit**: Hits for 300% damage; +100% damage to foes below 30% health (every 14s) |
| 20 | **Thousand Cuts**: Strikes everything around it for 140% damage; bleeds for 50% damage per second for 5s (every 16s) | **Perfect Kill**: Passive: +20% critical hit chance, +15% attack speed | **Assassinate**: Hits for 700% damage; +100% damage to foes below 30% health (every 24s) |

### Shadowshot (Thief)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Steady Aim**: Passive: +12% critical hit chance | **Barbed Bolt**: Hits for 180% damage; bleeds for 30% damage per second for 5s (every 7s) | **Tumble**: Leaps away when an enemy gets close (every 10s) |
| 15 | **Repeating Crossbow**: Fires 5 shots at different foes for 100% each (every 12s) | **Eagle Eye**: Passive: +30 range, +2 sight | **Crippling Shot**: Hits for 160% damage; slows by 50% for 3s (every 10s) |
| 20 | **Hail of Bolts**: Fires 10 shots at different foes for 130% each; exposes (+15% damage taken) for 5s (every 20s) | **Deadshot**: Passive: +30% damage, +15% critical hit chance | **Ballista Bolt**: Hits for 600% damage; knocks foes back (every 22s) |

### Masked Duelist (Pallid Mask)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Lunge**: Hits for 187% damage; then attacks 35% faster for 4s (every 5s) | **Feint**: Passive: +12% dodge | **Disarm**: Hits for 100% damage, stunning for 2s (every 10s) |
| 15 | **Whirling Silk**: Strikes everything around it for 153% damage; delays their next attack by 0.8s (every 12s) | **Perfect Form**: Passive: +20% critical hit chance | **Riposte of Masks**: Hits for 272% damage; heals itself for 30% of the damage (every 9s) |
| 20 | **Death of a Thousand Masks**: Fires 8 shots at different foes for 120% each; bleeds for 50% damage per second for 5s (every 16s) | **Grand Duelist**: Passive: +20% attack speed, +25% damage | **Coup de Grace**: Hits for 490% damage; +150% damage to foes below 30% health (every 18s) |

### Tattered Saint (Pallid Mask)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Rag Blessing**: Heals hurt allies nearby for 35 (every 12s) | **Holy Tatters**: Passive: +15% magic resist, +8% armor | **Martyr**: Pulls nearby monsters onto itself (every 12s) |
| 15 | **Pallid Sanctuary**: Allies nearby get 30% less damage taken for 6s (every 22s) | **Faded Grace**: Passive: +25% health, +1% health regen per second | **Veil of Rags**: Below 50% health, takes 50% less damage for 6s (every 25s) |
| 20 | **Saintly Revel**: Heals hurt allies nearby for 120 (every 30s) | **Pallid Sainthood**: Passive: +30% health, +20% magic resist | **Last Rites**: Fully heals an ally about to fall (every 35s) |

### Dawnkeeper (Sun Friar)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Dawnlight**: Heals hurt allies nearby for 40 (every 10s) | **Radiance**: Passive: +25% healing | **Morning Ward**: Allies nearby get 25% less damage taken for 6s (every 20s) |
| 15 | **Sunrise**: Heals hurt allies nearby for 80 (every 20s) | **Halo**: Passive: +20% magic resist, +1% health regen per second | **Blinding Dawn**: Strikes everything around it for 50% damage, stunning for 2s (every 14s) |
| 20 | **Eternal Day**: Heals hurt allies nearby for 160 (every 35s) | **Saint of Dawn**: Passive: +50% healing | **Resurrection**: Fully heals an ally about to fall (every 35s) |

### Battle Friar (Sun Friar)

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 10 | **Sun Hammer**: Hits for 220% damage, stunning for 0.8s (every 7s) | **Zeal**: Passive: +12% attack speed | **Holy Fervor**: Allies nearby get +25% damage for 6s (every 20s) |
| 15 | **Solar Flare**: Strikes everything around it for 144% damage; terrifies them for 2.5s (every 14s) | **Crusader Plate**: Passive: +15% armor, +15% health | **Righteous Charge**: Hits for 300% damage, stunning for 1.5s (every 12s) |
| 20 | **Wrath of the Sun**: Strikes everything around it for 255% damage; weakens (−30% damage) for 5s (every 24s) | **Avatar of Light**: Passive: +35% damage, +20% health | **Blazing Smite**: Hits for 468% damage; shields allies nearby for 3s (every 16s) |

## Shops, research and items

There are three shops: the **Blacksmith** (weapons, armor, off-hands), the **Marketplace** (consumables) and the **Magic Store** (rings, up to two per hero). Each shop type has 3 tiers. To put an item on sale you must:

1. Have the shop at that item's tier (tier upgrades are built by peasants and need the matching Keep tier).
2. **Research** the item: pay its research cost and wait **15 + 15 × item tier seconds** (30 / 45 / 60 s). Each shop type researches one item at a time, and research only advances while a finished shop of that type stands.

Heroes buy from their own purses, using gold they earn from kills, bounties and spoils. CHA gives a discount. 40% of each sale is paid into the nearest Marketplace's coffer. Heroes buy the best upgrade they can afford for each slot.

| Item | Shop | Tier | Price | Research | Effect |
|---|---|---|---|---|---|
| Iron Blade | Blacksmith | 1 | 60 | 80 | +4 damage |
| Padded Armor | Blacksmith | 1 | 50 | 80 | +6% armor, +15 health |
| Buckler | Blacksmith | 1 | 40 | 70 | +4% armor, +3% dodge |
| Steel Blade | Blacksmith | 2 | 150 | 200 | +9 damage |
| Chainmail | Blacksmith | 2 | 140 | 200 | +12% armor, +35 health |
| Kite Shield | Blacksmith | 2 | 120 | 180 | +8% armor, +30 health |
| Runed Blade | Blacksmith | 3 | 320 | 400 | +16 damage, +10% critical hits |
| Plate Armor | Blacksmith | 3 | 300 | 400 | +20% armor, +70 health |
| Aegis | Blacksmith | 3 | 260 | 380 | +10% armor, +10% magic resist |
| Healing Tonic | Marketplace | 1 | 25 | Free | Drunk when badly hurt: heals 55% |
| Trail Rations | Marketplace | 1 | 10 | 60 | Eaten between fights: heals 25% |
| Throwing Knives | Marketplace | 1 | 30 | 80 | Thrown in a fight for 300% damage |
| Greater Tonic | Marketplace | 2 | 60 | 180 | Drunk when badly hurt: full heal |
| Bravery Draught | Marketplace | 2 | 40 | 150 | Instead of fleeing, fights on with +20% damage |
| Fire Flask | Marketplace | 2 | 45 | 180 | Thrown in a fight: 200% damage in an area |
| Elixir of Life | Marketplace | 3 | 150 | 400 | Brings the hero back from death once at half health |
| Haste Potion | Marketplace | 3 | 70 | 300 | In a hard fight: attacks 35% faster for 15s |
| Giant's Brew | Marketplace | 3 | 90 | 320 | Against a tough foe: +50% damage for 15s |
| Ring of Warding | Magic Store | 1 | 80 | 100 | +15% magic resist |
| Ring of Might | Magic Store | 1 | 90 | 100 | +3 to the class main stat |
| Ring of Vigor | Magic Store | 1 | 80 | 100 | +3 CON |
| Ring of Spellguard | Magic Store | 2 | 180 | 220 | +30% magic resist |
| Ring of Swiftness | Magic Store | 2 | 180 | 220 | +4 DEX, +10% speed |
| Ring of Mending | Magic Store | 2 | 200 | 240 | Regenerates 1% health a second |
| Ring of the Archon | Magic Store | 3 | 380 | 450 | +3 to every stat |
| Ring of Fireblast | Magic Store | 3 | 400 | 450 | Spell: blasts an area for 200% damage every 12s |
| Ring of Lifebinding | Magic Store | 3 | 350 | 420 | +15% life steal |

## Combat

**Skill effects.** Most attack skills (hero and monster) carry an extra effect and trade some raw damage for it: **slow**, **bleed** (damage over time), **weaken** (less damage dealt), **expose** (more damage taken), **knockback**, **drag in**, **daze** (delays the target's next attack), **terrify** (makes the target flee), **drain** (heals the user), **chain** (jumps to more foes for 70%), **execute** (bonus damage to foes below 30% health), **ally shields**, **haste** and **cooldown cuts**. Slows, bleeds, weakens and exposes now work on heroes too. Each skill's effect is listed in the skill tables below.

**Gear shows on the hero.** Armor tiers add a quilted jerkin, mail with pauldrons, or gilded plate with a cape (leather and studs for Pathfinders, sashes, trimmed mantles and a gilded mantle for robed casters). Shields appear as a buckler, kite shield or glowing Aegis (casters get warding charms instead). Tier 2 weapons glint and tier 3 weapons are wreathed in runes. A tier 3 ring adds a faint golden aura.


- **Armor** reduces physical damage by its percentage; **magic resist** reduces magic damage. Both cap at 85%. Hexwrights, Friars, Gnarling Hexers and Elders, and Ash Wraiths deal magic damage; everything else is physical.
- **Dodge** gives a chance to avoid a hit entirely; **critical hits** deal double damage; **life steal** heals the attacker for part of the damage dealt.
- Ranged attackers fire projectiles; Hexwright hexes burst and splash nearby foes.
- Units lunge when they attack, flash when hit, and topple and fade when they die. Heroes have full attack motions: Sellswords swing with a slash trail, Hexwrights flare their staff over a rune circle, Pathfinders draw, nock and loose, and Friars swing a blazing lantern.
- Units push gently apart, so crowds spread into rings around a target instead of stacking into one pile.

## Monsters

Each family has its own AI, armor profile, skills and look. Monsters **level up by fighting** (up to level 8): each level adds 15% health and 12% damage. Some **evolve** into a stronger form once they reach a set level, but only after 20 seconds out of combat (no target and no damage taken), so keep pressure on veterans. Monster health and damage also scale with game time (×(1 + minutes ÷ 20)).

| Family | AI | Behaviour |
|---|---|---|
| Gnarlings | Pack | Regroup when alone. A nearby Warchief gives +25% damage; Hexers heal allies. The warren gathers until a Warchief rises, then sends a **warband** at your town, but only if the band's strength (health × damage per second) is at least 70% of your heroes and guards combined; otherwise its scouts wait. A marching warband routs back home if its Warchief dies, it loses half its warriors, or defenders near it are twice its strength. |
| Bog Hulks | Ambush | Lurk near the mire, hit hard, regenerate, and sink back to heal when badly hurt. A hungry hulk sometimes leaves to smash the nearest house. |
| Ash Wraiths | Kite | Strike from range, back away from attackers, hunt the weakest hero, hard to hit. During **ash storms** every wraith hunts your heroes. |
| Sewer vermin | Swarm | Swarm in numbers and scatter when friends fall; a Rat King rallies them (+25% damage). Grates build up rats, then they burst out toward houses. |
| Frost Trolls | Troll | Guard the den but chase further than hulks. **Charge** at foes from range, knocking them down and stunning them; never retreat, and **rage** below half health (40% faster attacks). A hungry troll sometimes stomps out to smash the nearest house. Evolve into Frost Giants. |
| Rime Wisps | Wisp | Drift in a **flock** with other wisps. Frost bolts **slow** heroes, they **blink away** when a fighter closes in, and **burst** in a chilling blast when destroyed. During **blizzards** every wisp hunts your heroes. Evolve into Rime Specters. |
| Imps | Arson | Go for your **buildings** rather than your heroes and **set them on fire** (burning buildings lose health for 6 s). Scatter from heroes unless they outnumber them two to one. They gather in the Ember Rift until it **erupts**; later eruptions are led by a **Magma Fiend**. |
| Spiders | Stalker / web | **Web Spinners** keep their distance and spit webs that badly slow heroes. Broodlings, Widow Hunters and Broodmothers **hunt the most isolated hero** and rush slowed heroes 50% faster. Broodlings lie still near the nest; the nest **spits broodlings** at heroes who come within 170 px and sends **hunting parties**. |
| Undead | Relentless | Never retreat, march on buildings, and Bonewalkers may reassemble once when destroyed. Graveyards raise waves of dead. |
| True wanderers | Mimic, scavenger, colossus, duelist, tracker | Belong to no lair and roam every region: Fetchlings, Ossuary Crawlers, the Cairnback, Oathless Riders and Dirgehounds. See [True wanderers](#true-wanderers). |

### Monster base stats

| Monster | Family | Health | Damage | Attack every | Range | Speed | Armor | Magic resist | Magic | Evolves into (level) | Notes |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Gnarling Cutter | gnar | 42 | 6 | 1 s | Melee | 58 | 10% | 0% | No | Gnarling Brute (3) | — |
| Gnarling Slinger | gnar | 30 | 5 | 1.4 s | 110 | 60 | 5% | 0% | No | Gnarling Sharpeye (4) | — |
| Gnarling Hexer | gnar | 36 | 4 | 1.6 s | 90 | 52 | 0% | 30% | Yes | Gnarling Elder Hexer (4) | heals allies for 10 |
| Gnarling Brute | gnar | 110 | 13 | 1.1 s | Melee | 55 | 30% | 0% | No | Gnarling Warchief (6) | — |
| Gnarling Sharpeye | gnar | 60 | 11 | 1.1 s | 150 | 60 | 10% | 5% | No | — | — |
| Gnarling Elder Hexer | gnar | 80 | 8 | 1.4 s | 100 | 52 | 5% | 45% | Yes | — | heals allies for 25 |
| Gnarling Warchief | gnar | 260 | 15 | 1.1 s | Melee | 56 | 30% | 10% | No | Goblin War Leader (4, or village size 3; one per map) | +25% damage aura for its family |
| Goblin War Leader | gnar | 560 | 24 | 1.1 s | Melee | 58 | 40% | 15% | No | — | +25% damage aura; gathers every village into one army |
| Bog Hulk | hulk | 190 | 17 | 1.4 s | Melee | 34 | 45% | 0% | No | Mire Titan (4) | regenerates 3%/s out of combat |
| Mire Titan | hulk | 480 | 32 | 1.6 s | Melee | 30 | 55% | 5% | No | — | regenerates 3%/s out of combat |
| Ash Wraith | wraith | 85 | 8 | 1.3 s | 90 | 66 | 30% | 0% | Yes | Ash Revenant (4) | 12% dodge |
| Ash Revenant | wraith | 190 | 15 | 1.1 s | 120 | 72 | 50% | 15% | Yes | — | 20% dodge |
| Sewer Rat | rat | 20 | 4 | 0.7 s | Melee | 74 | 0% | 0% | No | Plague Rat (3) | — |
| Plague Rat | rat | 55 | 8 | 0.8 s | Melee | 70 | 10% | 20% | No | Rat King (6) | — |
| Rat King | rat | 200 | 15 | 0.9 s | Melee | 60 | 25% | 20% | No | — | +25% damage aura for its family |
| Gutter Roach | rat | 14 | 3 | 0.5 s | Melee | 90 | 15% | 0% | No | — | — |
| Sewer Ooze | rat | 60 | 6 | 1.2 s | Melee | 38 | 0% | 30% | No | — | regenerates 2%/s out of combat |
| Bone Archer | bone | 50 | 8 | 1.4 s | 130 | 46 | 15% | 10% | No | — | 30% chance to reassemble |
| Grave Ghoul | bone | 70 | 8 | 0.8 s | Melee | 64 | 10% | 10% | No | — | — |
| Bonewalker | bone | 75 | 9 | 1.1 s | Melee | 46 | 25% | 10% | No | Grave Knight (4) | 50% chance to reassemble |
| Frost Troll | frost | 175 | 16 | 1.3 s | Melee | 40 | 40% | 5% | No | Frost Giant (4) | regenerates 4%/s out of combat |
| Frost Giant | frost | 450 | 30 | 1.5 s | Melee | 34 | 50% | 10% | No | — | regenerates 3%/s out of combat |
| Rime Wisp | frost | 75 | 8 | 1.2 s | 100 | 70 | 15% | 30% | Yes | Rime Specter (4) | 15% dodge |
| Rime Specter | frost | 175 | 15 | 1.1 s | 125 | 74 | 35% | 45% | Yes | — | 20% dodge |
| Cinder Imp | imp | 34 | 6 | 0.8 s | Melee | 80 | 5% | 10% | No | Magma Fiend (5) | — |
| Flamecaller Imp | imp | 30 | 6 | 1.4 s | 100 | 66 | 0% | 20% | Yes | Magma Fiend (5) | — |
| Magma Fiend | imp | 220 | 16 | 1.1 s | Melee | 54 | 30% | 25% | No | — | +25% damage aura for its family |
| Broodling | spider | 24 | 4 | 0.6 s | Melee | 86 | 5% | 0% | No | Widow Hunter (3) | — |
| Web Spinner | spider | 45 | 7 | 1.3 s | 110 | 62 | 5% | 10% | No | Broodmother (5) | — |
| Widow Hunter | spider | 95 | 12 | 0.9 s | Melee | 82 | 15% | 5% | No | Broodmother (6) | 10% dodge |
| Broodmother | spider | 270 | 15 | 1.2 s | Melee | 48 | 30% | 15% | No | — | +25% damage aura for its family |
| Grave Knight | bone | 220 | 20 | 1.2 s | Melee | 44 | 55% | 15% | No | — | 50% chance to reassemble |
| Fetchling | fetch | 90 | 8 | 1.1 s | Melee | 62 | 15% | 15% | No | — | copies the first hero it meets (see below) |
| Ossuary Crawler | ossuary | 120 | 10 | 1.2 s | Melee | 45 | 35% | 10% | No | Ossuary Wyrm (5) | eats corpses to heal and level |
| Ossuary Wyrm | ossuary | 320 | 18 | 1.3 s | 110 | 42 | 45% | 15% | No | — | eats corpses to heal and level |
| Cairnback | colossus | 1200 | 40 | 2 s | Melee | 24 | 60% | 30% | No | — | ground slam, shell, pays spoils |
| Oathless Rider | rider | 220 | 15 | 1.2 s | Melee | 78 | 40% | 10% | No | — | duels the highest-level hero |
| Dirgehound | hound | 50 | 6 | 0.9 s | Melee | 88 | 10% | 0% | No | — | bites bleed; packs of 3 or 4 |

## Monster stat ranges

Sampled from 1500 freshly spawned level 1 monsters of each kind at the start of a game, using the game's own code. The spread comes from the random level 1 passive skill; loot is randomized between 60% and 140% of base. Monsters spawned by graveyards have **60% of normal health and damage**. Everything also scales up with game time and monster level as described above.

| Monster | Health | Damage per hit | Attacks per second | Range | Move speed | Gold dropped |
|---|---|---|---|---|---|---|
| Gnarling Cutter | 42 – 48 (typical 42–48) | 6 | 1 – 1.11 (typical 1–1.11) | 6 | 58 | 5 – 11 (typical 5–11) |
| Gnarling Slinger | 30 – 35 (typical 30–35) | 5 | 0.71 – 0.79 (typical 0.71–0.79) | 110 | 60 | 4 – 10 (typical 5–9) |
| Gnarling Hexer | 36 – 41 (typical 36–41) | 4 | 0.63 – 0.69 (typical 0.63–0.69) | 90 | 52 | 6 – 14 (typical 7–13) |
| Gnarling Brute | 110 – 126 (typical 110–126) | 13 | 0.91 – 1.01 (typical 0.91–1.01) | 7 | 55 | 11 – 25 (typical 12–24) |
| Gnarling Sharpeye | 60 – 69 (typical 60–69) | 11 | 0.91 – 1.01 (typical 0.91–1.01) | 150 | 60 | 10 – 22 (typical 11–21) |
| Gnarling Elder Hexer | 80 – 92 (typical 80–92) | 8 | 0.71 – 0.79 (typical 0.71–0.79) | 100 | 52 | 12 – 28 (typical 14–26) |
| Gnarling Warchief | 260 – 299 (typical 260–299) | 15 | 0.91 – 1.01 (typical 0.91–1.01) | 8 | 56 | 36 – 84 (typical 41–80) |
| Bog Hulk | 190 | 17 – 19.5 (typical 17–19.5) | 0.71 | 8 | 34 | 18 – 42 (typical 20–40) |
| Mire Titan | 480 | 32 – 36.8 (typical 32–36.8) | 0.63 | 10 | 30 | 54 – 126 (typical 61–118) |
| Ash Wraith | 85 | 8 – 9 (typical 8–9) | 0.77 | 90 | 66 | 13 – 31 (typical 15–29) |
| Ash Revenant | 190 | 15 – 16.8 (typical 15–16.8) | 0.91 | 120 | 72 | 30 – 70 (typical 35–66) |
| Sewer Rat | 20 | 4 – 4.6 (typical 4–4.6) | 1.43 | 4 | 74 – 89 (typical 74–89) | 2 – 4 (typical 2–4) |
| Plague Rat | 55 | 8 – 9.2 (typical 8–9.2) | 1.25 | 5 | 70 – 84 (typical 70–84) | 4 – 8 (typical 4–8) |
| Rat King | 200 | 15 – 17.3 (typical 15–17.3) | 1.11 | 7 | 60 – 72 (typical 60–72) | 24 – 56 (typical 27–53) |
| Gutter Roach | 14 | 3 – 3.4 (typical 3–3.4) | 2 | 4 | 90 – 108 (typical 90–108) | 1 – 3 (typical 1–3) |
| Sewer Ooze | 60 | 6 – 6.9 (typical 6–6.9) | 0.83 | 5 | 38 – 46 (typical 38–46) | 4 – 8 (typical 4–8) |
| Bone Archer | 50 | 8 – 9 (typical 8–9) | 0.71 | 130 | 46 | 7 – 17 (typical 8–16) |
| Grave Ghoul | 70 | 8 – 9 (typical 8–9) | 1.25 | 5 | 64 | 7 – 17 (typical 8–16) |
| Bonewalker | 75 | 9 – 10.1 (typical 9–10.1) | 0.91 | 6 | 46 | 7 – 17 (typical 8–16) |
| Frost Troll | 175 – 201 (typical 175–201) | 16 | 0.77 | 8 | 40 | 18 – 42 (typical 20–39) |
| Frost Giant | 450 – 518 (typical 450–518) | 30 | 0.67 | 10 | 34 | 54 – 126 (typical 61–118) |
| Rime Wisp | 75 – 86 (typical 75–86) | 8 | 0.83 | 100 | 70 | 13 – 31 (typical 15–29) |
| Rime Specter | 175 – 201 (typical 175–201) | 15 | 0.91 | 125 | 74 | 30 – 70 (typical 34–66) |
| Cinder Imp | 34 | 6 – 6.7 (typical 6–6.7) | 1.25 | 5 | 80 – 96 (typical 80–96) | 4 – 8 (typical 4–8) |
| Flamecaller Imp | 30 | 6 – 6.7 (typical 6–6.7) | 0.71 | 100 | 66 – 79 (typical 66–79) | 4 – 10 (typical 5–9) |
| Magma Fiend | 220 | 16 – 17.9 (typical 16–17.9) | 0.91 | 8 | 54 – 65 (typical 54–65) | 24 – 56 (typical 27–53) |
| Broodling | 24 | 4 | 1.67 | 5 | 86 – 103 (typical 86–103) | 2 – 4 (typical 2–4) |
| Web Spinner | 45 | 7 | 0.77 | 110 | 62 – 74 (typical 62–74) | 6 – 14 (typical 7–13) |
| Widow Hunter | 95 | 12 | 1.11 | 6 | 82 – 98 (typical 82–98) | 10 – 22 (typical 11–21) |
| Broodmother | 270 | 15 | 0.83 | 8 | 48 – 58 (typical 48–58) | 36 – 84 (typical 40–79) |
| Grave Knight | 220 | 20 – 22.4 (typical 20–22.4) | 0.83 | 8 | 44 | 24 – 56 (typical 27–53) |

## Monster skills

Monsters learn a skill at levels **1, 3, 5 and 7** (one of three options per level, picked at random), as they level up by fighting. Level 1 skills are always passives. Each family shares a skill pool, so every member of the family can roll any of them.

**How monsters use skills:** monsters fire an active skill as soon as its cooldown is ready and its condition is met (a foe in reach for attacks, low health for self-heals and shields, allies nearby for buffs). Stuns do not work on buildings.


**Quick look at each family:**

| Family | Fights like | Watch out for |
|---|---|---|
| Gnarlings | Cowardly pack fighters that buff each other and gang up. | Pack buffs (War Drum, Warlord's Shout) make a big gnarling mob hit far harder. Break the pack and the buffs go with it. |
| Bog Hulks | Slow, tanky brutes that stun and crush everything around them. | Area stuns (Swamp Grasp, Quagmire, Earthquake) and one huge single hit (Swallow). Keep fragile heroes out of melee range. |
| Ash Wraiths | Fragile, slippery casters that burn from a distance. | Ranged area blasts (Cinder Storm, Pyre) and Phase Shift, which hops away from melee. Fast heroes and archers catch them best. |
| Sewer vermin | Fast swarms that grow dangerous in numbers. | Speed and attack speed passives, plus King's Decree, which turns a whole swarm into a real threat. |
| Frost | Trolls that crush and freeze, and wisps that shatter from afar. | Avalanche and Blizzard stun whole groups; Ice Tomb makes a wounded troll nearly unkillable for a few seconds. |
| Imps | Fast, fiery swarms that come all at once. | Kindle and Hellfire Pact buff the whole swarm; Eruption and Firebomb punish heroes who stand together. |
| Spiders | Ambushers that pin heroes down and bite hard. | Web Shot and Cocoon stun a hero for up to 3 seconds while the rest of the brood piles on. Neurotoxin hits very hard. |
| Undead | Sturdy undead that heal, wall up and hit hard late. | Self-saves (Marrow Mend, Unholy Bulwark) make them hard to finish, and Soul Reap hits like a truck. |

**How to read the lists:** each level shows the three skills a monster can roll there; it gets exactly one. *Passive* skills are always on. *Active* skills show how often they can fire. Damage is a percentage of the monster's normal hit.

### Gnarlings

*Cowardly pack fighters that buff each other and gang up.*

**Used by:** Gnarling Cutter, Gnarling Slinger, Gnarling Hexer, Gnarling Brute, Gnarling Sharpeye, Gnarling Elder Hexer, Gnarling Warchief.

**Level 1** (learns one):

- **Dirty Fighter** · *Passive* · +12% critical hit chance.
- **Twitchy** · *Passive* · +10% attack speed.
- **Scavenger** · *Passive* · +15% health.

**Level 3** (learns one):

- **Pack Tactics** · *Active, every 15 s* · Allies nearby get +20% damage for 6 s.
- **Sneaky** · *Passive* · +15% dodge.
- **Gnarl Grit** · *Passive* · +10% armor.

**Level 5** (learns one):

- **War Drum** · *Active, every 20 s* · Allies nearby get +30% damage for 8 s.
- **Smoke Bomb** · *Active, every 16 s* · Strikes everything around it for 20% damage, stunning for 1.5 s.
- **Frenzy** · *Passive* · +20% attack speed.

**Level 7** (learns one):

- **Warlord's Shout** · *Active, every 25 s* · Allies nearby get +40% damage and 20% less damage taken for 8 s.
- **Bloodfury** · *Passive* · +20% life steal.
- **Gang Up** · *Active, every 10 s* · Blasts the target area for 127% damage; exposes (+20% damage taken) for 5 s.

### Bog Hulks

*Slow, tanky brutes that stun and crush everything around them.*

**Used by:** Bog Hulk, Mire Titan.

**Level 1** (learns one):

- **Crushing Weight** · *Passive* · +15% damage.
- **Mud Hide** · *Passive* · +10% armor.
- **Bog Regrowth** · *Passive* · +1% health regen per second.

**Level 3** (learns one):

- **Swamp Grasp** · *Active, every 14 s* · Strikes everything around it for 40% damage, stunning for 2 s.
- **Thick Moss** · *Passive* · +15% magic resist.
- **Belly Flop** · *Active, every 10 s* · Strikes everything around it for 119% damage; knocks foes back.

**Level 5** (learns one):

- **Quagmire** · *Active, every 18 s* · Blasts the target area for 30% damage, stunning for 2.5 s.
- **Bog Rage** · *Passive* · +25% damage.
- **Rotting Spores** · *Active, every 8 s* · Strikes everything around it for 68% damage; bleeds for 30% damage per second for 5 s, weakens (−15% damage) for 5 s.

**Level 7** (learns one):

- **Earthquake** · *Active, every 20 s* · Strikes everything around it for 200% damage, stunning for 1.5 s.
- **Primordial** · *Passive* · +30% health, +1% health regen per second.
- **Swallow** · *Active, every 16 s* · Hits for 320% damage; heals itself for 50% of the damage.

### Ash Wraiths

*Fragile, slippery casters that burn from a distance.*

**Used by:** Ash Wraith, Ash Revenant.

**Level 1** (learns one):

- **Ashen Heart** · *Passive* · +12% damage.
- **Fade** · *Passive* · +10% dodge.
- **Chill Aura** · *Passive* · +10% magic resist, +5% life steal.

**Level 3** (learns one):

- **Wail** · *Active, every 15 s* · Strikes everything around it for 50% damage, stunning for 1.2 s.
- **Ember Volley** · *Active, every 9 s* · Fires 3 shots at different foes for 68% each; bleeds for 20% damage per second for 5 s.
- **Drain** · *Passive* · +20% life steal.

**Level 5** (learns one):

- **Cinder Storm** · *Active, every 12 s* · Blasts the target area for 111% damage; weakens (−20% damage) for 5 s.
- **Phase Shift** · *Active, every 10 s* · Leaps away when an enemy gets close.
- **Haunting** · *Passive* · +20% damage.

**Level 7** (learns one):

- **Pyre** · *Active, every 18 s* · Blasts the target area for 150% damage; bleeds for 35% damage per second for 5 s.
- **Soul Rend** · *Active, every 14 s* · Hits for 280% damage; heals itself for 40% of the damage.
- **Wraithform** · *Active, every 30 s* · Below 40% health, takes 50% less damage for 4 s.

### Frost (trolls and wisps)

*Trolls that crush and freeze, and wisps that shatter from afar.*

**Used by:** Frost Troll, Frost Giant, Rime Wisp, Rime Specter.

**Level 1** (learns one):

- **Frozen Hide** · *Passive* · +10% armor.
- **Cold Blood** · *Passive* · +1% health regen per second.
- **Glacial Bulk** · *Passive* · +15% health.

**Level 3** (learns one):

- **Frost Breath** · *Active, every 12 s* · Blasts the target area for 77% damage; slows by 35% for 4 s.
- **Ice Shards** · *Active, every 9 s* · Fires 3 shots at different foes for 60% each; slows by 20% for 4 s.
- **Thick Fur** · *Passive* · +15% magic resist.

**Level 5** (learns one):

- **Avalanche** · *Active, every 18 s* · Strikes everything around it for 40% damage, stunning for 2.2 s.
- **Winter's Fury** · *Passive* · +25% damage.
- **Shatter** · *Active, every 12 s* · Hits for 224% damage; +80% damage to foes below 30% health.

**Level 7** (learns one):

- **Blizzard** · *Active, every 20 s* · Blasts the target area for 160% damage, stunning for 1 s.
- **Ice Tomb** · *Active, every 30 s* · Below 40% health, takes 60% less damage for 4 s.
- **Permafrost** · *Passive* · +30% health, +10% armor.

### Imps

*Fast, fiery swarms that come all at once.*

**Used by:** Cinder Imp, Flamecaller Imp, Magma Fiend.

**Level 1** (learns one):

- **Hot Blood** · *Passive* · +12% damage.
- **Flicker** · *Passive* · +20% speed.
- **Ember Skin** · *Passive* · +12% magic resist.

**Level 3** (learns one):

- **Fire Spit** · *Active, every 8 s* · Fires 2 shots at different foes for 77% each; bleeds for 25% damage per second for 5 s.
- **Kindle** · *Active, every 14 s* · Allies nearby get +25% damage for 6 s.
- **Scorch** · *Passive* · +12% critical hit chance.

**Level 5** (learns one):

- **Firebomb** · *Active, every 12 s* · Blasts the target area for 102% damage; knocks foes back.
- **Cackle** · *Passive* · +20% attack speed.
- **Blink Fire** · *Active, every 10 s* · Leaps away when an enemy gets close.

**Level 7** (learns one):

- **Eruption** · *Active, every 18 s* · Strikes everything around it for 144% damage; knocks foes back, bleeds for 20% damage per second for 5 s.
- **Hellfire Pact** · *Active, every 22 s* · Allies nearby get +40% damage and 20% less damage taken for 8 s.
- **Infernal** · *Passive* · +15% life steal, +15% damage.

### Spiders

*Ambushers that pin heroes down and bite hard.*

**Used by:** Broodling, Web Spinner, Widow Hunter, Broodmother.

**Level 1** (learns one):

- **Venom Fangs** · *Passive* · +12% critical hit chance.
- **Skitter** · *Passive* · +20% speed.
- **Chitin** · *Passive* · +10% armor.

**Level 3** (learns one):

- **Web Shot** · *Active, every 12 s* · Blasts the target area for 30% damage, stunning for 2 s.
- **Pounce** · *Active, every 10 s* · Hits for 170% damage; delays their next attack by 1 s.
- **Many Eyes** · *Passive* · +12% dodge.

**Level 5** (learns one):

- **Venom Spray** · *Active, every 10 s* · Strikes everything around it for 77% damage; bleeds for 30% damage per second for 5 s, weakens (−15% damage) for 5 s.
- **Brood Call** · *Active, every 16 s* · Allies nearby get +30% damage for 6 s.
- **Leech Bite** · *Passive* · +15% life steal.

**Level 7** (learns one):

- **Cocoon** · *Active, every 20 s* · Blasts the target area for 50% damage, stunning for 3 s.
- **Neurotoxin** · *Active, every 14 s* · Hits for 272% damage; slows by 45% for 5 s.
- **Queen's Brood** · *Passive* · +30% health, +15% attack speed.

### Sewer vermin (rats, roaches, ooze)

*Fast swarms that grow dangerous in numbers.*

**Used by:** Sewer Rat, Plague Rat, Rat King, Gutter Roach, Sewer Ooze.

**Level 1** (learns one):

- **Sharp Teeth** · *Passive* · +15% damage.
- **Scurry** · *Passive* · +20% speed.
- **Diseased Bite** · *Passive* · +8% life steal.

**Level 3** (learns one):

- **Plague Cloud** · *Active, every 9 s* · Strikes everything around it for 51% damage; bleeds for 30% damage per second for 5 s.
- **Swarm Call** · *Active, every 14 s* · Allies nearby get +25% damage for 6 s.
- **Tough Hide** · *Passive* · +25% health.

**Level 5** (learns one):

- **Frenzied Bite** · *Passive* · +25% attack speed.
- **Rabid** · *Passive* · +15% life steal.
- **Burrow** · *Active, every 12 s* · Leaps away when an enemy gets close.

**Level 7** (learns one):

- **King's Decree** · *Active, every 22 s* · Allies nearby get +40% damage and 20% less damage taken for 8 s.
- **Pestilence** · *Active, every 14 s* · Strikes everything around it for 102% damage; weakens (−25% damage) for 5 s.
- **Gnawing Horde** · *Active, every 10 s* · Fires 4 shots at different foes for 85% each; bleeds for 15% damage per second for 5 s.

### Undead (bonewalkers, archers, ghouls, knights)

*Sturdy undead that heal, wall up and hit hard late.*

**Used by:** Bone Archer, Grave Ghoul, Bonewalker, Grave Knight.

**Level 1** (learns one):

- **Heavy Bones** · *Passive* · +12% damage.
- **Brittle Armor** · *Passive* · +10% armor.
- **Grave Chill** · *Passive* · +10% magic resist.

**Level 3** (learns one):

- **Rattle** · *Active, every 9 s* · Strikes everything around it for 77% damage; delays their next attack by 0.7 s.
- **Marrow Mend** · *Active, every 25 s* · Below 40% health, heals 30% of max health.
- **Hollow** · *Passive* · +15% magic resist.

**Level 5** (learns one):

- **Bone Spear** · *Active, every 9 s* · Fires 2 shots at different foes for 119% each; exposes (+20% damage taken) for 5 s.
- **Death March** · *Passive* · +20% speed, +10% damage.
- **Dread Aura** · *Active, every 16 s* · Strikes everything around it for 20% damage, stunning for 1.5 s.

**Level 7** (learns one):

- **Soul Reap** · *Active, every 12 s* · Hits for 280% damage; heals itself for 40% of the damage.
- **Unholy Bulwark** · *Active, every 30 s* · Below 40% health, takes 50% less damage for 5 s.
- **Necrotic Wave** · *Active, every 14 s* · Blasts the target area for 128% damage; weakens (−25% damage) for 5 s.

### True wanderers (skills)

Each true wanderer kind has its own pool. A Fetchling also gets one copied active skill from the hero it imitates, at 60% power.

**Fetchling.** Level 1: Borrowed Skin (+15% health), Mirror Sheen (+10% dodge), Echo (10% faster attacks). Level 3: Shadow Step (hops away from melee, every 10 s), Stolen Edge (+20% damage), Mock Strike (200% hit, every 9 s). Level 5: Reflection (below 40% health, takes 50% less damage for 4 s, every 25 s), Doppel Fury (20% faster attacks), Hollow Grin (30% damage and a 1.2 s stun around it, every 14 s). Level 7: Perfect Copy (+30% damage, +20% health), Shatter Mirror (180% blast at the target, every 18 s), Usurp (300% hit, every 14 s).

**Ossuary Crawler and Wyrm.** Level 1: Bone Plating (+10% armor), Marrow Hunger (10% life steal), Long Spine (+15% health). Level 3: Rib Snap (180% hit, every 9 s), Grave Gorge (heals 30% below 40% health, every 25 s), Many Legs (+20% speed). Level 5: Shard Spray (3 shards at 90%, every 10 s), Ossify (below 40% health, takes 50% less damage for 4 s, every 28 s), Tail Sweep (120% around it, every 12 s). Level 7: Charnel Maw (340% hit, every 14 s), Ossuary Bulk (+30% health, +10% armor), Grave Dust (40% damage and a 1.5 s stun around it, every 18 s).

**Cairnback.** Level 1: Ancient Moss (regenerates 0.5%/s), Stone Shell (+5% armor), Deep Roots (+10% health). Level 3: Tremor (60% around it, every 14 s), Shell Bash (180% hit, every 10 s), Weathered (+10% magic resist). Level 5: Rockfall (120% at the target, every 16 s), Slow Fury (+20% damage), Cairn Ward (below 30% health, takes 50% less damage for 4 s, every 40 s). Level 7: Mountain Step (150% and a 1 s stun around it, every 20 s), Old as Stone (+30% health), Rubble Hail (4 stones at 80%, every 12 s).

**Oathless Rider.** Level 1: Rusted Plate (+10% armor), Grim Seat (+15% health), Spurred (+15% speed). Level 3: Lance Charge (200% hit with knockback, every 9 s), Broken Oath (+20% damage), Iron Will (below 40% health, takes 40% less damage for 4 s, every 25 s). Level 5: Trample (110% and a 1 s stun around it, every 12 s), Duelist's Eye (+15% crit), Grave Steed (regenerates 1%/s). Level 7: Oathbreaker (340% hit, +100% against heroes below 30% health, every 14 s), Dread Herald (30% damage around it and terrifies for 2 s, every 18 s), Undying Vow (+30% health, +10% armor).

**Dirgehound.** Level 1: Keen Nose (+10% speed), Gaunt (+10% dodge), Sharp Fangs (+15% damage). Level 3: Hamstring (140% hit that slows by 35%, every 9 s), Pack Hunger (10% life steal), Thick Ruff (+20% health). Level 5: Rend (160% hit with a heavy bleed, every 10 s), Dirge (pack +25% damage for 6 s, every 16 s), Lope (15% faster attacks). Level 7: Throat Bite (280% hit, +100% against heroes below 30% health, every 12 s), Grey Pack (+25% health, +10% damage), Mournful Howl (30% damage around it and terrifies for 1.5 s, every 18 s).

## Spawners and lairs

**Guards and roamers.** Every lair keeps at least 2 of its monsters close as **guards**. Most of the rest become **roamers**: they range 250 to 950 px into the wilds, heading for the emptiest spots (furthest from lairs and other monsters) and staying more than 420 px from your buildings. If a lair loses all its guards, a roamer within 500 px returns to guard it. Gnarlings go about on their own: guards mill around the village and each roamer picks its own spot, so they no longer trail behind a leader or the Warchief. The Warchief only gathers them for a **raid** or to **defend the village**: while a hero or a Keep guard is within 320 px of the Warchief's seat, every goblin at home that isn't already fighting gathers loosely around the Warchief (45 to 110 px out). In a 15-minute test, goblins within 50 px of an idle Warchief dropped from about 18 to under 1.

![A Gnarling Warchief (selected) at the edge of its village, with its goblins spread out across the meadow instead of packed around it](models/screenshot-goblins-roam.png) Roaming trolls and bog hulks don't hold back from fights far from their lair.

**Leash.** Monsters don't chase forever. When a monster picks a foe it remembers where the chase began; once it gets further than its leash from that spot, it gives up, walks back, and ignores that foe for 4 to 7 seconds. Each kind of monster has its own base leash, and every monster rolls its own leash at 65% to 135% of that base: ambushers (bog lurkers) 220 px, web spinners 200, stalkers 260, trolls 300, wisps 340, kiters 380, swarms 420, packs (gnarlings) 480, arsonists (imps) 520, and relentless monsters 750. Raiders marching on the town, monsters hunting a set target, and haunting spirits ignore the leash.

**Turning on defenders.** A monster attacking a building watches for defenders. If a hero, guard or pet has hit it in the last 3 seconds and is within 260 px, it has a 45% chance each time it thinks (every 0.4 to 0.8 s) to drop the building and go after that attacker. A hero or guard standing right next to it gives a 20% chance. Some monsters are **single-minded** and never turn from a building; each monster rolls this once: relentless (undead) 55%, trolls 40%, arsonists (imps) 35%, ambushers (bog hulks) 30%, packs (gnarlings) 15%, swarms 10%, and others 20%. Their info panel says so.

**Wandering monsters.** Some monsters belong to no lair at all. Every 22 to 38 seconds, a band of 1 to 3 monsters appears in the wilds if fewer than 14 are alive (+2 per Keep tier above 1, +1 per 10 minutes, up to +4). Bands appear 800 to 1600 px from the Keep, at least 650 px from your buildings and well clear of lairs and heroes, and **12 bands** appear at the start of the game. The cap only limits later bands, so the wilds start crowded and refill as monsters die.

Wandering bands are **not tied to the region**. Any lair kind in the game can send a band into any region: gnarlings, bog hulks, ash wraiths, frost trolls, rime wisps, imps, spiders, and more rarely the undead and the sewer swarm. Each kind starts with a weight of 1 (undead and sewer 0.6), and every lair of that kind on the current map adds 1 more, so each region still leans toward its own monsters:

| Region | Most common wanderers | Share from its own lair kinds |
|---|---|---|
| Hollowmere Vale | Gnarlings, bog hulks, ash wraiths | about 68% |
| Frostfang Reach | Frost trolls, rime wisps, gnarlings | about 68% |
| Emberscar | Ash wraiths, imps | about 59% |
| Gloomweald | Spiders, bog hulks | about 62% |

Each band is one monster kind. For the first 15 minutes only the two weakest kinds of a lair wander, and bosses never do. A band drifts 150 to 400 px at a time behind its leader, staying 600 px from your buildings. Wanderers never attack buildings, won't chase more than about 300 px from their band's ground, and give up a chase beyond 420 px. They exist to give exploring heroes something to find. At the start of a game about 42 to 50 wanderers are out (lair kinds and true wanderers together; before 0.88.19 it was 10 to 16), and every region shows monsters from other regions.

![Wanderers from every region crossing Frostfang Reach: imps, gnarlings, spiders, bog hulks, ash wraiths and bonewalkers](models/screenshot-wanderers.png)

### True wanderers

Five kinds of monster belong to no lair and can turn up in **every region**. They keep their own clock, separate from the lair kinds above: every 30 to 50 seconds (sooner as the game goes on) a new band appears if fewer than 3 bands are out (+1 per Keep tier, +1 per 6 minutes, up to +4). **12 bands** appear at the start of the game. Each region favours a couple of them: Hollowmere Vale gets Oathless Riders ×1.8 and Dirgehounds ×1.5, Frostfang Reach Dirgehounds ×2.2 and Fetchlings ×1.5, Emberscar Ossuary Crawlers ×2 and Riders ×1.6, and Gloomweald Fetchlings ×2.2 and Crawlers ×1.6. Every kind can still turn up anywhere. They use the same spawn spots and the same rule about keeping away from your town, and none of them ever attacks a building.

| Monster | Appears from | Band | What it does |
|---|---|---|---|
| **Fetchling** | 8 min | 1 | A shadow with no shape of its own. It **copies the first hero it meets** (within 220 px, or whoever hits it first): that hero's range, magic or weapon damage, armor, magic resist and speed, and one of its active skills at 60% power. Its health, damage, threat and rewards scale with that hero's level. It keeps the form after that hero leaves. |
| **Ossuary Crawler** | 8 min | 1–2 | A long beast of bone that **eats corpses** (monster or hero) within 400 px, never inside town. Eating takes 2 s, heals 30% and gives a level, up to 8. With no meal nearby it drifts toward heroes fighting within 700 px. It never starts a fight, but bites anyone who attacks it or stands over its meal. At level 5 it evolves into an **Ossuary Wyrm** that spits bone from range. Gravebinders can't raise a corpse the crawler has eaten, and they never raise fallen heroes. |
| **Cairnback** | 15 min | 1 (only one at a time) | A huge stone-shelled beast with a ruin on its back. It **walks half circles around the Keep** well outside the town (at least 700 px past your furthest building) and never stops or chases. Other monsters are pushed out of its path. It only fights if attacked: it strikes heroes in reach and every 6 s **slams the ground** (80% damage and a 1.5 s stun to everyone within 60 px of its edge). The first time it drops below half health it **pulls into its shell** for 5 s and takes 80% less damage. Killing it pays **spoils like a lair**, split the same way. The first arrives 15 to 17 minutes in; the next comes 4 to 7 minutes after one dies. |
| **Oathless Rider** | 6 min | 1 (two at most) | A rider on a skeletal horse that **challenges the highest-level hero it can see** (within 500 px, outside town) and rides it down, ignoring the wanderer leash. Every 8 s it **shoves away** other heroes within reach (50% damage and a knockback). If its target escapes (gets 850 px away, goes indoors, vanishes or reaches town) it gains +10% damage (up to 3 times) and prefers that hero next time. After winning a duel it rests for 30 s. Worth 150 experience. |
| **Dirgehounds** | 4 min | 3–4 | Heroes leave a **scent trail** outside town (a mark every second, lasting 60 s). The pack leader follows any trail it crosses to the hero at a run, even out of sight. When the pack reaches a hero, a hound **howls** (once every 20 s) and every other wandering monster within 500 px joins the fight. Bites cause bleeding. When half the pack is dead, the rest scatter. |


Every spawner releases monsters on a **semi-random timer**: usually 70–170% of its base interval, sometimes (20%) a quick follow-up at 30–60%, and occasionally (15%) a pair at once. Intervals shrink as the game goes on (÷(1 + minutes ÷ 7)). Each spawner keeps at most its cap of monsters at home.

Destroying a spawner pays **spoils** to the heroes who destroyed it, scaling with its health and threat and growing with game time (×(1 + minutes ÷ 30), ±15%). The hero who lands the killing blow keeps about half; other heroes within 220 px split the rest and share some experience. The usual guild tax applies.

| Spawner | Health | Armor | Magic resist | Spawns (weight) | Home cap | Base interval | Spoils at game start |
|---|---|---|---|---|---|---|---|
| Gnarling Town | 450 | 20% | 0% | Gnarling Cutter (5), Gnarling Slinger (4), Gnarling Hexer (2) | 8 | 18 s | 100–136 |
| Bog Hulk Mire | 900 | 30% | 10% | Bog Hulk (1) | 3 | 38 s | 211–285 |
| Ash Cairn | 800 | 50% | 20% | Ash Wraith (1) | 3 | 30 s | 184–248 |
| Troll Den | 900 | 35% | 10% | Frost Troll (1) | 3 | 38 s | 211–285 |
| Rime Spire | 800 | 50% | 25% | Rime Wisp (1) | 3 | 30 s | 184–248 |
| Ember Rift | 520 | 30% | 10% | Cinder Imp (5), Flamecaller Imp (3) | 8 | 15 s | 114–154 |
| Spider Nest | 560 | 20% | 10% | Broodling (6), Web Spinner (3) | 9 | 14 s | 118–160 |
| Sewer Grate | Indestructible | 60% | 30% | Sewer Rat (5), Gutter Roach (3), Sewer Ooze (2) | 3 | 28 s | — |
| Heroes' Graveyard | Indestructible | 0% | 0% | Bonewalker (4), Bone Archer (3), Grave Ghoul (3), Grave Knight (1) | 2 + 1 per 5 graves | 65 s | — |
| Old Graveyard | 420 | 30% | 40% | Bonewalker (3), Bone Archer (2), Grave Ghoul (2) | 2 | 50 s | 104–141 |

- **Gnarling settlements grow.** Each of the two goblin settlements is built around the **Warchief's seat**, the lair you must destroy. It starts as a **Warchief's Hut** and grows on its own through five sizes, faster as the game goes on (roughly every 5 minutes early, every 2 minutes late). Each size upgrades and renames the seat, adds health, a larger home garrison, faster spawns and tougher goblin types, and raises **new outbuildings** around it:

| Size | Settlement | Warchief's seat | Health | Home cap | Spawn speed | Spawns | New outbuildings |
|---|---|---|---|---|---|---|---|
| 1 | Gnarling Camp | Warchief's Hut | 450 | 6 | ×1 | Cutters, Slingers, Hexers | Goblin Hut |
| 2 | Gnarling Village | Warchief's Longhouse (side wings) | 700 | 9 | ×1.3 | + Brutes | Goblin Hut, War Totem |
| 3 | Gnarling Town | Warchief's Hall (stone base, skull; palisade) | 1000 | 12 | ×1.6 | + Sharpeyes | Goblin Hut, Goblin Watchtower |
| 4 | Gnarling Stronghold | Warchief's Stronghold (watch loft) | 1400 | 15 | ×2 | + Elder Hexers | Goblin Hut, Goblin Watchtower |
| 5 | Gnarling Warcity | Warchief's Throne Hall (war banners) | 1900 | 18 | ×2.5 | Mostly Brutes, Sharpeyes and Elders | 2 Goblin Huts, War Totem |

**Veteran hatchlings.** Every standing outbuilding of a village adds 0.4 to the level its new goblins hatch at (rounded at random, at most level 5). A camp with one hut hatches some level 2 goblins, and a Warcity with all ten buildings hatches level 4 and 5 goblins. Cutters evolve into Brutes at level 3, and Slingers and Hexers into Sharpeyes and Elder Hexers at level 4, once they have been out of combat for 20 seconds. So a grown village slowly turns its basic goblins into its stronger forms. Burning down outbuildings brings the levels back down.

**The Goblin War Leader.** A Warchief can evolve into the **Goblin War Leader** once it reaches level 4 or its village reaches size 3. It must be at home, out of combat for 20 seconds, and not leading a raid. There is only ever **one War Leader on the map**. Only Hollowmere Vale and Frostfang Reach have goblin villages, so only they get one.

| | Goblin War Leader |
|---|---|
| Health / damage | 560 / 24 every 1.1 s, melee |
| Armor / magic resist | 40% / 15% |
| Reward | 320 XP, 160 gold |
| Aura | +25% damage for nearby goblins, like a Warchief |

The War Leader walks to every goblin village in turn, nearest first, skipping villages that are still quiet in the first 10 minutes. At each one he takes all but 2 of its goblins into his **army**, which follows him in a loose, ragged mob. The villages keep hatching new goblins to refill. After the tour he marches the whole army on your town if it passes the warband strength test (army strength at least 70% of your defenders). Otherwise he waits 30 to 45 seconds and tours again to pick up new goblins, and after 3 tours he marches anyway. His army fights like a warband and is routed the same way. After a rout he rests 70 to 100 seconds, then starts touring again. Once he has evolved, his old village can raise a new Warchief.

![The Goblin War Leader (selected, gold glow) setting out from his village, with goblins of levels 2 and 3 around him](models/screenshot-war-leader.png)

**Outbuildings** are separate structures that heroes can attack and bounties can target. They don't count toward winning. The settlement rebuilds a missing one every 80–110 seconds while the Warchief's seat stands, and destroying the seat makes all of them collapse.

| Outbuilding | Health | Armor | What it does |
|---|---|---|---|
| Goblin Hut | 220 | 15% | Each hut raises the garrison by 2 and sends out a goblin every 40–60 seconds (faster later) |
| Goblin Watchtower | 300 | 25% | Shoots arrows at heroes within 175 px every 1.7 s for 8 + 3 × settlement size damage |
| War Totem | 180 | 10% | Every second, gnarlings within 130 px heal 2% of their health and get +15% damage |

- **Wilderness lairs** (goblin settlements, Mires, Cairn) also run their family's plan: warbands, hunts and ash storms, starting a few minutes in. The three far lairs hold off for the first 10 minutes.
- **Goblin warbands march as a rag-tag mob,** not a drilled army. About 1 in 5 goblins scout 90 to 200 px ahead of the Warchief and out to the flanks, about 1 in 5 trail 130 to 260 px behind, and the rest straggle along up to about 150 px around him. Every 3 to 7 seconds each picks a new rough spot, and now and then one wanders off. The Warchief marches a little slower and goblins out of place hurry, so the spread holds all the way to town.
- **Goblins join a fight over time.** At first only **4 goblins** go for the same hero, guard, tax collector or building. One more may join every 3 seconds the fight lasts, and the count resets once no goblins are left on it. A goblin whose pick is full goes for another target nearby or hangs back.
- **Graveyards** raise a wave every 3.5–4.5 minutes (faster later), of 1 to 3 undead depending on game time.

## The town grows

- **No streets or roads** (since 0.75). The town has no road network and nothing is painted on the ground. The 0.74 build with streets and roads is kept as `index-0.74-roads.html`.
- **Where houses go:** a new house goes up in open ground beside any finished building in town, houses included, 34–110 px from its edge and at least 28 px from any other building, so the town sprawls out wide. The only rules are that it must not overlap another building, sit within 140 px of a monster lair, sit in unexplored land, or touch the map edge. Spots nearer the Keep and among other houses are mildly preferred, with a lot of randomness, so the town grows as a loose sprawl instead of rows.
- **Houses**: the town starts with **6**. New ones appear on their own every 22–32 seconds, slowed further as the town grows (+5% per house), while the town is below its target of 6 + 0.9 × heroes + 0.7 × other finished buildings. Houses are the main source of tax, so income grows slowly late in the game.
- **Destroyed houses become ruins.** A ruin pays no tax and monsters ignore it. Peasants rebuild it like a new building (16 peasant-seconds of work); the town will not replace it with a new house elsewhere.
- **Sewer grates:** the first one opens as soon as you hire your first hero. After that, one more opens for every 6 new houses built since the start (the starting houses don't count). They are **indestructible** town spawners for rats, roaches and ooze, so the only answer is to kill what comes out.

## Death and the Heroes' Graveyard

- After **5 heroes** have died, an indestructible **Heroes' Graveyard** appears at the edge of town and starts raising undead. It lists every fallen hero with their class, level, the day they died and what killed them.
- Each graveyard holds **20** heroes; when it is full, a new one appears for the next death.
- Its spawn cap grows by 1 for every 5 heroes buried.
- A hero carrying an Elixir of Life survives a killing blow once at 50% health.

## Interface

- **Side panel:** select anything to see its details. Heroes have two tabs: **Overview** (health, experience, purse, earnings, kills, current task, thoughts, skills) and **Inventory & stats** (equipment, rings, pack, ability scores with item bonuses, and full combat numbers).
- **Guild buildings** (every hall that recruits heroes) have two tabs. **Recruit & upgrade** has the usual panel. **Heroes** lists every hero from that hall with a live health bar, their health in numbers, and what they are doing right now (or that they are resting inside). Click a hero's name to fly the camera to them, zoom in and select them.

  ![The Heroes tab of a Sellsword Hall](models/screenshot-guild-heroes.png)
- **Follow-cams:** select a hero and click **Pin camera** to open a small live view of them in the corner of the map (up to 3). Click a view to jump to that hero; click × to close it.
- **Follow:** keeps the main camera centered on the selected hero.
- **Minimap:** shows the whole map, matching the main view. Click to jump.
- **Sound:** every effect is synthesized live with Web Audio. Toggle it and set the volume in the top bar.
