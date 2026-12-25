// Hurt heroes drink and use escape skills on the run, and heroes who can afford better gear go and get it (0.96.3).
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, ROOT } from './harness.mjs';

const FILE = prep(ROOT + '/index.html', 'hero-errands');
after(closeAll);

/* Runs CODE in a paused, empty game. H(cls,x,y) a hero without skills, M(kind,x,y) a monster that can't act, shop(type,dx) a finished building beside the Keep. */
async function play(code) {
  const page = await open(FILE);
  const r = await page.game(`
   window.FORCE_LV='vale';newGame();S.paused=true;S.mon.length=0;S.her.length=0;S.town.length=0;S.lairs.length=0;const K=keep();
   const H=(c,x,y)=>{const h=mkHero(c,K);h.sk=[];aggr(h);refresh(h);h.x=x;h.y=y;h.inside=false;if(!S.her.includes(h))S.her.push(h);h.hp=h.maxhp;return h};
   const M=(k,x,y)=>{const m=spawnMon({x,y,r:0,dead:false,wild:true,type:'den',T:{n:'wilds',m:[[k,1]],town:false}});m.x=x;m.y=y;m.wild=true;m.stun=1e9;return m};
   const shop=(t,dx)=>{const b={id:S.id++,kind:'bld',type:t,T:BT[t],x:K.x+dx,y:K.y,r:BT[t].r,done:true,maxhp:1000,hp:1000,coffer:0,flash:0,prog:1};S.bld.push(b);return b};
   const wait=(s,each)=>{for(let i=0;i<s*20;i++){S.wildT=S.wildNext=1e9;if(each)each();update(.05)}};
   ${code}`);
  assert.deepEqual(page.errors, []);
  await page.close();
  return r;
}

const drinks = (tonic, scared, chased) => play(`const h=H('path',1500,1500),m=M('bone',1480,1500);let n=0;
  for(let i=0;i<400;i++){h.x=1500;h.y=1500;h.hp=h.maxhp*.15;h.st='';h.inside=false;h.potT=0;h.think=9;h.foe=null;h.fear=${scared}?{x:1460,y:1500,t:3}:null;h.bag={${tonic}:1};
   m.x=${chased}?h.x-20:3000;m.y=h.y;m.foe=${chased}?h:null;for(let k=0;k<20;k++){upHero(h,.05);if(${chased}){m.x=h.x-20;m.y=h.y}}if(!h.bag.${tonic})n++}return n`);

for (const [tonic, scared] of [['tonic', false], ['tonic', true], ['gtonic', false]])
  test(`a hurt hero ${scared ? 'fleeing' : 'falling back'} usually drinks its ${tonic}, but now and then forgets`, async () => {
    const n = await drinks(tonic, scared, true);
    assert.ok(n >= 330 && n <= 385, `${n} of 400`);
  });

test('a hero nobody is after keeps its tonic', async () => assert.equal(await drinks('tonic', false, false), 0));

// Escape skills work on the run (0.96.6).
for (const scared of [true, false])
  test(`a hero ${scared ? 'fleeing' : 'falling back'} leaps away from a monster at its heels, and uses no other skill`, async () => {
    const r = await play(`const h=H('hex',1500,1500),m=M('bone',1480,1500);h.sk=['Fireburst','Blink'].map(n=>({n,d:SK.hex.flat().map(([n,d])=>({n,d})).find(o=>o.n===n).d,cd:n==='Blink'?0:5}));
     h.think=9;if(${scared})h.fear={x:1460,y:1500,t:3};else{h.hp=h.maxhp*.1;h.st='flee'}
     upHero(h,.05);const first=dist(h,m);m.x=h.x-20;m.y=h.y;for(let i=0;i<10;i++)upHero(h,.05);return {first,then:dist(h,m),other:h.sk[0].cd,hurt:m.maxhp-m.hp,running:${scared}?!!h.fear:h.st==='flee'}`);
    assert.ok(r.first > 110, `it is ${r.first} away`);
    assert.ok(r.then < 110, 'it leapt again at once');
    assert.equal(r.other, 5); assert.equal(r.hurt, 0); assert.ok(r.running);
  });

test('better gear comes before a bounty', async () => {
  const w = await play(`const b=shop('smithy',200),h=H('path',b.x+150,b.y);S.res.add('iron');h.gold=400;h.think=0;h.bounty={id:1,x:b.x+1500,y:b.y,amt:500,t:S.t};S.bty.push(h.bounty);
   wait(12,()=>{S.mon.length=0});return h.eq.wpn`);
  assert.equal(w, 'iron');
});

test('far from town a bounty comes first', async () => {
  const k = await play(`const b=shop('smithy',200),h=H('path',b.x+900,b.y);S.res.add('iron');h.gold=400;h.think=0;h.bounty={id:1,x:b.x+1500,y:b.y,amt:500,t:S.t};S.bty.push(h.bounty);
   wait(3,()=>{S.mon.length=0});return h.goal&&h.goal.k`);
  assert.equal(k, 'bounty');
});

test('party members leave their leader for better gear and come back', async () => {
  const r = await play(`const b=shop('smithy',200);shop('guildhall',-200);const L=H('path',b.x+300,b.y),h=H('path',b.x+300,b.y+20);S.res.add('iron');L.gold=0;h.gold=400;
   const P=mkParty(L,h);P.lead=L;relAdd(h,L,80);P.state='out';P.t=200;wait(20,()=>{S.mon.length=0;L.x=b.x+300;L.y=b.y;L.stun=1});return [h.eq.wpn,h.party===P,dist(h,L)]`);
  assert.equal(r[0], 'iron'); assert.equal(r[1], true); assert.ok(r[2] < 200, `it is ${r[2]} away`);
});
