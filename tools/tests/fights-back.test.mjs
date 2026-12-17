// Monsters fight back. Before 0.90.5 a monster walking back after giving up a chase ignored every enemy that wasn't
// right on top of it for up to 6 s, a shaken monster (its nerve broke once) never went back in while its health was
// low, and a Broodmother with brood nearby stood beside a hero without striking. In all three cases heroes could hit
// the monster while it stood or walked about doing nothing.
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, ROOT } from './harness.mjs';

const FILE = prep(process.env.GAME_FILE || `${ROOT}/index.html`, 'fights-back');
after(closeAll);

/* Clears the map of monsters, sets up one of a kind OFF px from the edge of its lair and a level 1 hero standing still (stunned) DIST px from it, then runs
   SETUP on them (m, h). Each 0.05 s step for up to 6 s the hero is put back on its spot and kept alive. Returns how
   long the monster took to strike the hero (null if it never did), whether it fell back within 1.5 s of taking the hero
   as its target, and the hero it had as its target right after SETUP. */
async function strikeBack(kind, lv, cls, dist, setup, off = 60) {
  const page = await open(FILE);
  const r = await page.game(`
   window.FORCE_LV=ARG.lv;newGame();S.paused=true;const k=keep();
   const hall=mkBld('hall',k.x+170,k.y,true);
   const L=S.lairs.find(l=>S.mon.some(o=>o.home===l&&o.T===MT[ARG.kind]))||S.lairs[0];
   for(const o of S.mon)o.dead=true;S.mon=[];
   const m=spawnMon(L);m.T=MT[ARG.kind];m.P=null;monStats(m);m.hp=m.maxhp;m.calm=0;m.role='guard';
   const a=Math.atan2(k.y-L.y,k.x-L.x);m.x=L.x+Math.cos(a)*((L.r||30)+ARG.off);m.y=L.y+Math.sin(a)*((L.r||30)+ARG.off);
   const h=mkHero(ARG.cls,hall);const hx=m.x+Math.cos(a)*(ARG.dist+m.r+h.r),hy=m.y+Math.sin(a)*(ARG.dist+m.r+h.r);h.x=hx;h.y=hy;
   ${setup}
   const took=m.foe===h,t0=S.t;let first=null,fledAt=null,tookAt=took?S.t:null;
   for(let i=0;i<120;i++){h.stun=1;h.x=hx;h.y=hy;if(h.hp<h.maxhp*.5)h.hp=h.maxhp;
    update(.05);if(m.foe===h&&tookAt==null)tookAt=S.t;if(m.flee>0&&fledAt==null)fledAt=S.t;if(m.atkAt>t0){first=S.t-t0;break}}
   return {first,took,quickFlee:fledAt!=null&&tookAt!=null&&fledAt-tookAt<1.5}`, { kind, lv, cls, dist, off });
  assert.deepEqual(page.errors, []);
  await page.close();
  return r;
}

/* Walking back: the monster gave up a chase 2 s ago (giveUp, as the leash does) and is heading home. */
const WALKING_BACK = `m.giveT=S.t-2;m.backT=S.t+4;m.goal={x:L.x,y:L.y};hit(m,1,h);`;
for (const [name, kind, lv, cls, dist] of [
  ['A Broodling', 'brood', 'gloom', 'path', 90],
  ['A Frost Troll', 'troll', 'frost', 'hex', 110],
  ['A Gnarling Cutter', 'cutter', 'vale', 'path', 90],
]) {
  test(`${name} walking back after giving up a chase fights back against a hero who hits it`, async () => {
    const r = await strikeBack(kind, lv, cls, dist, WALKING_BACK);
    assert.ok(r.took, 'it took the hero who hit it as its target');
    assert.ok(r.first != null && r.first < 5, `it struck the hero (after ${r.first == null ? 'never' : r.first.toFixed(1) + ' s'})`);
  });
}

test('A monster that has just given up a chase does not turn on the next hero at once (no target flip)', async () => {
  const r = await strikeBack('brood', 'gloom', 'path', 90, `m.giveT=S.t;m.backT=S.t+4;m.goal={x:L.x,y:L.y};hit(m,1,h);`);
  assert.equal(r.took, false, 'within 1.5 s of giving up it keeps walking back');
});

test('A monster still ignores the hero it gave up on, even when that hero hits it', async () => {
  const r = await strikeBack('brood', 'gloom', 'path', 90, `m.giveT=S.t-2;m.backT=S.t+4;m.ignore=h;m.ignT=4;m.goal={x:L.x,y:L.y};hit(m,1,h);`);
  assert.equal(r.took, false);
});

/* Shaken: its nerve broke a while ago, it is back from falling back, and it is down to 30% health. */
const SHAKEN = `m.shaken=1;m.hp=m.maxhp*.3;m.morT=S.t;hit(m,1,h);`;
for (const [name, kind, lv, cls, dist] of [
  ['A hurt, shaken Broodling', 'brood', 'gloom', 'path', 90],
  ['A hurt, shaken Gnarling Cutter', 'cutter', 'vale', 'sword', 60],
  ['A hurt, shaken Bog Hulk', 'hulk', 'gloom', 'hex', 110],
]) {
  test(`${name} fights back against a hero who hits it, and doesn't break again at once`, async () => {
    const r = await strikeBack(kind, lv, cls, dist, SHAKEN);
    assert.ok(r.took, 'it took the hero who hit it as its target');
    assert.ok(r.first != null && r.first < 5, `it struck the hero (after ${r.first == null ? 'never' : r.first.toFixed(1) + ' s'})`);
    assert.equal(r.quickFlee, false, 'it fell back within 1.5 s of turning on the hero');
  });
}

test('A shaken monster nobody hits still keeps out of a fight it would lose', async () => {
  const r = await strikeBack('brood', 'gloom', 'path', 90, `m.shaken=1;m.hp=m.maxhp*.3;m.morT=S.t;`);
  assert.equal(r.took, false);
  assert.equal(r.first, null);
});

test('A Broodmother with brood nearby strikes a hero already within her reach', async () => {
  /* 400 px out from the nest, with two Broodlings 150 px behind her, held still, so they are near her but not on her target */
  const r = await strikeBack('mother', 'gloom', 'sword', 2, `
    for(let i=0;i<2;i++){const b=spawnMon(L);b.T=MT.brood;b.P=null;monStats(b);b.hp=b.maxhp;b.x=m.x-Math.cos(a)*150;b.y=m.y-Math.sin(a)*150+i*20;b.stun=99}
    m.foe=h;`, 400);
  assert.ok(r.first != null && r.first < 3, `she struck (after ${r.first == null ? 'never' : r.first.toFixed(1) + ' s'})`);
});
