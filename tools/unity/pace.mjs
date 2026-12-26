// The pace of fights in Unity 0.9.0: how often everyone acts, what skills cost in mana, and what gear weighs. The browser game has none of this, so export-data.mjs adds it to its tables.
// The rules that use these numbers are in unity/Assets/Hollowmere/Sim/World.Pace.cs.

/* Seconds between actions, before Dexterity. */
const QUICK = 1.2, STEADY = 1.5, SLOW = 1.8;

const CLASSES = {
  thief: QUICK, path: QUICK, star: QUICK, sword: QUICK,
  friar: STEADY, deep: STEADY, stone: STEADY, grove: STEADY,
  tide: SLOW, pallid: SLOW, grave: SLOW, hex: SLOW, void: SLOW,
};

/* Seconds between actions, then Dexterity, Intelligence and Wisdom at level 1. */
const MONSTERS = {
  rat: [QUICK, 16, 6, 6], plague: [QUICK, 16, 6, 6], ratking: [QUICK, 16, 6, 6], roach: [QUICK, 16, 6, 6], slime: [QUICK, 8, 6, 10],
  imp: [QUICK, 14, 12, 8], caller: [STEADY, 12, 14, 10], fiend: [QUICK, 12, 12, 10],
  brood: [QUICK, 14, 8, 10], hunter: [QUICK, 14, 8, 10], spinner: [STEADY, 12, 10, 12], mother: [QUICK, 12, 10, 12],
  cutter: [STEADY, 12, 8, 8], slinger: [STEADY, 12, 8, 8], brute: [STEADY, 12, 8, 8], sharpeye: [STEADY, 12, 8, 8], chief: [STEADY, 12, 8, 8], warlord: [STEADY, 12, 8, 8],
  hexer: [SLOW, 10, 14, 14], elder: [SLOW, 10, 14, 14],
  bone: [STEADY, 8, 8, 10], knight: [STEADY, 8, 8, 10], bonearcher: [STEADY, 8, 8, 10], ghoul: [QUICK, 12, 6, 8],
  wraith: [SLOW, 10, 16, 12], revenant: [SLOW, 10, 16, 12], wisp: [SLOW, 10, 16, 12], specter: [SLOW, 10, 16, 12],
  hulk: [SLOW, 6, 6, 12], titan: [SLOW, 6, 6, 12], troll: [SLOW, 6, 6, 12], giant: [SLOW, 6, 6, 12],
  fetch: [QUICK, 12, 10, 10], crawler: [QUICK, 10, 8, 12], wyrm: [QUICK, 8, 10, 12], rider: [QUICK, 12, 10, 12], hound: [QUICK, 14, 6, 10], cairnback: [2.4, 10, 8, 10],
};

/* How many heroes it takes to beat one monster at an even level, and the lowest level it is usually met at. The category follows from the heroes: see categoryOf. */
const HEROES = {
  roach: [.12, 1], rat: [.13, 1], imp: [.17, 1], brood: [.17, 1], caller: [.19, 1],
  slinger: [.23, 1], hexer: [.25, 1], slime: [.25, 1], cutter: [.26, 1], plague: [.28, 3], bonearcher: [.29, 1], ghoul: [.3, 1], bone: [.31, 1], hound: [.31, 1], spinner: [.32, 1],
  crawler: [.57, 1], wraith: [.57, 1], sharpeye: [.57, 5], brute: [.58, 5], wisp: [.58, 1], hunter: [.69, 3], elder: [.8, 5], fetch: [.81, 1], mother: [.84, 1], chief: [.86, 1], ratking: [.87, 6], rider: [.88, 1],
  specter: [2.6, 4], knight: [2.6, 1], revenant: [2.65, 4], wyrm: [2.8, 5], fiend: [3, 5], troll: [3, 1], hulk: [3.1, 1],
  warlord: [5.1, 8], titan: [6, 4], giant: [6.2, 4], cairnback: [6.65, 1],
};
const categoryOf = heroes => heroes <= .2 ? 'Swarm' : heroes < .5 ? 'Group' : heroes <= 1 ? 'Solo' : heroes <= 4 ? 'Party' : heroes <= 8 ? 'MultiParty' : 'Raid';

/* The strength number of one hero in the middle of a game, and how much a monster has grown by then. Threat is measured against it. */
const HERO_STRENGTH = 3.815, GROWN = 1.45;
/* Threat before levels, chosen so that a grown monster counts as much as the heroes it takes to beat it. */
const threatOf = (heroes, met) => { const l = Math.max(3, met) - 1; return +(HERO_STRENGTH * heroes / (Math.sqrt((1 + .08 * l) * (1 + .04 * l)) * GROWN)).toFixed(2); };

