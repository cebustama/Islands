# find.py "<condition>" [n]   — windows of the planet that meet a condition, from the 32 pictures of pc/ (pixel = 1/128 view = 9.8 km)
# m is the climate alone: beside a large river the soil is watered (Fertile) and the cells read more. For a dry window ask for river==0.
# names: t temperature, m moisture (both as the cells read them, 0-1), h height over the sea, river (share of the pixel that is river, largest within 1 pixel), lat
import sys, os, numpy as np
d=os.path.join(os.path.dirname(os.path.abspath(__file__)),"pc"); N=512; W,H=8*N,4*N; THR=-0.482076377
def L(n):
    a=np.zeros((H,W),np.float32)
    for j in range(4):
        for i in range(8): a[j*N:(j+1)*N,i*N:(i+1)*N]=np.fromfile(f"{d}/p{i}_{j}_{n}.bin",dtype=np.float32).reshape(N,N)
    return a
h=L("h")-THR; t=L("temp"); m=L("moist"); c=L("cover")
river=np.maximum.reduce([np.roll(np.roll(c,a,0),b,1) for a in(-1,0,1) for b in(-1,0,1)])
lat=np.repeat((((np.arange(H)+0.5)/128-8)*90/8)[:,None],W,1); land=h>0
if len(sys.argv)<2:
    for n,a in (("t",t),("m",m),("h",h)): print(n,"land percentiles 5/25/50/75/95:",np.round(np.percentile(a[land],[5,25,50,75,95]),3))
    print("land with river in the pixel: %.1f%%"%(100*(c[land]>0).mean())); sys.exit()
k=land&eval(sys.argv[1]); n=int(sys.argv[2]) if len(sys.argv)>2 else 6
# prefer the middle of a patch: wear the mask away twice
core=k.copy()
for _ in range(2): core&=np.roll(core,1,0)&np.roll(core,-1,0)&np.roll(core,1,1)&np.roll(core,-1,1)
use=core if core.any() else k
ys,xs=np.nonzero(use); print(f"{k.sum()} pixels of {land.sum()} land ({100*k.sum()/land.sum():.2f}%), {use.sum()} well inside")
o=np.argsort(-c[ys,xs],kind="stable"); seen=[]
for q in o:
    y,x=ys[q],xs[q]
    if any(abs(y-b)<64 and min(abs(x-a),W-abs(x-a))<64 for a,b in seen): continue
    seen.append((x,y)); print(f"x={(x+0.5)/128-16-0.5:.3f};y={(y+0.5)/128-8-0.5:.3f}  lat {lat[y,x]:.0f}  t {t[y,x]:.2f} m {m[y,x]:.2f} h {h[y,x]:.3f} river {c[y,x]:.2f}"+("  (river near: its soil may be watered, wetter than m says)" if c[y,x]>0 else ""))
    if len(seen)>=n: break
