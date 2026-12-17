// Post-raid lull (0.90.9). While a goblin village's warband is out, and for GN_LULL s after it is routed, the village
// breeds slowly: its spawn timer, Goblin Huts and scout bands run at min(GN_LULL_SP, GN_LULL_K / difficulty) speed.
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, ROOT } from './harness.mjs';

const FILE = prep(ROOT + '/index.html', 'raid-lull');
after(closeAll);

/* A goblin village at game time ARG.t with room for any number of goblins. ARG.mode: 'none' (no raid), 'band' (a warband
   is out), 'routed' (a warband was routed ARG.ago s before). Ticks only that village (and its huts) for ARG.sec s in 0.1 s
   steps and counts the goblins it adds. */
async function run(arg) {
  const page = await open(FILE);
  const r = await page.game(`
   window.FORCE_LV='vale';newGame();S.paused=true;
   const L=S.lairs.find(l=>l.type==='warren');S.mon.length=0;S.t=ARG.t;L.calmTill=0;
   upLair(L,.01);L.growT=1e9;L.rbT=1e9;L.macroT=1e9;L.cap=999;
   for(const o of L.out||[])if(!o.dead&&o.type==='ghut')o.cap=999;
   if(ARG.hut){L.out.filter(o=>o.type==='ghut').forEach(o=>o.dead=true);if(LT.ghut)gtownOut(L,'ghut')}
   if(ARG.mode==='band'){const c=spawnMon(L);c.T=MT.chief;monStats(c);c.raid=true;c.x+=2000;L.band={chief:c,mem:[c],n:1,chk:1e9};gnLullStart(L,1)}
   if(ARG.mode==='routed'){L.band={chief:{T:MT.chief,dead:true},mem:[],n:1,chk:1};const t0=S.t;S.t-=ARG.ago;gnRout(L,'test');S.t=t0}
   const before=S.mon.length,k=gnLull(L);L.spawnT=0;
   const huts=S.lairs.filter(o=>o.par===L&&o.type==='ghut'&&!o.dead);
   for(let i=0;i<ARG.sec*10;i++){S.t+=.1;if(ARG.hut){for(const h of huts)upLair(h,.1)}else upLair(L,.1)}
   return {n:S.mon.length-before,k,on:gnLullOn(L),lull:GN_LULL,sp:GN_LULL_SP,K:GN_LULL_K}`, arg);
  assert.deepEqual(page.errors, []);
  await page.close();
  return r;
}

test('the lull is 35% speed early and slows further with difficulty', async () => {
  const early = await run({ t: 300, mode: 'band', sec: 0 });
  assert.equal(early.k, early.sp);
  const late = await run({ t: 1800, mode: 'band', sec: 0 });
  assert.ok(Math.abs(late.k - late.K / (1 + 1800 / 420)) < 1e-9, `got ${late.k}`);
  const none = await run({ t: 1800, mode: 'none', sec: 0 });
  assert.equal(none.k, 1);
  assert.equal(none.on, false);
});

test('a village with its warband out spawns far fewer goblins late in the game', async () => {
  const none = await run({ t: 1800, mode: 'none', sec: 150 });
  const band = await run({ t: 1800, mode: 'band', sec: 150 });
  assert.ok(none.n >= 20, `normal village spawned ${none.n}`);
  assert.ok(band.n <= none.n * 0.3, `lull ${band.n} vs normal ${none.n}`);
});

test('the lull lasts GN_LULL s after the warband is routed, then ends', async () => {
  const fresh = await run({ t: 1800, mode: 'routed', ago: 10, sec: 0 });
  assert.equal(fresh.on, true);
  const old = await run({ t: 1800, mode: 'routed', ago: fresh.lull + 1, sec: 0 });
  assert.equal(old.on, false);
  assert.equal(old.k, 1);
});

test('Goblin Huts also slow down during the lull', async () => {
  const none = await run({ t: 1800, mode: 'none', sec: 300, hut: true });
  const band = await run({ t: 1800, mode: 'band', sec: 300, hut: true });
  assert.ok(none.n >= 15, `hut spawned ${none.n}`);
  assert.ok(band.n <= none.n * 0.35, `lull ${band.n} vs normal ${none.n}`);
});
