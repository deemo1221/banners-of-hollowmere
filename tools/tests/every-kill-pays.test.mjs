// Every kill pays someone (0.95.1): a hero gets experience or gold, or a monster gets experience, whoever or whatever made the kill.
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, ROOT } from './harness.mjs';

const FILE = prep(ROOT + '/index.html', 'every-kill');
after(closeAll);

/* Runs CODE in a paused game without heroes or monsters. hero(x) and mon(x,type) place one; xp(m) is all the kill experience a monster has had. */
async function play(code) {
  const page = await open(FILE);
  const r = await page.game(`
   window.FORCE_LV='vale';newGame();S.paused=true;S.mon.length=0;S.her.length=0;S.bty.length=0;
   const keep=S.bld.find(b=>b.type==='keep'),lair=S.lairs.find(l=>!l.T.town);
   const hero=(x,cls='sword')=>{const h=mkHero(cls,keep);h.x=x;h.y=1500;h.xp=0;h.gold=0;h.earned=0;return h};
   const mon=(x,type='brood')=>{const m=spawnMon(lair);m.T=Object.assign({},MT[type],{ar:0,mr:0,dodge:0,rise:0,xp:10,loot:20,spoils:0});m.x=x;m.y=1500;m.lvl=1;m.xp=0;m.kxp=0;m.klv=1;return m};
   const got=h=>+h.xp.toFixed(3);
   ${code}`);
  assert.deepEqual(page.errors, []);
  await page.close();
  return r;
}

test('a god power kill is split by nearby heroes, or goes to the nearest hero if none is near', async () => {
  const r = await play(`const a=hero(1500),b=hero(1600),far=hero(3000);spDmg(mon(1550),1e6);const near=[got(a),got(b),got(far),a.earned];
   a.x=b.x=4000;spDmg(mon(2500),1e6);return {near,alone:[got(a)-near[0],got(b)-near[1],got(far)]}`);
  assert.deepEqual(r.near, [5.75, 5.75, 0, 0]);
  assert.deepEqual(r.alone, [0, 0, 11.5]);
});

test('a guard or tower kill far from every hero goes to the nearest one, even indoors', async () => {
  const r = await play(`const a=hero(3000),b=hero(4000);a.inside=keep;die(mon(1500),keep);return [got(a),got(b)]`);
  assert.deepEqual(r, [11.5, 0]);
});

test('a kill by a hero who fell first gives nearby heroes its experience and gold, and the bounty goes back', async () => {
  const r = await play(`const a=hero(1500),b=hero(1520),c=hero(1540);const out={};
   a.dead=true;const m=mon(1530);S.bty.push({target:m,reward:500});const g=S.gold;hit(m,1e6,a);
   out.xp=[got(a),got(b),got(c)];out.earned=[a.earned,b.earned,c.earned];out.back=S.gold-g;
   const m2=mon(1530);m2.hp=1;afflict(m2,'rot',50,5,a);affTick(m2,.1);out.rot=[m2.dead,got(b)-out.xp[1]];
   const pet=mkPet(a,1500,1500,'skel'),m3=mon(1530);hit(m3,1e6,pet);out.pet=[m3.dead,got(c)>out.xp[2]];return out`);
  assert.deepEqual(r.xp, [0, 5.75, 5.75]);
  assert.equal(r.earned[0], 0); assert.ok(r.earned[1] > 0 && r.earned[2] > 0 && Math.abs(r.earned[1] - r.earned[2]) <= 1, r.earned.join());
  assert.equal(r.back, 500); assert.equal(r.rot[0], true); assert.ok(r.rot[1] > 0); assert.deepEqual(r.pet, [true, true]);
});

test("a minion's kill claims the bounty for its summoner", async () => {
  const r = await play(`const a=hero(1500,'grave'),pet=mkPet(a,1500,1500,'skel'),m=mon(1530);S.bty.push({target:m,reward:500});const g=S.gold;hit(m,1e6,pet);return [a.earned,S.gold-g]`);
  assert.ok(r[0] > 500); assert.equal(r[1], 0);
});

test('monsters get experience for guards, peasants, villagers and minions', async () => {
  const r = await play(`const o=hero(3000,'grave');return ['guard','peas','walk','col','pet'].map(k=>{S.mon.length=0;const m=mon(1500),u=k==='pet'?mkPet(o,1500,1500,'skel'):{kind:k,name:'Test',x:1500,y:1500,r:6,T:null};die(u,m);return [k,u.dead,m.kxp]})`);
  for (const [k, dead, xp] of r) { assert.equal(dead, true, k); assert.equal(xp, k === 'pet' ? 10 : 20, k); }
});

test('a kill by a dead monster goes to its nearest living kin', async () => {
  const r = await play(`const k=mon(1500),other=mon(1510,'bone'),kin=mon(1900);k.dead=true;const h=hero(1500);die(h,k);return [h.dead,other.kxp,kin.kxp]`);
  assert.deepEqual(r, [true, 0, 20]); // 50 experience from a level 1 hero: 30 fills the first level, 20 is left
});

test('a building that burns down pays the monster that lit it', async () => {
  const r = await play(`const m=mon(1500),b=mkBld('tower',1500,1540,true);m.T.ai='arson';attack(m,b);const lit=b.burnT>0;b.hp=.01;m.kxp=0;upBld(b,.05);return [lit,b.dead,m.kxp]`);
  assert.deepEqual(r, [true, true, 20]);
});

test("a goblin watchtower's kill goes to the nearest goblin", async () => {
  const r = await play(`const near=mon(1500),gob=mon(1900,'cutter'),h=hero(1500);die(h,{kind:'lair',type:'gtower',T:{n:'Goblin Watchtower'},x:1500,y:1500});return [near.kxp,gob.T.fam,gob.kxp]`);
  assert.deepEqual(r, [0, 'gnar', 20]);
});

test('a hero who kills another in a feud gets the experience', async () => {
  const r = await play(`const a=hero(1500),b=hero(1510);b.lvl=2;gainXp(a,0);die(b,a);return [b.dead,a.lvl,got(a)]`);
  assert.deepEqual(r, [true, 2, 25]); // 60 × 1.15 = 69: level 2 at 44, with 25 over
});

test('a lair that falls to the town or to a fallen hero still pays heroes', async () => {
  const r = await play(`const a=hero(1500),b=hero(3000);const ls=S.lairs.filter(l=>!l.T.town&&!l.T.sat);const xp=()=>[a,b].reduce((n,h)=>n+h.lvl*1e6+h.xp,0);let q=xp();die(ls[0],keep);const town=xp()>q&&a.earned+b.earned===0;
   q=a.earned+b.earned;const c=hero(4000);c.dead=true;die(ls[1],c);return [town,a.earned+b.earned>q]`);
  assert.deepEqual(r, [true, true]);
});
