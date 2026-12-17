// Mire Titan sim (0.90.6): a party of heroes against one Mire Titan at its mire, at each titan level, with the normal hero and monster AI
// (heroes are only kept on the titan as their target). Prints win rate, time to win, hero deaths and how much the titan healed.
// Usage: node tools/sim/titan-sim.mjs [new|old]   (old = index.html on origin/main). Needs Playwright, like tools/tests.
// Env: LV=4,5,6,7,8  RUNS=20  MULT=1.5 (monster strength, 1 + minutes/20)  HL=8 (hero level)  PARTY=sword,stone,hex,tide
import { prep, open, closeAll, gameAtRef, ROOT } from '../tests/harness.mjs';
const which = process.argv[2] || 'new';
const src = which === 'old' ? gameAtRef('origin/main') : `${ROOT}/index.html`;
const FILE = prep(src, 'titan-' + which);
const page = await open(FILE);
const LV = (process.env.LV || '3,4,5,6,7,8').split(',').map(Number), RUNS = +process.env.RUNS || 20, MULT = +process.env.MULT || 1.5, HL = +process.env.HL || 8;
const PARTY = (process.env.PARTY || 'sword,stone,hex,tide').split(',');
const res = await page.game(`
 const out=[];
 for(const lv of ARG.LV){let MN=0,HEAL=0,FL=0,wins=0,tt=0,deaths=0,hpLeft=0,stats=null;
  for(let run=0;run<ARG.RUNS;run++){__seed(1000+run*7+lv);
   window.FORCE_LV='vale';newGame();S.paused=true;const k=keep();
   const hall=mkBld('hall',k.x+170,k.y,true);
   const L=S.lairs.find(l=>l.type==='mire')||S.lairs[0];
   for(const o of S.mon)o.dead=true;S.mon=[];
   for(const l of S.lairs)if(l!==L){l.dead=true}
   const m=spawnMon(L);m.T=MT.titan;m.mult=ARG.MULT;m.P=null;m.lvl=1;m.sk=[];learn(m,0);setMonLvl(m,lv);m.hp=m.maxhp;m.calm=0;
   m.x=L.x+(L.r||30)+60;m.y=L.y;
   const hs=ARG.PARTY.map((c,i)=>{const h=mkHero(c,hall);while(h.lvl<ARG.HL)gainXp(h,xpNeed(h)-h.xp);refresh(h);h.hp=h.maxhp;h.x=m.x+150+i*12;h.y=m.y+(i-2)*25;return h});
   if(!stats)stats={hp:Math.round(m.maxhp),atk:Math.round(baseAtk(m)),skillRegen:m.P.regen};
   let t=0,mn=1,heal=0,flees=0,wasF=0;for(;t<120;t+=.05){for(const h of hs)if(!h.dead){h.foe=m;h.flee=0;h.goal=null}const h0=m.hp;update(.05);if(m.hp>h0)heal+=m.hp-h0;mn=Math.min(mn,m.hp/m.maxhp);const f=m.flee>0;if(f&&!wasF)flees++;wasF=f;if(m.dead||hs.every(h=>h.dead))break}MN+=mn;HEAL+=heal/m.maxhp;FL+=flees;
   if(m.dead){wins++;tt+=t}else hpLeft+=m.hp/m.maxhp;deaths+=hs.filter(h=>h.dead).length}
  out.push({lv,...stats,win:wins/ARG.RUNS,tWin:wins?+(tt/wins).toFixed(1):null,deaths:+(deaths/ARG.RUNS).toFixed(2),minHp:+(MN/ARG.RUNS).toFixed(2),healedMaxHp:+(HEAL/ARG.RUNS).toFixed(2),flees:+(FL/ARG.RUNS).toFixed(1),hpLeftIfLost:ARG.RUNS-wins?+(hpLeft/(ARG.RUNS-wins)).toFixed(2):null})}
 return out`, { LV, RUNS, MULT, HL, PARTY });
console.log(which, 'mult', MULT, 'heroLvl', HL, PARTY.join(','));
console.table(res);
console.log(page.errors.slice(0, 3));
await closeAll();
