// Class AI and the bounty decision (0.96.0).
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, ROOT } from './harness.mjs';

const FILE = prep(process.env.GAME_FILE || ROOT + '/index.html', 'class-ai');
after(closeAll);

/* A quiet paused game with everything seen, no monsters or lairs in the way, and helpers:
   H(cls, dx) makes a plain hero dx px east of the Keep; M(dx, thr) a monster; B(reward, target or x, y) a bounty */
async function play(code) {
  const page = await open(FILE);
  const r = await page.game(`
   window.FORCE_LV='vale';newGame();S.paused=true;S.t=100;S.mon.length=0;S.her.length=0;S.bty.length=0;S.pois=[];S.lairs=S.lairs.slice(0,1);S.lairs[0].x=60;S.lairs[0].y=60;S.ex.fill(1);S.lit.fill(S.t);
   const k=keep();
   const H=(cls,dx=0,pers='companion')=>{const h=mkHero(cls,k);h.pers=pers;h.x=k.x+dx;h.y=k.y+60;h.gold=0;for(const q of STATS)h.s[q]=10;refresh(h);h.hp=h.maxhp;h.gutT=1e9;h.gutV=1;h.loafCd=1e9;h.tavCd=1e9;h.robCd=1e9;return h};
   const M=(dx,thr)=>{const m=spawnMon(S.lairs[0]);m.home=null;m.x=k.x+dx;m.y=k.y+60;m.T=Object.assign({},m.T,{ar:0,mr:0});m.thr=thr;m.sub=0;return m};
   const B=(reward,t,y)=>{const b=typeof t==='object'?{id:S.id++,kind:'bounty',target:t,reward,at:S.t}:{id:S.id++,kind:'bounty',target:null,x:t,y,reward,at:S.t};S.bty.push(b);return b};
   hdirMeasure();S.hdir.str.def=99;S.hdir.str.want=1;
   ${code}`);
  assert.deepEqual(page.errors, []);
  await page.close();
  return r;
}

test('the score rises with gold and falls with danger, distance, takers, wealth and level', async () => {
  const r = await play(`const h=H('hex',700),m=M(1000,1),b=B(200,m),o={base:btyScore(h,b)};
   b.reward=300;o.gold=btyScore(h,b);b.reward=200;m.thr=2;o.danger=btyScore(h,b);m.thr=1;h.x-=500;o.far=btyScore(h,b);h.x+=500;
   h.gold=400;o.rich=btyScore(h,b);h.gold=0;const q=H('hex',700);q.bounty=b;q.hp=1;o.taker=btyScore(h,b);q.bounty=null;
   q.foe=m;q.hp=q.maxhp;o.helped=btyScore(h,b);q.foe=null;b.at=S.t-300;o.waited=btyScore(h,b);return o`);
  assert.ok(r.gold > r.base, 'more gold'); assert.ok(r.waited > r.base, 'waiting'); assert.ok(r.helped > r.base, 'someone already attacking it');
  for (const k of ['danger', 'far', 'rich', 'taker']) assert.ok(r[k] < r.base, k + ' ' + JSON.stringify(r));
});

test('high level heroes want more for the same relative danger', async () => {
  const r = await play(`const h=H('hex',700),m=M(1000,1),b=B(100,m);const a=btyScore(h,b);h.lvl=10;m.thr*=10;return [a,btyScore(h,b)]`);
  assert.ok(r[1] < r[0] - .3, r.join());
});

test('Thieves take any bounty first, Pathfinders scouting ones, and Sellswords rarely scout', async () => {
  const r = await play(`const o={};for(const c of ['sword','path','thief','hex']){const h=H(c,700),m=M(1000,.5),mb=B(100,m),sb=B(100,k.x+1000,k.y+60);m.thr=0;const s=btyScore(h,sb);m.thr=.5;o[c]=[btyScore(h,mb),s];S.bty.length=0;S.mon.length=0;S.her.length=0}return o`);
  for (const c of ['sword', 'path', 'hex']) assert.ok(r.thief[0] > r[c][0], c);
  for (const c of ['sword', 'hex']) assert.ok(r.path[1] > r[c][1] + .3, c);
  assert.ok(r.sword[1] < r.hex[1] - .5);
  assert.ok(r.path[0] < r.hex[0]);
});

