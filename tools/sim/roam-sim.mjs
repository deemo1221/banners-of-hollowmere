// What heroes do with their time. Full headless games on all four regions: 10 heroes at the start, growing to 30, with shops at 3 minutes and
// four armed towers at 6, and no other player input. Reports the share of hero strength away and idle, map explored, kills, deaths and games lost.
// Usage: node tools/sim/roam-sim.mjs <index.html> <label> <seeds, e.g. 1,2,3> <seconds> [code run after newGame, e.g. S.hdir.roam=2]
import {prep,open} from '../tests/harness.mjs';
const [file,label,seeds,secs,setup='']=process.argv.slice(2);const f=prep(file,label+process.pid);
const jobs=[];for(const lv of ['vale','frost','ember','gloom'])for(const s of seeds.split(','))jobs.push([lv,+s]);const out=[];
const w=async()=>{let j;while(j=jobs.shift()){const [lv,seed]=j,p=await open(f,{seed});const r=await p.game(`window.FORCE_LV='${lv}';__seed(${seed});newGame();S.paused=true;const k=keep();${setup};
['hall','lodge','thief','spire'].forEach((t,i)=>{const a=i*1.57+.6;mkBld(t,k.x+Math.cos(a)*170,k.y+Math.sin(a)*170,true)});const hs=S.bld.filter(b=>b.T.hero);const T=['hall','lodge','thief','spire'].map(t=>hs.find(b=>b.type===t));
const rec=()=>mkHero(T[rec.i++%4].T.hero,T[(rec.i-1)%4]);rec.i=0;for(let i=0;i<10;i++)rec();
const dead0=()=>S.fallen.length;let last=0,A={away:0,idle:0,rest:0,n:0},why={},razed=new Set(),lost=0,b0=0;
for(let i=0;i<${secs}*20;i++){update(.05);if(S.over||!keep())break;
 if(i===3600){mkBld('smithy',k.x+330,k.y+60,true);mkBld('market',k.x-330,k.y+60,true)}if(i===7200){for(const [x,y] of [[0,-330],[0,330],[-300,-200],[300,-200]])mkBld('tower',k.x+x,k.y+y,true).armed=true;S.tier.smithy=S.tier.market=2}if(i%1200===0&&i>=3600)for(const q in IT)if(S.tier[IT[q].sh]>=IT[q].tier)S.res.add(q);if(i%400===0&&S.her.filter(h=>!h.dead).length<Math.min(30,8+S.t/45)&&S.t>30){const q=rec.i%4;if(!T[q].dead)rec();else rec.i++}
 if(i%20===0){const s=S.hdir.str;if(s.total){A.away+=s.away/s.total;A.idle+=s.idle/s.total;A.rest+=s.rest/s.total;A.n++}
 for(const h of S.her)if(!h.dead){const at=heroHome(h)?'T':'W',g=h.inside?(h.drink?'drink':'rest'):h.fear?'fear':h.st==='flee'?'flee':h.foe?(h.foe.kind==='lair'?'lairfight':'fight'):h.bounty?'bounty':h.party&&h.party.state!=='town'?'party-'+h.party.state:h.goal?h.goal.k:'none';why[at+':'+g]=(why[at+':'+g]||0)+1}}}
let ex=0;for(const v of S.ex)ex+=v;const tot=Object.values(why).reduce((a,b)=>a+b,0);
return {lv:S.lv,seed:${seed},t:Math.round(S.t),lost:!keep()||S.over&&S.t<${secs}-1?1:0,away:A.away/A.n,idle:A.idle/A.n,rest:A.rest/A.n,ex:ex/S.ex.length,razed:S.lairs.filter(l=>l.dead&&!l.T.town&&l.type!=='gtower').length,dead:S.fallen.length,kills:[...S.her,...S.fallen].reduce((a,h)=>a+(h.kills||0),0),lvl:S.her.filter(h=>!h.dead).reduce((a,h)=>a+h.lvl,0),thin:S.hdir.time.thin/S.t,idleT:S.hdir.time.idle/S.t,why:Object.fromEntries(Object.entries(why).map(([k,v])=>[k,+(v/tot*100).toFixed(1)]))}`);
r.err=p.errors.length;out.push(r);await p.close()}};
await Promise.all([w(),w(),w(),w()]);
const av=k=>(out.reduce((a,r)=>a+r[k],0)/out.length).toFixed(2);
console.log('== '+label,['t','lost','away','idle','rest','ex','razed','dead','kills','lvl','thin','idleT','err'].map(k=>k+' '+av(k)).join('  '));
const W={};for(const r of out)for(const k in r.why)W[k]=(W[k]||0)+r.why[k]/out.length;
console.log(Object.entries(W).sort((a,b)=>b[1]-a[1]).slice(0,16).map(([k,v])=>k+' '+v.toFixed(1)).join(', '));
console.log(out.map(r=>`${r.lv}${r.seed} t${r.t} away${r.away.toFixed(2)} ex${r.ex.toFixed(2)} rz${r.razed} d${r.dead}`).join(' | '));process.exit();
