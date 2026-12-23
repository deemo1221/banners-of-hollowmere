// Hex bursts (0.93.1). The burst's damage has no source, but the Hexwright who set it off gets the kill: gold, bounty and the usual experience and gold split.
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, ROOT } from './harness.mjs';

const FILE = prep(ROOT + '/index.html', 'hex-burst');
after(closeAll);

/* Runs CODE in a paused game with a Hexwright `h`, a helper `h2` beside it, a hero `far` out of range, and put(dx,hp), which places a monster. */
async function play(code) {
  const page = await open(FILE);
  const r = await page.game(`
   window.FORCE_LV='vale';newGame();S.paused=true;S.mon.length=0;S.her.length=0;
   const keep=S.bld.find(b=>b.type==='keep'),lair=S.lairs.find(l=>!l.T.town);
   const h=mkHero('hex',keep),h2=mkHero('sword',keep),far=mkHero('sword',keep);
   h.x=h2.x=1500;h.y=1500;h2.y=1520;far.x=1500;far.y=1900;for(const o of [h,h2,far]){o.xp=0;o.gold=0;o.earned=0;o.kills=0}
   const put=(dx,hp)=>{const m=spawnMon(lair);m.T=Object.assign({},m.T,{ar:0,mr:.5,dodge:0,rise:0,xp:10,loot:20,spoils:0});m.x=1550+dx;m.y=1500;m.lvl=1;m.hp=hp;return m};
   ${code}`);
  assert.deepEqual(page.errors, []);
  await page.close();
  return r;
}

test('burst kills pay the Hexwright, and nearby heroes share the experience', async () => {
  const r = await play(`const a=put(0,1),b=put(20,1);hexBlast(h,a);
   return {dead:[a.dead,b.dead],kills:[h.kills,h2.kills,far.kills],earned:[h.earned,h2.earned,far.earned],xp:[h.xp,h2.xp,far.xp]}`);
  assert.deepEqual(r.dead, [true, true]);
  assert.deepEqual(r.kills, [2, 0, 0]);
  assert.ok(r.earned[0] > r.earned[1] && r.earned[1] > 0, `earned ${r.earned}`); assert.equal(r.earned[2], 0);
  // two kills worth 10 XP each, split 1.5 : 1, then ×1.15
  assert.ok(Math.abs(r.xp[0] - 13.8) < 1e-9, `Hexwright got ${r.xp[0]}`);
  assert.ok(Math.abs(r.xp[1] - 9.2) < 1e-9, `helper got ${r.xp[1]}`);
  assert.equal(r.xp[2], 0);
});

test('a third hex sets off a burst that claims the bounty for the Hexwright', async () => {
  const r = await play(`const a=put(0,1e6),b=put(20,1);S.bty.push({target:b,reward:50});const g=S.gold;
   for(let i=0;i<3;i++)hit(a,1,h);return {dead:b.dead,earned:h.earned,back:S.gold-g,left:S.bty.length}`);
  assert.equal(r.dead, true); assert.ok(r.earned > 50, `earned ${r.earned}`); assert.equal(r.back, 0); assert.equal(r.left, 0);
});

test('burst damage is unchanged: resisted by armor, and it adds no hexes', async () => {
  const r = await play(`const a=put(0,1e6),b=put(20,1e6);hexBlast(h,a);return {lost:1e6-b.hp,want:atkOf(h)*(1.2+sp(h,'hexd')),hex:[a.hexN||0,b.hexN||0]}`);
  assert.ok(Math.abs(r.lost - r.want) < 1e-6, `${r.lost} of ${r.want}`); assert.deepEqual(r.hex, [0, 0]);
});
