// Turns the number tables in index.html into C# for the Unity version, so a balance change in the browser game can be pulled across.
// Run from anywhere: node tools/unity/export-data.mjs
import fs from 'fs';
import path from 'path';
import vm from 'vm';

const ROOT = path.resolve(path.dirname(new URL(import.meta.url).pathname), '../..');
const OUT = path.join(ROOT, 'unity/Assets/Hollowmere/Sim/GameData.g.cs');
const src = fs.readFileSync(path.join(ROOT, 'index.html'), 'utf8');
const version = (fs.readFileSync(path.join(ROOT, 'CHANGELOG.md'), 'utf8').match(/^## (\d+\.\d+\.\d+)/m) || [])[1] || "?";

/* The text of the object or array literal assigned to `name`, found by matching brackets outside strings and comments. */
function literal(name) {
  const at = src.search(new RegExp(`(?:const |,)${name}=[\\[{]`));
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

const BT = table('BT'), FAITH = table('FAITH'), HC = table('HC'), MT = table('MT'), LT = table('LT'), PERS = table('PERS');
const CAI_DEF = table('CAI_DEF'), CAI = table('CAI'), LEVELS = table('LEVELS'), LRANGE = table('LRANGE'), LAIR_FAR = table('LAIR_FAR');
const FIRST = table('FIRST'), LAST = table('LAST'), FIGHT = table('FIGHT'), IDLE = table('IDLE'), THIEF_PERS = table('THIEF_PERS');
const LEASH = table('LEASH'), MSZ = table('MSPR_SZ'), BW = table('BSPR_W'), LW = table('LSPR_W');

const str = s => JSON.stringify(s ?? '');
const num = v => { const n = Number(v ?? 0); return Number.isInteger(n) ? `${n}` : `${n}f`; };
const strs = a => `new[] { ${a.map(str).join(', ')} }`;
/* Only writes the fields that differ from C#'s own defaults, to keep the file readable. */
const make = (type, fields) => `new ${type} { ${fields.filter(([, v, d]) => v !== undefined && v !== d).map(([k, v]) => `${k} = ${v}`).join(', ')} }`;
const n0 = v => (v ? num(v) : undefined);
const dict = (name, type, o, f) => `    public static readonly Dictionary<string, ${type}> ${name} = new Dictionary<string, ${type}>\n    {\n${Object.entries(o).map(([k, v]) => `      [${str(k)}] = ${f(k, v)},`).join('\n')}\n    };\n`;

const building = (k, b) => make('BuildingType', [['Key', str(k)], ['Name', str(b.n)], ['Cost', n0(b.cost)], ['Radius', num(b.r)], ['Hp', num(b.hp)], ['Tax', n0(b.tax)],
  ['Hero', b.hero && str(b.hero)], ['KeepTier', num(b.kt || 1)], ['Faith', b.rel && str(b.rel)], ['Shop', b.shop ? 'true' : undefined], ['Decoration', b.deco ? 'true' : undefined],
  ['SpriteWidth', num(BW[k] || 2.8)], ['Description', str(b.desc)]]);
const sub = s => make('Subclass', [['Name', str(s.n)], ['Stat', str(s.k)], ['Hp', num(s.hp || 1)], ['Attack', num(s.atk || s.katk || 1)], ['Cooldown', num(s.cd || 1)], ['Heal', num(s.heal || 1)],
  ['Splash', num(s.splash || 1)], ['Range', n0(s.rng)], ['DamageCut', n0(s.dr)], ['Nerve', n0(s.brave)], ['TwoTargets', s.multi ? 'true' : undefined], ['HealsAll', s.aoe ? 'true' : undefined], ['Description', str(s.d)]]);
const hero = (k, h) => {
  const prims = [...new Set([h.prim, ...h.sub.map(x => x.k)])].slice(0, 2), a = { ...CAI_DEF, ...CAI[k] };
  const habits = make('Habits', [['Fear', num(a.fear)], ['BountyFear', num(a.btyFear)], ['Duty', num(a.duty)], ['Lair', num(a.lair)], ['Prey', num(a.prey)], ['Scout', num(a.scout)], ['Patrol', num(a.patrol)],
    ['PreyMax', num(a.preyMax)], ['Help', n0(a.help)], ['Lazy', num(a.lazy)], ['Retreat', n0(a.ret)], ['Wealth', num(a.wealth)], ['LikesHunts', n0(a.bm)], ['LikesScouting', n0(a.bs)],
    ['Watch', a.watch ? 'true' : undefined], ['Free', a.free ? 'true' : undefined], ['Loner', a.loner ? 'true' : undefined], ['Cover', a.cover ? 'true' : undefined]]);
  return make('HeroClass', [['Key', str(k)], ['Name', str(h.n)], ['Cost', num(h.cost)], ['Hp', num(h.hp)], ['Attack', num(h.atk)], ['Range', num(h.rng)], ['Cooldown', num(h.cd)], ['Speed', num(h.spd)],
    ['Armor', num(h.ar)], ['MagicResist', num(h.mr)], ['Magic', h.magic ? 'true' : undefined], ['Greed', num(h.greed)], ['Nerve', num(h.brave)], ['Vision', num(h.vis)], ['Heal', n0(h.heal)], ['Splash', n0(h.splash)],
    ['MainStat', str(h.prim)], ['StatOrder', strs(h.order)], ['PrimaryStats', strs(prims)], ['Subclasses', `new[] { ${h.sub.map(sub).join(', ')} }`], ['Habits', habits]]);
};
const monster = (k, m) => make('MonsterType', [['Key', str(k)], ['Name', str(m.n)], ['Family', str(m.fam)], ['Behaviour', str(m.ai)], ['Hp', num(m.hp)], ['Attack', num(m.atk)], ['Range', num(m.rng)], ['Cooldown', num(m.cd)],
  ['Speed', num(m.spd)], ['Radius', num(m.r)], ['Xp', num(m.xp)], ['Loot', num(m.loot)], ['Threat', num(m.thr)], ['Armor', n0(m.ar)], ['MagicResist', n0(m.mr)], ['Magic', m.magic ? 'true' : undefined],
  ['Dodge', n0(m.dodge)], ['Regen', n0(m.regen)], ['RegenInCombat', num(m.soft && m.soft.inC != null ? m.soft.inC : 0)], ['Heal', n0(m.heal)], ['Leader', m.aura ? 'true' : undefined], ['RiseChance', n0(m.rise)],
  ['EvolvesTo', m.evo && str(m.evo)], ['EvolveLevel', n0(m.elv)], ['Leash', num(LEASH[m.ai] || 400)], ['Sprite', str(m.spr || k)], ['SpriteSize', num(MSZ[k] || 3)]]);
const spawn = m => `new[] { ${m.map(([k, w]) => `new SpawnChance(${str(k)}, ${num(w)})`).join(', ')} }`;
const lair = (k, l) => make('LairType', [['Key', str(k)], ['Name', str(l.n)], ['Hp', num(l.hp)], ['Threat', num(l.thr)], ['Radius', num(l.r)], ['Cap', num(l.cap)], ['SpawnEvery', num(l.every)], ['Armor', n0(l.ar)], ['MagicResist', n0(l.mr)],
  ['Invulnerable', l.inv ? 'true' : undefined], ['Town', l.town ? 'true' : undefined], ['RingMin', n0(LRANGE[k] && LRANGE[k][0])], ['RingMax', n0(LRANGE[k] && LRANGE[k][1])], ['SpriteWidth', num(LW[k] || 3)], ['Monsters', spawn(l.m)]]);
const region = l => make('Region', [['Key', str(l.k)], ['Name', str(l.n)], ['Description', str(l.d)], ['Power', num(l.pow)], ['Lairs', strs(l.lairs)], ['FarLairs', strs(LAIR_FAR[l.k])],
  ['Ground', str(l.g.base)], ['Blotches', strs(l.g.blot)], ['Sand', l.g.sand && strs(l.g.sand)], ['Specks', strs(l.g.speck)], ['Fog', `new[] { ${l.g.fog.join(', ')} }`], ['Tree', str(l.g.tree)], ['TreeCount', num(l.g.treeN)],
  ['Leaves', l.g.leaf && strs(l.g.leaf.flat())]]);
const PF = { flee: 'Flee', ret: 'Retreat', hunt: 'Hunt', aggro: 'Aggro', duty: 'Duty', roam: 'Roam', slow: 'Slow', greed: 'Greed', shop: 'Shopping', pots: 'PotionsCarried', pot: 'PotionCare', bm: 'LikesHunts', bs: 'LikesScouting' };
const persona = (k, p) => make('Personality', [['Key', str(k)], ...Object.entries(PF).map(([a, b]) => [b, p[a] === undefined ? undefined : num(p[a])]), ['Pack', p.pack ? 'true' : undefined], ['ThiefWeight', num(THIEF_PERS[k] ?? 1)]]);

const ITEMS = table('IT', { Ac: (kind, every, o) => ({ kind, every, ...o }) });
const item = (k, i) => {
  const p = i.p || {}, s = i.sx || {}, a = i.a || {};
  return make('ItemType', [['Key', str(k)], ['Name', str(i.n)], ['Description', str(i.d)], ['Shop', str(i.sh)], ['Tier', num(i.tier)], ['Slot', i.slot && str(i.slot)], ['Use', i.use && str(i.use)], ['Price', num(i.cost)], ['ResearchCost', num(i.res)],
    ['Power', n0(i.v)], ['Attack', n0(p.atkF)], ['Armor', n0(p.ar)], ['MagicResist', n0(p.mr)], ['Hp', n0(p.hpF)], ['Dodge', n0(p.dodge)], ['Crit', n0(p.crit)], ['Regen', n0(p.regen)], ['LifeSteal', n0(p.ls)], ['Speed', num(p.spd || 1), '1'],
    ['MainStat', n0(s.prim)], ['Con', n0(s.con)], ['Dex', n0(s.dex)], ['AllStats', n0(s.all)], ['BlastEvery', n0(a.every)], ['BlastRadius', n0(a.r)], ['BlastPower', n0(a.m)]]);
};
const buildOrder = table('BUILD');
fs.writeFileSync(OUT, `// Generated by tools/unity/export-data.mjs from index.html ${version}. Do not edit by hand: change the table in index.html and run the script again.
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
${dict('Faiths', 'FaithType', FAITH, (k, f) => make('FaithType', [['Key', str(k)], ['Name', str(f.n)], ['Description', str(f.d)], ['Temples', strs(f.t)]]))}
${dict('Heroes', 'HeroClass', HC, hero)}
${dict('Monsters', 'MonsterType', MT, monster)}
${dict('Lairs', 'LairType', LT, lair)}
${dict('Personalities', 'Personality', PERS, persona)}
${dict('Items', 'ItemType', ITEMS, item)}
    public static readonly Region[] Regions =
    {
${LEVELS.map(l => `      ${region(l)},`).join('\n')}
    };
  }
}
`);
console.log(`Wrote ${path.relative(ROOT, OUT)} from version ${version}: ${Object.keys(BT).length} buildings, ${Object.keys(HC).length} classes, ${Object.keys(MT).length} monsters, ${Object.keys(LT).length} lairs, ${LEVELS.length} regions, ${Object.keys(ITEMS).length} items`);
