// Mire Titan regen (0.90.6; its softer damage growth went in 0.95.0, see monster-growth.test.mjs). Its regen has two
// rates that don't change with level: out of combat it regenerates in full, in combat (it has a foe, is falling back, or
// was hit in the last 5 s) at a quarter of that. Every other monster regenerates as before.
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, ROOT } from './harness.mjs';

const FILE = prep(process.env.GAME_FILE || `${ROOT}/index.html`, 'titan-scaling');
after(closeAll);

/* A monster of KIND at each level 1-8 (strength x1, no skills, at 40% health): the
   share of its health it heals in 1 s out of combat and in 1 s with a foe (the foe kept out of reach). */
async function scaling(kind) {
  const page = await open(FILE);
  const r = await page.game(`
   window.FORCE_LV='vale';newGame();S.paused=true;const L=S.lairs[0];const out=[];
   const regen1s=(m,foe)=>{m.hp=m.maxhp*.4;const h0=m.hp;for(let i=0;i<20;i++){m.foe=foe;m.flee=0;m.calm=0;m.hitAt=foe?S.t:-99;if(m.T.regen&&m.T.soft)m.hp=Math.min(m.maxhp,m.hp+m.maxhp*m.T.regen*monRegK(m)*.05);else if(m.T.regen&&!m.foe)m.hp=Math.min(m.maxhp,m.hp+m.maxhp*m.T.regen*.05);tick(m,.05)}return +((m.hp-h0)/m.maxhp).toFixed(4)};
   const foe={x:-9999,y:-9999,kind:'hero',dead:false,hp:1,maxhp:1};
   for(let lv=1;lv<=8;lv++){const m=spawnMon(L);m.T=MT[ARG.kind];m.mult=1;m.P=null;m.sk=[];m.lvl=lv;monStats(m);
    out.push({lv,out:regen1s(m,null),inC:regen1s(m,foe),k:monRegK(Object.assign(m,{foe:null,hitAt:-99}))})}
   return out`, { kind });
  assert.deepEqual(page.errors, []);
  await page.close();
  return r;
}

test('a Mire Titan regenerates a quarter as fast in combat, the same at every level', async () => {
  for (const s of await scaling('titan')) {
    assert.ok(Math.abs(s.out - .03) < .001, `out of combat 3% a second at level ${s.lv} (got ${s.out})`);
    assert.ok(Math.abs(s.inC - .0075) < .001, `in combat 0.75% a second at level ${s.lv} (got ${s.inC})`);
  }
});

test('other monsters keep the old regen', async () => {
  for (const kind of ['hulk', 'giant']) for (const s of await scaling(kind)) {
    assert.ok(Math.abs(s.out - .03) < .001 && s.inC === 0, `${kind} regen at level ${s.lv}`);
  }
});
