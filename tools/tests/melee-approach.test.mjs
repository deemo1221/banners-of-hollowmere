// Melee monsters walk straight at their target. Before 0.90.3 a melee monster within 140 px of its target
// (a Dirgehound within 320 px) peeled off to a spot on a ring around it, so a pack spread out to surround a hero
// instead of going straight in.
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, ROOT } from './harness.mjs';

const FILE = prep(process.env.GAME_FILE || `${ROOT}/index.html`, 'melee-approach');
after(closeAll);

/* Puts a hero in open ground and five monsters of one kind on the same side of it, 40 to 120 px away (wider for
   hounds). Each takes one fight() step towards the hero; returns the angle in degrees between the way it moved
   and the straight line to the hero, and how much closer it got. */
async function approach(kind) {
  const page = await open(FILE);
  const r = await page.game(`
   window.FORCE_LV='vale';newGame();S.paused=true;const k=keep();
   const hall=mkBld('hall',k.x+170,k.y,true);const h=mkHero('sword',hall);h.x=WW/2;h.y=WH/2;
   const L=S.lairs[0],out=[];const far=ARG.kind==='hound'?280:120;
   for(let i=0;i<5;i++){const m=spawnMon(L);m.T=MT[ARG.kind];m.P=null;monStats(m);m.hp=m.maxhp;
    const d=40+i*(far-40)/4,a=.15*(i-2);m.x=h.x+Math.cos(a)*d;m.y=h.y+Math.sin(a)*d;m.foe=h;
    const x0=m.x,y0=m.y,d0=dist(m,h);fight(m,h,.1,m.spd);
    const mv=Math.atan2(m.y-y0,m.x-x0),to=Math.atan2(h.y-y0,h.x-x0);
    let da=Math.abs(mv-to);if(da>Math.PI)da=2*Math.PI-da;
    out.push({ang:da*180/Math.PI,closer:d0-dist(m,h),rng:m.rng})}
   return out`, { kind });
  assert.deepEqual(page.errors, []);
  await page.close();
  return r;
}

for (const [name, kind] of [['Gnarling Cutters', 'cutter'], ['Gnarling Brutes', 'brute'], ['Dirgehounds', 'hound']]) {
  test(`${name} walk straight at their target instead of spreading around it`, async () => {
    const r = await approach(kind);
    assert.ok(r.every(o => o.rng <= 40), 'these are melee monsters');
    for (const [i, o] of r.entries()) {
      assert.ok(o.ang < 1, `monster ${i + 1} moved ${o.ang.toFixed(1)} degrees off the line to its target`);
      assert.ok(o.closer > 0, `monster ${i + 1} got ${o.closer.toFixed(2)} px closer`);
    }
  });
}

test('Gnarling Slingers (ranged) still stand and shoot when in range', async () => {
  const page = await open(FILE);
  const moved = await page.game(`
   window.FORCE_LV='vale';newGame();S.paused=true;const k=keep();
   const hall=mkBld('hall',k.x+170,k.y,true);const h=mkHero('sword',hall);h.x=WW/2;h.y=WH/2;
   const m=spawnMon(S.lairs[0]);m.T=MT.slinger;m.P=null;monStats(m);m.hp=m.maxhp;m.x=h.x+80;m.y=h.y;m.foe=h;
   const x0=m.x,y0=m.y;fight(m,h,.1,m.spd);return Math.hypot(m.x-x0,m.y-y0)`);
  assert.deepEqual(page.errors, []);
  await page.close();
  assert.equal(moved, 0);
});
