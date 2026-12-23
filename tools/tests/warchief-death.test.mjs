// Leaderless warbands (0.92.2). When the Warchief dies his band deals GN_SHOCK less damage for GN_SHOCK_T s and fights on,
// and its goblins leave one by one over GN_LEAVE_T s instead of all turning to run at once.
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, ROOT } from './harness.mjs';

const FILE = prep(ROOT + '/index.html', 'warchief-death');
after(closeAll);

/* A warband of 10 cutters and a leader far from its village, with a sturdy guard to fight. */
const SETUP = `
  window.FORCE_LV='vale';newGame();S.paused=true;S.her.length=0;S.mon.length=0;S.t=400;
  const L=S.lairs.find(l=>l.type==='warren'),K=keep();L.calmTill=0;L.cap=0;L.spawnT=1e9;L.macroT=1e9;
  const mk=(T,dx)=>{const m=spawnMon(L);m.T=T;monStats(m);m.hp=m.maxhp=1e6;m.x=K.x+dx;m.y=K.y+140;m.sk=[];m.scout=false;m.raid=true;return m};
  const chief=mk(ARG&&ARG.warlord?MT.warlord:MT.chief,0),mem=[];for(let i=0;i<10;i++)mem.push(mk(MT.cutter,-90+i*20));
  S.mon=[chief,...mem];for(const m of S.mon)m.band=chief;
  L.band={chief,mem:[chief,...mem],n:11,chk:1e9};
  const stay=()=>mem.filter(m=>m.raid&&!(m.flee>0)).length;`;

async function game(code, arg) {
  const page = await open(FILE);
  const r = await page.game(SETUP + code, arg);
  assert.deepEqual(page.errors, []);
  await page.close();
  return r;
}

for (const warlord of [false, true]) test(`the band leaves one by one over 20 s when its ${warlord ? 'War Leader' : 'Warchief'} dies`, async () => {
  const r = await game(`
    die(chief,null);S.mon=S.mon.filter(m=>!m.dead);upLair(L,.05);const at=[stay()];let maxStep=0,prev=stay(),fought=0;
    for(let i=1;i<=420;i++){S.t+=.05;for(const m of mem)upMon(m,.05);const n=stay();maxStep=Math.max(maxStep,prev-n);prev=n;if(i===100)fought=mem.filter(m=>m.foe).length;if(i%100===0)at.push(n)}
    return {at,maxStep,fought,band:L.band,lull:gnLullOn(L)}`, { warlord });
  assert.equal(r.at[0], 10, 'nobody runs at once');
  assert.ok(r.at[1] >= 7 && r.at[1] <= 8, `after 5 s ${r.at}`);
  assert.ok(r.at[2] >= 4 && r.at[2] <= 6, `after 10 s ${r.at}`);
  assert.ok(prev20(r.at) <= 1, `after 20 s ${r.at}`);
  assert.equal(r.maxStep, 1, 'never two in the same moment');
  assert.ok(r.fought >= 5, `${r.fought} still fighting after 5 s`);
  assert.equal(r.band, null);
  assert.equal(r.lull, true);
});
const prev20 = at => at[4];

test('goblins deal 30% less damage for 15 s after the Warchief dies', async () => {
  const r = await game(`
    const m=mem[0];chief.x+=5000;const full=atkOf(m);die(chief,null);S.mon=S.mon.filter(m=>!m.dead);upLair(L,.05);
    const now=atkOf(m);S.t+=14.9;const late=atkOf(m);S.t+=.2;return {full,now,late,end:atkOf(m)}`);
  assert.ok(Math.abs(r.now / r.full - 0.7) < 1e-9);
  assert.ok(Math.abs(r.late / r.full - 0.7) < 1e-9);
  assert.equal(r.end, r.full);
});

test('goblins near a Warchief who dies at home are weakened but do not lose morale', async () => {
  const r = await game(`
    L.band=null;for(const m of S.mon){m.band=null;m.raid=false}const m=mem[0],far=mem[9];far.x+=2000;chief.y+=170;
    const a=morale(m);die(chief,null);return {a,b:morale(m),near:m.shockT>S.t,far:far.shockT>S.t,routed:mem.some(o=>o.routT)}`);
  assert.equal(r.b, r.a);
  assert.equal(r.near, true);
  assert.equal(r.far, false);
  assert.equal(r.routed, false);
});

test('a band routed for another reason still runs, and is not weakened', async () => {
  const r = await game(`gnRout(L,'test');const m=mem[0];return {flee:mem.filter(m=>m.flee>0).length,shock:mem.some(m=>m.shockT>S.t)}`);
  assert.equal(r.flee, 10);
  assert.equal(r.shock, false);
});
