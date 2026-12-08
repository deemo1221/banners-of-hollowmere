# Hero deaths test (version 0.73)

**Setup.** Each of the four maps was played 3 times for 20 minutes of game time, with no player input. Every hero guild was placed at the start, so all 13 classes were in play: 2 Sellswords, 2 Pathfinders and 1 of each other class. Every 30 seconds the test refilled any class that had lost heroes, at no cost. For every death the test logged the game time, the hero's class, its level and the monster that killed it.

**Caveat.** The test refilled the roster for free, so it keeps feeding level-1 recruits into late-game monsters. That inflates the late, low-level deaths compared with normal play. Sellswords and Pathfinders had 2 slots each, so their counts are roughly doubled compared with the other classes.

## Totals: 409 deaths over 12 runs

| Map | Deaths per run |
|---|---|
| Hollowmere Vale | 2, 1, 4 |
| Frostfang Reach | 117, 47, 33 |
| Emberscar | 70, 10, 37 |
| Gloomweald | 18, 23, 47 |

## When heroes die

| Game time | Deaths |
|---|---|
| 0–5 min | 25 |
| 5–10 min | 63 |
| 10–15 min | 134 |
| 15–20 min | 187 |

First death in each run (seconds): Vale 396, 551, 278 · Frost 168, 280, 295 · Ember 298, 290, 315 · Gloom 55, 47, 72.

## Who dies

| Class | Deaths | Average level at death |
|---|---|---|
| Sellsword (2 slots) | 59 | 2.4 |
| Voidseer | 49 | 1.8 |
| Starseer | 48 | 1.9 |
| Pathfinder (2 slots) | 42 | 2.6 |
| Hexwright | 36 | 2.1 |
| Pallid Mask | 32 | 3.0 |
| Deepcaller | 28 | 1.9 |
| Stonewarden | 26 | 1.4 |
| Sun Friar | 23 | 2.8 |
| Tidecaller | 19 | 3.0 |
| Grovekeeper | 18 | 3.2 |
| Thief | 17 | 3.3 |
| Gravebinder | 12 | 3.9 |

Level at death: L1 191 · L2 71 · L3 45 · L4 49 · L5 24 · L6 13 · L7 12 · L8 4.

## What kills them

| Monster | Kills |
|---|---|
| Rime Wisp | 145 |
| Ash Wraith | 115 |
| Mire Titan | 40 |
| Bog Hulk | 28 |
| Web Spinner | 17 |
| Frost Troll | 16 |
| Rime Specter | 15 |
| Frost Giant | 9 |
| Others (broodlings, roaches, grave knights, revenants, bone archers, bonewalkers, rats) | 24 |

## Takeaways
- Rime Wisps (Frostfang) and Ash Wraiths (Emberscar) cause 64% of all deaths. They are the clear outliers.
- Deaths climb steeply after 10 minutes on Frost and Ember. Gloomweald kills early: its first deaths come within the first minute or so, from spiders and bog monsters near town.
- Fragile casters (Voidseer, Starseer, Deepcaller) die at about level 2. Gravebinders, Thieves and Grovekeepers survive best.
- Almost half of all deaths are level-1 heroes. New recruits wander into monsters that have outgrown them.

Raw data: one JSON line per run, in hero-deaths-0.73.jsonl.
