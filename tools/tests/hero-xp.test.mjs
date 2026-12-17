// Hero experience gain (0.90.8). Every hero XP source goes through gainXp, which multiplies it by HERO_XP_MULT (1.15).
// King's Bargain still grants exactly one level, and the Sunken Library's floating "+N xp" shows what the hero really got.
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, ROOT } from './harness.mjs';

const FILE = prep(ROOT + '/index.html', 'hero-xp');
after(closeAll);

/* Runs CODE with a fresh level 1 hero `h` (and a second hero `h2` beside it) in a paused game, and returns its value. */
async function withHero(code) {
  const page = await open(FILE);
  const r = await page.game(`
   window.FORCE_LV='vale';newGame();S.paused=true;S.mon.length=0;
   const keep=S.bld.find(b=>b.type==='keep'),cls=Object.keys(HC)[0];
   const h=mkHero(cls,keep),h2=mkHero(cls,keep);h2.x=h.x+10;h2.y=h.y;
   ${code}`);
  assert.deepEqual(page.errors, []);
  await page.close();
  return r;
}

test('the multiplier is 1.15', async () => {
  assert.equal(await withHero('return HERO_XP_MULT'), 1.15);
});

test('a direct gain is 15% bigger', async () => {
  const xp = await withHero('gainXp(h,10);return h.xp');
  assert.ok(Math.abs(xp - 11.5) < 1e-9, `got ${xp}`);
});

test('attack XP is 15% bigger', async () => {
  const xp = await withHero('gainXp(h,ATK_XP);return h.xp');
  assert.ok(Math.abs(xp - 0.575) < 1e-9, `got ${xp}`);
});

test('shared kill XP is 15% bigger for killer and helper', async () => {
  const r = await withHero(`const f={x:h.x,y:h.y};shareKillXp(h,f,25);return [h.xp,h2.xp]`);
  // 25 split as 1.5 : 1 is 15 and 10, then ×1.15
  assert.ok(Math.abs(r[0] - 17.25) < 1e-9, `killer got ${r[0]}`);
  assert.ok(Math.abs(r[1] - 11.5) < 1e-9, `helper got ${r[1]}`);
});

test('levels come 15% sooner', async () => {
  // xpNeed at level 1 is 44: 39 raw XP (44.85 after the bonus) levels up, 38 (43.7) does not
  assert.equal(await withHero('gainXp(h,39);return h.lvl'), 2);
  assert.equal(await withHero('gainXp(h,38);return h.lvl'), 1);
});

test('raw gains (King\'s Bargain) are not multiplied and grant exactly one level', async () => {
  const r = await withHero('gainXp(h,xpNeed(h)-h.xp+1,true);return [h.lvl,h.xp]');
  assert.deepEqual(r, [2, 1]);
});
