// Skills, god powers, heroes and monsters working on each other (0.96.2). Staged fights in the wilds, measured by the damage they do.
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, ROOT } from './harness.mjs';

const FILE = prep(ROOT + '/index.html', 'interactions');
after(closeAll);

/* Runs CODE in a paused, empty game with these helpers:
   H(cls,x,y) a hero without skills, M(kind,x,y,home) a sturdy monster without skills (a wanderer unless it has a home), use(e,name) one skill,
   cast(temple,i,x,y) a god power, wait(s,each) lets time pass, took(f,by) what a hit of 100 does to f. */
async function play(code) {
  const page = await open(FILE);
  const r = await page.game(`
   window.FORCE_LV='vale';newGame();S.paused=true;S.mon.length=0;S.her.length=0;S.town.length=0;
   const lair=S.lairs.find(l=>!l.T.town&&!l.T.inv);S.lairs.length=0;S.lairs.push(lair);lair.x=400;lair.y=400;
   const H=(c,x,y)=>{const h=mkHero(c,keep());h.sk=[];aggr(h);refresh(h);h.x=x;h.y=y;h.inside=false;if(!S.her.includes(h))S.her.push(h);h.hp=h.maxhp;return h};
   const M=(k,x,y,home)=>{const m=spawnMon(lair);m.T=Object.assign({},MT[k],{ar:0,mr:0,dodge:0,rise:0});m.sk=[];aggr(m);monStats(m);m.x=x;m.y=y;m.hp=m.maxhp=1e6;m.wild=!home;m.home=home||{x,y,r:0,dead:false,wild:true,T:{n:'wilds',m:[[k,1]],town:false}};return m};
   const use=(e,n)=>{for(const T of [SK,SUBSK])for(const pools of Object.values(T))for(const p of pools)for(const s of p)if(s[0]===n)return trySkill(e,s[1].a);throw new Error('no skill '+n)};
   const cast=(t,i,x,y)=>SPELLS[t][i].fn(x,y,SPELLS[t][i].r);
   const wait=(s,each)=>{for(let i=0;i<s*20;i++){S.wildT=S.wildNext=1e9;if(each)each();update(.05)}};
   const took=(f,by)=>{const a=f.hp;hit(f,100,by);const d=a-f.hp;f.hp=a;return +d.toFixed(3)};
   const hold=(h,x,y)=>{h.x=x;h.y=y;h.hp=h.maxhp;h.stun=1;h.fear=null;h.foe=null;h.inside=false};
   ${code}`);
  assert.deepEqual(page.errors, []);
  await page.close();
  return r;
}

test('a shield skill does not replace a blessing', async () => {
  const r = await play(`const h=H('sword',1500,1500),f=H('friar',1520,1500),m=M('bone',1540,1500);f.foe=m;const a0=atkOf(h),t0=took(h,m);
   cast('observatory',2,1500,1500);use(f,'Sanctuary');const out=[[atkOf(h)/a0,took(h,m)/t0]];
   for(const s of [5.2,15])S.t+=s,tick(h,s),out.push([atkOf(h)/a0,took(h,m)/t0]);return out`);
  const want = [[1.6, .7], [1.6, 1], [1, 1]];
  r.forEach((p, i) => p.forEach((v, j) => assert.ok(Math.abs(v - want[i][j]) < .01, `step ${i}: ${p}`)));
});

for (const first of ['god', 'skill']) test(`the stronger shield counts and the longer one outlasts it (${first} first)`, async () => {
  const r = await play(`const h=H('stone',1500,1500),m=M('bone',1540,1500);h.hp=h.maxhp*.4;const t0=took(h,m),god=()=>cast('earthhall',0,1500,1500);
   if('${first}'==='god')god();use(h,'Stone Wall');if('${first}'!=='god')god();
   const out=[took(h,m)/t0];for(const s of [5.2,5])S.t+=s,tick(h,s),out.push(took(h,m)/t0);return out`);
  [.5, .7, 1].forEach((v, i) => assert.ok(Math.abs(r[i] - v) < .01, `${r}`));
});

test('weak rot does not keep a strong one alive', async () => {
  const r = await play(`const h=H('grave',1500,1500),m=M('bone',1540,1500);afflict(m,'rot',100,10,null);const out=[];
   for(let s=0;s<20;s++){afflict(m,'rot',5,4,h);const a=m.hp;for(let i=0;i<20;i++){S.t+=.05;affTick(m,.05)}out.push(a-m.hp)}return out`);
  assert.ok(r.slice(0, 9).every(d => d > 90), `${r}`);
  assert.ok(r.slice(11).every(d => d > 3 && d < 8), `${r}`);
});

test('a Pathfinder does not weaken the Drowning Dream', async () => {
  const r = await play(`const h=H('path',1500,1500),m=M('bone',1540,1500);h.foe=m;const t0=took(m,h);cast('drowned',2,1540,1500);h.sigT=0;sigTick(h,.05);
   const a=took(m,h)/t0;use(h,'Pinning Arrow');return [a,effv(m,'chill')]`);
  assert.ok(Math.abs(r[0] - 1.6) < .01, `mark ${r[0]}`);
  assert.equal(r[1], .6);
});

