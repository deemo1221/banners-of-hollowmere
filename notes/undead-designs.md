# Undead designs: nine lairs

Design notes only. Nothing here is in the game yet, and every number is a starting point for tuning, not a decision.

## What the undead are today (0.90.3)

All nine lairs are built from the four undead monsters that already exist, so they need new lair rules rather than new units.

| Monster | Health | Damage | Attack | Range | Speed | Armor / MR | Notes |
|---|---|---|---|---|---|---|---|
| Bonewalker | 75 | 9 | 1.1 s | Melee | 46 | 25% / 10% | May pull itself back together once (50%). Evolves into a Grave Knight at level 4. |
| Bone Archer | 50 | 8 | 1.4 s | 130 | 46 | 15% / 10% | May rise once (30%). Waits until a melee undead of its wave is 60 px ahead. |
| Grave Ghoul | 70 | 8 | 0.8 s | Melee | 64 | 10% / 10% | The fast one. No rise. |
| Grave Knight | 220 | 20 | 1.2 s | Melee | 44 | 55% / 15% | The heavy. May rise once (50%). |

Family rules every lair inherits:

- **Relentless.** Undead never lose their nerve and never fall back.
- **Building hunters.** They go for buildings unless a hero, guard or pet is within 60 px, and march in order (archers behind the melee).
- **Night creatures.** At night they hit 25% harder, move 15% faster and their spawners work 50% faster.
- **Weak to the sun.** The Sun Friar's Radiance and the Temple of the Sun's Blinding Noon sear them. The Gravebinder raises skeletons of its own.
- Today they only come from town spawners: the **Old Graveyard** and the **Heroes' Graveyard**. There is no undead lair out in the wilds.

