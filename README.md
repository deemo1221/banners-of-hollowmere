# Banners of Hollowmere
A fantasy kingdom sim with **indirect control**, played in the browser. You build a town, hire proud and greedy heroes from guild halls, and steer them only with gold bounties. All art and sound are drawn and synthesized in code; there are no asset files.
**Play:** open `index.html` in any modern browser, or visit this repository's GitHub Pages site.
See [CHANGELOG.md](CHANGELOG.md) for the full history of changes.
## Contents

1. [Controls](#controls)
2. [Goal](#goal)
3. [Economy](#economy)
4. [Buildings](#buildings)
5. [Keep tiers, peasants and guards](#keep-tiers-peasants-and-guards)
6. [Heroes](#heroes)
7. [Hero stat ranges](#hero-stat-ranges)
8. [Hero AI](#hero-ai)
9. [Hero skills](#hero-skills)
10. [Shops, research and items](#shops-research-and-items)
11. [Combat](#combat)
12. [Monsters](#monsters)
13. [Monster stat ranges](#monster-stat-ranges)
14. [Monster skills](#monster-skills)
15. [Spawners and lairs](#spawners-and-lairs)
16. [The town grows](#the-town-grows)
17. [Death and the Heroes' Graveyard](#death-and-the-heroes-graveyard)
18. [Interface](#interface)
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

Destroy all five wilderness lairs (two goblin settlements, two Bog Hulk Mires and one Ash Cairn) to win. If the Crown Keep falls, the realm falls and you lose. Town spawners (sewer grates and graveyards) do not count toward victory.
## Economy

**The only way gold reaches your treasury is a tax collector dropping it off at the Keep.** You start with 1000 gold.

- **Coffers.** Every building earns tax into its own coffer, capped at 250 gold per building. The Keep earns 2.5 gold/s into its own coffer, which is emptied every time a collector drops off gold.
- **Tax collectors** walk to the fullest coffers, collect everything, and walk back to the Keep. You get 1 collector, plus 1 per 10 non-Keep buildings, up to 6. They move at speed 36 (slower than every monster) and have 45 health. They ignore monsters completely. A killed collector loses everything it carried, and a free replacement arrives 75 seconds later.
- **Guild tax.** Guild halls take 25% of everything their heroes earn (monster loot, bounties, spoils) into the hall's coffer. Heroes resting at home also pay a 5 gold fee into the hall's coffer.
- **Shop tax.** 40% of every item sale goes into that shop's coffer.
- **Bounties** are paid from your treasury when posted. If the target dies to something other than a hero, or you cancel it, the gold comes back.
- Building panels only show the gold currently waiting in each coffer, not tax rates. The top bar shows the town's total tax rate.

| Building | Tax per second into its coffer |
|---|---|
| Crown Keep | 2.5 |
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
| Crown Keep | — | 2400 | 1 | Heart of the realm. Its tax fills its own coffer, which collectors empty whenever they drop off gold. It has no archers, so guard it well. If it falls, the realm falls. |
| Sellsword Hall | 220 | 700 | 1 | Hires Sellswords: tough melee fighters who stand their ground. |
| Hexwright Spire | 320 | 550 | 2 | Hires Hexwrights: fragile casters whose hex bolts burst on impact. |
| Pathfinder Lodge | 220 | 600 | 1 | Hires Pathfinders: fast archers who love scouting unknown land. |
| Lantern Friary | 280 | 650 | 2 | Hires Lantern Friars: healers who mend heroes around them. |
| Marketplace | 180 | 500 | 1 | Sells consumables: tonics, rations, throwing knives and more. Research new goods and upgrade its tier to unlock better ones. |
| Blacksmith | 260 | 600 | 1 | Forges weapons, armor and shields for heroes. Research new gear and upgrade its tier to unlock better pieces. |
| Magic Store | 300 | 450 | 2 | Sells enchanted rings: magic resistance, stat boosts and rings with spells. Heroes wear up to two. |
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
| 1 | 2 | 2 | Sellsword Hall, Pathfinder Lodge, Blacksmith, Marketplace, Watchtower; tier 1 shop items |
| 2 | 4 | 3 | Hexwright Spire, Lantern Friary, Magic Store; tier 2 shop upgrades |
| 3 | 6 | 4 | Shrine of Renewal; tier 3 shop upgrades |

- **Peasants** pick the nearest job with the fewest workers: construction and upgrades first, then repairs (badly damaged buildings first). Repair rate is 14 + 8 × Keep tier health per second per peasant. They ignore monsters and keep working.
- **Keep guards** have 80 + 30 × (tier − 1) health, patrol 70–220 px around the Keep, and fight monsters within 480 px of it. They hit for 6 × (1 + 0.2 × (tier − 1)) and have 20% + 5% per tier armor. They are meant to buy time, not to win fights.

## Heroes

You cannot command heroes. Recruit them from a finished guild hall (select the hall). A recruit **trains for 20 seconds** before stepping out. Each hall holds 4 heroes.

| Class | Hall | Recruit cost | Role | Damage | Base health | Base damage | Attack every | Range | Speed | Armor | Magic resist | Main stat | Nerve |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Sellsword | Sellsword Hall | 120 | Melee fighter | Physical | 150 | 12 | 0.9 s | Melee | 62 | 25% | 5% | STR | 0.9 |
| Hexwright | Hexwright Spire | 170 | Fragile caster, splash hexes | Magic | 72 | 20 | 1.5 s | 150 | 54 | 5% | 25% | INT | 0.25 |
| Pathfinder | Pathfinder Lodge | 130 | Fast archer and scout | Physical | 95 | 10 | 0.85 s | 170 | 80 | 10% | 10% | DEX | 0.45 |
| Lantern Friar | Lantern Friary | 150 | Healer and melee | Magic | 115 | 7 | 1 s | Melee | 58 | 15% | 30% | WIS | 0.55 |

### Ability scores (D&D style rolls, custom scaling)

- On hire, six scores are rolled as **4d6, drop the lowest** (3–18 each), sorted from best to worst, and dealt down the class's priority order. Neighbouring stats have a 20% chance to swap, so no two heroes are alike but each still fits its class.
- Priority orders: Sellsword: STR > CON > DEX > WIS > CHA > INT; Hexwright: INT > DEX > CON > WIS > CHA > STR; Pathfinder: DEX > WIS > CON > STR > INT > CHA; Lantern Friar: WIS > CON > STR > CHA > INT > DEX.
- **Levelling:** each level gives **3 points**: 1 in the class's main stat and 2 in random stats. Experience needed for the next level is 20 + 20 × level + 4 × level².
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
| Lantern Friar | Dawnkeeper | WIS | Heals every hero nearby at once. |
| Lantern Friar | Battle Friar | STR | Swings a heavy lantern-mace. |
## Hero AI

You never give heroes orders. Each hero re-thinks every 0.35–0.7 seconds and works through the list below **in priority order**, taking the first thing that applies. Every rule is driven by the hero's stats, class, level, gear and health, so two heroes of the same class can behave very differently.

### Key numbers behind every decision

| Value | Formula | What raises it |
|---|---|---|
| **Power** (how strong the hero thinks it is) | level × (1 + 2.5% per point of main stat + CON above 10) × (1 + 5% per tier of each equipped item) × 1.3 after evolving | Levels, main stat, CON, better gear, subclass |
| **Nerve** (courage) | class nerve + 1.2% per CON point + 0.8% per WIS point + 0.8% per CHA point above 10, + subclass and skill bonuses, capped 0–1.3 | High CON/WIS/CHA, Bulwark/Runeward/Thornwarden/Battle Friar, Last Stand, Bravery Draught |
| **Judgment** (how well it reads danger) | 0.75 + 5% per INT point above 10 (minimum 0.3) | INT |
| **Greed** | class value: Hexwright 1.25, Sellsword 1.0, Pathfinder 1.0, Friar 0.75 | Class only |
| **Alert radius** | 90 + 110 × nerve pixels | Nerve |

Class nerve: Sellsword 0.9, Lantern Friar 0.55, Pathfinder 0.45, Hexwright 0.25.

### The decision list

1. **Resting.** A hero inside its guild hall heals 12% of max health per second and only comes out at full health.
2. **Fleeing in fear.** A frightened hero runs away from the threat (drifting toward the Keep) for 4–7 seconds, or until it is 300 px away.
3. **Retreating to heal.** If health drops below **45% − 25% × nerve** (about 22% for a fearless Sellsword, about 39% for a skittish Hexwright), the hero drops everything and walks home. It goes inside the guild hall (or the Keep if its hall is gone or unfinished) and pays a 5 gold fee into the hall's coffer.
4. **Friar healing.** Lantern Friars heal the most injured hero within 140 px (below 92% health) every 2.2 seconds. Dawnkeepers heal everyone nearby at once.
5. **Second thoughts mid-fight.** While fighting a monster, there is a 12% chance on each think to re-check whether to flee (see the flee test below).
6. **Threats nearby.** The hero targets the closest visible monster within its alert radius. If there is none, it looks for monsters raiding the town (near any building) within 420 + 300 × nerve px. Before engaging a **new** foe it runs the flee test.
7. **Its current bounty.** A hero that has accepted a bounty walks to the target (or the scouting spot) and attacks once it is within alert radius + 60 px.
8. **Choosing a bounty.** It scores every posted bounty and takes the best one if it scores above 26 (formula below).
9. **Shopping.** If it can afford an upgrade it wants (keeping 5 gold in reserve), it walks to the nearest shop that sells it.
10. **Hunting.** With a 35% chance, it goes after a visible monster it thinks it can beat (threat ≤ 1.1 × power) within 260 + 90 × level px. From level 4, it may also attack a lair it can beat (threat ≤ 0.8 × power) within 320 px. Indestructible spawners are ignored.
11. **Scouting.** Pathfinders, 70% of the time, head for a random unexplored spot up to 700 px away.
12. **Patrolling.** Otherwise it wanders to a random spot around a random building, ranging farther as it levels (170 + 60 × level px).

Once engaged, a hero walks into range and attacks on its cooldown, using its active skills whenever their cooldowns are ready and their conditions are met. A target that dies or gets more than 420 px away is dropped.

### The flee test

Danger = (foe threat × foe's health %) ÷ hero power.

Flee score = danger × judgment × 0.9 + (fraction of health missing) × 0.7 − nerve.

If the score is above 0.15, the hero flees with probability equal to the score (capped at 90%). So:

- **Smart heroes (high INT) weigh danger more heavily** and run sooner, which is why Hexwrights often run even from fights they could win.
- **Brave heroes (high nerve) subtract more**, so Sellswords and Bulwarks hold their ground.
- **Hurt heroes are more likely to run**, and wounded foes look less scary.
- A hero carrying a **Bravery Draught** drinks it instead of fleeing, and fights on with +20% damage for 10 seconds.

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

Experience comes from kills (scaled by the monster's level), destroying spawners, and Friar heals. Each level gives 3 stat points (1 main stat, 2 random), a full heal, and every few levels a new skill, so heroes get braver, stronger and better at judging fights as they grow.


## Hero stat ranges

Sampled from 3000 freshly hired level 1 heroes of each class using the game's own code. Ranges show the absolute min – max seen, with the typical 10th–90th percentile in brackets. Damage, health and speed include the random level 1 passive skill.

| Class | STR | DEX | CON | INT | WIS | CHA |
|---|---|---|---|---|---|---|
| Sellsword | 8–18 (14–17) | 4–18 (11–15) | 6–18 (12–16) | 3–14 (6–11) | 4–17 (9–14) | 4–16 (8–13) |
| Hexwright | 3–15 (6–11) | 7–18 (12–16) | 4–18 (11–15) | 7–18 (13–17) | 4–17 (9–14) | 3–16 (8–13) |
| Pathfinder | 3–17 (9–14) | 6–18 (13–17) | 5–18 (11–15) | 3–16 (8–13) | 7–18 (12–16) | 3–15 (6–12) |
| Lantern Friar | 3–18 (11–15) | 3–15 (6–11) | 6–18 (12–16) | 3–16 (8–13) | 6–18 (13–17) | 4–16 (9–14) |

| Class | Health | Damage per hit | Attacks per second | Range | Move speed | Nerve |
|---|---|---|---|---|---|---|
| Sellsword | 132 – 218 (typical 162–198) | 10.8 – 19.3 (typical 14.4–17.9) | 1.02 – 1.26 (typical 1.13–1.2) | 6 | 58 – 67 (typical 63–65) | 0.83 – 1.09 (typical 0.92–1.01) |
| Hexwright | 55 – 95 (typical 75–86) | 17 – 32.2 (typical 24.2–30.8) | 0.64 – 0.76 (typical 0.69–0.73) | 150 | 52 – 58 (typical 55–57) | 0.17 – 0.42 (typical 0.25–0.35) |
| Pathfinder | 76 – 125 (typical 99–114) | 8 – 15.1 (typical 12–14.6) | 1.11 – 1.34 (typical 1.23–1.31) | 170 – 190 (typical 170–190) | 77 – 99 (typical 83–98) | 0.37 – 0.62 (typical 0.46–0.56) |
| Lantern Friar | 97 – 152 (typical 124–143) | 6.4 – 11.3 (typical 8.4–10.9) | 0.9 – 1.08 (typical 0.94–1.02) | 6 | 54 – 61 (typical 56–59) | 0.53 – 0.76 (typical 0.61–0.7) |

## Hero skills

Heroes learn a skill at levels **1, 5, 10, 15 and 20**. Each time, one of three class-exclusive options is picked at random. **Level 1 skills are always passives**; active skills come later. Every ability has its own animation and sound. The Ring of Fireblast also grants an active spell.

### Sellsword

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 1 | **Heavy Arm**: Passive: +15% damage | **Shield Training**: Passive: +8% armor, +5% dodge | **Battle Hardened**: Passive: +10% armor, +10% health |
| 5 | **Cleave**: Strikes everything around it for 120% damage (every 7s) | **Second Wind**: Below 40% health, heals 35% of max health (every 30s) | **Taunting Roar**: Pulls nearby monsters onto itself (every 12s) |
| 10 | **Whirlwind**: Strikes everything around it for 180% damage (every 10s) | **Iron Skin**: Passive: +15% armor, +10% magic resist | **Bloodthirst**: Passive: +15% life steal |
| 15 | **Executioner**: Hits for 350% damage (every 10s) | **Rallying Banner**: Allies nearby get +30% damage for 8s (every 25s) | **Unbreakable**: Below 30% health, takes 50% less damage for 5s (every 40s) |
| 20 | **Titan's Grip**: Passive: +35% damage | **Earthshaker**: Strikes everything around it for 250% damage, stunning for 2s (every 18s) | **Last Stand**: Passive: +courage, +2% health regen per second |

### Hexwright

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 1 | **Searing Mind**: Passive: +10% damage, +8% critical hit chance | **Frost Skin**: Passive: +12% magic resist, +5% armor | **Arcane Focus**: Passive: +15% damage |
| 5 | **Fireburst**: Blasts the target area for 130% damage (every 8s) | **Blink**: Leaps away when an enemy gets close (every 12s) | **Mana Ward**: Passive: +25% magic resist |
| 10 | **Chain Lightning**: Fires 4 shots at different foes for 100% each (every 9s) | **Hexed Ground**: Blasts the target area for 30% damage, stunning for 3s (every 14s) | **Glass Cannon**: Passive: +35% damage, -15% health |
| 15 | **Meteor**: Blasts the target area for 300% damage (every 18s) | **Mirror Image**: Passive: +25% dodge | **Soul Siphon**: Passive: +20% life steal |
| 20 | **Arcane Storm**: Fires 8 shots at different foes for 150% each (every 16s) | **Time Stop**: Blasts the target area for 20% damage, stunning for 3s (every 30s) | **Archmage**: Passive: +40% damage, +20% attack speed |

### Pathfinder

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 1 | **Steady Aim**: Passive: +20 range, +8% damage | **Quick Feet**: Passive: +15% speed, +10% dodge | **Hunter's Mark**: Passive: +15% critical hit chance |
| 5 | **Multishot**: Fires 3 shots at different foes for 80% each (every 7s) | **Pinning Arrow**: Hits for 100% damage, stunning for 1.5s (every 8s) | **Eagle Eye**: Passive: +40 range, +3 sight |
| 10 | **Rain of Arrows**: Blasts the target area for 120% damage (every 12s) | **Evasive Roll**: Leaps away when an enemy gets close (every 10s) | **Barbed Tips**: Passive: +20% critical hit chance, +10% damage |
| 15 | **Piercing Shot**: Hits for 350% damage (every 9s) | **Camouflage**: Passive: +25% dodge | **Hawk Strike**: Fires 2 shots at different foes for 150% each (every 6s) |
| 20 | **Arrowstorm**: Fires 10 shots at different foes for 120% each (every 15s) | **Deadly Precision**: Passive: +40% critical hit chance | **Windrunner**: Passive: +30% speed, +20% attack speed |

### Lantern Friar

| Level | Option A | Option B | Option C |
|---|---|---|---|
| 1 | **Gentle Light**: Passive: +20% healing | **Righteous Arm**: Passive: +15% damage | **Blessed Robes**: Passive: +15% magic resist, +10% armor |
| 5 | **Sanctuary**: Allies nearby get 30% less damage taken for 5s (every 20s) | **Lantern Flash**: Strikes everything around it for 30% damage, stunning for 2s (every 14s) | **Prayer of Vigor**: Allies nearby get +25% damage for 8s (every 22s) |
| 10 | **Holy Nova**: Strikes everything around it for 150% damage, healing allies 20 (every 12s) | **Renewal**: Passive: +40% healing | **Consecrate**: Blasts the target area for 60% damage, stunning for 3s (every 15s) |
| 15 | **Divine Intervention**: Fully heals an ally about to fall (every 45s) | **Radiant Shield**: Passive: +20% armor, +20% magic resist | **Beacon of Hope**: Heals hurt allies nearby for 50 (every 15s) |
| 20 | **Miracle**: Heals hurt allies nearby for 140 (every 40s) | **Avatar of Dawn**: Passive: +40% damage, +30% healing, +20% health | **Judgment**: Hits for 500% damage (every 15s) |

## Shops, research and items

There are three shops: the **Blacksmith** (weapons, armor, off-hands), the **Marketplace** (consumables) and the **Magic Store** (rings, up to two per hero). Each shop type has 3 tiers. To put an item on sale you must:

1. Have the shop at that item's tier (tier upgrades are built by peasants and need the matching Keep tier).
2. **Research** the item: pay its research cost and wait **15 + 15 × item tier seconds** (30 / 45 / 60 s). Each shop type researches one item at a time, and research only advances while a finished shop of that type stands.

Heroes buy from their own purses, using gold they earn from kills, bounties and spoils. CHA gives a discount. 40% of each sale goes into the shop's coffer. Heroes buy the best upgrade they can afford for each slot.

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
| Undead | Relentless | Never retreat, march on buildings, and Bonewalkers may reassemble once when destroyed. Graveyards raise waves of dead. |

### Monster base stats

| Monster | Family | Health | Damage | Attack every | Range | Speed | Armor | Magic resist | Magic | Evolves into (level) | Notes |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Gnarling Cutter | gnar | 42 | 6 | 1 s | Melee | 58 | 10% | 0% | No | Gnarling Brute (3) | — |
| Gnarling Slinger | gnar | 30 | 5 | 1.4 s | 110 | 60 | 5% | 0% | No | Gnarling Sharpeye (4) | — |
| Gnarling Hexer | gnar | 36 | 4 | 1.6 s | 90 | 52 | 0% | 30% | Yes | Gnarling Elder Hexer (4) | heals allies for 10 |
| Gnarling Brute | gnar | 110 | 13 | 1.1 s | Melee | 55 | 30% | 0% | No | Gnarling Warchief (6) | — |
| Gnarling Sharpeye | gnar | 60 | 11 | 1.1 s | 150 | 60 | 10% | 5% | No | — | — |
| Gnarling Elder Hexer | gnar | 80 | 8 | 1.4 s | 100 | 52 | 5% | 45% | Yes | — | heals allies for 25 |
| Gnarling Warchief | gnar | 260 | 15 | 1.1 s | Melee | 56 | 30% | 10% | No | — | +25% damage aura for its family |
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
| Grave Knight | bone | 220 | 20 | 1.2 s | Melee | 44 | 55% | 15% | No | — | 50% chance to reassemble |

## Monster stat ranges

Sampled from 1500 freshly spawned level 1 monsters of each kind at the start of a game, using the game's own code. The spread comes from the random level 1 passive skill; loot is randomized between 60% and 140% of base. Monsters spawned by graveyards have **60% of normal health and damage**. Everything also scales up with game time and monster level as described above.

| Monster | Health | Damage per hit | Attacks per second | Range | Move speed | Gold dropped |
|---|---|---|---|---|---|---|
| Gnarling Cutter | 42 – 48 (typical 42–48) | 6 | 1 – 1.11 (typical 1–1.11) | 6 | 58 | 5 – 11 (typical 6–11) |
| Gnarling Slinger | 30 – 35 (typical 30–35) | 5 | 0.71 – 0.79 (typical 0.71–0.79) | 110 | 60 | 4 – 10 (typical 5–9) |
| Gnarling Hexer | 36 – 41 (typical 36–41) | 4 | 0.63 – 0.69 (typical 0.63–0.69) | 90 | 52 | 6 – 14 (typical 7–13) |
| Gnarling Brute | 110 – 126 (typical 110–126) | 13 | 0.91 – 1.01 (typical 0.91–1.01) | 7 | 55 | 11 – 25 (typical 12–24) |
| Gnarling Sharpeye | 60 – 69 (typical 60–69) | 11 | 0.91 – 1.01 (typical 0.91–1.01) | 150 | 60 | 10 – 22 (typical 11–21) |
| Gnarling Elder Hexer | 80 – 92 (typical 80–92) | 8 | 0.71 – 0.79 (typical 0.71–0.79) | 100 | 52 | 12 – 28 (typical 14–26) |
| Gnarling Warchief | 260 – 299 (typical 260–299) | 15 | 0.91 – 1.01 (typical 0.91–1.01) | 8 | 56 | 36 – 84 (typical 41–79) |
| Bog Hulk | 190 | 17 – 19.5 (typical 17–19.5) | 0.71 | 8 | 34 | 18 – 42 (typical 20–39) |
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
| Grave Knight | 220 | 20 – 22.4 (typical 20–22.4) | 0.83 | 8 | 44 | 24 – 56 (typical 27–53) |

## Monster skills

Monsters learn a skill at levels **1, 3, 5 and 7** (one of three options per level, picked at random), as they level up by fighting. Level 1 skills are always passives. Each family shares a skill pool, so every member of the family can roll any of them.

**How monsters use skills:** monsters fire an active skill as soon as its cooldown is ready and its condition is met (a foe in reach for attacks, low health for self-heals and shields, allies nearby for buffs). Stuns do not work on buildings.

\n### Gnarlings\n\nUsed by: Gnarling Cutter, Gnarling Slinger, Gnarling Hexer, Gnarling Brute, Gnarling Sharpeye, Gnarling Elder Hexer, Gnarling Warchief.\n\n| Level | Option A | Option B | Option C |\n|---|---|---|---|\n| 1 | **Dirty Fighter**: Passive: +12% critical hit chance | **Twitchy**: Passive: +10% attack speed | **Scavenger**: Passive: +15% health |\n| 3 | **Pack Tactics**: Allies nearby get +20% damage for 6s (every 15s) | **Sneaky**: Passive: +15% dodge | **Gnarl Grit**: Passive: +10% armor |\n| 5 | **War Drum**: Allies nearby get +30% damage for 8s (every 20s) | **Smoke Bomb**: Strikes everything around it for 20% damage, stunning for 1.5s (every 16s) | **Frenzy**: Passive: +20% attack speed |\n| 7 | **Warlord's Shout**: Allies nearby get +40% damage and 20% less damage taken for 8s (every 25s) | **Bloodfury**: Passive: +20% life steal | **Gang Up**: Blasts the target area for 150% damage (every 10s) |\n\n### Bog Hulks\n\nUsed by: Bog Hulk, Mire Titan.\n\n| Level | Option A | Option B | Option C |\n|---|---|---|---|\n| 1 | **Crushing Weight**: Passive: +15% damage | **Mud Hide**: Passive: +10% armor | **Bog Regrowth**: Passive: +1% health regen per second |\n| 3 | **Swamp Grasp**: Strikes everything around it for 40% damage, stunning for 2s (every 14s) | **Thick Moss**: Passive: +15% magic resist | **Belly Flop**: Strikes everything around it for 140% damage (every 10s) |\n| 5 | **Quagmire**: Blasts the target area for 30% damage, stunning for 2.5s (every 18s) | **Bog Rage**: Passive: +25% damage | **Rotting Spores**: Strikes everything around it for 80% damage (every 8s) |\n| 7 | **Earthquake**: Strikes everything around it for 200% damage, stunning for 1.5s (every 20s) | **Primordial**: Passive: +30% health, +1% health regen per second | **Swallow**: Hits for 400% damage (every 16s) |\n\n### Ash Wraiths\n\nUsed by: Ash Wraith, Ash Revenant.\n\n| Level | Option A | Option B | Option C |\n|---|---|---|---|\n| 1 | **Ashen Heart**: Passive: +12% damage | **Fade**: Passive: +10% dodge | **Chill Aura**: Passive: +10% magic resist, +5% life steal |\n| 3 | **Wail**: Strikes everything around it for 50% damage, stunning for 1.2s (every 15s) | **Ember Volley**: Fires 3 shots at different foes for 80% each (every 9s) | **Drain**: Passive: +20% life steal |\n| 5 | **Cinder Storm**: Blasts the target area for 130% damage (every 12s) | **Phase Shift**: Leaps away when an enemy gets close (every 10s) | **Haunting**: Passive: +20% damage |\n| 7 | **Pyre**: Blasts the target area for 200% damage (every 18s) | **Soul Rend**: Hits for 350% damage (every 14s) | **Wraithform**: Below 40% health, takes 50% less damage for 4s (every 30s) |\n\n### Sewer vermin (rats, roaches, ooze)\n\nUsed by: Sewer Rat, Plague Rat, Rat King, Gutter Roach, Sewer Ooze.\n\n| Level | Option A | Option B | Option C |\n|---|---|---|---|\n| 1 | **Sharp Teeth**: Passive: +15% damage | **Scurry**: Passive: +20% speed | **Diseased Bite**: Passive: +8% life steal |\n| 3 | **Plague Cloud**: Strikes everything around it for 60% damage (every 9s) | **Swarm Call**: Allies nearby get +25% damage for 6s (every 14s) | **Tough Hide**: Passive: +25% health |\n| 5 | **Frenzied Bite**: Passive: +25% attack speed | **Rabid**: Passive: +15% life steal | **Burrow**: Leaps away when an enemy gets close (every 12s) |\n| 7 | **King's Decree**: Allies nearby get +40% damage and 20% less damage taken for 8s (every 22s) | **Pestilence**: Strikes everything around it for 120% damage (every 14s) | **Gnawing Horde**: Fires 4 shots at different foes for 100% each (every 10s) |\n\n### Undead (bonewalkers, archers, ghouls, knights)\n\nUsed by: Bone Archer, Grave Ghoul, Bonewalker, Grave Knight.\n\n| Level | Option A | Option B | Option C |\n|---|---|---|---|\n| 1 | **Heavy Bones**: Passive: +12% damage | **Brittle Armor**: Passive: +10% armor | **Grave Chill**: Passive: +10% magic resist |\n| 3 | **Rattle**: Strikes everything around it for 90% damage (every 9s) | **Marrow Mend**: Below 40% health, heals 30% of max health (every 25s) | **Hollow**: Passive: +15% magic resist |\n| 5 | **Bone Spear**: Fires 2 shots at different foes for 140% each (every 9s) | **Death March**: Passive: +20% speed, +10% damage | **Dread Aura**: Strikes everything around it for 20% damage, stunning for 1.5s (every 16s) |\n| 7 | **Soul Reap**: Hits for 350% damage (every 12s) | **Unholy Bulwark**: Below 40% health, takes 50% less damage for 5s (every 30s) | **Necrotic Wave**: Blasts the target area for 160% damage (every 14s) |\n
## Spawners and lairs

Every spawner releases monsters on a **semi-random timer**: usually 70–170% of its base interval, sometimes (20%) a quick follow-up at 30–60%, and occasionally (15%) a pair at once. Intervals shrink as the game goes on (÷(1 + minutes ÷ 7)). Each spawner keeps at most its cap of monsters at home.

Destroying a spawner pays **spoils** to the heroes who destroyed it, scaling with its health and threat and growing with game time (×(1 + minutes ÷ 30), ±15%). The hero who lands the killing blow keeps about half; other heroes within 220 px split the rest and share some experience. The usual guild tax applies.

| Spawner | Health | Armor | Magic resist | Spawns (weight) | Home cap | Base interval | Spoils at game start |
|---|---|---|---|---|---|---|---|
| Goblin settlement (size 1–5) | 450–1900 | 20% | 0% | Grows with size (see below) | 6–18 | 18 s ÷ 1–2.5 | 100–136 at size 1, more when larger |
| Bog Hulk Mire | 900 | 30% | 10% | Bog Hulk (1) | 3 | 38 s | 211–285 |
| Ash Cairn | 800 | 50% | 20% | Ash Wraith (1) | 3 | 30 s | 184–248 |
| Sewer Grate | Indestructible | 60% | 30% | Sewer Rat (5), Gutter Roach (3), Sewer Ooze (2) | 3 | 28 s | — |
| Heroes' Graveyard | Indestructible | 0% | 0% | Bonewalker (4), Bone Archer (3), Grave Ghoul (3), Grave Knight (1) | 2 + 1 per 5 graves | 65 s | — |
| Old Graveyard | 420 | 30% | 40% | Bonewalker (3), Bone Archer (2), Grave Ghoul (2) | 2 | 50 s | 104–141 |

- **Gnarling settlements grow.** Each of the two goblin settlements starts as a small camp and grows on its own through five sizes, faster as the game goes on (roughly every 5 minutes early, every 2 minutes late). Each size adds huts, health, a larger home garrison, faster spawns and tougher goblin types, so destroy them early:

| Size | Name | Health | Home cap | Spawn speed | Spawns |
|---|---|---|---|---|---|
| 1 | Gnarling Camp | 450 | 6 | ×1 | Cutters, Slingers, Hexers |
| 2 | Gnarling Village | 700 | 9 | ×1.3 | + Brutes |
| 3 | Gnarling Town | 1000 | 12 | ×1.6 | + Sharpeyes; palisade wall |
| 4 | Gnarling Stronghold | 1400 | 15 | ×2 | + Elder Hexers; watchtowers |
| 5 | Gnarling Warcity | 1900 | 18 | ×2.5 | Mostly Brutes, Sharpeyes and Elders |

- **Wilderness lairs** (goblin settlements, Mires, Cairn) also run their family's plan: warbands, hunts and ash storms, starting a few minutes in.
- **Graveyards** raise a wave every 3.5–4.5 minutes (faster later), of 1 to 3 undead depending on game time.

## The town grows

- **Houses** appear on their own every 9–14 seconds while the town is below its target size of 2 + 1.5 × heroes + 1.2 × other finished buildings. Houses are the main source of tax.
- **Sewer grates** open as the town grows: one for every 6 houses. They are **indestructible** town spawners for rats, roaches and ooze, so the only answer is to kill what comes out.

## Death and the Heroes' Graveyard

- After **5 heroes** have died, an indestructible **Heroes' Graveyard** appears at the edge of town and starts raising undead. It lists every fallen hero with their class, level, the day they died and what killed them.
- Each graveyard holds **20** heroes; when it is full, a new one appears for the next death.
- Its spawn cap grows by 1 for every 5 heroes buried.
- A hero carrying an Elixir of Life survives a killing blow once at 50% health.

## Interface

- **Side panel:** select anything to see its details. Heroes have two tabs: **Overview** (health, experience, purse, earnings, kills, current task, thoughts, skills) and **Inventory & stats** (equipment, rings, pack, ability scores with item bonuses, and full combat numbers).
- **Follow-cams:** select a hero and click **Pin camera** to open a small live view of them in the corner of the map (up to 3). Click a view to jump to that hero; click × to close it.
- **Follow:** keeps the main camera centered on the selected hero.
- **Minimap:** click to jump.
- **Sound:** every effect is synthesized live with Web Audio. Toggle it and set the volume in the top bar.
