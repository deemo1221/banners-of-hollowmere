// The hero redesign of Unity 0.8.0. The browser game still has the older classes, so export-data.mjs lays these changes over its tables.
// The effects themselves are in unity/Assets/Hollowmere/Sim/World.Twists.cs, World.Melee.cs, World.Casters.cs, World.Player.cs and World.FallenStar.cs, which know skills by their names.

/** A passive that does something the rules look for by its name. */
const T = text => ({ text });
/** A skill with rules of its own, used every so many seconds. */
const S = (cd, text) => ({ a: { t: 'special', cd }, text: `${text} (every ${cd}s)` });

/* What each subclass does to its class ability, and its new base numbers. Numbers not named here fall back to none at all. */
const SUBS = {
  Blademaster: { atk: 1.25, cd: .9, d: 'Flowing Blade: every third hit in a row on one foe also builds Momentum. At full Momentum its swings cut every foe close by.' },
  Bulwark: { hp: 1.4, dr: .1, brave: .2, d: 'Stand Firm: every 3 hits it takes build Momentum too. Each stack cuts the damage it takes by 4% instead of adding damage.' },
  Mountainheart: { hp: 1.5, dr: .2, d: 'Bedrock Shell: enters each fight with a shell of stone. Half the damage it takes for others makes the shell thicker.' },
  Quakefist: { atk: 1.2, cd: .9, d: 'Aftershock: stores the damage it takes for others. Every fourth hit slams the ground and lets it out.' },
  'Leviathan Spawn': { atk: 1.1, hp: 1.6, dr: .2, d: 'Ever Growing: each mutation makes it bigger, with a longer reach. Its swings hit everything within reach.' },
  'Abyssal Maw': { atk: 1.4, hp: 1.5, dr: .1, d: 'Gift of the Deep: when a monster dies nearby, a hero gets a mutation for 25 seconds. It can also change four allies for good.' },
  Assassin: { katk: 1.35, cd: .8, d: 'From the Shadows: vanishes when it picks a new target and closes in unseen. The first strike always backstabs.' },
  Shadowshot: { batk: 1.45, brng: 40, d: 'Long Shot: bolts hit harder the farther they fly, up to 40% more.' },
  Dawnkeeper: { heal: 1.5, aoe: 1, d: 'Overflowing Light: heals everyone nearby at once, and healing past full health becomes a shield.' },
  'Battle Friar': { atk: 1.4, hp: 1.3, brave: .3, d: 'Burning Zeal: Radiance burns every monster, and a quarter of that heals the most hurt hero nearby.' },
  Stormcaller: { atk: 1.4, splash: 1.6, d: 'Arc Hexes: the third hex strikes its target and jumps to three more foes, marking each.' },
  Runeward: { atk: 1.1, hp: 1.35, dr: .15, brave: .3, d: 'Ward Runes: weaker bursts that shield the two most hurt heroes nearby.' },
  Deadeye: { atk: 1.4, hp: 1.1, rng: 40, d: 'Kill Order: deals 30% more to the target it marked, and more with every hit in a row, up to double damage.' },
  Thornwarden: { hp: 1.25, multi: 2, brave: .15, d: 'Briar Mark: looses two arrows at once, marks both targets and slows them.' },
  Stormtide: { atk: 1.45, splash: 1.7, d: 'Push and Pull: waves drag foes together at low tide and throw them back at high tide.' },
  Moonwell: { hp: 1.15, heal: 1.7, aoe: 1, d: 'Moon Pool: heals everyone nearby at once. Each turn of the tide leaves a pool that heals heroes or slows monsters.' },
  Packcaller: { hp: 1.2, heal: 1.4, d: 'Run as One: +2 summons. The whole pack attacks its target, shares its battle cries and hits harder while it is a bear.' },
  Wildshaper: { atk: 1.1, hp: 1.35, brave: .3, d: 'Changing Skins: turning into a panther is a leap, and turning into a dire bear is a roar that pulls monsters onto it.' },
  Bonecaller: { hp: 1.2, d: 'Rising Through the Ranks: +2 minions. A skeleton with 3 kills becomes an archer or a bone knight.' },
  Plaguebringer: { d: 'Patient Zero: stronger, longer afflictions. Its rot jumps between monsters on its own and spreads when a victim dies.' },
  'Outer Herald': { atk: 1.25, splash: 1.7, d: 'Spreading Madness: monsters struck by a mad one may go mad too.' },
  Mindwarden: { atk: 1.2, hp: 1.4, dr: .15, brave: .35, d: 'Turncoat: a monster it drives mad guards the most hurt hero nearby for 8 seconds.' },
};

