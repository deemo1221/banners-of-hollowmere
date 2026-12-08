# Hero vs monster duels (version 0.76)

**Setup.** Each of the 13 hero classes fought each of the 31 monster types 1 on 1, at hero levels 1, 5, 10, 15 and 20, 10 times per pairing (20,150 fights in all). Heroes were levelled through the game's own level-up, so they had their usual stat gains, skills and subclass (picked by the normal odds at level 10). Monsters were level 1. Each fight ran until one side died, or for up to 90 seconds.

The matrix was run twice:
- **Early game:** monster strength ×1, as on Hollowmere Vale at the start.
- **Late game:** monster strength ×2, as about 20 minutes into a game. Frostfang and Emberscar add another ×1.25 to ×1.3 on top.

**What this test leaves out.** It measures raw fighting power only:
- Heroes had **no gear and no potions**.
- Heroes **never retreated**, and monsters never fled, regrouped or gave up the chase.
- Each fight was **one hero against one monster**, so there were no allies or monster packs.
- Summoners (Grovekeeper, Gravebinder) **kept their pets and minions**.

Raw results: `hero-vs-monster-0.76-early.jsonl` and `hero-vs-monster-0.76-late.jsonl`, one line per class, level and monster.

## Classes: cost and win rate against all 31 monsters

Win % is the share of all fights won at that level. "Beats" is how many of the 31 monster types the hero beats at least 8 times in 10. Guild costs are for the first guild. Health is with average rolled stats.

### Early game (monsters ×1)

| Class | Hire | Guild (Keep tier) | Health L1 → L20 | Win % L1 / 5 / 10 / 15 / 20 | Beats L1 / 5 / 10 / 20 | Time to win L1 → L20 |
|---|---|---|---|---|---|---|
| Sellsword | 120 | 220 (1) | 176 → 676 | 61 / 75 / 94 / 99 / 100 | 19 / 21 / 29 / 31 | 5.8 s → 3.5 s |
| Pathfinder | 130 | 220 (1) | 103 → 327 | 64 / 72 / 94 / 99 / 100 | 20 / 20 / 29 / 31 | 3.5 s → 1.2 s |
| Thief | 150 | 240 (1) | 114 → 346 | 64 / 81 / 100 / 100 / 100 | 20 / 22 / 31 / 31 | 3.5 s → 1.3 s |
| Stonewarden | 150 | 260 (2) | 227 → 919 | 57 / 69 / 91 / 97 / 99 | 18 / 19 / 28 / 30 | 9.1 s → 6.4 s |
| Grovekeeper | 150 | 260 (2) | 118 → 445 | 65 / 92 / 95 / 100 / 100 | 20 / 28 / 29 / 31 | 4.9 s → 2.3 s |
| Sun Friar | 150 | 280 (2) | 134 → 457 | 62 / 81 / 92 / 95 / 99 | 19 / 24 / 27 / 31 | 13.5 s → 7.2 s |
| Tidecaller | 160 | 280 (2) | 106 → 335 | 64 / 86 / 96 / 100 / 100 | 20 / 26 / 29 / 31 | 5.7 s → 2.3 s |
| Hexwright | 170 | 320 (2) | 79 → 302 | 67 / 86 / 98 / 100 / 100 | 21 / 24 / 30 / 31 | 3.3 s → 1.1 s |
| Deepcaller | 170 | 280 (2) | 205 → 927 | 60 / 75 / 95 / 98 / 100 | 18 / 20 / 29 / 31 | 7.3 s → 4.2 s |
| Gravebinder | 180 | 320 (3) | 92 → 311 | 67 / 97 / 100 / 100 / 100 | 19 / 29 / 31 / 31 | 3.6 s → 1.1 s |
| Pallid Mask | 180 | 340 (3) | 113 → 384 | 62 / 79 / 96 / 100 / 100 | 19 / 24 / 29 / 31 | 3.4 s → 2.1 s |
| Starseer | 190 | 340 (3) | 71 → 308 | 61 / 79 / 98 / 100 / 100 | 18 / 23 / 30 / 31 | 3.6 s → 1.2 s |
| Voidseer | 200 | 320 (2) | 78 → 294 | 59 / 73 / 96 / 99 / 100 | 17 / 20 / 30 / 31 | 3.5 s → 1.3 s |

### Late game (monsters ×2)