test('no skill stuns an area', async () => {
  const r = await play(`const out=[];for(const T of [SK,SUBSK])for(const pools of Object.values(T))for(const p of pools)for(const [n,d] of p)if(d.a&&d.a.st&&d.a.t!=='strike')out.push(n);
   for(const k in MUTS)if(MUTS[k].d){const d=MUTS[k].d(1);if(d.a&&d.a.st&&d.a.t!=='strike')out.push(MUTS[k].n)}return out`);
  assert.deepEqual(r, []);
});

for (const [temple, i, slow] of [['friary', 1, .5], ['observatory', 1, .4], ['earthhall', 1, .5], ['grove', 1, .6], ['drowned', 2, .6]]) test(`area power ${i + 1} of ${temple} hurts and slows without stunning`, async () => {
  const r = await play(`const pair=[M('rat',1490,1500),M('bone',1520,1500)];cast('${temple}',${i},1500,1500);return pair.map(m=>[m.hp<m.maxhp,effv(m,'chill'),m.stun||0])`);
  assert.deepEqual(r, [[true, slow, 0], [true, slow, 0]]);
});

test('a Cairnback slam slows everyone near it and stuns nobody', async () => {
  const r = await play(`const h=H('sword',1540,1500),f=H('path',1460,1500),m=M('cairnback',1500,1500);h.P.dodge=f.P.dodge=-9;const seen=[0,0];let stun=0;
   wait(4,()=>{m.x=m.y=1500;for(const [i,o] of [h,f].entries()){stun=Math.max(stun,o.stun||0);o.hp=o.maxhp=1e6;o.fear=null;o.x=i?1460:1540;o.y=1500;seen[i]=Math.max(seen[i],effv(o,'chill'))}m.foe=h});return [seen,stun]`);
  assert.deepEqual(r, [[.4, .4], 0]);
});

test('what misses does nothing else either', async () => {
  const r = await play(`const out={};
   for(const dodge of [1,0]){const h=H('path',1500,1500),m=M('bone',1540,1500);m.T.dodge=dodge;h.foe=m;use(h,'Pinning Arrow');out['stun'+dodge]=m.stun||0;
    for(const [k,key] of [['wisp','chill'],['spinner','chill'],['hound','rot']]){const q=M(k,1510,1500);h.P.dodge=dodge;h.eff=null;h.aff=null;h.hp=h.maxhp=1e6;attack(q,h);
     const has=()=>key==='chill'?effv(h,'chill')>0:effv(h,'rot')>0,air=has();for(const p of S.proj)for(let i=0;i<40&&!p.dead;i++)upProj(p,.05);S.proj.length=0;out[k+dodge]=[q.rng>40?air:null,has()]}
    S.mon.length=0;S.her.length=0}return out`);
  assert.equal(r.stun1, 0); assert.equal(r.stun0, 1.5);
  for (const k of ['wisp', 'spinner', 'hound']) { assert.equal(r[k + 1][1], false, k); assert.equal(r[k + 0][1], true, k); assert.ok(!r[k + 0][0], k + ' stung before it hit'); }
});

for (const kind of ['hound', 'rider', 'cairnback']) test(`Grave Whisper drives a ${kind} away from the hero`, async () => {
  const d = await play(`const h=H('stone',1500,900),m=M('${kind}',1500,1000);m.home.x=h.x;m.home.y=h.y;cast('ossuary',0,1500,1000);wait(5,()=>hold(h,1500,900));return dist(m,h)`);
  assert.ok(d > 200, `it is ${d} away`);
});

test('Grave Whisper empties a lair under attack, but raiders still run home', async () => {
  const r = await play(`lair.x=1500;lair.y=900;const h=H('sword',1500,990),m=M('hulk',1510,900,lair);cast('ossuary',0,1510,900);wait(5,()=>hold(h,1500,990));const out=[dist(m,h)];
   S.her.length=0;m.x=1510;m.y=900;m.flee=0;cast('ossuary',0,1510,900);wait(4);out.push(dist(m,lair));
   const g=H('sword',2200,960);m.x=2300;m.y=900;m.flee=0;cast('ossuary',0,2300,900);wait(5,()=>hold(g,2200,960));out.push(m.x);return out`);
  assert.ok(r[0] > 200, `it is ${r[0]} away`);
  assert.ok(r[1] < 60, `it left an empty lair: ${r[1]}`);
  assert.ok(r[2] < 2220, `it is at ${r[2]}`);
});

test('Resurrection is kept for heroes', async () => {
  const r = await play(`const f=H('friar',1500,1500),p=mkPet(f,1510,1500,'skel');if(!S.town.includes(p))S.town.push(p);p.hp=p.maxhp*.1;const a=use(f,'Resurrection'),ph=p.hp/p.maxhp;
   const o=H('sword',1540,1500);o.hp=o.maxhp*.1;return [a,ph,use(f,'Resurrection'),o.hp/o.maxhp]`);
  assert.equal(r[0], false); assert.ok(r[1] < .2); assert.equal(r[2], true); assert.equal(r[3], 1);
});

test('a Stonewarden guards others only at 30% health or more', async () => {
  const r = await play(`const v=H('hex',1500,1500),w=H('stone',1550,1500),m=M('bone',1460,1500);return [.31,.29].map(q=>{w.hp=w.maxhp*q;const a=w.hp;v.hp=v.maxhp;hit(v,20,m);return [a-w.hp>0,v.hp<v.maxhp]})`);
  assert.deepEqual(r, [[true, true], [false, true]]);
});
