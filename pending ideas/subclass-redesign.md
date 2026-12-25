# Pending idea: hero subclass redesign

**Built in Unity 0.8.0. The browser game does not have it yet.** These are the design notes, written against version 0.93.0 on December 23, 2026 and revised on December 24. The skills went in as written here. The base numbers of 14 subclasses were raised after testing, so where they differ, `tools/unity/redesign.mjs` has the ones in use.

Eleven of the 13 classes keep their class ability, and each of their subclasses gives it a new twist. The other two become new class designs: the Pallid Mask turns into the Player, and the Starseer into the Fallen Star. Across all 26 subclasses, 75 of the 81 subclass passives are replaced or reworked into effects you can see in a fight. The flat damage and health bonuses that now define most subclasses shrink to make room.

Three rules shape every change:

- **A guaranteed twist at level 10.** Becoming a subclass changes how the class ability works, right away. Skills are random picks, one of three at each of levels 10, 15 and 20, so about 30% of heroes never learn a subclass passive. The twist makes sure every hero still feels different.
- **Passives that do something.** A new passive has a trigger and a visible result. Six passives stay as they are because they already build on the class ability.
- **No new controls.** Everything fires on its own, since you never command heroes.

The active skills stay as they are, except for two on the Abyssal Maw, which becomes a support, and all of the Pallid Mask’s and the Starseer’s.

## What a hero learns at each level

Every hero learns five skills, and each level has its own job. The first two come from the class and the last three from the subclass. Where this plan and the notes below differ, the plan wins. It was added on December 25, 2026 and is not fully in the game yet.

| Level | From | What the hero gets | What it is for | Unity 0.9.5 compared with the plan |
| --- | --- | --- | --- | --- |
| 1 | Class | A passive | Makes each hero unique from the start | All 39 are passives, but 21 only raise plain stats such as damage or armor |
| 5 | Class | A skill | Plays with the base class and its class ability | Only 4 of 39 clearly build on the class ability: Call of the Wild, Rise Again, Burn Bright and Cue |
| 10 | Subclass | The subclass and its first skill | Shows what the subclass does | 47 of 78 are active and 31 are passives |
| 15 | Subclass | A passive | Deepens how the subclass plays | 33 of 78 are passives, and the other 45 are being changed |
| 20 | Subclass | An ultimate skill | The high point of the subclass | 47 of 78 are active and 31 are passives |

With a passive guaranteed at level 15, no hero misses out on a subclass passive. The subclass twist at level 10 stays, alongside the level 10 skill.

## Subclass roles, today and proposed

Today 20 of the 26 subclasses are mainly “more damage” or “harder to kill”, including 11 of the 12 melee ones. In version 0.93.0, 67 of the 81 subclass passives only raise plain stats such as damage, health, armor or critical chance. Among the melee subclasses, only the Assassin has a passive that touches its class ability.

| Class | First subclass | Second subclass |
| --- | --- | --- |
| Sellsword | **Blademaster:** damage → duelist who builds up on one foe | **Bulwark:** tank → turns hits taken into a shockwave |
| Stonewarden | **Mountainheart:** tank → grows a stone shell by guarding others | **Quakefist:** damage → disrupts crowds and breaks lairs |
| Deepcaller | **Leviathan Spawn:** tank → grows, grabs and drags | **Abyssal Maw:** damage → support who mutates the whole party |
| Thief | **Assassin:** damage → ambusher who slips in and out | **Shadowshot:** damage → trickster who hits hardest from far away |
| Pallid Mask | **Masked Duelist, now Tragedian:** damage → repeats the damage your heroes deal to a crowd | **Tattered Saint, now Cassilda’s Voice:** tank → slows a crowd to a crawl while its song heals |
| Sun Friar | **Dawnkeeper:** healer → shields, cleansing and daylight | **Battle Friar:** damage → walking bonfire that heals others |
| Hexwright | **Stormcaller:** damage → lightning that jumps between foes | **Runeward:** tank → bursts that shield and silence |
| Pathfinder | **Deadeye:** damage → lone hunter who ramps up on one big target | **Thornwarden:** tank → trapper who slows groups |
| Tidecaller | **Stormtide:** damage → pushes and pulls the crowd | **Moonwell:** healer → healing pools on the ground |
| Starseer | **Astromancer, now Meteor Knight:** damage → dives onto the back row, each landing harder than the last | **Starward, now Evening Guard:** tank → lands in the crowd and draws its attacks |
| Grovekeeper | **Packcaller:** beasts → one coordinated pack | **Wildshaper:** shapeshifter → every change of form is an attack |
| Gravebinder | **Bonecaller:** minions → minions that earn promotions | **Plaguebringer:** afflictions → a real contagion |
| Voidseer | **Outer Herald:** damage → madness that spreads | **Mindwarden:** tank → turns monsters into bodyguards |

