import os, numpy as np
from scipy import ndimage as ndi
d="pc"; N=512; W,H=8*N,4*N; THR=-0.482076377
def L(n):
    a=np.zeros((H,W),np.float32)
    for j in range(4):
        for i in range(8): a[j*N:(j+1)*N,i*N:(i+1)*N]=np.fromfile(f"{d}/p{i}_{j}_{n}.bin",dtype=np.float32).reshape(N,N)
    return a
h=(L("h")-THR)*8800; t=L("temp"); m=L("moist"); c=L("cover")
land=h>0; lat=np.repeat((((np.arange(H)+0.5)/128-8)*90/8)[:,None],W,1)
nl=land.sum()
dist=ndi.distance_transform_edt(land)*9.8  # km to sea (no wrap; fine)
print("land px",nl)
P=lambda k: "%.2f%%"%(100*(k&land).sum()/nl)
print("--- fog candidates")
dry=m<0.2
for km in (20,50,100):
    k=land&dry&(dist<=km); print("dry m<0.2 within",km,"km of sea:",P(k), " heights m p10/50/90:",np.round(np.percentile(h[k],[10,50,90])) if k.any() else "")
    k2=k&(h>=200)&(h<=1000); print("   of them at 200-1000 m:",P(k2), "lat |abs| p10/50/90", np.round(np.percentile(np.abs(lat[k2]),[10,50,90])) if k2.any() else "")
k=land&dry&(dist<=50); print("their t p10/50/90:",np.round(np.percentile(t[k],[10,50,90]),2))
print("--- waterlogging candidates")
gy,gx=np.gradient(h,9800.0); sl=np.hypot(gx,gy)
for (a,b) in ((0.6,1.01),(0.75,1.01)):
  for (t0,t1) in ((0.0,0.25),(0.25,0.4),(0.4,0.55)):
    k=land&(m>=a)&(m<b)&(t>=t0)&(t<t1); print(f"m>={a} t {t0}-{t1}:",P(k)," coarse slope deg p50/90:",np.round(np.degrees(np.arctan(np.percentile(sl[k],[50,90]))),2) if k.any() else "")
print("dry m<0.25 & h>3000 (puna):",P((m<0.25)&(h>3000))," t p50:",np.round(np.median(t[land&(m<0.25)&(h>3000)]),2) if (land&(m<0.25)&(h>3000)).any() else "")
print("--- aspect: mediterranean-like m 0.25-0.55, t 0.4-0.65:",P((m>=0.25)&(m<0.55)&(t>=0.4)&(t<0.65)))
k=land&(m>=0.25)&(m<0.55)&(t>=0.4)&(t<0.65); print("  |lat| p10/50/90:",np.round(np.percentile(np.abs(lat[k]),[10,50,90])))
print("land |lat| p10/50/90:",np.round(np.percentile(np.abs(lat[land]),[10,50,90])))
print("m land pct 5/25/50/75/95",np.round(np.percentile(m[land],[5,25,50,75,95]),2)," t",np.round(np.percentile(t[land],[5,25,50,75,95]),2))
np.save("dist.npy",dist.astype(np.float32))
