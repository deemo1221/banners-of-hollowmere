// Mire Titan level scaling (0.90.6). Past level 4 a Mire Titan's damage grows +2% a level instead of +12%, and its health
// regen (out of combat and from skills) falls by 15% of itself a level, so the health it heals a second stays near its
// level 4 rate. Up to level 4, and every other monster, scale as before.
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, ROOT } from './harness.mjs';

const FILE = prep(process.env.GAME_FILE || `${ROOT}/index.html`, 'titan-scaling');
after(closeAll);

/* A monster of KIND at each level 1-8 (strength x1, no skills): its damage multiplier from level and its regen multiplier. */
async function scaling(kind) {
  const page = await open(FILE);
  const r = await page.game(`
   window.FORCE_LV='vale';newGame();S.paused=true;const L=S.lairs[0];const out=[];
   for(let lv=1;lv<=8;lv++){const m=spawnMon(L);m.T=MT[ARG.kind];m.mult=1;m.P=null;m.sk=[];m.lvl=lv;monStats(m);
    out.push({lv,atk:+(baseAtk(m)/m.T.atk).toFixed(3),reg:+monRegK(m).toFixed(3),hp:Math.round(m.maxhp)})}
   return out`, { kind });
  assert.deepEqual(page.errors, []);
  await page.close();
  return r;
}

test('a Mire Titan scales as before up to level 4', async () => {
  for (const s of (await scaling('titan')).slice(0, 4)) {
    assert.equal(s.atk, +(1 + .12 * (s.lv - 1)).toFixed(3), `damage at level ${s.lv}`);
    assert.equal(s.reg, 1, `regen at level ${s.lv}`);
  }
});

test('a level 7-8 Mire Titan hits softer and regenerates less', async () => {
  const s = await scaling('titan');
  assert.equal(s[6].atk, 1.42); assert.equal(s[7].atk, 1.44);      // was 1.72 and 1.84
  assert.equal(s[6].reg, .55); assert.equal(s[7].reg, .4);
  /* health healed a second (maxhp x regen) at level 8 is below level 4's */
  assert.ok(s[7].hp * s[7].reg < s[3].hp * s[3].reg);
  assert.equal(s[7].hp, Math.round(480 * 2.05), 'health scaling is unchanged');
});

test('other monsters keep the old scaling', async () => {
  for (const kind of ['hulk', 'giant']) for (const s of await scaling(kind)) {
    assert.equal(s.atk, +(1 + .12 * (s.lv - 1)).toFixed(3), `${kind} damage at level ${s.lv}`);
    assert.equal(s.reg, 1);
  }
});