/* Monsters whose own numbers differ from the browser game's. Health and damage put each one in its category; big ones pay for the heroes they take. */
const TUNED = {
  imp: { hp: 32, atk: 5.5, elv: 7 }, caller: { hp: 36, atk: 6.9, elv: 7 },
  cutter: { hp: 48, atk: 6.8, elv: 5 }, slinger: { hp: 40, atk: 6.7, elv: 5 }, hexer: { elv: 5 },
  slime: { hp: 62, atk: 6.2 }, plague: { hp: 45, atk: 6.5 }, bonearcher: { hp: 44, atk: 7.1 }, ghoul: { hp: 53, atk: 6.1 }, bone: { hp: 56, atk: 6.8 }, spinner: { hp: 38, atk: 6 },
  brute: { elv: 7 }, sharpeye: { hp: 67, atk: 12.2 }, elder: { hp: 65, atk: 6.5 }, chief: { hp: 195, atk: 11.2 },
  wraith: { hp: 102, atk: 9.6 }, wisp: { hp: 88, atk: 9.4 }, crawler: { hp: 128, atk: 10.7 }, fiend: { hp: 500, atk: 28, xp: 160, loot: 60 }, mother: { hp: 208, atk: 11.6 }, ratking: { hp: 128, atk: 9.6 }, rider: { hp: 187, atk: 12.8 },
  specter: { hp: 262, atk: 20, xp: 145, loot: 55 }, knight: { hp: 300, atk: 25, xp: 145, loot: 55 }, revenant: { hp: 300, atk: 18.5, ar: .4, xp: 145, loot: 55 }, wyrm: { hp: 442, atk: 22 },
  troll: { hp: 478, atk: 31, xp: 165, loot: 60 }, hulk: { hp: 549, atk: 35, xp: 170, loot: 60 },
  warlord: { hp: 913, atk: 31 }, titan: { hp: 1123, atk: 51, xp: 330, loot: 130 }, giant: { hp: 1125, atk: 49, xp: 340, loot: 135 }, cairnback: { hp: 1956, atk: 52 },
};

/* What each kind of lair is for on the map, and which send the big attacks on the town. A new lair only has to name its role: World.Bands.cs has what each role does. See LairRole. */
const LAIRS = {
  warren: { role: 'MajorFoe', attacks: true }, rift: { role: 'MajorFoe', attacks: true },
  nest: { role: 'Harasser', attacks: true }, mire: { role: 'Harasser' }, den: { role: 'Harasser' },
  cairn: { role: 'Roamer' }, spire: { role: 'Roamer' },
  grate: { role: 'Nuisance' }, hgrave: { role: 'Nuisance' }, grave: { role: 'Nuisance' },
};
/* How strong a region's monsters are. Every lair in Gloomweald keeps heroes busy in the woods, and the attacks from Emberscar's rifts are the largest crowds. */
const REGIONS = { gloom: { pow: 1 }, ember: { pow: 1.15 } };

/* Skills of these kinds, and the special ones named here, work between actions. */
const UTILITY_KINDS = ['blink', 'shield', 'taunt', 'save'], UTILITY = ['Trapdoor', 'Evening Bell'];
/* Skills that wait until someone's health is low. They cost a hero no mana, since the fight that brings a hero that low has usually emptied it. Monsters pay for theirs. */
const EMERGENCY_KINDS = ['selfheal', 'shield', 'save'], EMERGENCY = ['Last Verse'];

const WEIGHTS = { wpn: [3, 5, 8], arm: [4, 8, 14], off: [2, 4, 6] };

const round = v => +v.toFixed(4);
/* What Dexterity makes of the time between actions, as in World.Pace.cs. */
const nimble = dex => Math.max(.6, 1 - .02 * (dex - 10));

/** Adds the pace, the scores of monsters, the numbers and roles of Unity's own and the weights to the tables. A hit grows by as much as its owner slows down. */
export function pace({ HC, MT, ITEMS, LT, LEVELS }) {
  for (const [k, c] of Object.entries(HC)) {
    if (!CLASSES[k]) throw new Error(`pace.mjs has no speed for the class ${k}`);
    c.heft = round(CLASSES[k] / c.cd);
    c.cd = CLASSES[k];
  }
  for (const [k, m] of Object.entries(MT)) {
    if (!MONSTERS[k]) throw new Error(`pace.mjs has no speed for the monster ${k}`);
    if (!HEROES[k]) throw new Error(`pace.mjs does not say how many heroes the monster ${k} takes`);
    const [every, dex, int, wis] = MONSTERS[k];
    Object.assign(m, { heft: round(every * nimble(dex) / m.cd), cd: every, dex, int, wis, heroes: HEROES[k][0], category: categoryOf(HEROES[k][0]), thr: threatOf(...HEROES[k]) }, TUNED[k]);
  }
  for (const [k, l] of Object.entries(LT)) {
    if (!l.sat && !LAIRS[k]) throw new Error(`pace.mjs has no role for the lair ${k}`);
    Object.assign(l, LAIRS[k]);
  }
  for (const l of LEVELS) Object.assign(l, REGIONS[l.k]);
  for (const i of Object.values(ITEMS)) if (WEIGHTS[i.slot]) i.weight = WEIGHTS[i.slot][i.tier - 1];
  ITEMS.haste.d = 'In a hard fight: acts up to 25% sooner for 15s';
}

/** What a skill costs and how long it waits, from the wait it has in the browser game. Its text says so in place of "(every 12s)". */
export function paced(name, ability, text, hero) {
  const utility = UTILITY_KINDS.includes(ability.t) || UTILITY.includes(name), every = utility ? ability.cd : round(ability.cd / 2);
  const free = hero && (EMERGENCY_KINDS.includes(ability.t) || EMERGENCY.includes(name));
  const mana = free ? 0 : ability.cd < 10 ? 25 : ability.cd < 16 ? 40 : 60, old = ` (every ${ability.cd}s)`;
  if (!text.includes(old)) throw new Error(`The text of ${name} does not end with its wait`);
  return { ability: { ...ability, cd: every }, mana, utility, text: text.replace(old, ` (${mana || 'no'} mana, every ${every}s${utility ? ', between attacks' : ''})`) };
}
