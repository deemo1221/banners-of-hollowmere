// Drawing speed. Most of a frame went on three full-screen layers: the painted ground and the fog of war, both scaled up
// with high-quality smoothing every frame, and the night overlay, painted at full device resolution every frame.
// The structural tests pin down what each frame may redo; the benchmark compares this copy with main on the same machine.
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import { prep, open, closeAll, gameAtRef, ROOT } from './harness.mjs';

const FILE = prep(process.env.GAME_FILE || `${ROOT}/index.html`, 'perf');
after(closeAll);

/* A vale game 8 minutes in: 4 halls, 12 heroes, the camera on the Keep. */
const SETUP = `window.FORCE_LV='vale';newGame();$('intro').hidden=true;const k=keep();
 ['hall','lodge','thief','spire'].forEach((t,i)=>{const a=i*1.57+.6;mkBld(t,k.x+Math.cos(a)*170,k.y+Math.sin(a)*170,true)});
 const halls=S.bld.filter(b=>b.T.hero);for(let i=0;i<12;i++)mkHero(halls[i%4].T.hero,halls[i%4]);
 for(let i=0;i<8*60*20;i++){update(.05);if(S.over)break}
 S.cam.z=ARG&&ARG.z||1;centerOn(k.x,k.y);`;

/* counts drawImage calls (on any canvas) that draw from the ground or the fog */
const COUNT = `const n={ground:0,fog:0};const di=CanvasRenderingContext2D.prototype.drawImage;
 CanvasRenderingContext2D.prototype.drawImage=function(im,...a){if(im===groundC)n.ground++;if(im===fogC)n.fog++;return di.call(this,im,...a)};
 const done=()=>{CanvasRenderingContext2D.prototype.drawImage=di;return n};`;

test('a still camera does not rescale the ground or the fog every frame', async () => {
  const page = await open(FILE);
  const n = await page.game(`${SETUP}draw();${COUNT}for(let i=0;i<10;i++)draw();return done()`);
  assert.ok(n.ground <= 1, `ground scaled ${n.ground} times in 10 still frames`);
  assert.ok(n.fog <= 1, `fog scaled ${n.fog} times in 10 still frames`);
  await page.close();
});

test('the ground and fog are drawn again when the camera moves or the fog changes', async () => {
  const page = await open(FILE);
  const n = await page.game(`${SETUP}draw();${COUNT}S.cam.x+=37;draw();const a={...n};
   reveal(keep().x+900,keep().y,4);draw();return {move:a,fog:done()}`);
  assert.equal(n.move.ground, 1, 'ground redrawn after a pan');
  assert.equal(n.move.fog, 1, 'fog redrawn after a pan');
  assert.equal(n.fog.fog - n.move.fog, 1, 'fog redrawn when fog changes');
  await page.close();
});

/* pixels of the main canvas as drawn, and as drawn with every layer cache thrown away first. Units and effects are
   cleared first: they keep a little state between frames, so two draws of them never match exactly */
const SAME = `S.mon=[];S.her=[];S.town=[];S.cols=[];S.fx=[];S.fl=[];S.proj=[];const px=()=>g.getImageData(0,0,cv.width,cv.height).data;
 const cmp=()=>{__seed(7);draw();const a=px();if(typeof dropLayerCaches==='function')dropLayerCaches();__seed(7);draw();const b=px();let bad=0,max=0;
  for(let i=0;i<a.length;i++){const d=Math.abs(a[i]-b[i]);if(d>max)max=d;if(d>8)bad++}return {bad,max}};`;

test('cached layers look the same as freshly drawn ones, also after new roads are laid', async () => {
  const page = await open(FILE);
  const r = await page.game(`${SETUP}${SAME}draw();draw();const still=cmp();
   const h=mkBld('house',k.x+260,k.y+140,true);h.done=true;townRoads();draw();const roads=cmp();
   S.cam.x+=53;S.cam.y-=21;draw();const pan=cmp();return {still,roads,pan}`);
  for (const [k, v] of Object.entries(r)) assert.ok(v.bad < 50, `${k}: ${v.bad} channel values differ by more than 8 (max ${v.max})`);
  await page.close();
});

test('the night overlay is painted at no more than half the screen resolution', async () => {
  const page = await open(FILE, { dpr: 2 });
  const r = await page.game(`${SETUP}S.nightK=1;draw();
   const ws=Object.values(drawNight.c||{}).map(c=>c.width);return {cv:cv.width,ws}`);
  assert.ok(r.ws.length > 0, 'night overlay drawn');
  for (const w of r.ws) assert.ok(w <= r.cv / 2, `night overlay ${w} px wide on a ${r.cv} px canvas`);
  await page.close();
});

/* Benchmark against main. Frame time (update + draw, flushed) for a still camera, day and night, at 1x and 2x pixel density. */
const BENCH = `${SETUP}if(ARG.night)S.nightK=1;const fl=()=>g.getImageData(0,0,1,1);for(let i=0;i<5;i++){draw();fl()}
 const t=[];for(let r=0;r<5;r++){const a=performance.now();for(let i=0;i<8;i++){update(.016);if(ARG.night)S.nightK=1;draw()}fl();t.push((performance.now()-a)/8)}
 t.sort((a,b)=>a-b);return t[2]`;
const MAIN = gameAtRef(process.env.BASE_REF);
for (const [label, dpr, night] of [['day, 1x', 1, 0], ['day, 2x', 2, 0], ['night, 2x', 2, 1]]) {
  test(`frames are at least 25% faster than main (${label})`, { skip: !MAIN && 'main not found in git' }, async () => {
    const base = await open(prep(MAIN, 'perf-main'), { dpr });
    const mine = await open(FILE, { dpr });
    const tb = await base.game(BENCH, { night }), tm = await mine.game(BENCH, { night });
    await base.close(); await mine.close();
    console.log(`# ${label}: main ${tb.toFixed(1)} ms, this ${tm.toFixed(1)} ms per frame`);
    assert.ok(tm <= tb * 0.75, `main ${tb.toFixed(1)} ms, this ${tm.toFixed(1)} ms per frame`);
  });
}

/* Panning: every frame has a new view, so the caches can't help; they must not cost extra either */
const PAN = `${SETUP}const fl=()=>g.getImageData(0,0,1,1);for(let i=0;i<5;i++){draw();fl()}
 const t=[];for(let r=0;r<5;r++){const a=performance.now();for(let i=0;i<8;i++){update(.016);S.cam.x+=3;draw()}fl();t.push((performance.now()-a)/8)}
 t.sort((a,b)=>a-b);return t[2]`;
test('panning frames are no slower than main (2x)', { skip: !MAIN && 'main not found in git' }, async () => {
  const base = await open(prep(MAIN, 'pan-main'), { dpr: 2 });
  const mine = await open(FILE, { dpr: 2 });
  const tb = await base.game(PAN), tm = await mine.game(PAN);
  await base.close(); await mine.close();
  console.log(`# panning, 2x: main ${tb.toFixed(1)} ms, this ${tm.toFixed(1)} ms per frame`);
  assert.ok(tm <= tb * 1.1, `main ${tb.toFixed(1)} ms, this ${tm.toFixed(1)} ms per frame`);
});
