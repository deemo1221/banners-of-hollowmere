window.FORCE_LV='vale';newGame();$('intro').hidden=true;S.faith=null;S.t=20;
//DRAW
// one sheet per class: the base hero, its gear tiers, its two subclasses, and any forms, mutated looks and minions
const hall=keep(),R={},G={arm:['padded','chain','plate'],off:['buckler','kite','aegis'],wpn:['iron','steel','runed']};
const hero=(c,o={})=>{const h=mkHero(c,hall);S.her=S.her.filter(x=>x!==h);h._s0=-1e9;h.x=0;h.y=0;h.face=1;h.walk=0;h.flash=0;h.mut=o.mut;if(o.sub)h.sub=h.C.sub[o.sub-1];if(o.form)h.form=o.form;
 if(o.gear)for(const s in G)equip(h,G[s][o.gear-1]);h.hp=h.maxhp;return h};
const cell=(label,sub,c,o)=>({label,sub,ay:.8,draw(){drawHero(hero(c,o))}});
const pet=(p,sub,c)=>({label:PETS[p].n,sub,ay:.8,sc:p==='treant'?.82:1,draw(){const u=mkPet(hero(c),0,0,p);S.town=S.town.filter(x=>x!==u);u._s0=-1e9;u.x=0;u.y=0;u.face=1;u.walk=0;u.flash=0;u.hp=u.maxhp;drawPet(u)}});
for(const c in HC){const C=HC[c],cells=[cell(C.n,'base class',c),cell(C.sub[0].n,'subclass, level 10',c,{sub:1}),cell(C.sub[1].n,'subclass, level 10',c,{sub:2})];
 if(SPR_SRC['h_'+c+'_g1'])for(let t=1;t<4;t++)cells.push(cell(C.n,'tier '+t+' gear',c,{gear:t}));
 if(c==='grove')cells.push(cell('Bear form','Grovekeeper, Packcaller',c,{form:'bear'}),cell('Dire bear form','Wildshaper, when hurt',c,{sub:2,form:'bear'}),cell('Panther form','Wildshaper, when healthy',c,{sub:2,form:'cat'}),
  pet('wolf','minion',c),pet('direwolf','minion, Packcaller',c),pet('treant','minion, Packcaller',c));
 if(c==='grave')cells.push(pet('skel','minion',c),pet('skelarch','minion, Bonecaller',c),pet('boneknight','minion, Bonecaller',c));
 if(c==='deep')cells.push(cell('Mutated Deepcaller','tentacle, fin or lure',c,{mut:['arm']}),cell('Mutated Deepcaller','plates, shell, maw or spines',c,{mut:['plates']}),cell('Mutated Deepcaller','scales, eyes or ink',c,{mut:['scales']}));
 R['hero-'+c]=SHEET(cells,{cols:3,cw:240,ch:226,sc:4.4})}
return R;
