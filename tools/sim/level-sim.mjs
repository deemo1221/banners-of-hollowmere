// Even-level duels: every hero class against every monster type, both at the same level, one on one with the normal hero and
// monster AI (they are only kept on each other). Monsters should be about as hard at level 5 as at level 1 (0.95.0).
// Heroes level the normal way (stats, skills) but carry no gear or potions; monster strength is x1, daytime, no allies.
// Usage: node tools/sim/level-sim.mjs [new|old]   (old = index.html on origin/main). Needs Playwright, like tools/tests.
// Env: LV=1,3,5,8  RUNS=4  HP=.08 ATK=.04 (try other growth rates, new only)  BY=mon|cls (extra table)  JSON=file
import fs from 'fs';
import { prep, open, closeAll, gameAtRef, ROOT } from '../tests/harness.mjs';
const which = process.argv[2] || 'new', E = process.env;
let src = which === 'old' ? gameAtRef('origin/main') : fs.readFileSync(`${ROOT}/index.html`, 'utf8');
if (which !== 'old' && (E.HP || E.ATK)) src = src.replace(/const MON_HP_LVL=[^,]+,MON_ATK_LVL=[^;]+;/, `const MON_HP_LVL=${E.HP},MON_ATK_LVL=${E.ATK};`);
const FILE = prep(src, `level-${which}-${E.HP || ''}-${E.ATK || ''}`);
const LV = (E.LV || '1,3,5,8').split(',').map(Number), RUNS = +E.RUNS || 4;
const page = await open(FILE);
const CLS = await page.game('return Object.keys(HC)');
/* wanderers with their own rules (copying heroes, riding off) don't suit a plain duel; pass MON to pick kinds */
const MON = E.MON ? E.MON.split(',') : await page.game("return Object.keys(MT).filter(k=>MT[k].hp&&!['fetch','rider'].includes(k))");
const rows = [];
for (const mk of MON) rows.push(...await page.game(`
 const out=[];window.FORCE_LV='vale';
 for(const c of ARG.CLS)for(const lv of ARG.LV)for(let run=0;run<ARG.RUNS;run++){__seed(1000+run*7919+c.length*31+lv);
  if(!window.__n||window.__n++%50===0){window.__n=1;newGame();S.paused=true;const k=keep();window.__hall=mkBld('hall',k.x+170,k.y,true);for(const l of S.lairs)l.dead=true;S.wander=null}
  S.t=60;S.mon=[];S.her=[];S.town=[];S.proj=[];S.parties=[];S.corpses=[];S.bty=[];
  const X=900,Y=900,L={x:X,y:Y,r:10,type:'wild',T:{n:'x',m:[[ARG.mk,1]]},m:[[ARG.mk,1]]};
  const m=spawnMon(L);m.home=L;m.leash=1e9;m.mult=1;m.P=null;m.sk=[];m.lvl=1;learn(m,0);setMonLvl(m,lv);m.x=X;m.y=Y;
  const h=mkHero(c,__hall);while(h.lvl<lv)gainXp(h,xpNeed(h)-h.xp);refresh(h);h.hp=h.maxhp;h.x=X+110;h.y=Y;if(!S.her.includes(h))S.her.push(h);
  let t=0;for(;t<90&&!m.dead&&!h.dead&&h.hp>0;t+=.05){h.foe=m;h.fear=null;h.st='';h.goal=null;h.flee=0;m.foe=m.foe&&!m.foe.dead&&m.foe.kind==='pet'?m.foe:h;m.flee=0;m.sub=false;m.lvl=lv;m.xp=0;h.xp=0;S.mon=S.mon.filter(o=>o===m||o.home===m);update(.05)}
  const win=m.dead?1:0;out.push({mk:ARG.mk,c,lv,win,to:t>=90?1:0,s:win?Math.max(0,h.hp/h.maxhp):h.dead?-Math.max(0,m.hp/m.maxhp):h.hp/h.maxhp-m.hp/m.maxhp,t})}
 return out`, { CLS, LV, RUNS, mk }));
const mean = a => a.reduce((x, y) => x + y, 0) / a.length;
/* win = share of duels the hero wins; margin = the winner's health left, + for the hero and - for the monster */
const line = rs => Object.fromEntries(LV.flatMap(lv => { const q = rs.filter(r => r.lv === lv); return [[`win L${lv}`, Math.round(mean(q.map(r => r.win)) * 100)], [`margin L${lv}`, +mean(q.map(r => r.s)).toFixed(2)]]; }));
console.log(which, E.HP ? `hp ${E.HP} atk ${E.ATK}` : '', `${rows.length} duels, ${rows.filter(r => r.to).length} timed out`);
console.table({ all: line(rows) });
if (E.BY) console.table(Object.fromEntries((E.BY === 'cls' ? CLS : MON).map(k => [k, line(rows.filter(r => (E.BY === 'cls' ? r.c : r.mk) === k))])));
if (E.JSON) fs.writeFileSync(E.JSON, JSON.stringify(rows));
console.log(page.errors.slice(0, 3));
await closeAll();
