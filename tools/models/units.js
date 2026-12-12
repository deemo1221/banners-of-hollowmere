window.FORCE_LV='vale';newGame();$('intro').hidden=true;S.faith=null;S.t=20;
//DRAW
const hall=keep(),R={};
const hero=(cls,o={})=>{const h=mkHero(cls,hall);S.her=S.her.filter(x=>x!==h);h._s0=-1e9;h.x=0;h.y=0;h.face=1;h.walk=0;h.flash=0;if(o.sub){h.sub=h.C.sub[o.sub-1]}if(o.atk){h.atkAt=S.t-.12;h.atkDx=1;h.atkDy=0}if(o.f)o.f(h);return h};
const atC=(e)=>{e._s0=-1e9;e.x=0;e.y=0;e.face=1;e.walk=0;e.flash=0;return e};
// heroes: base, attacking, sub1, sub2
let cells=[];for(const c of Object.keys(HC)){const C=HC[c];
 cells.push({label:C.n,ay:.78,draw(){drawHero(hero(c))}},{label:C.n,sub:'attacking',ay:.78,draw(){drawHero(hero(c,{atk:1}))}},{label:C.sub[0].n,sub:'subclass',ay:.78,draw(){drawHero(hero(c,{sub:1}))}},{label:C.sub[1].n,sub:'subclass',ay:.78,draw(){drawHero(hero(c,{sub:2}))}})}
R.heroes=SHEET(cells,{cols:4,cw:170,ch:160,sc:3.2});
// monsters idle + attacking
const mon=(k,atk)=>{const l={x:0,y:0,r:0,type:'wild',T:{m:[[k,1]]},m:[[k,1]]};const m=spawnMon(l);S.mon=S.mon.filter(x=>x!==m);atC(m);m.born=-9;if(atk){m.atkAt=S.t-.12;m.atkDx=1;m.atkDy=0}return m};
cells=[];for(const k of Object.keys(MT)){const r=MT[k].r,sc=Math.min(1.7,20/r);cells.push({label:MT[k].n,sc,ay:.75,draw(){drawMon(mon(k))}},{label:MT[k].n,sub:'attacking',sc,ay:.75,draw(){drawMon(mon(k,1))}})}
R.monsters=SHEET(cells,{cols:4,cw:190,ch:170,sc:2.4,bg:'#5a7a44',bg2:'#557440'});
// minions
cells=[];const gk=hero('grove'),gb=hero('grave');S.her.push(gk,gb);
for(const p of Object.keys(PETS)){cells.push({label:PETS[p].n,ay:.75,draw(){const u=mkPet(PETS[p].n&&['skel','skelarch','boneknight'].includes(p)?gb:gk,0,0,p);S.town=S.town.filter(x=>x!==u);atC(u);u.hp=u.maxhp;drawPet(u)}})}
for(const f of ['bear','cat']){cells.push({label:f==='bear'?'Bear form':'Cat form',sub:'Grovekeeper',ay:.75,draw(){const h=hero('grove');h.form=f;drawHero(h)}})}
const w=hero('grove',{sub:2});cells.push({label:'Wildshaper bear',ay:.75,draw(){const h=hero('grove',{sub:2});h.form='bear';drawHero(h)}});
R.minions=SHEET(cells,{cols:3,cw:180,ch:170,sc:2.6});
// mutations: each mutation on a Deepcaller and a Sellsword
cells=[];for(const k of Object.keys(MUTS)){for(const c of ['deep','sword','path']){cells.push({label:(MUTS[k].n||k),sub:HC[c].n,ay:.78,draw(){const h=hero(c);h.mut=[k];drawHero(h)}})}}
R.mutations=SHEET(cells,{cols:6,cw:160,ch:160,sc:3,bg:'#3e5a4a',bg2:'#3a5546'});
// gear
const G={arm:['padded','chain','plate'],off:['buckler','kite','aegis'],wpn:['iron','steel','runed'],ring:['rward','rspell','rarch']};
cells=[];for(const c of Object.keys(HC)){cells.push({label:HC[c].n,sub:'no gear',ay:.78,draw(){drawHero(hero(c))}});for(let t=0;t<3;t++)cells.push({label:'Tier '+(t+1),sub:'armor, shield, weapon, ring',ay:.78,draw(){const h=hero(c);for(const s of ['arm','off','wpn','ring'])equip(h,G[s][t]);h.hp=h.maxhp;drawHero(h)}})}
R.gear=SHEET(cells,{cols:4,cw:170,ch:160,sc:3.2});
// townsfolk: peasants with coin (0.89.4) in their varied looks, and the tax collector
cells=[];for(let i=0;i<6;i++)cells.push({label:'Peasant with coin',sub:'look '+(i+1),ay:.78,draw(){const u={id:i*7+3,kind:'walk',x:0,y:0,r:6,walk:0,face:i%2?-1:1,flash:0,hp:30,maxhp:30,carry:10};drawTown(u)}});
cells.push({label:'Tax collector',ay:.78,draw(){const c={id:1,kind:'col',x:0,y:0,r:6,hp:45,maxhp:45,carry:0,walk:0,face:1,flash:0};drawCol(c)}});
R.townsfolk=SHEET(cells,{cols:4,cw:170,ch:160,sc:4});
return R;