## Melee classes

The six classes that fight in melee today change the most. All numbers are starting points for testing.

### Sellsword

**Momentum today:** each kill gives a stack, up to 5. A stack adds 6% damage and 4% attack speed, and all stacks are lost after 8 seconds without a foe.

- **Blademaster twist, Flowing Blade:** every third hit in a row on the same foe also gives a Momentum stack, so it builds up against a single tough monster too. At full Momentum its swings also cut foes within 45 px for 40% damage. Base bonus: damage +45% → +25%, attacks 15% → 10% faster.
- **Bulwark twist, Stand Firm:** it gains a stack for every 3 hits it takes, as well as from kills. Each stack cuts the damage it takes by 4% and no longer adds damage or speed. Base bonus: health +60% → +40%, damage taken −30% → −10%.

| Subclass | Level | Replaces | New passive | What it does |
| --- | --- | --- | --- | --- |
| Blademaster | 10 | Keen Edge | Parry | Every 5 s it blocks the next melee hit completely and strikes back for 120% damage |
| Blademaster | 15 | Duelist | Unfinished Business | Momentum carries over between fights, fading by one stack every 4 s instead of vanishing |
| Blademaster | 20 | Sword Saint | Perfect Cut | A kill at full Momentum makes all its skills ready again, at most once every 8 s |
| Bulwark | 10 | Thick Plate | Shove Back | Every fourth hit it takes, it shoves the attacker back 25 px and stuns it for 0.8 s |
| Bulwark | 15 | Iron Will | Cover the Retreat | Monsters chasing a hero who is falling back within 120 px turn on the Bulwark instead |
| Bulwark | 20 | Fortress | Break the Wave | At full Momentum it spends every stack on a 90 px shockwave: 40% damage per stack, a 40 px knockback, and 4% of its health back per stack. At most once every 12 s |

### Stonewarden

**Guardian today:** it takes 25% of the damage dealt to heroes within 90 px onto itself.

- **Mountainheart twist, Bedrock Shell:** it enters each fight with a shell of stone that absorbs damage worth 10% of its health. Half of all the damage it takes for others through Guardian is added to the shell, up to 25% of its health. The shell crumbles 8 seconds after the fight ends. Base bonus: health +70% → +50%, damage taken −35% → −20%.
- **Quakefist twist, Aftershock:** damage it takes through Guardian is stored in its fists. Every fourth hit slams the ground, striking foes within 60 px for 60% damage plus half of what it has stored. The store holds up to 3 times its attack damage. Base bonus: damage +50% → +20%.

| Subclass | Level | Replaces | New passive | What it does |
| --- | --- | --- | --- | --- |
| Mountainheart | 10 | Deep Roots | Stone Splinters | When its shell is broken, shards hit foes within 70 px for 80% damage and slow them by 30% for 3 s |
| Mountainheart | 15 | Ore Veins | Unmoved | While its shell holds, it can’t be stunned, slowed or knocked back |
| Mountainheart | 20 | Mountain Form | Petrify | A killing blow turns it to stone instead. It can’t act or be hurt for 4 s, then wakes with 25% health. Once every 90 s |
| Quakefist | 10 | Rock Knuckles | Cracked Ground | Each slam leaves broken ground for 5 s that slows monsters by 30% |
| Quakefist | 15 | Momentum | Rolling Quake | Each monster hit by a slam cuts its skill cooldowns by 0.5 s, up to 2.5 s per slam |
| Quakefist | 20 | Earthbreaker | Lairbreaker | Slams hit lairs and goblin towers twice as hard, and stop a lair from spawning for 6 s |

Replacing the Quakefist’s Momentum also ends a name clash with the Sellsword’s class ability.

### Deepcaller

**Mutation today:** it grows up to 3 permanent mutations of its own (4 as Leviathan Spawn) and can give 2 more to allies.

- **Leviathan Spawn twist, Ever Growing:** it keeps the extra slot, and each mutation now also makes it visibly bigger. Every mutation adds 10 px of reach, and its swings hit every other foe in reach for 35% damage. Base bonus: health +70% → +45%, damage taken −30% → −15%.
- **Abyssal Maw twist, Gift of the Deep:** when a monster dies within 160 px, no matter who killed it, a hero nearby gets a random temporary mutation for 25 seconds. It goes to the hero with the fewest, at most once every 5 seconds, and each hero can hold 2. It can also give 4 permanent mutations to allies instead of 2, and its gifts stay 25% stronger. Base bonus: damage +50% → +10%, attacks 15% faster → none, health none → +20%.

