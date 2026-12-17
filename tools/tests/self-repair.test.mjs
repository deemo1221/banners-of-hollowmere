// Building self-repair (0.90.7). A standing building that hasn't been damaged for 20 s mends itself at 0.4% of its
// health a second, far slower than a peasant. Ruins, unfinished and burning buildings don't mend.
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, ROOT } from './harness.mjs';

const FILE = prep(ROOT + '/index.html', 'self-repair');
after(closeAll);

/* Runs ARG.steps of [seconds, action] on a lone Sellsword Hall with no peasants or monsters about, ticking upBld in
   0.1 s steps. Actions: 'hit' (60 damage from nothing), 'burn' (sets it on fire), 'ruin' (makes it a ruin),
   'unfinished' (a fresh construction site). Returns its health after each step. */
async function run(arg) {
  const page = await open(FILE);
  const r = await page.game(`
   window.FORCE_LV='vale';newGame();S.paused=true;S.mon.length=0;S.town.length=0;S.townWait.length=0;
   const k=keep();const b=mkBld('hall',k.x+400,k.y,!ARG.unfinished);
   if(!ARG.unfinished){upBld(b,.1);b.hp=b.maxhp*.5}  /* a tick at full health first, so the drop counts as damage */
   if(ARG.ruin){b.ruin=true;b.done=false;b.prog=0;b.hp=1}
   const out=[];
   for(const [sec,act] of ARG.steps){
    if(act==='hit')hit(b,60,null);if(act==='burn')b.burnT=6;
    for(let i=0;i<sec*10;i++){S.t+=.1;upBld(b,.1)}
    out.push(Math.round(b.hp*10)/10)}
   return {hp:out,max:b.maxhp,done:b.done,mendDelay:MEND_DELAY,mendRate:MEND_RATE}`, arg);
  assert.deepEqual(page.errors, []);
  await page.close();
  return r;
}

test('a damaged building waits 20 s, then mends 0.4% of its health a second', async () => {
  const r = await run({ steps: [[19, null], [10, null]] });
  const half = r.max / 2, rate = r.max * 0.004;
  assert.equal(r.hp[0], half, 'no mending in the first 20 s');
  /* mending starts about 20 s in, so 9 to 10 s of it by 29 s */
  assert.ok(r.hp[1] > half + rate * 8.5 && r.hp[1] < half + rate * 10.5, `got ${r.hp[1]}`);
});

test('mending stops at full health', async () => {
  const r = await run({ steps: [[300, null]] });
  assert.equal(r.hp[0], r.max);
});

test('being hit starts the wait again', async () => {
  const r = await run({ steps: [[25, null], [0.1, 'hit'], [15, null], [10, null]] });
  const afterHit = r.hp[1];
  assert.ok(afterHit < r.hp[0], 'the hit landed');
  assert.equal(r.hp[2], afterHit, 'no mending within 20 s of the hit');
  assert.ok(r.hp[3] > afterHit, 'mends again once 20 s have passed');
});

test('a burning building does not mend', async () => {
  const r = await run({ steps: [[25, null], [0.1, 'burn'], [5.5, null]] });
  assert.ok(r.hp[2] < r.hp[1], 'it keeps losing health while it burns');
});

test('ruins and unfinished buildings do not mend', async () => {
  const ruin = await run({ ruin: true, steps: [[60, null]] });
  assert.equal(ruin.hp[0], 1);
  assert.equal(ruin.done, false);
  const site = await run({ unfinished: true, steps: [[60, null]] });
  assert.equal(site.hp[0], site.max * 0.1);
  assert.equal(site.done, false);
});

test('mending is much slower than one peasant repairing', async () => {
  const r = await run({ steps: [[0.1, null]] });
  /* a peasant repairs 14 + 8 x Keep tier hp a second: at least 22 */
  assert.ok(r.max * r.mendRate * 5 < 22, `${r.max * r.mendRate} hp/s mending`);
});
