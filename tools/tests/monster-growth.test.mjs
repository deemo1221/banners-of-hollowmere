// Monster growth (0.95.0). Monsters gain health and damage per level at the hero rate (8% and 4% of base), every type alike, so an
// even-level fight is about as hard at any level. Threat follows their real strength, and evolving is still a jump.
// tools/sim/level-sim.mjs plays the full set of even-level duels.
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, ROOT } from './harness.mjs';

const FILE = prep(process.env.GAME_FILE || `${ROOT}/index.html`, 'monster-growth');
after(closeAll);
const near = (a, b, msg) => assert.ok(Math.abs(a - b) < .01, `${msg}: got ${a}, wanted ${b}`);

/* runs code with a new game, its first lair L and mk(kind, level): a monster with strength x1 and no skills */
async function game(code) {
  const page = await open(FILE);
  const r = await page.game(`window.FORCE_LV='vale';newGame();S.paused=true;const L=S.lairs[0];S.mon=[];
   const mk=(k,lv)=>{const m=spawnMon(L);m.T=MT[k];m.mult=1;m.sk=[];m.P=null;m.lvl=lv;monStats(m);m.hp=m.maxhp;S.mon=[];return m};${code}`);
  assert.deepEqual(page.errors, []);
  await page.close();
  return r;
}

test('every monster type grows at the rate heroes do', async () => {
  const r = await game(`const k=keep(),hall=mkBld('hall',k.x+170,k.y,true),h=mkHero('sword',hall),hero=[];
   for(const s of STATS)h.s[s]=10;h.sx=null;h.sk=[];h.P=null;h.sub=null;
   for(let lv=1;lv<=8;lv++){h.lvl=lv;refresh(h);hero.push([h.maxhp/h.C.hp,baseAtk(h)/h.C.atk])}
   const mon={};for(const t of Object.keys(MT))mon[t]=[1,2,3,4,5,6,7,8].map(lv=>{const m=mk(t,lv);return[m.maxhp/m.T.hp,baseAtk(m)/m.T.atk]});
   return{hero,mon}`);
  assert.ok(Object.keys(r.mon).length > 30);
  for (const [t, a] of Object.entries(r.mon)) a.forEach(([hp, atk], i) => { near(hp, r.hero[i][0], `${t} health at level ${i + 1}`); near(atk, r.hero[i][1], `${t} damage at level ${i + 1}`); });
});

test('threat grows with real strength, the square root of health x damage', async () => {
  for (const [lv, k] of await game(`return [1,5,8].map(lv=>{const m=mk('hulk',lv);return[lv,m.thr/m.T.thr]})`)) near(k, Math.sqrt((1 + .08 * (lv - 1)) * (1 + .04 * (lv - 1))), `threat at level ${lv}`);
});

test('evolving is still a real jump at the same level', async () => {
  const r = await game(`const o={};for(const t in MT){const T=MT[t];if(!T.evo)continue;const m=mk(t,T.elv),a=[m.maxhp,baseAtk(m)];monEvolve(m);o[t]=[m.maxhp*baseAtk(m)/(a[0]*a[1]),m.lvl===T.elv]}return o`);
  assert.ok(r.chief && r.hulk);
  for (const [t, [jump, same]] of Object.entries(r)) { assert.ok(jump > 1.3, `${t} evolves into something stronger (x${jump.toFixed(2)})`); assert.ok(same); }
});

test("a Fetchling grows at the same rate with the level of the hero it copies", async () => {
  const [hp, atk] = await game(`const k=keep(),hall=mkBld('hall',k.x+170,k.y,true),h=mkHero('sword',hall);const at=lv=>{const m=mk('fetch',1);h.lvl=lv;fetchCopy(m,h);return[m.T.hp,m.T.atk]};const a=at(1),b=at(11);return[b[0]/a[0],b[1]/a[1]]`);
  near(hp, 1.8, 'health'); near(atk, 1.4, 'damage');
});
