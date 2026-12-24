/* Saves the buildings and places that index.html draws in code instead of from a painted sprite, as PNG files for the Unity version.
   Run after export-sprites.py, which empties the folder: node tools/unity/export-models.mjs   (needs Playwright with Chromium) */
import fs from 'fs';
import path from 'path';
import { ROOT, prep, open, closeAll } from '../tests/harness.mjs';

const OUT = path.join(ROOT, 'unity/Assets/Hollowmere/Resources/Sprites');
const page = await open(prep(path.join(ROOT, 'index.html'), 'models'));
/* A sprite covers 4.4 times the building's radius and stands 0.24 of its width below the centre, like the painted ones. export-data.mjs knows that size too. */
const pictures = await page.game(`newGame();const screen=g,out={},px=3.4;S.t=12;
  const save=(name,r,draw)=>{const w=r*4.4,h=r*4.6,cv=document.createElement('canvas');cv.width=Math.round(w*px);cv.height=Math.round(h*px);
    g=cv.getContext('2d',{willReadFrequently:true});g.translate(cv.width/2,cv.height-w*.24*px);g.scale(px,px);g.lineCap=g.lineJoin='round';
    draw();
    const p=g.getImageData(0,0,cv.width,cv.height).data;let top=0;while(top<cv.height&&!p.subarray(top*cv.width*4,(top+1)*cv.width*4).some((v,i)=>i%4===3&&v>8))top++;
    const cut=document.createElement('canvas');cut.width=cv.width;cut.height=cv.height-top;cut.getContext('2d').drawImage(cv,0,-top);
    out[name]=cut.toDataURL('image/png');
  };
  for(const type of ['guildhall','statue','tavern'])for(const faith of [null,'star','earth','old']){
    S.faith=faith;save('b_'+type+(faith?'_'+faith:''),BT[type].r,()=>drawBld0({id:900,kind:'bld',type,T:BT[type],x:0,y:0,r:BT[type].r,maxhp:1,hp:1,done:true,prog:1,cd:0,flash:0}));
  }
  for(const [name,type,state] of [['ruin','ruin'],['ruin_used','ruin',{used:true}],['shrine','shrine'],['shrine_rest','shrine',{cd:1e9}],['library','library'],['library_used','library',{used:true}],['hoard','hoard'],['hoard_used','hoard',{used:true}],['hamlet','hamlet'],['hamlet_held','hamlet',{held:true}]])
    save('place_'+name,POI[type].r,()=>drawPoi({id:901,kind:'poi',type,x:0,y:0,r:POI[type].r,v:3,cd:0,...state}));
  g=screen;return out`);
for (const [name, uri] of Object.entries(pictures)) fs.writeFileSync(path.join(OUT, name + '.png'), Buffer.from(uri.split(',')[1], 'base64'));
console.log(`Wrote ${Object.keys(pictures).length} pictures to ${path.relative(ROOT, OUT)}`);
if (page.errors.length) throw new Error(page.errors.join('\n'));
await closeAll();
