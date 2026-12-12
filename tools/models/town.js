(()=>{window.FORCE_LV=window.LVK||'vale';newGame();$('intro').hidden=true;S.paused=false;S.gold=99999;const k=keep();S.keepTier=2;
 S.mon=[];S.lairs=S.lairs.filter(l=>Math.hypot(l.x-k.x,l.y-k.y)>900);
 const ring=(t,a,d)=>{const b=mkBld(t,k.x+Math.cos(a)*d,k.y+Math.sin(a)*d,true);return b};
 const P=[['hall',.3,190],['spire',1.4,200],['lodge',2.5,190],['thief',3.6,200],['guildhall',4.7,210],['market',5.6,180],['smithy',.9,300],['magic',2.0,300],['tavern',3.1,290],['statue',4.2,140],['shrine',5.2,290],['tower',.0,330],['tower',3.4,360],[window.TEMPLE||'friary',2.8,120]];
 for(const [t,a,d] of P){const b=ring(t,a,d);if(t==='tower')b.armed=true}
 for(const t of ['market','smithy','magic'])S.tier[t]=2;
 for(let i=0;i<34;i++)spawnHouse();
 for(const t of ['garden','garden','stalls','well','well','board','mill','bakery'])if(BT[t])spawnHouse(t);
 S.bld.forEach(b=>{b.done=true;b.prog=1;b.hp=b.maxhp});
 const halls=S.bld.filter(b=>b.T.hero);for(let i=0;i<10;i++)mkHero(halls[i%halls.length].T.hero,halls[i%halls.length]);
 for(let i=0;i<20*(window.SIMT||25);i++){update(.05);S.mon=S.mon.filter(m=>Math.hypot(m.x-k.x,m.y-k.y)>700)}
 if(window.FAITH){S.faith=window.FAITH;const tb=S.bld.find(b=>b.type==='friary');const nt={star:'friary',earth:'earthhall',old:'pallid'}[window.FAITH];tb.type=nt;tb.T=BT[nt]}
 if(window.GOB){const l=S.lairs.filter(l=>l.type==='warren').sort((a,b)=>Math.hypot(a.x-k.x,a.y-k.y)-Math.hypot(b.x-k.x,b.y-k.y))[0];for(let s=l.size+1;s<=window.GOB;s++){gtownSet(l,s);gtownBuild(l,s)}reveal(l.x,l.y,14);window.DX=l.x-k.x;window.DY=l.y-k.y;S.mon=S.mon.filter(m=>m.home===l||Math.hypot(m.x-l.x,m.y-l.y)>400);for(let i=0;i<60;i++)update(.05)}
 if(window.LAIRT){const l=S.lairs.filter(l=>l.type===window.LAIRT)[0];reveal(l.x,l.y,24);window.DX=l.x-k.x;window.DY=l.y-k.y;for(let i=0;i<200;i++)update(.05)}
 reveal(k.x,k.y,22);fogDirty=true;S.cam.z=window.ZOOM||1;centerOn(k.x+(window.DX||0),k.y+(window.DY||0));
 return {bld:S.bld.length,types:[...new Set(S.bld.map(b=>b.type))].join(','),her:S.her.length}})()