test('class weighs 1.7 times as much as personality', async () => {
  const r = await play(`const hi=Math.max(...PKEYS.flatMap(p=>[PERS[p].bm||0,PERS[p].bs||0].map(Math.abs)));return [BTY_CLS/BTY_PERS,hi,Math.max(...Object.values(CAI).flatMap(c=>[c.bm,c.bs].map(Math.abs)))]`);
  assert.ok(Math.abs(r[0] - 1.7) < 1e-9); assert.equal(r[1], 1); assert.equal(r[2], 1);
});

test('every class goes for enough gold', async () => {
  const r = await play(`return Object.keys(HC).map(c=>{const h=H(c,700,'idler'),m=M(1000,3),b=B(1500,m);const p=btyPick(h,BTY_GO)===b;S.bty.length=0;S.mon.length=0;S.her.length=0;return [c,p]}).filter(x=>!x[1])`);
  assert.deepEqual(r, []);
});

test('a taker is not put off by later takers, holds for 15 s, and shuns a dropped bounty until it is raised', async () => {
  const r = await play(`const h=H('hex',700),m=M(1100,1),b=B(200,m),o={};btyTake(h,b);const s0=btyScore(h,b,true);
   for(let i=0;i<5;i++)H('hex',700).bounty=b;for(const q of S.her)if(q!==h)q.hp=.01;o.crowd=Math.abs(btyScore(h,b,true)-s0)<.05;h.btyT=0;btyRecheck(h);o.kept=h.bounty===b;
   for(const q of S.her)if(q!==h)q.bounty=null;m.thr=40;h.btyT=S.t+5;btyRecheck(h);o.held=h.bounty===b;h.btyT=0;btyRecheck(h);o.dropped=h.bounty===null;
   m.thr=.1;o.shun=btyPick(h,BTY_GO)===null;b.reward+=50;o.raised=btyPick(h,BTY_GO)===b;return o`);
  assert.deepEqual(r, { crowd: true, kept: true, held: true, dropped: true, shun: true, raised: true });
});

test('at most half the heroes chase bounties outside town, but any number may answer one in town', async () => {
  const r = await play(`for(let i=0;i<10;i++)H('thief',0);const far=M(1500,.1),near=M(80,.1),a=B(5000,far);let n=0;for(const h of S.her){const b=btyPick(h,BTY_GO);if(b){h.bounty=b;n++}}
   for(const h of S.her)h.bounty=null;S.bty.length=0;B(5000,near);let t=0;for(const h of S.her){const b=btyPick(h,BTY_GO);if(b){h.bounty=b;t++}}return [n,t]`);
  assert.deepEqual(r, [5, 10]);
});

test('an idle Sellsword mostly keeps watch, a Pathfinder heads out', async () => {
  const r = await play(`for(let i=0;i<6;i++)mkBld('house',k.x+Math.cos(i)*250,k.y+Math.sin(i)*250,true);S.ex.fill(0);reveal(Math.floor(k.x/T),Math.floor(k.y/T),14);
   const o={};for(const c of ['sword','path']){const h=H(c,0),n={};for(let i=0;i<200;i++){h.goal=null;h.foe=null;h.loaf=0;think(h);const g=h.goal?h.goal.k:'none';n[g]=(n[g]||0)+1}o[c]=n;h.dead=true}return o`);
  assert.ok((r.sword.watch || 0) > 120, JSON.stringify(r)); assert.ok((r.path.explore || 0) > 170, JSON.stringify(r));
});

test('a subclass keeps its class habits, and a party leader leads an ordinary outing', async () => {
  const r = await play(`const bad=[];for(const c in HC)for(const sub of HC[c].sub){const h=H(c);h.sub=sub;if(cai(h)!==CAI[c])bad.push(sub.n)}
   const h=H('sword',0),p=H('sword',0);const P=mkParty(h,p);P.lead=h;P.state='out';P.t=100;let w=0;for(let i=0;i<60;i++){h.goal=null;think(h);if(h.goal&&h.goal.k==='watch')w++}return [bad,w]`);
  assert.deepEqual(r, [[], 0]);
});

test('Sellswords take on more than others, and draw help from further away', async () => {
  const r = await play(`const run=c=>{const h=H(c,900);h.C=Object.assign({},h.C,{brave:.5});const m=M(1000,1.3);let n=0;for(let i=0;i<400;i++){h.holdT=0;if(wantsFlee(h,m))n++}S.mon.length=0;S.her.length=0;return n/400};
   const o={sword:run('sword'),hex:run('hex'),path:run('path')};const s=H('sword',1500),m=M(1520,1.2);s.foe=m;const h=H('stone',1210);rel(h,s);h.rel[s.id]=0;let j=0;for(let i=0;i<60;i++){h.foe=null;h.goal=null;think(h);if(h.foe===m&&!h.fear)j++;h.fear=null}o.join=j;return o`);
  assert.ok(r.sword < r.hex && r.hex < r.path, JSON.stringify(r)); assert.ok(r.join > 0, JSON.stringify(r));
});

