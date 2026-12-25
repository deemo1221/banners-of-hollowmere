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

/* Monsters whose own numbers differ from the browser game's. */
const TUNED = {
  revenant: { hp: 160, atk: 12, ar: .4 },
};

/* Skills of these kinds, and the special ones named here, work between actions. */
const UTILITY_KINDS = ['blink', 'shield', 'taunt', 'save'], UTILITY = ['Trapdoor', 'Evening Bell'];
/* Skills that wait until someone's health is low. They cost a hero no mana, since the fight that brings a hero that low has usually emptied it. Monsters pay for theirs. */
const EMERGENCY_KINDS = ['selfheal', 'shield', 'save'], EMERGENCY = ['Last Verse'];

const WEIGHTS = { wpn: [3, 5, 8], arm: [4, 8, 14], off: [2, 4, 6] };

const round = v => +v.toFixed(4);
/* What Dexterity makes of the time between actions, as in World.Pace.cs. */
const nimble = dex => Math.max(.6, 1 - .02 * (dex - 10));

/** Adds the pace, the scores of monsters, the monster numbers of Unity's own and the weights to the tables. A hit grows by as much as its owner slows down. */
export function pace({ HC, MT, ITEMS }) {
  for (const [k, c] of Object.entries(HC)) {
    if (!CLASSES[k]) throw new Error(`pace.mjs has no speed for the class ${k}`);
    c.heft = round(CLASSES[k] / c.cd);
    c.cd = CLASSES[k];
  }
  for (const [k, m] of Object.entries(MT)) {
    if (!MONSTERS[k]) throw new Error(`pace.mjs has no speed for the monster ${k}`);
    const [every, dex, int, wis] = MONSTERS[k];
    Object.assign(m, { heft: round(every * nimble(dex) / m.cd), cd: every, dex, int, wis }, TUNED[k]);
  }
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
