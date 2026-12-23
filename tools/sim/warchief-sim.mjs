// Kills the Warchief in the middle of a raid on a small town and counts how many of his goblins the town cuts down in the next 40 s.
// Usage: node tools/sim/warchief-sim.mjs [runs] [old]   ("old" plays main instead of the working copy, for comparison)
import { prep, open, closeAll, gameAtRef, ROOT } from '../tests/harness.mjs';
const RUNS = +process.argv[2] || 40, old = process.argv.includes('old');
const page = await open(prep(old ? gameAtRef() : ROOT + '/index.html', 'warchief-sim' + (old ? '-old' : '')));
const sum = { n: 0, left: 0, killed: 0, heroDeaths: 0, bld: 0, gone5: 0, gone10: 0 };
for (let run = 0; run < RUNS; run++) {
  const r = await page.game(`
    __seed(ARG*7919+1);window.FORCE_LV='vale';newGame();S.paused=true;const k=keep();
    ['hall','lodge','thief','spire'].forEach((t,i)=>{const a=i*1.57+.6;mkBld(t,k.x+Math.cos(a)*170,k.y+Math.sin(a)*170,true)});S.t=400;
    const halls=S.bld.filter(b=>b.T.hero);
    for(let i=0;i<8;i++){const h=mkHero(halls[i%halls.length].T.hero,halls[i%halls.length]);while(h.lvl<4)gainXp(h,xpNeed(h)-h.xp);h.hp=h.maxhp}
    for(let i=0;i<300;i++)update(.05);
    const L=S.lairs.find(l=>l.type==='warren');S.mon.length=0;const mem=[],a=Math.random()*6.283;
    for(let i=0;i<13;i++){const m=spawnMon(L);if(!i){m.T=MT.chief;monStats(m);m.hp=m.maxhp}m.x=k.x+Math.cos(a)*380+R(-60,60);m.y=k.y+Math.sin(a)*380+R(-60,60);m.scout=false;m.raid=true;m.band=mem[0]||m;mem.push(m)}
    const chief=mem[0];L.band={chief,mem,n:13,chk:1e9};L.cap=0;
    let i=0;for(;i<1200&&!chief.dead;i++){update(.05);L.band&&(L.band.chk=1e9);if(mem.filter(m=>!m.dead&&m!==chief&&m.foe).length>=6)break}
    if(!L.band)return null;if(!chief.dead)die(chief,null);
    const al=()=>mem.filter(m=>!m.dead),left=al().length,hd=S.her.filter(h=>h.dead).length,hp=()=>S.bld.reduce((s,b)=>s+(b.dead?0:b.hp),0),b0=hp();
    const gone=()=>al().filter(m=>m.flee>0||!m.raid).length;let g5,g10;
    for(let i=0;i<800;i++){update(.05);if(i===100)g5=gone();if(i===200)g10=gone()}
    return {left,killed:left-al().length,hd:S.her.filter(h=>h.dead).length-hd,b:b0-hp(),g5,g10}`, run);
  if (!r) continue;
  sum.n++; sum.left += r.left; sum.killed += r.killed; sum.heroDeaths += r.hd; sum.bld += r.b; sum.gone5 += r.g5; sum.gone10 += r.g10;
}
const p = v => (v / sum.n).toFixed(2);
console.log(`${old ? 'main' : 'now '} runs ${sum.n}  goblins left when he dies ${p(sum.left)}  killed in the next 40 s ${p(sum.killed)} (${(100 * sum.killed / sum.left).toFixed(0)}%)  running after 5 s ${p(sum.gone5)}, 10 s ${p(sum.gone10)}  hero deaths ${p(sum.heroDeaths)}  building health lost ${p(sum.bld)}`);
if (page.errors.length) console.log('PAGE ERRORS', page.errors.slice(0, 5));
await closeAll();
