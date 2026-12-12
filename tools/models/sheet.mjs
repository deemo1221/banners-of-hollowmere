// Renders one or more labelled model sheets. Usage: node sheet.mjs /tmp/models.html out.png bld.js  (use NAME in out for scripts that return several sheets)
// node sheet.mjs game.html out.png codefile  (code returns a dataURL)
import { chromium } from 'playwright';import fs from 'fs';
const [file,out,codef]=process.argv.slice(2);
const browser=await chromium.launch(process.env.CHROME?{executablePath:process.env.CHROME}:{});
const page=await browser.newPage({viewport:{width:1280,height:800}});
page.on('pageerror',e=>console.log('ERR',String(e)));page.on('console',m=>{if(/err/i.test(m.text()))console.log('LOG',m.text())});
await page.addInitScript(()=>{window.requestAnimationFrame=()=>0;});
await page.goto('file://'+file);await page.waitForTimeout(1500);
await page.evaluate(c=>window.__ev(c),fs.readFileSync(new URL('./sheet.js',import.meta.url),'utf8'));
const code=fs.readFileSync(codef,'utf8');
await page.evaluate(c=>window.__ev(c),'(()=>{'+code.split('//DRAW')[0]+'})()');await page.waitForTimeout(1500);
await page.evaluate(c=>window.__ev(c),'(()=>{'+(code.split('//DRAW')[1]||'')+'})()');await page.waitForTimeout(3000);
const url=await page.evaluate(c=>window.__ev(c),'(()=>{'+(code.split('//DRAW')[1]||'')+'})()');
const save=(p,u)=>fs.writeFileSync(p,Buffer.from(u.split(',')[1],'base64'));if(typeof url==='string'&&url.startsWith('data:'))save(out,url);else if(url&&typeof url==='object')for(const k in url)save(out.replace('NAME',k),url[k]);else console.log('ret',url);
await browser.close();
