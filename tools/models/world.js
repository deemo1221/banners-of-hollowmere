window.FORCE_LV='vale';newGame();$('intro').hidden=true;S.faith=null;S.t=20;
//DRAW
const R={};const z=e=>{e._s0=-1e9;e.x=0;e.y=0;e.flash=0;return e};
let cells=[];
const lair=(t,f)=>{const l=mkLair(t,0,0);S.lairs=S.lairs.filter(x=>x!==l);S.mon=S.mon.filter(m=>m.home!==l);z(l);if(f)f(l);return l};
for(let s=1;s<=5;s++)cells.push({label:GHALL[s],sub:'goblin settlement size '+s,ay:.7,draw(){drawLair(lair('warren',l=>gtownSet(l,s)))}});
for(const t of Object.keys(LT).filter(t=>t!=='warren'))cells.push({label:LT[t].n,sub:t==='grate'||t==='hgrave'?"can't be destroyed":'',ay:.7,draw(){drawLair(lair(t))}});
R.lairs=SHEET(cells,{cols:4,cw:240,ch:220,sc:1.5,bg:'#5a7a44',bg2:'#557440'});
cells=[];const poi=(t,f)=>{const p=mkPoi(t,0,0);S.pois=S.pois.filter(x=>x!==p);z(p);if(f)f(p);return p};
for(const t of ['ruin','library','hoard']){cells.push({label:POI[t].n,sub:'unused',ay:.6,draw(){drawPoi(poi(t))}},{label:POI[t].n,sub:'used',draw(){drawPoi(poi(t,p=>p.used=true))}})}
cells.push({label:POI.shrine.n,sub:'ready',draw(){drawPoi(poi('shrine'))}},{label:POI.shrine.n,sub:'resting',draw(){drawPoi(poi('shrine',p=>p.cd=S.t+99))}});
cells.push({label:POI.hamlet.n,sub:'held by monsters',draw(){drawPoi(poi('hamlet',p=>p.held=true))}},{label:POI.hamlet.n,sub:'freed',draw(){drawPoi(poi('hamlet',p=>p.held=false))}});
R.wilds=SHEET(cells,{cols:2,cw:260,ch:190,sc:1.5,bg:'#5a7a44',bg2:'#557440'});
// buildings under each faith
cells=[];const nonT=Object.keys(BT).filter(t=>!['tidetemple','observatory','earthhall','grove','ossuary','drowned','voidspire','pallid','friary','yard'].includes(t));
const FN={null:'No faith',star:'Star Gods',earth:'Earth Gods',old:'Forgotten Ones'};
for(const t of nonT)for(const f of [null,'star','earth','old'])cells.push({label:BT[t].n,sub:FN[f],ay:.76,sc:t==='keep'||t==='bastion'?.8:1,draw(){S.faith=f;S.keepTier=1;S.tier[t]=1;const b={id:500+cells.length,kind:'bld',type:t,T:BT[t],x:0,y:0,r:BT[t].r*BSC,maxhp:1,hp:1,done:true,prog:1,cd:0,flash:0,armed:true};drawBld(b);S.faith=null}});
R['faith-buildings']=SHEET(cells,{cols:4,cw:230,ch:200,sc:1.2});
return R;
