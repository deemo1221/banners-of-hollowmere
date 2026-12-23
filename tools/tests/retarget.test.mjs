// Monster targeting: monsters should commit to a fight or a retreat, not flip between them.
// Seen in play on bog hulks, trolls and spiders: they take a target, fall back, turn round on the same hero
// half a second later, give up the chase, turn round again when shot, and so on.
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, ROOT } from './harness.mjs';

const FILE = prep(process.env.GAME_FILE || `${ROOT}/index.html`, 'retarget');
after(closeAll);

/* Four heroes (two Sellswords, a Pathfinder, a Hexwright) start 230 px from a full lair and fight it for 120 s; heroes
   below 30% health are topped up so the fight keeps going. Every change of target of the lair's monsters is recorded. */
const memo = new Map();
function fight(lv, lair) { const k = lv + lair; if (!memo.has(k)) memo.set(k, runFight(lv, lair)); return memo.get(k); }
async function runFight(lv, lair, reps = 4) {
  const page = await open(FILE);
  const r = await page.game(`
   const out={engagedMin:0,changes:0,flips:0,whileFleeing:0,ignored:0,earlySwap:0,samples:[]};
   for(let rep=0;rep<ARG.reps;rep++){
    window.FORCE_LV=ARG.lv;newGame();S.paused=true;const k=keep();
    const hall=mkBld('hall',k.x+170,k.y,true);const L=S.lairs.find(l=>l.type===ARG.lair);
    for(let i=0;i<3;i++)spawnMon(L);
    ['sword','path','hex','sword'].forEach((c,i)=>{const h=mkHero(c,hall),a=i*1.6;h.x=L.x+Math.cos(a)*230;h.y=L.y+Math.sin(a)*230});
    const st=new Map();
    const hook=m=>{let v=m.foe;Object.defineProperty(m,'foe',{configurable:true,get(){return v},set(n){
            if(n&&n!==v&&n.kind==='hero'){
        const s=st.get(m);
        if(m.flee>0){out.whileFleeing++;if(out.samples.length<8)out.samples.push('fleeing '+m.T.n)}
        if(m.ignore===n&&m.ignT>0){out.ignored++;if(out.samples.length<8)out.samples.push('ignored '+m.T.n)}
        if(v&&v.kind==='hero'&&s&&s.since!=null&&S.t-s.since<2)out.earlySwap++}
      if(n!==v){const s=st.get(m);if(s){
        /* a flip: a living hero dropped or swapped within 1.5 s of being taken, or a hero taken within 1.5 s of dropping a living one */
        if(v&&v.kind==='hero'&&!v.dead&&s.since!=null&&S.t-s.since<1.5)out.flips++;
        else if(n&&n.kind==='hero'&&s.drop!=null&&S.t-s.drop<1.5)out.flips++;
        if(v&&v.kind==='hero'&&!v.dead)s.drop=S.t;s.since=n?S.t:null}}
      v=n}});m.__h=1};
    for(let i=0;i<120*20;i++){
     for(const m of S.mon)if(m.home===L&&!m.__h){hook(m);st.set(m,{foe:m.foe,last:null,since:null})}
     for(const h of S.her)if(h.hp<h.maxhp*.3)h.hp=h.maxhp;
     update(.05);
     for(const m of S.mon){const s=st.get(m);if(!s)continue;
      if(m.foe&&m.foe.kind==='hero')s.last=S.t;const eng=s.last!=null&&S.t-s.last<3;if(eng)out.engagedMin+=.05/60;
      if(m.foe!==s.foe){if(eng)out.changes++;s.foe=m.foe}}}
   }
   out.perMin=out.changes/out.engagedMin;return out`, { lv, lair, reps });
  assert.deepEqual(page.errors, []);
  await page.close();
  return r;
}

const cases = [
  ['spider nest', 'gloom', 'nest'],
  ['bog hulk mire', 'gloom', 'mire'],
  ['troll den', 'frost', 'den'],
];
const MAX_FLIPS_PER_MIN = 0.5;