| Subclass | Level | Replaces | New passive | What it does |
| --- | --- | --- | --- | --- |
| Leviathan Spawn | 10 | Barnacle Hide | Barnacle Crust | Carries 3 crusts. Each absorbs 60% of one big hit (over 8% of its health) and breaks off, then regrows in 10 s |
| Leviathan Spawn | 15 | Tidal Bulk | Dragged Under | A monster within reach that turns on another hero is dragged back and forced to fight it, once every 3 s |
| Leviathan Spawn | 20 | Kraken Form | Kraken Arms | Every 10 s it grabs the 2 nearest ranged monsters within 200 px and pulls them into melee |
| Abyssal Maw | 10 | Rows of Teeth | Shared Flesh | Every mutation it gives also heals that hero for 12% of their health |
| Abyssal Maw | 10 | Frenzy of the Deep | Tailored Gift | Its gifts suit the hero instead of being random: a shell or plates for melee heroes, an extra tentacle or a lure for ranged ones |
| Abyssal Maw | 15 | Blood in the Water | Shed Flesh | A nearby hero who drops below 30% health casts off a temporary mutation, healing 25% and stunning foes within 60 px for 1 s. Once every 20 s per hero |
| Abyssal Maw | 20 | Maw of the Sleeper | One Flesh | Heroes within 160 px share the bonuses of its own permanent mutations at half strength |

All five of the Abyssal Maw’s active skills deal damage today, so two change to fit its new support role:

- **Level 15, Feeding Frenzy → Spawning Tide:** every 18 s in a fight, every hero within 160 px gets a temporary mutation for 12 seconds.
- **Level 20, Thrashing Horror → Communion of Flesh:** every 25 s in a fight, it heals each hurt hero within 160 px by 8% of their health for each mutation they carry.

### Thief

**Backstab today:** dagger hits on a monster that is fighting someone else deal 60% more damage. Crossbow bolts never backstab.

- **Assassin twist, From the Shadows:** when it picks a new target it vanishes for up to 3 seconds and closes in unseen. The first dagger strike out of hiding always backstabs. Once every 12 seconds. Base bonus: dagger damage +50% → +25%.
- **Shadowshot twist, Long Shot:** bolts hit harder the farther they fly, from no bonus at 60 px up to 40% more damage at its full range of 190 px. Bolts never backstab; only its daggers do. Base bonus: bolt damage +45% → +30%.

| Subclass | Level | Replaces | New passive | What it does |
| --- | --- | --- | --- | --- |
| Assassin | 10 | Killer Instinct | Open Wounds | Backstabs leave a bleed for 25% damage per second over 4 s |
| Assassin | 15 | Cold Blood stays |  | +50 points of backstab damage and +10% damage |
| Assassin | 20 | Perfect Kill | Clean Getaway | After a backstab kill every monster loses track of it, and From the Shadows is ready again |
| Shadowshot | 10 | Steady Aim | Decoy | When a monster gets within 45 px it leaps back and leaves a dummy that monsters attack for 3 s. Once every 14 s |
| Shadowshot | 15 | Eagle Eye | Loose Purse | The first bolt to hit each monster from more than 120 px away knocks 3 to 8 extra gold out of it |
| Shadowshot | 20 | Deadshot | Pinned Shadow | Every fifth bolt pins its target in place for 1.5 s. Bolts always get the full Long Shot bonus against a pinned monster |

### Pallid Mask

**Execution today:** a hit that leaves a monster below 12% health kills it, and the Pallid Mask attacks faster for 3 seconds.

The Pallid Mask is one of two classes replaced as a whole. It becomes **the Player**, an actor who performs *The King in Yellow* in the middle of a battle. The first act leaves monsters slow and distracted, and the second act destroys them. It does little damage itself, but makes everything your other heroes do to a crowd count again.

**New class ability, The Two Acts** (every 16 s):

1. **Act I, 5 seconds:** up to 6 monsters within 110 px become the audience. They move 70% slower, attack half as often and take twice as long to ready their skills. They still fight back, and hitting them doesn’t break the spell. The Player can’t move or attack while it performs.
2. **Act II:** each monster in the audience takes 35% of the damage heroes dealt it during Act I a second time, all at once.

Leaders are slowed half as much. A monster that has seen the play can’t join another audience for 20 seconds. Stunning or killing the Player ends the show with no Act II.

**Stats:** its key stats become CHA and INT. It has light armor, low health and medium range instead of fighting in melee.

**How it behaves:**

- It looks for fights with at least 3 monsters and 2 other heroes. It waits about 130 px back until the monsters bunch up, then walks in and starts.
- It never abandons a performance, even if finishing Act I kills it.
- It likes lair bounties once two heroes are already going, and ignores scouting bounties.
- When idle it rehearses in the Tavern, where it can find heroes to follow.
- Two Players never perform to the same crowd.

