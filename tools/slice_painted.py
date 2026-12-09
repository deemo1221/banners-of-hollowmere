import numpy as np, sys, json
from PIL import Image
U='/mnt/user-data/uploads/'
def dil(m):
    o=m.copy();o[1:]|=m[:-1];o[:-1]|=m[1:];o[:,1:]|=m[:,:-1];o[:,:-1]|=m[:,1:];return o
def key(cell,vivid=False):
    a=cell.astype(float);H,W,_=a.shape;r,g,b=a[...,0],a[...,1],a[...,2]
    border=np.concatenate([a[0],a[-1],a[:,0],a[:,-1]]);ref=np.median(border,0)
    d=np.sqrt(((a-ref)**2).sum(-1))
    lum=.3*r+.59*g+.11*b;rl=.3*ref[0]+.59*ref[1]+.11*ref[2]
    gg=np.maximum(g,1);rr=r/gg;bb=b/gg;rr0=ref[0]/ref[1];bb0=ref[2]/ref[1]
    hue=(np.abs(rr-rr0)<.13)&(np.abs(bb-bb0)<.13)&(g>r)&(g>b)
    kk=(a*ref).sum(-1)/(ref*ref).sum();res=np.sqrt(((a-kk[...,None]*ref)**2).sum(-1))
    bar=dil(lum<52)
    if vivid:VV=(g>r*1.45)&(g>b*1.5)&(g>110)
    cand=((d<22)&~bar)|((res<10)&(kk>=1.0)&(kk<1.45)&(np.abs(rr-rr0)<.08)&(np.abs(bb-bb0)<.08)&~bar)|((res<8)&(kk>.5)&(kk<1.05)&(np.abs(rr-rr0)<.07)&(np.abs(bb-bb0)<.06))
    if vivid:cand=cand|VV
    m=np.zeros_like(cand);m[0]=cand[0];m[-1]=cand[-1];m[:,0]=cand[:,0];m[:,-1]=cand[:,-1]
    while True:
        n=dil(m)&cand
        if (n==m).all():break
        m=n
    alpha=np.full((H,W),255.0)
    bgm=m&(d<22);sh=m&~bgm
    if vivid:bgm=bgm|(m&VV)
    alpha[bgm]=0
    enc=(d<12)&~m
    alpha[enc]=0
    sa=np.clip((rl-lum)/rl*1.7,0,.75)*255
    alpha[sh]=sa[sh]
    out=np.zeros((H,W,4));out[...,:3]=a;out[...,3]=alpha
    out[sh,:3]=0
    # despill ring next to background
    ring=dil(m)&~m
    soft=ring&(d<40);alpha[soft]=np.minimum(alpha[soft],(d[soft]-14)/26*255)
    gs=np.maximum(r,b)*1.08
    out[ring,1]=np.minimum(out[ring,1],gs[ring])
    return out.astype(np.uint8)
def cut(fname,cols,rows,names,lab=True,pad=2,vivid=False):
    im=np.array(Image.open(U+fname).convert('RGB'));H,W,_=im.shape;ch=H/rows;cw=W/cols;res={}
    k=0
    for ri in range(rows):
        for ci in range(cols):
            if k>=len(names):break
            n=names[k];k+=1
            if not n: continue
            y0,y1,x0,x1=int(ri*ch)+pad,int((ri+1)*ch)-pad,int(ci*cw)+pad,int((ci+1)*cw)-pad
            c=im[y0:y1,x0:x1]
            if lab:
                L=c.astype(float).mean(2);rm=(L<60).mean(1);ed=(L[:,:6].mean(1)<70)&(L[:,-6:].mean(1)<70);dark=np.where((rm>.5)&ed)[0]
                dark=dark[dark>len(rm)*.5]
                if len(dark):c=c[:dark.min()-1]
                rm=(c.astype(float).mean(2)<60).mean(1);top=np.where(rm[:24]>.5)[0]
                if len(top):c=c[top.max()+2:]
            o=key(c,vivid);al=o[...,3]>40
            ys=np.where(al.sum(1)>1)[0];xs=np.where(al.sum(0)>1)[0]
            if len(ys)==0:print('empty',n);continue
            o=o[max(0,ys[0]-1):ys[-1]+2,max(0,xs[0]-1):xs[-1]+2]
            res[n]=Image.fromarray(o,'RGBA')
    return res