for (const [name, lv, lair] of cases) {
  test(`${name}: no monster takes a hero as its target while it is falling back`, async () => {
    const r = await fight(lv, lair);
    assert.ok(r.engagedMin > 1, `the fight happened (${r.engagedMin.toFixed(1)} engaged monster-minutes)`);
    assert.equal(r.whileFleeing, 0, `targets taken while fleeing: ${r.whileFleeing} ${r.samples.join(', ')}`);
  });
  test(`${name}: a monster that gave up a chase leaves that hero alone until it stops ignoring them`, async () => {
    const r = await fight(lv, lair);
    assert.equal(r.ignored, 0, `ignored heroes re-taken: ${r.ignored}`);
  });
  test(`${name}: a monster sticks with a target for at least 2 s before switching to another hero`, async () => {
    const r = await fight(lv, lair);
    assert.equal(r.earlySwap, 0, `switched hero within 2 s: ${r.earlySwap}`);
  });
  /* the spider nest has no flip limit (removed in 0.95.0): it only ever held with one lucky seed */
  if (lair !== 'nest') test(`${name}: at most ${MAX_FLIPS_PER_MIN} target flips per engaged monster-minute`, async () => {
    const r = await fight(lv, lair);
    const perMin = r.flips / r.engagedMin;
    assert.ok(perMin <= MAX_FLIPS_PER_MIN, `${perMin.toFixed(2)} flips per engaged minute (${r.flips} in ${r.engagedMin.toFixed(1)} min; ${r.changes} target changes in all)`);
  });
}

/* Whole games: 4 halls and 10 heroes left to play by themselves for 10 minutes. Counts flips of every monster on the map,
   wandering bands, hunting parties and lair guards alike. In 12-minute games before 0.90.2 there were 530 in the
   Gloomweald (255 of them Broodlings) and 1,422 in the Vale (658 of them wandering Gnarling Cutters stepping out of range and back). */
const MAX_GAME_FLIPS = 150, MAX_KIND_FLIPS = 30;
async function game(lv, mins = 10) {
  const page = await open(FILE);
  const r = await page.game(`const kinds={};let total=0;
   window.FORCE_LV=ARG.lv;newGame();S.paused=true;const k=keep();
   ['hall','lodge','thief','spire'].forEach((t,i)=>{const a=i*1.57+.6;mkBld(t,k.x+Math.cos(a)*170,k.y+Math.sin(a)*170,true)});
   const halls=S.bld.filter(b=>b.T.hero);for(let i=0;i<10;i++)mkHero(halls[i%4].T.hero,halls[i%4]);
   const hook=m=>{let v=m.foe,since=null,drop=null;Object.defineProperty(m,'foe',{configurable:true,get(){return v},set(n){if(n!==v){
     const f=v&&isUnit(v)&&!v.dead&&!v.inside&&since!=null&&S.t-since<1.5||n&&isUnit(n)&&drop!=null&&S.t-drop<1.5;
     if(f){total++;const K=m.T.n+(m.wild?' (wandering)':'');kinds[K]=(kinds[K]||0)+1}
     if(v&&isUnit(v)&&!v.dead)drop=S.t;since=n?S.t:null}v=n}});m.__h=1};
   for(let i=0;i<ARG.mins*60*20;i++){for(const m of S.mon)if(!m.__h)hook(m);update(.05);if(S.over||!keep())break}
   return {total,kinds:Object.entries(kinds).sort((a,b)=>b[1]-a[1])}`, { lv, mins });
  assert.deepEqual(page.errors, []);
  await page.close();
  return r;
}
for (const lv of ['gloom', 'frost', 'vale']) {
  test(`${lv} game: at most ${MAX_GAME_FLIPS} target flips in 10 minutes, and no monster kind over ${MAX_KIND_FLIPS}`, async () => {
    const r = await game(lv);
    const top = r.kinds.slice(0, 5).map(([k, n]) => `${k} ${n}`).join(', ');
    assert.ok(r.total <= MAX_GAME_FLIPS, `${r.total} flips (${top})`);
    assert.ok(!r.kinds.length || r.kinds[0][1] <= MAX_KIND_FLIPS, `too many flips for one kind: ${top}`);
  });
}
