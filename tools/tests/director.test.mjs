// The monster director (0.91.0): it measures monster strength, decides when attacks start and sets spawn rates.
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, ROOT } from './harness.mjs';

const FILE = prep(process.env.GAME_FILE || `${ROOT}/index.html`, 'director');
after(closeAll);

/* a fresh game on region LV with no monsters and every far lair awake */
const SETUP = lv => `window.FORCE_LV='${lv}';newGame();S.paused=true;S.t=700;S.mon.length=0;const D=S.dir,k=keep();
 for(const l of S.lairs){l.calmTill=0;upLair(l,0);l.macroT=1e9;l.spawnT=1e9}S.mon.length=0;
 const put=(l,n,x,y)=>{const o=[];for(let i=0;i<n;i++){const m=spawnMon(l);if(x!=null){m.x=x;m.y=y}o.push(m)}return o};
 const lair=t=>S.lairs.find(l=>l.type===t);`;
async function play(lv, code) {
  const page = await open(FILE);
  try { const r = await page.game(SETUP(lv) + code); assert.deepEqual(page.errors, []); return r; } finally { await page.close(); }
}
const near = (a, b) => assert.ok(Math.abs(a - b) < 1e-6, `${a} is not ${b}`);

test('total strength adds up every monster\'s threat, scaled by its health', async () => {
  const r = await play('vale', `const [a,b]=put(lair('mire'),2);b.hp=b.maxhp/2;const s=dirMeasure();return {s,want:a.thr+b.thr/2}`);
  near(r.s.total, r.want); near(r.s.fam.hulk, r.want); near(r.s.attack, 0);
});

test('attacking strength counts raiders on the way and monsters at the buildings, not idle or hunting ones', async () => {
  const r = await play('vale', `const L=lair('mire'),far=[k.x+1500,k.y];
   const [idle]=put(L,1,...far),[coming]=put(L,1,...far),[base]=put(L,1,k.x+120,k.y),[hunt]=put(L,1,...far),[hungry]=put(L,1,...far);
   coming.raid=true;base.foe=k;hunt.haunt=30;hungry.hunt=k;const s=dirMeasure();
   return {s,base:base.thr,coming:coming.thr+hungry.thr,hunt:hunt.thr,all:[idle,coming,base,hunt,hungry].reduce((q,m)=>q+m.thr,0)}`);
  near(r.s.base, r.base); near(r.s.coming, r.coming); near(r.s.attack, r.base + r.coming); near(r.s.hunt, r.hunt); near(r.s.total, r.all);
});

test('every lair event starts through the director', async () => {
  const kinds = { vale: { mire: 'hulkraid', cairn: 'ashstorm', warren: 'warband' }, frost: { den: 'trollraid', spire: 'blizzard' }, ember: { rift: 'eruption' }, gloom: { nest: 'spiderhunt' } };
  for (const [lv, map] of Object.entries(kinds)) {
    const r = await play(lv, `const out={};for(const t of ${JSON.stringify(Object.keys(map))}){const L=lair(t),ms=put(L,12);if(t==='warren'){ms[0].T=MT.chief;monStats(ms[0])}
      L.macroT=0;L.regroupT=0;const was=JSON.stringify(D.n);upLair(L,.05);out[t]={was,n:{...D.n},log:D.log[D.log.length-1]}}return out`);
    for (const [t, k] of Object.entries(map)) { assert.equal(r[t].n[k], 1, `${t} sent ${JSON.stringify(r[t].n)}`); assert.equal(r[t].log.k, k); assert.ok(r[t].log.str > 0); }
  }
  const r = await play('vale', `for(const t of ['grate','hgrave']){const L=mkLair(t,k.x+200,k.y+90);if(t==='hgrave')L.buried=[];S.mon.length=0;put(L,3);L.spawnT=1e9;L.macroT=0;upLair(L,.05)}return D.n`);
  assert.deepEqual(r, { vermin: 1, undead: 1 });
});

test('the War Leader marches only when the director allows it', async () => {
  const r = await play('vale', `const L=lair('warren'),ms=put(L,14),w=ms[0];w.T=MT.warlord;monStats(w);for(const m of ms.slice(1)){m.army=w;m.band=w}
   const tour=()=>{w.wl={phase:'tour',q:[],to:null,tours:3};wlTick(.05)};D.holdTill=1e9;tour();const held=w.raid;D.holdTill=0;tour();return {held,go:w.raid,n:D.n}`);
  assert.deepEqual(r, { held: false, go: true, n: { warlord: 1 } });
});

