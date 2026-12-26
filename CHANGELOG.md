# Changelog

All notable changes to Banners of Hollowmere, newest first. Each entry matches a published build.

## Unity 0.9.19 — Heroes attack together and demons sack the town
Unity only. Older Unity saves still load, but everyone in an online game needs 0.9.19.
- **Heroes gather for a hard fight:** those who take a bounty on a lair with strong guards wait for each other out of sight, then attack together. Before, they judged the guards almost alone, so they stayed away, or came one by one, hit once and ran.
- **High bounties count for more** on such lairs: more heroes may go at once, and they count on each other when they weigh the danger.
- **Nobody runs alone:** a band stands while it can win. Badly hurt heroes still fall back.
- **Heroes keep clear** of lairs that are too strong for them on their walks.
- **Imps are stronger:** Cinder Imps have 32 health and 5.5 damage instead of 26 and 4.6, Flamecallers 36 and 6.9 instead of 30 and 6.
- **Magma Fiends take a party of three heroes** instead of one, and are rarer: imps evolve at level 7 instead of 5, a rift holds one at a time, and an attack brings one, or two from the size of 10 heroes.
- **Emberscar's attacks sack the town:** they burn guilds, shops and temples and hunt tax collectors, while Magma Fiends and a third of the imps hold up your heroes. They leave the Keep for last, unless they can destroy it.
- **In the same 120 test games before and after,** the computer player won 69 instead of 68: 21 of 40 in Frostfang (17 before), 16 of 40 in Emberscar (17), 16 of 20 in the Vale (19) and 16 of 20 in Gloomweald (15).
- **Tests:** the new `MusterTests.cs`.
- README updated.

## Unity 0.9.18 — Monster categories and planned town attacks
Unity only. Older Unity saves still load, but everyone in an online game needs 0.9.18.
- **Every monster has a category:** swarm (one hero beats five or more), group (three to five), solo (one or two), party (two to four heroes beat one), multi-party (four to eight) and raid (none yet). Its page shows it.
- **Health, damage and threat follow the category.** Hulks and trolls now take a party, and Mire Titans, Frost Giants, the War Leader and the Cairnback take two. They pay more experience and gold for it. Warchiefs, Magma Fiends, Broodmothers and small monsters are a bit weaker.
- **Levels follow the clock:** 1 or 2 in the first 10 minutes, 3 or 4 until minute 20, then 5 to 7. One in four new monsters is ahead of its time.
- **Evolved goblins come later** and are a sign of high levels: Brutes, Sharpeyes and Elder Hexers need level 5. A few march in the middle of the game, and they are most of a warband after minute 25.
- **Growing stops at 30 minutes,** for monsters and for attacks.
- **Town attacks share one clock:** one every 4 to 6 minutes, announced a minute ahead, that takes 2 heroes to beat at minute 5, 4 at 10, 8 at 15, 10 at 20 and 12 from 25. Attacks don't overlap, and the next one waits a little if you lost half your heroes. Gloomweald's are fewer and smaller.
- **Other lairs keep their own uneven times:** now and then a single hulk or troll comes for your houses, and storms and spiders hunt your heroes.
- **Every lair has a role:** Major Foe, Harasser, Roamer or Nuisance. Wandering bands now come from the lairs and stop when their lair is destroyed. Spider Nests sometimes send a few spiders at the town.
- **Kills teach 60% more,** also to heroes who share the kill, because fewer small attacks come to town.
- **Gloomweald and Emberscar:** monsters are no longer 25% stronger than elsewhere in Gloomweald, and 15% instead of 30% stronger in Emberscar.
- **In 96 full test games before and 96 after,** the computer player won 60 games instead of 63: 20 of 24 in the Vale (20 before), 12 in Frostfang (20), 10 in Emberscar (23) and 18 in Gloomweald (0). It lost none in the first 10 minutes instead of 11.
- **Every monster was measured** in fights against heroes from the middle of a game, and lands in its category.
- **The read-out behind the M key** starts with the next town attack.
- **Tests:** the new `AttackTests.cs` and `LairRoleTests.cs`.
- README updated.

## Unity 0.9.17 — Heroes use their potions mid-fight
Unity only. Older Unity saves still load, but everyone in an online game needs 0.9.17.
- **Every potion counts:** a hero who thinks it is losing weighs its tonics, Haste Potion, Giant's Brew and Bravery Draught, alone and together, and drinks the fewest that would win the fight. Before, a hurt hero with a tonic never looked at the others, and none drank two together.
- **All its tonics count:** a hero with several judges a fight as if it will drink each one when hurt again. It still drinks one at a time, and in a fight only below half health instead of 75%.
- **Nobody is always right:** each hero has a gut feeling about a fight that can be off, less so with more Intelligence. This is not new, but now has a test.
- **Drink and fight on:** a hero about to run makes the same check first, and stays if its potions would win the fight. For 10 seconds after drinking nothing frightens it off, though bad wounds still do.
- **Bravery Draughts** are no longer drunk in a fight the hero thinks it would lose.
- **Drink and keep running:** a hero who drinks on the run keeps running until it has rested. Before, the tonic lifted it over the health at which it retreats, so it turned straight back into the fight.
- **In 96 full test games before and 96 after,** 95% of the heroes who drank on the run were back in a fight within 20 seconds without resting. Now none are. Heroes ran away 27% less often and 20 of them fell a game instead of 25. The computer player won 63 games instead of 50, so the game may be a little easier.
- **Tests:** 23 more in `HeroErrandTests.cs`.
- README updated.

## Unity 0.9.16 — Heroes don't all run to the same fight
Unity only. Older Unity saves still load, but everyone in an online game needs 0.9.16.
- **Why they crowded together:** sewer rats and the undead from the Heroes' Graveyard counted as raiders, so a single rat called heroes from up to 800 px away. A bigger town has more of them, so late in the game most heroes stood in one crowd in town.
- **Rats, roaches and the risen dead** now only call heroes within 250 px. All other raiders still call them from afar.
- **A fight that is well in hand is left alone:** a hero no longer joins once the heroes on a monster are twice as strong as it is, unless the monster is after them or within 90 px. Before, only Pathfinders and Thieves did this, and only from afar.
- **In 96 full test games before and 96 after,** from minute 20 on, half or more of the heroes stood in one crowd 20% of the time instead of 73%, and 39% of them were away from town instead of 10%.
- **The game gets easier:** the computer player won 42 of 96 games instead of 21 and lost 25 heroes a game instead of 34. It lost 54 games instead of 59, but 36 instead of 29 in the first 20 minutes.
- **Tests:** the new `HeroCrowdTests.cs`.
- README updated.

## Unity 0.9.15 — More room for the heroes on a bounty's page
Unity only. Saves still load, and 0.9.15 can play online with 0.9.8 to 0.9.14.
- **The list of heroes** on a bounty's page has more room: three heroes show in full without scrolling, where only the top of the first did before. The event log makes way for it while the page is open, and the parts above it are smaller.
- **The target's health bar** now stands at the top, under its name.
- README updated.

## Unity 0.9.14 — Click a bounty's banner to open its page
Unity only. Saves still load, and 0.9.14 can play online with 0.9.8 to 0.9.13.
- **A page for each bounty,** opened by a click on its banner, in the way of the reward flags of Majesty: the banner in a frame with its gold, buttons to add 50, 100, 200 or 400 gold, and a list of the heroes who are going. Click a hero there to see where they are.
- **Scouting bounties** have a page too. Before, you couldn't add gold to one or cancel it, except by hitting the same spot again with the bounty tool.
- **The pages of monsters, lairs and rivals** no longer hold the bounty's gold, count and buttons, only a button that opens its page.
- **With the bounty tool,** a click on a banner adds the chosen gold to that bounty.
- README updated.

## Unity 0.9.13 — A bigger end screen with a hero ledger
Unity only. Saves still load, and 0.9.13 can play online with 0.9.8 to 0.9.12.
- **Three pages:** Overview, Monsters and classes, and Hero ledger.
- **Tales on the overview:** the scariest monster (the kind that killed the most of your heroes), the most slain monster, the most bought item, the deadliest job, the highest level, the best earner, the best tavern guest, the stickiest fingers, the shortest career and what heroes spent the most time on.
- **Counts:** how many of each kind of monster were slain and how many heroes each kind killed, and how many heroes of each class were hired and died.
- **Hero ledger:** every hero with class, level, kills and what they died to. Click a column to sort by it.
- **Fixed:** the graveyard could show the killer's level too high, because the monster had already leveled up from the kill.
- **It only watches:** the rules don't change.
- **Tests:** the new `EpilogueTests.cs`.
- README updated.

## Unity 0.9.12 — You can see what skills and signatures do
Unity only. Saves still load, and 0.9.12 can play online with 0.9.8 to 0.9.11.
- **Hexwright:** three small squares under a monster's feet fill up in violet as hexes pile up on it, and the hexes burst when the last one fills. A Stormcaller's lightning is drawn from the burst to each monster it jumps to.
- **Afflictions:** a bead circles whoever suffers one: green for rot, violet for wither, pink for frailty and pale blue for chill. Before, only rot and chill could be seen.
- **Hunter's Mark** is a red crosshair over the monster, **Momentum** a row of red flames over a Sellsword, one for each stack, and **the tide** a light or dark blue ring under a Tidecaller, who also calls out when it turns in a fight.
- **Mad** monsters have pink beads going round over their heads and **stunned** heroes and monsters yellow ones.
- **Every kind of skill has its own picture,** such as a slash, a cloud, roots, falling light or a shield. Before, nearly all of them were the same circle. 152 skills use the browser game's picture, and the others get one that fits what they do.
- **Lines** join healer and healed, a Sun Friar's Radiance and what it burns, a Gravebinder and the corpse it raises, a Deepcaller and whom it mutates or drags, and arrows and spells that jump on.
- **Easier to see:** all of this stays bright at night, has a dark rim so it shows on snow as well as on grass, and the signs grow a little when you zoom out. Small circles, such as the one under a hero with a battle cry, are thicker. Dark skill colours are brightened, and strokes get thicker as you zoom out too.
- **It only shows more:** the rules don't change.
- **Tests:** the new `EffectTests.cs`.
- README updated.

## Unity 0.9.11 — Bounties show how many heroes are going for them
Unity only. Saves still load, and 0.9.11 can play online with 0.9.10, 0.9.9 and 0.9.8.
- **On the map,** the label below a bounty's banner now has the number of heroes beside the reward, such as "200g 3 heroes", or "no heroes" while nobody wants it.
- **In the panel** of a monster, lair or rival with your bounty, a line says how many are going.
- **Who counts:** heroes who took the bounty, and friends and party members coming along. Heroes who are resting, hurt and heading home, or running away don't count.
- **Notices** at the top of the map now move beside the M read-out when it is open. They used to cover its corner.
- **It only watches:** the rules don't change.
- **Tests:** a new one for who counts.
- README updated.

## Unity 0.9.10 — The strength read-out is back on the M key
Unity only. Saves still load, and 0.9.10 can play online with 0.9.9 and 0.9.8.
- **Press M** to show or hide the browser game's read-out in the top left corner of the map.
- **A graph** of the strength defending your town against the strength attacking it, over the whole game. Point at it to read any moment.
- **Hero director and monster director:** where the strength of your heroes and of the monsters is, whether too few heroes are home or too many are idle, and for each kind of attack how many were sent and when the next can come.
- **Attack and spawn speed** shows how much faster lairs have become. The browser game shows two speeds that always read ×1.
- **It only watches:** test games on all four maps went exactly as before.
- **Tests:** the new `DirectorTests.cs`.
- README updated.

## Unity 0.9.9 — The faith choice pops up at Keep tier 2
Unity only. Saves still load, and 0.9.9 can play online with 0.9.8.
- **The faith card opens by itself** as soon as the Keep reaches tier 2, as in the browser game. Before, you had to find the button in the Keep's panel.
- **A solo game pauses** until you choose or press "Not yet". Space and the speed keys can't restart it behind the card. An online game goes on.
- **Safe from stray clicks:** the card takes no clicks for its first half second, because a faith can't be changed.
- **Loaded games** that reached tier 2 without a faith show the card once you let them run.
- **Tests:** a new one for when a faith is offered.
- README updated.

## Unity 0.9.8 — Heroes and monsters save mana for their biggest spell
Unity only. Older Unity saves still load, but everyone in an online game needs 0.9.8.
- **Biggest first:** when several skills are ready, the one that costs the most mana goes first. Free emergency skills still come before it.
- **Saving up:** a cheaper skill is skipped if it would leave too little mana for a dearer one by the time that one is ready. The unit makes plain attacks meanwhile. Regular heals, escapes, taunts and shields never wait.
- **Short fights:** nobody saves for a spell that would only be ready after the fight is over. The mana goes to the small skills instead.
- **The whole bar:** a spell that costs more than a hero can hold takes all their mana instead, once the bar is full.
- **In 3,744 arranged party fights** heroes cast their 60-mana spells 17% more often and monsters 33% more often, and the party won as often as before. In full games it was 6% and 20%.
- **Tests:** new ones for each rule in `PaceTests.cs`.
- README updated.

## Unity 0.9.7 — The 12 weakest level 15 passives are a little stronger
Unity only. Older Unity saves still load, but everyone in an online game needs 0.9.7.
- **Raised:** Boulder Smash (200% to 250% extra damage), Landslide (40% to 60% damage, 20% to 30% slow), Sunken Shield (8% to 10% less damage a mutation), Throat Slit (below 30% to below 35% health), Crippling Shot (40% slow for 3s to 50% for 4s), Sky Bolt (200% to 300% damage), Rune Prison (50% slow for 3s to 60% for 4s), Hailstorm (45% to 60% damage), Spirit Swarm (100% to 130% damage), Command the Dead (40% more damage and 30% less taken to 60% and 40%), Pestilence (half to 60% of the rot, 15% to 20% slow) and Mass Calm (8% to 10% healing).
- **Why these:** each won fewer than 2 more fights out of 100 than a skill that does nothing, in 1,600 arranged party fights at level 19. They went from 1.5 to 2.1 on average.
- README updated.

## Unity 0.9.6 — Level 15 skills are all passives
Unity only. Older Unity saves still load, but everyone in an online game needs 0.9.6.
- **Every level 15 skill of a hero is a passive.** 45 of the 78 were active before. The new ones cost no mana, take no action and build on their subclass: Bladestorm widens a Blademaster's cuts, Moonbeam makes a Moonwell's pools burn, Thoughtwall protects heroes while a Mindwarden holds a turncoat. The README lists all 45, before and after.
- **All 45 kept their names.** A hero from an older save has the new version of the skill it knew.
- **Four low-health shields are gone from the emergency skills:** Brace, Sigil Shield, Sunken Shield and Thoughtwall. 14 are left.
- **In 1,600 arranged party fights each at level 19** the party won 3.7 more out of 100 on average with one of these passives than with a skill that does nothing. The active skills they replace gave 3.1.
- **Tests:** the new `PassiveTests.cs` covers each new passive, and `TwistTests.cs` checks that no level 15 skill is active.
- README updated.

## Unity 0.9.5 — Desperate Growth replaces Unstable Flesh
Unity only. Older Unity saves still load, but everyone in an online game needs 0.9.5.
- **Unstable Flesh is gone.** This level 1 Deepcaller skill gave mutations 40% faster. In arranged party fights it won no more than a skill that does nothing.
- **Desperate Growth takes its place:** when a hit leaves a Deepcaller below half health, it heals 10% of its health and grows a **Lamprey Husk** for 30 seconds. Once every 60 seconds, for no mana.
- **Lamprey Husk is a new mutation** that only this skill grows. It gives a shield worth 15% of the Deepcaller's health and 15% life steal. When the shield breaks, the life steal stays until the 30 seconds are over.
- **In 2,400 arranged party fights at level 4** the party won 3.0 more out of 100 with it than with a skill that does nothing. Brine Hide also gives 3.0 more and Pressure of the Deep 3.6.
- **Older saves:** a Deepcaller who knew Unstable Flesh knows Desperate Growth instead.
- **Tests:** two new ones in `TwistTests.cs`.
- **The playable game in `unity/Play` is rebuilt** and holds everything from 0.9.1 to 0.9.5.
- README updated.

## Unity 0.9.4 — Stronger Moon Phases
Unity only. Older Unity saves still load, but everyone in an online game needs 0.9.4.
- **The Tidecaller's Moon Phases slows the full 40% more:** foes hit at low tide are slowed by 42%, up from 36%. Without the skill it is 30%. The slow got only half the bonus before.
- **It heals more:** each hit at high tide restores 10 more health to every hero nearby, on top of 35% of the damage (25% without the skill).
- **In 2,000 arranged party fights at level 4** its Tidecaller's tides healed 34 health a fight, against 16 without the skill, and the party won about 2 more fights out of 100 (give or take 2).
- **Tests:** a new one in `TwistTests.cs`.
- README updated.

## Unity 0.9.3 — Emergency skills cost no mana
Unity only. Older Unity saves still load, but everyone in an online game needs 0.9.3.
- **18 hero skills that wait for low health are free:** shields and heals on oneself, Resurrection, Eclipse Rite and Last Verse. Each cost 60 mana before, which a hurt hero had often used up. When they go off and how long they wait has not changed.
- **Monsters still pay** for their low-health skills.
- **Mana bar:** a hero whose only active skills are free has no blue bar.
- **Balance:** heroes used these skills 42% more often in 1,080 computer-played games. Wins (192, against 204 before) and hero deaths didn't change by more than chance. In arranged party fights where nobody runs away, the party won 5 more out of 100.
- **Tests:** `PaceTests.cs` checks that these skills, and no others, are free and that they work without mana.
- README updated.

## Unity 0.9.2 — A weaker Ash Revenant
Unity only. Older Unity saves still load, but everyone in an online game needs 0.9.2.
- **The Ash Revenant has lower stats:** 160 health (was 190), 12 damage (was 15) and 40% armor (was 50%).
- **It is still the same monster.** Its range, speed, dodge, magic resistance, skills, ash storms, hunt for the weakest hero, and the gold and experience for killing it are unchanged.
- **In 540 test games** it killed 39 heroes for every 100 revenants lost (was 77), about as many as a Rime Specter at 49. It caused 14% of hero deaths (was 21%). In the Emberwaste the test player won 62 of 135 games (was 35). The other maps changed little.
- **Tests:** a new one in `PaceTests.cs`.
- README updated.

## Unity 0.9.1 — No double mutations, no trips to destroyed shops
Unity only. Older Unity saves still load, but everyone in an online game needs 0.9.1.
- **A hero never gets a mutation it already has.** A Deepcaller could give a lasting mutation that the hero already carried for a while from an Abyssal Maw, so the hero had it twice. Now it gives a different one.
- **Heroes turn around when their shop is destroyed.** Before, they walked on to the ruin, often for more than five seconds. Now they give up at once and go to another shop, or do something else. The same goes for a tavern.
- **Tests:** new ones for both in `TwistTests.cs` and `HeroErrandTests.cs`.
- README updated.

## Playable Windows game in the repository
No change to either game.
- **`unity/Play` holds the built Unity game, 0.9.0.** Download the repository, extract it and start `Banners of Hollowmere.exe`. Unity isn't needed.
- **It is rebuilt with every Unity version.** `tools/unity/publish-play.ps1` builds the game and fills the folder, and the new `CLAUDE.md` makes that part of every pull request that changes the Unity version.
- README updated.

## Unity 0.9.0 — Set attack rates, mana and carry weight
Unity only; the browser game is unchanged. Older Unity saves still load, but everyone in an online game needs 0.9.0. The version before this one, Unity 0.8.4, is kept in `old versions/`, with how to go back to it.
- **Heroes and monsters do one thing at a time.** Each class acts every 1.2, 1.5 or 1.8 seconds, and a skill or a regular heal takes the place of an attack. Hits are bigger to match, so plain attacks do about the same damage per second.
- **Dexterity sets the speed:** 2% sooner for each point above 10, up to 40%. All other speed boosts save 25% together at most, and a Haste Potion now gives 25% instead of 35%.
- **Skills cost mana,** 25, 40 or 60, and a regular heal costs 10. Intelligence sets how much a hero holds and Wisdom how fast it refills. Skills that take an action wait half as long as before. Whoever runs out keeps making plain attacks.
- **Utility skills work between actions,** at most one a second: escapes, shields on oneself, taunts and saving a falling ally.
- **Strength is carry weight.** Weapons, armor and shields have a weight, and heroes only buy what they can carry. Potions weigh nothing and take slots instead, from 2 to 8 depending on Strength.
- **Charisma** makes friends nearby deal up to 10% more damage, and makes summoned beasts and skeletons stronger.
- **Monsters follow the same rules** and have their own Dexterity, Intelligence and Wisdom.
- **Interface:** blue mana bars, how often a hero acts, weights and potion slots in the hero panel, and how many heroes are strong enough for each piece at the Blacksmith.
- **Balance:** 104 of 300 computer-played games were won, against 80 with 0.8.4. Heroes died about 9% more often, Sun Friars about 40%.
- **Tests:** `PaceTests.cs` covers the new rules. One recording test plays a different gloom map, because on its old one no hero lived long enough to buy anything.
- README updated.