**Subclasses:**

- **Cassilda’s Voice (CHA), support, replaces the Tattered Saint:** Act I becomes a song. While it lasts, heroes within 110 px heal 2% of their health per second and can’t be frightened.
- **Tragedian (INT), burst damage, replaces the Masked Duelist:** Act II repeats 60% of the damage instead of 35%, but Act I has an audience of only 4 monsters and lasts 4 seconds.

A Player learns one of the three skills at each level, picked at random. Skills with a cooldown in brackets are used between performances. The rest are passive.

| Class or subclass | Level | Skill | What it does |
| --- | --- | --- | --- |
| Player | 1 | Innocent Opening | Monsters don’t target the Player until it attacks or performs |
| Player | 1 | Prologue | Its attacks slow their target by 20% for 3 s, which helps a crowd bunch up |
| Player | 1 | Standing Room | 2 more monsters can join the audience |
| Player | 5 | Cue (every 12 s) | Pulls one monster from up to 180 px away toward the Player, and it always joins the next audience |
| Player | 5 | Prompter (every 14 s) | Whispers a hero their next line, so the skills of the nearest hero in a fight are ready 3 s sooner |
| Player | 5 | Trapdoor (every 14 s) | When a monster gets within 45 px, the Player drops out of sight and comes up 110 px away |
| Cassilda’s Voice | 10 | Lost Carcosa | Heroes heal for 10% of the damage they deal to the audience |
| Cassilda’s Voice | 10 | The Hyades Shall Sing | The song’s healing lingers for 4 s after Act I ends |
| Cassilda’s Voice | 10 | Camilla’s Answer (every 12 s) | A single verse heals the most hurt hero within 160 px for 15% of their health and frees them from slows |
| Cassilda’s Voice | 15 | My Voice Is Dead | Falling below 30% health silences the song and stuns monsters within 120 px for 2 s, once every 30 s |
| Cassilda’s Voice | 15 | Strange Moons | Heroes who hear the song can’t be stunned or slowed |
| Cassilda’s Voice | 15 | Black Stars | The audience’s attacks miss a quarter of the time, or 40% of the time at night |
| Cassilda’s Voice | 20 | Unsung | The first hero who would die during Act I stays at 1 health until the act ends |
| Cassilda’s Voice | 20 | Cloud Waves | The song reaches heroes within 200 px, and mends your buildings there by 1% per second |
| Cassilda’s Voice | 20 | Last Verse (every 30 s) | When 2 or more heroes within 160 px are below 40% health, it heals every hero there for 25% at once |
| Tragedian | 10 | Stage Blood | The audience bleeds for 4 s after Act II |
| Tragedian | 10 | Foreshadowing | Damage heroes dealt the audience in the 3 s before the show also counts toward Act II |
| Tragedian | 10 | Prop Dagger (every 8 s) | Throws a dagger for 200% damage, or 300% against a monster that saw the play in the last 20 s |
| Tragedian | 15 | Curtain Call | Each monster killed by Act II brings the next show 2 s closer |
| Tragedian | 15 | Tragic Flaw | The strongest monster in the audience gets the lead role. Act II repeats 90% of the damage dealt to it |
| Tragedian | 15 | Chorus | A quarter of the Act II damage also hits monsters within 50 px that weren’t in the audience |
| Tragedian | 20 | The King Takes the Stage | Monsters that survive Act II flee for 3 s |
| Tragedian | 20 | The Unwritten Act | If Act II kills 2 or more monsters, a third act deals half its damage again to the survivors, once per show |
| Tragedian | 20 | Bring Down the Curtain (every 24 s) | Drops the curtain on a crowd for 220% damage within 90 px. Whatever it hits joins the next audience, even past the limit |

