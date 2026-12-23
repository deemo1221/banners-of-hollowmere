// The hero director (0.92.0): it measures hero strength and what is defending the town, and can call heroes home or send them out.
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, ROOT } from './harness.mjs';

const FILE = prep(process.env.GAME_FILE || `${ROOT}/index.html`, 'hero-director');
after(closeAll);

/* a fresh game with explored land, no monsters and no guards. put() places a level 5 hero at a distance from the Keep */
const SETUP = `window.FORCE_LV='vale';newGame();S.paused=true;S.mon.length=0;S.town.length=0;S.ex.fill(1);const k=keep(),D=S.hdir;
 const hall=mkBld('hall',k.x+170,k.y,true);
 const put=(dx,o={})=>{const h=mkHero(o.cls||'sword',hall);h.lvl=5;h.x=k.x+dx;h.y=k.y;h.think=1e9;Object.assign(h,o);return h};
 const sum=a=>a.reduce((s,h)=>s+heroStr(h),0);`;
async function play(code) {
  const page = await open(FILE);
  try { const r = await page.game(SETUP + code); assert.deepEqual(page.errors, []); return r; } finally { await page.close(); }
}
const near = (a, b) => assert.ok(Math.abs(a - b) < 1e-6, `${a} is not ${b}`);

test('total strength is every living hero\'s power, scaled by its health', async () => {
  const r = await play(`const a=put(0),b=put(1500),c=put(0);b.hp=b.maxhp/2;c.dead=true;return {s:hdirMeasure(),want:power(a)+power(b)/2}`);
  near(r.s.total, r.want);
});

test('heroes are split into away, resting, busy and idle, and only ready ones defend', async () => {
  const r = await play(`const away=put(1500),rest=put(0,{inside:true}),flee=put(0,{st:'flee'}),idle=put(0),busy=put(0,{goal:{x:k.x+1500,y:k.y,k:'lair'}});
   return {s:hdirMeasure(),away:heroStr(away),rest:sum([rest,flee]),idle:heroStr(idle),ready:sum([idle,busy])}`);
  near(r.s.away, r.away); near(r.s.rest, r.rest); near(r.s.idle, r.idle); near(r.s.ready, r.ready); near(r.s.def, r.ready);
  near(r.s.town, r.rest + r.ready); near(r.s.total, r.away + r.s.town);
});

test('guards and armed towers count toward the defence, unarmed and unfinished towers do not', async () => {
  const r = await play(`mkTown('guard');const t=mkBld('tower',k.x-200,k.y,true);const a=hdirMeasure();t.armed=true;const b=hdirMeasure();t.done=false;const c=hdirMeasure();
   return {a,b,c,guard:guardStr(S.town.find(u=>u.kind==='guard'))}`);
  assert.ok(r.guard > 0); near(r.a.guards, r.guard); near(r.a.towers, 0); assert.ok(r.b.towers > 0); near(r.c.towers, 0); near(r.b.def, r.b.guards + r.b.towers);
});

test('it says when too few heroes are home, too many are idle, or the balance is even', async () => {
  const r = await play(`const hs=[0,0,0,0].map(()=>put(1500)),o={};o.away=hdirMeasure();
   hs[0].x=hs[1].x=k.x;hs[1].goal={x:k.x+1500,y:k.y,k:'lair'};o.even=hdirMeasure();hs.forEach(h=>{h.x=k.x;h.goal=null});o.home=hdirMeasure();
   S.dir.str.attack=o.home.def*2;o.raid=hdirMeasure();return o`);
  assert.equal(r.away.state, 'thin'); near(r.away.lack, r.away.total * .25);
  assert.equal(r.even.state, 'even'); assert.equal(r.even.lack, 0);
  assert.equal(r.home.state, 'idle'); near(r.home.spare, r.home.total * .75);
  assert.equal(r.raid.state, 'thin'); near(r.raid.want, r.home.def * 2.5); assert.equal(r.raid.spare, 0);
});

test('hdirCall brings the nearest free heroes home, keeps them there, then lets them go', async () => {
  const r = await play(`const n=put(900),f=put(1600),b=put(700,{bounty:{x:0,y:0,reward:50}});b.bounty.target=null;S.bty.push(b.bounty);
   const got=hdirCall(heroStr(n)*.9),o={got,n:heroStr(n),called:[n,f,b].map(h=>h.post>S.t)};o.coming=hdirMeasure().coming;
   n.think=0;let home=0,left=0;for(let i=0;i<55*20;i++){update(.05);S.mon.length=0;if(heroHome(n))home=home||S.t;else if(home)left++}
   o.home=home;o.left=left;S.t+=60;o.free=!(n.post>S.t);return o`);
  near(r.got, r.n); assert.deepEqual(r.called, [true, false, false]); near(r.coming, r.n);
  assert.ok(r.home > 0, 'the called hero got home'); assert.equal(r.left, 0); assert.ok(r.free);
});

test('hdirPush sends idle, healthy heroes out of town and leaves the rest', async () => {
  const r = await play(`const a=put(0),hurt=put(0),rest=put(0,{inside:true});hurt.hp=hurt.maxhp*.5;const got=hdirPush(1e9);
   for(let i=0;i<30*20;i++){update(.05);S.mon.length=0}return {got,a:power(a),out:[a,hurt,rest].map(h=>!heroHome(h))}`);
  near(r.got, r.a); assert.deepEqual(r.out, [true, false, false]);
});

