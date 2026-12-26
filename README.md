# Banners of Hollowmere

A fantasy kingdom sim with **indirect control**, played in the browser. You build a town and hire proud, greedy heroes from guild halls. You never command them: you steer them with gold bounties and the buildings you raise, and they decide for themselves what to fight, when to run and what to buy.

The whole game is a single HTML file. Heroes, monsters and buildings are hand-painted models embedded in the page. The ground, trees and effects are drawn in code, and every sound is synthesized live.

**Play:** open `index.html` in any modern browser, on a computer or a phone, or visit this repository's GitHub Pages site. The [Unity version for PC](#unity-version-pc) is in `unity/`, and a ready-to-play Windows game is in [`unity/Play`](unity/Play): [how to play it](#playing-it).

![Hollowmere mid-game: the Crown Keep, guild halls, shops, a watchtower and the houses sprawling around them](models/screenshot-town.png)

## Contents

1. [Getting started](#getting-started)
2. [Controls](#controls)
3. [Winning and losing](#winning-and-losing)
4. [Regions](#regions)
5. [Gold](#gold)
6. [Building your town](#building-your-town)
7. [Faiths](#faiths)
8. [God powers](#god-powers)
9. [Heroes](#heroes)
10. [Classes](#classes)
11. [How heroes think](#how-heroes-think)
12. [Parties](#parties)
13. [Gathering for a hard fight](#gathering-for-a-hard-fight-unity-0919-not-in-the-browser-game)
14. [The hero director](#the-hero-director)
15. [Shops and items](#shops-and-items)
16. [Combat](#combat)
17. [Monsters](#monsters)
18. [Lairs](#lairs)
19. [The monster director](#the-monster-director)
20. [Goblin villages and the War Leader](#goblin-villages-and-the-war-leader)
21. [Wandering monsters](#wandering-monsters)
22. [Places in the wilds](#places-in-the-wilds)
23. [Day and night](#day-and-night)
24. [Town spawners and the Heroes' Graveyard](#town-spawners-and-the-heroes-graveyard)
25. [Interface](#interface)
26. [Unity version (PC)](#unity-version-pc)
27. [About this repository](#about-this-repository)

## Getting started

1. **Pick a region** on the start screen, or leave it on Random, and press **Raise the banners**.
2. **Build a guild hall** from the build bar at the bottom. A Sellsword Hall or Pathfinder Lodge is a good first choice. Peasants walk over and build it.
3. **Recruit heroes** by selecting the finished hall. Each recruit trains for 20 seconds, then walks out and starts looking for trouble on its own.
4. **Post bounties** with the bounty tool (**B**): click a monster or lair to offer gold for killing it, or click dark, unexplored land to pay for scouting. Bigger rewards attract more heroes. Thieves are the quickest to answer, and Pathfinders like to scout.
5. **Keep the gold flowing.** Houses pay tax, and tax collectors carry it to the Keep. Shops let heroes spend their own gold on gear, and they also pay tax.
6. **Upgrade the Keep** to unlock stronger buildings. At Keep tier 2 you choose a faith, which opens three temples with their own heroes.

## Controls

| Input | Action |
|---|---|
| Drag, WASD or arrow keys | Pan the map |
| Mouse wheel or the +/− buttons | Zoom |
| Click | Select a hero, building, monster, lair or bounty |
| B | Bounty tool |
| M | Show or hide the read-out of the [hero director](#the-hero-director) and the [monster director](#the-monster-director) |
| Space | Pause or resume |
| Esc | Cancel the current tool and selection |
| Speed buttons | Pause, 1x, 2x, 3x |
| Sound button and slider | Mute and set the volume (sound starts after your first click) |

### On a phone or tablet

The game plays on touch screens too. Hold the phone upright or sideways.

| Touch | Action |
|---|---|
| Drag one finger | Pan the map |
| Pinch with two fingers | Zoom in and out around your fingers (you can pan while pinching) |
| Tap | Select a hero, building, monster, lair or bounty. Taps reach a little further than mouse clicks, so small units are easy to hit |
| Tap a building in the bottom bar, then tap the map | An outline of the building appears in the middle of the map. Tap anywhere to move it, then tap the outline again to build there. The outline turns red where you can't build |
| Tap an area god power, then tap the map | Same as buildings: the first tap moves the circle, a second tap on it casts. Powers aimed at a hero or a monster cast on the first tap |
| Tap the selected building or power again | Cancel it (the touch stand-in for Esc) |
| The &times; on the info panel | Close the panel and clear the selection |
| **Realm & log** | Open the realm panel and the message log when nothing is selected |

## Winning and losing

- **Win** by destroying all **eight wilderness lairs** in your region.
- **Lose** if the **Crown Keep** falls.
- Town spawners (sewer grates and graveyards) and goblin outbuildings don't count toward victory.
- **End screen.** Win or lose, the end screen sums up the game:
  - **Days survived**, with the time played.
  - **Heroes hired** over the whole game, and how many fell.
  - The **highest-level** hero.
  - The hero with the **most kills**.
  - The hero who **earned the most gold** (everything it earned, not just what is left in its purse).

  Fallen heroes count too and are marked as fallen.

![The end screen after a lost game](models/screenshot-end-screen.png)

## Regions

Before each game you choose a region on the start screen, or **Random**. Picking a region builds that map behind the start card so you can look at it first. **Play again** brings the picker back with your last choice still selected.

![The region picker on the start screen](models/screenshot-region-select.png)

Every region has its own ground, trees and weather, its own eight lairs and its own monsters. The regions are tuned to about the same difficulty. Regions with fewer, weaker monster kinds give their monsters a **Power** bonus that multiplies health and damage.

The Unity version uses a Power of ×1 in Gloomweald and ×1.15 in Emberscar (since 0.9.18).

| Region | Look | Near lairs | Far lairs | Power |
|---|---|---|---|---|
| Hollowmere Vale | Green meadows, flowers and round oaks | 2 Gnarling villages, 2 Bog Hulk Mires, 1 Ash Cairn | Mire, Ash Cairn, Gnarling village | ×1 |
| Frostfang Reach | Snowfields, frozen ponds and snowy pines | 1 Gnarling village, 2 Troll Dens, 2 Rime Spires | Troll Den, Rime Spire, Gnarling village | ×1 |
| Emberscar | Scorched badlands, lava rivers and dead trees | 3 Ember Rifts, 2 Ash Cairns | Ember Rift, 2 Ash Cairns | ×1.3 |
| Gloomweald | A dark, dense forest with toadstools, glowing fungus and webs | 3 Spider Nests, 2 Bog Hulk Mires | Spider Nest, 2 Bog Hulk Mires | ×1.25 |

- **Lair rings.** Swarm lairs (gnarlings, imps, spiders) sit closest to the Keep, brutes (hulks, trolls) in the middle ring and casters (wraiths, wisps) furthest out. Each lair gets its own slice of the compass, so the lairs ring the town instead of bunching on one side.
- **Far lairs.** The three far lairs sit near the map edge, 1,850 to 2,300 px from the Keep. For the first **10 minutes** they don't raid and their lair events stay quiet, though they still defend themselves. A toast warns you when they stir.
- **Map.** The map is 180 × 135 tiles (5,760 × 4,320 px) and starts hidden under fog. Heroes, guards and buildings reveal it.
- **Fading fog.** Explored land that no hero or building has watched for **3 minutes** fades under a thin fog over the next few seconds. The ground, buildings, lairs, ruins and hamlets there stay visible, but monsters do not: you only see them where a hero or building is looking now. Hidden monsters also drop off the minimap and can't be clicked. Your town stays clear because every building watches the ground around it. Unexplored land stays fully black.

![A Pathfinder out in the wilds: the land around it is clear, the land it has left behind is dimmed, and unexplored land is black](models/screenshot-fading-fog.png)

![The four regions: a gnarling camp in Hollowmere Vale, a Rime Spire in Frostfang Reach, an Ember Rift in Emberscar and a Spider Nest in Gloomweald](models/screenshot-regions.png)

## Gold

**Gold only reaches your treasury when a tax collector drops it off at the Keep.** You start with 1,000 gold.

- **Coffers.** Every 30 seconds each taxed building pays a lump of tax into its own coffer, capped at 250 gold. A building's panel shows what is waiting in its coffer.
- **Tax collectors** walk to the fullest coffers, collect everything and carry it back to the Keep. You get 1 collector, plus 1 per 10 buildings other than the Keep, up to 6. They are slow (speed 36), have 45 health and ignore monsters. A killed collector loses what it carried, and a replacement arrives 75 seconds later.
- **Collector slider.** Select a tax collector to set how much gold collectors gather before walking back to the Keep, from 50 to 600 (default 150). It applies to every collector. A low limit means more, safer trips; a high one means fewer trips with more gold at risk.
- **Guild tax.** Guild halls keep 25% of everything their heroes earn (loot, bounties and spoils), and resting heroes pay a 5 gold fee. Both go into the hall's coffer.
- **Shop tax.** 40% of every item sale goes into the nearest Marketplace's coffer, or the shop's own coffer if there is no Marketplace.
- **Tavern share.** 30% of what heroes spend at a Tavern goes into its coffer. The other 70% is simply gone.
- **Peasants with coin.** Every 8 to 16 seconds a peasant may step out of the front door of a random house with 10 gold in a little coin sack. They look like villagers in a coloured smock or long skirt with a straw hat, headscarf or cap, so they're easy to tell from the builders. First it strolls around town: it visits 5 to 15 buildings, each within 220 px of where it is, walking a little slower than usual and waiting a random 1 to 8 seconds at each. Then it walks (speed 34) to a finished building in town (a guild, shop, temple, tower or Tavern, not a house, a decoration or the Keep), usually one close by, drops the 10 gold into that building's coffer for the collectors and goes back indoors. If there is no such building yet, it takes the gold to the Keep. Only 1 peasant plus 1 for every 8 houses can be out at once, up to 5, so a 6-house town has 1 and a 32-house town up to 5. They have 30 health and run from monsters within 110 px. A killed peasant loses its gold and isn't replaced. In headless test games with a 40-house town, they brought in about 120 to 400 gold per game (up to 15 minutes), roughly 2% of all banked gold, with 4 to 5 out at a time on average: the long strolls keep the town at its cap most of the time.
- **Bounties** are paid from your treasury when you post them. If you cancel one, or its target dies to something other than a hero, the gold comes back.

| Building | Tax per second (paid every 30 s) |
|---|---|
| Marketplace | 0.4 |
| House | 0.35 |
| Blacksmith | 0.2 |
| Magic Store | 0.2 |
| Shrine of Renewal | 0.1 |
| Watchtower | 0.1 |

## Building your town

You place buildings near your town, and **peasants build them**. A new building starts at 10% health and only rises while peasants work on it (up to 3 at once). **Buildings slowly mend on their own**: once a standing building has gone 20 s without taking damage and isn't burning, it regains 0.4% of its health a second (2.8 health a second for a 700-health Sellsword Hall, 9.6 for the Keep), until it is full. Any damage starts the 20 s over. That is about a tenth of what one peasant repairs, so peasants are still the real way to fix a town after a raid. Ruins and unfinished buildings don't mend: peasants have to rebuild or finish them. While a building is mending, its info panel reads "Standing, mending on its own". Peasants repair much faster. You can demolish any building except the Keep.

### Buildings

| Building | Cost | Health | Keep tier | Purpose |
|---|---|---|---|---|
| Crown Keep | — | 2,400 | — | The heart of the realm. Collectors bank gold here. It has 50% armor and 35% magic resist but **does not shoot**. Each Keep tier adds 800 health. |
| Sellsword Hall | 220 | 700 | 1 | Hires Sellswords |
| Pathfinder Lodge | 220 | 600 | 1 | Hires Pathfinders |
| Thieves' Guild | 240 | 520 | 1 | Hires Thieves |
| Hexwright Spire | 320 | 550 | 2 | Hires Hexwrights |
| Faith temples | 260–340 | 550–900 | 2 or 3 | Hire your faith's heroes (see [Faiths](#faiths)) |
| Marketplace | 180 | 500 | 1 | Sells consumables |
| Blacksmith | 260 | 600 | 1 | Sells weapons, armor and off-hands |
| Magic Store | 300 | 450 | 2 | Sells rings (heroes wear up to two) |
| Guild Hall | 300 | 800 | 2 | Lets heroes form parties (see [Parties](#parties)) |
| Shrine of Renewal | 350 | 500 | 3 | Heroes and townsfolk within 150 px heal 3% of their health per second |
| Watchtower | 150 | 450 | 1 | Houses 2 guards. Shoots only after you pay to post archers |
| Statue of the Crown | 200, +150 for each statue you already have | 400 | 3 | Makes every hero more loyal (see [Loyalty](#loyalty)) |
| House | — | 220 | — | Built by the town on its own. Pays most of your tax |
| Tavern | — | 420 | — | Opens on its own as the town grows. Heroes drink their gold away here (see below) |
| Town decorations | — | 100–380 | — | Six kinds go up on their own as the town grows, just for show (see [Town decorations](#town-decorations)) |

- **Guild pricing.** Each guild you own makes every other guild type 20% dearer, and another guild of the same type 40% dearer. Demolishing a guild lowers prices again. Each guild houses at most 4 heroes.
- **Watchtowers.** Each tower makes the next one 50% dearer (150, 230, 300 and so on). A finished tower houses **2 guards** who patrol about 130 px around it and chase monsters within about 280 px. Fallen guards are replaced after 60 s. **Archers** cost 120 gold. Once peasants post them, the tower fires a 9-damage bolt every 1.1 s at monsters within 190 px.
- **Upgrades are work orders.** You pay up front, then peasants build the upgrade on site and the building shows scaffolding and a progress bar. If the building is destroyed mid-upgrade, the gold is lost. Upgrades change how the building looks.

| Upgrade | Cost | Work (crew-seconds) |
|---|---|---|
| Keep tier 2 | 500 | 80 |
| Keep tier 3 | 1,000 | 120 |
| Shop tier 2 | 300 | 45 |
| Shop tier 3 | 600 | 70 |
| Watchtower archers | 120 | 20 |

### Keep tiers and townsfolk

| Keep tier | Keep guards | Peasants | Unlocks |
|---|---|---|---|
| 1 | 2 | 2 | Sellsword Hall, Pathfinder Lodge, Thieves' Guild, Marketplace, Blacksmith, Watchtower |
| 2 | 3 | 3 | Hexwright Spire, Magic Store, Guild Hall, your faith's first two temples, shop tier 2 |
| 3 | 4 | 4 | Shrine of Renewal, your faith's third temple, shop tier 3 |

- **Peasants** (builders) are free and respawn 40 s after dying. Each repairs 14 + 8 × Keep tier health per second. They ignore monsters. They work in this order:
  1. **Standing main buildings:** upgrades and repairs on the Keep and everything you place yourself (guilds, temples, shops, towers and so on).
  2. **Unbuilt main buildings:** putting up the ones you have placed.
  3. **Everything the town puts up itself:** building, rebuilding and repairing houses, Taverns and decorations such as Notice Boards.

  Within a step they go for near jobs with few workers and, for repairs, the worst damage. Up to 3 work on one job before the others move on to the next, even if it is less important. A busy peasant leaves its job only for one from an earlier step, and unfinished work keeps its progress.
- **Keep guards** are free and respawn after 60 s. They have 80 + 30 × (tier − 1) health and 20% + 5% per tier armor, and hit for 6 × (1 + 0.2 × (tier − 1)). They patrol from house to house, each in its own slice of town. They fight monsters within 110 px of any house or the Keep, and never chase far outside town. They are there to buy time, not to win fights.

### How the town grows

- **Houses.** The town starts with 6. New ones go up every 22 to 32 seconds (slower as the town grows) while the town is below 6 + 0.9 × heroes + 0.7 × other buildings. Each goes in open ground 34 to 110 px from an existing building, so the town sprawls outward. Houses avoid lairs, unexplored land and the map edge.
- **Ruins.** A destroyed house becomes a ruin that pays no tax and that monsters ignore. Peasants rebuild it.
- **Sewer grates** open as the town grows (see [Town spawners](#town-spawners-and-the-heroes-graveyard)).
- **Decorations** go up on their own as the town grows (see below).

### Town decorations

![The six town decorations around the Keep: a windmill, a well, market stalls, a vegetable garden, a notice board and a bakery](models/screenshot-town-decor.png)

As the town grows, the townsfolk put up decorations of their own. They are scenery only: you can't build them yourself, they pay no tax and heroes don't use them. Every 18 to 28 seconds the town checks how many of each kind it should have for its number of houses and puts up one of the kind it is shortest of. Each goes in open ground near the rest of the town like a house, except the Windmill, which goes up at the edge of town. Monsters can wreck them like any building, and a wrecked one is left as a ruin for peasants to rebuild. They don't count toward the number of houses the town wants.

| Decoration | Health | First at | One more every | At most | What it does |
|---|---|---|---|---|---|
| Vegetable Garden | 120 | 6 houses | 8 houses | 6 | Scenery: crop rows, a fence and a scarecrow |
| Market Stalls | 200 | 7 houses | 14 houses | 3 | Scenery: two awninged stalls with produce |
| Town Well | 300 | 8 houses | 16 houses | 3 | Scenery: a stone well with a little roof and a bobbing bucket |
| Notice Board | 100 | 9 houses | — | 1 | Scenery: posters and notices under a small roof |
| Windmill | 380 | 14 houses | 30 houses | 2 | Scenery: turning sails at the edge of town |
| Bakery | 320 | 16 houses | 30 houses | 2 | Scenery: a smoking oven chimney, a pretzel sign and a bench of loaves |

- Decorations don't give off light at night, except the Market Stalls, the Windmill and the Bakery.

## Faiths

When the Keep reaches **tier 2**, the game pauses and you choose one of three faiths. You can also choose later from the Keep's panel. **The choice is permanent.** Each faith unlocks three temples: two at Keep tier 2 and the third at tier 3. Temples are guilds: they hire that faith's heroes and count toward guild pricing. The Sellsword Hall, Pathfinder Lodge, Thieves' Guild and Hexwright Spire are open to every faith.

| Faith | Theme | Temples (Keep tier, cost) | Heroes |
|---|---|---|---|
| **The Star Gods** | Sun, Moon and Stars: healing light, tidal magic and long-range starfire | Temple of the Sun (2, 280), Temple of the Moon (2, 280), Star Observatory (3, 340) | Sun Friar, Tidecaller, Starseer |
| **The Earth Gods** | Stone, Forest and Death: unbreakable wardens, druids and necromancers | Hall of the Mountain (2, 260), Sacred Grove (2, 260), Ossuary of the Last Rite (3, 320) | Stonewarden, Grovekeeper, Gravebinder |
| **The Forgotten Ones** | The Sleeper Below, the Outer Dark and the Pallid King: horrors that grant terrible power | Drowned Chapel (2, 280), Spire of the Outer Dark (2, 320), Court of the Pallid King (3, 340) | Deepcaller, Voidseer, Pallid Mask |

Your town changes with your faith. Every building except the temples is recoloured in the faith's palette and gets its own ornaments: suns and stars, ivy and oaks, or eyes and tentacles.

![The same town with no faith (top left), the Star Gods (top right), the Earth Gods (bottom left) and the Forgotten Ones (bottom right)](models/screenshot-faiths.png)

## God powers

Every temple can cast three spells from its god. You pay gold for each cast, and you choose where it lands. Heroes still decide for themselves what to do. The powers are expensive on purpose: they are a tool to swing a fight, not your main way of dealing with monsters. Level 1 spells cost about 150 to 220 gold, level 2 about 420 to 550 and level 3 about 850 to 950, and each level is much stronger than the one before.

- **Temple levels.** A new temple is level 1 and knows its first spell. Raise it to level 2 for 250 gold and to level 3 for 500 gold from its panel. Peasants do the work (45 and 70 seconds of work). Each level unlocks the next spell and needs the Crown Keep at that tier.
- **Casting.** Press a spell in the **Powers** row of the bottom bar (or **Cast** on a temple's panel), then click the map. A greyed-out power shows how long until it is ready. A dashed circle shows the area. Some spells want a hero or a monster instead. Esc cancels, and nothing is paid until the spell lands. Most spells need land you have explored. Moonlit Path and Starsight can be cast into the fog.
- **Cooldowns** are kept per temple, so two temples of the same god cast separately.
- **Strength.** Spell damage grows as the game goes on, like monster strength does.

![Solar Lance, High Tide, Star-Eater and Grasping Roots](models/screenshot-god-powers.png)

| Temple | Level 1 | Level 2 | Level 3 |
|---|---|---|---|
| Temple of the Sun | **Dawn's Mercy** (200 gold, every 45 s): Warm dawn light heals every hero in the area for 30% of their health. | **Blinding Noon** (450 gold, every 75 s): A flash of noon light burns every monster in the area, the undead most of all, and slows them by 50% for 5 seconds. | **Solar Lance** (900 gold, every 120 s): A pillar of sunlight crashes down and scorches every monster in a small area. |
| Temple of the Moon | **Moonlit Path** (120 gold, every 30 s): Moonlight reveals a wide stretch of land, even under the fog. | **Undertow** (420 gold, every 75 s): A rushing tide drags monsters to the middle of the area and chills them so they move slowly. | **High Tide** (850 gold, every 120 s): The sea rises for 12 seconds: heroes standing in it heal, monsters in it are battered. |
| Star Observatory | **Starsight** (150 gold, every 40 s): Reveals the area and marks every monster in it, so heroes deal them 25% more damage for 12 seconds. | **Falling Star** (480 gold, every 75 s): Calls down a star that lands a moment later, crushing monsters where it falls and slowing them by 40% for 4 seconds. | **Constellation** (900 gold, every 120 s): The stars align over the heroes in the area: they deal 60% more damage for 20 seconds. |
| Hall of the Mountain | **Stoneskin** (200 gold, every 45 s): Heroes in the area grow a skin of stone and take 30% less damage for 10 seconds. | **Tremor** (450 gold, every 75 s): The ground heaves, hurting monsters in the area and slowing them by 50% for 5 seconds. | **Mountain's Mend** (850 gold, every 150 s): The earth itself rebuilds the town: every building in the area is fully repaired and ruins rise again. |
| Sacred Grove | **Bloom** (180 gold, every 45 s): Flowers burst open around the heroes in the area, healing 25% of their health and curing their afflictions. | **Grasping Roots** (420 gold, every 75 s): Roots burst from the ground, tearing at every monster in the area and slowing them by 60% for 8 seconds. | **Thornstorm** (850 gold, every 120 s): A whirl of thorns rages for 12 seconds, shredding and slowing every monster inside. |
| Ossuary of the Last Rite | **Grave Whisper** (200 gold, every 45 s): Voices of the dead whisper to the monsters in the area, and they flee home in terror. | **Soul Harvest** (480 gold, every 80 s): Reaps the souls in the area: badly wounded monsters die at once, the rest are drained. | **Deathless** (950 gold, every 150 s): Death turns away from the heroes in the area: for 12 seconds nothing can kill them. |
| Drowned Chapel | **Brine Surge** (200 gold, every 45 s): A wave of black brine bursts outward, hurling monsters away from the spot and stinging them. | **Deep Hunger** (480 gold, every 80 s): A great tentacle rises and seizes the strongest monster in the area, tearing away 40% of its health. | **Drowning Dream** (900 gold, every 130 s): Monsters in the area sink into the Sleeper's dream: it hurts them, and for 10 seconds they are slowed by 60% and take 60% more damage from heroes. |
| Spire of the Outer Dark | **Whispers** (220 gold, every 45 s): Whispers from the Outer Dark drive up to five monsters in the area mad, and they turn on each other. | **Unmaking** (500 gold, every 80 s): Click a monster: the void unmakes half of whatever health it has left. | **Star-Eater** (900 gold, every 130 s): Opens a hungry rift for 7 seconds that drags monsters toward its heart and devours them. |
| Court of the Pallid King | **Royal Decree** (200 gold, every 45 s): The Pallid King commands courage: heroes in the area stop running and fight 20% harder for 10 seconds. | **King's Bargain** (550 gold, every 90 s): Click a hero: the King grants them a whole level of experience at once. | **Masque of Blood** (900 gold, every 130 s): Heroes in the area join the King's masque: for 20 seconds they heal 50% of the damage they deal. |

Monsters under a **Grave Whisper** run for their lair or their band's ground. If heroes, guards or minions are close to that spot, or the monster is home already, it runs away from them instead, so it neither charges the heroes nor stands still to be hit.

![A temple's panel, with its level and three spells](models/screenshot-temple-panel.png)

## Heroes

![The painted heroes: Sellsword, Stonewarden, Thief, Hexwright, Pathfinder, Tidecaller, Starseer, Grovekeeper and Sun Friar](models/screenshot-heroes.png)

You can't command heroes. Recruit them from a finished guild by selecting it. A recruit trains for 20 seconds before stepping out, and each guild holds 4 heroes.

### Ability scores

- On hire, six scores (STR, DEX, CON, INT, WIS, CHA) are rolled as **4d6, drop the lowest**. They are sorted and dealt down the class's priority order, with a 20% chance for neighbouring stats to swap, so no two heroes are alike.
- Every class has **two primary stats**. The first is its **main stat**, which drives damage.
- **Each level gives 3 points:** 1 in one of the two primary stats and 2 in random stats. Experience for the next level is 20 + 20 × level + 4 × level².
- Health also grows 8% per level and damage 4% per level.

| Stat | Effect per point above 10 |
|---|---|
| Main stat | +5% damage |
| CON | +4% health, +1.2% nerve |
| DEX | Faster attacks and movement (capped) |
| INT | Reads danger more sharply (see [the flee test](#the-flee-test)) |
| WIS | +0.8% nerve; healers heal 4% more |
| CHA | 2% shop discount (up to 50%), +0.8% nerve; better odds of leading a party |

### Subclasses

At **level 10** every hero evolves into one of two subclasses and gets a new look. What follows is the browser game; the Unity version has [its own subclasses](#hero-subclasses) since 0.8.0. The pick is random, weighted by the square of each subclass's key stat (its class's two primary stats). The game doesn't tell you the options in advance. A subclass changes the hero's stats and gives it a new skill pool.

### Experience

- **+15% on everything.** Heroes get 15% more experience from every source below, through one multiplier (`HERO_XP_MULT` in `index.html`). The numbers below are before the bonus: a 0.5 XP attack gives 0.575. King's Bargain is the exception: it still grants exactly one level.
- **Kills.** A kill's experience is shared between the killer and every hero within 200 px. The killer's share is 1.5 times a helper's. Bounties are not shared.
- **Gold from kills.** Since 0.93.1 a monster's gold is shared with the same heroes. Half of it is split evenly between the killer and the helpers, and the killer keeps the other half: 75% with one helper, 67% with two, 60% with four. A lone killer keeps it all, and a Thief's extra loot stays its own.
- **Hex burst kills.** A monster killed by a hex burst counts as the Hexwright's kill, with the usual experience and gold split and any bounty (since 0.93.1; before, these kills gave heroes nothing).
- **Every kill pays someone** (since 0.95.1). Either a hero gets experience or gold, or a monster gets experience. The rules below cover kills no living hero made.
- **Kills by the town and god powers.** When a Keep guard, a watchtower, the Keep or a god power kills a monster, the heroes within 200 px split its experience evenly. If none is that close, the nearest living hero gets all of it.
- **Kills by a fallen hero.** If a hero dies before its arrow, curse or minion makes the kill, the same heroes split both the experience and the gold evenly. A bounty goes back to the treasury.
- **Feuds.** A hero who kills another hero in a feud gets 40 + 10 × the loser's level experience.
- **Fighting.** Every attack on a monster or lair gives 0.5 XP.
- **Other sources:** destroying lairs, healing allies and reading in a Sunken Library (whose floating "+N xp" shows the amount after the bonus).

### Skills

A hero learns **five skills**: at levels 1 and 5 from its class, then at levels 10, 15 and 20 from its subclass. Each time it gets one of three at random. The hero's panel lists what it knows. [Class skills](#class-skills) names them all.

## Classes

Every class has a **signature mechanic** that no other class shares, and its skills build on it.

| Class | Guild | Cost | Health | Damage | Attack | Range | Speed | Armor / MR | Primary stats |
|---|---|---|---|---|---|---|---|---|---|
| Sellsword | Sellsword Hall | 120 | 150 | 12 physical | 0.9 s | Melee | 62 | 25% / 5% | STR, CON |
| Pathfinder | Pathfinder Lodge | 130 | 95 | 10 physical | 0.85 s | 170 | 80 | 10% / 10% | DEX, CON |
| Thief | Thieves' Guild | 150 | 105 | 13 physical | 0.8 s | Melee | 74 | 12% / 12% | DEX, STR |
| Hexwright | Hexwright Spire | 170 | 72 | 20 magic | 1.5 s | 150 | 54 | 5% / 25% | INT, WIS |
| Sun Friar | Temple of the Sun | 150 | 115 | 7 magic | 1 s | Melee | 58 | 15% / 30% | WIS, STR |
| Tidecaller | Temple of the Moon | 160 | 95 | 13 magic | 1.3 s | 140 | 60 | 10% / 25% | WIS, INT |
| Starseer | Star Observatory | 190 | 70 | 18 magic | 1.6 s | 190 | 56 | 5% / 30% | INT, WIS |
| Stonewarden | Hall of the Mountain | 150 | 190 | 11 physical | 1.2 s | Melee | 50 | 40% / 10% | STR, CON |
| Grovekeeper | Sacred Grove | 150 | 100 | 11 magic | 1.2 s | 130 | 64 | 10% / 20% | WIS, STR |
| Gravebinder | Ossuary of the Last Rite | 180 | 80 | 16 magic | 1.4 s | 140 | 56 | 5% / 30% | INT, CHA |
| Deepcaller | Drowned Chapel | 170 | 170 | 13 physical | 1.1 s | Melee | 55 | 30% / 15% | STR, CON |
| Voidseer | Spire of the Outer Dark | 200 | 75 | 19 magic | 1.5 s | 160 | 54 | 5% / 35% | INT, WIS |
| Pallid Mask | Court of the Pallid King | 180 | 105 | 14 physical | 0.75 s | Melee | 72 | 15% / 20% | DEX, CHA |

### Signatures and subclasses

The hero panel describes each signature in one short sentence. This table and the skills below are the browser game's. In the Unity version, [subclasses change the signature](#hero-subclasses), and the Player and the Fallen Star replace the Pallid Mask and the Starseer.

| Class | Signature | Subclasses (key stat) |
|---|---|---|
| **Sellsword** | **Momentum:** each kill makes it hit harder and faster until the fight ends | **Blademaster** (STR) hits much harder and faster and cleaves crowds. **Bulwark** (CON) takes far less damage and pulls monsters onto itself. |
| **Hexwright** | **Hex stacks:** hexes pile up on a target until they burst in a blast of magic. The Hexwright gets the kill for anything the burst slays | **Stormcaller** (INT) has wider, deadlier storms and chain lightning. **Runeward** (WIS) is tougher and braver and wards its allies. |
| **Pathfinder** | **Hunter's Mark:** marks its target so every hero deals it more damage. The best scout in the game | **Deadeye** (DEX) has more range and huge single hits. **Thornwarden** (CON) is tougher and fires a second arrow. |
| **Thief** | **Backstab:** strikes hardest at monsters busy fighting someone else. Crossbow at range, daggers up close, extra loot from every kill | **Assassin** (STR) is a dagger specialist with bleeds and executes. **Shadowshot** (DEX) is a crossbow specialist with more range that backs away from melee. |
| **Sun Friar** | **Radiance:** burns nearby undead and wraiths while it heals the most hurt hero nearby | **Dawnkeeper** (WIS) heals everyone nearby at once. **Battle Friar** (STR) swings a heavy mace and is far tougher. |
| **Tidecaller** | **Tides:** its hits heal allies at high tide and slow foes at low tide | **Stormtide** (INT) has bigger waves and wider splash. **Moonwell** (WIS) heals everyone nearby at once. |
| **Starseer** | **Starfall:** every few attacks it calls down a falling star on the crowd. The longest range of any hero | **Astromancer** (INT) has more range, meteors and the Big Bang. **Starward** (WIS) is tougher and shields its allies. |
| **Stonewarden** | **Guardian:** takes some of the damage meant for nearby heroes onto itself, as long as it has 30% of its health or more itself | **Mountainheart** (CON) is nearly unbreakable. **Quakefist** (STR) has earth-shaking blows. |
| **Grovekeeper** | **Shapeshifting:** turns into a bear when monsters close in, calls spirit wolves and heals | **Packcaller** (WIS) keeps +2 beasts: dire wolves and treants. **Wildshaper** (STR) fights as a panther when healthy and a dire bear when hurt. |
| **Gravebinder** | **Necromancy:** raises skeletons from corpses and curses foes with afflictions | **Bonecaller** (CHA) keeps +2 minions and raises archers and bone knights. **Plaguebringer** (INT) has stronger afflictions, and its rot spreads on death. |
| **Deepcaller** | **Mutation:** grows permanent mutations (fins, shells, tentacles and more) on itself and nearby allies, each with a buff or a new skill | **Leviathan Spawn** (CON) is huge and holds one extra mutation. **Abyssal Maw** (STR) tears foes apart, and its mutations are 25% stronger. |
| **Voidseer** | **Madness:** its hits can drive monsters mad so they attack each other | **Outer Herald** (INT) has rifts that swallow crowds. **Mindwarden** (WIS) is tougher and shields allies' minds. |
| **Pallid Mask** | **Execution:** instantly kills badly wounded monsters and gains speed from each one | **Masked Duelist** (DEX) is faster and deadlier. **Tattered Saint** (CHA) is tougher and heals and shelters allies. |

### Class skills

Each cell lists the three skills a hero can get at that level.

| Class or subclass | Level 1 | Level 5 |
|---|---|---|
| **Sellsword** | Heavy Arm, Shield Training, Battle Rhythm | Cleave, Second Wind, Taunting Roar |
| **Hexwright** | Searing Mind, Frost Skin, Volatile Hexes | Fireburst, Blink, Mana Ward |
| **Pathfinder** | Steady Aim, Quick Feet, Hunter's Eye | Multishot, Pinning Arrow, Eagle Eye |
| **Tidecaller** | Tidal Grace, Ebb and Flow, Moon Phases | Riptide, Healing Rain, Undertow |
| **Starseer** | Starlit Eye, Far Sight, Shooting Stars | Falling Star, Star Lance, Twinkle |
| **Stonewarden** | Granite Skin, Rooted, Shieldbearer | Boulder Toss, Stone Wall, Tremor |
| **Grovekeeper** | Barkskin, Nature's Bounty, Feral Instinct | Entangle, Rejuvenate, Call of the Wild |
| **Gravebinder** | Grave Pact, Lingering Rot, Bone Collector | Soul Bolt, Curse of Rot, Bone Shield |
| **Deepcaller** | Brine Hide, Pressure of the Deep, Unstable Flesh | Tentacle Lash, Grasp of the Deep, Ink Cloud |
| **Voidseer** | Whispers, Unseen Ward, Whispering Madness | Void Bolt, Madness, Fold Space |
| **Thief** | Nimble, Quick Reload, Dirty Fighting | Poisoned Dagger, Caltrops, Smoke Bomb |
| **Pallid Mask** | Pale Mask, Tattered Silk, Cruel Mercy | Yellow Sign, Flurry, Fade Away |
| **Sun Friar** | Gentle Light, Righteous Arm, Searing Light | Sanctuary, Lantern Flash, Prayer of Vigor |

| Subclass | Level 10 | Level 15 | Level 20 |
|---|---|---|---|
| **Blademaster** (Sellsword) | Riposte, Blade Dance, Keen Edge | Bladestorm, Duelist, Sunder | Thousand Cuts, Sword Saint, Deathblow |
| **Bulwark** (Sellsword) | Shield Wall, Challenge, Thick Plate | Bulwark Slam, Iron Will, Brace | Fortress, Rally the Line, Unyielding |
| **Stormcaller** (Hexwright) | Thunderclap, Static Charge, Ball Lightning | Lightning Storm, Storm Speed, Sky Bolt | Tempest, Eye of the Storm, Chain Storm |
| **Runeward** (Hexwright) | Rune of Warding, Runed Skin, Glyph Bolt | Rune Prison, Sigil Shield, Inscribed | Grand Ward, Runic Mastery, Rune Burst |
| **Deadeye** (Pathfinder) | Headshot, Steady Breath, Crippling Shot | Sniper, Ricochet, Explosive Arrow | Killshot, Eagle Spirit, Barrage |
| **Thornwarden** (Pathfinder) | Thorn Volley, Bramble Hide, Snare Trap | Wild Spirit, Thicket, Splinter Shot | Forest Wrath, Warden of the Wood, Strangleroot |
| **Stormtide** (Tidecaller) | Breaker, Undertow Pull, Salt Spray | Tsunami, Storm Surge, Hailstorm | Drowning Deep, Wrath of the Sea, Typhoon |
| **Moonwell** (Tidecaller) | Moonlight, Silver Tide, Lunar Veil | Full Moon, Pale Light, Moonbeam | Eclipse Rite, Mother Moon, Tidal Blessing |
| **Astromancer** (Starseer) | Meteor Shard, Starfire, Gravity Well | Comet Rain, Orbit, Star Collapse | Big Bang, Cosmic Mind, Meteor Storm |
| **Starward** (Starseer) | Starlight Ward, Nebula Cloak, Guiding Star | Polaris, Astral Body, Star Bind | Celestial Aegis, Heavenly Guard, Starfall Shield |
| **Mountainheart** (Stonewarden) | Stoneskin, Deep Roots, Granite Taunt | Landslide, Ore Veins, Cairn Guard | Mountain Form, Immovable, Peak Fortress |
| **Quakefist** (Stonewarden) | Seismic Punch, Fault Line, Rock Knuckles | Shockwave, Momentum, Boulder Smash | Cataclysm, Earthbreaker, Meteor Fist |
| **Packcaller** (Grovekeeper) | Pack Howl, Alpha Bond, Mending Pack | Thicket Guardians, Hunt Together, Spirit Swarm | Lord of Beasts, Stampede, Eternal Grove |
| **Wildshaper** (Grovekeeper) | Ursine Might, Rend, Thick Hide | Savage Roar, Feral Frenzy, Pounce | Avatar of the Wild, Rampage, Primal Regeneration |
| **Bonecaller** (Gravebinder) | Bone Wall, Grave Call, Marrow Feast | Command the Dead, Ossuary Lord, Bone Spear | Army of the Dead, Death Knight Vow, Requiem |
| **Plaguebringer** (Gravebinder) | Blight, Festering Wounds, Enfeeble | Pestilence, Virulence, Contagion | Black Death, Plague Lord, Rotting Nova |
| **Leviathan Spawn** (Deepcaller) | Barnacle Hide, Crushing Coil, Abyss Roar | Tidal Bulk, Sunken Shield, Undertow Grip | Kraken Form, Depths Rise, Endless Regrowth |
| **Abyssal Maw** (Deepcaller) | Rend, Rows of Teeth, Frenzy of the Deep | Devour, Feeding Frenzy, Blood in the Water | Swallow Whole, Maw of the Sleeper, Thrashing Horror |
| **Outer Herald** (Voidseer) | Star Rift, Herald Voice, Shriek | Unmaking, Void Tendrils, Cosmic Dread | The Stars Are Right, Herald Ascendant, Gate of a Thousand Eyes |
| **Mindwarden** (Voidseer) | Mind Shield, Iron Sanity, Psychic Lance | Mass Calm, Thoughtwall, Lucid | Mind Fortress, Unbroken Mind, Psychic Storm |
| **Assassin** (Thief) | Garrote, Killer Instinct, Twin Fangs | Death Mark, Cold Blood, Throat Slit | Thousand Cuts, Perfect Kill, Assassinate |
| **Shadowshot** (Thief) | Steady Aim, Barbed Bolt, Tumble | Repeating Crossbow, Eagle Eye, Crippling Shot | Hail of Bolts, Deadshot, Ballista Bolt |
| **Masked Duelist** (Pallid Mask) | Lunge, Feint, Disarm | Whirling Silk, Perfect Form, Riposte of Masks | Death of a Thousand Masks, Grand Duelist, Coup de Grace |
| **Tattered Saint** (Pallid Mask) | Rag Blessing, Holy Tatters, Martyr | Pallid Sanctuary, Faded Grace, Veil of Rags | Saintly Revel, Pallid Sainthood, Last Rites |
| **Dawnkeeper** (Sun Friar) | Dawnlight, Radiance, Morning Ward | Sunrise, Halo, Blinding Dawn | Eternal Day, Saint of Dawn, Resurrection |
| **Battle Friar** (Sun Friar) | Sun Hammer, Zeal, Holy Fervor | Solar Flare, Crusader Plate, Righteous Charge | Wrath of the Sun, Avatar of Light, Blazing Smite |

[MODELS.md](MODELS.md#every-form-of-each-class) has a picture of every form of each class.

### Minions

Grovekeepers and Gravebinders keep minions that last until their summoner dies. Minions follow their summoner, fight its foe and wait outside its guild while it rests. Their kills count for the summoner. A Dawnkeeper's **Resurrection** is kept for heroes and never spent on a minion.

| Summoner | Limit | How it gets minions | Minions |
|---|---|---|---|
| Grovekeeper | 1 + 1 per 10 levels (Packcaller +2), at most 7 | Calls one every 20 s while fighting | Spirit Wolves; Packcallers call Dire Wolves and Treants |
| Gravebinder | 1 + 1 per 4 levels (Bonecaller +2), at most 9 | Raises the nearest monster corpse within 230 px every 2.5 s. Corpses last 30 s | Skeletons; Bonecallers raise Skeleton Archers from ranged monsters and Bone Knights from big ones |

## How heroes think

### What each class is for

Since 0.96.0 each class has its own habits, so which guild you build decides what your town is good at. A subclass keeps its class's habits.

| Class | Build it to | Good habits | Bad habits |
|---|---|---|---|
| **Sellsword** | Defend the town | Walks a watch around the outer buildings, notices raids from 60% further away and takes on bigger foes than others would. When it fights something stronger than itself, heroes up to 320 px away are more likely to join in | Rarely explores or hunts, dislikes scouting bounties, and picks fights it can lose |
| **Pathfinder** | Explore | Scouts first, returns to land nobody has watched for 3 minutes, picks off stray monsters weaker than itself, and may leave town whenever no attack is on | Wary of big threats and lairs, notices raids from only half as far, falls back early, and seldom joins parties or friends' fights |
| **Thief** | Get bounties done | Likes every bounty, is put off less by its own wealth, and treats the target of its bounty as 35% less dangerous | Robs you, drinks more, loafs more, and has mostly bad personalities. Other heroes like or dislike it, but are never neutral |

The other ten classes keep the general habits described below and differ in nerve, greed, loyalty and how much they like bounties.

**Heroes are not clever.** On purpose, they don't always do the best thing:

- **They misjudge.** For 40 to 80 seconds at a time a hero sees every danger as bigger or smaller than it is, usually by up to a quarter. So it sometimes takes a bad fight or runs from one it would have won. High INT makes the error smaller.
- **They loaf.** A hero with nothing on sometimes stands about for 8 to 18 seconds ("Taking it easy"). Idlers do it three times as often and Dutiful heroes hardly ever. A monster or a raid wakes them.

**Where a hero goes is a weighted roll.** When it scouts, patrols or keeps watch, a hero thinks of up to 12 spots, scores each one and then draws one at random, with better spots more likely:

**Score** = 2.5 × unexplored − distance ÷ 450 + 1.5 × room

| Part | What it means |
|---|---|
| Unexplored | How much of the land around the spot is unexplored, from 0 to 1. Only scouting looks at this. For Pathfinders, land nobody has watched for 3 minutes counts as a quarter |
| Distance | How far the spot is from the hero, in px, so heroes mostly explore near where they already are |
| Room | How far the spot is from where others of its class are or are heading, from 0 (right there) to 1 (700 px or more). Party members don't count |

A spot that scores 1 higher is about 2.7 times as likely. Any spot can still come up, so heroes sometimes travel far or head the same way as a friend. On the watch the town is small, so distance is divided by 1,500 and room counts 5 times instead of 1.5.

**They share out the monsters.** A hero hunting in the wilds leaves a distant monster to the heroes already on it, whatever their class, once they are twice as strong as it is. Pathfinders and Thieves do the same with monsters raiding the town; everyone else always comes. A lair another of its class is attacking looks 60% less appealing, and heroes tag along behind their own class about a third as often.

**Heroes don't all run to the same fight (Unity 0.9.16, not in the browser game yet).** Late in the game most heroes stood in one crowd in town. The cause was not the big raids but sewer rats and the undead from the Heroes' Graveyard: the game treated them as raiders, so a single rat called heroes from up to 800 px away, and a growing town has more and more of them. Now:

- **Vermin only call heroes close by.** Rats and roaches from the sewer grates and the dead that rise from the graveyard bring heroes within 250 px. All other raiders still call them from afar.
- **A fight that is well in hand is left alone.** Every hero, not just Pathfinders and Thieves, leaves a monster to the heroes already on it once they are twice as strong as it is, close by as well as from afar. It still fights a monster that is after it or within 90 px, and nobody leaves a fight they are in.

Full test games with a computer player, 96 before and 96 after, up to 60 minutes each on all four maps. The first three rows count from minute 20 on:

| | 0.9.15 | 0.9.16 |
|---|---|---|
| Pairs of heroes within 200 px of each other | 32% | 14% |
| Time with half or more of the heroes in one crowd | 73% | 20% |
| Heroes away from town | 10% | 39% |
| Heroes lost per game | 34 | 25 |
| Games won | 21 | 42 |
| Games lost | 59 | 54 |
| Games lost in the first 20 minutes | 29 | 36 |

So the game is easier for a town that gets through the first 20 minutes.

In 8-minute test games with only four Pathfinders, they spent 5% of their time in the wilds within 150 px of each other (40% before 0.96.0). In games with three each of Sellswords, Pathfinders and Thieves it was 23%, 1% and 14% (29%, 23% and 13% before).

### The order of decisions

Each hero re-thinks every 1.2 to 2 seconds and takes the first thing on this list that applies:

1. **Rest** inside its guild (healing about 7% per second, so a full rest from near death takes about 14 seconds) until it is at full health.
2. **Flee** from something that scared it, drifting toward the Keep.
3. **Retreat to heal** when its health drops below 45% − 25% × nerve (Pathfinders 13 points sooner, Thieves 3 points later). Sellswords and Stonewardens also have a 40% chance each second to fall back below 30% health. Every pure melee hero (Sellsword, Stonewarden, Deepcaller, Pallid Mask and Sun Friar) takes 35% less damage while falling back. Thieves, who switch to a crossbow, do not. While it retreats or flees below half health, a hero drinks a tonic if something is still after it (see [Shops and items](#shops-and-items)). In Unity since 0.9.17, a hero whose potions would win the fight drinks them and stays instead, and one that drinks on the run keeps running until it has rested. While it retreats or flees, at any health, it also uses its [escape skill](#escape-skills-on-the-run) if it has one.
4. **Heal** a hurt ally (healer classes).
5. **Fight** the nearest visible monster within its alert radius (90 + 110 × nerve px), or monsters raiding the town from further away. In Unity [rats, the risen dead and fights that are well in hand](#what-each-class-is-for) don't call it from afar. A hero gives up chasing a monster more than 420 px away, so a raider spotted further out than 400 px is walked toward first and fought once it is close. With no monster to fight, it goes for a **Goblin Watchtower** within its alert radius or within 195 px (just past the tower's range), and a hero shot by a tower fights back. It runs the flee test before taking on a new foe.
6. **Follow its bounty**, or pick the best [bounty](#bounties) on offer. After this a hero may loaf for a while.
7. **Shop** if it can afford an upgrade it wants. **Better gear** (weapons, armor, shields and rings) comes earlier since 0.96.3: within 600 px of the shop, a hero goes for it before step 6, and finishes the trip once it is on its way.
8. **Visit the Tavern** now and then if it has spare gold (see below).
9. **Attack a lair or hunt a monster** it thinks it can beat. It looks for lairs within 800 + 150 × level px and for prey within 500 + 90 × level px (prey further than 400 px away is walked toward first). Goblin Watchtowers look 1.8 times as appealing as other lairs, so heroes tend to bring a village's towers down first.
10. **Visit a place in the wilds**, **scout** unexplored land, or **patrol** past the edge of town. Patrols always end more than 240 px from your buildings and clear of known lairs.
11. **Stay about town** if nothing above came up. Sellswords walk the watch.

How likely a hero is to do steps 9 and 10, each time it decides:

| | Lair | Hunt | Place in the wilds | Scout | Patrol |
|---|---|---|---|---|---|
| Sellsword | 8% | 12% | 4% | 2% | 4% |
| Pathfinder | 12% | 50% | 40% | 95% | 100% |
| Thief | 70% | 85% | 30% | 30% | 100% |
| Everyone else | 90% | 85% | 30% | 50% | 100% |

Personality and nerve shift these a little. A party's leader uses the "everyone else" row while the party is out, whatever its class.

**The town keeps a guard.** Steps 9 and 10 only apply while the town can spare the hero: the defenders left behind must still meet the defence the [hero director](#the-hero-director) wants. Otherwise the hero stays about town, or drifts back if it is already out. Pathfinders may leave whenever no attack is on. Bounties, parties following their leader and fights are not held back.

Heroes travel at full speed when they explore, hunt or run to a raid in town, and stroll at 70% speed when they wander about town.

In 24 headless 15-minute test games (12 heroes growing to 30, a bounty posted every minute), the classes spent their time like this:

| | Away from town | Far out (over 1,000 px) | Walking the watch | Lair and monster bounties taken per game | Scouting bounties taken per game |
|---|---|---|---|---|---|
| Sellsword | 9% | 2% | 31% | 3.2 | 0 |
| Pathfinder | 71% | 52% | 0% | 0.5 | 2.1 |
| Thief | 48% | 21% | 0% | 21.1 | 2.2 |
| Hexwright | 37% | 17% | 0% | 4.0 | 0.5 |

### The Tavern

![The Tavern](models/screenshot-tavern.png)

The Tavern is there to distract heroes, not to make money.

- **When it opens.** The first Tavern opens when the town has 10 houses, then one more for every 25 houses after that, up to 3. You can't build one yourself. A wrecked Tavern is left as a ruin for peasants to rebuild, like a house.
- **Who goes.** A hero with at least 15 gold, at least half its health and no party or leader to follow sometimes heads for the nearest Tavern instead of looking for work. After a visit it won't go again for 45 to 90 seconds. How often depends on its hidden [loyalty](#loyalty): a hero with no loyalty goes about 2.5 times as often as usual, a fully loyal one only a quarter as often.
- **What happens inside.** The hero stays 8 to 14 seconds, heals 15% of its health in total and spends 25 to 50% of its purse plus a few coins. It gets nothing else. 30% of what it spends goes into the Tavern's coffer for the tax collectors.

### Loyalty

Every hero has a hidden **loyalty** from 0 to 1. Loyal heroes rarely visit the Tavern, and loyal Thieves rarely rob you.

- **Starting loyalty** comes from the hero's class, shifted by its personality, plus a small random roll.

| Class | Base | | Personality | Shift |
|---|---|---|---|---|
| Sun Friar, Stonewarden | 0.85 | | Dutiful | +0.30 |
| Tidecaller | 0.65 | | Prudent | +0.10 |
| Starseer, Grovekeeper | 0.60 | | Companion, Glory-seeker | +0.05 |
| Sellsword, Pathfinder | 0.55 | | Craven | 0 |
| Hexwright | 0.50 | | Wanderer | −0.05 |
| Gravebinder | 0.40 | | Reckless, Spendthrift | −0.10 |
| Deepcaller | 0.35 | | Greedy, Idler | −0.15 |
| Voidseer, Pallid Mask | 0.30 | | | |
| Thief | 0.20 | | | |

- **Statues.** The Statue of the Crown needs a tier 3 Keep. Each finished statue adds 0.05 to every hero's loyalty, up to 0.30 from six statues. The first statue costs 200 gold and each one after costs 150 more.
- **Bounties.** Every 10 seconds the game looks at how much gold you have put into bounties over the last few minutes. Keep posting (300 gold or more recently) and every hero gains 0.006; a steadier trickle (120 or more) gives 0.003. Post nothing and leave no bounty standing, and every hero loses 0.003. This drift is capped at ±0.30 per hero.
- **God powers.** A power that helps a hero (heals, shields, buffs, Deathless, Masque of Blood) raises that hero's loyalty by 0.03. King's Bargain gives 0.09.

![Statues of the Crown](models/screenshot-statue.png)

### Thieves robbing the town

A Thief with low loyalty sometimes slips away to rob the town instead of working.

- **Targets.** The richest building coffer (other than the Keep and its own guild) or tax collector purse within 800 px, with at least 20 gold in it.
- **How often.** About every 1.5 to 2.5 minutes at most. The chance falls with loyalty and rises with greed, so a disloyal, greedy Thief robs often and a loyal one almost never.
- **The take.** A Thief only skims: 20 to 40% of a coffer or of what a collector carries, and never more than 200 gold at once. The rest stays put. The collector runs for the Keep. The gold goes straight into the Thief's pocket, with no guild cut, and the log tells you who did it.
- **Witnesses.** Heroes within 220 px with loyalty of 0.6 or more see the robbery and think less of the Thief: −10 at loyalty 0.6, up to −50 at loyalty 1. That can sour into a fist fight.

In 15-minute test games with no bounties posted, Thieves stole a few percent of what the collectors banked. Posting bounties or building statues cuts that further.

### Strength in numbers

A hero counts the allies around it. Each nearby hero counts by how much it likes them, and each guard counts as half. Each ally makes the hero feel 25% stronger, up to double. It counts enemies the same way: a lone gnarling looks easy, but five together do not. **Goblin Watchtowers** count too: every standing tower within 215 px of a monster or lair adds 1 threat (scaled by its health), so goblins fighting under their towers look as dangerous as they are, and a lair covered by towers looks better guarded. **On home ground** (near the Keep or any building) the town itself counts as extra allies. Monsters inside the town look up to 40% less dangerous, and a hero that decides to stand holds for 20 seconds.

### Escape skills on the run

Since Unity 0.8.4 and browser 0.96.6, a hero who is fleeing or falling back still uses the skills that get it away from an enemy. Before, it could only run and drink tonics. The rule is the same as in a fight: an enemy comes within 45 px, the hero leaps 110 px straight away from it, and the skill has to recharge.

| Hero | Unity | Browser |
| --- | --- | --- |
| Hexwright | **Blink** (every 12 s) | **Blink** (every 12 s) |
| Voidseer | **Fold Space** (every 10 s) | **Fold Space** (every 10 s) |
| Thief | **Smoke Bomb** (every 12 s) | **Smoke Bomb** (every 12 s) |
| Shadowshot | **Tumble** (every 10 s), **Decoy** (every 14 s) | **Tumble** (every 10 s) |
| Deepcaller | — | **Ink Cloud** (every 12 s) |
| Pallid Mask | — | **Fade Away** (every 10 s) |
| Starseer | — | **Twinkle** (every 12 s) |
| Fallen Star | its leap (every 12 s) | — |

Since Unity 0.9.0 the skills in the Unity column cost 40 mana each, apart from Decoy and the leap, which are free. A hero without the mana can only run.

- **The Fallen Star** doesn't drop onto an enemy while it runs. With a monster within 45 px, it leaps to the nearest friendly hero who has no monster within 90 px, 90 to 260 px away (320 with Long Fall). That landing does no damage and doesn't make it shine. With no such friend in reach it keeps running.
- **Every other skill waits.** Attacks, shields, heals and shouts are not used on the run and don't recharge until it is over. Escape skills do recharge.
- **How much it matters:** little. In computer-played Unity games it happens about once every two games, because the skill has usually just been used in the fight the hero is running from. Over 540 games before and 540 after, wins (74 and 76) and hero deaths didn't change by more than chance.

### The flee test

**Danger** = (foe threat × foe's health %) ÷ hero power, times the hero's misjudgment at that moment. Danger looks 30% smaller to Sellswords, 15% smaller to Thieves (45% smaller for the target of their own bounty) and 25% bigger to Pathfinders. Against a monster or a Goblin Watchtower, the foe threat is the whole group's, nearby towers included (see above).

**Flee score** = danger × judgment × 0.9 + (share of health missing) × 0.7 − nerve.

If the score is above 0.15, the hero flees with that probability, up to 90%. Clever heroes (high INT) weigh danger more heavily and run sooner. Brave heroes (high nerve) hold their ground, and hurt heroes run more easily. A hero carrying a **Bravery Draught** drinks it instead of fleeing.

| Class | Nerve |
|---|---|
| Deepcaller | 1.1 |
| Stonewarden | 1 |
| Sellsword | 0.9 |
| Pallid Mask | 0.6 |
| Sun Friar | 0.55 |
| Grovekeeper | 0.5 |
| Pathfinder | 0.45 |
| Thief | 0.45 |
| Tidecaller | 0.4 |
| Gravebinder | 0.35 |
| Starseer | 0.3 |
| Hexwright | 0.25 |
| Voidseer | 0.2 |

### Bounties

A bounty is a direction, not a command. Each hero adds up what it is worth to it and goes if the total reaches **0.5**:

**Worth** = its share of the gold − danger + class + personality − wealth − distance + waiting − thin town

| Part | How it is worked out |
|---|---|
| Share of the gold | Reward ÷ 80 ÷ (heroes already going + 1). Friends and party members tagging along count half |
| Danger | The target's strength, with everything around it, ÷ the strength of this hero and everyone already going or attacking it. Brave heroes see less danger, and damage the target resists makes it look harder. Scouting is nearly free of danger unless monsters or a lair are known to be there |
| Class | Up to ±0.68 (table below) |
| Personality | Up to ±0.4, so class always weighs 1.7 times as much |
| Wealth | Gold in its purse ÷ 500 (at most 1.5), plus 0.05 per level above 1. Rich and high-level heroes need bigger bounties. It counts 40% less for Thieves |
| Distance | 1 per 1,000 px, so monsters attacking the town need a smaller bounty |
| Waiting | A bounty nobody has taken slowly gains up to 0.5 over 4 minutes |
| Thin town | Up to −0.8 if going would leave the town short of defenders |

| Class | Monster and lair bounties | Scouting bounties |
|---|---|---|
| Thief | +0.68 | +0.68 |
| Pallid Mask | +0.44 | +0.44 |
| Voidseer | +0.34 | +0.34 |
| Hexwright | +0.27 | +0.27 |
| Gravebinder | +0.24 | +0.24 |
| Starseer | +0.10 | +0.10 |
| Sellsword | 0 | −0.68 |
| Deepcaller | 0 | 0 |
| Tidecaller | −0.10 | −0.10 |
| Stonewarden, Grovekeeper | −0.24 | −0.24 |
| Sun Friar | −0.27 | −0.27 |
| Pathfinder | −0.34 | +0.68 |

- **No flip-flopping.** A hero keeps a bounty for at least 15 seconds, then checks again every 6 to 10. It keeps counting the share it signed up for even if others join later, gives up only when the worth drops below 0, and switches only to a bounty worth 0.6 more. One it gave up on is ignored for 60 seconds (30 if it was scared off), unless you raise the reward.
- **No stampedes.** At most half your heroes (and always at least 2) chase bounties outside town at once. Bounties on monsters near your buildings have no limit.
- **Big bounties.** From 75 gold up to 400 gold, the reward also makes a hero less likely to flee from its target once the fight starts. Greedy heroes and classes with high greed feel this more. A badly hurt hero still runs.

| Class | Greed |
|---|---|
| Thief | 1.6 |
| Pallid Mask | 1.4 |
| Voidseer | 1.3 |
| Hexwright | 1.25 |
| Gravebinder | 1.2 |
| Starseer | 1.1 |
| Sellsword | 1 |
| Pathfinder | 1 |
| Deepcaller | 1 |
| Tidecaller | 0.9 |
| Stonewarden | 0.8 |
| Grovekeeper | 0.8 |
| Sun Friar | 0.75 |

### Hidden personalities

Every hero has one of ten hidden personalities, which you have to work out from how it behaves. A personality only nudges a few decisions. Thieves are two to three times as likely to be Greedy, Reckless, Craven, Idlers or Spendthrifts, and seldom Dutiful or Companions.

| Personality | Tendencies |
|---|---|
| Reckless | Likes monster bounties, flees less, retreats later, hunts 40% more, drinks potions late |
| Craven | Dislikes monster bounties, flees more, retreats earlier, hunts 40% less, is less brave defending town |
| Greedy | Loves every bounty and keeps a cash reserve |
| Dutiful | Cares less for bounties, hardly ever loafs, rushes to defend the town from 50% further away and is braver there |
| Glory-seeker | Loves monster bounties and hunting; dislikes scouting |
| Wanderer | Explores and patrols more and likes scouting bounties |
| Spendthrift | Likes bounties and carries 3 of each potion instead of 2 |
| Prudent | Cares less for monster bounties, drinks potions early and retreats a little sooner |
| Companion | Joins any nearby hero's fight and gets on with everyone |
| Idler | Thinks more slowly, wants bigger bounties, loafs three times as often and stays close to town |

### Relationships

Every hero keeps a hidden opinion of each other hero, from −100 to 100. The hero's Overview tab lists its closest friends and worst rivals.

- **What shapes opinions:** first impressions (guild, class, CHA and personality), chatting, shared kills, rescues, heals, shared lair spoils, stolen bounties and deserting a fight. A first impression of a Thief always lands at least 25 points from neutral, and opinions of Thieves change 1.5 times as fast.
- **What opinions do:**
  - Friends count for more in the strength-in-numbers check, and rivals for nothing.
  - Heroes help friends in fights and tag along on their hunts.
  - Healers won't heal heroes they hate.
- **Brawls:** heroes who hate each other may start a fist fight at half damage, which ends when one side yields. Rarely, a deep feud ends in a fight to the death.

## Parties

The **Guild Hall** lets heroes form parties of up to **4**. Each Guild Hall holds **4 parties** at a time. Its panel has an **All** tab with a summary of every party and one tab per party (**Party 1** to **Party 4**). A party's tab shows its name and leader, what it is doing (gathering, resting in town, fighting, chasing a bounty or heading for a lair), the party's total health and each member's level, class, health bar and current task. Click a name to fly to that hero.

![A party's tab in the Guild Hall](models/screenshot-party-tab.png)

- **Joining.** Heroes near the Keep look for a party now and then. Companions, Dutiful heroes, Friars and Stonewardens are keen; Pathfinders, Thieves, Greedy heroes and Idlers aren't. A hero joins the party it likes best, or starts one with a friend if the hall has room.
- **The leader** is picked at random, weighted toward high CHA and members' approval. Leaders rarely change unless disliked.
- **A party's day:**
  1. It splits up in town to shop and rest.
  2. It gathers at the Guild Hall.
  3. It goes out adventuring for 100 to 200 seconds. The leader makes every call, and the members fight what the leader fights and flee when the leader flees. A member within 600 px of a shop may slip away for better gear it can afford, and then catches up.
  4. It comes home and re-forms.
- **Leaving.** Members who dislike the leader, or outlevel it by a lot, tend to leave.

## Gathering for a hard fight (Unity 0.9.19, not in the browser game)

A lair with strong guards, such as a Troll Den with three Frost Giants, is too much for one hero. Heroes who take a **bounty** on such a lair, or on one of its guards, now attack it together. It counts as a hard fight when it is more than 1.5 times as strong as your average hero.

- **They count on each other.** A hero weighs the danger against everyone who might come, not just itself: the heroes already going, and part of those who are free. The more gold, the more of them it counts on: 40% at 75 gold and 90% from 400. If even that would not be enough, it stays home.
- **More may go at once.** Up to 80% of your heroes can be out for a rich bounty like this, instead of half, and sharing the reward with many puts them off less.
- **They gather first,** about 470 px from the lair on your side, out of its guards' sight.
- **They attack together** once they are 2.2 times as strong as the lair and its guards, or after a minute if they are at least 1.6 times as strong. The log says how many go. If too few come, they give up for a minute. More gold brings them back at once.
- **Nobody runs alone.** While the band can win, only badly hurt heroes fall back. When it can't, everyone breaks off, and those who still want the bounty gather again.
- **Other heroes keep away:** walks and scouting trips no longer pass close to a lair that is too strong for the hero, and nobody hunts a single guard while the others stand beside it.

## The hero director

One system, the **hero director** (since 0.92.0), watches where your heroes' strength is. It is the counterpart of the [monster director](#the-monster-director) and is there to fix two problems: too many heroes out in the wilds when an attack comes, so the town falls before they get back, and too many heroes idling in town, so the lairs stand longer than they need to.

**It measures strength.** A hero's strength is its **power** (from its level, stats, gear and subclass; the number it compares with a monster's threat number) times the share of its health it has left, so hero and monster strength can be compared directly. Twice a second the director adds up:

| Figure | What it counts |
|---|---|
| Total strength | Every living hero |
| Away from town | Heroes more than 240 px from all of your buildings |
| In town | All the others |
| &nbsp;&nbsp;Idle | Ready heroes with nothing to do: no fight, bounty, friend or party to follow, and no errand or walk that leads out of town |
| &nbsp;&nbsp;Resting or running | Heroes indoors (healing or drinking), fleeing or falling back. They can't help right now |
| Defending the town | Heroes in town who are ready to fight, plus town guards and armed Watchtowers. Guards and towers have no power number, so theirs is worked out from their health and damage. Summoned pets are not counted |

**It judges the balance.** The defence it wants is a quarter of your total hero strength, or 1.25 times the monster strength attacking the town if that is more. From that it says:

- **Too few at home**: the defence is below what it wants. It also knows how much strength is missing.
- **Too many idle**: more than 30% of your hero strength is idling in town and could leave without the defence dropping too low. It also knows how much could go.
- **Even**: neither.

**It decides who may leave.** Since 0.93.0 a hero only heads out to explore or hunt if the defenders left behind still meet the defence it wants (see [How heroes think](#how-heroes-think)). In 20 headless test games the town had too few defenders about 5% of the time and too many idle heroes about 2% of the time (3% and 67% before 0.93.0).

**Its other controls are neutral.** They are built and tested for a later balancing system, but nothing in the game moves them yet:

- **Roaming**: how keen heroes are to leave town for lairs, hunts, places in the wilds, scouting and patrols (×1 is normal, ×0 keeps them about town, ×2 is twice as keen).
- **Duty**: how far away heroes notice monsters raiding the town.
- **Call home**: brings a set amount of strength back, quickest to arrive first, to the building under the strongest attack (or the Keep). Called heroes stay for 60 seconds and take no new bounties or hunts meanwhile. Heroes on a bounty, fighting a monster, hurt or running are left alone, and a called party leader brings the party.
- **Send out**: sends a set amount of idle, healthy strength past the town's edge, strongest first.

**See it at work.** Press **M** to show or hide both directors' read-out in the top left corner. A graph at the top compares the two sides over the whole game, on one scale:

- The **blue** line is the strength defending the town: ready heroes, guards and armed towers.
- The **red** line is the monster strength attacking it, at the buildings or on the way. When red rises above blue, the town is outmatched.
- Hover over the graph to read both values at that moment.

It adds a point every 2 seconds, with the average defence and the highest attack in that time so short raids stay visible. After 20 minutes neighbouring points are merged and the spacing doubles, so the graph always covers the whole game. Both directors' figures sit below it.

![The graph of defence and attack above both directors' figures](models/screenshot-hero-director.png)

## Shops and items

There are three shops, each with 3 tiers. To put an item on sale, the shop must be at that item's tier, and you must **research** the item: pay its research cost and wait 15 + 15 × tier seconds. Each shop type researches one item at a time. Heroes buy with their own gold, picking the best upgrade they can afford. CHA gives them a discount.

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
| Healing Tonic | Marketplace | 1 | 25 | Free | Heals 55% when badly hurt |
| Trail Rations | Marketplace | 1 | 10 | 60 | Heals 25% between fights |
| Throwing Knives | Marketplace | 1 | 30 | 80 | Thrown for 300% damage |
| Greater Tonic | Marketplace | 2 | 60 | 180 | Full heal when badly hurt |
| Bravery Draught | Marketplace | 2 | 40 | 150 | Drunk instead of fleeing: +20% damage |
| Fire Flask | Marketplace | 2 | 45 | 180 | Thrown for 200% damage in an area |
| Elixir of Life | Marketplace | 3 | 150 | 400 | Revives the hero once at half health |
| Haste Potion | Marketplace | 3 | 70 | 300 | Attacks 35% faster for 15 s |
| Giant's Brew | Marketplace | 3 | 90 | 320 | +50% damage for 15 s |
| Ring of Warding | Magic Store | 1 | 80 | 100 | +15% magic resist |
| Ring of Might | Magic Store | 1 | 90 | 100 | +3 main stat |
| Ring of Vigor | Magic Store | 1 | 80 | 100 | +3 CON |
| Ring of Spellguard | Magic Store | 2 | 180 | 220 | +30% magic resist |
| Ring of Swiftness | Magic Store | 2 | 180 | 220 | +4 DEX, +10% speed |
| Ring of Mending | Magic Store | 2 | 200 | 240 | Regenerates 1% health per second |
| Ring of the Archon | Magic Store | 3 | 380 | 450 | +3 to every stat |
| Ring of Fireblast | Magic Store | 3 | 400 | 450 | Blasts an area for 200% damage every 12 s |
| Ring of Lifebinding | Magic Store | 3 | 350 | 420 | +15% life steal |

**Consumables are used automatically.** In a fight, a hero estimates whether it can win. It drinks a potion only if the potion would turn a loss into a win, and it saves it if it would win anyway or lose regardless. Higher INT makes that estimate more accurate. Heroes carry up to 2 of each consumable.

**Tonics on the run** (since 0.96.3). A hero falling back or fleeing below half health drinks a Healing Tonic, or a Greater Tonic if it has no other, when a monster or Goblin Watchtower can still reach it. About 1 time in 10 it is too frightened to think of it for 15 seconds. If nothing is after it, it keeps the tonic and heals by resting.

**Potions mid-fight (Unity 0.9.17, not in the browser game yet).** A hero used to run when its health got low, whether or not it had a potion that could help, then drink a tonic on the run, feel better and turn back into the same fight. Now it looks through its whole pack first and makes up its mind once:

- **It weighs every potion, alone and together:** Healing Tonic or Greater Tonic, Haste Potion, and Giant's Brew or Bravery Draught. If it thinks it is losing, it drinks the fewest that would win the fight, and the cheapest of those. If nothing would, it saves them. Before, a hero below 75% health with a tonic never looked at its other potions, and none ever drank two together.
- **It counts all its tonics, but drinks them one at a time.** A hero with two or three judges the fight as if it will drink each one when it gets hurt again. In a fight it drinks a tonic only below half health (75% before), so little is wasted. An Elixir of Life doesn't count: nobody plans to die.
- **It is never quite sure.** A hero gets one gut feeling per fight about how it is going, which can be too hopeful or too gloomy, so it sometimes drinks for nothing, or runs from a fight it could win. Intelligence makes it more accurate: in a close fight that one Haste Potion would win, a hero with 18 Intelligence drinks it 2 times in 3, one with 8 about 1 time in 6.
- **Stand:** a hero about to run does the same check. If some of its potions would win and leave it healthy enough, it drinks them and fights on. A frightened hero must also find the courage, so cowardly heroes still run more. A Bravery Draught gives it that courage, but no longer in a fight it thinks it would lose.
- **No second thoughts:** for 10 seconds after drinking, nothing frightens it off. Bad wounds still do.
- **Run:** otherwise it runs. If it drinks a tonic on the way because something is still after it, it keeps running until it has rested at its guild, however healthy it is by then. Only the Royal Decree power calls it back.

Drinking takes no attack: potions have their own timer. In 96 full test games before and 96 after, with a computer player, on all four maps:

| | 0.9.16 | 0.9.17 |
|---|---|---|
| Tonics drunk on the run | 4,056 | 2,850 |
| of those, heroes who went back to fighting within 20 seconds without resting | 3,841 (95%) | 0 |
| Tonics drunk while fighting | 3,208 | 4,025 |
| Haste Potions, Giant's Brews and Bravery Draughts drunk | 104 | 183 |
| Times a hero drank two or more potions together | 0 | 15 |
| Times a hero ran away | 27,004 | 19,740 |
| Heroes lost per game | 24.7 | 19.5 |
| Games won | 50 | 63 |
| Games lost | 46 | 33 |

**Gear shows on the hero.** Each armor tier changes its outfit, shields and weapons glint or glow at higher tiers, and a tier 3 ring adds a faint aura.

## Combat

- **Armor** reduces physical damage and **magic resist** reduces magic damage, each by its percentage, up to 85%.
- **Dodge** avoids a hit entirely, along with whatever the hit would have done besides damage: stuns, knockback, bleeding, chill and so on. **Critical hits** deal double damage and **life steal** heals the attacker.
- Many skills carry an extra effect: slow, bleed, weaken, expose, knockback, drag, daze, terrify, drain, chain, execute, shields or haste. These work on heroes and monsters alike.
- **Several effects at once.** Every blessing, battle cry, shield, mark, curse and stun keeps its own strength and its own time. When two of the same kind overlap, the stronger one counts, and a weaker one that lasts longer takes over when it ends. So a Sanctuary doesn't end a Constellation, and small wounds don't keep a strong rot going. Attack boosts and damage cuts are counted apart.
- Ranged attackers fire projectiles, and splash attacks hit everything nearby.
- Units push gently apart, so a crowd spreads around its target instead of stacking into one pile.

### Stuns hit one target

Since Unity 0.8.2 and browser 0.96.4, **a stun only ever hits one target**. Every skill, god power and slam that used to stun a whole area now deals area damage and slows instead, for heroes and monsters alike. A slowed unit still fights back, it only moves slower. New skills should follow the same rule unless their description says otherwise.

- **Still stuns, one target at a time:** Pinning Arrow, Riptide, Boulder Toss, Entangle, Tentacle Lash, Sunder, Shove Back, Crippling Shot (the Deadeye's), Sun Hammer, Righteous Charge, Seismic Punch, Meteor Fist, Psychic Lance, Pounce, Two Puppets, the Deep Hunger god power and, in the browser game, Yellow Sign, Disarm and the ice monsters' charge. In Unity, Sunder no longer stuns since 0.9.6, when it became a [passive](#hero-subclasses).
- **The Fallen Star's landing** stuns only the monster it leaps onto. Others caught in it are slowed by 40% for 3 seconds.
- **The Cairnback's Ground Slam** does as much damage as its normal hit (80% before) and slows by 40% for 3 seconds, in place of a 1.5 second stun.
- **God powers:** Blinding Noon, Falling Star, Tremor, Grasping Roots and Drowning Dream hurt and slow ([the numbers](#the-five-god-powers)).
- **Unity's own passives:** Noonday, Shed Flesh and My Voice Is Dead slow, and the last two now do damage too.
- **Browser only:** the Ink Burst mutation went from 50% damage and a 1.5 second stun to 90% and a 40% slow. When a Deepcaller drags several shooters in at once, only the nearest is stunned.

#### The five god powers

Damage grows as the game goes on. These are the numbers at the start.

| Power | Before | Now |
| --- | --- | --- |
| **Blinding Noon** | Stun 3 s, 120 damage to undead | 100 damage (220 to undead), slow 50% for 5 s |
| **Falling Star** | 260 damage, stun 1.5 s | 320 damage, slow 40% for 4 s |
| **Tremor** | 60 damage, stun 2.5 s | 150 damage, slow 50% for 5 s |
| **Grasping Roots** | Stun 4 s | 80 damage, slow 60% for 8 s |
| **Drowning Dream** | Sleep 7 s, +60% damage taken for 10 s | 120 damage, slow 60% and +60% damage taken for 10 s |

<details>
<summary>All 41 skills that changed, with their damage</summary>

| Who | Skill | Before | Now |
| --- | --- | --- | --- |
| Tidecaller | **Undertow** | 60%, stun 1.5 s | 100%, slow 40% for 4 s |
| Stonewarden | **Tremor** | 90%, stun 1 s | 120%, slow 30% for 4 s |
| Deepcaller | **Grasp of the Deep** | 60%, stun 1.5 s | 100%, slow 40% for 4 s |
| Voidseer | **Madness** | 40%, stun 2 s | 90%, slow 50% for 4 s |
| Sun Friar | **Lantern Flash** | 30%, stun 2 s | 90%, slow 40% for 4 s |
| Bulwark | **Bulwark Slam** | 120%, stun 1.5 s | 150%, slow 40% for 4 s |
| Stormcaller | **Thunderclap** | 130%, stun 1 s | 160%, slow 30% for 4 s |
| Stormcaller | **Tempest** | 320%, stun 1.5 s | 360%, slow 40% for 4 s |
| Runeward | **Rune Prison** | 40%, stun 3 s | 120%, slow 60% for 5 s |
| Runeward | **Rune Burst** | 240%, stun 1.5 s | 280%, slow 40% for 4 s |
| Thornwarden | **Snare Trap** | 50%, stun 2 s | 100%, slow 50% for 4 s |
| Thornwarden | **Strangleroot** | 150%, stun 3 s | 220%, slow 60% for 5 s |
| Dawnkeeper | **Blinding Dawn** | 50%, stun 2 s | 110%, slow 40% for 4 s |
| Stormtide | **Undertow Pull** | 60%, stun 2 s | 110%, slow 50% for 4 s |
| Stormtide | **Drowning Deep** | 300%, stun 2 s | 350%, slow 50% for 4 s |
| Mountainheart | **Landslide** | 140%, stun 1.5 s | 180%, slow 40% for 4 s |
| Quakefist | **Shockwave** | 180%, stun 1 s | 210%, slow 30% for 4 s |
| Quakefist | **Cataclysm** | 300%, stun 2 s | 350%, slow 40% for 4 s |
| Leviathan Spawn | **Crushing Coil** | 120%, stun 1.5 s | 160%, slow 40% for 4 s |
| Leviathan Spawn | **Undertow Grip** | 60%, stun 2.5 s | 120%, slow 60% for 4 s |
| Leviathan Spawn | **Depths Rise** | 260%, stun 2 s | 310%, slow 50% for 4 s |
| Outer Herald | **Shriek** | 50%, stun 2 s | 110%, slow 40% for 4 s |
| Mindwarden | **Psychic Storm** | 200%, stun 2 s | 250%, slow 50% for 4 s |
| Packcaller | **Stampede** | 240%, stun 1 s | 270%, slow 30% for 4 s |
| Astromancer (browser only) | **Gravity Well** | 40%, stun 2.5 s | 100%, slow 60% for 4 s |
| Starward (browser only) | **Star Bind** | 50%, stun 3 s | 120%, slow 60% for 5 s |
| Starward (browser only) | **Starfall Shield** | 200%, stun 1.5 s | 240%, slow 40% for 4 s |
| Goblins | **Smoke Bomb** | 20%, stun 1.5 s | 60%, slow 35% for 4 s |
| Bog Hulks | **Swamp Grasp** | 40%, stun 2 s | 50%, slow 40% for 4 s |
| Bog Hulks | **Quagmire** | 30%, stun 2.5 s | 70%, slow 50% for 4 s |
| Bog Hulks | **Earthquake** | 100%, stun 1 s | 100%, slow 30% for 4 s |
| Wraiths | **Wail** | 50%, stun 1.2 s | 80%, slow 30% for 4 s |
| Frost | **Avalanche** | 40%, stun 2.2 s | 90%, slow 50% for 4 s |
| Frost | **Blizzard** | 160%, stun 1 s | 110%, slow 40% for 4 s |
| Spiders | **Web Shot** | 30%, stun 2 s | 70%, slow 50% for 4 s |
| Spiders | **Cocoon** | 50%, stun 3 s | 70%, slow 50% for 4 s |
| Undead | **Dread Aura** | 20%, stun 1.5 s | 60%, slow 30% for 4 s |
| Fetch | **Hollow Grin** | 30%, stun 1.2 s | 60%, slow 30% for 4 s |
| Ossuary | **Grave Dust** | 40%, stun 1.5 s | 80%, slow 40% for 4 s |
| Cairnback | **Mountain Step** | 150%, stun 1 s | 170%, slow 30% for 4 s |
| Rider | **Trample** | 110%, stun 1 s | 130%, slow 30% for 4 s |

Bulwark Slam, Rune Prison, Blinding Dawn, Landslide, Shockwave and Undertow Grip are level 15 skills. In Unity they became [passives](#hero-subclasses) in 0.9.6, so their numbers here are the browser game's.

</details>

## Monsters

Each monster family has its own behaviour, skills and look.

- **Levelling.** Monsters level up by fighting, up to level 8. Killing heroes, guards, peasants, tax collectors, buildings, minions or other monsters all gives experience. If the killer is already dead, a building burns down or a Goblin Watchtower makes the kill, it goes to the monster that lit the fire or to the nearest living monster, its own family first. Each level adds 8% health and 4% damage, the same base growth as heroes (since 0.95.0; it was 15% and 12%), and they learn skills at levels 3, 5 and 7. Heroes also gain stat points as they level, which about matches the skills monsters learn, so a hero fighting a monster of its own level has about the same odds at any level. The healing that some monsters cast grows by the same 8%.
- **Threat follows real strength.** The threat number heroes weigh before a fight grows with the square root of health × damage: ×1.24 at level 5 and ×1.41 at level 8.
- **Mire Titans regenerate less in combat** (since 0.90.6). A Mire Titan regenerates 3% of its health a second plus any skill regen (Bog Regrowth, Primordial) out of combat, and a quarter of that in combat: while it has a foe, is falling back, or was hit in the last 5 s. It doesn't regenerate triple while falling back. These rates are the same at every level. No other monster is affected. Its damage used to grow more gently than other monsters' past level 4; now they all grow alike.
- **Evolution.** Some monsters evolve into a stronger form at a set level. This is the one real jump in strength: the new form keeps its level but has its own, higher base health and damage. It happens only after 20 seconds out of combat, so keep pressure on veterans.
- **Game time.** All monsters get stronger over time: ×(1 + minutes ÷ 20). The Unity version [grows them differently](#monster-categories-unity-0918-not-in-the-browser-game) and stops after 30 minutes.
- **Veteran spawns.** Every lair and town spawner hatches higher-level monsters as the game goes on: +1 level every 8 minutes, rounded at random so it creeps up gradually, up to level 5. New monsters average about level 2 at 8 minutes, 3 at 16 and 4 at 24. Because evolution is tied to level, this means lairs start sending out evolved forms (Plague Rats, Brutes, Frost Giants, Rime Specters and so on) once their spawns have been out of combat for 20 seconds. Wandering bands are not affected.
- **Leash.** A monster gives up a chase once it is too far from where the chase began, and walks back. Raiders and hunters never give up. After giving up it ignores that enemy for 4 to 7 s, even if it is shot by them or a lair-mate calls for help, and takes no new target while it walks back (1.5 to 6 s, however long the walk takes) unless an enemy is right on top of it, or (from 1.5 s after it gave up) another enemy hits it from within 260 px: it fights back against that one (see **Fighting back** below). Wandering bands that stray more than 420 px from their ground give up the same way, but not in the middle of a melee, and out there they only take up an enemy that is already in melee with them.
- **Committing to a target.** Monsters don't flip between fighting and retreating. One that is falling back takes no target at all, however often it is hit (a Sellsword's Taunting Roar doesn't reach it either), and the Oathless Rider takes none while it rides off to recover. A monster never takes up an enemy it would drop straight away: one more than 380 px off (a Dirgehound pack only pulls in the hounds close enough to its quarry) (850 px for a spider hunting party, 160 px for the Cairnback, 260 px for an Ossuary Crawler). A spider hunting party that meets a guard or townsfolk before any hero keeps fighting it instead of dropping it every half second, and switches to a hero once one comes within 800 px.
- **Turning on defenders.** A monster smashing a building often turns on a hero or guard who hits it. Some single-minded monsters never do, and their info panel says so.
- **Closest enemy first.** Almost every monster goes for the nearest hero, guard, pet or townsfolk it notices (pets and townsfolk count from a little closer in). A monster still walking up to its target switches to an enemy that is at most 60% as far away. The exceptions: Ash Wraiths hunt the weakest hero, spiders the most isolated hero (Web Spinners the nearest hero not yet webbed), imps and undead go for buildings unless a hero, guard or pet is within 60 px, and the Oathless Rider, Cairnback, Ossuary Crawler and Dirgehounds choose in their own ways (see [True wanderers](#true-wanderers)). Goblins keep their cap of 4 on one enemy at first (see below).
- **Morale.** A monster in a fight checks its nerve about twice a second: its health fraction × (0.5 + its family's share of the fighting strength within 140 px), +0.1 near a leader of its family (Warchief, Rat King, Magma Fiend, Broodmother) and −0.15 for 12 s after such a leader dies within 300 px (goblins lose no morale when a Warchief dies: they deal 30% less damage for 15 s instead). Below its family's threshold it falls back to its lair or band for 3 to 6 s (bog hulks 6 s), then may fight again, and can't break again for 6 s after that. A monster whose nerve broke stays **shaken**: it only goes back in when its morale standing next to the target (counting that spot's allies and enemies) would be at least 0.1 above its threshold, or an enemy is right on top of it, or an enemy has just hit it from within 260 px (it fights back, see below). Before, a Broodling would fall back, turn on the same hero half a second later, fall back again, and so on. Thresholds: sewer vermin, imps 0.45; Ossuary Crawlers 0.4; gnarlings, bog hulks, spiders, Fetchlings 0.3; wraiths and wisps 0.25. Undead, trolls, the Oathless Rider, the Cairnback and goblin warbands never lose their nerve this way (a warband routs as a group). This replaces the old one-off rules: imps fleeing when outnumbered, a lone rat fleeing below 70%, a hulk sinking home below 30%.
- **Calling for help.** A monster hit by a hero, guard, pet or townsfolk calls its lair-mates (or the rest of its wandering band) within 180 px, at most once every 2 s. Each idle one joins in against its own nearest enemy within 260 px.
- **Defending the lair.** A lair hit by a hero, guard, pet or townsfolk calls its own monsters within 300 px, at most once every 2 s. Each idle one goes for its nearest enemy within 300 px, or the attacker. Hidden bog hulks surface for it.
- **Fighting back.** A monster that is hit fights back, even while it walks back after a chase or is shaken. An enemy that hit it in the last 1.5 s from within 260 px is taken as its target, as long as it isn't one the monster is ignoring after giving up on it, and the monster isn't falling back. A monster that turns on its attacker this way holds its nerve for 4 s, so it doesn't break and run the moment it gets there. Before 0.90.5 a monster walking back ignored everyone not right on top of it for up to 6 s, and a hurt, shaken one never went back in, so heroes could shoot it to death while it stood still. In headless games (3 regions, 2 seeds) hits that a walking-back or shaken monster took without fighting back fell from 88 to 26.
- **Straight in.** Melee monsters walk straight at their target. They no longer fan out to take spots on a ring around it (that was removed in 0.90.3), so a pack arrives from the side it came from.
- **Only Web Spinners kite.** Ranged monsters stand and shoot. Web Spinners are the one exception: they back away from a melee hero who gets within 60% of their range, still shooting.

| Family | Behaviour |
|---|---|
| Gnarlings | Pack fighters. Hexers heal, the Warchief first, and a Warchief boosts damage. Each goblin goes for the nearest enemy with room: at most 4 gang up on one target at first, and one more may join every 3 s. If the nearest is full it takes the next nearest, and if every one is full it waits for a gap. Villages grow and send warbands (see [Goblin villages](#goblin-villages-and-the-war-leader)). |
| Bog Hulks | **Lie in ambush.** An idle hulk within 180 px of its mire's edge, calm for 4 s and above 60% health, submerges: you only see ripples, and heroes can't see or target it. It surfaces when hit or called for help, or **lunges** at the nearest enemy within 70 px of it or within 140 px of the mire's edge, closing at 2.5× speed with +60% damage on its first hit. Hulks hit hard, regenerate, and fall back to heal when their nerve breaks, then go back to lurking. A hungry hulk sometimes leaves to smash a house. Their ground-slam skills (Belly Flop, Earthquake) hurt a crowd, and Earthquake slows it, but no longer one-shot mid-level heroes. |
| Ash Wraiths | Strike from range and hunt the weakest hero. They no longer back away from attackers. During **ash storms** every wraith hunts your heroes. |
| Frost Trolls | Charge from range, knocking foes down. They never retreat and rage below half health. A hungry troll sometimes smashes a house. |
| Rime Wisps | Drift in flocks, slow heroes with frost bolts and burst when they die. When a fighter gets within 45 px a wisp blinks to the side of a flock-mate (one at least 110 px from that fighter), or straight back if there is none. During **blizzards** they hunt your heroes. |
| Imps | Go for your **buildings** and set them on fire. They spread the fire: a building already burning counts as 400 px further away, and each other building within 120 px of it as 40 px closer. Melee imps go for heroes and guards who come within 120 px of a Flamecaller, so it can keep burning. An imp that loses its nerve runs to a different building 200 to 600 px away rather than home, and skips the building it fled for 15 s. They gather in the rift until it **erupts**, and later eruptions are led by a Magma Fiend. |
| Spiders | Spinners web the nearest hero not yet webbed and keep their distance (the only monsters that kite). The rest hunt the most isolated hero in reach and rush webbed or slowed heroes much faster. With 2 or more of her brood nearby, the Broodmother holds about 110 px off until 2 of them are on her target, unless that target is hitting her or is already within her reach. Nests spit broodlings at heroes who come close and send hunting parties. |
| Sewer vermin | Swarm in numbers, ring their target and scatter when friends fall. A Rat King rallies them, and when he drops below 60% health every rat within 160 px turns on whoever he is fighting. |
| Undead | Never retreat and march on buildings in order: on a raid, Bone Archers wait until a Bonewalker, Ghoul or Grave Knight of their wave is at least 60 px ahead of them. Bonewalkers may pull themselves back together once. |

### Monster stats

Base values at level 1, before region Power and game-time scaling. These are the browser game's. The Unity version has [its own health, damage and evolution levels](#monster-categories-unity-0918-not-in-the-browser-game).

| Monster | Family | Health | Damage | Attack | Range | Speed | Armor / MR | Evolves into (level) |
|---|---|---|---|---|---|---|---|---|
| Gnarling Cutter | Gnarlings | 42 | 6 | 1 s | Melee | 58 | 10% / 0% | Gnarling Brute (3) |
| Gnarling Slinger | Gnarlings | 30 | 5 | 1.4 s | 110 | 60 | 5% / 0% | Gnarling Sharpeye (4) |
| Gnarling Hexer | Gnarlings | 36 | 4 | 1.6 s | 90 | 52 | 0% / 30% | Gnarling Elder Hexer (4) |
| Gnarling Brute | Gnarlings | 110 | 13 | 1.1 s | Melee | 55 | 30% / 0% | Gnarling Warchief (6) |
| Gnarling Sharpeye | Gnarlings | 60 | 11 | 1.1 s | 150 | 60 | 10% / 5% | — |
| Gnarling Elder Hexer | Gnarlings | 80 | 8 | 1.4 s | 100 | 52 | 5% / 45% | — |
| Gnarling Warchief | Gnarlings | 260 | 15 | 1.1 s | Melee | 56 | 30% / 10% | Goblin War Leader (8, from its own kills; one per map) |
| Goblin War Leader | Gnarlings | 560 | 24 | 1.1 s | Melee | 58 | 40% / 15% | — |
| Bog Hulk | Bog Hulks | 190 | 17 | 1.4 s | Melee | 34 | 45% / 0% | Mire Titan (4) |
| Mire Titan | Bog Hulks | 480 | 32 | 1.6 s | Melee | 30 | 55% / 5% | — |
| Ash Wraith | Ash Wraiths | 85 | 8 | 1.3 s | 90 | 66 | 30% / 0% | Ash Revenant (4) |
| Ash Revenant | Ash Wraiths | 190 | 15 | 1.1 s | 120 | 72 | 50% / 15% | — |
| Frost Troll | Frost | 175 | 16 | 1.3 s | Melee | 40 | 40% / 5% | Frost Giant (4) |
| Frost Giant | Frost | 450 | 30 | 1.5 s | Melee | 34 | 50% / 10% | — |
| Rime Wisp | Frost | 75 | 8 | 1.2 s | 100 | 70 | 15% / 30% | Rime Specter (4) |
| Rime Specter | Frost | 175 | 15 | 1.1 s | 125 | 74 | 35% / 45% | — |
| Cinder Imp | Imps | 34 | 6 | 0.8 s | Melee | 80 | 5% / 10% | Magma Fiend (5) |
| Flamecaller Imp | Imps | 30 | 6 | 1.4 s | 100 | 66 | 0% / 20% | Magma Fiend (5) |
| Magma Fiend | Imps | 220 | 16 | 1.1 s | Melee | 54 | 30% / 25% | — |
| Broodling | Spiders | 24 | 4 | 0.6 s | Melee | 86 | 5% / 0% | Widow Hunter (3) |
| Web Spinner | Spiders | 45 | 7 | 1.3 s | 110 | 62 | 5% / 10% | Broodmother (5) |
| Widow Hunter | Spiders | 95 | 12 | 0.9 s | Melee | 82 | 15% / 5% | Broodmother (6) |
| Broodmother | Spiders | 270 | 15 | 1.2 s | Melee | 48 | 30% / 15% | — |
| Sewer Rat | Sewer vermin | 20 | 4 | 0.7 s | Melee | 74 | 0% / 0% | Plague Rat (3) |
| Plague Rat | Sewer vermin | 55 | 8 | 0.8 s | Melee | 70 | 10% / 20% | Rat King (6) |
| Rat King | Sewer vermin | 200 | 15 | 0.9 s | Melee | 60 | 25% / 20% | — |
| Gutter Roach | Sewer vermin | 14 | 3 | 0.5 s | Melee | 90 | 15% / 0% | — |
| Sewer Ooze | Sewer vermin | 60 | 6 | 1.2 s | Melee | 38 | 0% / 30% | — |
| Bonewalker | Undead | 75 | 9 | 1.1 s | Melee | 46 | 25% / 10% | Grave Knight (4) |
| Bone Archer | Undead | 50 | 8 | 1.4 s | 130 | 46 | 15% / 10% | — |
| Grave Ghoul | Undead | 70 | 8 | 0.8 s | Melee | 64 | 10% / 10% | — |
| Grave Knight | Undead | 220 | 20 | 1.2 s | Melee | 44 | 55% / 15% | — |
| Fetchling | Wanderer | 90 | 8 | 1.1 s | Melee | 62 | 15% / 15% | — |
| Ossuary Crawler | Wanderer | 120 | 10 | 1.2 s | Melee | 45 | 35% / 10% | Ossuary Wyrm (5) |
| Ossuary Wyrm | Wanderer | 320 | 18 | 1.3 s | 110 | 42 | 45% / 15% | — |
| Oathless Rider | Wanderer | 220 | 15 | 1.2 s | Melee | 78 | 40% / 10% | — |
| Dirgehound | Wanderer | 50 | 6 | 0.9 s | Melee | 88 | 10% / 0% | — |
| Cairnback | Wanderer | 1200 | 40 | 2 s | Melee | 24 | 60% / 30% | — |

**The Ash Revenant** has 40% armor instead of 50% in the Unity version (since 0.9.2). It keeps what makes it a revenant: it strikes from range 120, is fast, dodges 1 attack in 5, hunts the weakest hero, joins ash storms, learns the same skills and is still weak to magic (15% resistance).

### Monster categories (Unity 0.9.18, not in the browser game)

In the Unity version every monster belongs to a category that says how many heroes it takes to beat it. Its page shows the category.

| Category | What it means | Examples |
|---|---|---|
| **Swarm** | One hero beats five or more | Rats, roaches, imps, broodlings |
| **Group** | One hero beats three to five | Unevolved goblins, skeletons, ghouls |
| **Solo** | One hero beats one or two | Warchief, Brute, wraiths |
| **Party** | Two to four heroes beat one | Bog Hulk, Frost Troll, Grave Knight, Magma Fiend |
| **Multi-party** | Four to eight heroes beat one | Mire Titan, Frost Giant, War Leader, Cairnback |
| **Raid** | Eight to sixteen heroes beat one | None yet |

It is measured in fights between heroes and monsters from the middle of the same game, around 15 to 20 minutes. Early on every monster is a little harder than its category, and late heroes find old monsters easier. Health and damage below replace those in the [table above](#monster-stats) and are at level 1, like there. Threat is the number heroes compare with their own power, and follows from the heroes a monster takes.

| Monster | Category | Heroes to beat it | Health | Damage | Threat | Evolves into (level) |
|---|---|---|---|---|---|---|
| Gutter Roach | Swarm | 1 for 8 | 14 | 3 | 0.28 | — |
| Sewer Rat | Swarm | 1 for 8 | 20 | 4 | 0.31 | Plague Rat (3) |
| Cinder Imp | Swarm | 1 for 6 | 32 | 5.5 | 0.4 | Magma Fiend (7) |
| Broodling | Swarm | 1 for 6 | 24 | 4 | 0.4 | Widow Hunter (3) |
| Flamecaller Imp | Swarm | 1 for 5 | 36 | 6.9 | 0.45 | Magma Fiend (7) |
| Gnarling Slinger | Group | 1 for 4 | 40 | 6.7 | 0.54 | Gnarling Sharpeye (5) |
| Gnarling Hexer | Group | 1 for 4 | 36 | 4 | 0.59 | Gnarling Elder Hexer (5) |
| Sewer Ooze | Group | 1 for 4 | 62 | 6.2 | 0.59 | — |
| Gnarling Cutter | Group | 1 for 4 | 48 | 6.8 | 0.61 | Gnarling Brute (5) |
| Plague Rat | Group | 1 for 4 | 45 | 6.5 | 0.66 | Rat King (6) |
| Bone Archer | Group | 1 for 3 | 44 | 7.1 | 0.68 | — |
| Grave Ghoul | Group | 1 for 3 | 53 | 6.1 | 0.71 | — |
| Bonewalker | Group | 1 for 3 | 56 | 6.8 | 0.73 | Grave Knight (4) |
| Dirgehound | Group | 1 for 3 | 50 | 6 | 0.73 | — |
| Web Spinner | Group | 1 for 3 | 38 | 6 | 0.75 | Broodmother (5) |
| Gnarling Sharpeye | Solo | 1 for 2 | 67 | 12.2 | 1.21 | — |
| Ash Wraith | Solo | 1 for 2 | 102 | 9.6 | 1.34 | Ash Revenant (4) |
| Ossuary Crawler | Solo | 1 for 2 | 128 | 10.7 | 1.34 | Ossuary Wyrm (5) |
| Gnarling Brute | Solo | 1 for 2 | 110 | 13 | 1.23 | Gnarling Warchief (7) |
| Rime Wisp | Solo | 1 for 2 | 88 | 9.4 | 1.36 | Rime Specter (4) |
| Widow Hunter | Solo | 1 | 95 | 12 | 1.62 | Broodmother (6) |
| Gnarling Elder Hexer | Solo | 1 | 65 | 6.5 | 1.7 | — |
| Fetchling | Solo | 1 | 90 | 8 | 1.9 | — |
| Broodmother | Solo | 1 | 208 | 11.6 | 1.97 | — |
| Gnarling Warchief | Solo | 1 | 195 | 11.2 | 2.02 | Goblin War Leader (8) |
| Rat King | Solo | 1 | 128 | 9.6 | 1.77 | — |
| Oathless Rider | Solo | 1 | 187 | 12.8 | 2.07 | — |
| Rime Specter | Party | 2.6 | 262 | 20 | 5.8 | — |
| Grave Knight | Party | 2.6 | 300 | 25 | 6.11 | — |
| Ash Revenant | Party | 2.65 | 300 | 18.5 | 5.92 | — |
| Ossuary Wyrm | Party | 2.8 | 442 | 22 | 5.95 | — |
| Magma Fiend | Party | 3 | 500 | 28 | 6.38 | — |
| Frost Troll | Party | 3 | 478 | 31 | 7.05 | Frost Giant (4) |
| Bog Hulk | Party | 3.1 | 549 | 35 | 7.29 | Mire Titan (4) |
| Goblin War Leader | Multi-party | 5.1 | 913 | 31 | 9.5 | — |
| Mire Titan | Multi-party | 6 | 1123 | 51 | 13.4 | — |
| Frost Giant | Multi-party | 6.2 | 1125 | 49 | 13.84 | — |
| Cairnback | Multi-party | 6.65 | 1956 | 52 | 15.63 | — |

- **Region Power** differs too: Gloomweald's monsters have no bonus and Emberscar's 15%, instead of 25% and 30%.
- **Hulks, trolls and what they evolve into** pay more experience and gold than in the browser game, because they take more heroes. So do the Grave Knight, Ash Revenant and Rime Specter.
- **Levels follow the clock.** New monsters are level 1 or 2 in the first 10 minutes, 3 or 4 until minute 20 and 5 to 7 after that. One in four is 2 or 3 levels ahead, and after minute 20 some are 2 levels behind. The monsters a game starts with are level 1. This replaces **Veteran spawns** above. Big goblin villages still hatch higher levels.
- **Evolved goblins mean high levels.** Cutters, Slingers and Hexers evolve at level 5 and Brutes at 7. Even the largest village raises no Brute, Sharpeye or Elder Hexer below level 5, but the goblin it evolves from. In test games they were about 3% of a warband in the first 10 minutes, 15% from minute 10 to 20, 40% from 20 to 25 and 60 to 70% after that. The rest are plain goblins.
- **Imps and Magma Fiends** changed in 0.9.19: imps have about 20% more health and damage, and a Magma Fiend takes a party of three instead of one hero. Imps become one at level 7 instead of 5, and a rift holds only one at a time.
- **Growing stops at 30 minutes.** Until then monsters gain health and damage with time as in the browser game: ×(1 + minutes ÷ 20). After that the level, strength and number of new monsters and the size of attacks stay the same. Monsters can still gain levels by fighting.

### Monster skills in fights

The waits below are the browser game's. Since Unity 0.9.0 most skills there wait half as long but cost [mana](#mana).

Since Unity 0.8.3 and browser 0.96.5, the 47 harshest monster skills are weaker, in both versions. The measure is how much a skill lowers a hero party's chance to win when every monster in the pack knows it, over 500 arranged party fights for each skill. These cost a party about 20 to 40 points before, and cost 12 to 18 now. A change of 4 points or less can be chance.

Damage, healing and bonuses went down. Eruption, Necrotic Wave, Pestilence and Firebomb also reach less far, and Eruption, Shatter, Swallow, Soul Reap, Soul Rend and Rib Snap come less often. A monster gets one skill at each of levels 1, 3, 5 and 7, so not every monster has these.

<details>
<summary>All 47 skills, before and after</summary>

| Monsters | Skill | Before | Now | Cost to a party, in points |
| --- | --- | --- | --- | --- |
| Imps, level 7 | **Eruption** | Strikes everything around it for 180% damage (every 18s) | Strikes everything around it for 80% damage (every 24s) | 40 → 14 |
| Undead, level 7 | **Necrotic Wave** | Blasts the target area for 160% damage (every 14s) | Blasts the target area for 75% damage (every 14s) | 36 → 15 |
| Rats, level 7 | **Pestilence** | Strikes everything around it for 120% damage (every 14s) | Strikes everything around it for 70% damage (every 14s) | 35 → 13 |
| Undead, level 7 | **Soul Reap** | Hits for 350% damage (every 12s) | Hits for 140% damage (every 14s) | 33 → 15 |
| Imps, level 5 | **Firebomb** | Blasts the target area for 120% damage (every 12s) | Blasts the target area for 60% damage (every 12s) | 31 → 15 |
| Rats, level 7 | **Gnawing Horde** | Fires 4 shots at different foes for 100% each (every 10s) | Fires 4 shots at different foes for 60% each (every 10s) | 30 → 14 |
| Hounds, level 7 | **Throat Bite** | Hits for 280% damage; +100% damage to foes below 30% health (every 12s) | Hits for 125% damage; +50% damage to foes below 30% health (every 12s) | 29 → 16 |
| Fetch, level 7 | **Shatter Mirror** | Blasts the target area for 180% damage (every 18s) | Blasts the target area for 100% damage (every 18s) | 29 → 14 |
| Frost, level 5 | **Shatter** | Hits for 280% damage (every 12s) | Hits for 120% damage (every 14s) | 29 → 16 |
| Bog Hulks, level 7 | **Swallow** | Hits for 400% damage (every 16s) | Hits for 180% damage (every 20s) | 29 → 16 |
| Spiders, level 7 | **Neurotoxin** | Hits for 320% damage (every 14s) | Hits for 150% damage (every 14s) | 29 → 15 |
| Frost, level 7 | **Blizzard** | Blasts the target area for 180% damage; slows by 40% for 4s (every 20s) | Blasts the target area for 110% damage; slows by 40% for 4s (every 20s) | 28 → 17 |
| Wraiths, level 7 | **Pyre** | Blasts the target area for 200% damage (every 18s) | Blasts the target area for 120% damage (every 18s) | 28 → 17 |
| Wraiths, level 7 | **Soul Rend** | Hits for 350% damage (every 14s) | Hits for 160% damage (every 16s) | 28 → 13 |
| Spiders, level 7 | **Cocoon** | Blasts the target area for 110% damage; slows by 60% for 4s (every 20s) | Blasts the target area for 70% damage; slows by 50% for 4s (every 20s) | 28 → 17 |
| Ossuary, level 7 | **Charnel Maw** | Hits for 340% damage (every 14s) | Hits for 160% damage (every 14s) | 28 → 13 |
| Cairnback, level 1 | **Ancient Moss** | +0.5% health regen per second | +0.3% health regen per second | 28 → 18 |
| Undead, level 5 | **Bone Spear** | Fires 2 shots at different foes for 140% each (every 9s) | Fires 2 shots at different foes for 90% each (every 9s) | 27 → 15 |
| Fetch, level 3 | **Mock Strike** | Hits for 200% damage (every 9s) | Hits for 110% damage (every 9s) | 27 → 14 |
| Rider, level 7 | **Undying Vow** | +30% health, +10% armor | +15% health, +5% armor | 27 → 16 |
| Ossuary, level 3 | **Rib Snap** | Hits for 180% damage (every 9s) | Hits for 110% damage (every 11s) | 26 → 15 |
| Spiders, level 3 | **Pounce** | Hits for 200% damage (every 10s) | Hits for 110% damage (every 10s) | 26 → 16 |
| Goblins, level 7 | **Gang Up** | Blasts the target area for 150% damage (every 10s) | Blasts the target area for 100% damage (every 10s) | 26 → 15 |
| Imps, level 3 | **Fire Spit** | Fires 2 shots at different foes for 90% each (every 8s) | Fires 2 shots at different foes for 50% each (every 8s) | 25 → 14 |
| Ossuary, level 7 | **Ossuary Bulk** | +30% health, +10% armor | +17% health, +5% armor | 25 → 16 |
| Bog Hulks, level 7 | **Primordial** | +30% health, +1% health regen per second | +15% health, +0.6% health regen per second | 24 → 14 |
| Hounds, level 3 | **Hamstring** | Hits for 140% damage; slows by 35% for 4s (every 9s) | Hits for 80% damage; slows by 25% for 4s (every 9s) | 24 → 16 |
| Fetch, level 7 | **Perfect Copy** | +30% damage, +20% health | +18% damage, +12% health | 24 → 16 |
| Frost, level 7 | **Permafrost** | +30% health, +10% armor | +20% health, +5% armor | 24 → 17 |
| Spiders, level 7 | **Queen's Brood** | +30% health, +15% attack speed | +20% health, +10% attack speed | 24 → 15 |
| Frost, level 5 | **Winter's Fury** | +25% damage | +14% damage | 24 → 16 |
| Wraiths, level 3 | **Ember Volley** | Fires 3 shots at different foes for 80% each (every 9s) | Fires 3 shots at different foes for 50% each (every 9s) | 24 → 15 |
| Cairnback, level 7 | **Old as Stone** | +30% health | +15% health | 23 → 12 |
| Imps, level 7 | **Hellfire Pact** | Allies nearby get +40% damage and 20% less damage taken for 8s (every 22s) | Allies nearby get +30% damage and 15% less damage taken for 8s (every 22s) | 23 → 15 |
| Ossuary, level 3 | **Grave Gorge** | Below 40% health, heals 30% of max health (every 25s) | Below 40% health, heals 18% of max health (every 25s) | 23 → 16 |
| Rider, level 7 | **Oathbreaker** | Hits for 340% damage; +100% damage to foes below 30% health (every 14s) | Hits for 200% damage; +50% damage to foes below 30% health (every 14s) | 23 → 17 |
| Fetch, level 7 | **Usurp** | Hits for 300% damage (every 14s) | Hits for 200% damage (every 14s) | 23 → 14 |
| Frost, level 3 | **Ice Shards** | Fires 3 shots at different foes for 70% each (every 9s) | Fires 3 shots at different foes for 50% each (every 9s) | 22 → 16 |
| Rats, level 1 | **Scurry** | +20% speed | +12% speed | 22 → 15 |
| Bog Hulks, level 3 | **Belly Flop** | Strikes everything around it for 90% damage (every 10s) | Strikes everything around it for 65% damage (every 10s) | 22 → 16 |
| Bog Hulks, level 3 | **Swamp Grasp** | Strikes everything around it for 80% damage; slows by 40% for 4s (every 14s) | Strikes everything around it for 50% damage; slows by 40% for 4s (every 14s) | 22 → 13 |
| Bog Hulks, level 1 | **Bog Regrowth** | +1% health regen per second | +0.7% health regen per second | 21 → 13 |
| Hounds, level 7 | **Grey Pack** | +25% health, +10% damage | +17% health, +7% damage | 20 → 16 |
| Rats, level 3 | **Plague Cloud** | Strikes everything around it for 60% damage (every 9s) | Strikes everything around it for 35% damage (every 9s) | 20 → 14 |
| Rats, level 7 | **King's Decree** | Allies nearby get +40% damage and 20% less damage taken for 8s (every 22s) | Allies nearby get +30% damage and 15% less damage taken for 8s (every 22s) | 19 → 13 |
| Rider, level 3 | **Lance Charge** | Hits for 200% damage; knocks foes back (every 9s) | Hits for 160% damage; knocks foes back (every 9s) | 19 → 17 |
| Bog Hulks, level 7 | **Earthquake** | Strikes everything around it for 120% damage; slows by 30% for 4s (every 20s) | Strikes everything around it for 100% damage; slows by 30% for 4s (every 20s) | 18 → 15 |

</details>

## Lairs

Lairs release monsters on a semi-random timer that speeds up as the game goes on, up to a cap of monsters at home. Each lair keeps at least 2 monsters close as **guards**. The rest become **roamers** that range up to 950 px into the wilds, away from your town. Destroying a lair pays **spoils**: the hero who lands the killing blow keeps about half, and heroes within 220 px share the rest.

| Lair | Health | Armor / MR | Spawns | Home cap | Base interval | Plan |
|---|---|---|---|---|---|---|
| Gnarling village | 450 to 1,900 | 20% / 0% | Gnarlings | 6 to 18 | 18 s | Grows, sends warbands, raises a Warchief |
| Bog Hulk Mire | 900 | 30% / 10% | Bog Hulks | 3 | 38 s | A hungry hulk smashes a house now and then |
| Ash Cairn | 800 | 50% / 20% | Ash Wraiths | 3 | 30 s | Ash storms: every wraith hunts heroes |
| Troll Den | 900 | 35% / 10% | Frost Trolls | 3 | 38 s | A hungry troll smashes a house now and then |
| Rime Spire | 800 | 50% / 25% | Rime Wisps | 3 | 30 s | Blizzards: every wisp hunts heroes |
| Ember Rift | 520 | 30% / 10% | Cinder and Flamecaller Imps | 8 | 15 s | Erupts in one wave at your town |
| Spider Nest | 560 | 20% / 10% | Broodlings, Web Spinners | 9 | 14 s | Ambushes nearby heroes and sends hunting parties |

## The monster director

One system, the **monster director**, runs the monsters' side of the game (since 0.91.0). Before, every lair kept its own attack timer and nothing knew how strong the monsters were as a whole.

**It measures strength.** A monster's strength is its **threat number** (which grows with its level and with game time) times the share of its health it has left. Twice a second the director adds up:

| Figure | What it counts |
|---|---|
| Total strength | Every living monster on the map, also split by family |
| Attacking the town | The next two together |
| &nbsp;&nbsp;At the buildings | Monsters attacking within 240 px of one of your buildings: raiders, town vermin and any monster fighting there. Monsters that are only standing near a building or fighting each other don't count |
| &nbsp;&nbsp;On the way | Raiders, and hungry hulks and trolls, still marching toward the town |
| Hunting heroes | Monsters sent after your heroes away from town by a blizzard, an ash storm or a spider nest |

**It decides when attacks start.** Every attack and lair event goes through it. This is the browser game; the Unity version has [one clock for town attacks](#town-attacks-unity-0918-not-in-the-browser-game):

| Attack | Sent by | First one | After that (÷ difficulty) |
|---|---|---|---|
| Goblin warband | Gnarling village | A Warchief may rise after 200 to 260 s; no march before 5 minutes | When the village is full and strong enough |
| War Leader army | Goblin War Leader | After his first tour | After each tour, if strong enough |
| Bog hulk raid | Bog Hulk Mire | 240 to 300 s | 130 to 170 s |
| Troll raid | Troll Den | 240 to 300 s | 130 to 170 s |
| Blizzard | Rime Spire | 260 to 320 s | 120 to 160 s |
| Ash storm | Ash Cairn | 260 to 320 s | 120 to 160 s |
| Imp eruption | Ember Rift | 220 to 280 s | 150 to 190 s, with at least 3 imps at home |
| Spider hunting party | Spider Nest | 200 to 260 s | 150 to 190 s |
| Rat swarm | Sewer Grate | 40 to 60 s | 40 to 60 s (not sped up by difficulty), when the grate is full |
| Undead rising | Heroes' Graveyard | 40 to 60 s | 220 to 280 s |

Difficulty is 1 + minutes ÷ 7. Far lairs still stay quiet for the first 10 minutes.

**It sets how fast monsters spawn**: lairs, town spawners, Goblin Huts, goblin scout bands, a nest's broodlings, wandering bands and true wanderers. The monsters already on the map at the start, the two goblins a growing village gains and the undead that a rising brings are not affected. Caps on how many monsters a lair keeps at home are unchanged, so a full lair doesn't grow past its cap however fast it spawns.

**For now it plays exactly like before.** The director has controls to press the player more or less, but they all start at neutral and nothing in the game moves them yet. They are there for a later pacing system:

- **Attack speed** and **spawn speed**, for everything or for one kind of attack or one monster family (×1 is normal, ×2 twice as fast, ×0 none).
- A **limit on attacking strength**: no new attack starts while that much is already attacking the town.
- A **minimum gap** between attacks, and a **truce** until a set time. An attack that is due waits and starts once it is allowed.
- **Send an attack now**, whatever the timers say.

In 9-minute headless test games on three regions with no player, ×0.5 pressure gave 0 to 2 attacks and events, ×1 gave 9 to 16 and ×2 gave 31 to 52.

**See it at work.** Press **M** to show or hide the read-out in the top left corner, next to the [hero director](#the-hero-director)'s figures: the strength figures, the current speeds, and for each kind of attack how many have been sent and how long until the next one can go. It counts monsters you can't see, so it is meant for testing and tuning.

![The monster director's read-out during a game](models/screenshot-director.png)

### Lair roles and wandering bands (Unity 0.9.18, not in the browser game)

Every lair has a role, which says what it is for on the map. The roles are starting points: a lair can do some things its own way, and a map doesn't need all of them. Gloomweald has only Harassers, so it is about exploring in parties.

| Role | What it does | Lairs |
| --- | --- | --- |
| Major Foe | Sends the big town attacks, and few wandering bands | Gnarling Town, Ember Rift |
| Harasser | Sends small attacks on the town at uneven times, and bands that often take a party of heroes | Bog Hulk Mire, Troll Den, Spider Nest (which also sends Gloomweald's town attacks) |
| Roamer | Fills the wilds with many bands | Ash Cairn, Rime Spire |
| Nuisance | Small trouble in town | Sewer Grate, graveyards |

- Wandering bands come from the lairs. A Major Foe sends one about every 8 minutes, a Harasser every 2½ (half as often in the first 10 minutes) and a Roamer every 75 seconds. No lair has more than 3 bands out at once, and destroying a lair ends its bands.
- Small bands are for one hero and stay at level 3 or below. Large ones take 2 to 4 heroes, roam closer to their lair, and are 2 levels higher from minute 15.
- With fewer than 4 lairs left, Harassers and Roamers send bands twice as often.
- The game still starts with 12 small bands. Lone wanderers such as the Cairnback belong to no lair.
- Kills teach 60% more experience, for the hero who makes the kill and for everyone who shares it.
- Gloomweald's monsters are no longer 25% stronger than elsewhere.

### Town attacks (Unity 0.9.18, not in the browser game)

In the Unity version the big attacks on the town share **one clock**, instead of one for each lair.

- **When.** An attack comes every 4 to 6 minutes, at random. Drums and a message warn you **a minute ahead**.
- **How large.** An attack is measured in the heroes it takes to beat it, by the [category](#monster-categories-unity-0918-not-in-the-browser-game) of its monsters. It follows the clock, even if you have fewer heroes:

| Minute | 5 | 10 | 15 | 20 | 25 and later |
|---|---|---|---|---|---|
| Heroes | 2 | 4 | 8 | 10 | 12 |

- **Gloomweald** is about exploring in parties, so its attacks come every 8 to 12 minutes and take 4 heroes at minute 10, 6 at 20 and 7 at 30.
- **Who sends it.** The nearest goblin village, Ember Rift or Spider Nest that can attack yet. Monsters at home go first, and new ones join until the attack is large enough. From 3 heroes up it has a leader: a Warchief, a Magma Fiend or a Broodmother. If a War Leader has gathered an army, he leads the next attack himself.
- **Once all goblin villages, rifts and nests are destroyed,** no more big attacks come.
- **They don't overlap.** An attack that is due waits, for 2 minutes at most, until three quarters of the last one are beaten.
- **After a disaster** you get more time: if you lose half your heroes, and at least 4, within 3 minutes of an attack, the next one comes 45 to 90 seconds later.
- **Warbands no longer wait** until they are strong enough for your defenders.

**Emberscar's demons sack the town** (since 0.9.19). Other attackers fight whatever is nearest, but these have a plan:

- **They burn what matters.** Guilds come first, then shops, temples, the Guild Hall and the tavern, then towers. They spread out over the ones nearby, and what they set alight burns for 12 seconds after their last hit instead of 6. They leave houses and decorations alone.
- **The Keep comes last,** when no key building is left. They go for it earlier only if they are stronger than your defenders and could bring it down in 40 seconds.
- **They hunt tax collectors** within 260 px, and take the gold they carry out of the game.
- **They hold up your heroes.** Every Magma Fiend and a third of the imps look for heroes to fight. The others fight heroes who come within 60 px, and sometimes turn on one who hits them.
- **One Magma Fiend leads the attack,** or two once it takes 10 heroes to beat. The rest are imps.

**Between the attacks** other lairs still trouble you, each at its own uneven times, which don't speed up as the game goes on:

| Lair | What it does | First one | After that | In Gloomweald |
|---|---|---|---|---|
| Bog Hulk Mire, Troll Den | One hungry beast goes for your houses | 9 to 15 minutes | 4 to 11 minutes | 8 to 20 minutes |
| Ash Cairn, Rime Spire | A storm sends its monsters after your heroes | 3 to 5 minutes | 4 to 11 minutes | |
| Spider Nest | A hunting party goes after your heroes, or from minute 10 half the time for your town | 3 to 5 minutes | | 8 to 20 minutes |

Rat swarms come as often as before, and the undead every 220 to 280 seconds all game long. The far lairs still stay quiet for the first 10 minutes. In games with several players every town gets its own attack, all at the same time. The read-out behind the **M** key starts with the next town attack.

## Goblin villages and the War Leader

![A goblin warband on the march: scouts already in town, the Warchief in the middle and the rest straggling behind](models/screenshot-warband.png)

**Villages grow.** Each goblin lair is a village built around the **Warchief's seat**, the building you must destroy. It grows through five sizes on its own. The first growth comes at about 4½ minutes; from size 2 on, each growth takes twice as long, so a village reaches size 3 at about 10 minutes, 4 at about 14 and 5 at about 18 (it speeds up a little as the game goes on). Each size adds health, a bigger garrison, faster spawns, tougher goblin types and new outbuildings.

| Size | Settlement | Seat health | Home cap | Spawn speed | New goblin types | New outbuildings |
|---|---|---|---|---|---|---|
| 1 | Gnarling Camp | 450 | 6 | ×1 | Cutters, Slingers, Hexers | Goblin Hut, plus 2 Goblin Watchtowers every village starts with |
| 2 | Gnarling Village | 700 | 9 | ×1.3 | Brutes | Goblin Hut, War Totem |
| 3 | Gnarling Town | 1,000 | 12 | ×1.6 | Sharpeyes | Goblin Hut, Goblin Watchtower |
| 4 | Gnarling Stronghold | 1,400 | 15 | ×2 | Elder Hexers | Goblin Hut, Goblin Watchtower |
| 5 | Gnarling Warcity | 1,900 | 18 | ×2.5 | Mostly Brutes, Sharpeyes and Elders | 2 Goblin Huts, War Totem |

**Outbuildings** can be attacked and targeted with bounties but don't count toward winning. Every village starts with **two Goblin Watchtowers** on top of its size's buildings and rebuilds them like the rest. The village rebuilds a lost one every 140 to 170 seconds (the first after 150 s), and they all collapse when the seat falls.

| Outbuilding | Health | What it does |
|---|---|---|
| Goblin Hut | 220 | Raises the garrison by 2 and sends out a goblin every 40 to 60 s |
| Goblin Watchtower | 300 | Shoots heroes within 175 px every 1.7 s for 8 + 3 × village size damage |
| War Totem | 180 | Goblins within 130 px heal 2% per second and deal +15% damage |

- **Veteran hatchlings.** Each standing outbuilding (except the two starting watchtowers) adds 0.4 to the level that new goblins hatch at, up to level 5. A village uses whichever is higher, this or the time-based level that every lair uses. A full Warcity hatches level 4 and 5 goblins, and its Cutters, Slingers and Hexers soon evolve into Brutes, Sharpeyes and Elder Hexers. Burning outbuildings brings the levels back down.
- **Goblins stay home.** Guards mill around the village, and roamers pick spots within 260 px of it (they used to wander up to 950 px away). Village goblins only fight other monsters that come within about 380 px of the village, so the village stays defended while its scouts are out. The Warchief only gathers his goblins for a **raid**, or to **defend the village** when a hero or guard comes within 320 px of the seat.
- **Warbands** (in Unity they march when a [town attack](#town-attacks-unity-0918-not-in-the-browser-game) is due). Once a Warchief rises and the village is full enough, it marches on your town, but only if the band is at least 70% as strong as your defenders. The band marches as a rag-tag mob with scouts ahead and stragglers behind. It is **routed** home if half the band falls or your defenders near it are twice its strength. A routed band pulls back in a fighting withdrawal: goblins already in a fight keep at it for 1 to 3 s more before they turn and run.
- **When the Warchief dies,** his band no longer turns and runs. Every goblin in it, and any other goblin within 300 px, deals **30% less damage for 15 s**. The band fights on, and its goblins slip away **one by one over 20 s**, in random order, so your heroes have time to cut them down. The same goes for an army whose War Leader falls. In 40 test raids on a small town, heroes killed 92% of the goblins left when the Warchief died, up from 65% before.
- **A lull after a raid.** While a village's warband is out, and for 150 s after it is routed, the village breeds slowly: its own spawning, its Goblin Huts and its scout bands all run at 35% of their usual speed. Later in the game it slows further, to 0.8 ÷ the difficulty if that is lower (about 25% at 15 minutes and 15% at 30 minutes), so a village refills no faster during the lull than it did at the start of the game. When the warband marches out, the log says the village is thinly held. A War Leader's march brings the lull to every village, since his army takes goblins from all of them. This is the window to strike back: in headless 30-minute games, a village had about 4 goblins at home 150 s after its warband was routed, against about 10 before.
- **The Goblin War Leader.** A Warchief that reaches **level 8**, the monster level cap, can evolve into the **Goblin War Leader** once it is out of combat. Only levels it fought its way to count: a Warchief levels up by killing heroes, monsters and buildings, and the levels goblins hatch with from a big village (or from game time) don't bring it any closer. It needs 840 experience from kills, as if it had hatched at level 1, and its info panel shows how far it has got ("3 of 8 so far"). This takes a very seasoned Warchief. There is only ever **one on the map**. He has 560 health, 24 damage, 40% armor and a gold glow. He walks to every goblin village in turn, takes all but 2 goblins from each into one army, and marches the whole army on your town when it is strong enough (or after 3 tours). A routed army goes home, and he rests 70 to 100 s before gathering again. Only Hollowmere Vale and Frostfang Reach have goblin villages.

![A new Gnarling Camp with its hut and two starting watchtowers](models/screenshot-goblin-camp-towers.png)

![The Goblin War Leader (selected, gold glow) setting out from his village](models/screenshot-war-leader.png)

### Goblins against the other monsters

Goblins (every gnarling kind) and all other monsters are enemies.

- **The closest enemy comes first.** A monster that sees a hero, a guard, a tax collector or one of your buildings goes for it, unless an enemy monster is closer, in which case it goes for that monster (it used to be about 1 time in 5). It never leaves a building it is attacking for a monster. With nothing of yours in sight, it attacks enemy monsters it notices nearby. A monster that is hit fights back, whoever hit it.
- **Left out.** Town vermin from sewer grates, goblin raiders and War Leader armies on the march, and indestructible spawners don't join in.
- **Monsters level up from it.** A monster gains experience for every monster it kills (more for tougher, higher-level kills), on top of what it gains from damage dealt. Monsters stop gaining levels at level 8.

### Goblin scouts

Every goblin village sends out a **scout band** about every 2½ to 4 minutes, from about 4 minutes into the game. Only one band per village is out at a time.

- **The band.** 5 or 6 Cutters, Slingers and Hexers at 78% of normal health and damage.
- **The hunt.** Scouts patrol toward wandering monsters up to 1,500 px from their village and attack any enemy monster within 260 px. If they meet a hero they usually fight it instead.
- **They avoid big beasts.** Scouts run home from trolls, bog hulks and the Cairnback (anything within 170 px) and never pick them as prey.
- **Going home.** After 2½ to 3½ minutes, or when only one is left, the band goes home and rejoins the village garrison.
- **Built to lose.** In 20-minute test games, nearly every band that finished its patrol was wiped out, though about half took a monster or two down first. Their real job is to feed the wanderers: wanderers that beat them gain levels, so the wilds grow tougher over time (average wanderer level about 1.6 to 1.9 after 20 minutes, against about 1.4 before).

Only Hollowmere Vale and Frostfang Reach have goblin villages, so scouts only appear there.

## Wandering monsters

In the Unity version, bands [come from the lairs](#lair-roles-and-wandering-bands-unity-0918-not-in-the-browser-game) after the start of a game. The rest of this section is about the browser game, though true wanderers are the same in both.

**Wandering bands** belong to no lair. They roam the wilds well away from your town, never attack buildings and give exploring heroes something to find.

- **A busy start.** 12 bands appear at the start of a game. After that, a new band appears every 22 to 38 seconds while fewer than 14 wanderers are alive (more with Keep tiers and game time).
- **From any region.** Any lair kind can wander into any region, so you will meet imps in the snow and trolls in the forest. Kinds with lairs on your map are much more common, at about 60 to 70% of bands. The undead and sewer vermin wander more rarely.
- **Weaker at first.** For the first 15 minutes, only the two weakest kinds of each lair wander.
- **Big beasts are avoided.** Wandering bands steer clear of trolls, bog hulks and the Cairnback. A band that comes within 200 px of one walks away, and bands don't pick new spots within 320 px of one. Bands of trolls or hulks don't avoid each other.
- **Goblin villages are avoided.** Every wandering band that isn't goblins, hulks and trolls included, keeps away from goblin villages. A band within 420 px of a Warchief's seat or outbuilding walks away and drops any fight with goblins there (and doesn't turn on goblins that hit it while it goes), and bands don't pick new spots within 600 px. In tests, wanderers spent about 0.4% of their time within 300 px of a village, against about 1.2% before.

![Wanderers from every region crossing Frostfang Reach](models/screenshot-wanderers.png)

### True wanderers

Five kinds of monster belong to no lair and can appear in every region from the start. 12 bands of them appear at the start of a game, then a new one every 30 to 50 seconds while there is room. Each region favours a couple of them.

| Monster | Band | What it does |
|---|---|---|
| **Fetchling** | 1 | Copies the first hero it meets: its range, damage type, armor and one of its skills. Its health and damage grow 8% and 4% for each level of that hero, like everything else. Once copied it only starts a fight with a hero no more than 1.25× its own strength, and keeps away from the hero it copied (within 220 px). Favoured in Frostfang Reach and Gloomweald. |
| **Ossuary Crawler** | 1–2 | Eats corpses to heal and level up, and follows battles from about 160 px away to find them. Falls back when its nerve breaks. At level 5 it becomes an **Ossuary Wyrm** that spits bone. Favoured in Emberscar and Gloomweald. |
| **Oathless Rider** | 1 (two at most) | Challenges the highest-level hero it can see and rides it down, shoving off anyone who interferes. It grows angrier when its prey escapes. It is the only monster with **threat memory**: it keeps a tally of the damage each attacker dealt it (halving every 8 s), and turns on whoever leads that tally if they have outdone its prey by 1.5× and dealt over 12% of its health. Below 40% health it **rides off to recover** (4% health a second, at most once every 45 s), then returns for the same hero, angrier. Favoured in Hollowmere Vale and Emberscar. |
| **Dirgehounds** | 3–4 | Track heroes by their scent trail, even out of sight, and run straight at their target. The tracked hero comes first: once it is within 260 px the whole pack goes for it, even past a nearer hero. Their howl calls every wanderer within 500 px. Favoured in Hollowmere Vale and Frostfang Reach. |
| **Cairnback** | 1 (one at a time) | A huge stone-shelled beast that walks long circles around the map and only fights back. Its ground slams hurt and slow everything nearby, and killing it pays **spoils like a lair**. |

## Places in the wilds

Each map scatters **12 to 16 places to explore**, at least 750 px from the Keep and away from lairs, plus **3 or 4 hamlets** 900 to 1,700 px out. Heroes with nothing better to do head for places they have already seen, choosing by value and distance (reach 500 px plus 100 px per level). Only one hero goes for each place at a time, except hamlets. Click a place to see what it is and whether it has been used.

| Place | What it gives |
|---|---|
| **Old Ruin** | A one-time cache of **60 to 150 gold** for the hero who searches it. |
| **Wayside Shrine** | **Fully heals** a hero and makes it a little more loyal (+0.05). Only wounded heroes (below 75% health) go. Recharges after **2 minutes**. |
| **Sunken Library** | A one-time lesson worth **40 to 60%** of the reader's next level in experience. |
| **Barrow Hoard** | A one-time chest of **150 to 300 gold**. Its 2 or 3 **guardians** rise when a hero comes within 170 px, and they can be a later region's tougher monsters. The chest can't be opened while a guardian lives. |

Gold from ruins and hoards grows with game time (×2 at 30 minutes), goes into the hero's purse and pays the usual guild tax. Searched places stay on the map, greyed out.

### Hamlets

Hamlets are free villages in the wilds. They pay **no tax**.

- **Held by monsters.** Every hamlet starts held by a band of wild monsters that stays close to it. Its roofs burn while it is held.
- **Freeing it.** When no monster stands within 260 px and at least one hero is close, the hamlet is freed. Every hero within 420 px splits a **fixed reward of 200 gold** from the villagers, minus the usual guild tax. Heroes go to free a hamlet when they think they can beat the monsters there, and several can join in.
- **Overrun again.** A freed hamlet flies your banner. After 2½ minutes, a passing band that lingers there can take it back. After 5 to 8 minutes with no hero nearby, a new band moves in. Either way it can be freed again for another reward.
- **Minimap.** Held hamlets show as red dots and freed ones as pale gold. Other places show as teal dots, grey once used.

![An Old Ruin, a Wayside Shrine, a Sunken Library and a Barrow Hoard](models/screenshot-wild-places.png)

![A hamlet held by wraiths, its roofs burning (left), and a freed hamlet flying your banner (right)](models/screenshot-hamlets.png)

## Day and night

Each **day lasts 3 minutes** and the Day counter in the top bar counts them. A day is about 1¾ minutes of daylight, then dusk, about 45 seconds of night and dawn. The top bar shows a sun, a half moon at dusk and dawn, or a moon at night. The log warns you at dusk.

- **Darkness.** At night the map darkens. Pools of light stay around your buildings (most around the Keep), heroes, guards and ready shrines, and lit buildings glow warm.
- **Heroes see less.** A hero's vision is up to 35% shorter at night, so the fog clears more slowly and fewer monsters show.
- **More wanderers.** Wandering bands appear up to twice as fast at night.
- **Night creatures.** Some monster families change at night. Changes build up through dusk and fade at dawn.

| Family | At night |
|---|---|
| **Skeletons and other undead** | Hit 25% harder, move 15% faster, their lairs spawn 50% faster |
| **Wraiths** | Hit 30% harder, notice heroes from 40% further, their lairs spawn 50% faster |
| **Spiders** | Move 20% faster, notice heroes from 50% further, their nests spawn 30% faster |
| **Dirgehounds** | Move 15% faster, notice heroes from 50% further |
| **Sewer vermin** | Move 20% faster, their grates spawn 50% faster |
| **Frost creatures (wisps)** | Notice heroes from 30% further |
| **Gnarlings and goblins** | Drowsy: hit 15% softer, move 15% slower, notice heroes from 30% less far, their warrens spawn 40% slower |

Frost Trolls and Frost Giants belong to the frost family but are not night creatures. Trolls, hulks, imps and the true wanderers (Fetchlings, Ossuary Crawlers, Oathless Riders, Cairnbacks) behave the same day and night.

![The same town by day (left) and by night (right)](models/screenshot-day-night.png)

## Town spawners and the Heroes' Graveyard

These spawners appear inside your town in every region. They can't be destroyed, so the only answer is to kill what comes out.

| Spawner | When it appears | Spawns |
|---|---|---|
| **Sewer Grate** (indestructible) | The first opens when you hire your first hero, then one more for every 6 new houses | Rats, roaches and ooze, which pile up and burst out toward your houses |
| **Heroes' Graveyard** (indestructible) | After 5 heroes have died | Undead waves every 3.5 to 4.5 minutes, growing with the number of graves |

The Heroes' Graveyard lists every fallen hero with their class, level, the day they died and what killed them. Each graveyard holds 20 heroes, and a new one appears when it is full.

## Interface

- **Side panel.** Select anything to see its details.
  - **Heroes** have an **Overview** tab (health, experience, gold, kills, current task, thoughts, skills, friends and rivals) and an **Inventory & stats** tab (gear, ability scores and combat numbers).
  - **Guild buildings** have a **Recruit & upgrade** tab and a **Heroes** tab. The **Recruit** button sits at the top, right under the health bar, so you never have to scroll for it. The Heroes tab lists every hero from that guild with a live health bar and what they are doing. Click a name to fly to that hero and select them.
- **Follow** keeps the camera on the selected hero. **Pin camera** opens a small live view of a hero in the corner (up to 3).
- **Minimap.** Shows the whole map. Click it to jump. Monsters only show where a hero or building can see them now.
- **Bottom bar.** Two rows. The top row shows one page of buildings at a time, grouped by the Keep tier they need: tier 1 (Sellsword Hall, Pathfinder Lodge, Thieves' Guild, Blacksmith, Marketplace, Watchtower), tier 2 (Hexwright Spire, your faith's first two temples, Magic Store, Guild Hall) and tier 3 (your faith's third temple, the Shrine of Renewal and the Statue of the Crown). Use the arrows to page through them. The bottom row has the bounty tool and the **Powers** row with every god power your temples have unlocked.
- **Top bar.** Shows your treasury, hero count, lairs left, the day (one per 3-minute day and night cycle) with a sun or moon for the time of day, and a **Time** clock with how long the game has run (minutes and seconds, then hours). The clock stops while the game is paused and speeds up at 2x and 3x.
- **Director read-out.** Press **M** to see a graph of the strength defending the town against the monsters attacking it, how strong your heroes are and how much of that is defending the town (see [The hero director](#the-hero-director)), and how strong the monsters are and when attacks are due (see [The monster director](#the-monster-director)). It needs a keyboard, so it isn't available on phones.
- **Log and toasts.** Report raids, evolutions, lair events and deaths.
- **Phones and small screens.** On screens narrower than 861 px, and on touch screens shorter than 561 px (a phone held sideways), the game switches to a full-screen layout. The page doesn't scroll; the map fills the screen between a compact top bar and the bottom bar.
  - The title is hidden and the counters sit on one line (on upright phones, above the speed and sound buttons). The volume slider is hidden; the Sound button still mutes.
  - The minimap floats in the top right corner of the map. The zoom buttons are hidden, since you pinch to zoom.
  - The side panel becomes a sheet over the bottom of the map (the right side when the phone is sideways). It opens when you select something and has two buttons: &#9662; shrinks it to its title so you can see the map, and &times; closes it and clears the selection. With nothing selected, **Realm & log** in the bottom left corner opens the realm panel with the message log.
  - Pinned hero cameras are drawn smaller (128 by 83 px).
  - The bottom bar keeps its two rows and scrolls sideways; when the phone is sideways it becomes one scrolling row to leave more room for the map.
  - Buttons are at least 40 px tall (44 px for the bottom bar and the sheet buttons when the phone is upright, close to Apple's 44 point guideline), and double-tapping or pinching the bars doesn't zoom the page. The layout keeps clear of the Dynamic Island, the screen's rounded corners and the home bar, also when the game is saved to the home screen, where it runs full screen under a see-through status bar.
  - Long-pressing the map doesn't pop up the text magnifier or a copy menu. The counters and the info text are a size larger on upright phones (14 and 15 px).
  - When a tap selects something that would be hidden under the sheet, the map slides so it sits in the clear part above the sheet (or beside it when the phone is sideways). Follow does the same, so a followed hero stays in view.
  - **Smooth on phones.** Touch screens draw at most 60 frames a second, so 120 Hz phones such as the iPhone 18 Pro don't spend battery drawing twice as often. If the game still runs below about 40 frames a second, the map is redrawn at a lower pixel density, one step at a time (2x, 1.75x, 1.5x, then 1.25x). It never steps back up during a game.
  - On iPhones, sound starts on your first tap (Safari only lets sound start on a finished tap). As with other web pages, sound is muted while the iPhone's silent switch is on.
  - On touch screens, hints say "tap" instead of "click", and the start screen explains the touch controls.
  - Desktop screens 861 px and wider look and work exactly as before.
- **Drawing speed.** The painted ground and the fog of war are each drawn once into a screen-sized layer and reused while the camera is still; they are drawn again when you pan or zoom, the window resizes, roads are laid or the fog changes. The night overlay is painted at a quarter of the screen resolution. In a headless test 8 minutes into a game, a frame with a still camera took 14 to 17 ms instead of about 26 ms on a normal screen, and about 38 ms instead of 85 ms on a 2x (Retina or phone) screen. Panning costs the same as before.
- **Caught errors.** If a bug throws an error, the game keeps going and the log shows a red "Error caught" line with the message and the last three places in the code it came through, so it can be tracked down. A circle drawn with a missing position or size is skipped quietly instead of raising an error.

![The Heroes tab of a Sellsword Hall](models/screenshot-guild-heroes.png)

![The top bar with the game clock](models/screenshot-timer.png)

![The bottom bar on its tier 1 and tier 2 pages, with the Powers row](models/screenshot-toolbar.png)

![Hollowmere on an upright phone: placing a Sellsword Hall with its outline, and the Crown Keep's info sheet](models/screenshot-phone.png)

![Hollowmere on a phone held sideways, with the info sheet on the right](models/screenshot-phone-landscape.png)

## Unity version (PC)

`unity/` holds the Unity version of the game, for PC only. The browser game stays the main one. You build a town, hire heroes, post bounties and destroy every lair on any of the four maps, alone or with up to three friends, and you can save and load solo games. Unity 0.2.0 added shops and items, 0.3.0 skills, class signatures and god powers, 0.4.0 friendships, parties, loyalty and taverns, 0.5.0 goblin villages, places and wanderers in the wilds, and day and night, 0.6.0 saved games, the Heroes' Graveyard, decorations and villagers, 0.7.0 [multiplayer](#multiplayer), 0.7.1 painted pictures for the Guild Hall, Statue, Tavern, decorations and places in the wilds, 0.7.2 painted townsfolk, trees, shots, items and god powers, with [animations](#animations) for everything on the map, and 0.7.3 a [screen that looks like the browser version's](#the-screen), with levels beside the health bars. 0.7.5 [records every game](#recorded-games) for balancing. 0.8.0 is the [hero redesign](#hero-subclasses): every subclass fights in its own way, and the Player and the Fallen Star replace the Pallid Mask and the Starseer. The browser game does not have that yet. 0.8.1 [reworks two skills](#hero-subclasses) that hurt their own party. 0.8.2 [makes every stun hit one target](#stuns-hit-one-target). 0.8.3 [weakens the harshest monster skills](#monster-skills-in-fights). 0.8.4 lets heroes [use their escape skills on the run](#escape-skills-on-the-run). 0.9.0 gives fights [a set pace, mana, carry weight and potion slots](#the-pace-of-fights). The version before it, 0.8.4, is kept in [`old versions/`](old%20versions/README.md). 0.9.1 fixes two bugs: heroes got the same mutation twice, and kept walking to a shop that had been destroyed. 0.9.3 makes heroes' [emergency skills](#emergency-skills) free of mana. 0.9.6 makes every skill heroes learn at level 15 [a passive](#hero-subclasses), and 0.9.7 raises the 12 weakest of those. 0.9.8 has heroes and monsters [save mana for their biggest spell](#saving-mana-for-the-biggest-spell). 0.9.9 [asks you to choose a faith](#the-screen) as soon as the Keep reaches tier 2. 0.9.10 brings back the browser game's [strength read-out](#the-strength-read-out) on the M key. 0.9.11 shows [how many heroes are going](#the-screen) for each bounty. 0.9.12 shows on the map [what skills and signatures do](#signs-on-the-map), such as a Hexwright's stacks of hexes. 0.9.13 has a bigger [end screen](#the-end-screen) with a ledger of every hero. 0.9.14 gives every bounty [a page of its own](#the-page-of-a-bounty), opened by a click on its banner, and 0.9.15 gives the list of heroes on it more room. 0.9.16 stops heroes from [all running to the same fight](#what-each-class-is-for), so they no longer crowd together in town late in the game. 0.9.17 makes heroes [use their potions mid-fight](#shops-and-items) instead of running, drinking and turning back.

![A town in the Unity version, with the title strip, the framed map, the side panel and the toolbar. Drawn by the game's own code, but outside Unity](models/unity-browser-look.png)

### Playing it

You don't need Unity to play. The built Windows game is in [`unity/Play`](unity/Play), and you need Windows, 64-bit.

1. On this repository's page on GitHub choose **Code > Download ZIP**, then right-click the downloaded file and choose **Extract All**. The game doesn't start from inside the ZIP.
2. Open the folder `unity`, then `Play`, and double-click **`Banners of Hollowmere.exe`**.
3. Windows may say it protected your PC, because the game isn't signed by a registered publisher. Choose **More info > Run anyway**.

Keep everything in `Play` together: the `.exe` needs the files beside it. To move the game elsewhere, move the whole folder. [Saves](#menus) are kept apart from it, so a newer download finds them again.

`unity/Play/version.txt` says which version it is. The folder is rebuilt with every new Unity version. To rebuild it, run this on a Windows PC with Unity 6.3, while the project is not open in Unity:

```
powershell -ExecutionPolicy Bypass -File tools\unity\publish-play.ps1
```

It builds the game, copies it to `unity/Play` and leaves out recorded games. If the build fails, the old game stays. `CLAUDE.md` tells Claude to do this in every pull request that changes the Unity version.

### Opening it in Unity

Only needed to change the game.

1. Install **Unity 6.3 LTS** from Unity Hub, with **Windows Build Support**. Any 6.3 version works. If Hub says the exact one is missing, pick the one you have.
2. In Unity Hub choose **Add > Add project from disk** and pick the `unity` folder of this repository. The first opening takes a few minutes.
3. Open the scene `Assets/Hollowmere/Main.unity` and press Play. To make an `.exe`, choose **Hollowmere > Build for Windows** in the menu bar. It lands in `unity/Builds/Windows`.
4. Unity keeps a `.meta` file beside every file. Commit those together with any file you add.

### Menus

- **Main menu:** Play (opens the map selection screen), [Multiplayer](#multiplayer), Load game (once there is a save), Settings and Quit.
- **Pause menu (Esc):** Resume, Save game, Load game, Settings, Restart and Quit. The game stands still while it is open. Restart goes back to the map selection screen, and Quit closes the game. In an online game it has Resume, Settings, Leave the game and Quit, and the game goes on behind it.
- **Settings:** a volume slider, a sound switch, a switch for [recording games](#recorded-games) and a button that opens the replay folder. They are remembered.
- **Map selection:** the four regions, or a random one.
- **Save game and Load game:** three slots and an autosave. Each shows when it was saved, the map, the day and clock, your heroes and the lairs left. Saving over a used slot asks for a second click. A loaded game starts paused.

The autosave is written every two minutes of game time, when you leave a match and when you close the game. It is deleted when that match is won or lost. Your own three slots stay. Saves hold the whole game, down to the dice, so a loaded game goes on exactly as it would have. They are kept in `%USERPROFILE%\AppData\LocalLow\DefaultCompany\Banners of Hollowmere\saves`, one small file each. The menu says so if a save is damaged or can't be read. The browser game has no saves.

### The screen

Since 0.7.3 the Unity version is laid out and coloured like the browser version on a computer, with the same two typefaces (Cinzel for titles, Alegreya Sans for the rest).

- **Title strip:** treasury, heroes, lairs left, day and time, with a sun or moon, then pause, the three speeds, sound, volume and the menu.
- **Map:** in a frame, with + and − buttons to zoom. What you select has a gold ring under it.
- **Side panel:** the small map, then details of what you selected, then the town's log. Halls, the Guild Hall and heroes have tabs, and long pages scroll with the mouse wheel. With nothing selected it shows your realm.
- **Toolbar:** buildings on the first row, with a picture and price. The arrows switch between Keep tiers 1, 2 and 3. Bounties and god powers are on the second row. Point at anything to read what it does.
- **Levels** stand to the left of the health bar, gold for heroes and orange for monsters. They show from level 2 on, even at full health when the bar itself is hidden, and disappear when you zoom far out.
- **Mana** is a blue bar under the green one, in a hero's panel, in hero lists and on the map. On the map it shows while some mana is spent or the hero is selected. A selected monster shows its own. Whoever has nothing to spend mana on has no blue bar.
- **Heroes on a bounty:** since 0.9.11 the label below a bounty's banner shows how many heroes are going for it, beside the reward, such as "200g 3 heroes". Since 0.9.14 a click on the banner opens [its page](#the-page-of-a-bounty), which lists them. It counts heroes who took the bounty and the friends and party members coming along, but not those who are resting, hurt and heading home, or running away.

- **Signs on the map:** since 0.9.12 you can see what is at work on heroes and monsters, see [below](#signs-on-the-map).
- **Choosing a faith:** since 0.9.9 a card opens in the middle of the screen as soon as your Keep reaches tier 2, as in the browser game. A solo game pauses until you choose or press **Not yet**, and an online game goes on. After **Not yet** you can choose from the Keep's panel. The card takes no clicks for its first half second, so a click meant for the map can't choose for you.
- **End screen:** since 0.9.13 it tells the whole story of the game, see [below](#the-end-screen).

Text and lines are drawn at your screen's own resolution, so they stay sharp on any window size. The phone layout of the browser version is left out, because this version is for PC only.

### Signs on the map

Since 0.9.12 the map shows the same signs as the browser game.

| Sign | What it means |
|---|---|
| Three small squares under a monster | A Hexwright's hexes. Each violet square is one hex, and they burst when the last one fills. In a Runeward's circle two are enough |
| Beads circling someone | Afflictions: green is rot, violet wither, pink frailty and pale blue chill |
| Red crosshair over a monster | Hunter's Mark: heroes deal it more damage |
| Red flames over a Sellsword | Momentum, one flame for each stack |
| Blue ring under a Tidecaller | Light blue at high tide (hits heal), dark blue at low tide (hits slow) |
| Pink beads going round over a monster | It is mad and attacks its own kind |
| Yellow beads going round over someone | Stunned |
| Lines | Who heals whom, what a Sun Friar burns, where lightning and ricochets jump, which corpse is raised, and whom a Deepcaller mutates or drags |

Each kind of skill also has its own picture, such as a slash, a cloud, roots, falling light or a shield, in the colour of the skill. Dark colours are brightened, and strokes get thicker when you zoom out, so that every picture can be made out. They come from the browser game. Skills that only Unity has get the picture that fits what they do. Signs grow a little when you zoom out and stay bright at night.

### Controls

| Input | What it does |
|---|---|
| Left click | Select a building, hero, monster, lair or place in the wilds, open [the page of a bounty](#the-page-of-a-bounty) by its banner, or use the chosen tool |
| Left drag, WASD or arrow keys | Move the view |
| Mouse wheel | Zoom towards the pointer. Over the side panel, scroll it |
| + and −, or the buttons on the map | Zoom |
| Buildings in the toolbar | Pick a building, then click the map. Hold Shift to place several |
| B | Bounty tool: pick 50, 100, 200 or 400 gold, then click a monster, a lair, any land to scout or, as rivals, another player's hero or building. A click on a banner adds the gold to that bounty |
| M | Show or hide the [strength read-out](#the-strength-read-out) |
| God powers in the toolbar | Pick a power, then click the map (or a hero or monster, if the power needs one). The circle shows its true reach |
| Right click | Cancel the chosen tool |
| Esc | Cancel the chosen tool, or open the pause menu |
| Space, 1, 2, 3 | Pause, and game speed (online only for the host) |
| Home | Back to the Keep |
| Click on the small map | Jump there |

Click the Crown Keep and press **Heroes** to see all your heroes. The list sorts by level (strongest first) or by class. Clicking a hero opens their details and moves the view to them. **Follow** in a hero's details keeps the view on them until you move it yourself. As in the browser game, their personality stays hidden, so you work it out from how they behave.

Click a Marketplace, Blacksmith or Magic Store to run it. Its panel lists everything it can sell, with a button to research each item, a button to upgrade the shop's tier, and the progress of both. The Blacksmith also shows what each piece weighs and how many of your heroes are strong enough for it. A hero's panel shows their attack, how often they act, what they wear and its weight, what they carry and how many slots they have, and their stats include what their gear adds.

A hero's panel also shows their class signature and every skill and mutation they have, with the seconds until each is ready. Point at one to read what it does. Monsters show their skills the same way.

It also names the heroes they feel strongest about, in words from Close friend to Bitter enemy, and their party. While a hero with a party is selected, blue circles on the map mark the rest of the party and a tag marks its leader. Click a Guild Hall to see every party, what it is doing and each member's health, and click a member to go to them. Loyalty stays hidden, like personality.

Click a temple to raise its level and see its three god powers. Every power you can cast is also in the toolbar, with its price or the seconds until it is ready.

Click a goblin village, one of its huts, watchtowers or totems, or a place in the wilds to read what it does and how it stands. A monster's panel says what it is up to, such as marching in a warband or following a hero's scent. The top bar shows the day and whether it is day, dusk, night or dawn.

Click the Heroes' Graveyard to read who lies there, how they died and on which day. Villagers and decorations explain themselves too.

Demolishing a building takes two clicks, since there is no refund.

Damage and healing numbers that pop up in the same spot within half a second are added up into one, newer text moves up instead of covering older text, a crowd shouting the same thing is shown once, text that finds no free spot is left out, and numbers are left out when you zoom far out.

There are no touch controls and no phone layout.

### The end screen

When a game is won or lost, a card with three pages opens (since Unity 0.9.13). Long lists scroll with the mouse wheel. Online, the heroes on it are your own.

- **Overview:** time, heroes hired and fallen, townsfolk lost, monsters slain, lairs destroyed, tax gathered, what heroes spent in shops, and your four greatest heroes by kills. Beside it stand the tales of the game:
  - the **scariest monster**, the kind that killed the most of your heroes, and the most slain monster
  - the **most bought item**, and the one that took the most gold if that is another one
  - the deadliest job, which is the class that lost the most heroes
  - the hero with the highest level, the best earner, the best tavern guest, the one who stole the most, and the one with the shortest career
  - what your heroes spent the most time on

  A tale is left out when there is nothing to tell, such as the scariest monster when no monster killed a hero.
- **Monsters and classes:** for every kind of monster, how many were slain by anyone, how many of those by your heroes, and how many of your heroes it killed. For every hero class, how many you hired, how many died and their kills. A hero with a subclass counts for the class they came from.
- **Hero ledger:** every hero you hired, with class, level, kills and what became of them, such as "Slain by an Ash Wraith (level 3), day 7" or "Survived". Click a column to sort by it, and again to turn the order around.

A game saved before 0.9.13 shows everything too. For heroes who fell before that, it reads the cause of death off their gravestone.

![The overview page of the end screen, with totals, the greatest heroes and tales such as the scariest monster. Drawn by the game's own code, but outside Unity](models/unity-end-screen-overview.png)

![The page with the number of each monster slain and of each hero class that died](models/unity-end-screen-counts.png)

![The hero ledger](models/unity-end-screen-ledger.png)

### The page of a bounty

Click a bounty's banner, or the label below it, to open its page beside the map (since Unity 0.9.14). It works like the reward flags of Majesty.

- **The target** is named at the top, with its health bar if you can see it.
- **The banner** stands in a frame with the reward, how many heroes are going and how long ago you posted it.
- **Add gold:** +50, +100, +200 or +400. The reward can't be lowered.
- **Show target** or **Show spot** moves the map there. **Cancel bounty** takes the banner down, and unlike in Majesty you get the gold back.
- **Heroes** lists everyone who is going, the highest level first, with their health and what they are doing. Click one to see where they are. The page stays open. Since 0.9.15 the event log makes way for this list, and comes back when you close the page.

The page of a monster, lair or rival with a bounty has a button that opens the bounty's page. The page closes when the bounty is claimed or cancelled, or when you click something else.

![The page of a bounty on a goblin hut, with its reward, the buttons that add gold and the heroes who are going](models/unity-bounty-count.png)

### The strength read-out

Press **M** to show or hide it in the top left corner of the map, as in the browser game (since Unity 0.9.10). It stays open from one match to the next until you press M again.

- **The graph** compares the strength defending your town (blue) with the strength attacking it (red) over the whole game. When red rises above blue, the town is outmatched. Point at it to read both at that moment. It adds a point every 2 seconds, with the average defence and the highest attack in that time. After 20 minutes neighbouring points are merged, so it always covers the whole game. It is saved with the game. In a save from before 0.9.10 it starts when you load it.
- **Hero director:** how strong your heroes are together, how much of that is away, idle or resting, and how much defends the town, with guards and armed Watchtowers. "Too few at home" and "Too many idle" mean the same as [in the browser game](#the-hero-director).
- **Monster director:** the strength of all monsters on the map, and how much of it is at your buildings, on the way or hunting your heroes. Under **Attacks** stand every kind of attack that a lair on the map can send, how many were sent, and how long until the next one. "Due" means the lair is still waiting for enough monsters. A goblin warband keeps no clock: it marches when the village is full and strong enough.

It counts monsters and lairs you haven't found, as in the browser game.

Two things differ from the browser game:

- **Attack and spawn speed** is one figure. It says how much faster than at the start lairs attack and spawn, and grows by 1 every 7 minutes. Rat swarms attack at the same pace all game. The browser game shows two speeds that always read ×1.
- **Online** it shows your own heroes, and the monsters whose nearest Keep is yours. Total strength and the attacks count for the whole map. As rivals, it also shows the strength of rival heroes near your buildings.

The read-out only watches. It changes nothing about how a game goes. Since 0.9.11, notices at the top of the map appear beside it instead of over its corner.

![The read-out over the map: a graph with a blue and a red line, and the figures of both directors below it](models/unity-read-out.png)

### What is in it

The numbers for buildings, lairs and most of the regions are the browser game's, copied from 0.96.1 and still the same in 0.96.6. So are the classes', apart from the [hero redesign](#hero-subclasses) of Unity 0.8.0 and the [attack rates, mana and weights](#the-pace-of-fights) of 0.9.0. In the game so far: the four regions with their eight lairs, fog, Keep tiers 1 to 3, faiths, all 13 classes with their guilds and temples, subclasses, ability scores, personalities, Watchtowers with archers, the Shrine of Renewal, houses that grow and get rebuilt, sewer grates, peasants, guards and tax collectors, bounties, the 0.96.0 class habits and bounty decisions, shops and items, skills, class signatures with their summoned beasts and skeletons, god powers, friendships and brawls, parties and the Guild Hall, loyalty and the Statue of the Crown, taverns, thieves robbing the town, monster behaviours, levels and evolving, goblin villages with their warbands and the War Leader, wandering bands and rare wanderers, places in the wilds, day and night, the Heroes' Graveyard, decorations and villagers, saved games, multiplayer, lair raids, the shared kill rewards, sound, and the win and lose screens. Monsters have [numbers of their own](#monster-categories-unity-0918-not-in-the-browser-game) since 0.9.18.

**Shops and items** follow the browser game:

- The **Marketplace**, **Blacksmith** and **Magic Store** sell 27 items: nine consumables, nine weapons, armors and shields, and nine rings. A hero wears one weapon, one armor, one shield and up to two rings.
- Heroes only buy what you have researched. The Healing Tonic is free from the start. Each kind of shop researches one item at a time, and needs a finished shop of that kind standing.
- Shops go up to tier 3, and need the Keep at the same tier. A tier counts for every shop of that kind.
- Heroes shop with their own gold. Within 600 px of the shop, better gear they can afford comes before bounties, adventures and following a party (since 0.7.6). For consumables they go when they are idle. If the shop is destroyed while they are on their way, they give up at once and look for another one or something else to do (since 0.9.1). The same goes for a tavern. Charisma lowers their price, and personality decides how much they spend and how many potions of one kind they carry. Since 0.9.0 their [Strength](#strength-carry-weight-and-potion-slots) limits what they can carry. The town keeps 40% of each sale, which waits in the nearest Marketplace (or in the shop, if there is none) for a collector.
- In a fight, a hero drinks a potion only when it thinks that turns a loss into a win. Clever heroes judge this better. A badly hurt hero falling back or fleeing drinks a tonic when something is still after it, though about 1 time in 10 it forgets (since 0.7.6), and then keeps running until it has rested (since 0.9.17). Since 0.9.17 it weighs all its potions, alone and together, drinks the fewest that win, and does so before it decides to run. Rations are eaten between fights, knives and fire flasks are thrown, a Bravery Draught is drunk instead of fleeing (since 0.9.17 only if the hero thinks it can win), and an Elixir of Life brings its owner back once.
- Weapons and armor of tier 2 and 3 change how a hero looks, until they reach level 10 and take a subclass. Shops look better with each tier.

**Skills** are learned at levels 1, 5, 10, 15 and 20. A hero gets one at random from its class's list, and from level 10 on from its subclass's. Monsters learn theirs at levels 1, 3, 5 and 7. There are 468 in all. Most have the browser game's effects, 113 came with the hero redesign, and the ones heroes learn at level 15 are [all passives](#hero-subclasses) since 0.9.6. Since 0.9.0 they cost [mana](#mana), apart from heroes' [emergency skills](#emergency-skills) since 0.9.3, and most take the place of an attack. Some are always on. The rest are used by themselves: hard strikes, blasts, volleys, curses, shields, heals, taunts, battle cries and leaps. They can leave rot (hurts over time), wither (weaker attacks), frailty (takes more damage) or chill (slower). When several of one kind overlap, the strongest counts, and a weaker one that lasts longer takes over when it ends. The same goes for shields, marks and boosts from skills and god powers. An attack that misses does nothing else either, and Resurrection is kept for heroes.

**Class signatures** make each class play its own way:

- **Sellsword** builds momentum with kills. **Hexwright** piles up hexes until they burst. **Pathfinder** marks prey so every hero hurts it more. **Tidecaller** heals at high tide and slows at low tide. **Fallen Star** leaps onto the back row and shines. **Stonewarden** takes part of the damage meant for others, as long as it has 30% of its health or more. **Sun Friar** burns the undead nearby. **Voidseer** drives monsters mad. **Player** performs for a crowd of monsters. At level 10 [each subclass changes this in its own way](#hero-subclasses).
- **Thief** knifes what is close, backstabs monsters busy with someone else, shoots the rest with a crossbow and pockets extra loot.
- **Grovekeeper** turns into a bear (a Wildshaper into a panther or a dire bear) and calls spirit wolves (a Packcaller dire wolves and treants).
- **Gravebinder** raises skeletons from the bones monsters leave behind, and stronger ones as a Bonecaller.
- **Deepcaller** mutates itself and its allies for good. Mutated heroes look the part.

#### Hero subclasses

Since Unity 0.8.0 a subclass changes how its class's signature works, right at level 10, so two heroes of one class fight differently. Two classes are new designs that only the Unity version has. They keep their guilds, their gods and, for now, the pictures of the classes they replace:

- **The Player** (was the Pallid Mask) is an actor at the Court of the Pallid King. Every 16 seconds they perform for up to 6 monsters. In Act I the audience is slowed to a crawl, and so are its attacks and skills. Act II repeats part of the damage heroes dealt it.
- **The Fallen Star** (was the Starseer) is a melee knight from the Star Observatory. Every 12 seconds they leap over the front row onto an archer, caster or healer, stun it, slow the others caught in the landing, and shine for a while, taking less damage.

| Class | Subclass | What it does to the class signature |
| --- | --- | --- |
| **Sellsword** | Blademaster | **Flowing Blade:** Every third hit in a row on one foe also builds Momentum. At full Momentum its swings cut every foe close by. |
|  | Bulwark | **Stand Firm:** Every 3 hits it takes build Momentum too. Each stack cuts the damage it takes by 4% instead of adding damage. |
| **Stonewarden** | Mountainheart | **Bedrock Shell:** Enters each fight with a shell of stone. Half the damage it takes for others makes the shell thicker. |
|  | Quakefist | **Aftershock:** Stores the damage it takes for others. Every fourth hit slams the ground and lets it out. |
| **Deepcaller** | Leviathan Spawn | **Ever Growing:** Each mutation makes it bigger, with a longer reach. Its swings hit everything within reach. |
|  | Abyssal Maw | **Gift of the Deep:** When a monster dies nearby, a hero gets a mutation for 25 seconds. It can also change four allies for good. Nobody gets a mutation they already have, whether for good or for a while (since 0.9.1). |
| **Thief** | Assassin | **From the Shadows:** Vanishes when it picks a new target and closes in unseen. The first strike always backstabs. |
|  | Shadowshot | **Long Shot:** Bolts hit harder the farther they fly, up to 40% more. |
| **Player** | Tragedian | Act II repeats 60% of the damage, but Act I holds an audience of only 4 and lasts 4 seconds. |
|  | Cassilda's Voice | Act I becomes a song. While it lasts, heroes nearby heal 2% of their health per second and can't be frightened. |
| **Sun Friar** | Dawnkeeper | **Overflowing Light:** Heals everyone nearby at once, and healing past full health becomes a shield. |
|  | Battle Friar | **Burning Zeal:** Radiance burns every monster, and a quarter of that heals the most hurt hero nearby. |
| **Hexwright** | Stormcaller | **Arc Hexes:** The third hex strikes its target and jumps to three more foes, marking each. |
|  | Runeward | **Ward Runes:** Weaker bursts that shield the two most hurt heroes nearby. |
| **Pathfinder** | Deadeye | **Kill Order:** Deals 30% more to the target it marked, and more with every hit in a row, up to double damage. |
|  | Thornwarden | **Briar Mark:** Looses two arrows at once, marks both targets and slows them. |
| **Tidecaller** | Stormtide | **Push and Pull:** Waves drag foes together at low tide and throw them back at high tide. |
|  | Moonwell | **Moon Pool:** Heals everyone nearby at once. Each turn of the tide leaves a pool that heals heroes or slows monsters. |
| **Fallen Star** | Meteor Knight | Every hit while shining adds 10% to its next landing, up to double damage. |
|  | Evening Guard | Shines for 8 seconds instead of 5, and its landing makes monsters nearby attack it. |
| **Grovekeeper** | Packcaller | **Run as One:** +2 summons. The whole pack attacks its target, shares its battle cries and hits harder while it is a bear. |
|  | Wildshaper | **Changing Skins:** Turning into a panther is a leap, and turning into a dire bear is a roar that pulls monsters onto it. |
| **Gravebinder** | Bonecaller | **Rising Through the Ranks:** +2 minions. A skeleton with 3 kills becomes an archer or a bone knight. |
|  | Plaguebringer | **Patient Zero:** Stronger, longer afflictions. Its rot jumps between monsters on its own and spreads when a victim dies. |
| **Voidseer** | Outer Herald | **Spreading Madness:** Monsters struck by a mad one may go mad too. |
|  | Mindwarden | **Turncoat:** A monster it drives mad guards the most hurt hero nearby for 8 seconds. |

The flat damage and health bonuses that most subclasses used to get from passives are gone. 113 new skills take their place, most of them always on, and each does something you can see in a fight. The active skills besides those are the browser game's, except for one that Unity 0.8.1 reworked because heroes fought worse with it than without:

| Who | Skill | In Unity since 0.8.1 | Before, and still in the browser game |
| --- | --- | --- | --- |
| Deepcaller, level 5 | **Ink Cloud** | Monsters within 70 px of its foe deal 25% less damage and are slowed by 25% for 5 s (40 mana, every 6s) | Jumped 110 px away when a monster got close (every 12 s) |

A Wildshaper still pulls monsters onto itself when it turns into a dire bear.

**Level 15 is always a passive** since Unity 0.9.6. Until then 45 of the 78 skills that heroes learn at level 15 were active ones that cost mana or waited for low health. Now each of them is always on and builds on what makes its subclass special: a Blademaster's cuts, a Quakefist's slams, a Moonwell's pools, a Mindwarden's turncoats. They cost no mana and take no action, so a hero keeps attacking and has more mana left for the others, such as the level 20 skill. The other 33 were passives already and have not changed. The browser game still has the active ones.

<details>
<summary>The 45 new passives, and what they did before</summary>

| Subclass | Skill | Now | Before 0.9.6 |
| --- | --- | --- | --- |
| Blademaster | **Bladestorm** | Its swings always cut every foe within 75 for 30% damage, and for 70% at full Momentum | Strikes everything around it for 220% damage (40 mana, every 7s) |
| Blademaster | **Sunder** | Each hit in a row on one foe opens its guard: it takes 4% more damage from everyone for 4s, up to 20% | Hits for 300% damage, stunning for 1s (40 mana, every 5s) |
| Bulwark | **Bulwark Slam** | Every third hit it takes, it slams its shield down: 60% damage within 60, and slows by 40% for 2s. At most once every 3s | Strikes everything around it for 150% damage; slows by 40% for 4s (40 mana, every 6s) |
| Bulwark | **Brace** | Below 50% health its Momentum protects it twice as well: 8% less damage for each stack | Below 50% health, takes 60% less damage for 5s (no mana, every 25s, between attacks) |
| Stormcaller | **Lightning Storm** | Arcs jump to 6 more foes instead of 3, and reach half again as far | Blasts the target area for 200% damage (60 mana, every 8s) |
| Stormcaller | **Sky Bolt** | Every second burst also calls a bolt from the sky onto its target for 300% damage | Hits for 320% damage (40 mana, every 5s) |
| Runeward | **Rune Prison** | A burst slows the monsters it hits by 60% for 4s | Blasts the target area for 120% damage; slows by 60% for 5s (60 mana, every 8s) |
| Runeward | **Sigil Shield** | Every burst also draws a sigil on the Runeward itself: a shield twice as strong as the burst's damage for 8s, and two can add up | Below 50% health, takes 50% less damage for 6s (no mana, every 25s, between attacks) |
| Deadeye | **Ricochet** | Its arrows bounce to one more foe within 100 for 40% damage | Fires 3 shots at different foes for 160% each (40 mana, every 5s) |
| Deadeye | **Explosive Arrow** | Every fourth arrow explodes for 100% damage to everything within 60 | Blasts the target area for 200% damage (40 mana, every 7s) |
| Thornwarden | **Thicket** | Monsters it marks deal 12% less damage | Allies nearby get 25% less damage taken for 6s (60 mana, every 11s) |
| Thornwarden | **Splinter Shot** | Its arrows splinter: 25% damage to everything within 45 of the target | Blasts the target area for 160% damage (40 mana, every 6s) |
| Dawnkeeper | **Sunrise** | Its healing is 50% stronger on heroes below half health | Heals hurt allies nearby for 80 (60 mana, every 10s) |
| Dawnkeeper | **Blinding Dawn** | Radiance blinds every monster inside it: they miss 15% of their attacks | Strikes everything around it for 110% damage; slows by 40% for 4s (40 mana, every 7s) |
| Battle Friar | **Solar Flare** | Radiance burns 10% hotter for each monster inside it, up to 50% | Strikes everything around it for 170% damage (40 mana, every 7s) |
| Battle Friar | **Righteous Charge** | Its first hit on a new foe deals double damage and stuns for 1s. At most once every 6s | Hits for 300% damage, stunning for 1.5s (40 mana, every 6s) |
| Stormtide | **Tsunami** | Its waves splash a third wider, for 75% damage instead of 50% | Blasts the target area for 220% damage (60 mana, every 9s) |
| Stormtide | **Hailstorm** | At low tide every hit also rains hail on 2 more foes within 100 for 60% damage | Fires 6 shots at different foes for 110% each (40 mana, every 6s) |
| Moonwell | **Full Moon** | At high tide its healing is 40% stronger and costs no mana | Heals hurt allies nearby for 80 (60 mana, every 10s) |
| Moonwell | **Moonbeam** | Moonlight burns monsters standing in its pools for 40% damage per second | Hits for 260% damage (40 mana, every 5s) |
| Mountainheart | **Landslide** | While its shell holds, its hits also strike everything within 60 for 60% damage and slow it by 30% for 2s | Strikes everything around it for 180% damage; slows by 40% for 4s (40 mana, every 7s) |
| Mountainheart | **Cairn Guard** | While its shell holds, heroes within 120 take 12% less damage | Allies nearby get 30% less damage taken for 6s (60 mana, every 11s) |
| Quakefist | **Shockwave** | Slams reach 90 instead of 60, hit half again as hard and slow by 30% for 3s | Strikes everything around it for 210% damage; slows by 30% for 4s (40 mana, every 7s) |
| Quakefist | **Boulder Smash** | Slams hit the foe it is fighting for 250% extra damage | Hits for 340% damage (40 mana, every 6s) |
| Leviathan Spawn | **Sunken Shield** | Takes 10% less damage for each mutation it carries, up to 40% | Below 50% health, takes 55% less damage for 6s (no mana, every 25s, between attacks) |
| Leviathan Spawn | **Undertow Grip** | Its swings slow everything they hit by 35% and weaken it by 10% for 2s | Strikes everything around it for 120% damage; slows by 60% for 4s (60 mana, every 8s) |
| Abyssal Maw | **Devour** | Attacks deal 50% more damage to foes below 40% health, and each kill heals it by 8% | Hits for 350% damage (40 mana, every 6s) |
| Abyssal Maw | **Spawning Tide** | Gift of the Deep changes two heroes at once instead of one | Every hero within 160 gets a temporary mutation for 12s (60 mana, every 9s) |
| Outer Herald | **Unmaking** | Monsters it drives mad come undone: they take 40% more damage from everyone while the madness lasts | Hits for 360% damage (40 mana, every 6s) |
| Outer Herald | **Void Tendrils** | Each hit also lashes 2 more foes within 100 for 30% damage, and can drive them mad too | Fires 6 shots at different foes for 120% each (40 mana, every 6s) |
| Mindwarden | **Mass Calm** | Each time it turns a monster, heroes within 180 heal 10% of their health | Heals hurt allies nearby for 50 (60 mana, every 9s) |
| Mindwarden | **Thoughtwall** | While it holds a turncoat, it and heroes within 140 take 20% less damage | Below 50% health, takes 55% less damage for 6s (no mana, every 25s, between attacks) |
| Bonecaller | **Command the Dead** | Its minions deal 60% more damage and take 40% less | Allies nearby get +30% damage and 20% less damage taken for 8s (60 mana, every 10s) |
| Bonecaller | **Bone Spear** | Every third bolt is a spear of bone: it deals double damage and passes through every monster in its path | Fires 4 shots at different foes for 120% each (40 mana, every 5s) |
| Plaguebringer | **Pestilence** | Its hits also infect every monster within 60 of the target with 60% as much rot, and slow them all by 20% for 4s | Curses foes in an area with rot (100% damage per second), grave chill (−35% speed) for 8s (40 mana, every 7s) |
| Packcaller | **Hunt Together** | While it fights, it and its friends and beasts within 180 deal 10% more damage and take 5% less | Allies nearby get +35% damage and 15% less damage taken for 8s (60 mana, every 11s) |
| Packcaller | **Spirit Swarm** | When one of its beasts falls, its spirit strikes up to 5 foes within 100 for 130% damage, and the next beast comes 10s sooner | Fires 5 shots at different foes for 100% each (40 mana, every 5s) |
| Wildshaper | **Savage Roar** | As a panther or bear, its growl unnerves monsters within 100: they deal 12% less damage | Its roar weakens monsters around its foe: they deal 20% less damage for 5s (40 mana, every 6s) |
| Wildshaper | **Pounce** | As a panther it leaps at its foe again every 8s. Each leap hits for 200% damage instead of 150% and stuns for 1s | Hits for 350% damage, stunning for 1s (40 mana, every 6s) |
| Assassin | **Death Mark** | A backstab marks its victim for death: it takes 25% more damage from everyone for 5s | Hits for 200% damage; exposes (+30% damage taken) for 5s (40 mana, every 6s) |
| Assassin | **Throat Slit** | Its knife deals double damage to foes below 35% health | Hits for 300% damage; +100% damage to foes below 30% health (40 mana, every 7s) |
| Shadowshot | **Repeating Crossbow** | Every third bolt is followed by two more at other foes nearby, for 60% damage each. A lone foe takes one of them | Fires 5 shots at different foes for 100% each (40 mana, every 6s) |
| Shadowshot | **Crippling Shot** | Its bolts slow by 50% for 4s, which keeps foes at a distance | Hits for 160% damage; slows by 50% for 3s (40 mana, every 5s) |
| Meteor Knight | **Skyfall** | Its landing calls small stars onto up to 3 archers, casters and healers within 200, for 120% damage each | Calls three small stars onto archers, casters and healers within 200, for 120% damage each (60 mana, every 9s) |
| Evening Guard | **Vesper** | While it shines, heroes within 120 regain 1% health per second and shake off slows and fear | Heals heroes within 120 by 8% of their health and frees them from slows and fear (60 mana, every 8s) |

</details>

- **Names:** all 45 kept their names, so a hero from an older save has the new version of the skill it knew.
- **Strength:** in 1,600 arranged party fights for each skill at level 19, the party won 3.9 more out of 100 on average with one of these passives than with a skill that does nothing. The active skills they replace gave 3.1. The margin for a single skill is about 2 either way. Against its own old version, 14 passives are clearly stronger, 7 clearly weaker and 24 about the same. The biggest gains are Blinding Dawn (from 0 to 8), Sunrise (0 to 7) and Moonbeam (1 to 6). The biggest losses are Lightning Storm (10 to 3), Rune Prison (9 to 3) and Command the Dead (6 to 2). Sunken Shield shows only 1, because these fights start without the mutations it counts.
- **Raised in 0.9.7:** Boulder Smash, Landslide, Sunken Shield, Throat Slit, Crippling Shot, Sky Bolt, Rune Prison, Hailstorm, Spirit Swarm, Command the Dead, Pestilence and Mass Calm each scored under 2 in 0.9.6. Their numbers went up a little, and their average from 1.5 to 2.1. The table above has the new numbers.

**Moon Phases,** a Tidecaller skill from level 1, is stronger since Unity 0.9.4:

| Tide | Without the skill | With Moon Phases | With it before 0.9.4 |
| --- | --- | --- | --- |
| High: each hit heals heroes within 80 px | 25% of the damage | 35% of the damage, plus 10 health | 35% of the damage |
| Low: each hit slows the foe for 2.5 s | 30% | 42% | 36% |

**Desperate Growth** takes the place of Unstable Flesh, a Deepcaller skill from level 1, since Unity 0.9.5. The browser game still has Unstable Flesh.

| Skill | What it does | Extra fights won out of 100, at level 4 |
| --- | --- | --- |
| **Desperate Growth** (new) | When a hit leaves the Deepcaller below half health, it heals 10% of its health and grows a Lamprey Husk for 30 s. Once every 60 s, for no mana. | 3.0 |
| Unstable Flesh (removed) | Lasting mutations came 40% faster | 0.2 |
| Brine Hide | +10% armor, +5% health | 3.0 |
| Pressure of the Deep | +15% damage | 3.6 |

- **Lamprey Husk** is a mutation that only this skill grows. It gives a shield worth 15% of the Deepcaller's health and 15% life steal. When the shield breaks, the life steal stays until the 30 s are over. Nobody gets a husk by chance, and a Deepcaller can't give it to others.
- It comes on top of the two temporary mutations a hero can get from an Abyssal Maw. Shed Flesh doesn't throw it off, but Communion of Flesh counts it as a mutation.
- It makes a Leviathan Spawn look a little bigger while it lasts, but doesn't lengthen its reach.
- The last column compares each skill with one that does nothing, in 2,400 arranged party fights each. The margin is about 1 either way.

<details>
<summary>All 113 new skills</summary>

| Who | Skill | What it does |
| --- | --- | --- |
| Player | **Innocent Opening** | Monsters don't target it until it attacks or performs |
| Player | **Prologue** | Its attacks slow their target by 20% for 3s |
| Player | **Standing Room** | 2 more monsters can join the audience |
| Player | **Cue** | Pulls in a monster from up to 180 away, which always joins the next audience (40 mana, every 6s) |
| Player | **Prompter** | The skills of the nearest hero in a fight are ready 3s sooner (40 mana, every 7s) |
| Player | **Trapdoor** | When a monster gets close, it drops out of sight and comes up 110 away (40 mana, every 14s, between attacks) |
| Fallen Star | **Still Burning** | Monsters that hit it while it shines take 20% of the damage back |
| Fallen Star | **Long Fall** | It leaps 60 further, and a landing from over 200 away stuns the monster it leaps onto for 2s |
| Fallen Star | **Dazzle** | Monsters caught in the landing miss a quarter of their attacks for 4s |
| Fallen Star | **Rise Again** | It leaps back to the nearest hero when its light runs out |
| Fallen Star | **Star Shard** | Hits an archer, caster or healer within 160 for 180% damage and interrupts its skills (25 mana, every 4s) |
| Fallen Star | **Burn Bright** | When dim with monsters close by, it spends 10% of its health to shine for 3s more (40 mana, every 7s) |
| Blademaster | **Parry** | Every 5s it blocks a melee hit completely and strikes back for 120% damage |
| Blademaster | **Unfinished Business** | Momentum carries over between fights and fades by one stack every 4s |
| Blademaster | **Perfect Cut** | A kill at full Momentum makes all its skills ready again, at most once every 8s |
| Bulwark | **Shove Back** | Every fourth hit it takes throws the attacker back and stuns it for 0.8s |
| Bulwark | **Cover the Retreat** | Monsters chasing a hero who is falling back nearby turn on the Bulwark instead |
| Bulwark | **Break the Wave** | At full Momentum it spends every stack on a shockwave: 40% damage and 4% of its health back for each. At most once every 12s |
| Mountainheart | **Stone Splinters** | When its shell breaks, shards hit foes nearby for 80% damage and slow them by 30% for 3s |
| Mountainheart | **Unmoved** | While its shell holds it can't be stunned, slowed or knocked back |
| Mountainheart | **Petrify** | A killing blow turns it to stone instead. It can't act or be hurt for 4s, then wakes with 25% health. Once every 90s |
| Quakefist | **Cracked Ground** | Each slam leaves broken ground for 5s that slows monsters by 30% |
| Quakefist | **Rolling Quake** | Each monster hit by a slam makes its skills ready 0.5s sooner, up to 2.5s a slam |
| Quakefist | **Lairbreaker** | Slams hit lairs and goblin towers twice as hard and stop a lair from sending monsters for 6s |
| Leviathan Spawn | **Barnacle Crust** | Carries 3 crusts. Each absorbs 60% of one big hit and breaks off, then grows back in 10s |
| Leviathan Spawn | **Dragged Under** | A monster within reach that turns on another hero is dragged back to fight it, once every 3s |
| Leviathan Spawn | **Kraken Arms** | Every 10s it pulls the 2 nearest ranged monsters within 200 into melee |
| Abyssal Maw | **Shared Flesh** | Every mutation it gives also heals that hero for 12% of their health |
| Abyssal Maw | **Tailored Gift** | Its gifts suit the hero: shell or plates for melee, a tentacle or a lure for ranged |
| Abyssal Maw | **Shed Flesh** | A hero nearby who drops below 30% health casts off a temporary mutation, healing 25%. Foes around them take 100% damage and are slowed by 40% for 3s. Once every 20s for each hero |
| Abyssal Maw | **One Flesh** | Heroes within 160 share the bonuses of its own lasting mutations at half strength |
| Abyssal Maw | **Spawning Tide** | Gift of the Deep changes two heroes at once instead of one |
| Abyssal Maw | **Communion of Flesh** | Heals each hurt hero within 160 by 8% of their health for each mutation they carry (60 mana, every 12.5s) |
| Assassin | **Open Wounds** | Backstabs leave a wound that bleeds for 25% damage per second over 4s |
| Assassin | **Clean Getaway** | After a kill with a backstab every monster loses track of it, and it can vanish again at once |
| Shadowshot | **Decoy** | When a monster gets close it leaps back and leaves a dummy that monsters attack for 3s. Once every 14s |
| Shadowshot | **Loose Purse** | The first bolt to hit a monster from more than 120 away knocks 3 to 8 extra gold out of it |
| Shadowshot | **Pinned Shadow** | Every fifth bolt pins its target in place for 1.5s. Bolts get the full Long Shot bonus against it |
| Tragedian | **Stage Blood** | The audience bleeds for 4s after Act II |
| Tragedian | **Foreshadowing** | Damage dealt to the audience in the 3s before the show also counts toward Act II |
| Tragedian | **Prop Dagger** | Hits for 200% damage, or 300% against a monster that saw the play in the last 20s (25 mana, every 4s) |
| Tragedian | **Curtain Call** | Each monster killed by Act II brings the next show 2s closer |
| Tragedian | **Tragic Flaw** | Act II repeats 90% of the damage dealt to the strongest monster in the audience |
| Tragedian | **Chorus** | A quarter of the Act II damage also hits monsters within 50 that weren't in the audience |
| Tragedian | **The King Takes the Stage** | Monsters that survive Act II flee for 3s |
| Tragedian | **The Unwritten Act** | If Act II kills 2 or more monsters, a third act deals half its damage again to the rest |
| Tragedian | **Bring Down the Curtain** | Hits everything within 90 of its foe for 220% damage. All of it joins the next audience, even past the limit (60 mana, every 12s) |
| Cassilda's Voice | **Lost Carcosa** | Heroes heal for 10% of the damage they deal to the audience |
| Cassilda's Voice | **The Hyades Shall Sing** | The song goes on for 4s after Act I ends |
| Cassilda's Voice | **Camilla's Answer** | Heals the most hurt hero within 160 by 15% of their health and frees them from slows (40 mana, every 6s) |
| Cassilda's Voice | **My Voice Is Dead** | Falling below 30% health silences the song. Monsters within 120 take 150% damage and are slowed by 50% for 4s. Once every 30s |
| Cassilda's Voice | **Strange Moons** | Heroes who hear the song can't be stunned or slowed |
| Cassilda's Voice | **Black Stars** | The audience's attacks miss a quarter of the time, and 40% of the time at night |
| Cassilda's Voice | **Unsung** | The first hero who would die during Act I stays at 1 health until it ends |
| Cassilda's Voice | **Cloud Waves** | The song reaches heroes within 200, and mends buildings there by 1% per second |
| Cassilda's Voice | **Last Verse** | When 2 or more heroes within 160 are below 40% health, heals every hero there by 25% (no mana, every 15s) |
| Dawnkeeper | **Purifying Light** | Its heals also remove one affliction, such as rot or a slow |
| Dawnkeeper | **Warm Glow** | Radiance also restores 1% health per second to every hero inside it |
| Dawnkeeper | **Daybreak** | Monsters within 140 lose their night bonus. By day, Radiance reaches 140 |
| Battle Friar | **Sunbrand** | Its mace brands the target for 5s. Radiance burns a branded monster twice as hard, from up to 200 away |
| Battle Friar | **Martyr's Fire** | Radiance widens as it gets hurt, up to 150 at 30% health |
| Battle Friar | **Noonday** | Every 8s in a fight Radiance flares for triple damage and slows by 40% for 4s |
| Stormcaller | **Conductor** | Arcs hit slowed monsters 50% harder |
| Stormcaller | **Ride the Lightning** | When a monster gets close it flashes away and marks every foe it left behind. Once every 12s |
| Stormcaller | **Gathering Storm** | After 10 bursts in one fight a storm strikes marked monsters for 60% damage twice a second for 6s |
| Runeward | **Rune of Silence** | A burst keeps the monsters it hits from using skills for 3s |
| Runeward | **Reflecting Rune** | A monster that breaks one of its shields takes a hex |
| Runeward | **Rune Circle** | After 3s standing still in a fight it draws a circle for 10s. Inside it, shields don't run out and hexes burst at 2 |
| Deadeye | **Held Breath** | After 2s without moving, its next arrow passes through every monster in its path |
| Deadeye | **First Blood** | Its first arrow at a monster nobody has hurt yet deals 250% damage |
| Deadeye | **Bounty Hunter** | Its own mark bonus grows twice as fast on a monster with a bounty, and such bounties tempt it 50% more |
| Thornwarden | **Briar Patch** | When a monster gets within 60 it drops thorns that root everything around that spot for 1.5s. Once every 10s |
| Thornwarden | **Trailblazer** | Heroes within 150 travel 15% faster outside fights and can't be slowed |
| Thornwarden | **Living Thicket** | When a marked monster dies, thorns mark everything within 70 and slow it by 40% for 3s |
| Stormtide | **Turning Tide** | Each time the tide turns during a fight, a wave hits every foe within 90 for 80% damage |
| Stormtide | **Drowning Grip** | The third low-tide hit on a monster holds it in place for 1.5s, once every 8s for each |
| Stormtide | **Storm Tide** | After a kill both tides run at once for 3s |
| Moonwell | **Slack Water** | A hero it heals while below 30% health also takes 25% less damage for 3s |
| Moonwell | **Moonlit Night** | At night its pools are twice as wide |
| Moonwell | **Ever-full Well** | Pools last 16s and overlapping pools add up. At most 3 at once |
| Meteor Knight | **Crater** | The landing leaves burning ground for 4s |
| Meteor Knight | **Ember Trail** | Monsters it leaps over take 60% damage and burn for 3s |
| Meteor Knight | **Shock Wave** | Hits everything within 60 for 160% damage. While it shines this counts as 3 hits toward the next landing (40 mana, every 5s) |
| Meteor Knight | **White Heat** | While shining, its sword ignores half of a monster's armor |
| Meteor Knight | **Feed the Fire** | Each kill while shining keeps it shining 1.5s longer, up to 6s a leap |
| Meteor Knight | **Skyfall** | Its landing calls small stars onto up to 3 archers, casters and healers within 200, for 120% damage each |
| Meteor Knight | **Second Fall** | Killing the monster it lands on lets it leap once more within 3s |
| Meteor Knight | **Blaze of Glory** | A landing with the full 100% bonus reaches twice as far |
| Meteor Knight | **Supernova** | At the end of its shine it lets out all its light at once, for 350% damage within 90 (60 mana, every 15s) |
| Evening Guard | **Lantern** | Heroes within 100 take 10% less damage while it shines |
| Evening Guard | **Gentle Landing** | The landing also shields heroes within 100 for 10% of their health for 6s |
| Evening Guard | **Evening Bell** | Makes monsters within 120 attack it, even while it is dim (40 mana, every 15s, between attacks) |
| Evening Guard | **Come to My Light** | It can leap to a hero below 30% health instead of a monster |
| Evening Guard | **Dying Light** | When its light runs out, monsters within 80 are slowed by 40% for 3s |
| Evening Guard | **Vesper** | While it shines, heroes within 120 regain 1% health per second and shake off slows and fear |
| Evening Guard | **Last Star Standing** | A killing blow makes it shine for 6s at 1 health instead, once every 3 minutes |
| Evening Guard | **Nightfall** | At night it takes 20% less damage between leaps |
| Evening Guard | **North Star** | Plants its light in the ground for 8s. Heroes within 100 of it take 20% less damage and can't be frightened (60 mana, every 15s) |
| Packcaller | **Bodyguard** | The nearest beast within 60 takes half of each hit meant for the Packcaller |
| Packcaller | **Great Alpha** | +1 summon. One dire wolf becomes a Great Alpha with double health, and its kills heal the pack by 10% |
| Wildshaper | **Scent of Blood** | As a panther it runs 50% faster toward foes below 30% health, and a kill heals it by 10% |
| Wildshaper | **Third Skin** | Below 25% health it becomes a stag. It can't attack, but runs for safety and regains 4% health per second until it reaches 50%. Once every 60s |
| Bonecaller | **Bone Armor** | When a minion falls nearby its bones shield the Bonecaller for 6% of its health, up to 3 times over |
| Bonecaller | **Death Knight Vow** | One bone knight becomes a Death Knight that pulls foes onto itself every 8s and rises again 15s after it falls |
| Plaguebringer | **Festering Wounds** | A monster with 3 different afflictions bursts for 100% damage within 50, once every 6s for each |
| Plaguebringer | **Contagion** | Corpses of rotting monsters infect any monster that walks past for 10s |
| Plaguebringer | **Carrier** | A rotting monster that runs home infects its lair, which loses 1% of its health per second for 5s. Once every 30s for each lair |
| Outer Herald | **Glimpse Beyond** | Mad monsters hit other monsters 40% harder |
| Outer Herald | **Feeding Rift** | When a mad monster kills another, a rift pulls in foes within 60 for 60% damage |
| Outer Herald | **Broken Loyalty** | Leaders can't resist its madness. When one goes mad, its followers within 120 do too for 2s. Once every 20s |
| Mindwarden | **Calm Mind** | Heroes within 140 can't be frightened, and those running in fear steady themselves |
| Mindwarden | **Mind Link** | Stuns and slows on heroes within 140 last half as long, and the attacker suffers the other half |
| Mindwarden | **Two Puppets** | It can hold 2 turncoats, and each is stunned for 2s when its time runs out |

</details>

On the map, a hero's shield is a blue ring that fades as it is used up, a Fallen Star glows while they shine, a show has a golden circle and lights up its audience, and pools, cracked ground, craters and rune circles stay on the ground while they last. A turncoat stands in a green circle, a hidden Assassin is see-through and a petrified Mountainheart is grey. The hero panel shows how much a shield can still take, when the next show or leap comes and when a lent mutation wears off. The stag, the Great Alpha, the Death Knight and the decoy borrow existing pictures.

#### The pace of fights

Since Unity 0.9.0 heroes and monsters do one thing at a time, at a steady pace, and pay for skills with mana. The browser game is unchanged. The numbers are in `tools/unity/pace.mjs`.

When its turn comes, a hero or monster uses a skill if one is ready, useful and affordable, and otherwise makes a plain attack. Since 0.9.8 it tries the [biggest one first and may save mana for it](#saving-mana-for-the-biggest-spell). Before, every skill ran on its own clock, so one hero could fire several skills and an attack in the same moment.

| Speed | One action every | Classes |
| --- | --- | --- |
| Quick | 1.2 s | Thief, Pathfinder, Fallen Star, Sellsword |
| Steady | 1.5 s | Sun Friar, Deepcaller, Stonewarden, Grovekeeper |
| Slow | 1.8 s | Tidecaller, Player, Gravebinder, Hexwright, Voidseer |

- **Dexterity** makes every action come 2% sooner for each point above 10, up to 40%, and 2% later for each point below 10.
- **Other speed boosts** (Momentum, Haste Potions, panther form, subclasses and skills) save 25% together at most. A Haste Potion alone now gives 25% instead of 35%.
- **Damage per hit** went up by as much as each class and monster slowed down, so plain attacks do about the same damage per second.
- **The regular heals** of Sun Friars, Tidecallers, Grovekeepers and Gnarling Hexers are actions too. In a fight, a hero heals friends below 80% health instead of 92%.
- **Not affected:** town guards, towers, summoned beasts and skeletons, and everything a class signature or an always-on skill does by itself.

##### Utility skills

These work between actions, at most one a second. They keep their full wait and cost mana, apart from heroes' [emergency skills](#emergency-skills).

| Kind | Hero skills | Monster skills |
| --- | --- | --- |
| Escapes | Blink, Fold Space, Smoke Bomb, Tumble, Trapdoor | Phase Shift, Blink Fire, Burrow, Shadow Step |
| Shields on themselves | Stone Wall, Bone Shield, Stoneskin, Immovable, Bone Wall, Thick Hide | Wraithform, Ice Tomb, Unholy Bulwark, Reflection, Ossify, Cairn Ward, Iron Will |
| Drawing enemies in | Taunting Roar, Challenge, Granite Taunt, Abyss Roar, Evening Bell | None |
| Saving a falling ally | Resurrection, Eclipse Rite | None |

##### Mana

- **Intelligence** sets how much a hero holds: 40, plus 4 per point.
- **Wisdom** sets how fast it comes back: 0.1 a second per point in a fight, and five times that outside one. Resting at the guild and gaining a level fill it up.
- **Costs** go by how long a skill waited before: 25 mana for up to 9 s, 40 for 10 to 15 s, and 60 for 16 s or more. A regular heal costs 10.
- **Waits** are half of what they were for every skill that takes an action.
- **Free:** plain attacks, always-on skills, class signatures and, since 0.9.3, heroes' [emergency skills](#emergency-skills). Whoever runs out keeps making plain attacks.
- **Before level 5** most heroes have nothing to spend mana on, because every class's first skill is always on. Their mana bar stays hidden until they do.

##### Saving mana for the biggest spell

Cheap skills used to eat the mana that the big spells need. Since Unity 0.9.8 heroes and monsters follow four rules:

1. **Biggest first.** When several skills are ready, the one that costs the most mana goes first. Heroes' free emergency skills still come before everything.
2. **Saving up.** A cheaper skill is skipped if it would leave too little mana for a dearer one by the time that one has recharged. The mana that comes back meanwhile counts. The unit makes plain attacks instead.
3. **Not for a fight that ends first.** Nobody saves for a spell that would only be ready after the fight. The mana goes to the small skills instead. A unit judges how long a fight lasts from the health, armor and plain attacks of everyone fighting within 260 px, whichever side would fall first, and doubles it for walking, misses and heals. It is a rough guess that changes as the fight goes on.
4. **The whole bar.** A spell that costs more than a hero can hold takes all their mana instead, once the bar is full. This is for heroes with less than 5 Intelligence, who hold less than 60. No monster holds so little.

For example, with 70 mana, 10 Wisdom, a 25-mana skill ready and a 60-mana spell 5 seconds away, the cheap skill would leave 45, and 5 more by then. That is too little, so the hero waits, unless the fight is nearly over.

Regular heals, escapes, taunts and shields never wait.

In 3,744 arranged party fights before and after, a hero who knew a 60-mana spell cast it 1.16 times a fight instead of 0.99, and a monster 0.81 times instead of 0.61. Heroes who never got to cast it went from 15% to 7%, and monsters from 41% to 23%. The party won 58.3% both times. In 216 full games each, where fights are often short, monsters cast theirs 20% more often per minute of fighting and heroes 6% more. The test player won 38 games both times.

##### Emergency skills

Since Unity 0.9.3 a hero pays no mana for a skill that waits until someone's health is low. Before, each cost 60, and the fight that hurt the hero had often used it up. When they go off and how long they wait has not changed. There are 14, and there were 18 until four of the shields became [level 15 passives](#hero-subclasses) in 0.9.6:

| Kind | Skills |
| --- | --- |
| Shields below 35% to 55% health | Stone Wall, Bone Shield, Stoneskin, Immovable, Bone Wall, Thick Hide |
| Heals on themselves below 35% to 40% health | Second Wind, Unyielding, Endless Regrowth, Primal Regeneration, Marrow Feast |
| Saving an ally below 25% health | Resurrection, Eclipse Rite |
| Healing the party when two heroes are below 40% health | Last Verse |

Monsters still pay for theirs, such as Ice Tomb and Marrow Mend. A hero who is fleeing or falling back can't use these skills, only [escape skills](#escape-skills-on-the-run). That is why the skills that wait for 35% health are still rare in real games.

In 14,400 arranged party fights where nobody runs away, these skills went off 0.56 times a fight instead of 0.33, and the party won 5 more fights out of 100. In 1,080 full games before and after, they went off 42% more often. The test player won 192 games with the change and 204 without it, and about as many heroes died, which is no more than chance.

##### Strength: carry weight and potion slots

A hero can carry as much weight as they have Strength. They won't buy a weapon, armor or shield that would go over it. Rings weigh nothing.

| | Tier 1 | Tier 2 | Tier 3 |
| --- | --- | --- | --- |
| Weapon | 3 | 5 | 8 |
| Armor | 4 | 8 | 14 |
| Shield | 2 | 4 | 6 |
| Full set | 9 | 17 | 28 |

- **First purchase:** classes whose main stat is Strength start with armor and everyone else with a weapon.
- **Potion slots:** everything from the Marketplace takes one slot each and weighs nothing. A hero has one slot for every 4 Strength, from 2 up to 8.
- **Losing Strength,** for example by swapping a ring, doesn't take gear away. The hero just can't add more. The same goes for heroes from older saves.

##### Charisma

Charisma keeps what it did before and adds two bonuses for each point above 10:

- **Inspiring presence:** friendly heroes and summons within 160 px deal 0.5% more damage, up to 10%. Only the most charismatic hero in reach counts, and nobody inspires themselves.
- **Stronger followers:** the beasts and skeletons a hero summons have 2% more health and damage.

##### Monsters

Monsters gain 1 Dexterity, Intelligence and Wisdom every two levels. They wear no gear and carry no potions, so weight and slots don't apply to them.

| Monsters | Speed | DEX / INT / WIS at level 1 |
| --- | --- | --- |
| Rats, Rat King, Gutter Roach | Quick | 16 / 6 / 6 |
| Sewer Ooze | Quick | 8 / 6 / 10 |
| Cinder Imp | Quick | 14 / 12 / 8 |
| Flamecaller Imp | Steady | 12 / 14 / 10 |
| Magma Fiend | Quick | 12 / 12 / 10 |
| Broodling, Widow Hunter | Quick | 14 / 8 / 10 |
| Web Spinner | Steady | 12 / 10 / 12 |
| Broodmother, Oathless Rider | Quick | 12 / 10 / 12 |
| Gnarlings other than Hexers, War Leader | Steady | 12 / 8 / 8 |
| Gnarling Hexer, Elder Hexer | Slow | 10 / 14 / 14 |
| Bonewalker, Bone Archer, Grave Knight | Steady | 8 / 8 / 10 |
| Grave Ghoul | Quick | 12 / 6 / 8 |
| Wraiths, Rime Wisps and what they evolve into | Slow | 10 / 16 / 12 |
| Bog Hulk, Frost Troll and what they evolve into | Slow | 6 / 6 / 12 |
| Fetchling | Quick, then the speed of the class it copies | 12 / 10 / 10 |
| Ossuary Crawler | Quick | 10 / 8 / 12 |
| Ossuary Wyrm | Quick | 8 / 10 / 12 |
| Dirgehound | Quick | 14 / 6 / 10 |
| Cairnback | 2.4 s | 10 / 8 / 10 |

**Balance:** in 300 computer-played games of 35 minutes each, 104 were won and 112 lost, against 80 won and 123 lost with 0.8.4. The rest were still going. Heroes died about 9% more often (5.1 deaths for each hour a hero played, against 4.7), Sun Friars about 40% more often. Heroes also carry less: 1.6 potions on average instead of 2.5.

#### More systems

**God powers** come from temples. Each temple has three, one for each temple level, 27 in all. A temple starts at level 1. Levels 2 and 3 are bought in its panel, are built by peasants and need the Keep at the same tier. Casting costs gold, and each power needs time to be ready again. Powers grow stronger as the game goes on, like the monsters. Monsters frightened by Grave Whisper run home, or away from the heroes when those are in the way or already there. A power that helps a hero also makes them more loyal.

**Friends and rivals.** Every hero has an opinion of every other, which starts with a first impression and changes with what happens:

- Chatting in town, fighting side by side, healing and rescues make friends. Running from a shared fight, taking someone's bounty or being caught stealing does the opposite. Some personalities get on, others clash.
- Friends help each other in fights and tag along on hunts. Healers don't heal those they can't stand.
- Bitter enemies may come to blows when no monsters are near. A brawl ends when one yields, and often clears the air. Now and then sworn enemies fight to the death.

**Parties** need a finished **Guild Hall** (300 gold, Keep tier 2). Heroes who like each other form parties of up to four by themselves, up to four parties for each hall. A party gathers at the hall, sets out behind its leader for a few minutes, and comes home, where members may leave or a new leader may take over. If the hall falls, its parties end.

**Loyalty** is hidden and depends on class, personality and how you rule. Posting bounties often and helpful god powers raise it, and a town without bounties loses it slowly. Each **Statue of the Crown** (Keep tier 3) raises it for everyone, up to six statues. The first costs 200 gold and each one after 150 more.

- **Taverns** open by themselves once the town has 10 houses, up to three in a large town. Heroes drink part of their gold away there, disloyal ones most often, and 30% of it waits for a tax collector.
- **Thieves with little loyalty** rob shops, guilds and tax collectors of up to 200 gold at a time. The town log says who did it. Loyal heroes who see it hold it against them.

**Monsters lose their nerve** as in the browser game: a hurt monster facing stronger foes may fall back for a moment, and leaders steady the ones around them.

**Goblin villages** grow through five sizes, from a Warchief's hut to a great stronghold. They raise huts (more goblins), watchtowers (shoot at heroes) and war totems (heal and embolden goblins), and rebuild a lost one after about two and a half minutes while the Warchief's seat stands. Only the seat counts as a lair: destroy it and the rest is abandoned.

- From minute 5 a village with enough goblins sends a **warband** behind its Warchief, and is thinly held while it is away. If the Warchief falls, or most of the band does, the rest slip away and the village needs a while to recover.
- A Warchief who wins eight levels in battle becomes the **Goblin War Leader**. He goes from village to village, gathers an army and marches on you.
- Villages also send **scouts** after wandering monsters. Goblins and other monsters are enemies and fight each other.

**The wilds** hold 15 to 20 places on every map. Heroes visit them on their own:

| Place | What it does |
|---|---|
| Hamlet | Held by monsters. The heroes who free it split 200 gold, and monsters can overrun it again |
| Old Ruin | 60 to 150 gold, once. More as the game goes on |
| Wayside Shrine | Heals a hero fully and raises their loyalty, every two minutes |
| Sunken Library | A large share of a level in experience, once |
| Barrow Hoard | 150 to 300 gold, once. More as the game goes on. Guardians rise when a hero comes near |

Bands of monsters wander between them, along with rare ones: the **Fetchling** copies the hero it meets, the **Ossuary Crawler** eats the dead and grows, the **Oathless Rider** challenges one hero to a duel, **Dirgehounds** follow a hero's scent, and the giant **Cairnback** walks around the map and pays spoils like a lair.

**Day and night.** A day lasts three minutes. In the dark the undead, wraiths, spiders and hounds are bolder, goblins are drowsy, and heroes see less far. Buildings, heroes, guards and shrines light up the map. The night is drawn a little lighter than in the browser game, so monsters stay visible.

**The Heroes' Graveyard.** A headstone marks where each hero fell. The fifth death raises a graveyard near town, and everyone who fell before is moved there. It holds 20 graves, then another one appears. The dead rise from it and march on the town every four minutes or so, one at first and up to three later, and more undead live there the more heroes it holds. They are weaker than other monsters. It can't be destroyed, and you don't need to destroy it to win.

**Decorations** are put up by the townsfolk as the number of houses grows. They cost nothing and are only for show:

| Decoration | First at | Most |
|---|---|---|
| Garden | 6 houses | 6 |
| Market stalls | 7 houses | 3 |
| Well | 8 houses | 3 |
| Notice board | 9 houses | 1 |
| Windmill, at the edge of town | 14 houses | 2 |
| Bakery | 16 houses | 2 |

The Guild Hall, Statue of the Crown, Tavern, all six decorations and the five places in the wilds have painted pictures (since 0.7.1). The first three change with your faith, and places show whether they have been used, or for a hamlet, whether monsters hold it. The browser game still draws these in code.

![The painted buildings, decorations and places beside a few older buildings and heroes, at the size they have in the game](models/unity-painted-buildings.png)

**More painted pictures** since 0.7.2, all in the Unity version only:

- **Townsfolk:** twelve villagers, the tax collector, and the Goblin War Leader, who used to look like a Warchief.
- **Trees:** four looks for each map: oaks, snowy pines, burnt trees and the mossy trees of the Gloomweald.
- **What stays behind:** eight kinds of monster remains, and headstones, with a grander one for heroes who reached level 10.
- **Bounties** are marked with a red banner over the target, or a blue one on a spot to be scouted, with the reward below.
- **Shots:** ten kinds, such as arrows, bolts, stones, fireballs and ice. The magic of each hero class has its own colour.
- **Items:** all 27 have a picture in the shop panels and in a hero's panel. Point at one there to read its name and what it does.
- **God powers:** each of the 27 has its own picture on the ground. It shows for about two and a half seconds, or for as long as the power lasts.

![The painted townsfolk, trees, remains, banners, god powers, items and shots](models/unity-painted-characters-and-powers.png)

### Animations

Since 0.7.2 everything on the map moves. The game moves the pictures itself, so there are no frames to draw, and old and new art move in the same way. Everything stops when the game is paused.

- **Buildings:** the windmill turns, flags wave over the Keep, guilds and goblin villages, the eyes over the Forgotten Ones' buildings blink, and suns, moons and stars float. Chimneys smoke, forges, ovens, candles and torches flicker and throw sparks, and magic buildings and temples glitter. Building sites raise dust, a finished building bounces into place, and one that is hit trembles. Destroyed buildings and lairs sink down in a cloud of dust. Lamplight flickers at night.
- **Characters** breathe while they stand, wind up before a blow, flinch when hit, reel when stunned and topple over when slain. Casters throw sparks in the colour of their magic.
- **Every creature moves in its own way.** People walk, wolves, hounds, riders and shapeshifted heroes gallop, rats and spiders scuttle, trolls, hulks and the War Leader stomp and raise dust, imps hop, skeletons rattle, slimes ooze, and wraiths and wisps float. Imps shed embers, frost monsters ice, wraiths ash and hulks slime.
- **Spells and skills** each have [a picture of their own](#signs-on-the-map) since 0.9.12, and throw sparks as far as they reach. A hero under a spell stands in a pulsing circle with rising sparks, and frost and rot can be seen on whoever suffers them.
- **Scenery:** gusts of wind cross the map and bend the trees. Flames, sparkles and smoke rise from places in the wilds and from lairs, and mist creeps over graveyards, bogs and sewers.
- **Shots** flare or quiver in flight. Magic leaves a trail, and everything that lands throws sparks.
- **God powers** each move in their own way: whirlpools and rifts turn on the ground, roots, stones and tentacles grow out of it, and the Tremor and Falling Star shake. Motes in the power's colours rise, fall, burst out or are drawn in.

Each character is one picture (heroes and monsters have a second one for their attack), so arms and legs don't move on their own.

![The windmill turning, chimneys smoking, trees in the wind, people walking and four god powers. Made from the game's pictures and movements, not recorded in the game](models/unity-animations.gif)

![Older art, moving in the same way: flags, a blinking eye, fires, mist, and monsters that each move differently. Also made outside the game](models/unity-animations-older-art.gif)

**Villagers**, up to five at a time, leave their houses, stroll around town and then bring 10 gold to a guild, shop, temple, tower or tavern, where it waits for a tax collector. They run from monsters.

**The two temporary balance changes of 0.1.0 and 0.2.0 are gone.** Heroes no longer get extra damage in place of skills, and Gloomweald monsters are back at their full 1.25 power.

**Balance.** Villages and warbands make the game much harder than 0.4.0 was, and 0.6.0 is about as hard as 0.5.0. 0.7.0 changes nothing for solo games. A simple test player that doesn't plan ahead wins 5 of 12 games in the Emberscar, 1 of 12 in Hollowmere Vale, 1 of 12 in the Frostfang Reach and none of 12 in the Gloomweald. In 0.4.0 it won 18 of 24 in Hollowmere Vale. This matches the browser game: an even simpler player that plays both versions loses every game in both, after about the same time. Expect to have to break the goblin villages early. The hero redesign of 0.8.0 keeps this level: over 80 games of 20 minutes, played by the same simple player before and after it, 10 and 7 were won, with about 3.5 lairs left on average both times. In arranged fights of four heroes against a pack of monsters, a party with any one subclass wins within 11 percentage points of what it did before.

### Multiplayer

2 to 4 players, each with a kingdom of their own on the same map. One player hosts on their PC and the others join it by its address. There are no accounts, no servers and no costs, and nothing goes through anyone else's computer. Everyone needs the same version of the game. Unity 0.7.4 changed the rules, so it can't play online with 0.7.3 or older. 0.7.5 and 0.7.4 can play together. 0.7.6, 0.8.0, 0.8.1, 0.8.2, 0.8.3, 0.8.4, 0.9.0, 0.9.1, 0.9.2, 0.9.3, 0.9.4, 0.9.5, 0.9.6, 0.9.7, 0.9.8, 0.9.16 and 0.9.17 each changed the rules again, so everyone needs 0.9.17 or newer.

**Two ways to win,** chosen by the host in the lobby:

- **Allied:** you win together by destroying every lair. Allies share what they see, their heroes help and heal each other, and god powers that help a hero work on allied heroes too. If one Keep falls, that realm is gone but the others can still win. If all of them fall, you lose.
- **Rivals:** the last Crown Keep standing wins. Heroes, guards, armed towers and summoned beasts fight rivals they notice, and heroes only fight when they like their chances. To attack a town, post bounties on a rival's hero, tower, guild, shop, temple or Keep. A hero who beats a rival hero takes half their purse, and pulling down a building pays the gold waiting in it. God powers can't hurt other players. Lairs still raid everyone, and destroying them pays, but it doesn't end the game. Experience and gold for a kill go only to heroes of the kingdom that made it, also when a god power, guard or tower did.

A bigger game has more lairs. Every player has a colour, used on the small map, under the feet of heroes and summoned beasts, and on the name below each Keep. The list of players is at the top left. Click something that belongs to another player to see whose it is.

**Playing on the same network**

1. The host picks **Multiplayer** in the main menu, types a name and presses **Host a game**. Windows may ask whether the game may use the network. Press **Allow** (see below if you missed it).
2. The lobby shows the host's address, such as `192.168.1.20`. If the PC is on several networks, each address has the network's name beside it. Give the others the one for the network you share. The others pick **Multiplayer**, type a name and that address, and press **Join a game**.
3. The host chooses how you win and the map, and presses **Start the game**.

**Playing over the internet**

The host's router blocks connections from outside until it is told where to send them. Only the host has to do this, once:

1. Open the router's settings page in a browser. The address and password are often on a sticker on the router, and the address is usually `192.168.0.1` or `192.168.1.1`.
2. Find **Port forwarding** (sometimes "Virtual server", or under "NAT" or "Advanced").
3. Add a rule: protocol **TCP**, outside and inside port **7777**, sent to the address the lobby shows. Save it.
4. Look up your public address by searching the web for "what is my IP" and give it to the players you want to invite. They type that instead of the `192.168` one.

Give your public address only to people you trust, and turn the rule off when you no longer play. The PC's address on your own network can change after a restart, and then the rule has to point to the new one. Some internet providers share one public address between many homes, and then forwarding can't work. In that case use a program that puts your PCs on one private network, such as Radmin VPN. With one of those nobody has to touch a router: the others join with the address it gives the host, which the lobby also lists.

**If nobody can join,** Windows is probably blocking the game on the host's PC. It does so until you press Allow, and when the question is closed or cancelled. Open **Windows Security > Firewall & network protection > Allow an app through firewall**, press **Change settings**, find Banners of Hollowmere and tick **Private** and **Public**. Windows marks many home networks and Radmin VPN as public, so Private alone may not be enough.

**During a match**

- Only the host can pause or change the speed. The Esc menu doesn't stop an online game, and there is no saving or loading.
- If someone's PC or connection can't keep up, everyone waits for them, and the screen says for whom.
- **Lost the connection?** Join again with the same address and the same name to carry on. An ally's town looks after itself until then. A rival has 90 seconds before their realm falls.
- Leaving on purpose makes a rival lose at once. An ally's town stays. If the host leaves, the game ends for everyone.
- Once your Keep has fallen you can stay and watch the whole map.

**How it works.** Every PC plays the same game from the same dice, and only the players' commands travel. The host collects them, puts them into numbered turns of a tenth of a second and sends those to everyone. Every three seconds of game time the PCs compare a fingerprint of their game. If one has drifted apart, the host sends the whole game (the same data as a save) and everyone carries on from that. The same is done for a player who comes back. Anything from the network is checked and limited in size before it is used, and a player can only give commands to their own kingdom. The connection is not encrypted, but it carries nothing except the names you type and the game itself. The limit of 4 players is one number (`MatchSetup.MaxPlayers`), and the design leaves room for 8.

### Recorded games

Since 0.7.5 the Unity version writes every game you play to a folder called **`replay`** beside the game, so you can hand your games to Claude and ask about balance or about how you play.

- **Where:** next to the `.exe`, so `unity/Play/replay` for the [ready-made game](#playing-it), `unity/Builds/Windows/replay` for a build made with the menu, and `unity/replay` when you press Play in the editor. If the game may not write there, it uses a `replay` folder beside the saves. **Settings > Open the replay folder** always opens the right one. Git ignores all of these, so recordings are not published with the code.
- **What:** one `.jsonl` file for each game, named after the date, time and region, such as `2026-12-24_18-30-05_vale.jsonl`. It grows while you play, so a crash loses at most the last line. Half an hour is roughly 150 to 300 KB. A match you leave before giving an order or playing a minute leaves no file.
- **Off switch:** Settings > Games are recorded. It counts from the next game on.
- **Loading a save** starts a new file that names the one it goes on from. Keep both.
- **Private:** nothing is sent anywhere. Online, each PC records the match for itself, with player numbers instead of names.

**What is in a file.** Every line is one JSON object with the game second (`t`) and what happened (`e`). The first line explains the rest, so Claude can read a file without this page.

| `e` | What it says |
|---|---|
| `game` | Version, region, seed, mode, and which recording it continues |
| `order` | Everything you did: what, where, the gold it cost, or why the game refused it |
| `minute` | Once a minute: gold, coffers, buildings, bounties, defence and attack, land explored, lairs left, monsters by kind, and each hero's level, purse, health and activity |
| `hired`, `level`, `bought`, `robbery`, `fell` | Each hero's story. `fell` has the killer, both levels, who was near, and the gold that was lost |
| `bounty paid`, `bounty returned`, `built`, `rebuilt`, `upgraded`, `archers posted`, `building lost`, `lair destroyed`, `news` | What happened around them. `news` is the big announcements, such as warbands |
| `time` | When you paused or changed speed |
| `totals` | Every ten minutes and at the end, counted since the game began. For each class: gold by source, spending by item, average purse and why it isn't spent, experience by source, time to each level, damage dealt and taken by monster, kills, deaths and time spent on each activity. For each monster: how many came, died and killed, and to whom. For the town: where its gold came from, went and got lost |
| `hero` | At the end, every hero with stats, gear, skills and what became of them |
| `end` | Won, lost or left, real playing time at each speed, and what you clicked on |

**Asking Claude about them.** Give it one file for one game, or for many games make a page of tables first (needs Python 3):

```
python3 tools/replay/report.py unity/Builds/Windows/replay > report.md
```

It covers results, openings, orders, where the town's gold comes from, every class and subclass, leveling, purses, purchases, hero deaths and monsters. `--version 0.9.0` and `--region vale` pick some of the games. It warns when versions are mixed, since balance changes between them would blur together. A game you stopped and loaded again counts once.

**Playing a recording again.** A recording holds the seed and every order, so the game can be run again in seconds without Unity (needs the .NET 8 SDK), also after changing numbers in `GameData.g.cs`:

```
dotnet run -c Release --project tools/replay -- <recording> <file for the new recording>
```

It says whether the game went as recorded. **A game recorded in the Unity build does not repeat exactly.** In the one tried, an 8-minute match, the re-run drifted from about minute 1 and clearly differed by minute 2. The likely cause, not proven, is tiny rounding differences between Unity and .NET. Games recorded by this tool do repeat exactly. So use the recording itself, and `report.py`, for what really happened, and don't read a re-run of a real game as what a balance change would have done to it.

### How the project is laid out

- `Assets/Hollowmere/Sim`: the rules, in plain C# that does not use Unity. `World` is split by subject (`World.Heroes.cs`, `World.Monsters.cs` and so on), and each class's behaviour is a row of numbers in `Habits`. `World.Records.cs` keeps the totals in `Tallies.cs`, `Recorder.cs` writes the recordings, and `World.Directors.cs` measures what the M key shows. They only watch, and must never use the game's dice. `Release.Version` is the version written into recordings: raise it with every release.
- `Assets/Hollowmere/Net`: hosting and joining, also without Unity. `World.Realms.cs` in `Sim` holds the rules for several kingdoms on one map.
- `Assets/Hollowmere/Game`: the map, interface, menus and sound. `Look` holds the colours, typefaces, buttons and panels. `Hud` handles input and what is drawn over the map, `Hud.Frame.cs` the title strip, toolbar and side panel, `Hud.Details.cs` the pages in the side panel, and `Hud.Directors.cs` the read-out on the M key. `EndScreen.cs` draws the end screen from what `Epilogue.cs` in `Sim` works out. The ground and sounds are made in code. `Art` picks the picture for everything, `MapView` draws and moves the map, with the signs on heroes and monsters in `MapView.Signs.cs` and the pictures of skills in `MapView.Skills.cs`, `LivelySpots` lists where smoke, flames, sparkles and mist go in each picture, `MovingParts` moves flags, eyes and sails, `Gait` says how each creature walks, `PowerPicture` says how each god power moves, `Motes` draws the specks, and `Recordings` finds the replay folder.
- `Assets/Hollowmere/Editor`: sets up the project and makes the Windows build.
- `Tests`: tests for the rules, run without Unity with `dotnet test unity/Tests` (needs the .NET 8 SDK). They cover building, hiring, prices, tax, bounties, refused commands, shops, gear, skills, signatures, every god power, friendships, brawls, parties, loyalty, taverns, robbery, villages, warbands, the War Leader, wanderers, places, day and night, graveyards, decorations, villagers, saving and loading, winning, losing, repeatable games, what happens when skills, god powers, heroes and monsters meet (`InteractionTests.cs`), how heroes gather for a hard fight and how demons sack the town (`MusterTests.cs`), what each subclass does to its class's signature and what its new skills do (`TwistTests.cs`), the level 15 passives (`PassiveTests.cs`), what heroes do about tonics, escape skills and better gear (`HeroErrandTests.cs`), which fights they join and which they leave to others (`HeroCrowdTests.cs`), attack rates, mana and saving it for the biggest spell, utility skills, carry weight, potion slots and Charisma (`PaceTests.cs`), the read-out on the M key (`DirectorTests.cs`), what the rules tell the screen about skills (`EffectTests.cs`), what the end screen tells (`EpilogueTests.cs`), and recordings (`RecordingTests.cs`): that they don't change the game, account for every coin, continue after a load and can be played again. They play three games of up to 35 minutes on each map. They also play allied and rival matches, and whole online games between copies on one PC: full lobbies, a slow and uneven line, a cut line and coming back, a PC that drifts apart, a wrong version and nonsense messages.
- `tools/replay`: `report.py` makes tables from [recorded games](#recorded-games), and the small program beside it plays them again.
- `tools/unity/export-data.mjs` copies the browser game's tables into `GameData.g.cs` and lays the hero redesign over them, which `tools/unity/redesign.mjs` holds: change the numbers of a Unity subclass there. It also adds the speeds, mana costs, monster scores and weights from `tools/unity/pace.mjs`, and `World.Pace.cs` holds the rules that use them. `tools/unity/export-sprites.py` (needs Pillow and numpy) copies its pictures and removes the green rim that grass left around buildings and lairs. `tools/unity/cut-sheets.py` (needs Pillow, numpy and scipy) cuts everything that was painted for the Unity version, 137 pictures, out of the sheets in `art/painted/sheets`. To replace one, change its sheet and run that script and the next one. `tools/unity/cut-moving-parts.py` cuts flags, eyes, suns, moons and floating rocks out of the finished pictures, so they can move, and writes `MovingParts.g.cs`. After changing `index.html`, run all four again, in this order, because the second one empties the picture folder: `node tools/unity/export-data.mjs && python3 tools/unity/export-sprites.py && python3 tools/unity/cut-sheets.py && python3 tools/unity/cut-moving-parts.py`.

## About this repository

- `index.html` is the whole browser game.
- [`old versions/`](old%20versions/README.md) keeps earlier versions of the Unity game that you can still open and play. It holds Unity 0.8.4, the last one before mana and set attack rates, and says how to go back to it.
- `dashboard/` is the AI council dashboard used to develop the game: ChatGPT and Gemini scout the code, draft, critique each other and summarize, and Claude makes the final call on each change and opens it as a pull request that waits for a person to merge. Open `dashboard/dashboard.html` in a browser, or the dashboard published inside claude.ai, where Claude runs on your own claude.ai plan; ChatGPT and Gemini can run on free accounts by copy and paste or a free Gemini key, with no paid API keys needed, and with one click a free Gemini key runs every helper step automatically. Big asks, such as "20 new monsters", can be split into batches, and any change the scout judges too big for one run, such as a whole new system, can be split into ordered steps; Claude judges each batch or step and they end in a single pull request. See [dashboard/README.md](dashboard/README.md).
- [GAME_CONTEXT.md](GAME_CONTEXT.md) is the game context for AI models: every mechanic and concept that exists now, the design pillars, canonical names, the code layout, and a list of things that do **not** exist. The dashboard sends it to every model so that new ideas build on real mechanics instead of invented ones. Update it whenever a mechanic is added, changed or removed.
- [CHANGELOG.md](CHANGELOG.md) has the full history of changes, one entry per published build.
- [`pending ideas/`](pending%20ideas/) holds design ideas waiting to be built one at a time. All but the last are **not in the game yet**:
  - [monster-ideas.md](pending%20ideas/monster-ideas.md): 20 new monster ideas from an AI council run (18 came through; the last 2 were cut off), each with its behaviour, the NEW mechanic it needs, and Claude's call on it (approved, later or rejected). The Coffer Skulker is first in line.
  - [artifact-weapons.md](pending%20ideas/artifact-weapons.md): 20 class-only artifact weapons, each on par with the Runed Blade and with its own active ability, meant to become loot later.
  - [undead-lair-designs.md](pending%20ideas/undead-lair-designs.md): nine undead lair designs built from the four undead monsters the game already has.
  - [subclass-redesign.md](pending%20ideas/subclass-redesign.md): new ideas for all 26 hero subclasses, melee first. **Built in Unity 0.8.0** and not in the browser game yet, so it stays here. Each one changes its class's signature at level 10, except that two classes become whole new designs with 24 skills each. The Pallid Mask becomes the Player, an actor who slows crowds to a crawl and repeats the damage your heroes deal them. The Starseer becomes the Fallen Star, a melee knight who leaps over the front row onto archers and healers. In all, 75 of the 81 subclass passives become visible effects instead of flat bonuses. The Mountainheart grows a stone shell, the Abyssal Maw becomes a support that mutates the party, the Shadowshot hits harder from far away and the Deadeye deals more and more damage to the target it marks.
- [MODELS.md](MODELS.md) has pictures of every hero, monster, building, lair and place in the wilds.
- `models/` holds the screenshots and model sheets used in these docs. The MODELS.md pictures were all redrawn from 0.89.4, and the old art-style test images (isometric, timber, farmland, flat and semi-3D units, early painted sprites) were removed.
- `tools/models/` redraws every MODELS.md picture from the current `index.html`: run `bash tools/models/render.sh` (needs Node with Playwright and Python with Pillow).
- `tools/sim/` has the headless game and raid sims used to test balance changes. `class-sim.mjs` plays full games with regular bounties and reports what each class does with its time and which bounties it takes. `spread-sim.mjs` measures how much heroes of one class stick together. `roam-sim.mjs` plays full games and reports how much time heroes spend away from town, idle and exploring. `level-sim.mjs` pits every hero class against every monster type at the same level, one on one, and reports how often the hero wins at each level (add `old` to run `main`). `titan-sim.mjs` pits a party against one Mire Titan at each titan level (`node tools/sim/titan-sim.mjs old` runs `main` for comparison). `warchief-sim.mjs` kills the Warchief in the middle of a raid and counts how many of his goblins the town cuts down (add `old` to run `main`). `lull-sim.mjs` plays full games on the goblin maps and reports, for every warband, how many goblins its village has at home after the march and the rout, and how fast it hatches new ones.
- `tools/tests/` has automated tests, run with `node --test --test-concurrency=1 tools/tests/*.test.mjs` (needs Node 22 and Playwright with Chromium; with a global Playwright install, set `NODE_PATH` to the global `node_modules`). Each test plays the real `index.html` headless with a seeded random generator.
  - `retarget.test.mjs`: monsters commit to a target. Four heroes fight a spider nest, a bog hulk mire and a troll den for 2 minutes each, and whole 10-minute games are played in the Gloomweald, Frostfang Reach and Hollowmere Vale. No monster may take a target while falling back, re-take an enemy it is ignoring, or switch heroes within 2 s, and target **flips** (a living hero dropped within 1.5 s of being taken, or a hero taken within 1.5 s of dropping one) stay rare, except at the spider nest, which has no flip limit since 0.95.0.
  - `fights-back.test.mjs`: monsters fight back. A Broodling, Frost Troll and Gnarling Cutter walking back after a chase, and a hurt, shaken Broodling, Gnarling Cutter and Bog Hulk, each strike a hero who hits them (the shaken ones without breaking again within 1.5 s), and a Broodmother with brood nearby strikes a hero already in her reach. A monster that gave up a chase less than 1.5 s ago, or is hit by the hero it is ignoring, doesn't turn on them, and a shaken monster nobody hits stays out of the fight.
  - `builder-priority.test.mjs`: peasants repair and upgrade standing main buildings first, then build unbuilt ones, then see to houses, Taverns and decorations. They leave a house for more important work and come back to it, don't swap between equally important jobs, and at most 3 crowd one job while other work waits.
  - `self-repair.test.mjs`: a damaged Sellsword Hall with no peasants about doesn't mend for 20 s, then regains 0.4% of its health a second up to full. A hit starts the wait over, a burning building keeps losing health, ruins and unfinished buildings don't mend, and mending is at least 5 times slower than one peasant.
  - `director.test.mjs`: the monster director adds up total and attacking strength correctly, every kind of attack starts through it, its limits hold a due attack back and release it, attack and spawn speeds change the timers, a new game resets it, and M shows its read-out.
  - `hero-director.test.mjs`: the M graph covers the whole game, keeps short raids and reads out on hover, and the hero director adds up total, away, idle and resting strength correctly, guards and armed towers count toward the defence, it tells too few at home from too many idle, calling heroes home and sending them out move the right ones, idle heroes go exploring, patrols end outside town, heroes stay when the town can't spare them and run to raids at full speed, roaming changes how long heroes stay away, a new game resets it, and M shows its read-out.
  - `class-ai.test.mjs`: a bounty's worth moves the right way with gold, danger, distance, takers, wealth and level; Thieves like bounties most and Pathfinders scouting; every class goes for enough gold; takers don't flip-flop; at most half the heroes chase bounties outside town; Sellswords keep watch, take on more and draw help, while Pathfinders head out; subclasses keep their class's habits; nobody is neutral about a Thief; places to go are drawn by unexplored land, distance and room, without one always winning; scouts mostly pick nearby unexplored land; Pathfinders leave a well-covered raider to others of any class while Sellswords still come; and loafing heroes wake for a monster.
  - `raid-lull.test.mjs`: a village whose warband is out hatches at 35% speed early on and 0.8 ÷ difficulty later (8 goblins instead of 50 in 150 s at 30 minutes), its Goblin Huts slow down the same way, and the lull ends 150 s after the band is routed.
  - `hero-xp.test.mjs`: heroes get 15% more experience from direct gains, attacks and shared kills (killer and helper), level up 15% sooner, and King's Bargain still grants exactly one level.
  - `hero-skills.test.mjs`: heroes can learn every skill in the class and subclass pools, and a level 20 hero has five skills.
  - `every-kill-pays.test.mjs`: every kill pays someone: god powers, guards and towers with no hero near, heroes who fell before their kill, minions (their bounties too), feuds, lairs, and every kind of kill on the monster side.
  - `hex-burst.test.mjs`: monsters killed by a hex burst pay the Hexwright gold, kills and bounties, and their experience is split with nearby heroes like any other kill. The burst's damage is the same as before.
  - `interactions.test.mjs`: skills, god powers, heroes and monsters working on each other. Overlapping shields, boosts, marks, rot and stuns keep their own strength and time, a miss does nothing but miss, no skill or god power stuns an area, Grave Whisper drives hounds, Riders, Cairnbacks and monsters at their lair away from heroes, Resurrection skips minions, and a Stonewarden below 30% health doesn't guard others.
  - `hero-errands.test.mjs`: hurt heroes falling back or fleeing usually drink a tonic when something is after them, sometimes forget, and keep it when nothing is. On the run they still leap away from a monster at their heels, and use no other skill. Better gear comes before a bounty near the shop but not far from it, and a party member leaves for it and comes back.
  - `kill-gold.test.mjs`: a monster's gold is split with heroes within 200 px, every coin is paid, and the killer always gets at least half and more than any helper.
  - `warchief-death.test.mjs`: when a Warchief or War Leader dies, his goblins deal 30% less damage for 15 s and leave one at a time over 20 s; a band routed for another reason still runs at once.
  - `war-leader.test.mjs`: a Warchief at level 7 stays a Warchief and one that reaches level 8 through kills becomes the Goblin War Leader; one given level 8 by hatching, as a big village does, does not.
  - `monster-growth.test.mjs`: every monster type gains health and damage per level at exactly the hero rate, threat grows with the square root of health × damage, evolving at the same level is still a jump, and a Fetchling grows at the same rate with the hero it copies.
  - `titan-scaling.test.mjs`: a Mire Titan regenerates 3% a second out of combat and 0.75% in combat at every level, and Bog Hulks and Frost Giants keep the old regen.
  - `melee-approach.test.mjs`: melee monsters (Gnarling Cutters, Gnarling Brutes, Dirgehounds) placed on one side of a hero each step straight at them, less than 1 degree off the line, and a Gnarling Slinger in range stands still to shoot.
  - `perf.test.mjs`: drawing speed. The ground and fog must not be rescaled on frames where the camera is still, cached layers must match freshly drawn ones, and the night overlay must be painted at half resolution or less. A benchmark plays the same game with `main` (from git) and with this copy, and needs frames at least 25% faster with a still camera and no slower while panning. These were written against 0.90.1: now that `main` has the faster drawing, run them with `BASE_REF=origin/main~1` (or another pre-0.90.2 ref) or the three "25% faster" checks fail by design. `GAME_FILE=path` tests another copy of the game; `BASE_REF=ref` compares with another git ref.