All of the Pallid Mask’s current skills go, because they are built for a duelist. The Court of the Pallid King, its god powers and the yellow robes stay. The three ideas not chosen are in [the Pallid Mask concepts](https://claude.ai/artifact/PwZhaffo2Zw7BoaEqFFJDR).

### Sun Friar

**Radiance today:** it burns undead and wraiths within 90 px every second. Against every other monster it does nothing.

- **Dawnkeeper twist, Overflowing Light:** healing past full health becomes a shield worth up to 10% of the hero’s health for 6 seconds. It still heals everyone nearby at once. Base bonus: healing +70% → +50%.
- **Battle Friar twist, Burning Zeal:** Radiance burns every monster, at half strength on those that aren’t undead or wraiths. A quarter of the burn damage heals the most hurt hero nearby. Base bonus: damage +80% → +40%, health +35% → +30%.

| Subclass | Level | Replaces | New passive | What it does |
| --- | --- | --- | --- | --- |
| Dawnkeeper | 10 | Radiance | Purifying Light | Its heals also remove one affliction, such as rot or a slow |
| Dawnkeeper | 15 | Halo | Warm Glow | Radiance also restores 1% health per second to every hero inside it |
| Dawnkeeper | 20 | Saint of Dawn | Daybreak | Monsters within 140 px lose their night bonus. By day, Radiance reaches 140 px |
| Battle Friar | 10 | Zeal | Sunbrand | Its mace brands the target for 5 s. Radiance burns a branded monster twice as hard, from up to 200 px away |
| Battle Friar | 15 | Crusader Plate | Martyr’s Fire | Radiance widens as it gets hurt, from 90 px at full health to 150 px at 30% |
| Battle Friar | 20 | Avatar of Light | Noonday | Every 8 s in a fight Radiance flares, burning for triple damage and stunning for 1 s |

Replacing the Dawnkeeper’s Radiance passive also ends its name clash with the class ability.

## Ranged and caster classes

Grovekeeper and Gravebinder already have distinct subclasses, so they keep more of what they have. The Starseer changes the most: it becomes a melee class.

### Hexwright

**Hex stacks today:** every hit marks a monster, splash included. The third mark bursts for 120% damage within 45 px. Splash marks whole crowds at once, which is why the class leads group damage by so much.

- **Stormcaller twist, Arc Hexes:** the third mark no longer blasts an area. It strikes its target for 120% and jumps to the 3 nearest foes within 100 px for 70%, marking each. Splash damage no longer marks, and a monster can burst only once a second. Base bonus: damage +40% → +25%, splash stays 60% wider.
- **Runeward twist, Ward Runes:** its bursts deal 40% less damage, but shield the 2 most hurt heroes within 140 px. Each shield absorbs half the burst’s damage and lasts 6 seconds. Splash no longer marks. Base bonus: health +50% → +35%, damage taken −25% → −15%.

| Subclass | Level | Replaces | New passive | What it does |
| --- | --- | --- | --- | --- |
| Stormcaller | 10 | Static Charge | Conductor | Arcs hit slowed monsters 50% harder, so it pairs with Tidecallers and Thornwardens |
| Stormcaller | 15 | Storm Speed | Ride the Lightning | When a monster gets within 45 px it flashes 110 px away and marks every foe it left behind. Once every 12 s |
| Stormcaller | 20 | Eye of the Storm | Gathering Storm | After 10 bursts in one fight a storm forms for 6 s, striking a random marked monster for 60% damage every half second |
| Runeward | 10 | Runed Skin | Rune of Silence | A burst stops the monsters it hits from using skills for 3 s |
| Runeward | 15 | Inscribed | Reflecting Rune | A monster that breaks one of its shields takes a hex mark |
| Runeward | 20 | Runic Mastery | Rune Circle | After 3 s standing still it draws an 80 px circle that lasts 10 s. Inside it, shields don’t expire and hexes burst at 2 marks |

### Pathfinder

**Hunter’s Mark today:** its current target takes 20% more damage from every hero.

- **Deadeye twist, Kill Order:** other heroes still deal 20% more damage to its marked target. The Deadeye itself deals 30% more, plus 10 points for each hit in a row, up to 100% more. When the target dies, its next target starts with half the bonus it had built up, and never less than 30%. Base bonus: damage +50% → +30%, range stays +40.
- **Thornwarden twist, Briar Mark:** its second arrow marks a second monster, and marked monsters move 20% slower. Base bonus: health +35% → +25%, and it still fires two arrows.

| Subclass | Level | Replaces | New passive | What it does |
| --- | --- | --- | --- | --- |
| Deadeye | 10 | Steady Breath | Held Breath | After 2 s without moving, its next arrow passes through every monster in its path. Then it must settle again |
| Deadeye | 15 | Sniper | First Blood | Its first arrow at a monster nobody has hurt yet deals 250% damage |
| Deadeye | 20 | Eagle Spirit | Bounty Hunter | Its own mark bonus grows twice as fast on a monster with a bounty, and it finds monster bounties 50% more tempting |
| Thornwarden | 10 | Bramble Hide | Briar Patch | When a monster gets within 60 px it drops thorns that root everything within 40 px for 1.5 s. Once every 10 s |
| Thornwarden | 15 | Wild Spirit | Trailblazer | Heroes within 150 px travel 15% faster outside fights and can’t be slowed |
| Thornwarden | 20 | Warden of the Wood | Living Thicket | When a marked monster dies, thorns burst from it. Monsters within 70 px are marked and slowed by 40% for 3 s |

### Tidecaller

**Tides today:** the tide turns every 10 seconds. At high tide its hits heal nearby heroes, and at low tide they slow foes.

- **Stormtide twist, Push and Pull:** low-tide hits drag every splashed foe 12 px toward the target, bunching them up. High-tide hits push them 12 px away from the Stormtide. Base bonus: damage +40% → +25%, splash stays 60% wider.
- **Moonwell twist, Moon Pool:** each time the tide turns it leaves a 60 px pool under the most hurt hero for 8 seconds. High-tide pools heal 3% health per second, and low-tide pools slow monsters by 30%. It still heals everyone nearby at once. Base bonus: healing +80% → +50%.

| Subclass | Level | Replaces | New passive | What it does |
| --- | --- | --- | --- | --- |
| Stormtide | 10 | Salt Spray | Turning Tide | Each time the tide turns during a fight, a wave hits every foe within 90 px for 80% damage |
| Stormtide | 15 | Storm Surge | Drowning Grip | The third low-tide hit on a monster holds it in place for 1.5 s, once every 8 s per monster |
| Stormtide | 20 | Wrath of the Sea | Storm Tide | After a kill, both tides run at once for 3 s |
| Moonwell | 10 | Silver Tide | Slack Water | A hero it heals while below 30% health also takes 25% less damage for 3 s |
| Moonwell | 15 | Pale Light | Moonlit Night | At night its pools are twice as wide |
| Moonwell | 20 | Mother Moon | Ever-full Well | Pools last 16 s and overlapping pools add up. At most 3 at once |

### Starseer

**Starfall today:** every fifth attack calls down a star for 200% damage within 70 px.

The Starseer is the second class replaced as a whole. It becomes **the Fallen Star**, a knight made of starlight who drops out of the sky onto the enemy’s back row. It arrives blazing and slowly burns down. The old class called stars down. This one is the star that came down and stayed to fight.

Its job is breaking the back line. Other melee heroes hit whatever is in front of them, while the Fallen Star leaps over the front row to reach Hexers, Slingers and Bone Archers. It also gives the Star Gods a real front-line fighter.

**New class ability, Falling Star** (every 12 s):

1. **The landing:** it leaps to a monster up to 260 px away, deals 180% magic damage within 45 px and stuns what it hits for 1 second.
2. **The shine, 5 seconds:** it takes 40% less damage.
3. **The dim:** until the next leap it has only its ordinary armor, so it needs to kill quickly.

Its sword deals physical damage and its landing deals magic damage, so few monsters resist both.

**Stats:** its key stats become STR and WIS. It has medium health and armor and fast attacks, and it fights in melee instead of at long range.

**How it behaves:**

- It goes for healers first, then archers and casters. It only fights front-row monsters if nothing else is left.
- It waits until another hero has the monsters’ attention, then leaps.
- While shining it is as brave as a Stonewarden. When dim it cuts its way back to the nearest hero.
- It likes bounties on ranged monsters and goblin villages, and doesn’t mind long trips.
- In a raid it goes for the archers and healers behind the main group.
- It leaps even when nobody can follow, so it may be surrounded when its light runs out.
- Two Fallen Stars pick different targets.

**Subclasses:**

- **Meteor Knight (STR), damage, replaces the Astromancer:** every hit while shining adds 10% to its next landing, up to 100%.
- **Evening Guard (WIS), tank, replaces the Starward:** it shines for 8 seconds instead of 5, and its landing makes monsters within 100 px attack it for 3 seconds.

Like the Player, a Fallen Star learns one of three skills at each level, picked at random. Skills with a cooldown in brackets are used on their own timer. The rest are passive.

| Class or subclass | Level | Skill | What it does |
| --- | --- | --- | --- |
| Fallen Star | 1 | Still Burning | Monsters that hit it while it shines take 20% of the damage back |
| Fallen Star | 1 | Long Fall | It can leap 60 px further, and a landing from over 200 px away stuns for 2 s instead of 1 s |
| Fallen Star | 1 | Dazzle | Monsters caught in the landing miss a quarter of their attacks for 4 s |
| Fallen Star | 5 | Rise Again | It leaps back to the nearest hero when its light runs out |
| Fallen Star | 5 | Star Shard (every 8 s) | Throws a splinter of itself at an archer, caster or healer within 160 px for 180% damage and interrupts its skill |
| Fallen Star | 5 | Burn Bright (every 14 s) | When dim with monsters close by, it spends 10% of its health to shine for 3 s more |
| Meteor Knight | 10 | Crater | The landing leaves burning ground for 4 s |
| Meteor Knight | 10 | Ember Trail | Monsters it leaps over take 60% damage and burn for 3 s |
| Meteor Knight | 10 | Shock Wave (every 10 s) | Slams its sword down for 160% damage within 60 px. Used while shining, it counts as 3 hits toward the next landing |
| Meteor Knight | 15 | White Heat | While shining, its sword ignores half of a monster’s armor |
| Meteor Knight | 15 | Feed the Fire | Each kill while shining keeps it shining 1.5 s longer, up to 6 s extra per leap |
| Meteor Knight | 15 | Skyfall (every 18 s) | Calls three small stars onto archers, casters and healers within 200 px, for 120% damage each |
| Meteor Knight | 20 | Second Fall | Killing the monster it lands on lets it leap once more within 3 s |
| Meteor Knight | 20 | Blaze of Glory | A landing with the full 100% bonus hits everything within 90 px instead of 45 px |
| Meteor Knight | 20 | Supernova (every 30 s) | Near the end of its shine it lets out all its light at once, for 350% damage within 90 px, and goes dim |
| Evening Guard | 10 | Lantern | Heroes within 100 px take 10% less damage while it shines |
| Evening Guard | 10 | Gentle Landing | The landing also shields heroes within 100 px for 10% of their health for 6 s |
| Evening Guard | 10 | Evening Bell (every 15 s) | Makes monsters within 120 px attack it for 3 s, even while it is dim |
| Evening Guard | 15 | Come to My Light | It can leap to a hero below 30% health instead of a monster |
| Evening Guard | 15 | Dying Light | When its light runs out, monsters within 80 px move 40% slower for 3 s |
| Evening Guard | 15 | Vesper (every 16 s) | Heals heroes within 120 px for 8% of their health and frees them from slows and fear |
| Evening Guard | 20 | Last Star Standing | A killing blow makes it shine for 6 s at 1 health instead, once every 3 minutes |
| Evening Guard | 20 | Nightfall | At night it never goes fully dim, and takes 20% less damage between leaps |
| Evening Guard | 20 | North Star (every 30 s) | Plants its light in the ground for 8 s. Heroes within 100 px of it take 20% less damage and can’t be frightened |

All of the Starseer’s current skills go, because they are built for a mage who fights from far away. The Star Gods and their powers stay. The ideas not chosen are in [the magic, melee and ranged concepts](https://claude.ai/artifact/SKSPBL6am2KViNf12xPYh3) and [the first four ideas](https://claude.ai/artifact/TzwGmyZdaJHq8PzbU4G7DS).

### Grovekeeper

**Shapeshifting today:** it turns into a bear when monsters come close, and calls beasts during fights. Damage skills such as Pack Howl don’t strengthen the beasts.

- **Packcaller twist, Run as One:** its beasts all attack the Packcaller’s target. Its damage buffs work on them, and while it is a bear they deal 30% more damage. It keeps its 2 extra beasts, and its healing bonus stays +20%.
- **Wildshaper twist, Changing Skins:** each change of form is an attack. Turning into a panther is a leap for 150% damage, and turning into a dire bear is a roar that pulls monsters within 80 px onto it. Each can happen once every 8 seconds. Base bonus: health stays +30%.

| Subclass | Level | Replaces | New passive | What it does |
| --- | --- | --- | --- | --- |
| Packcaller | 10 | Alpha Bond stays |  | +1 beast |
| Packcaller | 15 | Thicket Guardians | Bodyguard | The nearest beast within 60 px takes half of each hit meant for the Packcaller |
| Packcaller | 20 | Lord of Beasts | Great Alpha | +1 beast, and one Dire Wolf becomes a Great Alpha with double health. Its kills heal the pack by 10% |
| Wildshaper | 10 | Ursine Might stays |  | +30 points of beast form power and +10% armor |
| Wildshaper | 15 | Feral Frenzy | Scent of Blood | As a panther it runs 50% faster toward foes below 30% health, and a kill heals it by 10% |
| Wildshaper | 20 | Avatar of the Wild | Third Skin | Below 25% health it becomes a stag. It can’t attack, but it runs for safety and regains 4% health per second until it reaches 50%. Once every 60 s |

### Gravebinder

**Necromancy today:** it raises skeletons from corpses, and its hits rot monsters and sometimes weaken them.

- **Bonecaller twist, Rising Through the Ranks:** a skeleton that makes 3 kills becomes a Skeleton Archer or a Bone Knight. It keeps its 2 extra minions and +20% health.
- **Plaguebringer twist, Patient Zero:** rot jumps on its own. Each second, a rotting monster has a 15% chance to infect another within 60 px. In exchange, a new hit no longer renews an older, stronger rot, which is one reason the class leads single-target damage today. Rot still spreads on death. Base bonus: damage +20% → none.

| Subclass | Level | Replaces | New passive | What it does |
| --- | --- | --- | --- | --- |
| Bonecaller | 10 | Grave Call stays |  | +1 minion |
| Bonecaller | 15 | Ossuary Lord | Bone Armor | When a minion falls within 120 px its bones shield the Bonecaller for 6% of its health, up to 3 times over |
| Bonecaller | 20 | Army of the Dead stays |  | +2 minions |
| Bonecaller | 20 | Death Knight Vow (reworked) | Death Knight Vow | One Bone Knight becomes a Death Knight that pulls foes onto itself every 8 s and rises again 15 s after it falls |
| Plaguebringer | 10 | Festering Wounds (reworked) | Festering Wounds | A monster with 3 different afflictions bursts for 100% damage within 50 px, once every 6 s per monster |
| Plaguebringer | 15 | Virulence stays |  | +40 points of affliction strength and +10% critical chance |
| Plaguebringer | 15 | Contagion (reworked) | Contagion | Corpses of rotting monsters infect any monster that walks within 40 px, for 10 s |
| Plaguebringer | 20 | Plague Lord | Carrier | A rotting monster that runs home infects its lair, which loses 1% of its health per second for 5 s. Once every 30 s per lair |

### Voidseer

**Madness today:** each hit has a 12% chance to drive a monster mad for 4 seconds, so it attacks other monsters.

- **Outer Herald twist, Spreading Madness:** when a mad monster hits another, there is a 25% chance that one goes mad too, for 3 seconds. At most 4 of its victims are mad at once. Base bonus: damage +45% → +25%, splash stays 70% wider.
- **Mindwarden twist, Turncoat:** a monster it drives mad becomes a bodyguard instead. For 8 seconds it follows the most hurt hero nearby and fights whatever attacks them. One at a time. Base bonus: health +50% → +35%, damage taken −25% → −15%.

| Subclass | Level | Replaces | New passive | What it does |
| --- | --- | --- | --- | --- |
| Outer Herald | 10 | Herald Voice | Glimpse Beyond | Mad monsters hit other monsters 40% harder |
| Outer Herald | 15 | Cosmic Dread | Feeding Rift | When a mad monster kills another, a rift opens there, pulling in foes within 60 px for 60% damage |
| Outer Herald | 20 | Herald Ascendant | Broken Loyalty | Warchiefs and other leaders lose their 50% chance to resist madness. When one goes mad, its followers within 120 px do too, for 2 s. Once every 20 s |
| Mindwarden | 10 | Iron Sanity | Calm Mind | Heroes within 140 px can’t be frightened, and any already fleeing in fear steady themselves |
| Mindwarden | 15 | Lucid | Mind Link | Stuns and slows on heroes within 140 px last half as long, and the attacker suffers the other half |
| Mindwarden | 20 | Unbroken Mind | Two Puppets | It can hold 2 turncoats, and each is stunned for 2 s when its time runs out |

## Building it

The melee classes should come first, because that is where the sameness is worst. A sensible order:

1. **Trial of four:** Bulwark, Quakefist, Abyssal Maw and Battle Friar. They cover four different new roles, and the Abyssal Maw can use the game’s existing temporary mutations.
2. **The other six melee subclasses, then the Player and the Fallen Star as projects of their own.**
3. **Hexwright and Gravebinder,** whose twists also rein in the two strongest damage classes.
4. **The remaining eight ranged subclasses.**

Three new building blocks carry most of the ideas: shields that absorb a set amount of damage, areas on the ground that slow, heal or trap, and effects that trigger when a hero is hit. The stag, Death Knight, Great Alpha, decoy and stone shell need new art or a recolor of existing art. So do the Player’s two subclasses. The Fallen Star needs all-new hero art and a leaping attack.

### Balance risks

These were the worries before it was built. Simulated games and party fights then led to more health or damage for 14 subclasses and more health and damage for the Player.

- **Tanks may become too fragile.** Bulwark, Mountainheart and Leviathan Spawn lose flat toughness and must earn it back through their new effects.
- **Hexwright could drop too far.** Losing splash marks removes most of its group damage, which is the point, but the size of the drop needs measuring.
- **Chain effects need their limits.** Perfect Cut, Curtain Call, Spreading Madness and Patient Zero can all feed themselves, so their cooldowns and caps matter.
- **Lair damage changes the length of a game.** Lairbreaker and Carrier are the first subclass passives aimed at lairs, and destroying lairs is how you win.
- **The Deadeye could grow too strong.** It keeps the party’s 20% bonus and can double its own damage on top, so long fights against one big monster need testing.
- **The Player is nearly useless alone.** It needs other heroes hitting its audience, so it should be tested in small towns as well as large ones. The Fallen Star has the opposite problem: it can leap too deep and die before anyone reaches it.

### Open choices

- [ ] Should skill picks always offer a subclass passive by level 20, so no hero misses out?
- [ ] Is it fine for Loose Purse and Bounty Hunter to touch gold and bounties, or should subclasses stay combat only?
