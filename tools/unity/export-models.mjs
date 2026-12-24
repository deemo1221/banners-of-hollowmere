/* Saves the villagers, which index.html draws in code instead of from a painted sprite, as PNG files for the Unity version.
   Run after export-sprites.py, which empties the folder: node tools/unity/export-models.mjs   (needs Playwright with Chromium) */
import fs from 'fs';
import path from 'path';
import { ROOT, prep, open, closeAll } from '../tests/harness.mjs';

const OUT = path.join(ROOT, 'unity/Assets/Hollowmere/Resources/Sprites');
const page = await open(prep(path.join(ROOT, 'index.html'), 'models'));
const pictures = await page.game(`newGame();const screen=g,out={};S.t=12;
  const save=(name,draw,w,h,below,px)=>{const cv=document.createElement('canvas');cv.width=Math.round(w*px);cv.height=Math.round(h*px);
    g=cv.getContext('2d',{willReadFrequently:true});g.translate(cv.width/2,cv.height-below*px);g.scale(px,px);g.lineCap=g.lineJoin='round';
    draw();
    const p=g.getImageData(0,0,cv.width,cv.height).data;let top=0;while(top<cv.height&&!p.subarray(top*cv.width*4,(top+1)*cv.width*4).some((v,i)=>i%4===3&&v>8))top++;
    const cut=document.createElement('canvas');cut.width=cv.width;cut.height=cv.height-top;cut.getContext('2d').drawImage(cv,0,-top);
    out[name]=cut.toDataURL('image/png');
  };
  for(let v=0;v<12;v++)save('t_villager'+v,()=>drawWalk0({id:v*7+(v>5?1:0),kind:'walk',x:0,y:0,r:6,maxhp:1,hp:1,face:1,walk:0,flash:0}),26,34,7,8);
  g=screen;return out`);
for (const [name, uri] of Object.entries(pictures)) fs.writeFileSync(path.join(OUT, name + '.png'), Buffer.from(uri.split(',')[1], 'base64'));
console.log(`Wrote ${Object.keys(pictures).length} pictures to ${path.relative(ROOT, OUT)}`);
if (page.errors.length) throw new Error(page.errors.join('\n'));
await closeAll();
