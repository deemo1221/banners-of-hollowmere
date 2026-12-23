// What peasants (builders) work on first (0.92.1): repairs and upgrades on standing main buildings, then main buildings
// still to be built, then houses, Taverns and decorations.
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, ROOT } from './harness.mjs';

const FILE = prep(ROOT + '/index.html', 'builder-priority');
after(closeAll);

/* Sets up ARG.blds, each {t: type, x: px from the Keep, s: 'new' | 'hurt' | 'upg' | 'ruin' | 'ok'}, with ARG.n peasants at
   the Keep. ARG.late buildings are added after 5 s. Ticks peasants and buildings for ARG.sec seconds. Returns the order in
   which work finished, each peasant's job at 5 s (before) and 7 s (switched), and whether everything ended up done. */
async function run(arg) {
  const page = await open(FILE);
  const r = await page.game(`
   window.FORCE_LV='vale';newGame();S.paused=true;S.mon.length=0;S.town.length=0;S.townWait.length=0;S.bld=S.bld.filter(b=>b.type==='keep');
   const k=keep(),all=[],order=[];
   const add=o=>{const b=mkBld(o.t,k.x+o.x,k.y,o.s!=='new');b.tag=o.t+':'+o.s;
    if(o.s==='hurt')b.hp=b.maxhp*.5;if(o.s==='upg')b.upg={k:'none',n:'test',work:20,prog:0};
    if(o.s==='ruin'){b.ruin=true;b.done=false;b.prog=0;b.hp=1}if(o.s!=='ok')all.push(b)};
   if(ARG.keepHurt){k.hp=k.maxhp*.9;k.tag='keep:hurt';all.push(k)}
   ARG.blds.forEach(add);for(let i=0;i<ARG.n;i++)mkTown('peas');
   const jobs=()=>S.town.map(u=>u.job?u.job.tag:null);let before,switched;
   for(let i=0;i<ARG.sec*20;i++){S.t+=.05;
    if(i===100){before=jobs();(ARG.late||[]).forEach(add)}if(i===140)switched=jobs();
    for(const u of S.town)upPeas(u,.05);for(const b of S.bld)upBld(b,.05);
    for(const b of all)if(!order.includes(b.tag)&&peasRank(b)<0)order.push(b.tag)}
   return {order,before,switched,left:all.length-order.length}`, arg);
  assert.deepEqual(page.errors, []);
  await page.close();
  return r;
}

test('standing main buildings first, then unbuilt ones, then houses and decorations', async () => {
  /* the least important work is the closest, so distance alone would give the opposite order */
  const r = await run({ n: 1, sec: 260, blds: [
    { t: 'house', x: 90, s: 'new' }, { t: 'board', x: -90, s: 'ruin' }, { t: 'hall', x: 260, s: 'new' }, { t: 'smithy', x: 420, s: 'hurt' }, { t: 'market', x: -420, s: 'upg' }] });
  assert.equal(r.left, 0, `unfinished work, done: ${r.order}`);
  assert.deepEqual(r.order.slice(0, 2).sort(), ['market:upg', 'smithy:hurt']);
  assert.equal(r.order[2], 'hall:new');
  assert.deepEqual(r.order.slice(3).sort(), ['board:ruin', 'house:new']);
});

test('the Keep, temples and towers count as main buildings, the Tavern does not', async () => {
  const r = await run({ n: 1, sec: 260, keepHurt: true, blds: [
    { t: 'tavern', x: 90, s: 'hurt' }, { t: 'friary', x: 300, s: 'new' }, { t: 'tower', x: -300, s: 'hurt' }] });
  assert.deepEqual(r.order.slice(0, 2).sort(), ['keep:hurt', 'tower:hurt']);
  assert.deepEqual(r.order.slice(2), ['friary:new', 'tavern:hurt']);
});

test('peasants leave a house for more important work, then come back to it', async () => {
  const r = await run({ n: 2, sec: 90, blds: [{ t: 'house', x: 90, s: 'new' }], late: [{ t: 'hall', x: 200, s: 'new' }] });
  assert.deepEqual(r.before, ['house:new', 'house:new']);
  assert.deepEqual(r.switched, ['hall:new', 'hall:new']);
  assert.deepEqual(r.order, ['hall:new', 'house:new']);
});

test('peasants do not swap between jobs of the same rank', async () => {
  const r = await run({ n: 1, sec: 8, blds: [{ t: 'hall', x: 300, s: 'new' }], late: [{ t: 'smithy', x: 90, s: 'new' }] });
  assert.deepEqual(r.before, ['hall:new']);
  assert.deepEqual(r.switched, ['hall:new']);
});

test('at most 3 crowd one job while other work waits', async () => {
  const r = await run({ n: 4, sec: 8, blds: [{ t: 'hall', x: 200, s: 'new' }, { t: 'house', x: 90, s: 'new' }] });
  assert.equal(r.before.filter(j => j === 'hall:new').length, 3);
  assert.equal(r.before.filter(j => j === 'house:new').length, 1);
});
