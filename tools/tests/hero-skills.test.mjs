// Hero skill pools (0.93.2). Every skill in the hero pools can be learned by some hero, and every hero still learns five.
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, ROOT } from './harness.mjs';

const FILE = prep(ROOT + '/index.html', 'hero-skills');
after(closeAll);

/* Levels n heroes of every class from 1 to 20 and records which skills they learned, by pool and tier. */
async function levelUp(n) {
  const page = await open(FILE);
  const r = await page.game(`newGame();S.paused=true;const k=keep(),learned={},counts=new Set(),pools={};
   for(const c in HC){
    SK[c].forEach((row,t)=>pools[c+'|'+t]=row.map(x=>x[0]).sort());
    for(const u of HC[c].sub)SUBSK[u.n].forEach((row,t)=>pools[u.n+'|'+(t+2)]=row.map(x=>x[0]).sort());
    for(let i=0;i<ARG;i++){const h=mkHero(c,k);while(h.lvl<20){h.xp=0;gainXp(h,xpNeed(h),true)}
     const own=h.sk.filter(s=>!s.mut&&!s.ring);counts.add(own.length);
     for(const s of own){const key=(s.tier<2?c:h.sub.n)+'|'+s.tier;(learned[key]||(learned[key]=new Set())).add(s.n)}
     S.her.length=0;S.roll=[];S.fx.length=0}}
   for(const key in learned)learned[key]=[...learned[key]].sort();
   return {learned,pools,counts:[...counts],subs:Object.keys(SUBSK).sort(),want:Object.values(HC).flatMap(C=>C.sub.map(u=>u.n)).sort()}`, n);
  assert.deepEqual(page.errors, []);
  await page.close();
  return r;
}

test('heroes can learn every skill in the class and subclass pools, and nothing else is listed', async () => {
  const r = await levelUp(400);
  assert.deepEqual(r.learned, r.pools);
  assert.equal(Object.keys(r.pools).length, 13 * 2 + 26 * 3);
  assert.deepEqual(r.subs, r.want);
});

test('a level 20 hero has five skills: two from its class and three from its subclass', async () => {
  const r = await levelUp(5);
  assert.deepEqual(r.counts, [5]);
});
