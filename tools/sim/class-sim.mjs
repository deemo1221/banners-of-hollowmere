// What each class does with its time and who answers bounties. Full headless games on all four regions: 12 heroes at the start (3 each of Sellsword,
// Pathfinder, Thief and Hexwright), growing to 30, shops at 3 minutes, four armed towers at 6. Unless told not to, the "player" posts a bounty every
// 60 seconds in turn: 100 gold to scout dark land, 200 on the nearest known lair, 100 on a monster near town.
// Usage: node tools/sim/class-sim.mjs <index.html> <label> <seeds, e.g. 1,2,3> <seconds> [nobounties]
import {prep,open} from '../tests/harness.mjs';
const [file,label,seeds,secs,nob]=process.argv.slice(2);const f=prep(file,label+process.pid);
const jobs=[];for(const lv of ['vale','frost','ember','gloom'])for(const s of seeds.split(','))jobs.push([lv,+s]);const out=[];
const w=async()=>{let j;while(j=jobs.shift()){const [lv,seed]=j,p=await open(f,{seed});const r=await p.game(`window.FORCE_LV='${lv}';__seed(${seed});newGame();S.paused=true;const k=keep();
const TY=['hall','lodge','thief','spire'];TY.forEach((t,i)=>{const a=i*1.57+.6;mkBld(t,k.x+Math.cos(a)*170,k.y+Math.sin(a)*170,true)});const T=TY.map(t=>S.bld.find(b=>b.type===t));
let ri=0;const rec=()=>{const i=ri++%4;if(!T[i].dead)mkHero(T[i].T.hero,T[i])};for(let i=0;i<12;i++)rec();
const C={};for(const t of T)C[t.T.hero]={n:0,away:0,far:0,watch:0,loaf:0,party:0,expl:0,fight:0,took:0,tookScout:0,tookLair:0,tookTown:0,gave:0,claims:0,gold:0,dead:0,kills:0,drop:0};
const last=new Map(),posted={scout:0,lair:0,town:0},ans={scout:0,lair:0,town:0};let maxOut=0,maxOn=0,onSum=0,onN=0,flip=0,A={away:0,idle:0,n:0},bi=0;
for(let i=0;i<${secs}*20;i++){
 const b0=new Set(S.bty);update(.05);if(S.over||!keep())break;
 for(const b of b0)if(!S.bty.includes(b)){ans[b.tag]=(ans[b.tag]||0)+1}
 for(const h of S.her)if(!h.dead){const l=last.get(h)||null;if(h.bounty!==l){const c=C[h.cls];if(h.bounty){c.took++;c[{scout:'tookScout',lair:'tookLair',town:'tookTown'}[h.bounty.tag]]++;h._t=h._t||{};if(h._t[h.bounty.id]!=null&&S.t-h._t[h.bounty.id]<10)flip++}else if(S.bty.includes(l)){c.gave++;(h._t=h._t||{})[l.id]=S.t}last.set(h,h.bounty)}}
 if(i===3600){mkBld('smithy',k.x+330,k.y+60,true);mkBld('market',k.x-330,k.y+60,true)}if(i===7200){for(const [x,y] of [[0,-330],[0,330],[-300,-200],[300,-200]])mkBld('tower',k.x+x,k.y+y,true).armed=true;S.tier.smithy=S.tier.market=2}
 if(i%1200===0&&i>=3600)for(const q in IT)if(S.tier[IT[q].sh]>=IT[q].tier)S.res.add(q);
 if(i%400===0&&S.her.filter(h=>!h.dead).length<Math.min(30,8+S.t/45)&&S.t>30)rec();
 if(${nob?0:1}&&i%1200===600){S.gold+=1000;const z=S.reward,n0=S.bty.length;let tag=['scout','lair','town'][bi++%3];
  if(tag==='scout'){for(let q=0;q<400;q++){const a=R(0,6.283),d=R(500,1100),x=k.x+Math.cos(a)*d,y=k.y+Math.sin(a)*d;if(x>60&&y>60&&x<WW-60&&y<WH-60&&!seen(x,y)){S.reward=100;postBounty(null,x,y);break}}}
  else if(tag==='lair'){const l=nearest(S.lairs,k,1e9,l=>!l.dead&&!l.T.inv&&seen(l.x,l.y)&&!S.bty.some(b=>b.target===l));if(l){S.reward=200;postBounty(l)}}
  else{const m=nearest(S.mon,k,900,m=>!m.dead&&seen(m.x,m.y)&&!m.sub);if(m){S.reward=100;postBounty(m)}}
  if(S.bty.length>n0){S.bty[S.bty.length-1].tag=tag;posted[tag]++}S.reward=z;S.sel=null}
 if(i%20===0){const s=S.hdir.str;if(s.total){A.away+=s.away/s.total;A.idle+=s.idle/s.total;A.n++}
  let o=0;const al=S.her.filter(h=>!h.dead);for(const b of S.bty){const n=al.filter(h=>h.bounty===b).length;if(n){onSum+=n;onN++;maxOn=Math.max(maxOn,n)}o+=n}maxOut=Math.max(maxOut,o/(al.length||1));
  for(const h of al){const c=C[h.cls];c.n++;if(!heroHome(h))c.away++;if(dist(h,k)>1000)c.far++;if(h.goal&&h.goal.k==='watch')c.watch++;if(h.loaf>S.t&&!h.goal&&!h.foe)c.loaf++;if(h.party)c.party++;if(h.goal&&h.goal.k==='explore')c.expl++;if(h.foe)c.fight++}}}
for(const h of [...S.her,...S.fallen]){const c=C[h.cls];if(!c)continue;c.kills+=h.kills||0;c.gold+=h.gold||0}for(const h of S.fallen){const q=Object.keys(C).find(q=>q===h.cls||HC[q]===h.C||JSON.stringify(h).includes(HC[q].n)||HC[q].sub.some(u=>JSON.stringify(h).includes(u.n)));if(q)C[q].dead++}
let ex=0;for(const v of S.ex)ex+=v;
return {t:S.t,lost:!keep()||S.over&&S.t<${secs}-1?1:0,ex:ex/S.ex.length,away:A.away/A.n,idle:A.idle/A.n,posted,ans,maxOut,maxOn,on:onN?onSum/onN:0,flip,razed:S.lairs.filter(l=>l.dead&&!l.T.town&&!l.T.sat).length,deaths:S.fallen.length,kills:[...S.her,...S.fallen].reduce((a,h)=>a+(h.kills||0),0),C}`);
r.err=p.errors.length;r.id=lv+seed;out.push(r);await p.close()}};
await Promise.all([w(),w(),w(),w()]);
const av=k=>(out.reduce((a,r)=>a+r[k],0)/out.length).toFixed(2),sum=(o,k)=>out.reduce((a,r)=>a+(r[o][k]||0),0);
console.log('== '+label,out.length+' games',['t','lost','ex','away','idle','razed','deaths','kills','maxOut','maxOn','on','flip','err'].map(k=>k+' '+av(k)).join('  '));
console.log('bounties done/posted:',['scout','lair','town'].map(k=>`${k} ${sum('ans',k)}/${sum('posted',k)}`).join('  '));
const T={};for(const cls of ['sword','path','thief','hex']){const c={};for(const r of out)for(const k in r.C[cls])c[k]=(c[k]||0)+r.C[cls][k];const p=k=>(c[k]/c.n*100).toFixed(0)+'%',g=k=>+(c[k]/out.length).toFixed(1);
T[cls]={away:p('away'),far:p('far'),watch:p('watch'),loaf:p('loaf'),party:p('party'),explore:p('expl'),fight:p('fight'),'took scout':g('tookScout'),'took lair':g('tookLair'),'took town':g('tookTown'),gaveUp:g('gave'),dead:g('dead'),kills:g('kills')}}
console.table(T);console.log(out.map(r=>`${r.id} t${Math.round(r.t)}`).join(' '));process.exit();
