import numpy as np, time
import rcm, rcm4
from rcm import hx,DX,DY,DL
from PIL import Image, ImageDraw, ImageFont
from scipy.ndimage import gaussian_filter, distance_transform_edt, zoom, map_coordinates
import sys
# half resolution
_l=rcm.load
def half(run,z):
    fr,wo,inl=_l(run,z); f=lambda a:a.reshape(a.shape[0]//2,2,-1,2).mean((1,3)); i=inl.copy(); i[:,:2]//=2; return f(fr),f(wo),i
def lobes(s,q,amp,seed=3):
    fr,wo=s['FR'],s['WO']; h,w=fr.shape; land=wo>=0; d=np.where(land,distance_transform_edt(land),-distance_transform_edt(~land))
    Q=zoom(q,2,order=0); rim=np.where(land&(d<12)&(fr<0),np.sqrt(np.maximum(Q,0)),0); g=gaussian_filter(rim,5); band=(np.abs(d)<14)*1.
    base=gaussian_filter(g*band,16)/np.maximum(gaussian_filter(band,16),1e-3)
    r=g/np.maximum(base,g.max()*.02); nz=gaussian_filter(np.random.RandomState(seed).randn(h,w),2.5); nz/=nz.std()
    shift=amp*np.tanh(1.2*(r-1))+amp*.25*nz; fan=gaussian_filter(((fr<0)&land)*1.,8)>.04
    n=(fr<0)&fan
    # conserve the area
    lo,hi=-amp*2.,amp*2.; a0=(land&(fr<0)).sum()
    for _ in range(30):
        m=(lo+hi)/2; a=np.where(n,d+shift+m>0,land); 
        if (a&(fr<0)).sum()<a0: lo=m
        else: hi=m
    return np.where(n,d+shift+m,np.where(land,50,-50.))
def setup(run,z):
    rcm4.load=half; s=rcm4.setup(run,z); s['FR'],s['WO'],_=_l(run,z); return s
def edges(s,q):
    # share of each cell's water by direction, from the neighbour's traffic
    return None
def curves(img,s,q,box,px,qf,K):
    # box in half cells x0,y0,size ; each cell sends its water down to its one or two busiest lower neighbours
    h,w=s['h'],s['w']; phi=s['phi'].reshape(h,w); wa=s['wa'].reshape(h,w); rng=np.random.RandomState(4); jx=rng.rand(h,w)*.6-.3; jy=rng.rand(h,w)*.6-.3
    x0,y0,n=box; sc=px/n; dr=ImageDraw.Draw(img); order=np.argsort(-phi.ravel()); F=np.zeros(h*w); E=[]
    for x,y,f in zip(s['ix'],s['iy'],s['inl'][:,2]): F[y*w+x]+=f
    # arms: from the sea up, each arm follows the crest of the traffic; arms nearer than 4 cells join
    G=gaussian_filter(q,1.3); ou=s['ou'].reshape(h,w); used=np.zeros((h,w),int); inl=set(int(y*w+x) for x,y in zip(s['ix'],s['iy']))
    rank=s['rank'].reshape(h,w); from scipy.ndimage import maximum_filter
    co=maximum_filter(ou.astype(np.uint8),3).astype(bool)&~ou&wa; ends=np.nonzero(co&(maximum_filter(np.where(co,G,0),7)==G)&(G>qf*.3))
    paths=[]
    for y,x in sorted(zip(*ends),key=lambda p:-G[p]):
        p=[(y,x)]; ok=False
        while len(p)<3000:
            y,x=p[-1]
            if y*w+x in inl: ok=True; break
            if used[y,x]: ok=True; break
            c=[(G[y+DY[d],x+DX[d]]*(1+.5*((len(p)>1) and (y-p[-2][0])*DY[d]+(x-p[-2][1])*DX[d]>0)),y+DY[d],x+DX[d]) for d in range(8) if 0<=y+DY[d]<h and 0<=x+DX[d]<w and wa[y+DY[d],x+DX[d]] and phi[y+DY[d],x+DX[d]]>phi[y,x]]
            if not c: ok=True; break
            v=max(c); p.append((v[1],v[2]))
            near=used[max(0,v[1]-1):v[1]+2,max(0,v[2]-1):v[2]+2]
            if near.any() and not used[v[1],v[2]]:
                yy,xx=np.nonzero(near); p.append((max(0,v[1]-1)+yy[0],max(0,v[2]-1)+xx[0])); ok=True; break
        if ok: paths.append(p); 
        for c in p: used[c]=1
    for p in paths:
        y,x=p[0]; f0=q[max(0,y-3):y+4,max(0,x-3):x+4].sum()/7
        for (a1,b1),(a0,b0) in zip(p[:-1],p[1:]):
            E.append((a0*w+b0,a1*w+b1,max(qf,f0))); 
    nxt={}
    for i,k,f in E: nxt.setdefault(i,[]).append((k,f))
    P=lambda i:((i%w+.5+jx.flat[i]-x0)*sc,px-(i//w+.5+jy.flat[i]-y0)*sc)
    for i,k,f in E:
        a=P(i);b=P(k)
        if not(-50<a[0]<px+50 and -50<a[1]<px+50): continue
        W=max(1.3,5*np.sqrt(f)/1000/(39.08/8)*sc, .9*np.log10(f/qf+1)*px/512*1.5); m=((a[0]+b[0])/2,(a[1]+b[1])/2); e=nxt.get(k,[])
        ends=[((b[0]+P(j)[0])/2,(b[1]+P(j)[1])/2) for j,_ in e] or [b]
        for c in ends:
            pts=[((1-t)**2*m[0]+2*t*(1-t)*b[0]+t*t*c[0],(1-t)**2*m[1]+2*t*(1-t)*b[1]+t*t*c[1]) for t in np.linspace(0,1,9)]
            for p in pts: dr.ellipse((p[0]-W/2,p[1]-W/2,p[0]+W/2,p[1]+W/2),fill=(47,134,216))
    return len(E)
def base(s,ld,box,px):
    x0,y0,n=box; g=(np.arange(px)+.5)/px*n*2; yy,xx=np.meshgrid(2*y0+g-.5,2*x0+g-.5,indexing='ij'); rd=lambda a:map_coordinates(a.astype(float),[yy,xx],order=1,mode='nearest')
    L=rd(ld); fr=rd(s['FR']); wo=rd(s['WO']); land=L>0; c=np.zeros((px,px,3)); d=np.clip(-fr/.04,0,1)[...,None]; c=hx("B4DCE0")*(1-d)+hx("7FA9C4")*d
    c[land]=hx("3C7A52"); hi=np.clip(fr/.25,0,1)[...,None]; lc=hx("3C7A52")*(1-hi)+hx("B9A878")*hi; c[land]=lc[land]; new=land&(fr<0); c[new]=hx("5E9E6B")
    return Image.fromarray(np.clip(c,0,255).astype(np.uint8)[::-1])
if __name__=='__main__':
    s=setup('a','L'); f=ImageFont.truetype('arial.ttf',20)
    for P,T in((600,40),(400,30)):
        for th in(2.0,):
            q,ms,st,_=rcm4.net(s,theta=th,blur=.5,P=P,T=T); print(P,T,'ms',round(ms),st/1e6,flush=True)
    res=[]
    for th in(1.6,2.0,2.5):
        q,ms,st,_=rcm4.net(s,theta=th,blur=.5); ld=lobes(s,q,9 if th<2.4 else 3); n0=((s['WO']>=0)&(s['FR']<0)).sum(); print(th,round(ms),'land',((ld>0)&(s['FR']<0)).sum()/n0)
        whole=base(s,ld,(20,20,256),640); k=curves(whole,s,q,(20,20,256),640,100,.35); print('edges',k); res.append((th,q,ld,whole))
    im=Image.new('RGB',(1920,640)); [im.paste(r[3],(i*640,0)) for i,r in enumerate(res)]; im.save('p6.png')
