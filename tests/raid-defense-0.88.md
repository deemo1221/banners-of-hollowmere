# Raid defense (version 0.88)

**Setup.** `tools/sim/raid-sim.mjs`. A new game on each of the four maps in turn, with a Sellsword Hall, Pathfinder Lodge, Thieves' Guild and Hexwright Spire 170 px from the Keep and 6 heroes of levels 1 to 4. Lairs are removed. The town runs for 30 seconds, then a raid starts 650 px from the Keep at the 5-minute monster strength and marches on the nearest building. Each raid runs until the raiders are dead or for 2 minutes. "Fled" means a hero who was within 600 px of the Keep when the raid started ran from a raider at least once.

| Raid | Fled, 0.87.1 | Fled, 0.88 | Stood and fought, 0.87.1 → 0.88 | Raid wiped out, 0.87.1 → 0.88 |
|---|---|---|---|---|
| Gnarling warband (Warchief + 6) | 77% | 30% | 21% → 69% | 90% → 98% |
| Two Bog Hulks | 64% | 18% | 32% → 76% | 93% → 88% |
| Ember Rift imps (7) | 40% | 8% | 52% → 83% | 100% → 100% |
| Risen dead (3) | 15% | 2% | 59% → 82% | 100% → 100% |

0.87.1: 40 raids per kind. 0.88: 60 raids per kind.

By level in 0.88, heroes of level 1 to 2 still fled the warband 54% of the time and the Bog Hulks 34%. Heroes of level 3 to 4 fled them 14% and 5%.

No hero died in any raid in either build: heroes that got badly hurt fell back to heal.

**Full games.** `tools/sim/game-sim.mjs`, 24 games per build, 15 minutes each, all four maps, four halls and 10 heroes, no player input.

| | 0.87.1 | 0.88 |
|---|---|---|
| Flee events against monsters in town, per game | 53.3 | 4.1 |
| Flee events in the wilds, per game | 35.8 | 30.7 |
| Heroes fallen, per game | 8.9 | 9.3 |
| Keep still standing at 15 min | 13% | 17% |

Hero deaths and the Keep are the same within noise. No script errors.

Raw results: `raid-defense-0.87.1.json`, `raid-defense-0.88.json`.