| Class | Win % L1 / 5 / 10 / 15 / 20 | Beats L1 / 5 / 10 / 15 / 20 | Fights that ran out the 90 s clock |
|---|---|---|---|
| Sellsword | 36 / 49 / 67 / 85 / 91 | 11 / 14 / 19 / 26 / 28 | 0 |
| Pathfinder | 36 / 53 / 71 / 89 / 93 | 10 / 16 / 20 / 28 / 29 | 0 |
| Thief | 35 / 54 / 83 / 94 / 99 | 10 / 16 / 25 / 28 / 31 | 0 |
| Stonewarden | 31 / 45 / 65 / 80 / 89 | 9 / 14 / 19 / 25 / 27 | 13 |
| Grovekeeper | 41 / 58 / 69 / 87 / 93 | 11 / 17 / 20 / 25 / 29 | 4 |
| Sun Friar | 34 / 48 / 63 / 74 / 87 | 10 / 14 / 19 / 20 / 25 | 149 |
| Tidecaller | 35 / 55 / 65 / 86 / 93 | 10 / 17 / 20 / 24 / 28 | 39 |
| Hexwright | 38 / 56 / 75 / 93 / 98 | 10 / 16 / 21 / 29 / 30 | 0 |
| Deepcaller | 34 / 49 / 69 / 87 / 92 | 10 / 14 / 19 / 25 / 28 | 16 |
| Gravebinder | **55 / 81 / 96 / 98 / 99** | 14 / 23 / 29 / 30 / 31 | 0 |
| Pallid Mask | 35 / 55 / 81 / 92 / 96 | 10 / 16 / 23 / 29 / 29 | 0 |
| Starseer | 31 / 53 / 72 / 94 / 95 | 10 / 16 / 21 / 28 / 29 | 0 |
| Voidseer | 29 / 49 / 70 / 87 / 98 | 8 / 14 / 20 / 26 / 30 | 0 |

## Findings

1. **Gravebinder is clearly the strongest class.** Early on, it beats 29 of 31 monsters by level 5 and all 31 by level 10. Late game, at level 1 it wins 55% of fights, while no other class wins more than 41%. It is also the only class that beats a Frost Giant or Mire Titan at level 5. Its minions take the hits while it attacks from range. It costs 180 to hire and needs a tier 3 Keep, which holds it back somewhat. Even so, it is the stand-out balance issue.
2. **Sun Friar is the weakest late, and it stalls.** At level 15 it beats only 20 of 31 late-game monsters, where most classes beat 25 to 29. Its wins take the longest of any class (13 s at level 1). 149 of its late-game fights ran out the clock, because it heals itself about as fast as it deals damage. The worst cases are the Gnarling Elder Hexer, Rime Specter, Frost Giant and Mire Titan. Tidecaller has a milder form of the same problem (39 timed-out fights).
3. **The tanks have lots of health but lose fights.** Stonewarden and Deepcaller have 2 to 3 times the health of other classes, yet they have among the lowest win rates at level 1 (57% and 60% early). Stonewarden has the lowest late-game rate at level 20 apart from Sun Friar (89%). They survive but deal too little damage to finish a fight. That fits their tank role in a group, but alone they are the weakest damage dealers.
4. **The tier 1 classes are good value.** Sellsword (120) and Pathfinder (130) are the cheapest and perform about the same as the 170–200 gold classes at every level. Thief (150) is the best tier 1 pick. It beats all 31 early monsters by level 10 and 99% of fights late at level 20.
5. **Higher cost doesn't mean a stronger hero.** Voidseer is the most expensive at 200, but at level 1 it has the lowest late-game win rate (29%) and beats the fewest monsters (8). It catches up at level 20. Starseer (190) is similar. Both are fragile casters, with 71 to 78 health at level 1.
6. **Levels matter far more than class.** At any one level, every class except Gravebinder lands within about 10 points of the others. Going from level 1 to level 10 adds about 30 points early and 30 to 50 points late. Level 10, where the subclass kicks in, is the biggest jump: early win rates go from 69–97% at level 5 to 91–100% at level 10.
7. **Subclasses lean on the main stat.** About 70–75% of heroes take the damage subclass for their class, such as Blademaster, Stormcaller, Deadeye or Plaguebringer. The defensive subclasses, such as Bulwark, Runeward and Mountainheart, are rarer.

### Monsters

- **The giants are a cut above everything else.** Late game, only 4 classes beat the Mire Titan and 2 beat the Frost Giant, even at level 20. Early on, the Frost Giant is beaten by only 2 classes at level 10 (Gravebinder and Thief).
- **The Gnarling Elder Hexer is much stronger than its 80 health suggests.** Late game, no class beats it at level 1, and only 9 of 13 do at level 10. Early on, Sun Friar and Tidecaller can't kill it, because it heals faster than they deal damage.
- **The Web Spinner holds back melee heroes.** Early on, 9 classes beat it at level 1 and still only 9 at level 5. The melee classes struggle, and Pallid Mask wins just 1 in 10 at level 5.
- **Grave Knight, Rat King, Magma Fiend, Frost Troll and Warchief are the level 10 checks.** Early on, almost no class beats them at level 1, and all 13 do at level 10. Late game, they need level 15 or more.
- **These monsters lose to any hero early:** sewer rats, roaches, imps, broodlings, cutters, slingers, hexers, ghouls, bone archers, bonewalkers, ash wraiths and rime wisps. All 13 classes beat each of them at level 1. Late game, Ash Wraith, Rime Wisp, Grave Ghoul and Gnarling Sharpeye become level 5 threats.

### What I'd look at

- **Gravebinder:** tone down its minions, for example fewer of them or less minion damage.
- **Sun Friar and Tidecaller:** give them more damage, or reduce self-healing while out of combat, so fights against healers can end.
- **Gnarling Elder Hexer:** reduce its self-healing.
- **Giants:** decide whether Frost Giant and Mire Titan are meant to be beatable by a single hero. Right now they need a group even at level 20.
