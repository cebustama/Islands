import numpy as np
exec(open("planet.py").read().split('nl=land.sum()')[0])
dist=np.load("dist.npy"); gy,gx=np.gradient(h,9800.0); sl=np.degrees(np.arctan(np.hypot(gx,gy)))
def show(name,k,score,n=4):
    k=k&land; print("##",name,k.sum(),"px")
    ys,xs=np.nonzero(k); o=np.argsort(-score[ys,xs],kind="stable"); seen=[]
    for q in o:
        y,x=ys[q],xs[q]
        if any(abs(y-b)<40 and min(abs(x-a),W-abs(x-a))<40 for a,b in seen): continue
        seen.append((x,y)); print(f"  x={(x+0.5)/128-16-0.5:.3f};y={(y+0.5)/128-8-0.5:.3f} lat {lat[y,x]:.0f} t {t[y,x]:.2f} m {m[y,x]:.2f} h {h[y,x]:.0f} m slope {sl[y,x]:.1f} gy {gy[y,x]*1000:+.0f} m/km sea {dist[y,x]:.0f} km river {c[y,x]:.2f}")
        if len(seen)>=n: break
al=np.abs(lat)
med=(m>=0.28)&(m<0.5)&(t>=0.42)&(t<0.62)&(al>=28)&(al<=42)&(c==0)
show("aspect, mediterranean, steepest",med,sl)
show("fog: dry coast with relief",(m<0.2)&(dist<=30)&(h>=400)&(h<=1000)&(al>=18)&(al<=36)&(c==0),-dist)
show("bog: cool, very wet, flat",(m>=0.75)&(t>=0.27)&(t<0.4)&(c==0),-sl)
show("bog on hills: cool very wet, sloping",(m>=0.8)&(t>=0.27)&(t<0.4)&(c==0),sl,3)
show("bofedal: high dry with a stream",(m<0.2)&(h>3200)&(t<0.35)&(c>0)&(al<32),c)
