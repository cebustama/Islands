import sys,os,glob
from PIL import Image
import numpy as np
s,h=sys.argv[1],sys.argv[2]
for d in sorted(os.listdir(s)):
    if not os.path.isdir(os.path.join(s,d)): continue
    tot=0;big=0;mx=0;rows=set();fr=0
    for f in sorted(glob.glob(os.path.join(s,d,'frame_*.png'))):
        a=np.asarray(Image.open(f).convert('RGB')).astype(int); b=np.asarray(Image.open(os.path.join(h,d,os.path.basename(f))).convert('RGB')).astype(int)
        H=a.shape[0]; W=a.shape[1]; band=H-W
        df=np.abs(a-b).max(axis=2)
        top=df[:band].sum(); bot=df[H-band:].sum()
        body=df[band:] if top>=bot else df[:H-band]
        # which band differs
        tot+=(body>0).sum(); big+=(body>2).sum(); mx=max(mx,body.max()); fr+= (body>2).any()
    print(d,'band',band,'body px differ',tot,'by more than 2:',big,'max',mx,'frames with >2:',fr)