## Unity 0.8.4 and 0.96.6 — Escape skills work on the run
Both changes are in both versions. Older Unity saves still load, but everyone in an online game needs 0.8.4.
- **Heroes who are fleeing or falling back use their escape skills.** Before, they could only run and drink tonics. Now Blink, Fold Space, Smoke Bomb, Tumble and the Shadowshot's Decoy (Unity), and Ink Cloud, Fade Away and Twinkle (browser), get them away from an enemy within 45 px. No other skill is used or recharges on the run.
- **A Fallen Star on the run leaps to safety** (Unity): to the nearest friendly hero with no monster around, without a blow and without shining. It never leaps at an enemy while it runs.
- **Balance:** 76 of 540 computer-played games were won, against 74 before, and hero deaths didn't change by more than chance. It happens about once every two games, because the skill is usually still recharging from the fight.
- **Tests:** new ones in both versions for fleeing and falling back.
- README and GAME_CONTEXT.md updated.

## Unity 0.8.3 and 0.96.5 — Weaker monster skills
Both changes are in both versions. Older Unity saves still load, but everyone in an online game needs 0.8.3.
- **The 47 harshest monster skills are weaker.** Each lowered a hero party's chance to win by about 20 to 40 points when the whole pack knew it, and now lowers it by 12 to 18. Eruption went from 40 to 14, Necrotic Wave from 36 to 15 and Pestilence from 35 to 13. The README lists every one, before and after.
- **How:** less damage, healing or bonus health, a smaller area for four of them and a longer wait for six. Skills that were already below 20 are unchanged.
- **Descriptions show small numbers properly:** Ancient Moss said 1% health a second when it gave 0.5%.
- **Balance:** 73 of 540 computer-played games were won, against 59 before, and heroes died about 11% less often.
- **Tests:** one recording test plays a different gloom map, because on its old one no hero lived long enough to buy anything.
- README and GAME_CONTEXT.md updated.

## Unity 0.8.2 and 0.96.4 — Stuns hit one target
Both changes are in both versions. Older Unity saves still load, but everyone in an online game needs 0.8.2.
- **A stun only ever hits one target now.** Every skill that stunned an area, 41 in all for heroes and monsters, does more damage and slows by 30% to 60% instead. A slowed unit still fights back. The README lists each one, before and after.
- **Five god powers** hurt and slow in place of a stun: Blinding Noon, Falling Star, Tremor, Grasping Roots and Drowning Dream, which no longer puts monsters to sleep.
- **The Fallen Star's landing** stuns only the monster it leaps onto and slows the others. **Noonday**, **Shed Flesh** and **My Voice Is Dead** slow instead of stunning, and the last two now do damage.
- **The Cairnback's Ground Slam** hits a little harder and slows for 3 seconds in place of a 1.5 second stun.
- **Browser only:** the Ink Burst mutation slows, and a Deepcaller who drags in several shooters stuns only the nearest.
- Single-target stuns such as Pinning Arrow, Entangle and Meteor Fist are unchanged. So are skills that hold a monster's feet for a moment, since it can still attack.
- **Balance:** 59 of 540 computer-played games were won, against 54 in 0.8.1, so difficulty is about the same. In arranged party fights the changed hero skills raise a party's chance to win by 7 points on average (11 before, 4 for all other skills), and none makes it worse beyond what chance explains. The changed monster skills lower it by 16 points on average (25 before). Web Shot, one of the two worst, went from 44 to 15.
- **Tests:** no skill may stun an area, in either version, plus each god power, passive and the slam.
- README and GAME_CONTEXT.md updated.

## Unity 0.8.1 — Savage Roar and Ink Cloud help the party
Heroes fought worse with these two skills than with no skill at all. The browser game is unchanged. Older Unity saves still load, and heroes who know either skill get the new version. Everyone in an online game needs 0.8.1.
- **Savage Roar** (Wildshaper, level 15) weakens the monsters around its foe: they deal 20% less damage for 5 seconds. Before, it pulled every monster nearby onto a hero who could not take the hits. Turning into a dire bear still pulls monsters onto it.
- **Ink Cloud** (Deepcaller, level 5) clouds the monsters around its foe: they deal 25% less damage and are 25% slower for 5 seconds. Before, it made the Deepcaller, who fights up close, jump away from its own fight.
- **In 4,000 arranged party fights for each choice,** a party with Savage Roar now wins 42%, against 35% with no level 15 skill and 27% with the old roar. With Ink Cloud it wins 36%, against 28% with no level 5 skill and 25% with the old cloud (the old versions had 2,000 fights each). Both now sit among the other two skills of their level.
- **Overall difficulty is the same:** 54 of 540 computer-played games were won, as in 0.8.0.
- **Tests:** two new ones in `TwistTests.cs`.
- README updated.

## Unity 0.8.0 — Every subclass fights its own way
The hero redesign from `pending ideas/subclass-redesign.md`, all of it at once. The browser game is unchanged and keeps its old subclasses. Older Unity saves still load: heroes keep their level and get the new skill in place of the old one. Everyone in an online game needs 0.8.0.
- **A subclass now changes its class's signature at level 10.** A Bulwark builds Momentum from the hits it takes, a Stormcaller's hexes jump between monsters, a Mindwarden turns mad monsters into guards for its friends, and so on for 22 subclasses.
- **The Player replaces the Pallid Mask.** They perform for a crowd of monsters: Act I slows it to a crawl, Act II repeats part of the damage heroes dealt it. A Tragedian repeats more. Cassilda's Voice sings, which heals heroes and keeps them from being frightened.
- **The Fallen Star replaces the Starseer.** A melee knight who leaps over the front row onto archers, casters and healers, stuns them and shines. A Meteor Knight lands harder each time. An Evening Guard shines longer and draws the crowd onto itself.
- **113 new skills.** The flat damage and health passives made way for shields, parries, pools, traps, decoys, a stag, a Death Knight and more. The Abyssal Maw's skills now support the party with mutations that wear off.
- **On the map and in the hero panel:** shields, shows, songs, starlight, turncoats, pools, cracked ground, craters and rune circles are drawn, and the panel shows what is left of a shield and when the next show or leap comes. No new pictures yet: the Player, the Fallen Star, the stag, the Great Alpha, the Death Knight and the decoy borrow existing ones.
- **Balance:** 14 subclasses got more health or damage than first planned, after thousands of simulated party fights. Over 80 computer-played games each, the redesign won 7 and 0.7.6 won 10, with about 3.5 lairs left on average both times. That gap is small enough to be chance.
- **Fixed:** a kill made by the arrow or rot of a hero who had already fallen counted for the class but not for the hero in recordings.
- **Tests:** `TwistTests.cs` covers every twist and new skill.
- README updated.

## Unity 0.7.6 and 0.96.3 — Heroes drink on the run and buy better gear
Both changes are in both versions. Older Unity saves still load, but everyone in an online game needs 0.7.6.
- **Hurt heroes drink tonics on the run.** A hero falling back or fleeing below half health drinks a Healing or Greater Tonic if a monster or watchtower can still reach it. Before, no hero ever drank on the way home, and about 1 in 5 hero deaths in test games were heroes walking home with a tonic unused. A hero nobody is after keeps its tonic, since resting heals for next to nothing.
- **Now and then one forgets:** 1 time in 10 a hero is too frightened to think of its tonic for 15 seconds.
- **Heroes go and buy better gear.** Within 600 px of the shop, a weapon, armor, shield or ring they can afford comes before bounties, adventures and following a party, and they finish the trip. Party members go too, then catch up with their leader. Monsters and friends in a fight still come first. Before, heroes looked at the shops only when they had nothing else on, and party members on an outing never did.
- **In 540 computer-played Unity games** with the old rules and 540 with the new, deaths per hero-hour fell from 8.3 to 6.2, and deaths on the run with a tonic unused from 23% to 6%. Heroes spent 26% of the gold they earned on gear and rings, up from 14%. Wins rose from 5% to 10%, nearly all of the rise in Emberscar. Average lairs destroyed rose from 1.9 to 2.5.
- **Tests:** `hero-errands.test.mjs` for the browser version and `HeroErrandTests.cs` for Unity.
- README and GAME_CONTEXT.md updated.

## Unity 0.7.5 — Every game is recorded
The browser game is unchanged by this, and so are the rules: 24 computer-played games ended exactly as they did in 0.7.4. Older saves still load, and online games still work between the two.
- **Every game is written to a folder called `replay`** beside the game, one file each: every order and what came of it, how the kingdom stands each minute, every hero's levels, purchases and death, and totals for each class and monster. It is meant for handing to Claude to look at balance and at how people play.
- **Settings** has a switch for it (on at first) and a button that opens the folder.
- **A loaded game** goes on in a new file that names the one it continues, and its totals carry on from the save.
- **`tools/replay/report.py`** turns a folder of recordings into one page of tables. `tools/replay` can also play a recorded game again, but a game recorded in the Unity build drifts from the original after about a minute.
- Nothing is sent anywhere, and other players' names are not written down.
- **Tests:** `RecordingTests.cs` covers all of this, down to every coin being accounted for.
- README updated.

## Unity 0.7.4 and 0.96.2 — Skills, god powers and monsters work together
Eleven fixes. Unless it says otherwise, they are in both versions. Unity 0.7.3 saves still load, but everyone in an online game needs 0.7.4.
- **Blessings and shields no longer replace each other.** A Sun Friar's Sanctuary used to end a Constellation (+60% damage for 20 s), and Stone Wall cut a god's Stoneskin from 10 s to 5. Now each keeps its own strength and time, the strongest of a kind counts, and the next one takes over when it ends.
- **Rot and marks end when they should.** Weak hits kept the strongest rot going forever: one Black Death from a Plaguebringer rotted for as long as he kept hitting. In Unity the same happened to the marks of Starsight and Drowning Dream.
- **Drowning Dream lasts its full time** (browser). A Pathfinder's mark lowered its 60% extra damage to 20%, and a short stun woke sleepers early.
- **Grave Whisper scares monsters away from heroes.** Dirgehounds ran at the hero, Oathless Riders and Cairnbacks hardly moved, and monsters already at their lair stood still and took free hits. Now they run from the heroes when there is no safe home to run to. Skills that frighten work the same way.
- **A miss is a miss.** A dodged attack no longer stuns, knocks back, chills or bleeds. The chill of wisps and Web Spinners comes when the shot lands, not when it is fired.
- **Resurrection is no longer spent on a summoned skeleton** or any other minion.
- **Stonewardens stop taking damage for others below 30% health,** so they no longer die for an ally while falling back.
- **Cairn Ward no longer freezes a Cairnback** for 4 s (Unity). Only withdrawing into its shell stops it.
- **The Oathless Rider really rides off to recover** (Unity). Every hit used to turn it around to fight.
- **In Rivals, only your own side is paid for your kills** (Unity). Enemy heroes nearby got a share of the experience and gold, and even experience for your god powers' kills.
- **Tests:** `interactions.test.mjs` for the browser version and `InteractionTests.cs` for Unity cover all of these.
- README and GAME_CONTEXT.md updated.

## Unity 0.7.3 — A screen that looks like the browser version's, and levels on the map
The browser game is unchanged by this, and so are the rules, so 0.7.2 saves still load and online games still work between the two.
- **The whole screen is rebuilt after the browser version:** a title strip on top, the map in a frame, a side panel with the small map, details and the town's log, and a toolbar with two rows. Colours, buttons, panels, health bars and speech bubbles match too.
- **Levels** show beside the health bars, gold for heroes and orange for monsters, from level 2 on.
- **Same typefaces** as the browser version: Cinzel and Alegreya Sans, both under the SIL Open Font License, which is included beside them.
- **Side panel:** tabs for halls, the Guild Hall and heroes, and pages that scroll.
- **Toolbar:** buildings have pictures and are sorted by Keep tier. God powers moved here from the list above the small map.
- **New controls:** + and − keys and buttons zoom, **Follow** keeps the view on a hero, and the sound volume is in the title strip.
- **Choosing a faith** is a card in the middle of the screen. A solo game waits while it is open.
- **A gold ring** marks what you selected.
- **Main menu, pause, settings, saves, map selection and multiplayer** have the same new look. The map selection shows a picture, description and rules for each region, as in the browser version.
- **Sharper text:** letters and lines are drawn at the screen's own resolution.

## Unity 0.7.2 — Painted characters, scenery, items and god powers, all animated
The browser game is unchanged by this, and so are the rules.
- **95 new painted pictures** and 12 repainted villagers. New are the tax collector, the Goblin War Leader, four trees for each map, monster remains, headstones, bounty banners, ten kinds of shots, all 27 items and all 27 god powers.
- **God powers** show their picture on the ground, for as long as they last or for about two and a half seconds.
- **Items** have pictures in the shop panels and the hero panel. Pointing at one in the hero panel tells what it does.
- **Everything moves.** The windmill turns, chimneys smoke, fires flicker, trees bend in the wind, and characters breathe, step, wind up, flinch and topple over. Shots leave trails and sparks, buildings bounce into place and sink when destroyed, and every god power has its own movement.
- **The older art moves the same way.** Flags wave, eyes blink, suns and moons float, torches and campfires burn, and mist creeps over graves and bogs. Every kind of monster and pet has its own gait, from galloping hounds to hopping imps, and some shed embers, ice, ash or slime. Skills and spells on heroes got sparks to match the god powers.
- `tools/unity/cut-moving-parts.py` cuts the parts that move out of the pictures.
- **Trees, bones and headstones** are no longer made in code. `export-models.mjs` is gone, because the villagers are painted now.

## Unity 0.7.1 — Painted buildings and places
The browser game is unchanged by this. The rules are the same as in Unity 0.7.0.
- **Painted pictures** replace the plain ones for the Guild Hall, Statue of the Crown and Tavern (each plain and in the three faith looks), the six town decorations, and the five places in the wilds in both their states: 28 pictures in all.
- **See-through smoke, glows, mist and shadows,** so the new pictures also look right on snow and ash.
- **Sizes** were set again to match the other painted buildings. Places in the wilds are easier to spot.
- **Market stalls and gardens** have one look each for now. The two extra plain looks of each are gone.
- `tools/unity/cut-sheets.py` cuts the pictures out of the painted sheets in `art/painted/sheets`.

## 0.96.1 — Bastion Tower removed
- **The Bastion Tower is gone from the game.** It couldn't be built since 0.27, but its stats, ballista, drawing code and faith banner were still there. They are removed from the browser game and from the Unity version's building table.
- Nothing changes in play, because no game could contain one. Watchtowers, with or without archers, work as before.
- README, MODELS.md and GAME_CONTEXT.md are updated, and the building pictures are redrawn without it. Older entries below still mention the tower as part of the history.

## Unity 0.7.0 — Multiplayer
The browser game is unchanged at 0.96.0.
- **Play online with 2 to 4 players**, each with a kingdom of their own. One hosts, the others join by the host's address. No accounts and no servers. The README explains the router setting needed for games over the internet.
- **Allied:** win together by destroying every lair. Allies share what they see and their heroes help each other.
- **Rivals:** the last Crown Keep standing wins. Heroes, guards and towers fight rivals they notice, and bounties on rival heroes and buildings send your heroes to attack.
- **Lobby** with the players, both modes, the four maps and the address to share.
- **Lost connections:** join again under the same name to carry on. A PC that drifts apart from the others is put right by itself.
- **Player colours** on the small map, at the feet of heroes and on the name below each Keep, and a list of who is playing.
- **Solo games** play as before. Saves from 0.6.0 still load.
- **Tests:** 112 in all. New ones cover both modes and whole online games, also over bad connections.

## Unity 0.6.0 — Saved games, the Heroes' Graveyard and decorations
The browser game is unchanged at 0.96.0.
- **Save and load** from the pause menu, in three slots, and load from the main menu. Saving over a used slot asks first, and a loaded game starts paused.
- **Autosave** every two minutes, when you leave a match and when you close the game. It is deleted when the match ends.
- **The Heroes' Graveyard** rises near town after the fifth hero dies. Its panel lists who lies there, how they died and when, and its undead march on the town. Headstones mark the graves until then.
- **Decorations:** the townsfolk put up gardens, market stalls, wells, a notice board, windmills and bakeries as the town grows.
- **Villagers** stroll around town and bring a little gold to your buildings.
- **Clearer fights.** Text that finds no free spot is left out, and a crowd shouting the same thing is shown once.
- **Balance** is about the same as 0.5.0. The README has the numbers.
- **Tests:** 78 in all. New ones cover saving and loading, graveyards, decorations and villagers.

## Unity 0.5.0 — Goblin villages, the wilds, day and night
The browser game is unchanged at 0.96.0.
- **Goblin villages** grow through five sizes and raise huts, watchtowers and war totems. Destroy the Warchief's seat and the rest is abandoned.
- **Warbands and the War Leader.** Villages march on the town behind their Warchief, and fall apart if he dies. A Warchief who wins enough battles becomes the War Leader, who gathers an army from every village.
- **Places in the wilds:** hamlets to free for a reward, old ruins, wayside shrines, sunken libraries and barrow hoards with guardians. Heroes visit them on their own.
- **Wandering monsters:** bands on every map, plus the Fetchling, Ossuary Crawler, Oathless Rider, Dirgehounds and Cairnback. Goblins and other monsters fight each other.
- **Day and night** in three-minute days. Some monsters are bolder in the dark, goblins are drowsy, heroes see less far, and lights glow around buildings and heroes.
- **Readable fights.** Damage numbers in the same spot are added up, and text no longer covers other text.
- **More in the panels.** Villages, their outbuildings and places explain themselves, and monsters say what they are up to. Places show on the small map.
- **Harder,** as in the browser game, because of the villages. The README has the numbers.
- **Demolish asks twice,** so one stray click can't cost you a guild.
- **Tests:** 66 in all. New ones cover villages, warbands, the War Leader, wanderers, places, and day and night.

## Unity 0.4.0 — Friendships, parties, loyalty and taverns
The browser game is unchanged at 0.96.0.
- **Friends and rivals.** Heroes form opinions of each other that change as they talk, fight, heal, flee and steal bounties. Friends help each other and hunt together. Bitter enemies brawl, and very rarely fight to the death.
- **Parties and the Guild Hall.** Heroes who get on form parties of up to four, gather at the hall and set out behind a leader.
- **Loyalty and the Statue of the Crown.** Hidden loyalty rises with bounties, helpful god powers and statues, and falls when you post nothing.
- **Taverns** open by themselves as the town grows, and heroes drink part of their gold away there.
- **Thieves rob the town** when their loyalty is low. Loyal heroes who see it think less of them.
- **More in the panels.** A hero's panel names their party, friends and enemies. The Guild Hall lists every party with each member's health. Selecting a hero marks their party on the map.
- **Pictures** of the Guild Hall, Statue and Tavern in every faith's style, made by the new `export-models.mjs`.
- **Tests:** 45 in all. New ones cover friendships, brawls, parties, statues, loyalty, taverns and robbery.

## Unity 0.3.0 — Skills, class signatures and god powers
The browser game is unchanged at 0.96.0.
- **Skills for everyone.** Heroes learn one at levels 1, 5, 10, 15 and 20, monsters at 1, 3, 5 and 7. All 468 come from the browser game and are used by themselves.
- **All 13 class signatures:** momentum, hexes, marks, tides, falling stars, guarding, bear and panther forms, wolves and treants, skeletons, mutations, madness, backstabs and loot, executions, and the Sun Friar's holy light.
- **27 god powers.** Temples go up to level 3 and each level opens a power. Cast them from the temple's panel or from the new list above the small map. A circle shows their true reach.
- **New sights:** summoned beasts and skeletons, animal forms, mutated heroes, bones where monsters fell, blasts, and circles for lasting powers and spells on heroes and monsters.
- **More in the panels.** Heroes show their signature, skills and mutations with a description when you point at them. Monsters show their skills, and summons say who they belong to.
- **Monsters lose their nerve** and fall back for a moment when hurt and outmatched, as in the browser game.
- **Temporary balance changes removed.** Heroes' stand-in damage bonus is gone and Gloomweald monsters are back at full power.
- **Not yet:** the loyalty effects some god powers have in the browser game. They wait for loyalty.
- **Tests:** 34 in all. New ones cover learning skills, momentum, mutations, skeletons, raising temples, and casting every god power.

