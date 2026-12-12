newGame();$('intro').hidden=true;S.faith=null;window.__B=[];
//DRAW
const mk=(t,x)=>{const b={id:900+__B.length,kind:'bld',type:t,T:BT[t],x:0,y:0,r:BT[t].r*BSC,maxhp:1,hp:1,done:true,prog:1,cd:0,flash:0,...x};__B.push(b);return b};
S.t=12;const cells=[];
const add=(t,lab,sub,pre,x)=>cells.push({label:lab||BT[t].n,sub,ay:.76,sc:t==='keep'||t==='bastion'?.85:1,draw(){if(pre)pre();const b=mk(t,x);drawBld(b)}});
[1,2,3].forEach(n=>add('keep',null,'tier '+n,()=>S.keepTier=n));
['hall','spire','thief','lodge','guildhall'].forEach(t=>add(t,null,'guild'));
['market','smithy','magic'].forEach(t=>[1,2,3].forEach(n=>add(t,null,'tier '+n,()=>{S.tier[t]=n})));
add('tower',null,'no archers',null,{armed:false});add('tower',null,'archers posted',null,{armed:true});
['bastion','statue','shrine','tavern','house'].forEach(t=>add(t));
['well','stalls','garden','board','mill','bakery'].forEach(t=>add(t,null,'town decoration'));
['friary','tidetemple','observatory','earthhall','grove','ossuary','drowned','voidspire','pallid'].forEach(t=>add(t,null,{friary:'Star Gods',tidetemple:'Star Gods',observatory:'Star Gods',earthhall:'Earth Gods',grove:'Earth Gods',ossuary:'Earth Gods'}[t]?({friary:'Star Gods',tidetemple:'Star Gods',observatory:'Star Gods',earthhall:'Earth Gods',grove:'Earth Gods',ossuary:'Earth Gods'}[t]+' temple'):'Forgotten Ones temple'));
return SHEET(cells,{cols:5,cw:240,ch:230,sc:1.5});
