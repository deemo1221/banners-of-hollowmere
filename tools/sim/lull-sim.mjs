// Post-raid lull sim (0.90.9): full headless games on the goblin maps (Hollowmere Vale, Frostfang Reach), 4 halls,
// 10 heroes, no player input. For every warband that marches it records the village garrison (goblins at home, not on a
// raid, in an army or scouting) at the march, 90 s after it, at the rout and 60 / 150 s after the rout, and how many goblins the
// village hatched from the march to 150 s after the rout, per minute. Also the hatch rate per minute when no band is out.
// Usage: python3 tools/sim/prep.py index.html /tmp/sim.html && node tools/sim/lull-sim.mjs /tmp/sim.html <games> <minutes> <out.json>
import { createRequire } from 'module';
const { chromium } = createRequire(import.meta.url)('playwright');  /* honours NODE_PATH */
import fs from 'fs';
const [file, nArg, minArg, out] = process.argv.slice(2);
const browser = await chromium.launch(); const page = await browser.newPage();
await page.addInitScript(() => { window.requestAnimationFrame = () => 0; });
const errs = []; page.on('pageerror', e => errs.push(String(e)));
await page.goto('file://' + file); await page.waitForTimeout(500);
const res = await page.evaluate((body) => window.__ev(body), `(()=>{
 const out=[];const lvs=['vale','frost'],MIN=${+minArg || 25};let seed=1;
 for(let g=0;g<${+nArg || 4};g++){let s=7919*(g+1);Math.random=()=>{s=(s*1103515245+12345)&0x7fffffff;return s/0x7fffffff};
  window.FORCE_LV=lvs[g%2];newGame();S.paused=true;const k=keep();
  ['hall','lodge','thief','spire'].forEach((t,i)=>{const a=i*1.57+.6;mkBld(t,k.x+Math.cos(a)*170,k.y+Math.sin(a)*170,true)});
  const halls=S.bld.filter(b=>b.T.hero);for(let i=0;i<10;i++)mkHero(halls[i%4].T.hero,halls[i%4]);
  const gar=l=>S.mon.filter(m=>!m.dead&&m.home===l&&!m.raid&&!m.army&&!m.scout).length;
  const rec=new Map(),bands=[],seen=new Set();let calmB=0,calmT=0;
  for(let i=0;i<MIN*60*20;i++){update(.05);if(S.over||!keep())break;
   if(i%20)continue;
   const born=new Map();for(const m of S.mon)if(!seen.has(m.id)){seen.add(m.id);if(m.home&&m.home.type==='warren'&&!m.scout&&m.born>0)born.set(m.home,(born.get(m.home)||0)+1)}
   for(const l of S.lairs){if(l.type!=='warren')continue;let r=rec.get(l);const nb=born.get(l)||0;
    if(!l.dead&&S.t>300&&(!r||r.done)&&!l.band){calmB+=nb;calmT++}
    if(l.band&&(!r||r.done)){r={g,lv:S.lv,t0:Math.round(S.t),n:l.band.n,g0:gar(l)+l.band.n,gm:gar(l),rt:null,gr:null,m90:null,g60:null,g150:null,hatch:0,razed:false,done:false};rec.set(l,r);bands.push(r)}
    if(!r||r.done)continue;r.hatch+=nb;
    if(l.dead){r.razed=true;r.done=true;continue}
    if(r.m90==null&&S.t-r.t0>=90)r.m90=gar(l);
    if(r.rt==null&&!l.band){r.rt=Math.round(S.t);r.gr=gar(l)}
    if(r.rt!=null){const d=S.t-r.rt,n=gar(l);if(r.g60==null&&d>=60)r.g60=n;if(r.g150==null&&d>=150){r.g150=n;r.done=true;r.win=Math.round(S.t-r.t0);r.rate=r.hatch/(r.win/60)}}}}
  out.push({g,lv:S.lv,t:Math.round(S.t),keep:!!keep(),razed:S.lairs.filter(l=>l.dead&&l.type==='warren').length,bands:bands.filter(b=>b.g===g).length,calmRate:calmT?calmB/(calmT/60):0})
  out.bands=(out.bands||[]).concat(bands)}
 return {games:out,bands:out.bands}})()`);
fs.writeFileSync(out, JSON.stringify(res));
const B = res.bands, avg = (a, k) => a.length ? (a.reduce((s, r) => s + (r[k] ?? 0), 0) / a.length).toFixed(1) : '-';
const routed = B.filter(b => b.rt != null);
console.log(`games ${res.games.length}  warbands ${B.length}  routed ${routed.length}  villages razed ${res.games.reduce((s, g) => s + g.razed, 0)}  keep held ${res.games.filter(g => g.keep).length}`);
const done = routed.filter(b => b.rate != null), late = done.filter(b => b.t0 >= 900);
console.log(`garrison: at march ${avg(B, 'gm')} left home (band ${avg(B, 'n')}), 90 s after the march ${avg(B.filter(b => b.m90 != null), 'm90')}, at rout ${avg(routed, 'gr')}, +60s ${avg(routed, 'g60')}, +150s ${avg(routed, 'g150')}`);
console.log(`hatched per minute, march to rout+150s: all ${avg(done, 'rate')} (${done.length} bands, ${avg(done, 'win')} s), after 15 min ${avg(late, 'rate')} (${late.length})  |  no band out: ${avg(res.games, 'calmRate')}`);
console.log('errors', errs.length, errs.slice(0, 3));
await browser.close();
