# Pending idea: 20 class artifact weapons

Design ideas only. **These are not in the game**: no shop sells them, nothing drops them and no hero can equip one. They are meant to become loot later. The same 20 weapons are also written as unused game data (an `ARTIFACTS` table in `index.html`) in [pull request 46](https://github.com/deemo1221/banners-of-hollowmere/pull/46), which is still waiting to be merged.

The request was: make 20 artifact weapons, class specific, not added to the game (they will be added as loot later), each on par with the Blacksmith's tier 3 weapons but with an active ability.

## Rules for every artifact

- **Class only.** Each can only be wielded by one class. Every class has at least one; Sellswords, Hexwrights, Pathfinders, Stonewardens, Gravebinders, Thieves and Sun Friars have two, one leaning towards each of their level 10 paths (either path can use both).
- **On par with the Runed Blade.** Each matches the Blacksmith's tier 3 Runed Blade (+16 damage, +10% critical hits, valued at 320 gold): +16 damage and one small extra, or +12 to +14 damage and two. Most extras boost the class's signature, at about half the strength of a level 1 class skill. The Censer of Mercy trades damage for healing.
- **One active ability each.** On top of its stats, every artifact casts its own ability on a cooldown (9 to 25 s), like the Ring of Fireblast does, at about the strength of a level 5 to 10 class skill. They all use the game's existing skill effects (stuns, slows, bleeds, knockback, pulls, fear, heals and wards).
- **Wiring them in later:** give each one a home in the hero's weapon slot, and have equipping it add its ability to the hero's skills the way rings do.

## At a glance

| Class | Weapon | Leans to | Stats | Active ability |
|---|---|---|---|---|
| Sellsword | Oathsplitter | Blademaster | +16 damage, +1 max Momentum stack | Sundering Arc (every 10 s): a sweeping cut for 160% damage around it that leaves every foe hit taking 20% more damage for 5 s |
| Sellsword | Warden's Bastion | Bulwark | +12 damage, +5% armor, +40 health | Bulwark Slam (every 10 s): a 200% blow that stuns for 1.5 s and braces heroes within 120 px, cutting their damage taken by 30% for 4 s |
| Hexwright | Cindermouth Rod | Stormcaller | +16 damage, +20% hex detonation damage | Ashfall (every 14 s): rains burning ash on its target for 180% damage in an 80 px area, and the ash keeps burning for 4 s |
| Hexwright | Sceptre of the Last Ward | Runeward | +12 damage, +12% magic resist, +25 health | Warding Glyph (every 25 s): below half health, a glyph cuts its damage taken by 45% for 5 s |
| Pathfinder | Stormstring | Deadeye | +14 damage, +20 range, +5% critical hits | Thunder Shot (every 10 s): a 300% arrow that knocks its target back 40 px and arcs on to 2 more foes for 70% of that |
| Pathfinder | Briarbow | Thornwarden | +16 damage, +8% Hunter's Mark bonus | Thorn Hail (every 12 s): looses 5 thorned arrows at the nearest foes for 100% damage each, slowing them by 30% for 3 s |
| Tidecaller | Trident of the Ebbing Moon | Moonwell | +12 damage, +15% healing, +20% tide power | Moonsurge (every 15 s): every hurt hero within 160 px is healed for 45 (more with level and healing bonuses) |
| Starseer | Comet-Tail Staff | Astromancer | +16 damage, +30% falling star damage | Comet (every 16 s): calls a comet down on its target for 220% damage in a 90 px area, stunning everything it hits for 1 s |
| Stonewarden | Cairnmaul | Quakefist | +16 damage, +5% armor | Faultline (every 14 s): splits the ground around it for 140% damage in 80 px and stuns everything hit for 1.5 s |
| Stonewarden | Hearthstone Hammer | Mountainheart | +12 damage, +8% Guardian share, +40 health | Bastion (every 22 s): every hero within 140 px takes 25% less damage for 6 s |
| Grovekeeper | Rootheart Staff | Wildshaper | +12 damage, +10% healing, +15% beast form power | Strangling Roots (every 14 s): roots burst up under its target, 60% damage in 70 px, holding foes for 2 s and slowing them by 30% for 4 s after |
| Gravebinder | Ossuary Scythe | Bonecaller | +14 damage, +1 minion limit | Reap (every 11 s): a wide sweep for 150% damage in 65 px; it heals itself for 30% of the damage of each foe hit |
| Gravebinder | Plaguebearer's Crook | Plaguebringer | +14 damage, +15% affliction strength | Blight (every 12 s): curses every monster within 80 px of its target with rot (150% damage over 6 s) and withers them, 25% weaker for 6 s |
| Deepcaller | Maw of the Drowned King | Abyssal Maw | +16 damage, +25% mutation strength | Undertow Grasp (every 14 s): lashes out to 110 px for 80% damage and drags every foe hit most of the way to it |
| Voidseer | The Starless Orb | Outer Herald | +16 damage, +5% madness chance | Whispering Rift (every 18 s): opens a rift on its target for 100% damage in 80 px; monsters it hits flee in terror for 3 s |
| Thief | Widow's Kiss | Assassin | +14 damage, +25% backstab damage | Black Lotus (every 9 s): a 200% poisoned stab, doubled against a foe under 30% health, that bleeds 45% more over 5 s |
| Thief | Nightwing | Shadowshot | +14 damage, +5% critical hits, +1 loot | Volley of Shadows (every 12 s): 4 bolts at the nearest foes for 110% damage each, leaving each one taking 20% more damage for 4 s |
| Pallid Mask | The Yellow Edge | Masked Duelist | +16 damage, +3% execute threshold | Unmasking (every 11 s): a 250% thrust, doubled against a foe under 30% health, that leaves its target reeling, 1 s slower to strike back |
| Sun Friar | Dawnbringer | Battle Friar | +16 damage, +25% Radiance damage | Sunburst (every 13 s): the lantern-mace flares for 140% damage to foes within 90 px and heals every hero there for 25 |
| Sun Friar | Censer of Mercy | Dawnkeeper | +8 damage, +25% healing | Mercy (every 14 s): every hurt hero within 200 px is healed for 55 (more with level and healing bonuses) |

## The weapons, with lore

### 1. Oathsplitter

- **Class:** Sellsword (leans to Blademaster)
- **Stats:** +16 damage, +1 max Momentum stack
- **Active ability:** Sundering Arc (every 10 s): a sweeping cut for 160% damage around it that leaves every foe hit taking 20% more damage for 5 s
- **Lore:** *A greatsword broken across a lord's oath and forged whole again. It has never been sworn to anyone since.*

### 2. Warden's Bastion

- **Class:** Sellsword (leans to Bulwark)
- **Stats:** +12 damage, +5% armor, +40 health
- **Active ability:** Bulwark Slam (every 10 s): a 200% blow that stuns for 1.5 s and braces heroes within 120 px, cutting their damage taken by 30% for 4 s
- **Lore:** *A flanged mace whose haft is a banner pole. The banner went long ago; the habit of rallying around it did not.*

### 3. Cindermouth Rod

- **Class:** Hexwright (leans to Stormcaller)
- **Stats:** +16 damage, +20% hex detonation damage
- **Active ability:** Ashfall (every 14 s): rains burning ash on its target for 180% damage in an 80 px area, and the ash keeps burning for 4 s
- **Lore:** *The rod's tip is a coal that has not gone out in three hundred years. It is warm to hold, and hotter when it is pleased.*

### 4. Sceptre of the Last Ward

- **Class:** Hexwright (leans to Runeward)
- **Stats:** +12 damage, +12% magic resist, +25 health
- **Active ability:** Warding Glyph (every 25 s): below half health, a glyph cuts its damage taken by 45% for 5 s
- **Lore:** *Carved with the final ward of a fallen tower. The tower fell; the ward, its keepers swear, held.*

### 5. Stormstring

- **Class:** Pathfinder (leans to Deadeye)
- **Stats:** +14 damage, +20 range, +5% critical hits
- **Active ability:** Thunder Shot (every 10 s): a 300% arrow that knocks its target back 40 px and arcs on to 2 more foes for 70% of that
- **Lore:** *Strung with a gut that hums before a storm. Old hunters say it is listening for the lightning that made it.*

### 6. Briarbow

- **Class:** Pathfinder (leans to Thornwarden)
- **Stats:** +16 damage, +8% Hunter's Mark bonus
- **Active ability:** Thorn Hail (every 12 s): looses 5 thorned arrows at the nearest foes for 100% damage each, slowing them by 30% for 3 s
- **Lore:** *Grown, not carved: a living briar bent into a bow that still puts out a leaf every spring.*

### 7. Trident of the Ebbing Moon

- **Class:** Tidecaller (leans to Moonwell)
- **Stats:** +12 damage, +15% healing, +20% tide power
- **Active ability:** Moonsurge (every 15 s): every hurt hero within 160 px is healed for 45 (more with level and healing bonuses)
- **Lore:** *Its three tines are said to be the moon's three faces: full, waning and gone. Water beads on it even in a drought.*

### 8. Comet-Tail Staff

- **Class:** Starseer (leans to Astromancer)
- **Stats:** +16 damage, +30% falling star damage
- **Active ability:** Comet (every 16 s): calls a comet down on its target for 220% damage in a 90 px area, stunning everything it hits for 1 s
- **Lore:** *Topped with a shard of a comet that passed so close it singed the steeples. It glows brightest on clear nights.*

### 9. Cairnmaul

- **Class:** Stonewarden (leans to Quakefist)
- **Stats:** +16 damage, +5% armor
- **Active ability:** Faultline (every 14 s): splits the ground around it for 140% damage in 80 px and stuns everything hit for 1.5 s
- **Lore:** *The head is the capstone of a barrow cairn. The barrow's owner has not been heard to complain.*

### 10. Hearthstone Hammer

- **Class:** Stonewarden (leans to Mountainheart)
- **Stats:** +12 damage, +8% Guardian share, +40 health
- **Active ability:** Bastion (every 22 s): every hero within 140 px takes 25% less damage for 6 s
- **Lore:** *Quarried from the hearth of the first house in Hollowmere. It is always faintly warm, like a fire just banked.*

### 11. Rootheart Staff

- **Class:** Grovekeeper (leans to Wildshaper)
- **Stats:** +12 damage, +10% healing, +15% beast form power
- **Active ability:** Strangling Roots (every 14 s): roots burst up under its target, 60% damage in 70 px, holding foes for 2 s and slowing them by 30% for 4 s after
- **Lore:** *Cut from the heartwood of a tree that walked. Leave it in the ground overnight and it will have taken root by morning.*

### 12. Ossuary Scythe

- **Class:** Gravebinder (leans to Bonecaller)
- **Stats:** +14 damage, +1 minion limit
- **Active ability:** Reap (every 11 s): a wide sweep for 150% damage in 65 px; it heals itself for 30% of the damage of each foe hit
- **Lore:** *The snath is a single thighbone, longer than any man's. Nobody has asked whose.*

### 13. Plaguebearer's Crook

- **Class:** Gravebinder (leans to Plaguebringer)
- **Stats:** +14 damage, +15% affliction strength
- **Active ability:** Blight (every 12 s): curses every monster within 80 px of its target with rot (150% damage over 6 s) and withers them, 25% weaker for 6 s
- **Lore:** *A shepherd's crook from a village that the sickness took whole. The flock, they say, still follows it.*

### 14. Maw of the Drowned King

- **Class:** Deepcaller (leans to Abyssal Maw)
- **Stats:** +16 damage, +25% mutation strength
- **Active ability:** Undertow Grasp (every 14 s): lashes out to 110 px for 80% damage and drags every foe hit most of the way to it
- **Lore:** *A gauntlet of barnacled jaws taken from something that ruled the deep trenches. Sometimes the jaws still close on their own.*

### 15. The Starless Orb

- **Class:** Voidseer (leans to Outer Herald)
- **Stats:** +16 damage, +5% madness chance
- **Active ability:** Whispering Rift (every 18 s): opens a rift on its target for 100% damage in 80 px; monsters it hits flee in terror for 3 s
- **Lore:** *Look into it and you see the night sky with every star taken out. Look longer and something looks back.*

### 16. Widow's Kiss

- **Class:** Thief (leans to Assassin)
- **Stats:** +14 damage, +25% backstab damage
- **Active ability:** Black Lotus (every 9 s): a 200% poisoned stab, doubled against a foe under 30% health, that bleeds 45% more over 5 s
- **Lore:** *A slim black dagger with a lotus etched at the hilt. Every owner it has had died rich, and none of them died old.*

### 17. Nightwing

- **Class:** Thief (leans to Shadowshot)
- **Stats:** +14 damage, +5% critical hits, +1 loot
- **Active ability:** Volley of Shadows (every 12 s): 4 bolts at the nearest foes for 110% damage each, leaving each one taking 20% more damage for 4 s
- **Lore:** *A crossbow of black wood that makes no sound at all when it fires. The bolts are not so quiet when they land.*

### 18. The Yellow Edge

- **Class:** Pallid Mask (leans to Masked Duelist)
- **Stats:** +16 damage, +3% execute threshold
- **Active ability:** Unmasking (every 11 s): a 250% thrust, doubled against a foe under 30% health, that leaves its target reeling, 1 s slower to strike back
- **Lore:** *A sword wrapped in faded yellow silk. When the silk is unwound the blade is never quite the same length twice.*

### 19. Dawnbringer

- **Class:** Sun Friar (leans to Battle Friar)
- **Stats:** +16 damage, +25% Radiance damage
- **Active ability:** Sunburst (every 13 s): the lantern-mace flares for 140% damage to foes within 90 px and heals every hero there for 25
- **Lore:** *A lantern-mace that was lit at the first dawn of the Sun Faith. The friars say it has never needed oil.*

### 20. Censer of Mercy

- **Class:** Sun Friar (leans to Dawnkeeper)
- **Stats:** +8 damage, +25% healing
- **Active ability:** Mercy (every 14 s): every hurt hero within 200 px is healed for 55 (more with level and healing bonuses)
- **Lore:** *A brass censer on a long chain, swung like a flail. The smoke smells of bread and rain and home.*

