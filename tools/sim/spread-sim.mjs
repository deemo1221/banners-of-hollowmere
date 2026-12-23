// Do heroes of the same class stick together? Four heroes of one class (or "mix": three of each tier 1 class) start in one guild and play a headless game.
// Reports, for heroes of the same class: "beside" = share of their time awake with another within 150 px, "wild" = the same while away from town,
// "gap" = median distance to the nearest one, "longest" = longest unbroken stretch in seconds that a pair stays within 150 px, and what they were doing when beside each other.
// Usage: node tools/sim/spread-sim.mjs <index.html> <label> <class or mix> <seeds, e.g. 1,2> <seconds>
import {prep,open} from '../tests/harness.mjs';
const [file,label,cls,seeds,secs]=process.argv.slice(2);const f=prep(file,label+cls+process.pid);
const jobs=[];for(const lv of ['vale','frost','ember','gloom'])for(const s of seeds.split(','))jobs.push([lv,+s]);const out=[];
const w=async()=>{let j;while(j=jobs.shift()){const [lv,seed]=j,p=await open(f,{seed});const r=await p.game(`window.FORCE_LV='${lv}';__seed(${seed});newGame();S.paused=true;const k=keep();
const G={sword:'hall',path:'lodge',thief:'thief',hex:'spire'},cl='${cls}'==='mix'?['sword','path','thief']:['${cls}'],B={};cl.forEach((c,i)=>{B[c]=mkBld(G[c],k.x+Math.cos(i*2+.6)*170,k.y+Math.sin(i*2+.6)*170,true)||S.bld[S.bld.length-1]});
const fill=()=>{for(const c of cl){const n=S.her.filter(h=>!h.dead&&h.cls===c).length;for(let i=n;i<(cl.length>1?3:4);i++)mkHero(c,B[c])}};fill();
const C={};for(const c of cl)C[c]={n:0,b:0,wn:0,wb:0,gap:[],longest:0,why:{}};const run=new Map();
for(let i=0;i<${secs}*20;i++){update(.05);if(S.over||!keep())break;if(i%1200===0)fill();if(i%20)continue;
 for(const c of cl){const hs=S.her.filter(h=>!h.dead&&!h.inside&&h.cls===c),q=C[c];
  for(const h of hs){let d=1e9;for(const o of hs)if(o!==h)d=Math.min(d,dist(o,h));q.n++;q.gap.push(d);const wd=!heroHome(h);if(wd)q.wn++;if(d<150){q.b++;if(wd)q.wb++;const y=h.fear?'fear':h.st==='flee'?'flee':h.foe?'fight':h.follow?'follow':h.party?'party':h.bounty?'bounty':h.goal?h.goal.k:'none';q.why[y]=(q.why[y]||0)+1}}
  for(let a=0;a<hs.length;a++)for(let b=a+1;b<hs.length;b++){const key=hs[a].id+'-'+hs[b].id;if(dist(hs[a],hs[b])<150){const z=(run.get(key)||0)+1;run.set(key,z);q.longest=Math.max(q.longest,z)}else run.delete(key)}}}
let ex=0;for(const v of S.ex)ex+=v;for(const c of cl){const g=C[c].gap.filter(v=>v<1e9).sort((a,b)=>a-b);C[c].gap=g[g.length>>1]||0}
return {C,lost:keep()&&!S.over?0:1,ex:ex/S.ex.length,t:S.t,dead:S.fallen.length}`);r.err=p.errors.length;out.push(r);await p.close()}};
await Promise.all([w(),w()]);const n=out.length,m=f=>out.reduce((a,r)=>a+f(r),0)/n;
console.log(`== ${label} ${cls}: ${n} games, explored ${(m(r=>r.ex)*100).toFixed(0)}%, lost ${m(r=>r.lost).toFixed(2)}, dead ${m(r=>r.dead).toFixed(1)}, t ${m(r=>r.t).toFixed(0)}, errors ${m(r=>r.err)}`);
for(const c in out[0].C){const s=k=>out.reduce((a,r)=>a+r.C[c][k],0),W={};for(const r of out)for(const y in r.C[c].why)W[y]=(W[y]||0)+r.C[c].why[y];const t=Object.values(W).reduce((a,b)=>a+b,0)||1;
 console.log(`  ${c}: beside ${(s('b')/s('n')*100).toFixed(0)}%  wild ${(s('wb')/s('wn')*100).toFixed(0)}%  gap ${m(r=>r.C[c].gap).toFixed(0)}px  longest ${m(r=>r.C[c].longest).toFixed(0)}s   `+Object.entries(W).sort((a,b)=>b[1]-a[1]).slice(0,6).map(([y,v])=>y+' '+(v/t*100).toFixed(0)+'%').join(', '))}
process.exit();