/* Skills that make way for new ones, by subclass. The tier is found by the old name. Every level 15 skill is a passive since Unity 0.9.6, and the ones that were not kept their names. */
const SWAPS = {
  Blademaster: {
    'Keen Edge': ['Parry', T('Every 5s it blocks a melee hit completely and strikes back for 120% damage')],
    Duelist: ['Unfinished Business', T('Momentum carries over between fights and fades by one stack every 4s')],
    'Sword Saint': ['Perfect Cut', T('A kill at full Momentum makes all its skills ready again, at most once every 8s')],
    Bladestorm: ['Bladestorm', T('Its swings always cut every foe within 75 for 30% damage, and for 70% at full Momentum')],
    Sunder: ['Sunder', T('Each hit in a row on one foe opens its guard: it takes 4% more damage from everyone for 4s, up to 20%')],
  },
  Bulwark: {
    'Thick Plate': ['Shove Back', T('Every fourth hit it takes throws the attacker back and stuns it for 0.8s')],
    'Iron Will': ['Cover the Retreat', T('Monsters chasing a hero who is falling back nearby turn on the Bulwark instead')],
    Fortress: ['Break the Wave', T('At full Momentum it spends every stack on a shockwave: 40% damage and 4% of its health back for each. At most once every 12s')],
    'Bulwark Slam': ['Bulwark Slam', T('Every third hit it takes, it slams its shield down: 60% damage within 60, and slows by 40% for 2s. At most once every 3s')],
    Brace: ['Brace', T('Below 50% health its Momentum protects it twice as well: 8% less damage for each stack')],
  },
  Mountainheart: {
    'Deep Roots': ['Stone Splinters', T('When its shell breaks, shards hit foes nearby for 80% damage and slow them by 30% for 3s')],
    'Ore Veins': ['Unmoved', T("While its shell holds it can't be stunned, slowed or knocked back")],
    'Mountain Form': ['Petrify', T("A killing blow turns it to stone instead. It can't act or be hurt for 4s, then wakes with 25% health. Once every 90s")],
    Landslide: ['Landslide', T('While its shell holds, its hits also strike everything within 60 for 60% damage and slow it by 30% for 2s')],
    'Cairn Guard': ['Cairn Guard', T('While its shell holds, heroes within 120 take 12% less damage')],
  },
  Quakefist: {
    'Rock Knuckles': ['Cracked Ground', T('Each slam leaves broken ground for 5s that slows monsters by 30%')],
    Momentum: ['Rolling Quake', T('Each monster hit by a slam makes its skills ready 0.5s sooner, up to 2.5s a slam')],
    Earthbreaker: ['Lairbreaker', T('Slams hit lairs and goblin towers twice as hard and stop a lair from sending monsters for 6s')],
    Shockwave: ['Shockwave', T('Slams reach 90 instead of 60, hit half again as hard and slow by 30% for 3s')],
    'Boulder Smash': ['Boulder Smash', T('Slams hit the foe it is fighting for 250% extra damage')],
  },
  'Leviathan Spawn': {
    'Barnacle Hide': ['Barnacle Crust', T('Carries 3 crusts. Each absorbs 60% of one big hit and breaks off, then grows back in 10s')],
    'Tidal Bulk': ['Dragged Under', T('A monster within reach that turns on another hero is dragged back to fight it, once every 3s')],
    'Kraken Form': ['Kraken Arms', T('Every 10s it pulls the 2 nearest ranged monsters within 200 into melee')],
    'Sunken Shield': ['Sunken Shield', T('Takes 10% less damage for each mutation it carries, up to 40%')],
    'Undertow Grip': ['Undertow Grip', T('Its swings slow everything they hit by 35% and weaken it by 10% for 2s')],
  },
  'Abyssal Maw': {
    'Rows of Teeth': ['Shared Flesh', T('Every mutation it gives also heals that hero for 12% of their health')],
    'Frenzy of the Deep': ['Tailored Gift', T('Its gifts suit the hero: shell or plates for melee, a tentacle or a lure for ranged')],
    'Blood in the Water': ['Shed Flesh', T('A hero nearby who drops below 30% health casts off a temporary mutation, healing 25%. Foes around them take 100% damage and are slowed by 40% for 3s. Once every 20s for each hero')],
    'Maw of the Sleeper': ['One Flesh', T('Heroes within 160 share the bonuses of its own lasting mutations at half strength')],
    'Feeding Frenzy': ['Spawning Tide', T('Gift of the Deep changes two heroes at once instead of one')],
    'Thrashing Horror': ['Communion of Flesh', S(25, 'Heals each hurt hero within 160 by 8% of their health for each mutation they carry')],
    Devour: ['Devour', T('Attacks deal 50% more damage to foes below 40% health, and each kill heals it by 8%')],
  },
  Assassin: {
    'Killer Instinct': ['Open Wounds', T('Backstabs leave a wound that bleeds for 25% damage per second over 4s')],
    'Perfect Kill': ['Clean Getaway', T('After a kill with a backstab every monster loses track of it, and it can vanish again at once')],
    'Death Mark': ['Death Mark', T('A backstab marks its victim for death: it takes 25% more damage from everyone for 5s')],
    'Throat Slit': ['Throat Slit', T('Its knife deals double damage to foes below 35% health')],
  },
  Shadowshot: {
    'Steady Aim': ['Decoy', T('When a monster gets close it leaps back and leaves a dummy that monsters attack for 3s. Once every 14s')],
    'Eagle Eye': ['Loose Purse', T('The first bolt to hit a monster from more than 120 away knocks 3 to 8 extra gold out of it')],
    Deadshot: ['Pinned Shadow', T('Every fifth bolt pins its target in place for 1.5s. Bolts get the full Long Shot bonus against it')],
    'Repeating Crossbow': ['Repeating Crossbow', T('Every third bolt is followed by two more at other foes nearby, for 60% damage each. A lone foe takes one of them')],
    'Crippling Shot': ['Crippling Shot', T('Its bolts slow by 50% for 4s, which keeps foes at a distance')],
  },
  Dawnkeeper: {
    Radiance: ['Purifying Light', T('Its heals also remove one affliction, such as rot or a slow')],
    Halo: ['Warm Glow', T('Radiance also restores 1% health per second to every hero inside it')],
    'Saint of Dawn': ['Daybreak', T('Monsters within 140 lose their night bonus. By day, Radiance reaches 140')],
    Sunrise: ['Sunrise', T('Its healing is 50% stronger on heroes below half health')],
    'Blinding Dawn': ['Blinding Dawn', T('Radiance blinds every monster inside it: they miss 15% of their attacks')],
  },
  'Battle Friar': {
    Zeal: ['Sunbrand', T('Its mace brands the target for 5s. Radiance burns a branded monster twice as hard, from up to 200 away')],
    'Crusader Plate': ["Martyr's Fire", T('Radiance widens as it gets hurt, up to 150 at 30% health')],
    'Avatar of Light': ['Noonday', T('Every 8s in a fight Radiance flares for triple damage and slows by 40% for 4s')],
    'Solar Flare': ['Solar Flare', T('Radiance burns 10% hotter for each monster inside it, up to 50%')],
    'Righteous Charge': ['Righteous Charge', T('Its first hit on a new foe deals double damage and stuns for 1s. At most once every 6s')],
  },
  Stormcaller: {
    'Static Charge': ['Conductor', T('Arcs hit slowed monsters 50% harder')],
    'Storm Speed': ['Ride the Lightning', T('When a monster gets close it flashes away and marks every foe it left behind. Once every 12s')],
    'Eye of the Storm': ['Gathering Storm', T('After 10 bursts in one fight a storm strikes marked monsters for 60% damage twice a second for 6s')],
    'Lightning Storm': ['Lightning Storm', T('Arcs jump to 6 more foes instead of 3, and reach half again as far')],
    'Sky Bolt': ['Sky Bolt', T('Every second burst also calls a bolt from the sky onto its target for 300% damage')],
  },
  Runeward: {
    'Runed Skin': ['Rune of Silence', T('A burst keeps the monsters it hits from using skills for 3s')],
    Inscribed: ['Reflecting Rune', T('A monster that breaks one of its shields takes a hex')],
    'Runic Mastery': ['Rune Circle', T("After 3s standing still in a fight it draws a circle for 10s. Inside it, shields don't run out and hexes burst at 2")],
    'Rune Prison': ['Rune Prison', T('A burst slows the monsters it hits by 60% for 4s')],
    'Sigil Shield': ['Sigil Shield', T("Every burst also draws a sigil on the Runeward itself: a shield twice as strong as the burst's damage for 8s, and two can add up")],
  },
  Deadeye: {
    'Steady Breath': ['Held Breath', T('After 2s without moving, its next arrow passes through every monster in its path')],
    Sniper: ['First Blood', T('Its first arrow at a monster nobody has hurt yet deals 250% damage')],
    'Eagle Spirit': ['Bounty Hunter', T('Its own mark bonus grows twice as fast on a monster with a bounty, and such bounties tempt it 50% more')],
    Ricochet: ['Ricochet', T('Its arrows bounce to one more foe within 100 for 40% damage')],
    'Explosive Arrow': ['Explosive Arrow', T('Every fourth arrow explodes for 100% damage to everything within 60')],
  },
  Thornwarden: {
    'Bramble Hide': ['Briar Patch', T('When a monster gets within 60 it drops thorns that root everything around that spot for 1.5s. Once every 10s')],
    'Wild Spirit': ['Trailblazer', T("Heroes within 150 travel 15% faster outside fights and can't be slowed")],
    'Warden of the Wood': ['Living Thicket', T('When a marked monster dies, thorns mark everything within 70 and slow it by 40% for 3s')],
    Thicket: ['Thicket', T('Monsters it marks deal 12% less damage')],
    'Splinter Shot': ['Splinter Shot', T('Its arrows splinter: 25% damage to everything within 45 of the target')],
  },
  Stormtide: {
    'Salt Spray': ['Turning Tide', T('Each time the tide turns during a fight, a wave hits every foe within 90 for 80% damage')],
    'Storm Surge': ['Drowning Grip', T('The third low-tide hit on a monster holds it in place for 1.5s, once every 8s for each')],
    'Wrath of the Sea': ['Storm Tide', T('After a kill both tides run at once for 3s')],
    Tsunami: ['Tsunami', T('Its waves splash a third wider, for 75% damage instead of 50%')],
    Hailstorm: ['Hailstorm', T('At low tide every hit also rains hail on 2 more foes within 100 for 60% damage')],
  },
  Moonwell: {
    'Silver Tide': ['Slack Water', T('A hero it heals while below 30% health also takes 25% less damage for 3s')],
    'Pale Light': ['Moonlit Night', T('At night its pools are twice as wide')],
    'Mother Moon': ['Ever-full Well', T('Pools last 16s and overlapping pools add up. At most 3 at once')],
    'Full Moon': ['Full Moon', T('At high tide its healing is 40% stronger and costs no mana')],
    Moonbeam: ['Moonbeam', T('Moonlight burns monsters standing in its pools for 40% damage per second')],
  },
  Packcaller: {
    'Thicket Guardians': ['Bodyguard', T('The nearest beast within 60 takes half of each hit meant for the Packcaller')],
    'Lord of Beasts': ['Great Alpha', { p: { cap: 1 }, text: '+1 summon. One dire wolf becomes a Great Alpha with double health, and its kills heal the pack by 10%' }],
    'Hunt Together': ['Hunt Together', T('While it fights, it and its friends and beasts within 180 deal 10% more damage and take 5% less')],
    'Spirit Swarm': ['Spirit Swarm', T('When one of its beasts falls, its spirit strikes up to 5 foes within 100 for 130% damage, and the next beast comes 10s sooner')],
  },
  Wildshaper: {
    'Savage Roar': ['Savage Roar', T('As a panther or bear, its growl unnerves monsters within 100: they deal 12% less damage')],
    'Feral Frenzy': ['Scent of Blood', T('As a panther it runs 50% faster toward foes below 30% health, and a kill heals it by 10%')],
    'Avatar of the Wild': ['Third Skin', T("Below 25% health it becomes a stag. It can't attack, but runs for safety and regains 4% health per second until it reaches 50%. Once every 60s")],
    Pounce: ['Pounce', T('As a panther it leaps at its foe again every 8s. Each leap hits for 200% damage instead of 150% and stuns for 1s')],
  },
  Bonecaller: {
    'Ossuary Lord': ['Bone Armor', T('When a minion falls nearby its bones shield the Bonecaller for 6% of its health, up to 3 times over')],
    'Death Knight Vow': ['Death Knight Vow', T('One bone knight becomes a Death Knight that pulls foes onto itself every 8s and rises again 15s after it falls')],
    'Command the Dead': ['Command the Dead', T('Its minions deal 60% more damage and take 40% less')],
    'Bone Spear': ['Bone Spear', T('Every third bolt is a spear of bone: it deals double damage and passes through every monster in its path')],
  },
  Plaguebringer: {
    'Festering Wounds': ['Festering Wounds', T('A monster with 3 different afflictions bursts for 100% damage within 50, once every 6s for each')],
    Contagion: ['Contagion', T('Corpses of rotting monsters infect any monster that walks past for 10s')],
    'Plague Lord': ['Carrier', T('A rotting monster that runs home infects its lair, which loses 1% of its health per second for 5s. Once every 30s for each lair')],
    Pestilence: ['Pestilence', T('Its hits also infect every monster within 60 of the target with 60% as much rot, and slow them all by 20% for 4s')],
  },
  'Outer Herald': {
    'Herald Voice': ['Glimpse Beyond', T('Mad monsters hit other monsters 40% harder')],
    'Cosmic Dread': ['Feeding Rift', T('When a mad monster kills another, a rift pulls in foes within 60 for 60% damage')],
    'Herald Ascendant': ['Broken Loyalty', T("Leaders can't resist its madness. When one goes mad, its followers within 120 do too for 2s. Once every 20s")],
    Unmaking: ['Unmaking', T('Monsters it drives mad come undone: they take 40% more damage from everyone while the madness lasts')],
    'Void Tendrils': ['Void Tendrils', T('Each hit also lashes 2 more foes within 100 for 30% damage, and can drive them mad too')],
  },
  Mindwarden: {
    'Iron Sanity': ['Calm Mind', T("Heroes within 140 can't be frightened, and those running in fear steady themselves")],
    Lucid: ['Mind Link', T('Stuns and slows on heroes within 140 last half as long, and the attacker suffers the other half')],
    'Unbroken Mind': ['Two Puppets', T('It can hold 2 turncoats, and each is stunned for 2s when its time runs out')],
    'Mass Calm': ['Mass Calm', T('Each time it turns a monster, heroes within 180 heal 10% of their health')],
    Thoughtwall: ['Thoughtwall', T('While it holds a turncoat, it and heroes within 140 take 20% less damage')],
  },
};