/* wave: a mire with hulks at home whose raid is due */
const WAVE = `const L=lair('mire'),due=()=>{for(const m of S.mon)m.hunt=null;L.macroT=0;upLair(L,.05);return D.n.hulkraid||0};put(L,3);`;

test('attack limits hold a due attack back and let it go when they lift', async () => {
  const r = await play('vale', `${WAVE}const o={};D.holdTill=S.t+10;o.hold=due();o.stillDue=L.macroT<=0;D.holdTill=0;D.attack=0;o.zero=due();D.attack=1;
   const [r1]=put(lair('cairn'),1);r1.raid=true;D.maxAtk=r1.thr;D.at=-1;o.max=due();r1.dead=true;D.at=-1;o.free=due();
   D.maxAtk=Infinity;D.gap=60;o.gap=due();S.t+=61;o.after=due();return o`);
  assert.deepEqual(r, { hold: 0, stillDue: true, zero: 0, max: 0, free: 1, gap: 1, after: 2 });
});

test('attack speed winds the timers, for all events or for one', async () => {
  const r = await play('vale', `const M=lair('mire'),C=lair('cairn');M.macroT=C.macroT=100;D.attack=2;D.ev.ashstorm=.5;dirClock(M,10);dirClock(C,10);return [M.macroT,C.macroT]`);
  near(r[0], 80); near(r[1], 90);
});

test('spawn speed sets how fast lairs hatch, for all families or for one', async () => {
  const run = set => play('vale', `${set};const L=lair('mire'),n0=S.mon.length;L.cap=1e9;L.spawnT=0;let n=0;for(let i=0;i<6000;i++){upLair(L,.1);n=Math.max(n,S.mon.length)}return n-n0`);
  const [one, two, none, fam] = [await run(''), await run('D.spawn=2'), await run('D.spawn=0;lair("mire").spawnT=5'), await run('D.fam.hulk=2')];
  assert.ok(two > one * 1.6 && two < one * 2.4, `x2 hatched ${two}, x1 hatched ${one}`);
  assert.ok(fam > one * 1.6 && fam < one * 2.4, `hulk x2 hatched ${fam}, x1 hatched ${one}`);
  assert.ok(none <= 1, `x0 hatched ${none}`);
});

test('spawn speed also covers wandering monsters', async () => {
  const run = v => play('vale', `S.wildT=S.ownT=S.cbT=1e6;D.fam.wild=${v};wildTick(10);return [S.wildT,S.ownT,S.cbT].map(t=>1e6-t)`);
  assert.deepEqual((await run(0)), [0, 0, 0]);
  for (const v of await run(2)) near(v, 20);
});

test('dirPressure turns attacks and spawning together, dirSend starts an attack at once', async () => {
  const r = await play('vale', `dirPressure(9);const hi=[D.attack,D.spawn];dirPressure(.5);const lo=[D.attack,D.spawn];const L=lair('mire');const empty=dirSend('hulkraid');put(L,2);D.holdTill=1e9;return {hi,lo,empty,sent:dirSend('hulkraid'),n:D.n.hulkraid,h:S.mon.filter(m=>m.hunt).length}`);
  assert.deepEqual(r, { hi: [4, 4], lo: [0.5, 0.5], empty: false, sent: true, n: 1, h: 1 });
});

test('a new game starts with a fresh director, and M shows its read-out', async () => {
  const page = await open(FILE);
  const r = await page.game(`newGame();dirPressure(3);S.dir.n.x=1;newGame();for(let i=0;i<200;i++)update(.05);return {a:S.dir.attack,n:S.dir.n,total:S.dir.str.total}`);
  assert.equal(r.a, 1); assert.deepEqual(r.n, {}); assert.ok(r.total > 0);
  await page.keyboard.press('m');
  assert.match(await page.locator('#dirP').innerText(), /Total strength\s+[\d.]+/);
  await page.keyboard.press('m');
  assert.equal(await page.locator('#dirP').isVisible(), false);
  await page.close();
});
