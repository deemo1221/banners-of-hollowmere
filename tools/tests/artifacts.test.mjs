// The 20 artifact weapons (0.90.4) are designed but not in the game yet: they are meant to become loot later.
// These tests check the table is complete and on par with the Blacksmith's tier 3 Runed Blade, that every active
// ability works with the game's own skill code, and that nothing in a real game sells, drops or equips one.
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, ROOT } from './harness.mjs';

const FILE = prep(process.env.GAME_FILE || `${ROOT}/index.html`, 'artifacts');
after(closeAll);

test('20 class-only artifact weapons, at least one for every class', async () => {
  const page = await open(FILE);
  const r = await page.game(`return {arts:Object.entries(ARTIFACTS).map(([id,a])=>({id,cls:a.cls,sub:a.sub,slot:a.slot,tier:a.tier,
    subs:HC[a.cls]?HC[a.cls].sub.map(s=>s.n):null,n:a.n,d:a.d,ad:a.ad,lore:a.lore,t:a.a&&a.a.a&&a.a.a.t})),classes:Object.keys(HC)}`);
  assert.deepEqual(page.errors, []);
  assert.equal(r.arts.length, 20);
  for (const a of r.arts) {
    assert.ok(a.subs, `${a.id}: unknown class ${a.cls}`);
    assert.ok(a.subs.includes(a.sub), `${a.id}: ${a.sub} is not a ${a.cls} path`);
    assert.equal(a.slot, 'wpn'); assert.equal(a.tier, 3);
    assert.ok(a.n && a.d && a.ad && a.lore, `${a.id}: needs a name, stat text, ability text and lore`);
  }
  for (const c of r.classes) assert.ok(r.arts.some(a => a.cls === c), `no artifact for ${c}`);
  assert.equal(new Set(r.arts.map(a => a.n)).size, 20, 'names are unique');
  await page.close();
});

test('every artifact is on par with the Runed Blade', async () => {
  const page = await open(FILE);
  const r = await page.game(`return {runed:IT.runed.p,arts:Object.entries(ARTIFACTS).map(([id,a])=>({id,p:a.p,cost:a.cost,a:a.a.a}))}`);
  assert.deepEqual(r.runed, { atkF: 16, crit: 0.1 });
  for (const a of r.arts) {
    const extras = Object.keys(a.p).filter(k => k !== 'atkF');
    assert.ok(a.p.atkF >= 8 && a.p.atkF <= 16, `${a.id}: +${a.p.atkF} damage is outside 8 to 16`);
    assert.ok(extras.length >= 1 && extras.length <= 2, `${a.id}: needs one or two extras besides damage`);
    if (a.p.atkF === 16) assert.equal(extras.length, 1, `${a.id}: +16 damage leaves room for one extra only, like the Runed Blade`);
    assert.equal(a.cost, 320, `${a.id}: valued like the Runed Blade`);
    assert.ok(a.a.cd >= 9 && a.a.cd <= 25, `${a.id}: ability cooldown ${a.a.cd} s`);
    if (a.a.m) assert.ok(a.a.m <= 3, `${a.id}: ${a.a.m * 100}% damage is above a tier 3 skill`);
  }
  await page.close();
});

test('every active ability fires with the game skill code', async () => {
  const page = await open(FILE);
  const r = await page.game(`window.FORCE_LV='vale';newGame();S.paused=true;const k=keep();const out=[];
   for(const [id,A] of Object.entries(ARTIFACTS)){
    S.mon.length=0;S.her.length=0;
    const hall=S.bld.find(b=>b.T.hero)||mkBld('hall',k.x+170,k.y,true);
    const h=mkHero(A.cls,hall);h.x=WW/2;h.y=WH/2;const pal=mkHero('sword',hall);pal.x=h.x+20;pal.y=h.y;
    const m=spawnMon(S.lairs[0]);m.x=h.x+12;m.y=h.y;m.hp=m.maxhp;h.foe=m;m.foe=h;
    h.hp=h.maxhp*.3;pal.hp=pal.maxhp*.3;const mh=m.hp,hh=h.hp,ph=pal.hp;
    const ok=trySkill(h,A.a.a);
    out.push({id,t:A.a.a.t,ok,dmg:mh-m.hp,healed:h.hp-hh+pal.hp-ph,sh:h.shT>0||pal.shT>0,buff:pal.buffT>0})}
   return out`);
  assert.deepEqual(page.errors, []);
  assert.equal(r.length, 20);
  for (const o of r) {
    assert.ok(o.ok, `${o.id}: ${o.t} did not fire`);
    if (o.t === 'gheal') assert.ok(o.healed > 0, `${o.id}: healed nobody`);
    else if (o.t === 'shield') assert.ok(o.sh, `${o.id}: no shield`);
    else if (o.t === 'buff') assert.ok(o.buff, `${o.id}: no buff on a hero nearby`);
    else if (o.t !== 'volley') assert.ok(o.dmg > 0 || o.t === 'curse', `${o.id}: dealt no damage`);
  }
  await page.close();
});

test('artifacts are not in the game: no shop, research or hero ever has one', async () => {
  const page = await open(FILE);
  const r = await page.game(`const ids=new Set(Object.keys(ARTIFACTS)),names=new Set(Object.values(ARTIFACTS).map(a=>a.n));
   window.FORCE_LV='vale';newGame();S.paused=true;const k=keep();
   ['hall','lodge','thief','spire','smithy','market','magic'].forEach((t,i)=>{const a=i*.9+.6;mkBld(t,k.x+Math.cos(a)*180,k.y+Math.sin(a)*180,true)});
   S.tier={smithy:3,market:3,magic:3};S.res=new Set(Object.keys(IT));
   const halls=S.bld.filter(b=>b.T.hero);for(let i=0;i<8;i++)mkHero(halls[i%halls.length].T.hero,halls[i%halls.length]);
   S.gold=1e6;for(const h of S.her)h.gold=5000;let seen=0,bought=0;
   for(let i=0;i<4*60*20;i++){update(.05);if(S.over||!keep())break;
    if(i%20===0)for(const h of S.her){bought+=eqItems(h).length;const e=h.eq||{};if([e.wpn,e.arm,e.off,...(e.rings||[])].some(x=>ids.has(x)))seen++;if((h.sk||[]).some(s=>names.has(s.n)))seen++}}
   return {inIT:Object.keys(IT).filter(x=>ids.has(x)),inIT2:Object.values(IT).filter(x=>names.has(x.n)).length,res:[...S.res].filter(x=>ids.has(x)),seen,bought,heroes:S.her.length}`);
  assert.deepEqual(page.errors, []);
  assert.deepEqual(r.inIT, []); assert.equal(r.inIT2, 0); assert.deepEqual(r.res, []);
  assert.ok(r.heroes > 0);
  assert.ok(r.bought > 0, 'heroes went shopping with every item researched');
  assert.equal(r.seen, 0, 'a hero had an artifact or its ability');
  await page.close();
});
