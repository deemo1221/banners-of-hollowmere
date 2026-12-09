// Full headless games: 4 halls, 10 heroes, 15 minutes, no player input.
// Usage: python3 tools/sim/prep.py index.html /tmp/sim.html && node tools/sim/game-sim.mjs /tmp/sim.html <games> <out.json>
import { chromium } from 'playwright';
import fs from 'fs';
const [file, nArg, out] = process.argv.slice(2);
const browser = await chromium.launch(); const page = await browser.newPage();
await page.addInitScript(() => { window.requestAnimationFrame = () => 0; });
const errs = []; page.on('pageerror', e => errs.push(String(e)));
await page.goto('file://' + file); await page.waitForTimeout(500);
const res = await page.evaluate(([_n, body]) => window.__ev(body), [0, `(()=>{
 const out=[];const lvs=LEVELS.map(v=>v.k);let F=null;
 window.__onFear=(h,m)=>{if(F&&m&&m.kind==='mon'&&!(h.bag&&h.bag.draught>0)){const town=m.raid||m.town||nearBld(m,240);F[town?'town':'wild']++}};
 for(let g=0;g<${nArg};g++){window.FORCE_LV=lvs[g%lvs.length];newGame();S.paused=true;const k=keep();
  ['hall','lodge','thief','spire'].forEach((t,i)=>{const a=i*1.57+.6;mkBld(t,k.x+Math.cos(a)*170,k.y+Math.sin(a)*170,true)});
  const halls=S.bld.filter(b=>b.T.hero);for(let i=0;i<10;i++)mkHero(halls[i%4].T.hero,halls[i%4]);
  F={town:0,wild:0};const eng={town:new Set()};let errs0=0;
  for(let i=0;i<900*20;i++){update(.05);if(S.over||!keep())break;if(i%20===0)for(const h of S.her)if(!h.dead&&h.foe&&h.foe.kind==='mon'&&(h.foe.raid||h.foe.town||nearBld(h.foe,240)))eng.town.add(h.id+':'+Math.floor(i/1200))}
  out.push({lv:S.lv,t:Math.round(S.t),keep:!!keep(),deaths:(S.fallen||[]).length,deadH:S.her.filter(h=>h.dead).length,lairs:S.lairs.filter(l=>l.dead).length,fearTown:F.town,fearWild:F.wild,townEng:eng.town.size})}
 return out})()`]);
fs.writeFileSync(out, JSON.stringify(res));
const avg = k => (res.reduce((s, r) => s + (+r[k]), 0) / res.length).toFixed(2);
console.log(`games ${res.length}  keep held ${avg('keep')}  fallen heroes ${avg('deaths')}  lairs razed ${avg('lairs')}  flee-from-town-monsters ${avg('fearTown')}  flee-in-wilds ${avg('fearWild')}  hero-minutes defending town ${avg('townEng')}`);
console.log('errors', errs.length, errs.slice(0, 3));
await browser.close();