Design goal: each lair should ask the player (through bounties and buildings, since heroes aren't commanded) for a different answer. Some want tanks, some want burst, some want the sun, some want a raid at the right hour.

## At a glance

| # | Lair | Ring | Spawns | The twist | The answer |
|---|---|---|---|---|---|
| 1 | Sunken Barrow | Near | Bonewalkers | Bones rise again near the barrow | Fight them away from it, or bring the sun |
| 2 | Archers' Belfry | Far | Bone Archers, a few Bonewalkers | A tolling bell and arrows from on high | Tanks to soak, fast heroes to climb |
| 3 | Charnel Pit | Near | Grave Ghouls | Ghouls feed on corpses and grow | Win fast, clear the bodies |
| 4 | Knight's Sepulchre | Middle | One Grave Knight, Bonewalker guard | A champion that challenges one hero | One strong hero, or a whole party at once |
| 5 | Field of Cairns | Middle | Bonewalkers, Bone Archers | No single building: six grave markers | Spread out and break every marker |
| 6 | Drowned Crypt | Middle | Bonewalkers, Grave Ghouls | Undead wait under black water | Lure them out onto dry land |
| 7 | Funeral Procession | Wanders | Ghouls pulling a hearse, mixed escort | A lair that walks toward your town | Intercept it on the road |
| 8 | Dusk Catacomb | Far | All four | Sealed by day, floods out at dusk | Raid it at noon |
| 9 | Black Chapel | Far (late) | All four, raised heroes | Raises your fallen heroes against you | The endgame push, faith powers |

---

## 1. Sunken Barrow

**The basic undead lair: a pile of bones that won't stay down.**

**Look.** A long grassy burial mound, half collapsed, with a stone doorway at one end and standing stones along its spine. Pale green light leaks from the door. Bones lie scattered in the grass around it, and they twitch at night.

**Layout.** One building (the mound, about 30 px radius) with a 140 px **barrow field** around it, marked by the standing stones and a faint ground haze. Near ring, alongside gnarling villages, since it sends a steady trickle rather than big waves.

**Lair stats.** 700 health, 35% / 20%. Home cap 4. Base interval 24 s.

**Spawns.** Bonewalkers only. At veteran levels some evolve into Grave Knights as usual.

**Behaviour.**
- **Restless bones.** Inside the barrow field a Bonewalker's rise chance goes from 50% to 100%, and it can rise **twice** instead of once. Outside the field it is the normal 50%, once.
- Roamers stay closer to home than other lairs' (600 px instead of 950) so the field does most of the work.
- Every third raid, the barrow sends all its walkers at once in a shambling line.

**How heroes take it down.** Fighting at the door is a trap: every walker gets back up twice. The good answers are to pull walkers away from the field before killing them (ranged heroes who draw aggro and back off), to hit the mound itself while tanks hold the walkers, or to bring a Sun Friar, whose Radiance stops bones from rising (a new rule: undead killed while seared don't rise). A Blinding Noon god power on the field lets a party smash the mound in one stun window.

**Spoils.** Average. It is the teaching lair.

---

## 2. Archers' Belfry

**A ruined bell tower full of Bone Archers. You hear it before you see it.**

**Look.** A tall, narrow chapel tower with a cracked bronze bell, the nave around it roofless and overgrown. Archers stand on the broken walls and in the belfry window, drawn small and pale against the dark stone.

**Layout.** A tall building (24 px radius but drawn about twice as tall as other lairs) with a ring of low ruined walls at 70 to 110 px. Far ring, with the casters, since it is all range.

**Lair stats.** 600 health, 40% / 25%. Home cap 6 (4 archers, 2 walkers). Base interval 26 s.

**Spawns.** Bone Archers, with a few Bonewalkers to walk in front of them.

**Behaviour.**
- **High ground.** Archers that stay inside the ruined walls get +40 range (170 instead of 130) and +15% damage. They don't leave the walls to roam unless a raid goes out.
- **The bell.** The first time a hero comes within 300 px, and then every 20 s while heroes are close, the bell tolls. Every undead within 600 px (other lairs, wandering undead, its own roamers) turns toward the belfry. It is the undead version of the Dirgehound howl.
- Raids come as a column: walkers in front, archers behind, keeping the normal 60 px order.

**How heroes take it down.** Slow, careful heroes get shot to pieces walking in. The answers are armour and magic resist (tanks with shields soak the volleys), speed (fast melee classes get inside the walls, where archers lose their bonus range because they can't shoot over each other), or outranging (a Starseer, at 190 range, out in the open). Killing the bell first (a separate target with 150 health on the tower) stops the summons, so a bounty on the bell is a good use of gold.

**Spoils.** Good, plus a chance of a bow item from the archers' pile.

---

## 3. Charnel Pit

**An open grave pit where ghouls feed. The longer a fight lasts, the worse it gets.**

**Look.** A wide, ragged hole in the ground ringed with dirt mounds, broken carts and dropped shovels. Pale limbs and bones in the bottom. Ghouls crouch on the rim, hunched and twitchy, and leap down into it.

**Layout.** A low, wide pit (34 px radius) with no tall parts. The pit itself is the lair's body. Near ring.

**Lair stats.** 500 health, 15% / 10%. Home cap 6. Base interval 16 s.

**Spawns.** Grave Ghouls only.

**Behaviour.**
- **Feeding.** A ghoul that stands on a corpse (monster, hero, guard or townsfolk) for 2 s eats it: it heals 40% of its health and gains a level. This is the Ossuary Crawler's trick, given to a pack. Ghouls that are not in melee go for the nearest fresh corpse within 200 px.
- **The pit feeds too.** Every corpse within 250 px of the pit for 10 s is dragged in and makes the next ghoul hatch at once.
- Ghouls are fast (64) and attack every 0.8 s, so the pack runs down lone heroes and townsfolk, then eats them.
- Raids go for houses and townsfolk first rather than the nearest building, since that is where the food is.

**How heroes take it down.** Long fights make it stronger, so the answer is burst: a party that kills the pack in one push, then hits the low-armour pit while it is empty. Splash damage is very good here, as ghouls are fragile. Fire or holy damage on a corpse (a new rule: it burns the body away) denies the feeding, so Sun Friars and Gravebinders (who raise corpses as their own skeletons first) shine. Losing a hero near the pit is very costly.

**Spoils.** Low, but the pit is quick to break once its pack is gone.

---

## 4. Knight's Sepulchre

**The tomb of a fallen champion, who still wants a fair fight.**

**Look.** A small, grand mausoleum of white stone with a carved knight lying on top of the lid, sword on his chest. Two rows of broken pillars lead up to the door, and old banners hang off them in tatters. When the knight is awake the carved figure is gone from the lid.

**Layout.** One tomb (26 px radius) at the end of an avenue of pillars, 160 px long. Middle ring, with the brutes.

**Lair stats.** 1,000 health, 55% / 20%. Home cap 1 knight plus 3 walkers. Base interval 60 s (only for the walkers; the knight respawns 90 s after death).

**Spawns.** One Grave Knight, the **Sepulchre Knight** (level 3 at the start, +1 level each time it is killed and returns, up to 8). Bonewalkers act as its honour guard.

**Behaviour.**
- **The challenge.** When a hero comes within 200 px, the knight wakes and challenges the highest-level hero it can see, like the Oathless Rider does. While the duel is on, the honour guard stands at the pillars and doesn't join in.
- **Dishonour.** As soon as a second hero hits the knight, the duel is broken: the honour guard joins in and the knight gets +25% damage until it dies.
- **Return.** If the knight wins, it goes back to sleep on the lid and its next return is one level higher. The tomb can only be damaged while the knight is awake.
- The knight never raids. The walkers raid in small groups.

**How heroes take it down.** Two good plans. A single strong hero (a Sellsword or Stonewarden with good armour) accepts the duel and wins it cleanly, and the rest of the party smashes the tomb while the honour guard stands by. Or the whole party jumps the knight at once, taking the honour guard and the +25% on purpose for a quick kill. A middle plan (one hero duels, another chips in) is the worst of both. This lair suits proud hero personalities: a hero who loves glory could pick the duel by itself.

**Spoils.** High, and the knight drops its sword (a weapon item) the first time it is killed.

---

## 5. Field of Cairns

**An old battlefield. There is no lair building, only graves.**

**Look.** A rough field of stone cairns and rusted swords stuck in the ground, with crows and drifting mist. Each cairn has a faint candle glow. At night bony hands push up through the earth between them.

**Layout.** Six **cairn markers** (small, 10 px radius each) spread over a circle about 360 px across. There is no central building. Middle ring.

**Lair stats.** Each cairn has 180 health, 30% / 30%. The lair counts as destroyed once all six are broken. Shared home cap 6. Base interval 20 s, spawning at a random standing cairn.

**Spawns.** Bonewalkers and Bone Archers, 2 to 1.

**Behaviour.**
- **Rising from the ground.** New spawns don't walk out of a door: they claw up out of the ground at a random spot within 60 px of a standing cairn, which can be right under a hero.
- **The field rebuilds.** If any cairn is left standing for 60 s after the others are broken, one broken cairn is rebuilt.
- **The last cairn.** Each broken cairn makes the remaining ones spawn 15% faster, so the last one or two are frantic.
- Raids are small and frequent.

**How heroes take it down.** A single party standing together is slow here, because it can only break one cairn at a time while bones rise all around. The field rewards several small groups or fast lone heroes spreading out and breaking markers at the same time. Bounties on each cairn are the natural way to drive that. Splash attacks and Solar Lance are good against the bones. This is the lair that gives Pathfinders, Thieves and other fast heroes something to do.

**Spoils.** Split: each cairn pays a small amount to whoever breaks it, and the last one pays a bonus.

---

## 6. Drowned Crypt

**A crypt that sank into a bog. The dead are under the water, waiting.**

**Look.** The roof and broken arches of a crypt sticking out of black, still water, with reeds, lily pads and a few glowing marsh lights. The water is very dark. Now and then a skull bobs up and sinks again.

**Layout.** The crypt roof (28 px radius) in the middle of a pool about 200 px across. Middle ring. Best fit for Hollowmere Vale and the Gloomweald, which already have mires.

**Lair stats.** 850 health, 40% / 15%. Home cap 5. Base interval 32 s.

**Spawns.** Bonewalkers and Grave Ghouls.

**Behaviour.**
- **Under the water.** Idle undead in the pool sink out of sight, like Bog Hulks: heroes can't see or target them, only ripples. They come up when the crypt is hit, when an enemy walks into the water, or when an enemy comes within 70 px of the pool's edge, with a lunge and +40% damage on the first hit.
- **Dead weight.** Heroes in the water are slowed by 35%. Undead are not.
- **Pulling under.** A hero below 30% health standing in the water can be grabbed by a ghoul and dragged 40 px toward the crypt.
- Raids walk out dripping, leaving a wet trail on the ground.

**How heroes take it down.** Wading in is how heroes die here. The answer is to fight at the shore: ranged heroes plink at the crypt roof from dry land to make everything surface, then the melee heroes hold the waterline as the undead come out to them. Because the undead are relentless they will walk out onto dry land after the attackers, which is exactly what the party wants. Deepcallers of the Drowned Chapel are the natural fit: a new rule could let them ignore the water's slow.

**Spoils.** Good, plus whatever sank: a small chance of an old gear item.

---

## 7. Funeral Procession

**A lair on wheels. A black hearse pulled by ghouls, crawling toward your town.**

**Look.** A tall black hearse with a coffin on top, iron lanterns hanging from it burning green, pulled by four Grave Ghouls on chains. Bonewalkers walk beside it like mourners, Bone Archers behind, and a Grave Knight in front carrying a tattered banner. It plays a slow dirge (synthesized, like the other sounds).

**Layout.** One moving lair (the hearse, 22 px radius) with its escort around it. It doesn't take a ring slot. It appears at the map edge and walks a slow, winding path toward the Keep at speed 18.

**Lair stats.** 900 health, 45% / 25%. Home cap 8 (the escort). Spawns a new mourner every 25 s while the escort is below cap.

**Spawns.** All four: 4 Grave Ghouls (the team), 2 to 3 Bonewalkers, 1 to 2 Bone Archers and a Grave Knight leading.

**Behaviour.**
- **Appears late.** The first procession comes after 12 minutes, then one every 8 to 10 minutes, at dusk.
- **It walks.** The hearse moves along the path. The escort keeps formation around it and only breaks off for heroes within 120 px.
- **The team.** While its four ghouls live, the hearse moves at full speed. Each ghoul killed slows it by 25%, and with none left it stops.
- **Arrival.** If the hearse reaches the edge of town it stops and becomes a fixed lair right there, spawning every 15 s until it is destroyed.

**How heroes take it down.** This is the lair you can't ignore. The answer is to meet it on the road, far from town: kill the ghoul team first to stop it, then break the hearse while the escort is busy. A watchtower or bounty along its path is good planning. If it arrives, it turns into a siege inside the walls, the worst place for a lair. Destroying it far out pays a bonus, so there is a reason to go early.

**Spoils.** High, and more the further from town it dies.

---

## 8. Dusk Catacomb

**Sealed by day. At dusk the doors open and the dead pour out.**

**Look.** A set of stairs going down into a hillside, with heavy stone doors carved with suns and skulls. By day the doors are shut and chained and the place looks almost peaceful. At dusk the chains snap, the doors grind open and cold light spills up the stairs.

**Layout.** One entrance (30 px radius) set into a low hill. Far ring.

**Lair stats.** 1,100 health, 60% / 30% while sealed (by day); 25% / 15% while open (at night). Home cap 12. It spawns only while open.

**Spawns.** All four. Each night's tide has about 5 Bonewalkers, 3 Bone Archers, 3 Grave Ghouls and 1 Grave Knight, growing with game time.

**Behaviour.**
- **Sealed by day.** In daylight nothing comes out and the catacomb has high armour. The dead build up below: every minute of daylight adds one undead to tonight's tide, up to the cap.
- **The tide.** At dusk the doors open and the whole tide marches out at once toward the town, already buffed by night. Then it keeps spawning through the night.
- **Dawn.** At dawn the doors close. Any of its undead still outside are seared by the sunrise for 20% of their health.

**How heroes take it down.** Two ways. The safe one is the noon raid: go in daylight, when nothing defends it, and grind through the high armour before dusk. Each undead you kill on the way doesn't matter, but every bit of damage to the doors does, and damage stays. The other is to hold the town through the night and push out at dawn, when the tide is weak. Getting caught at the door at dusk is the worst case: a full tide at night strength. The day/night clock in the top bar becomes the planning tool here, and the Temple of the Sun's powers line up with it.

**Spoils.** Very high. One of the big ones.

---

## 9. Black Chapel

**The endgame lair. A desecrated chapel that raises your own fallen heroes.**

**Look.** A tall black stone chapel with a cracked spire, its stained glass glowing violet. The graveyard around it has broken headstones, and among them are fresh ones carved with the names of your dead heroes. A Grave Knight in black armour stands at the doors.

**Layout.** The chapel (36 px radius) with a graveyard at 80 to 180 px around it. Far ring, near the map edge. It doesn't appear at the start: it rises out of the ground once the **Heroes' Graveyard** in town holds 10 heroes, or at 25 minutes.

**Lair stats.** 1,600 health, 50% / 35%. Home cap 10. Base interval 28 s.

**Spawns.** All four undead, plus **Fallen Heroes**: Grave Knights that wear the look and name of a hero from your Heroes' Graveyard, with that hero's level as their own level and 20% of the hero's best skill.

**Behaviour.**
- **The Chapel's Choir.** Every 30 s the chapel raises one Fallen Hero from the graveyard (picked from the heroes buried in town, highest level first), up to 3 at once.
- **Unholy ground.** Inside 180 px every undead heals 1% health a second, and the town's Heroes' Graveyard spawns 25% faster while the chapel stands.
- **Desecration.** Each Fallen Hero that reaches the town and smashes a building sends a toast naming who it was.
- **Breaking the link.** Destroying the Black Chapel lays every buried hero to rest: the town's Heroes' Graveyard goes quiet for 10 minutes.

**How heroes take it down.** This is a late-game push that should take your best party and some god powers. The Fallen Heroes are the danger; killing one lays that hero to rest for good. Sun Friars (Radiance stops the healing, a new rule) and the Temple of the Sun's Blinding Noon and Solar Lance are the faith answer. The Ossuary of the Last Rite's Deathless keeps the party alive through the push. Heroes who knew a fallen hero (through relationships) could get a morale bonus fighting it, or refuse to.

**Spoils.** The largest of any lair, and a memorial item for the town.

---

## Open questions

- **Region fit.** Today no region has undead lairs, and the four regions already have eight lairs each. Options: add one undead lair to each region in place of one of its others, add a fifth region that is mostly undead, or make some of these (Funeral Procession, Black Chapel) events that appear in every region.
- **Sun searing.** Several designs use a new rule, "undead killed while seared don't rise and corpses burned by holy fire can't be eaten". It should be one shared rule, not one per lair.
- **Night stacking.** Undead already get +25% damage and +15% speed at night. The Dusk Catacomb and Funeral Procession lean hard on night. They may need their own numbers lowered so night isn't a wipe.
- **Art.** Each lair needs a painted model in the same style as the current lairs (see [art-direction.md](art-direction.md)), and the Fallen Heroes need a way to reuse a hero's look in grey and violet.
