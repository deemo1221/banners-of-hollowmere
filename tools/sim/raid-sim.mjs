// Raid-defense sim: loads index.html headless, builds a small town with heroes, sends a raid at it,
// First run: python3 tools/sim/prep.py index.html /tmp/sim.html  (adds a test hook to a copy of the game)
// Usage: node tools/sim/raid-sim.mjs /tmp/sim.html <runsPerScenario> <out.json>   (ONLY=1 runs the warband alone)
import { chromium } from 'playwright';
import fs from 'fs';
const [file, runsArg, out] = process.argv.slice(2);
const RUNS = +runsArg || 20;
const browser = await chromium.launch();
const page = await browser.newPage();
await page.addInitScript(() => { window.requestAnimationFrame = () => 0; });
const errs = [];
page.on('pageerror', e => errs.push(String(e)));
await page.goto('file://' + file);
await page.waitForTimeout(500);

let res = await page.evaluate(async ([_R, body]) => window.__ev(body), [RUNS, `(()=>{const RUNS=${RUNS};window.ONLY=${process.env.ONLY?1:0};
  const LVS = ['vale', 'frost', 'ember', 'gloom'].filter(k => LEVELS.some(v => v.k === k));
  const lvKeys = LVS.length ? LVS : LEVELS.map(v => v.k);
  const SCEN = (window.ONLY?{warband:{lair:"warren",n:7,chief:true}}:null)||{
    warband: { lair: 'warren', n: 7, chief: true },   // gnarling warband, the classic first big raid
    imps: { lair: 'rift', n: 7 },                      // Ember Rift eruption
    dead: { lair: 'grave', n: 3 },                     // risen dead
    hulks: { lair: 'mire', n: 2 },                     // two bog hulks
  };
  const HALLS = ['hall', 'lodge', 'thief', 'spire'];
  const out = [];
  let rec = null;
  window.__onFear = function (h, m) { if (rec && m && m.raid && !(h.bag&&h.bag.draught>0)) { rec.fears++; rec.fled.add(h.id); (window.__fl ||= []).push([h.hg||0, Math.round(dist(h,keep())), h.lvl, h.cls, Math.round(dist(m,keep())), h.holdT>S.t?1:0, h.hp/h.maxhp]); } };
  for (const [sk, sc] of Object.entries(SCEN)) for (let run = 0; run < RUNS; run++) {
    window.FORCE_LV = lvKeys[run % lvKeys.length];
    newGame(); S.paused = true;
    const k = keep();
    for (const l of S.lairs) l.dead = true; S.lairs = []; S.mon = [];
    HALLS.forEach((t, i) => { const a = i * 1.57 + .6; mkBld(t, k.x + Math.cos(a) * 170, k.y + Math.sin(a) * 170, true); });
    S.t = 300;
    const halls = S.bld.filter(b => b.T.hero);
    // 6 heroes, levels 1-4 like the first raids
    for (let i = 0; i < 6; i++) { const h = mkHero(halls[i % halls.length].T.hero, halls[i % halls.length]); const L = 1 + Math.floor(Math.random() * 4); while (h.lvl < L) gainXp(h, xpNeed(h) - h.xp); h.hp = h.maxhp; }
    for (let i = 0; i < 30 * 20; i++) update(.05);   // town settles: guards, peasants, heroes walk about
    for (const m of S.mon) m.dead = true; S.mon = [];
    // the raid
    const a = Math.random() * 6.283, d = 650;
    const lx = k.x + Math.cos(a) * d, ly = k.y + Math.sin(a) * d;
    const l = mkLair(sc.lair, lx, ly); S.mon = S.mon.filter(m => m.home !== l);
    const raiders = [];
    for (let i = 0; i < sc.n; i++) { const m = spawnMon(l); if (sc.chief && i === 0) { m.T = MT.chief; monStats(m); m.hp = m.maxhp; } raiders.push(m); }
    l.dead = true; S.lairs = S.lairs.filter(o => o !== l);
    for (const m of raiders) { m.raid = true; m.goal = null; }
    for (const h of S.her) h.atHome = dist(h, k) < 600 && !h.dead;
    rec = { fears: 0, fled: new Set() };
    const fought = new Set(); const b0 = S.bld.filter(b=>b.done&&!b.dead).map(b=>[b,b.hp]);
    let tEnd = 120;
    for (let i = 0; i < 120 * 20; i++) {
      update(.05);
      for (const h of S.her) if (!h.dead && h.foe && h.foe.raid) fought.add(h.id);
      if (raiders.every(m => m.dead)) { tEnd = i * .05; break; }
    }
    const home = S.her.filter(h => h.atHome);
    const peak = 0;
    out.push({ sc: sk, lv: S.lv, heroes: home.length, fled: home.filter(h => rec.fled.has(h.id)).length,
      fought: home.filter(h => fought.has(h.id)).length,
      stood: home.filter(h => fought.has(h.id) && !rec.fled.has(h.id)).length,
      fears: rec.fears, hs: home.map(h=>[h.cls,h.lvl,rec.fled.has(h.id)?1:0,fought.has(h.id)?1:0,h.dead?1:0]), deaths: S.her.filter(h => h.dead).length,
      killed: raiders.filter(m => m.dead).length, raiders: raiders.length, tEnd,
      bldLost: Math.round(b0.reduce((s,[b,h])=>s+Math.max(0,h-(b.dead?0:b.hp)),0)), keepDead: !keep() });
    rec = null;
  }
  return {out, fl: window.__fl||[]};
})()`]);
fs.writeFileSync(out, JSON.stringify(res));
const FL = res.fl; res = res.out; fs.writeFileSync(out+'.fl', JSON.stringify(FL));
const by = {};
for (const r of res) { const b = by[r.sc] ||= { n: 0, heroes: 0, fled: 0, fought: 0, stood: 0, fears: 0, deaths: 0, killed: 0, raiders: 0, cleared: 0, bldLost: 0, anyStood: 0 }; b.n++; for (const k of ['heroes', 'fled', 'fought', 'stood', 'fears', 'deaths', 'killed', 'raiders', 'bldLost']) b[k] += r[k]; if (r.killed === r.raiders) b.cleared++; }
for (const [k, b] of Object.entries(by)) console.log(`${k.padEnd(8)} runs ${b.n}  heroes-in-town ${b.heroes}  fled ${(100 * b.fled / b.heroes).toFixed(0)}%  stood&fought ${(100 * b.stood / b.heroes).toFixed(0)}%  hero deaths/run ${(b.deaths / b.n).toFixed(2)}  raid wiped ${(100 * b.cleared / b.n).toFixed(0)}%  bld hp lost/run ${(b.bldLost / b.n).toFixed(0)}`);
if (errs.length) console.log('PAGE ERRORS', errs.slice(0, 5));
await browser.close();
// per level band
const lv = {};
for (const r of res) for (const [c, L, f, fo] of r.hs) { const k = r.sc + ' L' + (L <= 2 ? '1-2' : '3-4+'); const b = lv[k] ||= [0, 0]; b[0]++; b[1] += f; }
console.log(Object.entries(lv).sort().map(([k, [n, f]]) => `${k}: ${(100 * f / n).toFixed(0)}% fled (n=${n})`).join('\n'));