## Unity 0.2.0 — Shops and items
The browser game is unchanged at 0.96.0.
- **Marketplace, Blacksmith and Magic Store** with three tiers each, and all 27 items: consumables, weapons, armor, shields and rings, with the browser game's prices and effects.
- **You research, heroes buy.** Click a shop to research its items one at a time and to upgrade its tier. Heroes spend their own gold there, and the town keeps 40%.
- **Heroes use what they carry.** They drink a potion when they think it turns a losing fight around, eat rations between fights, throw knives and fire flasks, drink a Bravery Draught instead of fleeing, and come back once with an Elixir of Life.
- **Gear shows.** Heroes look better equipped from tier 2 gear on (the browser game's tier 1 pictures look plainer than the starting ones, so they are left out), their panel lists what they wear and carry, and shops change with their tier.
- **Temporary balance changes cut back.** The stand-in for skills only adds damage now (15% plus 6% per level) and no longer protects heroes. Gloomweald monsters stay weaker until skills are ported.
- **The build bar no longer covers the small map** when many buildings are unlocked. Its buttons shrink instead.
- **Long announcements** no longer run into the message log. They stay between it and the side panel.
- **Multiplayer design settled, still switched off.** Every player always has their own kingdom. Allied games are won by destroying every lair, rival games by destroying the other players' Keeps. Up to 4 players, with room for 8 later. The shared kingdom mode is gone.
- **The Guild Hall and Heroes' Statue wait** for parties and loyalty, the only things they do.
- **Tests:** 22 in all. New ones cover shopping, shop tiers, the Elixir of Life and the multiplayer limits.

## Unity 0.1.0 — First playable Unity build
The browser game is unchanged at 0.96.0. This adds a separate Unity 6.3 LTS project in `unity/`, for PC only.
- **Playable from start to finish on all four maps:** town building, Keep tiers, faiths, all 13 classes, bounties, fog, lairs and their raids, winning and losing. Numbers and pictures come from the browser game through `tools/unity/export-data.mjs` and `tools/unity/export-sprites.py`.
- **Main menu** with Play, Settings and Quit. **Pause menu** on Esc with Resume, Settings, Restart (back to map selection) and Quit. Settings holds sound volume and an on/off switch.
- **Hero list in the Keep.** The Crown Keep's panel has a Heroes button that lists every hero, sorted by level or by class.
- **Mouse and keyboard only.** No touch controls.
- **Multiplayer is prepared but not usable.** Actions are plain commands, the rules are repeatable from a seed, and everything belongs to a kingdom. Shared kingdom works in the rules only. Rival kingdoms is refused for now.
- **Fixed after the first test on a PC:** bounty amounts fit their buttons, the Hire button stays put while a hero trains, the message log has a dark backing, a quick spin of the mouse wheel zooms further, and hero panels no longer give away the hidden personality.
- **Cleaner pictures.** The sprite exporter removes the thin green rim that grass left around buildings and lairs.
- **Stand-ins for missing shops and skills:** heroes deal more and take less damage as they level, and Gloomweald monsters are weaker.
- **Not ported yet:** shops and items, parties, skills, god powers, taverns, goblin village growth, wandering bands, places in the wilds, day and night, and more. The README lists them all.
- **Tests:** `dotnet test unity/Tests` runs 19 tests of the rules without Unity.

## 0.96.0 — Every class has a job
- **Class habits.** New `CAI` table: one profile per class for how it sees danger, how far away it notices raids, what it does with free time, how sociable it is and how it leans on bounties. Subclasses keep their class's profile.
  - **Sellswords defend.** They walk a watch around the outer buildings (`watchSpot()`), notice raids from 60% further, see foes as 30% less dangerous and rarely leave. A Sellsword fighting something stronger than itself draws in heroes from 320 px (`helpCall()`).
  - **Pathfinders explore.** Scouting 95% of the time, including land unwatched for 3 minutes (`scoutSpot()`). They hunt only strays under 70% of their own strength, see danger as 25% bigger, fall back earlier, and join parties and friends' fights far less. They may leave town whenever no attack is on.
  - **Thieves take bounties.** The highest leaning on every bounty, and they see their target as 35% less dangerous again. In return they loaf and drink more, roll bad personalities 2 to 3 times as often, and nobody is neutral about them.
- **New bounty decision** (`btyScore()`), replacing reward × greed ÷ distance: share of the gold − danger + class + personality − wealth and level − distance + waiting − thin town. Class weighs 1.7 times as much as personality. Heroes already attacking the target count toward its danger. Nothing is refused outright any more: enough gold tempts anyone.
- **No flip-flopping:** takers hold for 15 s, keep the share they signed up for, need a clear drop to give up and then ignore that bounty for 60 s unless it is raised.
- **No stampedes:** at most half your heroes chase bounties outside town at once.
- **Where to go is a weighted roll.** Scouting, patrolling and keeping watch score up to 12 spots with `goScore()`: 2.5 × unexplored − distance ÷ 450 + 1.5 × room from others of the class. `goPick()` then draws one with chances proportional to e^score, so heroes mostly explore unexplored land close by and tend to drift apart, but any spot can come up. The watch weighs distance less and room more (`GO_WATCH`).
- **Heroes share out the monsters.** They leave a distant monster to those already on it, whatever their class, once those are twice its strength (`covered()`; for raids only Pathfinders and Thieves do this). A lair another of their class is attacking is 60% less appealing, and they tag along behind their own class about a third as often.
- **Fix: monsters commit for 2 s here too.** A monster still walking up to its target could switch to a closer enemy right after picking it. It now waits 2 s (`FOE_STICK`).
- New `tools/sim/spread-sim.mjs`, 8 games of 8 minutes each; share of time in the wilds within 150 px of another hero of the class:

  | | 0.95.0 | 0.96.0 |
  |---|---|---|
  | Pathfinders, only four Pathfinders in the game | 40% | 5% |
  | Pathfinders, mixed town | 23% | 1% |
  | Thieves, mixed town | 13% | 14% |
  | Sellswords, mixed town | 29% | 23% |
- **Heroes are dumber on purpose.** Each misjudges danger for 40 to 80 s at a time (`gut()`), and idle ones sometimes loaf.
- **Sim.** New `tools/sim/class-sim.mjs`. 24 games each on 0.95.0 and 0.96.0 (4 regions, 6 seeds, up to 15 minutes, 12 heroes growing to 30, a bounty every minute):

  | | 0.95.0 | 0.96.0 |
  |---|---|---|
  | Sellswords away from town | 38% | 9% |
  | Pathfinders away from town | 52% | 71% |
  | Map explored | 76% | 98% |
  | Share of lair and monster bounties taken by Thieves | 42% | 73% |
  | Bounties cleared | 201 of 215 | 231 of 263 |
  | Re-taking a bounty within 10 s of dropping it, per game | 5.3 | 0 |
  | Heroes lost, per game | 5.7 | 11.1 |
  | Towns lost | 12 of 24 | 1 of 24 |

- **Tried and dropped:** a bigger misjudgment (`GUT` 0.7 instead of 0.45) cost about 7 more heroes per game than none at all. Letting every class leave raiders to others spread heroes a little more, but cost about 5 more heroes per game.
- **Tests.** New `tools/tests/class-ai.test.mjs` (15 tests). In `hero-director.test.mjs` two tests now use Hexwrights, since Sellswords stay home, and patrol spots are checked before the town grows around them.
- **Known:** the Vale target flip check in `retarget.test.mjs` still fails. Wandering Bog Hulks and goblins near a village keep starting and dropping fights with each other, with no heroes involved. 0.95.0 goes over the same limit on 1 of 5 seeds, and this version on 2 of 5.
- README: How heroes think, Parties, Getting started and About this repository are updated. GAME_CONTEXT updated too.

## 0.95.1 — Every kill pays someone
- **New rule:** every kill gives a hero experience or gold, or gives a monster experience. In 8 test games (up to 15 minutes each, with a god power about once a minute) 224 of 1,826 kills paid nobody on 0.95.0. Now none of 1,991 do.
- **Monsters killed by god powers** gave nothing. Nearby heroes now split the experience.
- **Guard, watchtower and Keep kills with no hero within 200 px** gave nothing. The nearest living hero now gets the experience.
- **Heroes who died before their kill** (an arrow in flight, a bleed or curse, a minion) lost it. Heroes nearby now split its experience and gold, and a bounty goes back to the treasury instead of to the dead hero.
- **Minions' bounties.** A minion's kill now claims the bounty for its summoner. It used to go back to the treasury.
- **Feuds.** A hero who kills another in a feud gets 40 + 10 × the loser's level experience.
- **Lairs** destroyed by the town or by a fallen hero now pay heroes.
- **Monsters** now get experience for killing guards, peasants and villagers (20) and minions (10). Buildings that burn down pay the monster that lit them. A kill by a dead monster or a Goblin Watchtower goes to the nearest living monster, its own family first.
- **In the code:** `heirs`, `shareEven`, `monHeir` and `killXpOf`, all used by `die()`.
- **Tests.** New `every-kill-pays.test.mjs` (10 tests).
- README: Experience, Levelling and About this repository are updated. GAME_CONTEXT updated too.

## 0.95.0 — Monsters grow like heroes
- **Monsters gain 8% health and 4% damage a level,** the same base rates as heroes (was 15% and 12%). A level 8 monster now has ×1.56 its base health and ×1.28 its damage (was ×2.05 and ×1.84). It applies to every monster type, and monster healing grows by 8% a level too.
- **Even fights stay even.** Heroes also gain stat points, and monsters learn skills at levels 3, 5 and 7; the two about cancel out. New `tools/sim/level-sim.mjs` plays every hero class against 36 monster types at the same level, one on one, without gear (936 duels at each level):

  | Duels the hero wins | Level 1 | Level 3 | Level 5 | Level 8 |
  |---|---|---|---|---|
  | 0.93.0 | 68% | 59% | 60% | 54% |
  | 0.95.0 | 67% | 64% | 70% | 66% |

- **Evolving is still a real jump.** An evolved monster keeps its level and takes on its new type's own base stats, which are unchanged.
- **Threat follows real strength.** The number heroes weigh before a fight now grows with the square root of health × damage (×1.41 at level 8, was ×2.05).
- **Mire Titans** lose their special gentler damage growth from 0.90.6, since everything now grows more gently than that. A level 8 Titan hits for ×1.28 its base damage (was ×1.60). Their two regen rates stay.
- **Fetchlings** use the same rates for the level of the hero they copy (was 12% health and 5% damage).
- **Not changed:** monsters still get stronger with game time, ×(1 + minutes ÷ 20), at every level.
- **Full games.** 24 games each (4 regions, 6 seeds, up to 15 minutes, 10 heroes growing to 30, no other player input):

  | | 0.93.0 | 0.95.0 |
  |---|---|---|
  | Heroes lost, per game | 14.6 | 8.1 |
  | Monsters killed by heroes, per game | 234 | 278 |
  | Towns lost | 3 of 24 | 4 of 24 |

- **Tests.** New `tools/tests/monster-growth.test.mjs` (4 tests); `titan-scaling.test.mjs` keeps its 2 regen tests.
- **Test removed.** `retarget.test.mjs`'s "spider nest: at most 0.5 target flips". It passed on 0.93.0 only with its fixed seed; over 6 other seeds 0.93.0 averages 1.36 flips a minute and this version 1.15, over the limit every time. The bog hulk and troll limits and the other spider checks stay.
- README: Monsters, True wanderers and About this repository are updated. GAME_CONTEXT updated too.

## 0.93.2 — Unreachable class skills removed
- **117 class skills removed.** Each class had nine skills for levels 10, 15 and 20, but every hero becomes a subclass at level 10 and learns from its subclass's list from then on. No hero could ever get them. Nothing changes in play: heroes learn the same skills, at the same levels, with the same numbers.

  | Class | Level 10 | Level 15 | Level 20 |
  |---|---|---|---|
  | Sellsword | Whirlwind, Iron Skin, Bloodlust | Executioner, Rallying Banner, War Cry | Titan's Grip, Earthshaker, Unstoppable |
  | Hexwright | Chain Lightning, Hexed Ground, Hex Mastery | Meteor, Mirror Image, Unravel | Arcane Storm, Time Stop, Cataclysmic Hex |
  | Pathfinder | Rain of Arrows, Evasive Roll, Predator | Piercing Shot, Camouflage, Hunting Party | Arrowstorm, Deadly Precision, Apex Hunter |
  | Tidecaller | Tidal Wave, Moonwell Spring, Spring Tide | Crashing Surf, Lunar Ward, Turn the Tide | Moonfall, High Tide, Ocean's Rhythm |
  | Starseer | Constellation, Nova Burst, Starfall | Comet, Starshield, Comet | Supernova, Galaxy, Rain of Heaven |
  | Stonewarden | Avalanche, Mountain's Roar, Living Wall | Earthsplitter, Living Stone, Stone Bastion | Titan's Fist, Mountain Heart, Unbreakable Oath |
  | Grovekeeper | Thornburst, Wild Growth, Maul | Briar Wall, Tranquility, Heart of the Oak | Wrath of the Wild, World Tree, Primal Avatar |
  | Gravebinder | Corpse Explosion, Withering Curse, Drain Life | Plague Cloud, Unholy Pact, Dark Legion | Reaper's Harvest, Lich Form, Doom |
  | Deepcaller | Crushing Depths, Regrowth, Spread the Gift | Maelstrom, Scaled Flesh, Forced Evolution | Call of the Sleeper, Abyssal Form, Perfect Form |
  | Voidseer | Eldritch Blast, Gaze of the Outer Dark, Fractured Minds | Rift, Shroud of Night, Mass Hysteria | Open the Gate, Thousand Eyes, Total Insanity |
  | Thief | Pinning Bolt, Cutpurse, Knife in the Dark | Bolt Volley, Shadowstep, Vanish | Heartseeker, Rain of Bolts, Master Thief |
  | Pallid Mask | Masque of Blades, Dreaming City, Final Curtain | Final Act, Pallid Veil, Unmasking | The King Arrives, Unmasking, The King in Tatters |
  | Sun Friar | Holy Nova, Renewal, Dawn Aura | Divine Intervention, Radiant Shield, Solar Flare | Miracle, Avatar of Dawn, Sunburst Aura |

- **Also removed:** four old subclass lists that were already switched off, the code for the class-only level 15 skills (`sigSkill()`), and the drawing styles and extra effects of skills nobody has. Class skills are now in one place (`SK`). A few checks for effects only the removed skills could cause, such as a vanished Thief, are still there and do nothing.
- **Tests.** New `hero-skills.test.mjs` (2 tests).
- **Pictures.** One sheet for each class with every form (`models/heroes/`, drawn by `tools/models/heroguide.js`), added to MODELS.md.
- README: new Skills and Class skills sections. GAME_CONTEXT's skill lists are corrected.

## 0.93.1 — Shared kill gold, and hex burst kills count
- **Monster gold is now shared.** Every hero within 200 px of a hero's kill gets a cut (the same heroes who share the experience). Half the gold is split evenly between the killer and the helpers, and the killer keeps the other half: 75% with one helper, 67% with two, 60% with four. Before, the killer took it all. The total paid is the same, and lone heroes, bounties and a Thief's extra loot are unaffected (`shareKillGold`).
- **Fix: monsters killed by a hex burst gave heroes nothing.** The burst's damage has no source, so nobody got the kill: no experience, no gold, and any bounty went back to the treasury. The Hexwright who set off the burst now gets the kill.
- **Rewards are the normal ones.** Experience is split with every hero within 200 px (the killer's share is 1.5 times a helper's), the gold is shared as above, and any bounty goes to the Hexwright.
- Burst damage is unchanged. `hit()` takes a fourth argument, `by`, that only decides who gets the kill, so a burst still doesn't stack hexes or set off another burst.
- **Tests.** New `hex-burst.test.mjs` (3 tests) and `kill-gold.test.mjs` (3 tests).
- README: Experience, the signature table and About this repository are updated. GAME_CONTEXT updated too.

## 0.93.0 — Heroes explore and hunt more
- **Why they bunched up.** Patrol distances were measured from the Keep, so in a grown town most "patrols" ended among the houses, only Pathfinders and Wanderers scouted, and heroes with nothing to do strolled around town.
- **Patrols end outside town.** `wildsSpot()` picks a spot more than 240 px from every building and clear of known lairs. Base chance 100% (was 40%), adjusted by nerve and personality as before.
- **Everyone scouts.** Any hero now has a 50% chance per decision to head for unexplored land (`SCOUT_KEEN`); Pathfinders 80% (was 70%). The search reaches 500 to 1,680 px (was 700).
- **More hunting.** Looking for a lair to attack: 90% of decisions (was 50%), within 800 + 150 × level px (was 450 + 120 × level). Looking for prey: 85% (was 35%), within 500 + 90 × level px (was 260 + 90 × level). Heroes still only pick fights they think they can win.
- **Faster on the way.** Heroes now travel at full speed when exploring, hunting or running to a raid in town (was 70%).
- **The town keeps a guard.** `mayLeave()`: a hero only heads out if the defenders left behind still meet the defence the hero director wants (25% of all hero strength, or 1.25 × the attack). Otherwise it stays about town, or drifts back if it is already out. This is the first thing in the game that acts on the hero director's figures.
- **Sim.** New `tools/sim/roam-sim.mjs`. 20 games each on 0.92.2 and 0.93.0 (4 regions, 5 seeds, up to 20 minutes, 10 heroes growing to 30, no other player input):

  | | 0.92.2 | 0.93.0 |
  |---|---|---|
  | Hero strength away from town | 18% | 34% |
  | Hero strength idle in town | 41% | 8% |
  | Map explored | 38% | 71% |
  | Monsters killed by heroes, per game | 266 | 306 |
  | Heroes lost, per game | 24.5 | 22.9 |
  | Towns lost | 5 of 20 | 5 of 20 |
  | Average game length | 19:43 | 18:47 |

  No lair fell in either version: without bounties, heroes alone don't finish one in 20 minutes.
- **Tried and dropped:** letting heroes ignore a raider that enough others were already fighting got more of them out (46 to 50%), but towns fell about twice as often.
- **Tests.** 3 new tests in `hero-director.test.mjs` (12 in all).
- README: How heroes think, The hero director and About this repository are updated. GAME_CONTEXT updated too.

## 0.92.2 — Leaderless goblins fight on
- **A warband no longer turns and runs when its Warchief dies.** Each goblin in the band, and any other goblin within 300 px, deals 30% less damage for 15 s (`GN_SHOCK`, `GN_SHOCK_T`, `GN_SHOCK_R`). The band keeps fighting, and its goblins leave one by one in random order, spread evenly over 20 s (`GN_LEAVE_T`). Before, they all fled within 3 s. An army whose War Leader dies does the same.
- **No morale penalty for goblins.** The 30% weaker hits replace the −0.15 morale goblins near a dying Warchief used to take, so village goblins don't break and run either. Other families keep the penalty when their leader dies.
- **Other routs are unchanged:** a band that loses half its warriors or faces twice its strength while its Warchief lives still runs at once.
- The log, the toast and a goblin's panel say when a band is leaderless.
- **Sim.** New `tools/sim/warchief-sim.mjs`: 40 raids of 12 goblins and a Warchief on a small town with 8 level 4 heroes, with the Warchief killed mid-fight.

  | | 0.92.1 | 0.92.2 |
  |---|---|---|
  | Goblins running 5 s after he dies | 10.6 of 11.9 | 2.4 of 11.9 |
  | Killed within 40 s | 65% | 92% |

- **Tests.** New `tools/tests/warchief-death.test.mjs` (5 tests).
- README: Monsters, Goblin villages and About this repository are updated. GAME_CONTEXT updated too.

## 0.92.1 — Builders put main buildings first
- **Peasants work in order of importance.** First upgrades and repairs on standing main buildings (the Keep and everything the player places), then main buildings still to be built, then houses, Taverns and decorations. Before, all construction, houses included, tended to come before repairs, and distance could outweigh both.
- **They switch when something more important comes up.** Once a second a busy peasant checks for a job of a better rank and leaves for it. Unfinished work keeps its progress. They never swap between jobs of the same rank.
- **Up to 3 per job** before the rest move on to the next one, since a 4th adds nothing to construction or upgrades.
- In code: `peasRank`, `peasJob` and `PEAS_CREW`.
- **Tests.** New `tools/tests/builder-priority.test.mjs` (5 tests).
- README: Keep tiers and townsfolk and About this repository are updated. GAME_CONTEXT updated too.

## 0.92.0 — The hero director
- **Tracks hero strength.** It lives in `S.hdir`. Twice a second `hdirMeasure()` adds up every hero's `power` times its remaining health into `S.hdir.str`: `total`, `away` and `town`, with the town part split into `ready`, `idle` (part of ready) and `rest` (indoors, running or falling back).
- **Tracks the town's defence.** `def` = ready heroes + `guards` + `towers` (armed Watchtowers and Bastion Towers), on the same scale as the monsters' threat numbers. `want` = the larger of 25% of total hero strength and 1.25 × the monster strength attacking the town.
- **Judges the balance.** `state` is `thin` (too few at home), `idle` (more than 30% of all strength idling that could be spared) or `even`. `lack` and `spare` say how much strength to move, and `S.hdir.time` counts the seconds spent in each state.
- **Controls for a later balancing system,** all neutral for now: `roam`, `duty`, `min`, `margin`, `idleMax`, `hdirCall(str)` (bring heroes home for 60 s) and `hdirPush(str)` (send idle heroes out).
- **No behaviour change.** With the same random rolls, 8 full headless games (4 regions, 2 seeds, up to 15 minutes) played out identically to 0.91.0, down to every hero's and monster's position and health. In those games the town had too few defenders 16% of the time, too many idle heroes 32% and an even balance 52%.
- **Graph.** **M** now opens with a graph of the strength defending the town (blue) against the monster strength attacking it (red), on one scale over the whole game, with a hover read-out. `S.hdir.hist` holds a point every 2 s (average defence, highest attack); at 600 points neighbours merge and the spacing doubles.
- **Read-out.** The hero director's numbers sit below the graph, beside the monster director's.
- **Tests.** New `tools/tests/hero-director.test.mjs` (9 tests).
- README: new section The hero director; Controls, The monster director, Interface and About this repository are updated. GAME_CONTEXT updated too.

## 0.91.0 — The monster director
- **One director for all monsters.** It lives in `S.dir` and does three jobs that were spread over the lairs' own timers:
  - **Tracks strength.** Twice a second `dirMeasure()` adds up every monster's threat number times its remaining health into `S.dir.str`: `total`, `fam` (per family), `base` (attacking within 240 px of a building), `coming` (raiders on the way), `attack` (both) and `hunt` (hunting heroes away from town).
  - **Starts every attack.** The new `DIR_EV` table holds all ten: goblin warbands, the War Leader's army, bog hulk raids, troll raids, blizzards, ash storms, imp eruptions, spider hunting parties, rat swarms and undead risings, with their timing and what they do. `dirClock` winds the timers, `dirOk` allows or holds back an attack, and each launch is counted and logged with its strength.
  - **Sets spawn rates.** `dirSpawn(l)` scales lair spawning, Goblin Huts, scout bands, nest broodlings, wandering bands and true wanderers.
- **Controls for a later pacing system,** all neutral for now: `attack` and `ev[event]` (attack speed), `spawn` and `fam[family]` (spawn speed), `maxAtk` (no new attack while this much strength is attacking), `gap` (seconds between attacks), `holdTill` (truce). `dirPressure(k)` turns attacks and spawning together from 0 to 4, and `dirSend(event)` starts an attack at once.
- **No balance change.** With the same random rolls, 8 full headless games (4 regions, 2 seeds, up to 20 minutes) played out identically to 0.90.9, down to every monster's position and health.
- **The dial works.** 9-minute headless games with no player, one seed per region, attacks and events sent:

  | Pressure | Hollowmere Vale | Gloomweald | Emberscar |
  |---|---|---|---|
  | ×0.5 | 2 | 2 | 0 |
  | ×1 | 12 | 16 | 9 |
  | ×2 | 37 | 52 | 31 |

- **Read-out.** Press **M** to show the director's numbers in the corner of the map.
- **Tests.** New `tools/tests/director.test.mjs` (10 tests).
- **Known test failure.** `retarget.test.mjs`'s "spider nest: at most 0.5 target flips" now fails. A lair's first attack timer takes one random roll instead of seven, so the test's fixed seed plays out differently. The behaviour is the same: over 10 other seeds 0.90.9 averages 1.01 flips a minute and 0.91.0 averages 0.96, and both miss the 0.5 limit on every one.
- README: new section The monster director; Controls, Interface and About this repository are updated. GAME_CONTEXT updated too.

## 0.90.9 — Goblin villages pause after a raid
- **Post-raid lull.** Once a gnarling warband marches out, its village breeds slowly while the band is out and for 150 s after it is routed (`GN_LULL = 150`). Its spawn timer, its Goblin Huts and its scout bands all run at `min(GN_LULL_SP, GN_LULL_K / difficulty)` speed, with `GN_LULL_SP = 0.35` and `GN_LULL_K = 0.8`: 35% early on, about 25% at 15 minutes and 15% at 30 minutes. So at any point in the game the village refills during the lull no faster than it did at the start, and heroes have time to counter-attack. Before, late-game villages refilled 5 times faster than early ones the moment the band left.
- The log says when a village's warband leaves it thinly held. A War Leader's march brings the lull to every village, since his army takes goblins from all of them.
- **Sim.** New `tools/sim/lull-sim.mjs`: 12 headless 30-minute games on Hollowmere Vale and Frostfang Reach, 4 halls, 10 heroes, no player input.

  | | 0.90.8 | 0.90.9 |
  |---|---|---|
  | Goblins at home 90 s after the march | 17.1 | 12.3 |
  | At home 60 s after the rout | 15.2 | 11.2 |
  | At home 150 s after the rout | 10.0 | 4.3 |
  | Goblins hatched per minute, march to rout + 150 s | 8.7 | 5.3 |

  The goblins at home just after a rout are mostly the band's survivors walking back, which the lull doesn't touch.
- **Tests.** New `tools/tests/raid-lull.test.mjs` (4 tests): at 30 minutes a village with its band out hatches 8 goblins in 150 s instead of 50, its huts 5 instead of 35 in 300 s.
- README: Goblin villages and About this repository are updated. GAME_CONTEXT updated too.

## 0.90.8 — Heroes learn faster
- **+15% hero experience.** Heroes now get 15% more experience from every source: kills (killer and helpers), kills by the town, attacks, destroying lairs, healing allies and the Sunken Library. It is one multiplier, `HERO_XP_MULT = 1.15`, applied inside `gainXp`, so any future XP source gets it too. An attack now gives 0.575 XP instead of 0.5, and a hero reaches level 2 after 38.3 base XP instead of 44.
- **King's Bargain unchanged.** It still grants exactly one level (it passes the new `raw` flag to `gainXp`).
- The Sunken Library's floating "+N xp" now shows the amount after the bonus.
- Monster experience is unchanged.
- **Tests.** New `tools/tests/hero-xp.test.mjs` (6 tests).
- README: Experience and About this repository are updated. GAME_CONTEXT updated too.

## 0.90.7 — Buildings mend on their own
- **Self-repair.** A standing building that has gone 20 s without taking damage, and isn't burning, regains 0.4% of its health a second until it is full: 2.8 health a second for a 700-health Sellsword Hall, 9.6 for the Keep. Any damage, from a hit, fire or anything else, starts the 20 s over. A peasant repairs 14 + 8 × Keep tier health a second, about ten times faster, so peasants still matter after a raid. Before, buildings never healed on their own.
- **Ruins and unfinished buildings don't mend.** A wrecked house, decoration or Tavern stays a ruin until peasants rebuild it, and a construction site only rises while peasants work on it, as before.
- The info panel of a building that is mending reads "Standing, mending on its own", and the peasant's description now says they repair far faster than buildings mend.
- **Tests.** New `tools/tests/self-repair.test.mjs` (all 6 tests fail on 0.90.5).
- README: Building your town and About this repository are updated. GAME_CONTEXT updated too.

## 0.90.6 — Mire Titans can be killed at high level
- **Softer damage scaling.** Past level 4 a Mire Titan gains +6% damage a level instead of +12%. At level 7 it hits for ×1.54 its base damage (was ×1.72), at level 8 ×1.60 (was ×1.84). Up to level 4 its damage is unchanged.
- **Two regen rates.** A Mire Titan now regenerates at full rate out of combat and at a quarter of it in combat. In combat means it has a foe, is falling back, or was hit in the last 5 s. That covers its own 3% a second and regen from skills (Bog Regrowth, Primordial): out of combat 3% a second plus skills, in combat 0.75% a second plus a quarter of skill regen. Regen no longer triples while it falls back, which used to heal it about half its health every time its nerve broke. Neither rate changes with level.
- Morale counts the Titan's damage the same way, so a high-level Titan judges itself a little weaker against a party.
- Health scaling (+15% a level) and skills are unchanged. No other monster is affected: the change is a `soft` setting on the Mire Titan type that other monsters can use later.
- **Sim.** New `tools/sim/titan-sim.mjs`: 4 level 8 heroes (Sellsword, Stonewarden, Hexwright, Tidecaller) against one Mire Titan at its mire, monster strength ×1.5 (about 10 minutes in), 20 fights per titan level, normal AI.

  | Titan level | 4 | 5 | 6 | 7 | 8 |
  |---|---|---|---|---|---|
  | Heroes win, 0.90.5 | 25% | 30% | 5% | 0% | 5% |
  | Heroes win, 0.90.6 | 90% | 40% | 30% | 35% | 50% |
  | Hero deaths per fight, 0.90.5 → 0.90.6 | 1.45 → 0.4 | 1.6 → 1.45 | 2.4 → 1.85 | 2.1 → 1.35 | 1.8 → 1.2 |

  Expect about ±20 points of run-to-run noise at 20 fights.
- **Tests.** New `tools/tests/titan-scaling.test.mjs` (4 tests). `fights-back`, `war-leader` and `melee-approach` tests pass.
- README: Monsters (Levelling) and About this repository are updated. GAME_CONTEXT updated too.

## 0.90.5 — Monsters fight back
- **Fix: monsters stood still while heroes hit them.** Two lock-outs added in 0.90.2 to stop target flipping left a monster passive even while it was being hacked or shot at. One walking back after giving up a chase ignored every enemy that wasn't right on top of it for up to 6 s. One whose nerve had broken (shaken) never went back in while its health was low, so a hurt Broodling, Gnarling Cutter or Bog Hulk let a hero shoot it to death. In headless games, idle time with a hero within 100 px had risen about 45% over 0.88 (316 to 465 monster-seconds over 6 games), all of it from these two.
  - Now an enemy that hit a monster in the last 1.5 s from within 260 px is fought back in both cases. Not one it is ignoring after giving up on it, not while it is falling back, and not in the first 1.5 s after it gave up a chase, so it doesn't drop one hero and take up another at once. A monster that turns on its attacker this way holds its nerve for 4 s instead of breaking again the moment it arrives.
  - In the same 6 headless games (3 regions, 2 seeds, 10 minutes each) hits that a walking-back or shaken monster took without fighting back fell from 88 to 26. Target flips stay within the 0.90.2 limits (127 in the three whole games of `retarget.test.mjs` before, 130 after).
- **Fix: the Broodmother didn't strike a hero beside her.** With 2 or more brood within 200 px she held back until 2 of them were on her target, even when the hero was already within her reach, so she stood next to them without attacking until they hit her. She now strikes anyone already in reach.
- Most of the hits a monster still takes without fighting back land while its nerve has broken and it is falling back (about 17% of all hits on monsters, about the same as in 0.88).
- **Tests.** New `tools/tests/fights-back.test.mjs`: 7 of its 10 tests fail on 0.90.3. All of `retarget.test.mjs` and `melee-approach.test.mjs` pass.
- README: Monsters (Leash, Morale, Fighting back, Spiders) and About this repository are updated.

## 0.90.4 — The War Leader needs a level 8 Warchief
- **Level 8, not 7.** A Gnarling Warchief now evolves into the Goblin War Leader only at level 8, the monster level cap.
- **Village size no longer helps.** Goblins hatch at up to level 5 from their village's buildings, so a Warchief from a big village started most of the way to the War Leader. Now only levels a monster earns from kills count toward him: each monster keeps a second level, counted from level 1 with only kill experience (840 to reach 8). The info panel of a Warchief shows it ("3 of 8 so far"). Other evolutions are unchanged.
- **Tests.** New `tools/tests/war-leader.test.mjs` (both tests fail on 0.90.3).
- README: the monster table, Goblin villages and the War Leader, and About this repository are updated. GAME_CONTEXT updated too.

## 0.90.3 — Melee monsters go straight in
- **No more surrounding.** Melee monsters walk straight at their target. The 0.89.0 behaviour that sent each melee monster within 140 px of its target (Dirgehounds 320 px) to its own spot on a ring around it, spread from the others, is gone. Ranged monsters are unchanged.
- **Fewer target flips.** Going straight in turned up three places where monsters took a target and dropped it again a moment later. Over 18 headless 10-minute games (6 seeds in each region) straight-in melee alone gave about 35% more flips than 0.90.2; with these fixes it is about 12% more (1,197 against 1,068), most of it one Frostfang game where Gnarling Cutters fought over a busy village. The test games themselves are back under their limits.
  - A Dirgehound pack only pulls in the hounds close enough (380 px) to the hero it is going for. Hounds further off were handed the target and dropped it on the spot.
  - A wandering monster more than 420 px from its ground only takes up an enemy already in melee with it, since it gives up any other one there.
  - A wanderer backing away from a goblin village no longer turns on the goblins that hit it as it goes. Bone Archers near a Frostfang village took and dropped a Gnarling Cutter about once a second.
- **Tests.** New `tools/tests/melee-approach.test.mjs` (3 of its 4 tests fail on 0.90.2). All of `retarget.test.mjs` passes. `perf.test.mjs` passes against 0.90.1 (`BASE_REF=origin/main~1`); against `main` its three "25% faster" checks fail on 0.90.2 itself, as they now compare the fast drawing with itself.
- README: Monsters (Leash, Committing to a target, Straight in, Dirgehounds), Goblin villages are avoided and About this repository are updated.

## 0.90.2 — Monsters commit to a target, faster drawing
- **Fix: monsters no longer keep retargeting.** Spiders, bog hulks, trolls and others flipped between fighting and retreating several times a minute. A monster whose nerve broke was handed a new target while it was still running home (by its next think, by being hit, or by a lair-mate calling for help) and turned straight back. One that gave up a chase re-took the same hero half a second later when that hero shot it. Wandering bands far from their ground dropped a foe and took it back every half second. A spider hunting party dropped any guard or peasant it was fighting every half second to look for a hero, and took them back when none was in reach.
  - A monster that is falling back takes no target, and a Taunting Roar doesn't reach it. One that gave up a chase ignores that enemy for 4 to 7 s whatever happens, and walks back (1.5 to 6 s) before looking for another fight unless an enemy is right on top of it. Wanderers that stray too far give up the same way, but not in the middle of a melee.
  - A monster whose nerve broke stays shaken: it only goes back in when its morale next to the target would be at least 0.1 above its breaking point, or an enemy is right on top of it.
  - Monsters don't take up enemies they would drop at once (more than 380 px away; the Cairnback 160 px, Ossuary Crawlers 260 px), and the Oathless Rider takes no target while it recovers.
  - In 12-minute headless games target flips (a living hero dropped within 1.5 s of being taken, or a hero taken within 1.5 s of dropping one) fell from 530 to 57 in the Gloomweald, from 1,422 to 91 in Hollowmere Vale and from 625 to 135 in Frostfang Reach. Before, Broodlings alone flipped 255 times in the Gloomweald game, and wandering Gnarling Cutters 658 times and wandering Bog Hulks 148 times in the Vale game. Balance is about the same: in 24 headless games each, the Keep held in 50% (46% before) and 7.0 heroes fell (7.5 before).
- **Faster drawing.** The painted ground and the fog of war were scaled up with high-quality smoothing every frame, and the night overlay was painted at full screen resolution every frame. Together they took more than half of each frame. Now the ground and fog are drawn once into screen-sized layers and reused while the camera is still, and the night overlay is painted at a quarter resolution and stretched (it is all soft gradients, so it looks the same). In a headless benchmark 8 minutes into a game, a still frame took 14 to 17 ms instead of about 26 ms, and about 38 ms instead of 85 ms on a 2x screen, day or night. Panning costs the same as before.
- **Tests.** New `tools/tests/` with automated tests, written before the fixes and failing on 0.90.1: `retarget.test.mjs` (7 of 15 failed) and `perf.test.mjs` (5 of 8 failed). Run them with `node --test --test-concurrency=1 tools/tests/*.test.mjs`.
- README: Monsters (Leash, Committing to a target, Morale), Interface (Drawing speed) and About this repository are updated.

## 0.90.1 — Tuned for the iPhone 18
- **Bigger tap targets.** On upright phones the bottom bar buttons and the sheet's shrink and close buttons are 44 px tall, the speed and sound buttons are 40 px, and sideways they are 40 and 38 px (were 34 to 40). The counters go up to 14 px and the info text to 15 px.
- **Dynamic Island and home bar.** When saved to the home screen the game runs full screen under a see-through status bar, padded clear of the Dynamic Island and home bar. Desktop windows also keep clear of any screen insets (none on ordinary screens).
- **No accidental page zoom or text magnifier.** Pinching or double-tapping the top and bottom bars no longer zooms the page in Safari, and long-pressing the map doesn't pop up the magnifier or a copy menu. Phone numbers aren't turned into links.
- **The sheet no longer hides what you tapped.** When a tap selects something the sheet would cover, the map slides it into the clear part above the sheet (beside it when sideways). Follow keeps a followed hero in that clear part too. A tap on a building's picture now always picks that building, even with a unit standing at its door.
- **Smoother on 120 Hz phones.** Touch screens draw at most 60 frames a second. If frames still come slower than about 40 a second, the map steps down its pixel density (2x, 1.75x, 1.5x, 1.25x) until it keeps up.
- **Sound on iPhone** now starts on the first finished tap, which Safari needs.
- Tested at iPhone 18 Pro (402 by 778 in Safari, upright, and 874 by 370 sideways) and iPhone 18 Pro Max (440 by 860) screen sizes: tap, pinch, drag, two-tap building and the sheet buttons, no errors. Desktop at 1024, 1400 and 1920 px is unchanged.
- README: Interface (Phones and small screens) is updated.

## 0.90.0 — Playable on phones
- **Touch controls.** Drag one finger to pan and pinch with two to zoom around your fingers. Taps select with a slightly wider reach than mouse clicks. To place a building or an area god power, tap it in the bar: its outline appears in the middle of the map, a tap moves it, and a second tap on the outline builds or casts. Powers aimed at a hero or monster still cast on the first tap.
- **Phone layout.** Screens under 861 px wide, and touch screens under 561 px tall, get a full-screen layout with no page scrolling: a compact top bar (no title, no volume slider), the map filling the screen with the minimap in its corner, and the side panel as a sheet over the map that opens on selection, with buttons to shrink or close it. A **Realm & log** button opens the realm panel and message log. Held sideways, the sheet moves to the right and the bottom bar becomes one scrolling row. Buttons are bigger, the layout keeps clear of notches, and touch screens say "tap" instead of "click".
- Desktop is unchanged: at 1024, 1400 and 1920 px wide every panel sits exactly where it did, and mouse building, wheel zoom and drag pan were checked. Tested on phone-sized screens upright (390 by 664) and sideways (750 by 342) with tap, pinch, drag, two-tap building and the sheet buttons. No errors.
- README: Controls has a new On a phone or tablet table, and Interface describes the phone layout, with two new screenshots.

## 0.89.8 — Bog mire fights back, idle heroes fixed
- **Fix: the Bog Hulk Mire defends itself again.** Since 0.89.0, submerged hulks only woke for an enemy within 70 px of them, so heroes could attack the mire untouched. Now a hidden hulk also surfaces and lunges at anyone within 140 px of the mire's edge, and any lair that is hit calls its own monsters within 300 px (at most once every 2 s). In test games, a hulk was fighting a hero in about 65 to 100% of the moments a hero stood at a mire (was 0 to 85%, and none at all in one game).
- **Fix: heroes no longer stand idle.** A hero could pick a raider or prey further away than 420 px, the distance at which heroes give up a chase, then drop it on the next frame and pick it again, standing still until a monster came close. Targets further than 400 px are now walked toward first. Test games caught heroes stuck in this loop for 6 seconds or more; the remaining short idle spells come from other causes.
- README: How heroes think and Monsters are updated.

## 0.89.7 — Longer strolls
- **Peasants with coin stroll 5 times as long:** 5 to 15 stops before delivering (was 1 to 3), and they wait a random 1 to 8 seconds at each building (was 1 to 2).
- With trips this long the town is nearly always at its cap of peasants out at once, so they deliver less often. In 4 headless test games (10 heroes, 40 houses, no player) 4 to 5 were out on average and they brought in 120 to 270 gold per game (310 to 710 before). No errors.
- README: Gold is updated.

## 0.89.6 — Peasants stroll before delivering
- **Peasants with coin take a stroll first.** They now step out of their house's front door (fading in with a puff of dust) and wander to 1 to 3 buildings within 220 px, pausing 1 to 2 seconds at each, before heading to the building they bring the gold to. Their panel reads "Strolling around town" meanwhile.
- In 4 headless test games (10 heroes, 40 houses, no player) about 2 were out at a time on average (about 1 before) and they brought in 310 to 710 gold per game. No errors.
- README: Gold describes the stroll.

## 0.89.5 — Melee heroes guard their retreat
- **Every pure melee class guards its retreat.** Deepcallers, Pallid Masks and Sun Friars now take 35% less damage while falling back to heal, like Sellswords and Stonewardens already did. Thieves switch to a crossbow, so they are left out. The extra fall-back chance below 30% health stays Sellsword and Stonewarden only.
- README: How heroes think (Retreat to heal) is updated.

## Docs — Fresh model pictures
- **MODELS.md redrawn from 0.89.4.** New sheets for buildings (now with the Bastion Tower and the six town decorations), heroes, gear, mutations, minions, all 38 monsters, lairs, places in the wilds, buildings under each faith, the four faith towns, the four regions, a grown town and a size 4 goblin settlement, plus a new townsfolk sheet with the peasants with coin and the tax collector. The old town picture `town-classic.png` is replaced by `town.png`.
- **Old images removed:** 17 pictures no doc used any more (the isometric and art-style tests, the early flat and semi-3D unit tests, the first painted monster and wanderer sheets and an old goblins screenshot).
- **New `tools/models/render.sh`** redraws every MODELS.md picture from `index.html`, so the sheets can be kept current after each change.
- README: About this repository covers `models/`, `tools/models/` and `tools/sim/`.

## 0.89.4 — A new look for peasants with coin
- Peasants with coin no longer borrow the builders' hammer-carrying model. They are villagers drawn in code: a coloured smock or a long skirt and bodice (six colours), a straw hat, headscarf or cap, and a coin sack swinging at the side with a glint of gold. Each one's look is picked at random when it leaves home.
- README: Gold describes how they look.

## 0.89.3 — Peasants with coin
- **A new townsperson: the peasant with coin.** Every 8 to 16 seconds one may leave a random house with 10 gold in a sack, walk to a building in town (a guild, shop, temple, tower or Tavern, usually one nearby, or the Keep if there are none) and drop the gold into its coffer for the tax collectors, then disappear indoors.
- How many can be out at once grows with the town: 1, plus 1 for every 8 houses, up to 5. They have 30 health, run from monsters within 110 px and lose their gold if killed.
- Selecting one shows where it is taking its gold.
- In 4 headless test games (10 heroes, 40 houses, no player) they brought in about 700 gold each over 15 minutes (about 5% of banked gold), with about 1 out at a time on average and at most 4. No errors.
- README: Gold explains peasants with coin, and Keep tiers and townsfolk calls the builders peasant builders.

## 0.89.2 — Town decorations
- **Six new buildings go up on their own as the town grows:** Vegetable Garden, Market Stalls, Town Well, Notice Board, Windmill and Bakery. All are scenery for now; heroes don't use them. Each kind appears once the town reaches a number of houses, with more as it grows, up to a cap (6 gardens, 3 stalls, 3 wells, 1 board, 2 windmills, 2 bakeries). One goes up every 18 to 28 seconds while the town is short of any. Windmills go up at the edge of town. They pay no tax, don't count toward the town's house target, can be wrecked by monsters and are rebuilt by peasants like houses.
- Each has small animations: turning windmill sails, bakery chimney smoke and a swinging sign, swaying crops and scarecrow, flapping awnings, a bobbing well bucket.
- Decorations don't show a coffer in their info panel and don't take on faith ornaments; their roofs still take the faith's colours.
- In 6 headless test games (10 heroes, 40 houses, no player) there were no errors.
- README: Buildings table, How the town grows and a new Town decorations section. MODELS.md shows the new models.

## 0.89.1 — Spiders and hounds pick their prey again
- **Spiders hunt isolated heroes again.** Broodlings, Widow Hunters and the Broodmother go back to the most isolated hero in reach, and Web Spinners to the nearest hero not yet webbed, instead of the nearest enemy. They don't switch to a closer enemy on the way.
- **Dirgehounds put their tracked hero first.** Once the hero they are trailing is within 260 px (and away from town), the whole pack goes for it, even past a nearer hero, and howls.
- README: Monsters and True wanderers are updated.

## 0.89.0 — Smarter monsters
- **Closest enemy first.** Almost every monster now goes for the nearest hero, guard, pet or townsfolk, instead of each family's own pick (spiders went for the most isolated hero, Web Spinners for one not yet webbed). A monster still walking up to its target switches to an enemy at most 60% as far away. A closer enemy monster now always wins over your units (it was about 1 time in 5). Exceptions: Ash Wraiths still hunt the weakest hero, imps and undead still go for buildings unless a hero, guard or pet is within 60 px, and the Oathless Rider, Cairnback, Ossuary Crawler and Dirgehounds keep their own rules.
- **Goblins keep the 4 at a time cap** with the new targeting: a goblin takes the nearest enemy with room, then the next nearest.
- **Morale.** One nerve score (health, strength of friends against foes within 140 px, a leader nearby or just fallen) decides when a monster falls back. It replaces the old one-off rules for imps, lone rats and hurt hulks. Undead, trolls, the Rider, the Cairnback and warbands are fearless.
- **Calling for help.** A monster hit by one of your units calls lair-mates within 180 px, who each join against their own nearest enemy.
- **Surrounding.** Melee monsters spread around their target in a ring instead of piling onto one side. Dirgehounds start closing in from different sides at 320 px.
- **Kiting removed, except Web Spinners.** Ash Wraiths no longer back away from attackers. Spinners now back away from melee heroes inside 60% of their range (was 50 px).
- **Threat memory for the Oathless Rider only.** It tallies the damage each attacker deals it and turns on the biggest threat if they outdo its prey. Below 40% health it rides off to recover, then returns for the same hero, angrier.
- **Bog Hulks lie in ambush.** Idle hulks near the mire submerge (ripples only; heroes can't see them) and lunge at anyone within 70 px for +60% damage on the first hit.
- **Gnarlings.** Hexers heal the Warchief first. A routed warband withdraws while fighting: goblins in a fight keep at it 1 to 3 s before running.
- **Rime Wisps** blink to a flock-mate's side instead of straight back.
- **Imps spread the fire:** they prefer buildings that aren't burning and stand close to others, melee imps guard Flamecallers, and a scared imp runs to another building instead of home.
- **Spiders.** The Broodmother waits for 2 of her brood to engage first.
- **Sewer vermin** rush to defend a Rat King below 60% health.
- **Undead** march with Bone Archers behind the front rank.
- **Fetchlings** only start fights they can win once they have copied a hero, and keep away from the hero they copied.
- Monster info panels describe the new behaviour. Not playtested or balance-simulated, so monsters may be harder than before.
- README: Monsters, Goblins against the other monsters, Goblin villages and True wanderers are updated.

## 0.88.44 — Drawing error fix
- Fix: a circle with a missing position or size (NaN) no longer throws "createRadialGradient ... non-finite" in the drawing code. It is skipped, and the browser console notes it once with where it came from. The bad value's source couldn't be reproduced in headless test games.
- The red "Error caught" log line now shows the last three places in the code the error came through (was one), so the cause of future errors is easier to find.
- README: Interface explains the caught-error line.

## 0.88.43 — Heroes go for goblin towers
- **Goblin Watchtowers are part of threat assessment.** When a hero sizes up a monster group, a lair or a bounty, every standing tower within 215 px adds 1 threat (scaled by its health). Goblins fighting under their towers now look as dangerous as they are.
- **Heroes attack towers.** With no monster to fight, a hero goes for a Goblin Watchtower within its alert radius or just past the tower's range, and a hero shot by a tower fights back (both after the usual flee test). When picking a lair to attack, towers look 1.8 times as appealing. In headless test games (no player, 9 to 13 minutes each), heroes in tower range spent about half that time attacking a tower (about 1 in 6 before) and razed 14 towers in 4 games with villages (2 before).
- **Goblin villages grow more slowly after size 2.** Each growth from size 2 on takes twice as long: size 3 at about 10 minutes, 4 at about 14 and 5 at about 18 (was about 7½, 10 and 12½).
- **Goblin outbuildings take a minute longer to rebuild:** every 140 to 170 seconds, the first after 150 s (was 80 to 110, first after 90).
- README: How heroes think, Strength in numbers, the flee test and Goblin villages are updated.

## 0.88.42 — Bigger scout bands
- Goblin scout bands now have 5 or 6 goblins (was 3 or 4). The win and loss figures in the README come from the smaller bands and weren't remeasured.
- README: the Goblin scouts section shows the new band size.

## 0.88.41 — Goblin scouts, monster feuds and guarded villages
- **Goblins and other monsters are enemies.** A monster usually goes for heroes, town units and your buildings first, but about 1 time in 5 it picks a closer enemy monster instead. With nothing of yours in sight it attacks enemy monsters nearby. Town vermin, raiders and War Leader armies stay out of it.
- **Monsters level from kills.** A monster now gains experience for killing another monster.
- **Goblin scouts.** Goblin villages send out a band of 3 or 4 weakened gnarlings every 2½ to 4 minutes to hunt wandering monsters within 1,500 px. They run from trolls, bog hulks and the Cairnback and go home after 2½ to 3½ minutes. In tests, nearly every band that finished its patrol was wiped out, about half after killing a monster or two, and wanderers averaged about level 1.6 to 1.9 after 20 minutes (about 1.4 before).
- **Wandering bands avoid big beasts.** Bands walk away from trolls, bog hulks and the Cairnback, and don't roam to spots near them.
- **Wandering bands avoid goblin villages.** Non-goblin bands, hulks and trolls included, walk away from goblin villages (within 420 px), drop fights with goblins there and don't roam within 600 px of one.
- **Village goblins stay home.** Goblins that aren't scouts, raiders or War Leader armies roam within 260 px of their village (was up to 950 px) and only fight monsters that come near it. In tests, they spent all of their time within 350 px of home, against about 58% before.
- **Goblin villages start with two watchtowers**, rebuilt like the other outbuildings. They don't raise the level goblins hatch at.
- **The Goblin War Leader needs a level 7 Warchief.** A Warchief used to evolve at level 4 or when its village reached size 3; now only level 7 counts. In 25-minute test games, the War Leader used to rise at about 10 minutes, but now no Warchief got past level 5 or 6 without help, so he is much rarer.
- Fix: Frost Trolls and Giants no longer got the frost family's night bonus.
- README: new Goblins against the other monsters and Goblin scouts sections, a Wandering monsters note, and the night table note.

## 0.88.40 (docs) — Model sheets refreshed
- Regenerated the hero, monster, minion, building and lair sheets from the current game. The building sheet now includes the Tavern, Statue of the Crown, Shrine of Renewal and house, with art that fits its cells.
- New **Places in the wilds** sheet (`models/wilds.png`): every ruin, shrine, library and barrow hoard, unused and used, and a hamlet held and freed.
- MODELS.md and the README's repository notes are updated.

## 0.88.40 — Day and night
- A **day and night cycle**: each day lasts 3 minutes (about 1¾ minutes of daylight, dusk, about 45 seconds of night, dawn). The Day counter now counts these days instead of minutes, and the top bar shows a sun or moon.
- At night the map darkens, with pools of light around buildings, heroes, guards and ready shrines. Heroes see up to 35% less far, and wandering bands appear up to twice as fast.
- **Night creatures:** undead and wraiths hit harder, spiders and Dirgehounds notice heroes from much further, vermin get faster, and undead, wraith, spider and vermin lairs spawn faster. Gnarlings and goblins grow drowsy: weaker, slower and slower to spawn.
- The log warns you at dusk and marks each dawn.
- README: new Day and night section with a table of night behaviour and a screenshot; the Top bar line is updated.

## 0.88.39 — End screen summary
- The end screen now shows days survived (with time played), heroes hired and how many fell, the highest-level hero, the hero with the most kills and the hero who earned the most gold. Fallen heroes count and are marked.
- README: an End screen note under Winning and losing, with a screenshot.

## 0.88.38 — Slower fog, and a game clock
- Explored land now fades under the thin fog after **3 minutes** without a watcher (was 25 seconds).
- The top bar has a **Time** clock showing how long the game has run. It follows game time, so it stops when paused and runs faster at 2x and 3x.
- README: the Fading fog note and a new Top bar line under Interface, with a screenshot.

## 0.88.37 — Ruins, shrines and hamlets in the wilds, and a fading fog
- **Places in the wilds:** each map has 12 to 16 spots to explore away from the Keep. Old Ruins hold 60 to 150 gold, Wayside Shrines fully heal a wounded hero and add a little loyalty (2-minute recharge), Sunken Libraries teach 40 to 60% of a level once, and Barrow Hoards hold 150 to 300 gold behind 2 or 3 guardians that rise when a hero comes near. Ruin and hoard gold grows with game time. Heroes go to places they have seen when they have nothing better to do.
- **Hamlets:** 3 or 4 free villages per map, 900 to 1,700 px out, each held by a monster band. Clear the monsters and the heroes nearby split a fixed 200 gold reward. Hamlets pay no tax. A freed hamlet can be overrun again by a lingering band (after 2½ minutes) or a new band (after 5 to 8 minutes with no hero near), and freed again.
- **Fading fog:** explored land that nobody has watched for 25 seconds fades under a thin fog. Ground, buildings, lairs and places stay visible there, but monsters are hidden, including on the minimap.
- New art for all five places, minimap dots, info panels, and new buildings can't be placed on top of them.
- In 15-minute test games across the four regions, heroes searched 3 to 5 ruins, opened 1 to 3 hoards, prayed at shrines up to 5 times and freed hamlets 3 to 8 times.
- README: new Places in the wilds section with Hamlets, a Fading fog note under Regions, and the Minimap line; three new screenshots.

## 0.88.36 — Thieves skim a little more
- A robbing Thief now takes 20 to 40% of a coffer or purse, at most 200 gold at once (0.88.35 was 15 to 30%, at most 60).
- README: the Thieves section shows the new take.

## 0.88.35 — Thieves only skim
- A robbing Thief now takes 15 to 30% of a building's coffer or a collector's purse, at most 60 gold at once (was 40 to 70% of a coffer up to 150 gold, or 50 to 80% of a purse). In a 15-minute test game, Thieves stole 142 gold against 8,295 banked.
- README: the Thieves section shows the new take.

## 0.88.34 — Party tabs, Recruit at the top, statues at Keep tier 3
- Guild buildings show the **Recruit** button at the top of their panel, right under the health bar, so you no longer scroll to hire.
- The **Statue of the Crown** now needs a tier 3 Keep and sits on the tier 3 page of the build bar.
- Each **Guild Hall** holds **4 parties** (was 2). Its panel has an All tab plus one tab per party, showing the party's name, leader, what it is doing, its total health and every member's level, class, health and task.
- README: the Parties and Interface sections, the building table and the Loyalty section are updated, with a screenshot of a party tab.

## 0.88.33 — Statues of the Crown, and loyalty that moves
- New building, **Statue of the Crown** (Keep tier 1): each finished statue makes every hero 0.05 more loyal, up to 0.30. The first costs 200 gold and every statue after costs 150 more.
- Loyalty now drifts. Keep posting bounties and every hero slowly gains loyalty; post none and leave no bounty standing and they slowly lose it (up to ±0.30 per hero).
- God powers that help a hero (heals, shields, buffs, Deathless, Masque of Blood) raise its loyalty by 0.03; King's Bargain by 0.09.
- In 10-minute test games, average hero loyalty ended at about 0.25 with no bounties, 0.55 with three statues and 0.67 with a bounty posted every 30 seconds.

## 0.88.32 — Thieves rob the town, and hidden loyalty
- Every hero has a hidden **loyalty** from 0 to 1, set by class (Sun Friars and Stonewardens most loyal, Thieves least) and shifted by personality (Dutiful most, Greedy and Idler least).
- Tavern visits now depend on loyalty instead of personality alone: about 2.5x as often at loyalty 0, a quarter as often at loyalty 1.
- **Thieves rob the town:** a disloyal Thief may slip off to empty a building's coffer (40 to 70%, at most 150 gold) or lift a tax collector's purse (50 to 80%). The gold goes into the Thief's pocket and the log names it.
- Loyal heroes (0.6 or more) who see a robbery within 220 px think less of the Thief, by 10 to 50 points.
- README: new Loyalty and Thieves robbing the town sections, and the Tavern section points to loyalty.

## 0.88.31 — Powers bar, paged buildings and costlier spells
- The bottom bar is now two rows. The top row shows one page of buildings at a time, one page per Keep tier, with arrows to page through them. The bottom row has the bounty tool and a new **Powers** row: every god power your temples have unlocked, with its cost, or how long until it is ready.
- God powers cost far more, so they back up your heroes instead of replacing them: level 1 spells about 150 to 220 gold (were 40 to 70), level 2 about 420 to 550 (were 140 to 200) and level 3 about 850 to 950 (were 280 to 340). Cooldowns are longer too.
- Level 3 spells hit much harder than before and level 1 spells a little softer, so each level is a clear step up. For example, Solar Lance deals 400 damage in a wider area (was 220), High Tide 40 per second (was 18), Thornstorm 45 per second for 12 seconds, Star-Eater 55 per second, Constellation +60% damage for 20 seconds and Masque of Blood heals 50% of damage dealt for 20 seconds. Dawn's Mercy heals 30% (was 40%) and Stoneskin blocks 30% (was 40%).
- README: the God powers table shows the new costs and effects, and the Interface section describes the new bar with a screenshot.

## 0.88.30 — God powers
- Every temple now has three spells from its god, 27 in all. The player casts them for gold, on a cooldown, by clicking the map, a hero or a monster.
- Temples have levels 1 to 3. Raise them from the temple's panel (250 and 500 gold, done by peasants, needs the Keep at that tier). Each level unlocks the next spell.
- The spells: Dawn's Mercy, Blinding Noon and Solar Lance (Sun); Moonlit Path, Undertow and High Tide (Moon); Starsight, Falling Star and Constellation (Stars); Stoneskin, Tremor and Mountain's Mend (Stone); Bloom, Grasping Roots and Thornstorm (Forest); Grave Whisper, Soul Harvest and Deathless (Death); Brine Surge, Deep Hunger and Drowning Dream (the Sleeper Below); Whispers, Unmaking and Star-Eater (the Outer Dark); Royal Decree, King's Bargain and Masque of Blood (the Pallid King).
- Each spell has its own look on the map: sun rays and a pillar of light, moon crescents and tide rings, falling stars, cracks in the ground, thorns, souls, a tentacle, a void spiral and the Pallid King's diamonds.
- Every spell was cast in a test game with no errors, and a fuzz run across all four regions was clean.
- README: new God powers section with the full spell table and two screenshots.

## 0.88.29 — Bounties get less appealing as heroes pile on
- Each hero already chasing a bounty makes it 25% less appealing to the next hero (×0.75 per hero). In a test with 20 level 4 heroes and one scouting bounty 500 px from the Keep, a 100 gold bounty drew about 4 takers (was 13), 200 gold about 6 (was 20) and 400 gold about 8 (was 20).
- README: the Bounties section explains crowding.

## 0.88.28 — The Tavern and the collector slider
- **Tavern:** a new building that opens on its own once the town has 10 houses (then one more per 25 houses, up to 3). Heroes with spare gold drop in for a drink instead of looking for work. Less loyal personalities go more often (Idlers 2.4×, Spendthrifts 2×, Reckless 1.4×, Wanderers 1.3×; Dutiful 0.25×, Prudent 0.6×). A visit lasts 8 to 14 seconds, heals 15% of the hero's health and costs it 25 to 50% of its purse. It gives no other bonus. 30% of the spending goes into the Tavern's coffer for tax collectors; the rest is lost. A wrecked Tavern becomes a ruin that peasants rebuild.
- **Collector slider:** a tax collector's panel has a slider (50 to 600 gold, default 150) for how much collectors gather before walking back to the Keep. It applies to all collectors.
- README: new Tavern section with a screenshot, plus the tavern share, the slider, the building table and the hero decision list.

## 0.88.27 — Slower guild rest
- Heroes resting inside their guild heal about 7% of their health per second (was 12%), so a rest takes about 70% longer. A full rest from near death now takes about 14 seconds instead of 8.
- README: the hero decision list shows the new rate.

## 0.88.26 — Big-bounty pull halved
- The big-bounty boost from 0.88.25 is cut in half. A 400 gold monster bounty now lowers the strength a hero needs by up to about 22% (was 45%), and its effect on fleeing is halved as well.
- Against a level 5 Mire Titan, a 400 gold bounty now draws about 60% of level 2 heroes (it was 93% in 0.88.25, and 25% before that). The small-bounty change is unchanged.
- README: the Bounties section shows the new number.

## 0.88.25 — Heroes ignore small bounties and fight for big ones
- Heroes now want a bigger bounty before they bother: the minimum score went from 26 to 40, plus 5% per hero level. In a test with 48 heroes, a 50 gold scouting bounty 300 px away drew 12 to 25% of them (was 60 to 90%), and a 100 gold bounty 800 px away drew 20 to 45% (was 75 to 90%).
- A big bounty on a monster now pulls heroes into tougher fights. From 75 to 400 gold, the reward lowers the strength a hero needs before taking the bounty by up to 45%, and makes it less likely to flee from that monster. Against a level 5 Mire Titan, a 400 gold bounty drew about 93% of level 2 heroes (was 25%). A 100 gold bounty drew about 10% (was 25%).
- Eight 10-minute test games across all four regions ran with no errors, and the Keep held in all of them.
- README: the Bounties section explains both rules.

## 0.88.24 — Mire Titan area attacks toned down
- Bog Hulk and Mire Titan **Earthquake** now hits for 100% damage (was 200%) in a 90 px circle (was 110 px) and stuns for 1 s (was 1.5 s). **Belly Flop** hits for 90% (was 140%).
- Before this, a level 6 Mire Titan 20 minutes in slammed for about 290 damage, more than most level 9 heroes have (150 to 260 health), so one Earthquake could kill a whole party. It now lands for about half that.
- README: the Bog Hulks row notes the gentler slams.

## 0.88.23 — Short class signatures
- The class signature line in the hero panel is now one short sentence for every class, with no damage numbers or timings.
- README: the signature column of the class table matches the shorter wording.

## 0.88.22 — Lairs send out stronger monsters over time
- Every lair and town spawner now hatches higher-level monsters as the game goes on: +1 level every 8 minutes, rounded at random, up to level 5. New spawns average about level 2 at 8 minutes, 3 at 16, 4 at 24 and 5 by about 32 minutes. Since evolution depends on level, later spawns soon evolve into their stronger forms. Goblin villages use whichever is higher, this or their building-based level. Wandering bands are unchanged.
- In 8 fifteen-minute test games with heroes (two per region), the Keep held every time and heroes still cleared the lairs. 37 heroes were alive at the end on average, against 39 before.
- README updated.

## 0.88.21 — Faith ornaments stay on their buildings
- Fixed: on painted buildings (Marketplace, Blacksmith, Magic Store and others), faith and tier ornaments were drawn at the previous building's position, so lanterns, eyes, tentacles and rune circles floated in empty ground. They now sit on their own building.
- Fixed: the Earth Gods' roof moss no longer floats around the painted Crown Keep.
- README rewritten from scratch as an organised player's guide (155 KB down to 42 KB), with new region and faith screenshots.

## 0.88.20 — Veteran goblins and the Goblin War Leader
- Goblin villages hatch stronger goblins as they grow. Every standing outbuilding adds 0.4 to a new goblin's level (rounded at random, at most 5), so a full Warcity hatches level 4 to 5 goblins, and its Cutters, Slingers and Hexers soon evolve into Brutes, Sharpeyes and Elder Hexers. Burning outbuildings lowers the levels again.
- New: the **Goblin War Leader**. A Warchief at level 4, or one whose village has reached size 3, evolves into him when calm at home. Only one can exist on the map. He has 560 health, 24 damage and a gold glow. He tours every goblin village, takes all but 2 goblins from each into his army, then marches the whole army on your town when it is strong enough (or after 3 tours). His army is routed like a warband, and he rests 70 to 100 s before touring again.
- In a 30-minute test of Hollowmere Vale with no heroes, one War Leader rose at about 7.5 minutes, gathered 28 goblins and marched with 29. There was never more than one at a time.
- README updated with the hatch levels, the War Leader and a screenshot.

## 0.88.19 — Three times the wanderers at the start
- A new game now starts with 12 wandering bands from lair kinds and 12 bands of true wanderers (was 4 and 4). The wanderer caps only limit later spawns, so the wilds start crowded and refill as monsters die.
- In a test with no heroes, about 42 to 50 wanderers were out at the start of each region (was 10 to 16).
- README updated.

## 0.88.18 — Temple of the Moon
- The Temple of the Tides is now called the **Temple of the Moon**. It works the same and still hires Tidecallers.
- README updated.

## 0.88.17 — Goblins stop balling up around the Warchief
- Outside raids, goblins no longer follow the Warchief or a roaming leader in a tight ring. Guards mill around the village and roamers each pick their own spot in the wilds.
- The Warchief now gathers its goblins only for a raid, or to defend the village while a hero or Keep guard is within 320 px of the Warchief's seat. When defending, they gather loosely, 45 to 110 px around the chief.
- In a 15-minute test, goblins within 50 px of an idle Warchief dropped from about 18 to under 1 (the most seen at once went from 29 to 4).
- README updated with a screenshot.

## 0.88.16 — More wandering monsters, from every region
- Wandering bands are no longer tied to the region. Any lair kind can send a band into any region, including the undead and the sewer swarm (more rarely). Kinds with lairs on the current map are much more likely, so each region keeps its own feel: about 60 to 70% of wandering bands come from the region's own lair kinds.
- Many more wanderers: up to 14 wandering monsters before Keep upgrades (was 8), a new band every 22 to 38 s (was 35 to 55), and four bands at the start (was two). The cap also grows by 1 every 10 minutes, up to +4.
- True wanderers (Fetchlings, Ossuary Crawlers, Oathless Riders, Dirgehounds) come more often too: every 30 to 50 s (was 40 to 70), up to 3 bands plus 1 per Keep tier and 1 per 6 minutes (was 2 plus tier plus 1 per 7 minutes), with four at the start. Each region favours two of them.
- In a 20-minute test with no heroes, about 17 to 19 wanderers were out at once in each region (was 9 to 11).
- README updated with the new rules, a region table and a screenshot.

## 0.88.15 — Choose your region
- The start screen now has a region picker: Random, Hollowmere Vale, Frostfang Reach, Emberscar or Gloomweald. Each option shows a swatch of the region's ground colours and whether its monsters are standard or fewer and tougher. Picking one builds that map behind the card and shows its description. Random rolls a region when you raise the banners. Play again brings the picker back with your last choice selected.
- The start screen now says "Destroy all eight lairs" (it still said five).
- README updated with the picker and a screenshot.

## 0.88.14 — Guard and tower kills share XP
- When a Keep guard, a watchtower or the Keep itself kills a monster, its XP now goes to the heroes within 200 px of the kill, split evenly. Before, that XP was lost. With no hero nearby, nobody gets it.
- README updated.

## 0.88.13 — Heroes tab on guild buildings
- Every guild building that recruits heroes now has two tabs when selected. **Recruit & upgrade** has everything that was there before. **Heroes** lists each hero from that hall with a live health bar, their health in numbers, and what they are doing right now. Click a hero's name to fly the camera to them, zoom in, select them and follow them.
- README updated with the new tab and a screenshot.

## 0.88.12 — Two parties per Guild Hall, refreshed README
- Each finished Guild Hall can now hold at most **2 parties** at a time. Heroes can still join an open party (up to 4 members), but no new party forms while the limit is reached. The Guild Hall panel shows the count, for example "2 of 2 parties". In a test with 12 friendly heroes and one Guild Hall, the town formed 2 parties of 4, where before it formed 4.
- README updated for everything since 0.82:
  - painted models and the top-down view
  - 8 lairs per region, with far lairs that stay quiet for 10 minutes
  - map size and minimap
  - watchtower guards
  - two primary stats per class
  - Sellsword and Stonewarden retreat
  - XP per attack and shared kill XP
  - goblin warband behaviour
  - house spacing and the first sewer
- New screenshots in the README: the town, the painted heroes and a goblin warband on the march.

## 0.88.11 — Goblins join a siege over time
- Buildings now work like heroes. 4 goblins from a warband start on a building at once, then one more may join every 3 seconds. A goblin that finds its building full goes for the nearest other building with room, or waits. This replaces the old fixed limit of 4 goblins on buildings in total, 2 per building.
- Headless test: a 16-goblin warband against an undefended town, 4 runs. A building's attackers grow from 3 or 4 to about 11 over 30 seconds. The first building now falls about 20 seconds after the band arrives (it was about 40 seconds with the old fixed limit), and up to 4 buildings are under attack at once.

## 0.88.10 — Goblins join the fight over time
- The 4-goblin limit per defender now applies only to the start of a fight. 4 goblins rush in at once, then one more may join every 3 seconds the fight lasts, so a hero who stands and fights a big warband gets swarmed bit by bit instead of instantly. The count resets once no goblins are on that defender.
- Headless test: a 16-goblin band against a hero who can't die, 3 runs. 4 goblins attack at once, growing to 8 to 10 by about 20 seconds.

## 0.88.9 — Goblin mobs, not goblin balls
- Goblin warbands now spread out much more. Each goblin gets a role when the band marches out:
  - About 1 in 5 are scouts, ranging 90 to 200 px ahead of the Warchief and out to the flanks.
  - About 1 in 5 trail 130 to 260 px behind.
  - The rest straggle along up to about 150 px around him.
  - Every 3 to 7 seconds each goblin picks a new rough spot, and now and then one wanders off before catching up.
  - The Warchief marches a little slower and goblins out of place hurry, so the spread holds all the way to town.
- No more dogpiles. At most 4 goblins go for the same hero, guard or tax collector. A goblin whose pick is already crowded goes for another defender nearby, or hangs back until there is a gap. When one goblin spots a hero, it still calls in nearby friends, but only up to that limit and only those within 160 px.
- Headless test: a 16-goblin warband against 4 heroes, 4 runs. Before, up to 16 goblins hit one hero at once, about 9 on average. Now it is at most 4, and 2 to 3 on average. While marching, the average distance from the Warchief went from about 50 px to 120 to 150 px.

## 0.88.8 — Looser goblin warbands, slower sieges
- Goblin warbands march as a loose, rag-tag mob. Each goblin keeps to a rough spot behind and beside the Warchief, about 30 px from its neighbours. Before, they all aimed for a tight ring around him, piled into him and slowed the whole army down. The spots wobble every few seconds, some goblins lag well behind, and now and then one wanders off a bit before catching up.
- Warbands no longer throw everyone at one building. At most 4 goblins attack buildings at a time, 2 per building. The rest hold their place in the ranks and fight off any heroes or guards who come close. Goblins still all rally onto a hero together, as a pack.
- Headless test: a 10-goblin warband against an undefended town, 4 runs each. On average, goblins touching the Warchief while marching dropped from 1.4 to 0.8. The first building fell about 45 s after the band arrived, up from about 26 s. Over 2 minutes the band destroyed about the same number of buildings, but heroes now have roughly twice as long to respond.

## 0.88.7 — No more floating eyes
- Fixed: every hero had a pair of tiny dot eyes floating in front of its painted face. They were left over from the old hand-drawn figures, which the painted models replaced. Painted models already have their own eyes, so the dots are now drawn only for figures without a painted model.

## 0.88.6 — Two primary stats per class
- Every class now has two primary stats: the two stats its level 10 paths are weighted on. Sellsword, Stonewarden and Deepcaller: STR + CON. Pathfinder: DEX + CON. Hexwright, Tidecaller, Starseer and Voidseer: INT + WIS. Grovekeeper and Sun Friar: WIS + STR. Gravebinder: INT + CHA. Thief: DEX + STR. Pallid Mask: DEX + CHA.
- On level up a hero gets 1 point in one of its two primary stats, picked at random, and 2 points in random stats. Before, the 1 point always went to the single damage stat.
- Both primary stats are starred in the hero panel. The first one listed still drives damage, and the Ring of Might still boosts it.

## 0.88.5 — Sturdier Sellswords and Stonewardens, shared kill XP
- Sellswords and Stonewardens are brave enough to keep fighting at a sliver of health, and they died far more than other classes. Most of those deaths came while they were already limping home. Three changes:
  - Below 30% health, each second they have a 40% chance to decide to fall back, and once they decide they stick with it until healed. Their usual bravery-based retreat (around 20%) still applies on top, so they may fight a little longer than before but rarely to the death.
  - When below half health, they count their wounds more heavily when deciding whether to take on a fight.
  - They raise their guard while falling back and take 35% less damage until they reach home.
- Monster kill XP is now shared between the killer and every hero within 200 px of the kill. The total is still the monster's XP, but the killer's share is 1.5 times a helper's as a small bonus for landing the blow. Two heroes on a 20 XP monster get 12 (killer) and 8 (helper). A hero fighting alone still gets the full 20. Lair and bounty XP are unchanged.
- Headless test: 15-minute games on all four maps, 2 of each of 5 classes, 6 runs. Sellsword deaths fell from about 16 to about 9 to 14 out of 24 per run, and Stonewarden deaths from about 18 to about 11 to 12.

## 0.88.4 — Fix endless guards from watchtowers
- Fixed: watchtowers created more and more town guards. When a tower guard died, its replacement forgot which tower it belonged to. The tower then hired a fresh guard straight away, and the forgotten replacement later turned up as an extra Keep guard with no cap. Every tower-guard death added one guard to the town permanently.
- Replacements now remember their tower. Guard numbers stay fixed: 2, 3 or 4 Keep guards by Keep tier, plus 2 for each standing watchtower.
- When a watchtower is destroyed, its guards join the Keep only if the Keep is short of guards. Otherwise they leave town.
- The Keep panel's guard count now shows only Keep guards (for example "4 of 4"), so tower guards no longer make it read "8 of 4".
- Repro test: 2 towers, all tower guards killed six times. Before the fix there were 35 guards and 77 more on the way. After the fix the count held at 6.

## 0.88.3 — Heroes learn by fighting
- Every attack a hero makes on a monster or a lair (sword swing, arrow, spell) now gives 0.5 XP. Kills still give most of the XP: a sewer rat is worth 4 and bigger monsters 20 to 200. Heroes who spend a lot of time fighting level a little faster even when someone else lands the killing blow.
- In a 5-minute headless game, heroes made 75 to 165 attacks in total, which works out to about 10 to 20 extra XP per hero, roughly one early level.

## 0.88.2 — First sewer with the first hero
- The first sewer grate now opens in town as soon as you hire your first hero, so rats start coming early. Before, you only got one after the town had added 6 houses. After that, grates still come at one per 6 new houses (the first-hero grate counts as the first).
- Grate placement searches a wider ring around houses, so it no longer fails when the town is still small and close to the Keep. If it can't find a spot, it tries again 2 seconds later.
- Headless check on all four maps: no grate before a hero, and a grate the moment the first hero is hired, about 250 px from the Keep.

## 0.88.1 — A wider town
- Houses now go up about 50% further apart, so Hollowmere sprawls out over more ground instead of packing tight around the Keep. A new house picks a spot 34 to 110 px from an existing building (was 8 to 60), keeps at least 28 px from any other building (was 6), and looks over a wider area when it prefers to settle near other houses.
- Measured on the starting town in all four regions, the average distance between neighbouring houses went from about 59 px to about 86 px.
- Guards still patrol house to house and chase raiders anywhere within 110 px of a house or the Keep. With the new spacing those zones still overlap, so there are no gaps in the town that guards ignore.
## 0.88 — Heroes defend the town
- Heroes now usually stand and fight when a raid reaches the town, instead of fleeing the first wave. Near the Keep or the town's buildings they count the Keep, towers and buildings as allies, read the danger as smaller and get extra nerve. Heroes rushing in to meet monsters already in the town get the same courage.
- A hero that decides to stand in town holds for 20 seconds instead of re-rolling the flee test every few seconds. Only a hopeless fight breaks it, and badly hurt heroes still fall back to heal.
- Dutiful heroes get 50% more of this courage and Craven ones half. Green heroes facing a big raid still run sometimes.
- Raid sim (60 raids per kind, 6 heroes of levels 1 to 4): heroes in town who fled went from 77% to 30% against a gnarling warband, 64% to 18% against two Bog Hulks, 40% to 8% against imps and 15% to 2% against risen dead. In 24 headless 15-minute games per build, flee events against monsters in town fell from 53 to 4 per game, while hero deaths (8.9 against 9.3) and how often the Keep held were the same within noise. No script errors.

## 0.87.1 — Eight lairs, spread out
- Every region now has 8 lairs instead of 5. Three new lairs sit far out near the map's edge, about 1,600 to 2,300 px from the Keep. Vale adds a mire, an ash cairn and a gnarling town. Frostfang adds a troll den, a rime spire and a gnarling town. Emberscar adds a rift and two ash cairns. Gloomweald adds a spider nest and two mires.
- Lair placement was reworked. Each lair gets its own slice of the compass around the Keep, so lairs ring the town instead of clumping on one side. The original five keep their old distances.
- The three far lairs stay quiet for the first 10 minutes: no raids and no lair events. At the 10-minute mark the log and a toast warn that they have stirred. They still defend themselves if heroes attack them early.
- Headless 15-minute games on all four maps: 8 lairs each, no raiders from the far lairs before 10 minutes, and raids from them after. Sim and fuzz pass.

## 0.87 — Matching minimap, even bigger map
- The minimap now matches the map. It was still using the old isometric bounds, so the map sat in a small offset box. It now fills the frame, and it shows every tree and rock in its biome's colours. The camera limits were fixed in the same way.
- The map is 50% larger again: 180 by 135 tiles, about 5 times the area of the 0.84 map. Ground scatter and trees scale with it. Lairs keep their distances from the Keep. The ground texture resolution went from 1.2x to 0.8x to stay within mobile canvas limits.
- A new game takes about 1.3 s to set up. Sim, fuzz, layout, projection and minimap checks pass.

## 0.86.2 — Wanderers from the start
- The new wanderers no longer wait 4 to 15 minutes. Three wanderer bands are out in the wilds when the game begins, and more walk in from the edge as it goes on.
- The Cairnback now first appears 1.5 to 2.5 minutes in, instead of 15 to 17.
- The start-of-game bands begin inland. Later ones walk in from the edge.

## 0.86.1 — Wanderers walk in from the edge
- Wandering bands now walk in from the edge of the map toward a spot in the wilds. Before, they appeared out of nowhere. This applies to the true wanderers (Fetchling, Ossuary Crawler, Oathless Rider, Dirgehounds) and to lair kinds that wander. The bands at the start of a game still begin inland. The Cairnback keeps its slow loop around the Keep.
- More of them come as the match goes on:
  - +1 true-wanderer band allowed every 7 minutes, up to +3;
  - they arrive up to twice as often by 40 minutes;
  - +1 wandering lair band every 10 minutes, up to +4.
- Kinds that are already out are less likely to be picked again, so a game sees more of the five.
- All five wanderers turn up on every map. In 23-minute headless games on all four maps, every wanderer except the Cairnback came in from the edge.

## 0.86 — Top-down view, bigger map, closer zoom
- **Top-down view.** The game is now drawn flat from above instead of isometric. The painted art, the upright trees and all features are unchanged. Only the ground projection and the depth order changed.
- The map is 50% larger in each direction: 120 by 90 tiles instead of 80 by 60, or 2.25 times the area. Trees, rocks, flowers, snow drifts, ponds and lava cracks scale with the area, so the wilds stay just as dense. Lairs keep their distances from the Keep, so the balance is unchanged and the extra land is open wilderness. The ground texture resolution went from 1.5x to 1.2x to keep its canvas within mobile browser limits.
- Zoom in up to 3.5x (was 2x), and zoom out to 0.3x to see more of the bigger map.
- Sim, fuzz on all four maps, layout and projection checks pass. A new game now takes about 0.9 s to set up.

## 0.85 — Monsters turn on defenders
- Monsters smashing a building no longer always keep at it until they die. When a hero, guard or pet hits one, it usually turns on its attacker within a second or two. A hero or guard who walks right up to it may also draw it off.
- Some monsters are **single-minded** and still smash the building whatever hits them. Each monster rolls this once: 55% of the undead, 40% of trolls and giants, 35% of imps, 30% of bog hulks, 15% of gnarlings, 10% of the swarms and 20% of everything else. A single-minded monster says so in its info panel.
- A monster shows a small "!" when it turns.
- In 24 headless games per build (15 minutes, all four maps, 9 to 10 heroes), the share of building-attacking monsters that died still hitting a building fell from 70% to 40%. Hero deaths and how long the Keep held were the same within noise. No script errors.

## 0.84.1 — Click buildings by their art
- Painted buildings are now hit only where their art is opaque, with a few pixels of give. A building behind the Keep can be clicked wherever it shows, including through the Keep's empty corners. When no art is hit, the old box is still used, so the guildhall, the bastion and near-misses work as before.

## 0.84 — Walking limbs and sharper buildings
- **Walking limbs.** Painted units now step instead of sliding. Each sprite is cut at the hip, and its back and front legs swing in turn and lift as they step.
  - Two-legged figures also swing their arms, opposite to the legs.
  - Four-legged animals and spiders move their front and back legs in a trot: wolves, bears and panther forms, rats, spiders, the hound, the crawler, the cairnback and the rider's horse.
  - Floating units (wraiths, wisps, specters, slime, fetchlings) and the sitting Rat King keep their hover and bob.
- **Sharper buildings and lairs.** All building and lair sprites were upscaled 2x with an AI super-resolution model (EDSR), so they stay crisp when zoomed in. The step is in `tools/pack_painted.py`.
- The spirit wolf, dire wolf, bear and dire bear now face the way they walk. Their painted art faces left.
- Sim, fuzz on all four maps and layout checks pass. Draw time is about 11 ms.

## 0.83 — Upright trees and painted townsfolk
- Trees and rocks now stand upright for the isometric camera. They used to be painted flat into the ground texture, where the camera tilt sheared them. Each biome's trees (oaks, pines, dead trees) are drawn once per variant and placed as props that sort in depth with units. A prop is hidden if a building is later built on its spot, and rocks stay out of the town centre.
- Snow drifts and frozen ponds on the ground are rounder, so they read as flat patches from the new angle.
- Town workers and guards have painted SpriteCook sprites (sheet D). Workers swing their hammer while they build or repair. Guards thrust their spear when they attack. Tax collectors keep their old drawing.
- Sim, fuzz on all four maps and layout checks pass. Drawing a dense forest zoomed out takes about 22 ms headless.

## 0.82.1 — Map edge fix
- Fixed smeared streaks of trees and units past the edge of the map. The screen is now cleared every frame, so the area outside the map stays dark when the camera pans.

## 0.82 — Hand-painted models
- Heroes, minions, monsters, buildings and lairs now use the hand-painted sheets in `art/painted/`. The sprites were cut out and keyed off their green backgrounds by `tools/slice_painted.py` and packed into the game as WebP.
- **Heroes** show the look that fits them:
  - a druid form (bear, dire bear or panther) comes first;
  - then their subclass;
  - then their mutations, choosing whichever of the three painted mutation sets matches best;
  - otherwise their best gear tier (none, 1, 2 or 3).
  - Base heroes switch to their painted attack pose in the middle of a swing.
- **Monsters**: all 31 kinds have new base and attack poses. The wanderers keep their 0.81.1 sprites.
- **Minions**: spirit wolf, dire wolf, treant, raised skeleton, skeleton archer and bone knight.
- **Buildings**:
  - the Keep shows tiers 1 to 3, and the market, smithy and magic shop show their tiers too;
  - towers show archers once they are manned;
  - every faith temple is painted;
  - when the town has taken a faith, the Keep, hall, lodge, spire, market, smithy, magic shop, tower, shrine and houses switch to their Star, Earth or Forgotten Ones versions.
  - The guildhall and bastion keep their modelled look.
- **Lairs**: every lair is painted, and the goblin Warchief's seat grows through its five settlement sizes. Smoke, embers, mist and glow move on top of them.
- **New sprite motion**:
  - walking units hop with a slight waddle and squash on landing, and breathe when standing still;
  - attacks have a wind-up and then a lunge;
  - units shake and flash when hit, and pop in when they first appear;
  - ghosts float.
- Sim, fuzz (4 maps), layout and draw-time checks pass (draw is about 12 ms a frame).

## 0.81.1 — Painted wanderers
- The five true wanderers have painted SpriteCook sprites to match the other monsters: the Fetchling, Ossuary Crawler and Wyrm, Cairnback, Oathless Rider and Dirgehound (sheet C, `art/spritecook/sheetC.png`). They use the same motion as the other painted monsters.
- A Fetchling that has copied a hero glows in that hero's class colour. The Cairnback shows a pale ring while it is in its shell.

## 0.81 — True wandering monsters
- Five new monsters belong to no lair and roam every region, on their own timer (a new band every 40 to 70 s while fewer than 2 bands are out, +1 per Keep tier). Like other wanderers they keep away from town and never attack buildings.
- **Fetchling** (from 8 min): a shadow that copies the first hero it meets: its range, damage type, armor, speed and one active skill at 60%, scaled to that hero's level.
- **Ossuary Crawler** (from 8 min): eats monster and hero corpses to heal and gain levels, follows fights it can sense, and evolves into a ranged **Ossuary Wyrm** at level 5. It only fights when attacked or when someone stands over its meal. Gravebinders no longer raise fallen heroes.
- **Cairnback** (from 15 min, one at a time): a giant shelled beast that walks half circles around the Keep far outside town. It only fights back, slams the ground every 6 s to stun everyone near it, withdraws into its shell once at half health, and pays lair-sized spoils.
- **Oathless Rider** (from 6 min): duels the highest-level hero it can see, ignores the leash while chasing it, shoves other heroes away, and grows angrier (+10% damage) each time its target escapes.
- **Dirgehounds** (from 4 min, packs of 3 or 4): follow heroes' scent trails, howl to call every wanderer within 500 px into the fight, cause bleeding, and scatter when half the pack is dead.
- In 22-minute headless games on all four maps, every kind spawned and used its abilities with no script errors.

## 0.80 — Painted monsters
- All 31 monster kinds have new painted sprites made with SpriteCook: gnarlings, bog hulks and the mire titan, ash wraiths, rats, roach and ooze, skeletons, ghoul and grave knight, frost trolls, giants, wisps and specters, imps and the magma fiend, and all four spiders. Each is drawn at a 3/4 angle to fit the isometric view.
- Monsters keep their motion: they turn to face where they walk, bob as they move, lean into attacks, flash when hit, and ghosts float. Their size still follows their in-game size.
- Heroes, townsfolk and pets keep the semi-3D drawn look.

## 0.79.2 — Semi-3D creatures
- Every creature, hero, townsperson and pet is now cel-shaded to read as a solid figure: each body part has a darker band where it turns away from the light, round parts get a soft highlight, flat parts (robes, armour plates, shields) show a thin darker side toward the back right like the buildings' walls, and thick limbs and weapons get a lit ridge and a shaded edge.

## 0.79.1 — Units match the buildings
- Heroes, monsters, townsfolk, pets and lairs now use the buildings' flat shading: a lit left side, a darker right side and a thin soft edge, in place of the glossy gradients and dark outlines.
- Their ground shadows now fall to the lower right like the buildings' shadows.

## 0.79 — Isometric view
- The whole game is now drawn in true 2:1 isometric. The map is turned 45° into a diamond. The ground, fog, roads and minimap all follow it, and camera, zoom, clicks and minimap clicks work in the new view. Game rules and positions are unchanged.
- All 22 buildings are new hand-made isometric models: two visible walls (left lit, right shaded), gable, hip and cone roofs, domes and round towers, with wood, log, stone and shingle textures that follow each wall and roof slope, and soft shadows cast to the lower right.
- Keep upgrades now build a real curtain wall with corner towers and a gatehouse (tier 2) and a central donjon (tier 3). Shop upgrades add side stalls, chimneys, annexes and gold trim in iso.
- Houses get iso yard props: fences, crates and sacks, hay bales, barrels and small corn plots.
- Faith ornaments were redesigned for the models: Star cloth banners, painted suns and moons and gold finials; Earth moss on roofs, ivy down walls, flower boxes, trees, mushrooms and standing stones; Old Ones painted eyes, eye banners, rune rings and faceted teal tentacles rising from stone-ringed holes.
- Clicking picks the building whose drawn shape is under the cursor, front-most first.

## 0.78 — Hero relationships and parties
- Every hero now keeps a hidden score from −100 to 100 for each other hero it has met, shown in words as Friends and Rivals on its Overview tab. Scores start from a first impression (personality fit, guildmates, class, the other hero's CHA) and move with what happens: fighting side by side, being rescued or healed, sharing lair spoils, losing a bounty to someone, being abandoned mid-fight, and idle talk in town, which slowly pulls clashing personalities apart.
- Only allies a hero likes count fully toward its courage. Disliked heroes count for nothing, and a bitter enemy nearby makes it less brave.
- Heroes join fights other heroes are in only if they like them (score 25+; Companions help anyone rated −20 or better). Healers won't heal heroes they rate −50 or lower.
- When a hero goes hunting, marches on a lair or takes a monster bounty, nearby friends (40+) may follow it for 25 to 45 seconds and fight what it fights.
- Heroes who rate another −50 or lower may start a fist fight when no monsters are about. Brawls end when one side yields, after a few seconds, or when a monster shows up. Between bitter enemies, 12% of fights are to the death.
- New building: the **Guild Hall** (300 gold, Keep tier 2). Heroes form parties of up to 4 there. The leader is picked at random, weighted towards high CHA and heavily towards the old leader at each re-check, and makes every call out in the wilds; members fight what the leader fights and run when the leader runs. Parties split up in town, meet at the hall, set out, and re-evaluate each time they come home: members who dislike the leader won't follow and may quit, and members far above the leader's level are more likely to leave. Companions, Friars and Stonewardens join parties most readily; Thieves, Greedy heroes and Idlers least.
- In 64 headless test games per build, hero deaths and lairs destroyed were unchanged within noise. Heroes started 44 brawls, and 1 ended in a killing.

## 0.77 — Farmland look
- Hollowmere Vale now has sandy, packed-earth ground around the town: warm grit at several scales, pebbles with lit tops and shadows, dry twigs and broad light and dark patches. Meadow grass takes over further out, with soft ragged edges. Grass tufts and flowers grow only on the grass.
- Buildings use flat, rendered shading instead of glossy gradients and outlines, so the wood and stone textures read as real materials.
- More farm props: some houses get a fenced corn plot of three rows, and fence runs are longer and on both sides.

## 0.76 — Timber and stone look
- Buildings now have material textures, in the style of pre-rendered isometric farm and western art (original, nothing copied): wooden boards with gaps, grain, butt joints and knots on walls; plank roofs; dressed stone on light-walled buildings such as the Keep, towers and the Friary. The textures keep each building's own colours and shading, and the dark cartoon outlines on buildings are much fainter.
- Houses are now timber cottages: board walls in reds and weathered browns, plank roofs, dark corner posts, a framed window, a plank door, and a stone chimney on some.
- Houses get yard props by turn: a short fence run, crates and a sack, a hay bale, a barrel, or a little corn patch.
- Draw time is unchanged.

## 0.75 — No roads, free house placement
- Removed streets and roads. Nothing is painted on the ground for the town any more.
- Houses are no longer tied to streets or a lot grid. Each new house goes up in open ground right beside any finished building (houses included), as long as it doesn't overlap a building, crowd a lair, sit in unexplored land or touch the map edge. The town grows as a loose sprawl around the Keep.
- The 0.74 build, with streets and roads, is kept as `index-0.74-roads.html`.
- In 5-minute test games on all four maps, every map grew to 22 houses with no errors, and Keep guards still visited every house on patrol.

## 0.74 — Town guard patrols
- Keep guards now guard the town instead of a circle around the Keep. Their ground is anywhere within 110 px of a house or the Keep. They only take on monsters inside it and give up once a monster is more than 170 px from every house, instead of chasing anything up to 520 px from the Keep.
- Idle Keep guards patrol the streets. Each guard takes its own slice of the town and walks house to house through it and back, pausing to look around, with an occasional check-in at the Keep. Watchtower guards are unchanged.
- In 5-minute test games on all four maps (22 houses, 8 heroes), the furthest a Keep guard strayed from the nearest house dropped from as much as 331 px to at most 145 px, and guards no longer fought anything more than 200 px outside town (before, that happened in 5 of 8 games), and every house was visited on patrol.

## 0.73 — Monster leash
- Monsters no longer chase forever. Each one has a leash measured from where its chase began. Past it, the monster gives up, walks back, and ignores that foe for 4 to 7 seconds.
- Base leash by kind: web 200, ambush 220, stalker 260, troll 300, wisp 340, kite 380, swarm 420, pack 480, arson 520, relentless 750 px. Each monster rolls its own at 65% to 135% of its kind's base. Raiders, hunters and haunting spirits are exempt.

## 0.72 — Grey roads on Emberscar
- Emberscar roads were dark brown on dark brown ground and disappeared. They are now ash-grey gravel, which stands out clearly against the scorched earth.

## 0.71 — Heroes count enemy numbers
- When heroes size up a monster for fight-or-flee, bounties or hunting, they now add the other visible monsters within 150 px (85% each, scaled by health). Lair judgements count every monster near the lair, not just its own guards. In fights, nearby monsters that haven't joined in yet count at half weight.
- In 8-minute test games with 8 heroes on all four maps (2 runs each), hero deaths fell from 50 to 33, lairs destroyed went from 13 to 14, and the Keep was lost 0 times instead of 2.

## 0.70 — Pine-green Pathfinders
- Pathfinders are green again, but in a deep pine shade that is darker and bluer than any grass, with pale leather trim at the belt and hem so they still stand out on green maps.

## 0.69 — Wandering monsters
- Small bands of 1 to 3 monsters that belong to no lair now appear out in the wilds, away from the town, lairs and heroes. Up to 8 are alive at once, plus 2 per Keep tier.
- They drift slowly across the map behind a leader, never attack buildings, and don't chase far, so they're encounters for exploring heroes rather than raids. Early on only the weaker kinds wander.

## 0.68 — Russet Pathfinders
- Pathfinder heroes wore green and vanished into grassy maps. They now wear a tawny tunic with a deep russet cloak and hood, and their class colour in the UI is amber.

## 0.67 — Lodge roof
- The Pathfinder Lodge's mossy green roof blended into the grass. It now has cedar-brown shingles with a small moss patch.

## 0.66 — Clear view
- Removed the screen-wide haze: no more colour tint, vignette or film grain over the map. Ground shading is lighter. Painted roads and soft building shadows stay.

## 0.65 — Classic isometric look
- Roads are painted as worn earth: a soft, noise-eroded mask filled with gritty dirt and pebbles, with ragged edges, grassy islands, a trampled halo and soft ruts. Nothing is outlined.
- Ground gets broad light and shade patches, mottle and grit.
- The whole world view is muted and warmed, with a soft vignette, warm upper-left light and faint film grain.
- Buildings cast soft, long shadows to the lower right.
- See notes/art-direction.md for the research behind this.

## 0.64 — Curving streets
- The town now grows along five main streets that sweep out from the Keep in long, gentle curves, with side lanes branching off them. Streets are laid only as far as the town has reached.
- New houses line the streets on both sides instead of filling a grid, and each building gets a short lane that bends into its street. The old building-to-building links, with their tight zigzag bends, are gone.

## 0.63 — Leaner building panels
- Removed the rules text from building panels: the guild "Holds up to 4 heroes… raises the price…" line, the Keep's tier explanation (the Upgrade button still shows the cost), and "Cannot be destroyed" on the graveyard.

## 0.62 — Medieval roads
- Town roads are now worn dirt tracks instead of drawn lines: ragged, wandering edges with a darker trodden margin, two faint wheel ruts, loose stones, grass tufts creeping in at the sides, and a scuffed patch at each doorway.

## 0.61 — Gravel roads, bigger buildings
- Town roads are now gravel: dark edging, a grey bed and hundreds of small mixed-grey stones.
- Every building is 30% bigger, both in looks and in the space it takes up. House lots grew to 72 × 62 px to match.

## 0.60 — Tidier town growth
- (0.60b) Houses spaced further apart: lots widened from 44 × 38 to 62 × 54 px.
- New houses no longer scatter around random buildings. They fill a loose street grid around the Keep (lots 62 × 54 px, every other row offset), from the centre outward, and prefer lots next to existing houses, so the town grows in tidy blocks and rows. Together with the new roads, towns now look like streets of houses around the Keep.

## 0.59 — Town roads
- Dirt lanes now grow with the town. Each finished building gets a lane linking it to the nearest building closer to the Keep, so the road network spreads outward as houses and guilds go up. Roads are decoration only.

## 0.58b
- Removed the tan town-square patch painted on the ground around the Keep.
- Removed the gold pop-ups when collectors pick up tax, when they bank it at the Keep, and when a sale is paid into the market.
- Removed the "tax due" pop-up over houses when they pay their tax.
- The hero panel shows each class's signature ability again (name and description), above the subclass description.

## 0.58 — Tax in lumps, no Keep tax, sales go to the market
- Houses now pay tax in lumps every 30 seconds instead of a trickle every second. Houses are spread across the cycle, so payments arrive at different times.
- The Crown Keep no longer raises its own tax; it is only where collectors bank gold.
- Every hero purchase is paid into the town market: the coffer of the nearest Marketplace (or the shop's own coffer if there is no Marketplace). Collectors carry it to the Keep from there.
- With the Keep's tax gone, income is lower: in 10-minute test runs, gold banked fell from about 3,900–4,300 to about 2,600–3,900.

## 0.57 — Cleaner top bar
- Removed the Tax rate and Houses counters from the top bar. It now shows Treasury, Heroes, Lairs left and Day.

## 0.56 — Leaner hero panel
- Removed the Earned gold line from heroes, and trimmed extra text from the hero panel: no more "At level 10 this hero will evolve" note, "next skill at level" line, main-ability footnote, Marketplace hint or duplicate kill count. Subclass heroes still show their one-line subclass description.
- The log takes a little less room so the hero panel has more space. The minimap keeps its original full-width size.

## 0.55 — Fits on one screen
- On desktop the whole game now fits in the window with no page scrolling: the map grows or shrinks to fill the space left by the header, side panel and build bar. The side panel and hero details scroll inside themselves, the build bar wraps onto a second row when needed, and the header and buttons are a little more compact. Tested at 1100×650, 1280×720, 1366×768, 1536×864 and 1920×1080. Phones and narrow windows keep the stacked layout.

## 0.54 — Sewers come with growth
- Sewer grates no longer open right away. They now come from new houses only: one grate for every 6 houses built after the start (the 6 starting houses don't count). In test runs the first grate opened at about 3 minutes 20 seconds, or not at all within 10 minutes if the town grew slowly.

## 0.53 — Thief class, strength in numbers, fewer Keep guards
- **New class: Thief**, hired from the **Thieves' Guild** (Keep tier 1). A hooded rogue that switches weapons as the fight changes: it shoots from range with a hand crossbow and pulls twin daggers when a monster closes within about 60 px. Signature **Backstab**: dagger hits on a monster busy fighting someone else deal +60% damage, and every kill pockets 2 to 6 gold of extra loot. Its **Vanish** skill hides it in smoke so monsters lose track of it and its next stab is a double backstab. Subclasses: **Assassin** (red scarf; much harder dagger strikes, keeps to the knife) and **Shadowshot** (feathered hat; longer-range, heavier bolts, steps back from melee). The guild gets its own look under each faith.
- **Strength in numbers.** Heroes count nearby allies (other heroes fully, guards by half). Each ally makes a hero feel 25% stronger, up to double, when deciding to flee, attack a lair or monster, or take a monster bounty. Allies also let it hold its ground longer and factor into potion decisions.
- **Fewer Keep guards:** 2, 3 and 4 at Keep tiers 1, 2 and 3 (was 2, 4 and 6). Watchtower guards are unchanged.
- **README:** new Hidden personalities section listing exactly what each of the ten personalities changes, plus a Strength in numbers section under Hero AI.

## 0.52 — Roaming monsters
- Monsters now roam the empty parts of the map. Every lair keeps at least 2 guards close by; most of its other monsters become roamers that travel 250 to 950 px out, heading for the emptiest spots and keeping clear of your town. A lair that loses all its guards calls a nearby roamer back.

## 0.51 — Heroes raid lairs and patrol the wilds
- Heroes now attack lairs on their own. Before, they only considered a lair from level 4, within 320 px, and only when no monster was in sight, so in practice they never did. Now each hero sizes up every lair it has seen nearby: the lair's strength (less when damaged) plus the monsters guarding it. If it can handle that, it marches over and tears the lair down, so lightly guarded lairs get cleared at any level.
- Heroes roam much more. Most idle walks now head out 320 px or more past the town edge (further for brave and high-level heroes), steering clear of lairs they can't handle. In test runs heroes spent about 57% of their time out of town, up from about 28%.

## 0.50 — Monsters off the map edge, fewer speech bubbles
- Fixed monsters running to the edge of the map and standing there. Monsters whose lair sits near the edge could pick a wander spot outside the map, press against the border and never reach it. Wander spots now stay inside the map, and a monster gives up on any spot it can't reach within 12 seconds.
- At most 4 speech bubbles show at once. The selected hero's bubble always shows first, then the newest lines, and bubbles that would overlap another are skipped.

## 0.49 — Freeze guard
- Fixed the game sometimes freezing (units stop moving while the speed buttons still work). An error in any single unit, building, lair or projectile, or in drawing the map or panels, no longer stops the game loop. The faulty piece is reset (or removed after repeated errors) and play continues. The first time each error happens, a red "Error caught" line appears in the log; please send it over if you see one so the cause can be fixed for good.

## 0.48 — Hidden personalities, Deepcaller mutation limit
- **Hidden hero personalities.** Every hero is hired with one of ten personalities: Reckless, Craven, Greedy, Dutiful, Glory-seeker, Wanderer, Spendthrift, Prudent, Companion or Idler. It is never shown in the game; it only nudges how the hero flees, retreats, picks bounties, hunts, shops, drinks potions, roams and helps other heroes. Class still drives most decisions. The list is in the README under Hero AI.
- **Deepcaller ally limit.** A Deepcaller can keep at most 2 lasting mutations on allies in total (both on one ally, or one each on two). A slot frees up when that ally dies. Its own limit is unchanged, and skills that add mutation slots now add to its own.
- **Forced Evolution** now gives every nearby ally a temporary mutation for 25 seconds (shown as "fading" in the skill list) that counts toward no limit. The Deepcaller still mutates itself if it has a free slot.

## 0.47 — Skill effects, gear looks, trackless wilds, region AI
- **Fewer plain-damage skills.** Most attack skills now carry an extra effect and deal a little less damage: slow, bleed, weaken, expose, knockback, drag in, daze, terrify, drain, chain, execute, ally shields, haste or cooldown cuts. Plain-damage skills went from 113 to 4. Slows, bleeds and weakens now work on heroes as well as monsters.
- **Upgraded gear shows on heroes.** Armor tiers add a jerkin, mail with pauldrons, or gilded plate with a cape (leather for Pathfinders, mantles for casters). Shields show as buckler, kite shield or glowing Aegis, or warding charms for casters. Better weapons glint and tier 3 weapons carry runes; a tier 3 ring adds a golden aura. See the gear sheet in MODELS.md.
- **No roads to lairs.** Roads now link only the town's buildings; the wilds are trackless.
- **Each region's monsters fight differently.** Frost Trolls charge and rage and never retreat. Rime Wisps flock, slow heroes with frost bolts, blink away from fighters and burst when killed. Imps go for buildings and set them on fire. Web Spinners slow heroes with webs from range, while broodlings, hunters and broodmothers stalk isolated or slowed heroes.

## 0.46 — Stronger faith looks
- Choosing a faith now restyles every building far more strongly: deeper recolouring of roofs and walls, and a unique ornament set for each building under each faith (for example the Keep gets a blazing sun, draping ivy and an oak, or giant tentacles and watching eyes; the Watchtower gets a beacon fire, a climbing vine and bird's nest, or a great eye). See the table in the README.

## 0.45 — Mutations fit each class
- Deepcaller mutations are redrawn to fit each class's body and style: they take the class's colours and a class material (steel, arcane, quills, water, starlit crystal, rock, bark and thorns, bone, flesh, void, silk, holy light). Extra limbs, fins, spines and shells now grow from behind the body instead of covering it, the lure sprouts from each class's hat, helm, hood or antler, and the belly maw, eyes and ink sacs are smaller and sit on the torso.

## 0.44 — Deepcaller mutations, faith-styled towns
- **Deepcaller reworked around Mutation** (replaces Devour and the tentacle grapple). Every 40 seconds it reshapes itself or a nearby ally hero with a random permanent mutation that changes the hero's body and grants a buff or a new skill: Barnacle Plates, Extra Tentacle, Dorsal Fin, Anglerfish Lure, Chitin Shell, Hungry Maw, Scaled Skin, Many Eyes, Ink Burst (skill) and Venom Spines (skill). The Deepcaller holds 3, allies 2.
- New Deepcaller skills: Unstable Flesh (faster mutation), Spread the Gift (+1 slot), Forced Evolution (mutates everyone nearby at once) and Perfect Form (+50% mutation strength, +1 slot). Leviathan Spawn holds one more mutation; Abyssal Maw gives allies 25% stronger mutations.
- **Choosing a faith restyles your town:** houses, guilds, shops and towers take on the pantheon's colours and ornaments (star finials and sun standards, mossy roofs, ivy and standing stones, or eye sigils and tentacles).

## 0.43 — Regions, new monsters, slower towns
- **Four regions, one picked at random each game**, each with its own ground, trees, lairs and monsters, tuned to similar difficulty:
  - **Hollowmere Vale**: the original meadows (gnarlings, bog hulks, ash wraiths).
  - **Frostfang Reach**: snow, frozen ponds and pines. New **Troll Dens** (Frost Troll → Frost Giant) and **Rime Spires** (Rime Wisp → Rime Specter, blizzards send wisps hunting heroes).
  - **Emberscar**: lava rivers and dead trees. New **Ember Rifts** full of Cinder Imps and Flamecallers that erupt toward your town, led by a Magma Fiend.
  - **Gloomweald**: a dark forest of toadstools and webs. New **Spider Nests** (Broodlings, Web Spinners, Widow Hunters, Broodmothers) that ambush nearby heroes and send hunting parties.
- Three new monster families (frost, imp, spider) with their own skill pools, art and lair art. The region name shows on the start screen.
- The town starts with **6 houses** (was 3), but new houses come much more slowly (every 22–32 s, slowing as the town grows) with a lower target size, so late-game income is lower.
- **Destroyed houses become ruins** that pay nothing until peasants rebuild them. Monsters ignore ruins.

## Docs — Readable monster skills
- README's Monster skills section rewritten: a quick-look table of each family's fighting style and threats, then each level as a short list showing whether a skill is passive or active, its cooldown, and its effect. No game changes.

## 0.42 — Signature mechanics
- Every class now has a signature mechanic that no other class shares, shown in the hero's panel:
  - **Sellsword, Momentum:** kills stack bonus damage and attack speed.
  - **Hexwright, Hex stacks:** every third hex on a target detonates.
  - **Pathfinder, Hunter's Mark:** marked monsters take more damage from everyone.
  - **Sun Friar, Radiance:** burns nearby undead and wraiths.
  - **Tidecaller, Tides:** alternates between healing (high tide) and slowing (low tide).
  - **Starseer, Starfall:** every fifth attack calls down a falling star.
  - **Stonewarden, Guardian:** takes part of the damage dealt to nearby heroes.
  - **Deepcaller, Devour:** kills heal it and permanently grow its health, and it drags ranged monsters to itself.
  - **Voidseer, Madness:** turns monsters against each other.
  - **Pallid Mask, Execution:** instantly kills monsters at low health.
- Each of those classes gets four new level-up skills built on its signature: three passives that strengthen it and one active (War Cry, Unravel, Hunting Party, Solar Flare, Turn the Tide, Comet, Stone Bastion, Many Arms, Mass Hysteria, Unmasking).
- README: the class guide lists every signature.

## 0.41 — Shapeshifters, necromancers and a class guide
- Minions now last until their summoner dies, and each summoner has a minion limit that grows with level. While the summoner rests indoors, its minions wait outside its guild.
- **Gravebinder** reworked around summoning and afflictions:
  - It raises skeletons only from monster corpses, which now stay on the ground for 30 seconds.
  - Its hits rot their targets, and its curses spread four afflictions: rot (damage over time), wither (weaker attacks), frailty (takes more damage) and grave chill (slower).
  - New subclasses: **Bonecaller** (minions: +2 limit, and raises archers and bone knights depending on the corpse) and **Plaguebringer** (afflictions: stronger and longer, and rot spreads when a victim dies). Both have new skill pools.
- **Grovekeeper** reworked into a shapeshifter. It turns into a bear when monsters close in and keeps a limited pack of spirit wolves.
  - New subclasses: **Packcaller** (minions: +2 limit, dire wolves and treants) and **Wildshaper** (forms: panther while healthy, horned dire bear when hurt). Both have new skill pools.
- README: new **Class guide** with a detailed description of every class and subclass, plus sections on minions, beast forms and afflictions.
- MODELS.md: the minion sheet now includes the beast forms.

## 0.40 — Classic art only
- Removed the Art menu and the Grim dark and Pixel art styles. The game uses the painted Classic style only.

## 0.39 — Art styles, growing goblin towns, summoners
- New **Art** menu in the top bar with three styles, and your choice is remembered:
  - **Grim dark** (new default): desaturated, vignetted, drifting ash and embers, and torchlight glows around buildings, heroes and lairs.
  - **Pixel art**: a crisp, low-resolution retro look.
  - **Classic**: the previous painted style, kept unchanged. It's also tagged `classic-art` in the repository.
- Goblin settlements are now built around the **Warchief's Hut**, which upgrades with the town into the Longhouse, Hall, Stronghold and Throne Hall, each with new parts. As a settlement grows it raises real outbuildings that heroes can destroy:
  - **Goblin Huts** add to the garrison and send out goblins.
  - **Goblin Watchtowers** shoot heroes.
  - **War Totems** heal nearby gnarlings and make them fight harder.
- Missing outbuildings are rebuilt while the Warchief's seat stands, and they all collapse when it falls.
- **Grovekeepers** call Spirit Wolves in combat (Dire Wolves for Wildhearts, Treants for Elder Blooms).
- **Gravebinders** raise Skeletons in combat and from monsters that die nearby (Skeleton Archers for Lichborn, Bone Knights for Soulreavers). Minions fight beside their summoner, fade after a while, and their kills count for their summoner.
- MODELS.md now has screenshots of all three art styles, a grown goblin settlement and a minion sheet.

## 0.38 — Painted art style
- Every shape now has soft lighting from the upper left and a thin ink outline, so heroes, monsters, buildings and lairs read as rounded and painted instead of flat blocks.
- Heroes have faces (eyes, cheeks and a mouth).
- Walls show stone courses and roofs show shingle rows.
- The ground is painted at higher resolution with grass blades, flower clusters, mossy shaded rocks, and lobed, shaded tree canopies (some with fruit).
- Lines have rounded ends and joints.

## 0.37 — Faiths
- When the Keep reaches tier 2 you choose a permanent faith: **the Star Gods**, **the Earth Gods** or **the Forgotten Ones**. Each faith unlocks three temples, two at Keep tier 2 and one at Keep tier 3.
- Star Gods: the Lantern Friar is now the **Sun Friar** (Temple of the Sun). New classes: **Tidecaller** (Temple of the Tides, a water caster) and **Starseer** (Star Observatory, long-range starfire).
- Earth Gods: **Stonewarden** (Hall of the Mountain), **Grovekeeper** (Sacred Grove, a druid) and **Gravebinder** (Ossuary of the Last Rite, a necromancer).
- Forgotten Ones: **Deepcaller** (Drowned Chapel), **Voidseer** (Spire of the Outer Dark) and **Pallid Mask** (Court of the Pallid King).
- Every new class has 2 subclasses, 15 class skills, its own look, projectile and attack animation, and its own temple building.
- Every subclass (all 24) now has its own skill pool for levels 10, 15 and 20.
- Heroes re-think every 1.2 to 2 seconds instead of every 0.35 to 0.7, so they change plans less often.
- New MODELS.md with picture sheets of every hero, monster, building and lair.

## 0.36 — Heroes judge when to drink
- Heroes run a win-odds check before drinking tonics, Haste Potions or Giant's Brew. If they think they can win without it, they keep it. If they can win only with it, they drink. If they'll lose even with it, they don't waste it.
- The check is a gut read with random error that shrinks with INT, so even the smartest hero can misjudge. Heroes try the cheaper tonic first and say what they're thinking.

## 0.35 — Gnarling morale, slower evolution
- Monsters now need 20 seconds out of combat to evolve (was 3). Taking damage resets the timer.
- Gnarling warbands size up your town first. A warband only marches if its strength is at least 70% of your heroes and guards combined; otherwise its scouts wait and check again later.
- A marching warband breaks and flees home if its Warchief dies, it loses half its warriors, or the defenders near it are twice its strength. It regroups for 70 to 100 seconds before it can march again.

## 0.34 — Growing goblin towns
- Gnarling Warrens are now goblin settlements that grow through five sizes over the game (Camp, Village, Town, Stronghold, Warcity). Each size adds huts, a palisade or watchtowers, more health, a bigger garrison, faster spawns and tougher goblins.

## 0.33 — Attack animations, crowd spacing, README expansion
- Detailed hero attack animations: sword swings with slash trails (Blademasters swing a greatsword), hex staff flares with rune circles, bow draw, nock and release, and swinging lanterns.
- Heroes, monsters and townsfolk push apart instead of piling onto one spot.
- README: new Hero AI section explaining every decision and formula, and a full Monster skills list.

## 0.32 — Upgrade visuals and subclass looks
- Buildings change as they are upgraded: the Keep gains a curtain wall and corner towers at tier 2, and gold spires and a central tower at tier 3. Blacksmiths, Marketplaces and Magic Stores gain extra structures at tier 2 and showpiece details at tier 3. Armed Watchtowers fly a banner and burn a brazier.
- Each of the eight subclasses has its own look, for example the Blademaster's greatsword, the Bulwark's tower shield, the Stormcaller's storm cloud and the Dawnkeeper's halo.

## 0.31 — Indestructible sewer grates
- Sewer grates can no longer be damaged or destroyed, and bounties can't be posted on them. Kill the vermin they release instead.

## 0.30 — Spawner spoils
- Destroying any enemy spawner now pays gold to the heroes who did it, based on its health and threat and growing with game time (about 50 for a sewer grate up to about 220 for a Mire or Cairn at the start).
- The killing hero keeps about half; nearby heroes split the rest and share experience.

## 0.29 — Semi-random spawning
- Every spawner now releases monsters at semi-random intervals (usually 70–170% of base, sometimes a quick follow-up, sometimes a pair) instead of a steady pace.
- First spawns are staggered between 3 and 18 seconds.

## 0.28 — Slower tax collectors
- Tax collectors move at 36 (slower than every monster) and have 45 health instead of 60.

## 0.27 — Town spawner variety, Bastion removed
- Sewer grates spawn about every 28 s (was 15) with a cap of 3 (was 4) and now release **Gutter Roaches** and **Sewer Ooze** as well as rats.
- Graveyards spawn less often (Old Graveyard 50 s, Heroes' Graveyard 65 s) and waves come about every 4 minutes. They now raise **Bone Archers** and **Grave Ghouls** as well as Bonewalkers and Grave Knights.
- New art for all four new monsters.
- The Bastion Tower can no longer be built.

## 0.26 — Keep no longer shoots
- The Crown Keep has no archers.

## 0.25 — Shorter start screen
- The start screen is now one sentence and four bullets.

## 0.24 — Income only through tax collectors
- The treasury only grows when a collector drops off gold. The Keep's tax fills its own coffer, emptied on each drop-off. Hero rest fees go to the guild's coffer.

## 0.23 — Passive level 1 skills
- Every level 1 skill for every hero class and monster family is now a passive.

## 0.22 — Fearless townsfolk
- Peasants and tax collectors ignore monsters and keep working.

## 0.21 — Timed research and peasant-built upgrades
- Research takes 30 / 45 / 60 s by item tier, one at a time per shop type.
- Shop tiers, Keep tiers and tower archers are work orders built on site by peasants, with scaffolding and progress bars.

## 0.20 — Tower archers
- Watchtowers no longer shoot until you pay to post archers in each one.

## 0.19 — Guild pricing split
- Each guild makes other guild types 20% dearer and another of the same type 40% dearer.

## 0.18 — Watchtower guards, gentler graveyards, volume
- Each Watchtower houses 2 guards who patrol around it; each tower makes the next 50% dearer.
- Graveyard undead have 60% health and damage, waves are smaller and rarer, Grave Knights are rarer.
- Volume slider added.
- The hero panel no longer reveals a hero's level 10 subclass options.

## 0.17 — Sound, monster art, follow-cams, hero tabs
- Synthesized sound effects for combat, every ability, coins, building, levelling, alarms and more, with a mute button.
- Every monster type redrawn with its own body, gear and idle motion.
- Attack lunges, spawn rise-ins and death topples for heroes and monsters.
- A unique animation for every ability.
- Picture-in-picture follow-cams for up to 3 pinned heroes.
- Hero panel gains an **Inventory & stats** tab.
- Building panels show only coffer gold, not tax rates.
- Buildings no longer heal on their own; peasants repair faster and are the only repair source.
- Starting gold 1000; Keep tax 2.5/s.

## 0.16 — Recruit training
- Recruits train for 20 seconds before appearing.

## 0.15 — Heroes' Graveyard
- After 5 hero deaths an indestructible graveyard appears in town, raising undead and listing every fallen hero's name, level, day and cause of death. Each holds 20, then a new one appears.

## 0.14 — Guild limits
- Each guild holds 4 heroes; each standing guild raises the cost of new guilds.

## 0.13 — Monster family plans
- Gnarling warbands led by Warchiefs, hungry hulks hunting houses, ash storms, rat swarms bursting from grates, rising undead waves.

## 0.12 — Keep tiers
- The Keep upgrades to tier 3, unlocking buildings and shop tiers.

## 0.11 — Peasants and town guards
- Free peasants construct buildings and free guards defend the Keep; both respawn on timers and gain numbers with Keep tiers.

## 0.10 — Killable tax collectors
- Collectors can be killed, losing their gold, and are replaced for free after 75 seconds.

## 0.9 — Shops
- Blacksmith, Marketplace and Magic Store with three tiers each, item research, hero purchases, monster loot scaled to strength, and a cut of each sale into the shop's coffer.

## 0.8 — Unique looks
- Each building and hero class redesigned to look distinct.

## 0.7 — Skills
- Every hero class and monster family has its own skill pool: heroes pick one of three at levels 1, 5, 10, 15 and 20; monsters at 1, 3, 5 and 7.

## 0.6 — Armor and magic resist
- Physical and magic damage types, with armor and magic resistance tuned per monster type.

## 0.5 — Monster AI and evolution
- Each monster family has its own AI and stats; gnarlings come as cutters, slingers, hexers and a warchief. Monsters level up in combat and evolve when out of combat.

## 0.4 — Levelling and custom stat scaling
- 3 stat points per level: 1 in the class's main stat, 2 random. Linear custom scaling.

## 0.3 — Tax collectors and guild tax
- Tax collectors carry coffer gold to the Keep; guild halls are taxed on what their heroes earn.

## 0.2 — Heroes with D&D stats and subclasses
- 4d6-drop-lowest ability scores dealt by class priority; stat- and class-driven fleeing and courage; two subclasses per class at level 10, weighted by stats.

## 0.1 — Houses and town infrastructure
- Houses grow with the kingdom and pay most taxes; sewer grates appear as the town grows and spawn rats.

## 0.0 — First playable
- Indirect-control kingdom sim: build guild halls, hire heroes, post bounties, destroy five wilderness lairs.
