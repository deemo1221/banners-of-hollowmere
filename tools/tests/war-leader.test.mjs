// The Goblin War Leader (0.90.4). A Warchief evolves into him only at level 8, and only levels it fought its way to count:
// the levels goblins hatch with from their village's buildings no longer bring it closer.
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, ROOT } from './harness.mjs';

const FILE = prep(ROOT + '/index.html', 'war-leader');
after(closeAll);

/* A calm Warchief at its village, set up by ARG: lvl (its level), xp (kill experience fed through monXp from level 1, or
   null to give it the level by hatching, like a big village does). Ticks it once and returns what it is afterwards. */
async function chief(arg) {
  const page = await open(FILE);
  const r = await page.game(`
   window.FORCE_LV='vale';newGame();S.paused=true;
   const L=S.lairs.find(l=>l.type==='warren');L.calmTill=0;S.mon.length=0;
   const m=spawnMon(L);m.T=MT.chief;monStats(m);m.lvl=1;m.xp=0;
   if(ARG.xp==null)setMonLvl(m,ARG.lvl);else monXp(m,ARG.xp);
   m.x=L.x+60;m.y=L.y;m.foe=null;m.raid=false;m.calm=99;upMon(m,.01);
   return {lvl:m.lvl,klv:klvOf(m),n:m.T.n,elv:MT.chief.elv}`, arg);
  assert.deepEqual(page.errors, []);
  await page.close();
  return r;
}

test('the Warchief evolves at level 8, not 7', async () => {
  assert.equal((await chief({ xp: 30 * (1 + 2 + 3 + 4 + 5 + 6) })).n, 'Gnarling Warchief', 'level 7 from kills stays a Warchief');
  const r = await chief({ xp: 30 * (1 + 2 + 3 + 4 + 5 + 6 + 7) });
  assert.equal(r.lvl, 8);
  assert.equal(r.n, 'Goblin War Leader');
});

test('levels from the village do not count toward the War Leader', async () => {
  const r = await chief({ lvl: 8, xp: null });
  assert.equal(r.lvl, 8);
  assert.equal(r.klv, 1);
  assert.equal(r.n, 'Gnarling Warchief');
});
