// Kill gold (0.93.1). A monster's gold is shared with heroes within 200 px: half is split evenly between killer and helpers, the killer keeps the rest.
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, ROOT } from './harness.mjs';

const FILE = prep(ROOT + '/index.html', 'kill-gold');
after(closeAll);

/* Runs CODE in a paused game with no heroes or monsters. put(n) makes n Sellswords at one spot, the first being the killer. */
async function play(code) {
  const page = await open(FILE);
  const r = await page.game(`
   window.FORCE_LV='vale';newGame();S.paused=true;S.mon.length=0;S.her.length=0;
   const keep=S.bld.find(b=>b.type==='keep'),lair=S.lairs.find(l=>!l.T.town),at={x:1500,y:1500};
   const put=n=>{S.her.length=0;const hs=[];for(let i=0;i<n;i++){const h=mkHero('sword',keep);h.x=1500;h.y=1500;h.gold=0;h.earned=0;hs.push(h)}return hs};
   ${code}`);
  assert.deepEqual(page.errors, []);
  await page.close();
  return r;
}

test('the killer gets half plus an even share of the rest', async () => {
  const r = await play(`return [1,2,3,5].map(n=>{const hs=put(n);shareKillGold(hs[0],at,120);return hs.map(h=>h.earned)})`);
  assert.deepEqual(r, [[120], [90, 30], [80, 20, 20], [72, 12, 12, 12, 12]]);
});

test('every coin is paid and the killer always gets the most, however small the pot', async () => {
  const r = await play(`const out=[];for(let n=1;n<=8;n++)for(let gd=1;gd<=60;gd++){const hs=put(n);shareKillGold(hs[0],at,gd);out.push([gd,...hs.map(h=>h.earned)])}return out`);
  for (const [gd, killer, ...rest] of r) {
    assert.equal(killer + rest.reduce((a, b) => a + b, 0), gd);
    assert.ok(killer >= gd / 2 && rest.every(x => x < killer), `${gd}: ${killer} / ${rest}`);
  }
});

test('a real kill pays helpers nearby, but not heroes far away, indoors or dead, and leaves the bounty with the killer', async () => {
  const r = await play(`const hs=put(5);hs[2].x=1750;hs[3].inside=keep;hs[4].dead=true;
   const m=spawnMon(lair);m.T=Object.assign({},m.T,{loot:100,spoils:0,rise:0});m.x=1500;m.y=1500;m.lvl=1;
   S.bty.push({target:m,reward:1000});die(m,hs[0]);return hs.map(h=>h.earned)`);
  assert.ok(r[0] > 1000 && r[1] > 0 && r[1] < r[0] - 1000, r.join()); assert.deepEqual(r.slice(2), [0, 0, 0]);
});