/* The same for the skills of a whole class. The browser game's Ink Cloud jumps away, which takes a melee Deepcaller out of its own fight. */
const CLASS_SWAPS = {
  tide: { 'Moon Phases': ['Moon Phases', { p: { tide: .4, tideh: 10 }, text: 'Passive: tides heal and slow 40% more, and each healing hit restores 10 more health' }] },
  deep: {
    'Unstable Flesh': ['Desperate Growth', T('When it falls below half health it heals 10% and grows a Lamprey Husk for 30s: a shield worth 15% of its health, and 15% life steal. Once every 60s')],
    'Ink Cloud': ['Ink Cloud', { a: { t: 'curse', cd: 12, r: 70, wither: .25, chill: .25, d: 5 }, text: 'Clouds the monsters around its foe with ink: they deal 25% less damage and are slowed by 25% for 5s (every 12s)' }],
  },
};

/* The Pallid Mask becomes the Player, and the Starseer the Fallen Star. They keep their keys, because pictures, guilds and saved games go by those. */
const PLAYER = {
  n: 'Player', ar: .1, mr: .2, magic: 1, hp: 92, atk: 16, rng: 120, cd: 1.3, spd: 62, brave: .5, prim: 'cha', order: ['cha', 'int', 'dex', 'wis', 'con', 'str'],
  sub: [{ n: 'Tragedian', k: 'int', atk: 1.7, hp: 1.2, was: 'Masked Duelist', d: 'Act II repeats 60% of the damage, but Act I holds an audience of only 4 and lasts 4 seconds.' },
    { n: "Cassilda's Voice", k: 'cha', hp: 1.3, dr: .1, brave: .3, was: 'Tattered Saint', d: "Act I becomes a song. While it lasts, heroes nearby heal 2% of their health per second and can't be frightened." }],
};
const FALLEN_STAR = {
  n: 'Fallen Star', ar: .25, mr: .2, magic: 0, hp: 135, atk: 13, rng: 7, cd: .85, spd: 64, brave: .8, prim: 'str', order: ['str', 'wis', 'con', 'dex', 'cha', 'int'],
  sub: [{ n: 'Meteor Knight', k: 'str', atk: 1.45, hp: 1.1, was: 'Astromancer', d: 'Every hit while shining adds 10% to its next landing, up to double damage.' },
    { n: 'Evening Guard', k: 'wis', hp: 1.4, dr: .1, brave: .2, was: 'Starward', d: 'Shines for 8 seconds instead of 5, and its landing makes monsters nearby attack it.' }],
};
const SIGNATURES = {
  pallid: ['The Two Acts', 'Every 16s it performs for up to 6 monsters. Act I leaves them slow and distracted for 5s. Act II repeats 35% of the damage heroes dealt them.'],
  star: ['Falling Star', 'Every 12s it leaps onto a monster behind the front row, for 180% magic damage. That monster is stunned for 1s, and others caught in the landing are slowed by 40% for 3s. Then it shines for 5s and takes 40% less damage.'],
  friar: ['Radiance', 'Burns nearby undead and wraiths every second.'],
};
const PLAYER_SKILLS = [
  [['Innocent Opening', T("Monsters don't target it until it attacks or performs")], ['Prologue', T('Its attacks slow their target by 20% for 3s')], ['Standing Room', T('2 more monsters can join the audience')]],
  [['Cue', S(12, 'Pulls in a monster from up to 180 away, which always joins the next audience')], ['Prompter', S(14, 'The skills of the nearest hero in a fight are ready 3s sooner')],
    ['Trapdoor', S(14, 'When a monster gets close, it drops out of sight and comes up 110 away')]],
];
const FALLEN_STAR_SKILLS = [
  [['Still Burning', T('Monsters that hit it while it shines take 20% of the damage back')], ['Long Fall', T('It leaps 60 further, and a landing from over 200 away stuns the monster it leaps onto for 2s')], ['Dazzle', T('Monsters caught in the landing miss a quarter of their attacks for 4s')]],
  [['Rise Again', T('It leaps back to the nearest hero when its light runs out')], ['Star Shard', S(8, 'Hits an archer, caster or healer within 160 for 180% damage and interrupts its skills')],
    ['Burn Bright', S(14, 'When dim with monsters close by, it spends 10% of its health to shine for 3s more')]],
];
const NEW_POOLS = {
  "Cassilda's Voice": [
    [['Lost Carcosa', T('Heroes heal for 10% of the damage they deal to the audience')], ['The Hyades Shall Sing', T('The song goes on for 4s after Act I ends')], ["Camilla's Answer", S(12, 'Heals the most hurt hero within 160 by 15% of their health and frees them from slows')]],
    [['My Voice Is Dead', T('Falling below 30% health silences the song. Monsters within 120 take 150% damage and are slowed by 50% for 4s. Once every 30s')], ['Strange Moons', T("Heroes who hear the song can't be stunned or slowed")], ['Black Stars', T("The audience's attacks miss a quarter of the time, and 40% of the time at night")]],
    [['Unsung', T('The first hero who would die during Act I stays at 1 health until it ends')], ['Cloud Waves', T('The song reaches heroes within 200, and mends buildings there by 1% per second')], ['Last Verse', S(30, 'When 2 or more heroes within 160 are below 40% health, heals every hero there by 25%')]],
  ],
  Tragedian: [
    [['Stage Blood', T('The audience bleeds for 4s after Act II')], ['Foreshadowing', T('Damage dealt to the audience in the 3s before the show also counts toward Act II')], ['Prop Dagger', S(8, 'Hits for 200% damage, or 300% against a monster that saw the play in the last 20s')]],
    [['Curtain Call', T('Each monster killed by Act II brings the next show 2s closer')], ['Tragic Flaw', T('Act II repeats 90% of the damage dealt to the strongest monster in the audience')], ['Chorus', T("A quarter of the Act II damage also hits monsters within 50 that weren't in the audience")]],
    [['The King Takes the Stage', T('Monsters that survive Act II flee for 3s')], ['The Unwritten Act', T('If Act II kills 2 or more monsters, a third act deals half its damage again to the rest')], ['Bring Down the Curtain', S(24, 'Hits everything within 90 of its foe for 220% damage. All of it joins the next audience, even past the limit')]],
  ],
  'Meteor Knight': [
    [['Crater', T('The landing leaves burning ground for 4s')], ['Ember Trail', T('Monsters it leaps over take 60% damage and burn for 3s')], ['Shock Wave', S(10, 'Hits everything within 60 for 160% damage. While it shines this counts as 3 hits toward the next landing')]],
    [['White Heat', T("While shining, its sword ignores half of a monster's armor")], ['Feed the Fire', T('Each kill while shining keeps it shining 1.5s longer, up to 6s a leap')], ['Skyfall', T('Its landing calls small stars onto up to 3 archers, casters and healers within 200, for 120% damage each')]],
    [['Second Fall', T('Killing the monster it lands on lets it leap once more within 3s')], ['Blaze of Glory', T('A landing with the full 100% bonus reaches twice as far')], ['Supernova', S(30, 'At the end of its shine it lets out all its light at once, for 350% damage within 90')]],
  ],
  'Evening Guard': [
    [['Lantern', T('Heroes within 100 take 10% less damage while it shines')], ['Gentle Landing', T('The landing also shields heroes within 100 for 10% of their health for 6s')], ['Evening Bell', S(15, 'Makes monsters within 120 attack it, even while it is dim')]],
    [['Come to My Light', T('It can leap to a hero below 30% health instead of a monster')], ['Dying Light', T('When its light runs out, monsters within 80 are slowed by 40% for 3s')], ['Vesper', T('While it shines, heroes within 120 regain 1% health per second and shake off slows and fear')]],
    [['Last Star Standing', T('A killing blow makes it shine for 6s at 1 health instead, once every 3 minutes')], ['Nightfall', T('At night it takes 20% less damage between leaps')], ['North Star', S(30, "Plants its light in the ground for 8s. Heroes within 100 of it take 20% less damage and can't be frightened")]],
  ],
};
const HABITS = {
  pallid: { bm: .4, bs: -2, scout: .1, follow: 2, party: 1.8, tav: 2, prey: .3, lair: .3 },
  star: { bm: .5, bs: 0, fear: .9 },
};
/* The decoy hardly fights. The other two are stronger kinds of a beast and a skeleton. */
const NEW_PETS = pets => ({
  decoy: { ...pets.wolf, n: 'Decoy', atk: 0, atkL: 0, spd: 0, rng: 0, r: 8 },
  alpha: { ...pets.direwolf, n: 'Great Alpha', hp: pets.direwolf.hp * 2, hpL: pets.direwolf.hpL * 2, r: pets.direwolf.r + 2 },
  deathknight: { ...pets.boneknight, n: 'Death Knight', hp: pets.boneknight.hp * 1.5, hpL: pets.boneknight.hpL * 1.5, r: pets.boneknight.r + 2 },
});
export const PET_LOOKS = { decoy: ['wolf', 1], alpha: ['direwolf', 1.3], deathknight: ['boneknight', 1.25] };