test('nobody is neutral about a Thief, and Thieves lean to bad traits', async () => {
  const r = await play(`let lo=1e9,bad=0;const n=300;for(let i=0;i<n;i++){const a=H('hex'),t=mkHero('thief',k);lo=Math.min(lo,Math.abs(rel(a,t)));if(['greedy','reckless','craven','idler','spendthrift'].includes(t.pers))bad++;S.her.length=0}return [lo,bad/n]`);
  assert.ok(r[0] >= 25, r.join()); assert.ok(r[1] > .65, r.join());
});

test('heroes loaf now and then, but a monster wakes them', async () => {
  const r = await play(`const h=H('hex',700);h.loafCd=0;let n=0;for(let i=0;i<400&&!(h.loaf>S.t);i++){h.goal=null;h.foe=null;think(h);n++}const st=status(h),m=M(760,.1);think(h);return [h.loaf>S.t,st,h.foe===m]`);
  assert.deepEqual(r, [true, 'Taking it easy', true]);
});

test('where to go: closer, unexplored and roomier spots come up more often, but not always', async () => {
  const r = await play(`const a=H('path',0),b=H('path',0);b.x=k.x-2500;const at=(x,o={})=>({x:a.x+x,y:a.y,...o});
   const share=(p,q)=>{let n=0;for(let i=0;i<2000;i++)if(goPick(a,[p,q])===p)n++;return n/2000},o={};
   o.near=share(at(300),at(900));o.dark=share(at(600,{dark:1}),at(600,{dark:0}));b.goal={x:a.x+600,y:a.y,k:'explore'};o.room=share({x:a.x,y:a.y+600},at(600));
   b.party=a.party={mem:[a,b],lead:a,state:'out'};o.party=peers(a).length;b.party=a.party=null;b.cls='hex';o.other=peers(a).length;return o`);
  for (const k of ['near', 'dark', 'room']) assert.ok(r[k] > .6 && r[k] < .98, k + ' ' + JSON.stringify(r));
  assert.ok(r.dark > r.room, 'unexplored land matters more than room'); assert.equal(r.party, 0, 'party members stay together'); assert.equal(r.other, 0, 'other classes do not count');
});

test('scouts pick mostly unexplored land, usually nearby', async () => {
  const r = await play(`S.ex.fill(1);S.lairs.length=0;for(let y=0;y<MH;y++)for(let x=0;x<MW;x++)if(x*T>k.x+300)S.ex[y*MW+x]=0;const h=H('path',0),d=[];let dark=0;for(let i=0;i<400;i++){const p=scoutSpot(h,true);if(p){d.push(dist(h,p));if(!seen(p.x,p.y))dark++}}d.sort((a,b)=>a-b);return [dark/d.length,d[d.length>>1],d.length]`);
  assert.ok(r[0] > .9, r.join()); assert.ok(r[1] < 1100, r.join()); assert.ok(r[2] > 390, r.join());
});

test('a Pathfinder leaves a covered raider to others of any class, a Sellsword still comes', async () => {
  const r = await play(`const m=M(400,.5);m.raid=true;mkBld('house',m.x,m.y+40,true);const o={};
   for(const c of ['path','sword']){const w=[H('stone',390),H('hex',390),H('stone',390)];for(const q of w)q.foe=m;const h=H(c,60);h.C=Object.assign({},h.C,{brave:.1});const go=()=>{h.foe=null;h.goal=null;h.fear=null;think(h);return h.foe===m||!!(h.goal&&h.goal.m===m)};
    let n=0;for(let i=0;i<40;i++)n+=go();for(const q of w){q.dead=true}h.fear=null;let z=0;for(let i=0;i<40;i++)z+=go();o[c]=[n,z];S.her.length=0}return o`);
  assert.equal(r.path[0], 0, 'covered ' + JSON.stringify(r)); assert.ok(r.path[1] > 0, 'uncovered ' + JSON.stringify(r)); assert.ok(r.sword[0] > 0, JSON.stringify(r));
});
