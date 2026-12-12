// In-game screenshot with a seeded RNG (SEED env, default 7). Usage: node shot.mjs /tmp/models.html W H out.png "<setup js>" [stage]
import { chromium } from 'playwright';
const [file,W,H,out,code,clip]=process.argv.slice(2);
const browser=await chromium.launch(process.env.CHROME?{executablePath:process.env.CHROME}:{});
const page=await browser.newPage({viewport:{width:+W,height:+H},deviceScaleFactor:1});
const errs=[];page.on('pageerror',e=>errs.push(String(e)));
await page.addInitScript(()=>{window.__raf=window.requestAnimationFrame;window.requestAnimationFrame=()=>0;let a=(+(new URLSearchParams(location.search).get('seed'))||7)>>>0;Math.random=()=>{a|=0;a=a+0x6D2B79F5|0;let t=Math.imul(a^a>>>15,1|a);t=t+Math.imul(t^t>>>7,61|t)^t;return((t^t>>>14)>>>0)/4294967296};});
await page.goto('file://'+file+'?seed='+(process.env.SEED||7));await page.waitForTimeout(1500);
const r=await page.evaluate(c=>window.__ev(c),code);
await page.waitForTimeout(800);
await page.evaluate(()=>window.__ev('draw()'));await page.waitForTimeout(300);
await page.evaluate(()=>window.__ev('draw();document.querySelectorAll(".toast,#toast,.bubble").forEach(e=>e.style.display="none")'));
await page.screenshot({path:out,...(clip==='stage'?{clip:await page.evaluate(()=>{const r=stage.getBoundingClientRect();return {x:r.x+3,y:r.y+3,width:r.width-6,height:r.height-6}})}:clip?{clip:JSON.parse(clip)}:{})});
console.log('ret',JSON.stringify(r)?.slice(0,500),'errs',errs.slice(0,3));
await browser.close();