/* Mutations that only one skill grows, and only for a while. Nobody gets them by chance. */
export const OWN_MUTATIONS = {
  husk: { n: 'Lamprey Husk', say: 'Bite, then! I bite back.', d: () => ({ p: { ls: .15 }, text: 'Passive: +15% life steal. Grows with a shield worth 15% of its health' }) },
};

/** Changes the tables in place. Returns where the things it removed went, as paths in GameData, for saved games that still have them. */
export function redesign({ HC, SK, SUBSK, SIG, CAI, PETS }) {
  const moved = {};
  for (const [key, change] of [['pallid', PLAYER], ['star', FALLEN_STAR]]) {
    for (const s of change.sub) {
      moved[`Heroes/${key}/Subclasses/${s.was}`] = `Heroes/${key}/Subclasses/${s.n}`;
      SUBSK[s.was].forEach((pool, tier) => pool.forEach(([old], i) => { moved[`SubclassSkills/${s.was}/${tier}/${old}`] = `SubclassSkills/${s.n}/${tier}/${NEW_POOLS[s.n][tier][i][0]}`; }));
      delete SUBSK[s.was];
      SUBSK[s.n] = NEW_POOLS[s.n];
    }
    const fresh = key === 'star' ? FALLEN_STAR_SKILLS : PLAYER_SKILLS;
    SK[key].forEach((pool, tier) => pool.forEach(([old], i) => { moved[`Skills/${key}/${tier}/${old}`] = `Skills/${key}/${tier}/${fresh[tier][i][0]}`; }));
    SK[key] = fresh;
    Object.assign(HC[key], { heal: 0, splash: 0 }, change);
    CAI[key] = HABITS[key];
  }
  Object.assign(SIG, SIGNATURES);
  for (const c of Object.values(HC)) c.sub = c.sub.map(s => (SUBS[s.n] ? { n: s.n, k: s.k, ...SUBS[s.n] } : s));
  for (const [table, pools, all] of [['SubclassSkills', SUBSK, SWAPS], ['Skills', SK, CLASS_SWAPS]])
    for (const [who, swaps] of Object.entries(all))
      for (const [old, fresh] of Object.entries(swaps)) {
        const tier = pools[who].findIndex(pool => pool.some(([n]) => n === old));
        if (tier < 0) throw new Error(`${who} has no skill called ${old}`);
        pools[who][tier][pools[who][tier].findIndex(([n]) => n === old)] = fresh;
        if (old !== fresh[0]) moved[`${table}/${who}/${tier}/${old}`] = `${table}/${who}/${tier}/${fresh[0]}`;
      }
  Object.assign(PETS, NEW_PETS(PETS));
  return moved;
}
