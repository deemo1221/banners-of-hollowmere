import sys,io,base64,json,cv2,numpy as np;sys.path.insert(0,'/tmp/art');from slice import *
MT='cutter slinger hexer brute sharpeye elder chief hulk titan wraith revenant rat plague ratking roach slime bonearcher ghoul bone troll giant wisp specter imp caller fiend brood spinner hunter mother knight'.split()
H=['sword','hex','path','tide','star','stone','grove','grave','deep','void','thief','pallid','friar']
G=[h for h in H if h!='thief']
bn=['keep1','keep2','keep3','hall','spire','thief','lodge','tidetemple','observatory','earthhall','grove','ossuary','drowned','voidspire','pallid','friary','market1','market2','market3','smithy1','smithy2','smithy3','magic1','magic2','magic3','shrine','tower','towerA','house']
FB=['keep','hall','lodge','spire','market','smithy','magic','tower','shrine','house']
LR=['ghut','gtower','gtotem','warren1','warren2','warren3','warren4','warren5','mire','cairn','den','spire','rift','nest','grate','hgrave','grave']
sets=[('h_',cut('efa86eba-heroes.png',4,13,[h+s for h in H for s in('_base','_atk','_s1','_s2')]),96),
 ('m_',cut('fb27d96f-monsters.png',4,16,[m+s for m in MT for s in('','_atk')]),112),
 ('b_',cut('26423fc1-buildings.png',4,8,bn),190),
 ('b_',cut('6eb9ee21-faith-buildings.png',4,10,[b+'_'+f for b in FB for f in ('none','star','earth','old')]),190),
 ('p_',cut('563a6e1f-minions.png',3,3,['wolf','direwolf','treant','skel','skelarch','boneknight','bear','direbear','panther'],vivid=True),112),
 ('h_',cut('0851b0a6-gear.png',4,12,[h+'_g'+str(i) for h in G for i in range(4)]),96),
 ('h_',cut('c3b6e12e-mutations.png',4,12,[h+'_m'+str(i) for h in G for i in range(4)]),96),
 ('l_',cut('8132b88d-lairs.png',4,5,LR),210)]
out={};tot=0;meta={}
SR=cv2.dnn_superres.DnnSuperResImpl_create();SR.readModel('/tmp/sr/EDSR_x4.pb');SR.setModel('edsr',4)
def sr2(im,s):
  a=np.array(im);rgb=cv2.cvtColor(a[...,:3],cv2.COLOR_RGB2BGR);up=cv2.cvtColor(SR.upsample(rgb),cv2.COLOR_BGR2RGB)
  al=cv2.resize(a[...,3],(up.shape[1],up.shape[0]),interpolation=cv2.INTER_CUBIC)
  W,H=round(im.width*s*2),round(im.height*s*2);o=cv2.resize(np.dstack([up,al]),(W,H),interpolation=cv2.INTER_AREA)
  return Image.fromarray(o,'RGBA')
import statistics
for si,(pre,d,mx) in enumerate(sets):
  hero=pre=='h_'
  if hero:
    bh=[im.height for n,im in d.items() if n.endswith(('_base','_g0','_m0'))];hs=88/statistics.median(bh)
  for n,im in d.items():
    if n.endswith('_none') and pre=='b_':continue
    if hero:s=hs
    elif pre=='m_' and n.endswith('_atk'):s=min(1,mx/max(d[n[:-4]].size))
    else:s=mx/max(im.size)
    if pre in('b_','l_'):im=sr2(im,min(1,s))
    elif s<1:im=im.resize((max(1,round(im.width*s)),max(1,round(im.height*s))),Image.LANCZOS)
    b=io.BytesIO();im.save(b,'WEBP',quality=80,method=6);u='data:image/webp;base64,'+base64.b64encode(b.getvalue()).decode()
    out[pre+n]=u;tot+=len(u)
    im.save('/tmp/art/out/'+pre+n+'.png')
json.dump(out,open('/tmp/art/spr.json','w'))
print(len(out),tot//1024,'KB')
