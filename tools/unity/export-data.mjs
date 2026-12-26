// Turns the number tables in index.html into C# for the Unity version, so a balance change in the browser game can be pulled across.
// Run from anywhere: node tools/unity/export-data.mjs
import fs from 'fs';
import path from 'path';
import vm from 'vm';
import { redesign, PET_LOOKS, OWN_MUTATIONS } from './redesign.mjs';
import { pace, paced } from './pace.mjs';

const ROOT = path.resolve(path.dirname(new URL(import.meta.url).pathname), '../..');
const OUT = path.join(ROOT, 'unity/Assets/Hollowmere/Sim/GameData.g.cs');
const src = fs.readFileSync(path.join(ROOT, 'index.html'), 'utf8');
const version = (fs.readFileSync(path.join(ROOT, 'CHANGELOG.md'), 'utf8').match(/^## (\d+\.\d+\.\d+)/m) || [])[1] || "?";

/* The text of the object or array literal assigned to `name`, found by matching brackets outside strings and comments. */
function literal(name) {
  const at = src.search(new RegExp(`(?:const |,\\s*)${name}=[\\[{]`));
  if (at < 0) throw new Error(`index.html has no table called ${name}`);
  const start = src.indexOf('=', at) + 1;
  let depth = 0;
  for (let i = start; i < src.length; i++) {
    const c = src[i];
    if (c === "'" || c === '"' || c === '`') { for (i++; src[i] !== c; i++) if (src[i] === '\\') i++; continue; }
    if (c === '/' && src[i + 1] === '*') { i = src.indexOf('*/', i) + 1; continue; }
    if (c === '{' || c === '[') depth++;
    if (c === '}' || c === ']') if (--depth === 0) return src.slice(start, i + 1);
  }
  throw new Error(`${name} never closes`);
}
const table = (name, helpers = {}) => vm.runInNewContext(`(${literal(name)})`, helpers);

const BT = table('BT'), FAITH = table('FAITH'), HC = table('HC'), MT = merged('MT'), LT = table('LT'), PERS = table('PERS');
const CAI_DEF = table('CAI_DEF'), CAI = table('CAI'), LEVELS = table('LEVELS'), LRANGE = table('LRANGE'), LAIR_FAR = table('LAIR_FAR');
const FIRST = table('FIRST'), LAST = table('LAST'), FIGHT = table('FIGHT'), IDLE = table('IDLE'), THIEF_PERS = table('THIEF_PERS');
const SIG = table('SIG'), LEASH = merged('LEASH'), MSZ = table('MSPR_SZ'), BW = table('BSPR_W'), LW = table('LSPR_W');
const GTOWN = table('GTOWN'), GHALL = table('GHALL'), GOUT = table('GOUT'), POI = table('POI'), POI_W = Object.fromEntries(table('POI_W')), NIGHT_FAM = table('NIGHT_FAM');
const WILD_KINDS = table('WILD_KINDS'), WILD_FAV = table('WILD_FAV'), WILDK = pushed('WILDK');
const CLS_LOYAL = table('CLS_LOYAL'), PERS_LOYAL = table('PERS_LOYAL'), PJOIN = table('PJOIN'), CJOIN = table('CJOIN'), PREL = table('PREL'), DECO = table('DECO');
/* Drawn in code in the browser game. The Unity version has painted pictures for them, cut out by cut-sheets.py, with these widths. */
Object.assign(BW, { guildhall: 3.3, statue: 3.8, tavern: 3.3, well: 3.2, stalls: 3.2, garden: 3.2, board: 3.6, mill: 3.6, bakery: 3.3 });

const str = s => JSON.stringify(s ?? '');
const num = v => { const n = Number(v ?? 0); return Number.isInteger(n) ? `${n}` : `${n}f`; };
const strs = a => `new[] { ${a.map(str).join(', ')} }`;
/* Only writes the fields that differ from C#'s own defaults, to keep the file readable. */
const make = (type, fields) => `new ${type} { ${fields.filter(([, v, d]) => v !== undefined && v !== d).map(([k, v]) => `${k} = ${v}`).join(', ')} }`;
const n0 = v => (v ? num(v) : undefined);
const dict = (name, type, o, f) => `    public static readonly Dictionary<string, ${type}> ${name} = new Dictionary<string, ${type}>\n    {\n${Object.entries(o).map(([k, v]) => `      [${str(k)}] = ${f(k, v)},`).join('\n')}\n    };\n`;

const building = (k, b) => make('BuildingType', [['Key', str(k)], ['Name', str(b.n)], ['Cost', n0(b.cost)], ['Radius', num(b.r)], ['Hp', num(b.hp)], ['Tax', n0(b.tax)],
  ['Hero', b.hero && str(b.hero)], ['KeepTier', num(b.kt || 1)], ['Faith', b.rel && str(b.rel)], ['Shop', b.shop ? 'true' : undefined], ['Decoration', b.deco ? 'true' : undefined], ['Unlit', b.nolight ? 'true' : undefined],
  ['SpriteWidth', num(BW[k] || 2.8)], ['Description', str(b.desc)]]);
const sub = s => make('Subclass', [['Name', str(s.n)], ['Stat', str(s.k)], ['Hp', num(s.hp || 1)], ['Attack', num(s.atk || 1)], ['Cooldown', num(s.cd || 1)], ['Heal', num(s.heal || 1)],
  ['Splash', num(s.splash || 1)], ['Range', n0(s.rng)], ['DamageCut', n0(s.dr)], ['Nerve', n0(s.brave)], ['TwoTargets', s.multi ? 'true' : undefined], ['HealsAll', s.aoe ? 'true' : undefined],
  ['KnifeAttack', n0(s.katk)], ['BowAttack', n0(s.batk)], ['BowRange', n0(s.brng)], ['BowCooldown', n0(s.bcd)], ['Description', str(s.d)]]);
const habitsOf = (a, party) => make('Habits', [['Fear', num(a.fear)], ['BountyFear', num(a.btyFear)], ['Duty', num(a.duty)], ['Lair', num(a.lair)], ['Prey', num(a.prey)], ['Scout', num(a.scout)], ['Patrol', num(a.patrol)],
    ['PreyMax', num(a.preyMax)], ['Help', n0(a.help)], ['Lazy', num(a.lazy)], ['Places', num(a.poi)], ['Retreat', n0(a.ret)], ['Wealth', num(a.wealth)], ['LikesHunts', n0(a.bm)], ['LikesScouting', n0(a.bs)],
    ['Watch', a.watch ? 'true' : undefined], ['Free', a.free ? 'true' : undefined], ['Loner', a.loner ? 'true' : undefined], ['Cover', a.cover ? 'true' : undefined],
  ['Party', num(+(a.party * party).toFixed(4)), '1'], ['Follow', num(a.follow), '1'], ['Tavern', num(a.tav), '1']]);
const hero = (k, h) => {
  const prims = [...new Set([h.prim, ...h.sub.map(x => x.k)])].slice(0, 2), habits = habitsOf({ ...CAI_DEF, ...CAI[k] }, CJOIN[k] || 1);
  return make('HeroClass', [['Key', str(k)], ['Name', str(h.n)], ['Cost', num(h.cost)], ['Hp', num(h.hp)], ['Attack', num(h.atk)], ['Range', num(h.rng)], ['Cooldown', num(h.cd)], ['Heft', num(h.heft)], ['Speed', num(h.spd)],
    ['Armor', num(h.ar)], ['MagicResist', num(h.mr)], ['Magic', h.magic ? 'true' : undefined], ['Greed', num(h.greed)], ['Nerve', num(h.brave)], ['Vision', num(h.vis)], ['Heal', n0(h.heal)], ['Splash', n0(h.splash)],
    ['Signature', str(SIG[k][0])], ['SignatureText', str(SIG[k][1])], ['MainStat', str(h.prim)], ['StatOrder', strs(h.order)], ['PrimaryStats', strs(prims)], ['Loyalty', num(CLS_LOYAL[k] ?? .5)], ['Subclasses', `new[] { ${h.sub.map(sub).join(', ')} }`], ['Habits', habits]]);
};
const monster = (k, m) => make('MonsterType', [['Key', str(k)], ['Name', str(m.n)], ['Family', str(m.fam)], ['Behaviour', str(m.ai)], ['Hp', num(m.hp)], ['Attack', num(m.atk)], ['Range', num(m.rng)], ['Cooldown', num(m.cd)], ['Heft', num(m.heft)], ['Dex', num(m.dex)], ['Int', num(m.int)], ['Wis', num(m.wis)],
  ['Speed', num(m.spd)], ['Radius', num(m.r)], ['Xp', num(m.xp)], ['Loot', num(m.loot)], ['Threat', num(m.thr)], ['Category', 'MonsterCategory.' + m.category], ['HeroesNeeded', num(m.heroes)], ['Armor', n0(m.ar)], ['MagicResist', n0(m.mr)], ['Magic', m.magic ? 'true' : undefined],
  ['Dodge', n0(m.dodge)], ['Regen', n0(m.regen)], ['RegenInCombat', num(m.soft && m.soft.inC != null ? m.soft.inC : 0)], ['Heal', n0(m.heal)], ['Leader', m.aura ? 'true' : undefined], ['RiseChance', n0(m.rise)],
  ['Spoils', m.spoils ? 'true' : undefined], ['EvolvesTo', m.evo && str(m.evo)], ['EvolveLevel', n0(m.elv)], ['Leash', num(LEASH[m.ai] || 400)], ['Sprite', str(k)], ['SpriteSize', num(MSZ[k] || 3)]]);
const spawn = m => `new[] { ${m.map(([k, w]) => `new SpawnChance(${str(k)}, ${num(w)})`).join(', ')} }`;
const lair = (k, l) => make('LairType', [['Key', str(k)], ['Name', str(l.n)], ['Role', l.role && 'LairRole.' + l.role], ['BigAttacks', l.attacks ? 'true' : undefined], ['Hp', num(l.hp)], ['Threat', num(l.thr)], ['Radius', num(l.r)], ['Cap', num(l.cap)], ['SpawnEvery', num(l.every)], ['Armor', n0(l.ar)], ['MagicResist', n0(l.mr)],
  ['Invulnerable', l.inv ? 'true' : undefined], ['Town', l.town ? 'true' : undefined], ['Outbuilding', l.sat ? 'true' : undefined], ['RingMin', n0(LRANGE[k] && LRANGE[k][0])], ['RingMax', n0(LRANGE[k] && LRANGE[k][1])], ['SpriteWidth', num(LW[k] || 3)], ['Monsters', spawn(l.m)]]);
const village = (d, i) => make('VillageSize', [['Name', str(d.n)], ['Seat', str(GHALL[i + 1])], ['Cap', num(d.cap)], ['SpawnRate', num(d.sp)], ['Hp', num(d.hp)], ['Adds', strs(GOUT[i + 1])], ['Monsters', spawn(d.m)]]);
const place = (k, p) => make('PlaceType', [['Key', str(k)], ['Name', str(p.n)], ['Description', str(p.d)], ['Says', str(p.say)], ['Radius', num(p.r)], ['Weight', n0(POI_W[k])]]);
const night = (k, f) => make('NightHabits', [['Attack', num(f.atk || 1), '1'], ['Speed', num(f.spd || 1), '1'], ['Notice', num(f.ag || 1), '1'], ['Spawns', num(f.sp || 1), '1']]);
const wanderer = o => make('Wanderer', [['Monster', str(o.k)], ['Weight', num(o.w)], ['Fewest', num(o.n[0])], ['Most', num(o.n[1])], ['AtOnce', n0(o.max)],
  ['Favourite', `new Dictionary<string, float> { ${Object.entries(WILD_FAV).filter(([, f]) => f[o.k]).map(([r, f]) => `[${str(r)}] = ${num(f[o.k])}`).join(', ')} }`]]);
const region = l => make('Region', [['Key', str(l.k)], ['Name', str(l.n)], ['Description', str(l.d)], ['Power', num(l.pow)], ['Lairs', strs(l.lairs)], ['FarLairs', strs(LAIR_FAR[l.k])],
  ['Ground', str(l.g.base)], ['Blotches', strs(l.g.blot)], ['Sand', l.g.sand && strs(l.g.sand)], ['Specks', strs(l.g.speck)], ['Fog', `new[] { ${l.g.fog.join(', ')} }`], ['TreeCount', num(l.g.treeN)]]);
const PF = { flee: 'Flee', ret: 'Retreat', hunt: 'Hunt', aggro: 'Aggro', duty: 'Duty', roam: 'Roam', slow: 'Slow', greed: 'Greed', shop: 'Shopping', pots: 'PotionsCarried', pot: 'PotionCare', bm: 'LikesHunts', bs: 'LikesScouting' };
const persona = (k, p) => make('Personality', [['Key', str(k)], ...Object.entries(PF).map(([a, b]) => [b, p[a] === undefined ? undefined : num(p[a])]), ['Pack', p.pack ? 'true' : undefined], ['ThiefWeight', num(THIEF_PERS[k] ?? 1)],
  ['Loyalty', n0(PERS_LOYAL[k])], ['Party', num(PJOIN[k] || 1), '1'], ['GetsOn', PREL[k] && `new Dictionary<string, int> { ${Object.entries(PREL[k]).map(([o, v]) => `[${str(o === '_' ? '' : o)}] = ${v}`).join(', ')} }`]]);

const ITEMS = table('IT', { Ac: (kind, every, o) => ({ kind, every, ...o }) });
const item = (k, i) => {
  const p = i.p || {}, s = i.sx || {}, a = i.a || {};
  return make('ItemType', [['Key', str(k)], ['Name', str(i.n)], ['Description', str(i.d)], ['Shop', str(i.sh)], ['Tier', num(i.tier)], ['Slot', i.slot && str(i.slot)], ['Use', i.use && str(i.use)], ['Weight', n0(i.weight)], ['Price', num(i.cost)], ['ResearchCost', num(i.res)],
    ['Power', n0(i.v)], ['Attack', n0(p.atkF)], ['Armor', n0(p.ar)], ['MagicResist', n0(p.mr)], ['Hp', n0(p.hpF)], ['Dodge', n0(p.dodge)], ['Crit', n0(p.crit)], ['Regen', n0(p.regen)], ['LifeSteal', n0(p.ls)], ['Speed', num(p.spd || 1), '1'],
    ['MainStat', n0(s.prim)], ['Con', n0(s.con)], ['Dex', n0(s.dex)], ['AllStats', n0(s.all)], ['BlastEvery', n0(a.every)], ['BlastRadius', n0(a.r)], ['BlastPower', n0(a.m)]]);
};
// ---------- skills, mutations, pets and god powers ----------

const Pa = o => ({ p: o }), Ac = (t, cd, o) => ({ a: { t, cd, ...o } });
/* Runs `const name={...}` together with every later `Object.assign(name,{...})`. */
function merged(name, helpers = {}) {
  const parts = [literal(name)];
  for (const m of src.matchAll(new RegExp(`Object\\.assign\\(${name},(?=\\{)`, 'g'))) {
    let depth = 0, i = m.index + m[0].length;
    for (const start = i; i < src.length; i++) {
      const c = src[i];
      if (c === "'" || c === '"') { for (i++; src[i] !== c; i++) if (src[i] === '\\') i++; continue; }
      if (c === '{') depth++;
      if (c === '}' && --depth === 0) { parts.push(src.slice(start, i + 1)); break; }
    }
  }
  return vm.runInNewContext(`Object.assign(${parts.map(p => `(${p})`).join(',')})`, helpers);
}
/* Runs `const name=[...]` together with every later `name.push(...)` of plain objects. */
function pushed(name) {
  const more = [...src.matchAll(new RegExp(`^${name}\\.push\\((.*)\\);$`, 'gm'))].map(m => m[1]);
  return vm.runInNewContext(`[...${literal(name)},${more.join(',')}]`);
}
const SK = merged('SK', { Pa, Ac }), SUBSK = merged('SUBSK', { Pa, Ac }), SKFX = merged('SKFX'), MUTS = table('MUTS', { Pa, Ac }), PETS = table('PETS');
const moved = redesign({ HC, SK, SUBSK, SIG, CAI, PETS });
pace({ HC, MT, ITEMS, LT, LEVELS });
const SPELLS = table('SPELLS'), TEMPLE_UP = table('TEMPLE_UP'), TEMPLE_WORK = table('TEMPLE_WORK');
/* The browser game's own wording for what a skill does. */
const from = src.indexOf('const PL={'), describe = vm.runInNewContext(`${src.slice(from, src.indexOf('function aggr(', from))};skDesc`);

/* Fields are translated by name, and one that is not listed here stops the script, so a new kind of skill can't be dropped by accident. */
const PERKS = { atk: 'Attack', hp: 'Hp', cd: 'Interval', spd: 'Speed', heal: 'Heal', rng: 'Range', ar: 'Armor', mr: 'MagicResist', dodge: 'Dodge', ls: 'LifeSteal', crit: 'Crit', regen: 'Regen', brave: 'Nerve', vis: 'Vision',
  stab: 'Backstab', mom: 'Momentum', hexd: 'HexBlast', mark: 'Mark', rad: 'Radiance', tide: 'Tide', tideh: 'TideHeal', guard: 'Guard', mad: 'Madness', cap: 'Summons', affp: 'Affliction', formp: 'BeastForm' };
const KINDS = { strike: 'Strike', cleave: 'Area', curse: 'Curse', volley: 'Volley', selfheal: 'HealSelf', shield: 'Shield', buff: 'Buff', gheal: 'HealGroup', save: 'Save', taunt: 'Taunt', blink: 'Leap', special: 'Special' };
const ABILITY = { cd: 'Every', r: 'Radius', m: 'Power', st: 'Stun', n: 'Shots', w: 'Below', f: 'Heals', dr: 'DamageCut', d: 'Lasts', atk: 'AttackUp', a: 'HealAmount', rot: 'Rot', wither: 'Wither', frail: 'Frailty', chill: 'Chill',
  kb: 'KnockBack', slow: 'Slow', sd: 'EffectLasts', bleed: 'Bleed', expose: 'Expose', daze: 'Daze', fear: 'Fear', exec: 'Finisher' };
const fields = (o, names, what) => Object.entries(o).map(([k, v]) => {
  if (!names[k]) throw new Error(`${what} uses "${k}", which the Unity version does not know yet`);
  return [names[k], num(+(+v).toFixed(4))];
});
const skill = ([n, d], hero) => {
  if (d.a && !KINDS[d.a.t]) throw new Error(`${n} is a "${d.a.t}" skill, which the Unity version does not know yet`);
  const now = d.a && paced(n, d.a, d.text ?? describe(d), hero), { t, at, ...rest } = now?.ability || {};
  return make('Skill', [['Name', str(n)], ['Color', SKFX[n] ? str(SKFX[n][1].slice(0, 7)) : undefined], ['Picture', now && SKFX[n] ? str(SKFX[n][0]) : undefined], ['PictureSize', now && SKFX[n]?.[2] ? num(SKFX[n][2]) : undefined], ['Passive', d.p && make('Perks', fields(d.p, PERKS, n))],
    ['Ability', now && make('Ability', [['Kind', `AbilityKind.${KINDS[t]}`], ['Mana', n0(now.mana)], ['Utility', now.utility ? 'true' : undefined], ['AtFoe', at === 'foe' ? 'true' : undefined], ...fields(rest, ABILITY, n)])],
    ['Description', str(now?.text ?? d.text ?? describe(d))]]);
};
const pool = (tiers, hero) => `new[]\n      {\n${tiers.map(t => `        new[] { ${t.map(s => skill(s, hero)).join(', ')} },`).join('\n')}\n      }`;
const mutation = (k, m) => make('Mutation', [['Key', str(k)], ['Name', str(m.n)], ['Says', str(m.say)], ['Skill', skill([m.n, m.d(1)], true)], ['Strong', skill([m.n, m.d(1.25)], true)]]);
const PET_SIZE = JSON.parse(src.match(/PH=(\{wolf:[^}]*\})/)[1].replace(/(\w+):/g, '"$1":').replace(/:\./g, ':0.'));
const pet = (k, p) => make('PetType', [['Key', str(k)], ['Name', str(p.n)], ['Hp', num(p.hp)], ['HpPerLevel', num(p.hpL)], ['Attack', num(p.atk)], ['AttackPerLevel', num(p.atkL)], ['Cooldown', num(p.cd)], ['Speed', num(p.spd)], ['Range', num(p.rng)],
  ['Radius', num(p.r)], ['Armor', n0(p.ar)], ['MagicResist', n0(p.mr)], ['SpriteSize', num(+(PET_LOOKS[k] ? PET_SIZE[PET_LOOKS[k][0]] * PET_LOOKS[k][1] : PET_SIZE[k]).toFixed(4))]]);
const powerKey = n => n.toLowerCase().replace(/[^a-z]/g, '');
const powers = Object.fromEntries(Object.entries(SPELLS).flatMap(([temple, list]) => list.map(p => [powerKey(p.n), { ...p, temple }])));
const power = (k, p) => make('PowerType', [['Key', str(k)], ['Name', str(p.n)], ['Description', str(p.d)], ['Temple', str(p.temple)], ['Level', num(p.lv)], ['Cost', num(p.cost)], ['Every', num(p.cd)], ['Radius', num(p.r)], ['Color', str(p.c.slice(0, 7))],
  ['Target', p.tgt && `PowerTarget.${p.tgt === 'hero' ? 'Hero' : 'Monster'}`], ['ReachesFog', p.fog ? 'true' : undefined], ['Delay', n0(p.delay)]]);

const buildOrder = table('BUILD');
fs.writeFileSync(OUT, `// Generated by tools/unity/export-data.mjs from index.html ${version}, redesign.mjs and pace.mjs. Do not edit by hand: change the table in one of those and run the script again.
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  public static class GameData
  {
    public const string SourceVersion = ${str(version)};
    public static readonly string[] BuildOrder = ${strs(buildOrder)};
    public static readonly string[] FirstNames = ${strs(FIRST)};
    public static readonly string[] LastNames = ${strs(LAST)};
    public static readonly string[] FightLines = ${strs(FIGHT)};
    public static readonly string[] IdleLines = ${strs(IDLE)};
${dict('Buildings', 'BuildingType', BT, building)}
    /// <summary>What the townsfolk put up for show as the town grows.</summary>
${dict('Decorations', 'DecorationPlan', DECO, (k, d) => make('DecorationPlan', [['FirstAt', num(d.first)], ['OneMorePer', num(d.per)], ['Most', num(d.max)], ['AtTheEdge', d.far ? 'true' : undefined]]))}
${dict('Faiths', 'FaithType', FAITH, (k, f) => make('FaithType', [['Key', str(k)], ['Name', str(f.n)], ['Description', str(f.d)], ['Temples', strs(f.t)]]))}
${dict('Heroes', 'HeroClass', HC, hero)}
    /// <summary>What a class with no habits of its own does. Party leaders on an outing go by these, whatever their class.</summary>
    public static readonly Habits CommonHabits = ${habitsOf(CAI_DEF, 1)};

${dict('Monsters', 'MonsterType', MT, monster)}
${dict('Lairs', 'LairType', LT, lair)}
    /// <summary>What a gnarling village is at each size, smallest first.</summary>
    public static readonly VillageSize[] Villages =
    {
${GTOWN.slice(1).map((d, i) => `      ${village(d, i)},`).join('\n')}
    };
${dict('Places', 'PlaceType', POI, place)}
    /// <summary>How monster families change in the dark.</summary>
${dict('Night', 'NightHabits', NIGHT_FAM, night)}
    /// <summary>How likely each kind of lair is to send out a wandering band. A lair of that kind on the map adds 1.</summary>
${dict('BandKinds', 'float', WILD_KINDS, (k, w) => num(w))}
    /// <summary>Monsters that belong to no lair.</summary>
    public static readonly Wanderer[] Wanderers =
    {
${WILDK.map(o => `      ${wanderer(o)},`).join('\n')}
    };

${dict('Personalities', 'Personality', PERS, persona)}
${dict('Items', 'ItemType', ITEMS, item)}
    /// <summary>What each hero class and monster family can learn: a list for every tier, of which it gets one skill at random.</summary>
${dict('Skills', 'Skill[][]', SK, (k, t) => pool(t, k in HC))}
    /// <summary>What a subclass can learn at levels 10, 15 and 20.</summary>
${dict('SubclassSkills', 'Skill[][]', SUBSK, (k, t) => pool(t, true))}
${dict('Mutations', 'Mutation', MUTS, mutation)}
    /// <summary>Mutations that a skill of the same hero grows for a while. A Deepcaller never gives these by chance.</summary>
${dict('OwnMutations', 'Mutation', OWN_MUTATIONS, mutation)}
${dict('Pets', 'PetType', PETS, pet)}
${dict('Powers', 'PowerType', powers, power)}
    /// <summary>Where things went that an older version had, as paths in this class. SaveGame looks here.</summary>
    public static readonly Dictionary<string, string> Moved = new Dictionary<string, string>
    {
${Object.entries(moved).map(([a, b]) => `      [${str(a)}] = ${str(b)},`).join('\n')}
    };
    /// <summary>Gold and work to raise a temple to a level.</summary>
    public static readonly int[] TempleCost = { ${TEMPLE_UP.join(', ')} };
    public static readonly float[] TempleWork = { ${TEMPLE_WORK.join(', ')} };

    public static readonly Region[] Regions =
    {
${LEVELS.map(l => `      ${region(l)},`).join('\n')}
    };
  }
}
`);
console.log(`Wrote ${path.relative(ROOT, OUT)} from version ${version}: ${Object.keys(BT).length} buildings, ${Object.keys(HC).length} classes, ${Object.keys(MT).length} monsters, ${Object.keys(LT).length} lairs, ${LEVELS.length} regions, ${Object.keys(ITEMS).length} items, ${[...Object.values(SK), ...Object.values(SUBSK)].flat(2).length} skills, ${Object.keys(powers).length} god powers`);
