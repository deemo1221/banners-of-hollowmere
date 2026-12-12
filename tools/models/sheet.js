// injected helper: window.SHEET(cells,{cw,ch,cols,sc,bg}) -> dataURL
window.SHEET=function(cells,o){const cw=o.cw||260,ch=o.ch||250,cols=o.cols||4,sc=o.sc||1.6,rows=Math.ceil(cells.length/cols),lab=o.lab===false?0:34;
 const cv=document.createElement('canvas');cv.width=cw*cols;cv.height=ch*rows;const c=cv.getContext('2d');c.fillStyle=o.bg2||'#4f8a3c';c.fillRect(0,0,cv.width,cv.height);const G0s=g;
 cells.forEach((cell,i)=>{const cx=(i%cols)*cw,cy=Math.floor(i/cols)*ch;
  c.setTransform(1,0,0,1,0,0);c.fillStyle=((i%cols)+Math.floor(i/cols))%2?(o.bg2||'#4f8a3c'):(o.bg||'#548f40');c.fillRect(cx,cy,cw,ch);
  g=c;c.save();c.beginPath();c.rect(cx,cy,cw,ch-lab);c.clip();c.translate(cx+cw/2,cy+(ch-lab)*(cell.ay||.68));c.scale(sc*(cell.sc||1),sc*(cell.sc||1));
  c.lineCap='round';c.lineJoin='round';try{cell.draw()}catch(e){console.log('cell err',cell.label,e)}c.restore();g=G0s;
  if(lab){c.setTransform(1,0,0,1,0,0);c.fillStyle='#000000b0';c.fillRect(cx,cy+ch-lab,cw,lab);c.fillStyle='#f4ecd8';c.textAlign='center';c.font='bold 14px sans-serif';c.fillText(cell.label||'',cx+cw/2,cy+ch-lab+(cell.sub?15:21));if(cell.sub){c.font='11px sans-serif';c.fillStyle='#c8bca0';c.fillText(cell.sub,cx+cw/2,cy+ch-lab+29)}}});
 g=G0s;return cv.toDataURL('image/png')};