test('roam changes how much time heroes spend away from town', async () => {
  const page = await open(FILE), away = {};
  for (const roam of [0, 1]) away[roam] = await page.game(`__seed(5);${SETUP}for(let i=0;i<8;i++)put(0,{think:i*.2});D.roam=${roam};let a=0,n=0;
   for(let i=0;i<240*20;i++){update(.05);S.mon.length=0;if(i%20===0){hdirMeasure();a+=D.str.away/D.str.total;n++}}return a/n`);
  await page.close();
  assert.ok(away[0] < away[1] * .5, JSON.stringify(away));
});

test('a new game starts neutral, and M shows the read-out', async () => {
  const page = await open(FILE);
  const r = await page.game(`newGame();S.hdir.roam=3;newGame();for(let i=0;i<40;i++)update(.05);return {roam:S.hdir.roam,duty:S.hdir.duty,at:S.hdir.at}`);
  assert.equal(r.roam, 1); assert.equal(r.duty, 1); assert.ok(r.at > 0);
  await page.keyboard.press('m');
  assert.match(await page.locator('#dirP').innerText(), /Hero director[\s\S]*Defending the town\s+[\d.]+[\s\S]*Monster director/i);
  await page.close();
});

test('the M graph keeps the whole game\'s defence and attack, and hovering reads a moment off it', async () => {
  const page = await open(FILE, { width: 1400, height: 950 });
  const r = await page.game(`${SETUP}put(0);S.dir.at=1e9;const hold=i=>{S.t+=.5;S.dir.str.attack=i===200?50:0;hdirTick()};
   for(let i=0;i<400;i++)hold(i);const a={n:D.hist.length,def:D.hist[5].def,max:Math.max(...D.hist.map(p=>p.atk))};
   for(let i=400;i<8000;i++)hold(i);const h=D.hist;return {a,want:D.str.def,n:h.length,first:h[0].t,last:h[h.length-1].t,now:S.t,max:Math.max(...h.map(p=>p.atk)),up:h.every((p,i)=>!i||p.t>h[i-1].t)}`);
  assert.ok(r.a.n > 80 && r.a.n <= 101, String(r.a.n)); near(r.a.def, r.want); assert.equal(r.a.max, 50);
  assert.ok(r.n < 600); assert.ok(r.up); assert.ok(r.first < 30 && r.now - r.last < 30); assert.equal(r.max, 50, 'a short raid survives merging');
  await page.evaluate(() => { document.getElementById('intro').style.display = 'none'; });
  await page.keyboard.press('m');
  assert.equal(await page.locator('#dirG path').count(), 2);
  const b = await page.locator('#dirG').boundingBox(); await page.mouse.move(b.x + b.width / 2, b.y + b.height / 2);
  assert.match(await page.locator('#dirC').innerText(), /at \d+:\d\d/); assert.equal(await page.locator('#dirG circle').count(), 2);
  assert.deepEqual(page.errors, []); await page.close();
});

test('idle heroes head out to explore, and patrols end outside town (0.93.0)', async () => {
  const r = await play(`for(let i=0;i<9;i++)mkBld('house',k.x+(i%3-1)*420,k.y+(Math.floor(i/3)-1)*420,true);const hs=[];for(let i=0;i<8;i++)hs.push(put(0,{cls:'hex',think:i*.2}));
   const spots=[];for(let i=0;i<40;i++)spots.push(wildsSpot(hs[0],320));const inside=spots.filter(p=>!p||nearBld(p,DIR_NEAR)).length;/* before the town grows */let a=0,n=0,ex=0;
   for(let i=0;i<240*20;i++){update(.05);S.mon.length=0;if(i%20===0){hdirMeasure();a+=D.str.away/D.str.total;n++;ex+=hs.filter(h=>h.goal&&h.goal.k==='explore').length}}
   return {away:a/n,ex,inside}`);
  assert.equal(r.inside, 0); assert.ok(r.ex > 0); assert.ok(r.away > .4, String(r.away));
});

test('heroes stay about town while it cannot spare them (0.93.0)', async () => {
  const r = await play(`const a=put(0,{cls:'hex'}),b=put(0,{cls:'hex'});const o={};hdirMeasure();o.two=mayLeave(a);b.x=k.x+1500;hdirMeasure();o.last=mayLeave(a);o.out=mayLeave(b);
   b.x=k.x;S.dir.str.attack=100;hdirMeasure();o.raid=mayLeave(a);
   S.dir.at=1e9;const seenGoals=new Set();for(let i=0;i<60;i++){a.goal=null;a.foe=null;think(a);seenGoals.add(a.goal&&a.goal.k)}o.goals=[...seenGoals];return o`);
  assert.equal(r.two, true); assert.equal(r.last, false, 'the last defender stays'); assert.equal(r.out, true); assert.equal(r.raid, false);
  assert.ok(!r.goals.includes('explore') && !r.goals.includes('lair'), r.goals.join());
});

test('heroes run to a raid in town at full speed (0.93.0)', async () => {
  const r = await play(`const h=put(0),m=spawnMon(S.lairs.find(l=>!l.T.town));m.x=k.x+430;m.y=k.y;m.raid=true;mkBld('house',m.x,m.y+40,true);think(h);
   const goal=h.goal&&h.goal.k,x=h.x;h.think=1e9;S.mon.length=0;for(let i=0;i<20;i++)upHero(h,.05);return {goal,moved:h.x-x,spd:h.spd,status:status(h)}`);
  assert.equal(r.goal, 'defend'); assert.ok(r.moved > r.spd * .95, `${r.moved} of ${r.spd}`); assert.match(r.status, /defend/);
});
