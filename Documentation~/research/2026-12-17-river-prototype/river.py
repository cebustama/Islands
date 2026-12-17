# Prototype of step 2, the inside of the river, painted over today's Ground picture. Not NoiseLab code.
import numpy as np, sys
from scipy.spatial import cKDTree
from scipy import ndimage as ndi
from PIL import Image
KM=90/8*111.2; N=512
P=dict(a=5.0, c=0.27, f=0.39, A=3.0, low=0.35, lag=1.5, riffle=0.6, bars=0.5, every=6.0, wnoise=0.12, levee=0.35, leveeL=1.5)
def load(f):
    R=[];cur=None;head=None
    for line in open(f):
        p=line.split()
        if p[0]=="origin": head=dict(ox=float(p[1]),oy=float(p[2]),z=float(p[4]),frm=float(p[6]),steps=int(p[8]))
        elif p[0]=="reach": cur=dict(x0=int(p[1]),y0=int(p[2]),shift=float(p[3])); R.append(cur)
        else: cur[p[0]]=np.array([float(v) for v in p[1:]])
    return head,R
def catmull(x,y,sub=16):
    P0=np.c_[x,y]; Pm=np.vstack([2*P0[0]-P0[1],P0,2*P0[-1]-P0[-2]])
    t=np.linspace(0,1,sub,endpoint=False)[:,None]; out=[]
    for i in range(len(P0)-1):
        a,b,c,d=Pm[i],Pm[i+1],Pm[i+2],Pm[i+3]
        out.append(0.5*((2*b)+(-a+c)*t+(2*a-5*b+4*c-d)*t*t+(-a+3*b-3*c+d)*t**3))
    return np.vstack(out+[P0[-1:]])
def hash1(k,seed=7):
    k=(k.astype(np.int64)*0x9E3779B1 ^ seed)&0xFFFFFFFF; k^=k>>15; k=(k*0x2C1B3C6D)&0xFFFFFFFF; k^=k>>12; k=(k*0x297A2D39)&0xFFFFFFFF; k^=k>>15
    return k/4294967295.0*2-1
def noise1(s,seed=7):
    i=np.floor(s); t=s-i; u=t*t*(3-2*t); return hash1(i,seed)*(1-u)+hash1(i+1,seed)*u
def run(i,z,prm=P,tag=""):
    h,R=load(f"rd/r{i}_{z}_reaches.txt"); mpp=KM*1000*h['z']/N
    base=np.asarray(Image.open(f"rd/q{i}_{z}.png").convert("RGB")).astype(np.float64)   # top row first
    yy,xx=np.mgrid[0:N,0:N]; X=xx+0.5; Y=N-(yy+0.5)                                     # pixel centres, y up
    img=base.copy(); depth=np.full((N,N),np.nan); info=[]
    tox=lambda r,v:((r['x0']+v)/32+r['shift']-h['ox'])*N/h['z']; toy=lambda r,v:((r['y0']+v)/32-8-h['oy'])*N/h['z']
    wetold=np.zeros((N,N)); marsh=np.zeros((N,N)); pond=np.zeros((N,N)); ridge=np.zeros((N,N)); water=np.zeros((N,N),bool); bar=np.zeros((N,N),bool); lev=np.zeros((N,N))
    for r in R:
        px=tox(r,r['x']); py=toy(r,r['y'])
        if len(px)<4: continue
        q=np.interp(r['u'],np.arange(len(r['water'])),r['water']); W0=prm['a']*np.sqrt(q.max())/mpp
        m=(px>-4*W0-N*0)&(px<N+4*W0)&(py>-4*W0)&(py<N+4*W0)
        if m.sum()<2: continue
        k0=max(0,np.argmax(m)-6); k1=min(len(px),len(m)-np.argmax(m[::-1])+6)
        sx,sy,sq=px[k0:k1],py[k0:k1],q[k0:k1]
        # curvature at the points (turn over length), smoothed once, per pixel; then along the smooth curve
        d=np.c_[np.diff(sx),np.diff(sy)]; L=np.hypot(d[:,0],d[:,1]); ang=np.arctan2(d[:,1],d[:,0]); turn=np.diff(ang); turn=(turn+np.pi)%(2*np.pi)-np.pi
        C=np.r_[0,turn/(0.5*(L[1:]+L[:-1])),0]; C=np.convolve(np.r_[C[0],C,C[-1]],[.25,.5,.25],"valid")
        Wp=prm['a']*np.sqrt(sq)/mpp; Ce_=C.copy()
        for j in range(1,len(C)): k=np.exp(-L[j-1]/(prm['lag']*Wp[j])) if prm['lag']>0 else 0.0; Ce_[j]=k*Ce_[j-1]+(1-k)*C[j]
        C=Ce_
        sub=16; D=catmull(sx,sy,sub); tt=np.arange(len(D))/sub
        Cd=np.interp(tt,np.arange(len(C)),C); Qd=np.interp(tt,np.arange(len(sq)),sq)
        sd=np.r_[0,np.cumsum(np.hypot(np.diff(D[:,0]),np.diff(D[:,1])))]+ (k0*np.median(L))    # pixels along the river
        tan=np.gradient(D,axis=0); tan/=np.hypot(tan[:,0],tan[:,1])[:,None]
        dist,idx=cKDTree(D).query(np.c_[X.ravel(),Y.ravel()]); idx=idx.reshape(N,N)
        vx=X-D[idx,0]; vy=Y-D[idx,1]; n=(tan[idx,0]*vy-tan[idx,1]*vx)*mpp                    # metres to the left of the flow
        Q=Qd[idx]; Cm=Cd[idx]/mpp; s=sd[idx]*mpp
        W=prm['a']*np.sqrt(Q); H=prm['c']*Q**prm['f']
        straight=1-np.clip(np.abs(Cm)*W/0.25,0,1)                                             # 1 where the river runs straight
        ph=2*np.pi*s/(prm['every']*W)
        Wn=W*(1+prm['wnoise']*noise1(s/(2*W))+0.10*straight*np.cos(ph))                       # wider at the riffles
        Ce=Cm+prm['bars']/W*np.sin(ph/2)*straight                                             # alternate bars where it runs straight
        nu=np.clip(2*n/Wn,-1,1); shape=1.25*(1-nu**4)
        dep=np.clip(H*shape*np.clip(1-prm['A']*Ce*n,0,2)*(1-(1-prm['riffle'])*straight*(0.5+0.5*np.cos(ph))),0,2*H)-prm['low']*H
        inside=np.abs(n)<0.5*Wn
        dep=np.where(inside,dep,np.nan); 
        newer=inside&(np.isnan(depth)|(np.nan_to_num(dep,nan=-9)>np.nan_to_num(depth,nan=-9))); depth=np.where(newer,dep,depth)
        out=np.abs(n)-0.5*Wn; outer=np.clip(1+2.0*np.sign(-Cm*n)*np.clip(np.abs(Cm)*W,0,0.5),0.3,2)   # taller on the outside of a bend
        lev=np.maximum(lev,np.where(out>0,prm['levee']*H*outer*np.exp(-out/(prm['leveeL']*W)),0))
        # scroll bars: stripes on the inside of the bends, as far as the oldest course goes
        info.append((W.max(),H.max(),np.abs(Cd).max()/mpp))
        ends=r['oldEnd'].astype(int); ox_,oy_=tox(r,r['oldX']),toy(r,r['oldY']); swept=np.full((N,N),1e9)
        for k in range(len(ends)):
            a=ends[k-1] if k>0 else 0; b=ends[k]
            if b-a<4: continue
            mm=(ox_[a:b]>-2*W0)&(ox_[a:b]<N+2*W0)&(oy_[a:b]>-2*W0)&(oy_[a:b]<N+2*W0)
            if mm.sum()<2: continue
            lo=a+max(0,np.argmax(mm)-4); hi=a+min(b-a,len(mm)-np.argmax(mm[::-1])+4)
            Dk=catmull(ox_[lo:hi],oy_[lo:hi],8); dk,_=cKDTree(Dk).query(np.c_[X.ravel(),Y.ravel()]); dk=dk.reshape(N,N)*mpp
            age=1-(k+1)/len(ends)                                                             # 0 = the newest
            sw=np.clip((0.3*W0*mpp-dk)/(3*mpp)+0.5,0,1)                                               # the swale an old course leaves: narrower than the river
            marsh=np.maximum(marsh,sw*(0.85-0.45*age)); swept=np.minimum(swept,dk)
        pass
        le=r['loopEnd'].astype(int); lx,ly=tox(r,r['loopX']),toy(r,r['loopY'])
        for k in range(len(le)):
            a=le[k-1] if k>0 else 0; b=le[k]; plug=min(5,(b-a)//4)
            if b-a-2*plug<3: continue
            Dk=catmull(lx[a+plug:b-plug],ly[a+plug:b-plug],8)
            if Dk[:,0].max()<-W0 or Dk[:,0].min()>N+W0 or Dk[:,1].max()<-W0 or Dk[:,1].min()>N+W0: continue
            dk,_=cKDTree(Dk).query(np.c_[X.ravel(),Y.ravel()]); dk=dk.reshape(N,N)*mpp; age=(h['steps']-r['loopStep'][k])/110.0
            pond=np.maximum(pond,np.clip((0.38*W0*mpp-dk)/(2*mpp),0,1)*(1.0 if age<1 else 0.0)); marsh=np.maximum(marsh,np.clip(1-dk/(0.5*W0*mpp),0,1)*(0.9 if age>=1 else 0.5))
    # paint
    DEEP=np.array([0x1E,0x46,0x7C],float); SHAL=np.array([0x6C,0xAE,0xD2],float); SAND=np.array([0xE2,0xD0,0x96],float); MARSH=np.array([0x46,0x60,0x4E],float); MUD=np.array([0x7A,0x62,0x48],float); LEV=np.array([0xB8,0xC8,0x78],float)
    oldwater=(np.abs(base-np.array([0x26,0x54,0x8C])).sum(2)<40)|(np.abs(base-np.array([0x56,0x96,0xC4])).sum(2)<40)
    land=~oldwater
    img=np.where(oldwater[...,None],MUD,img)                                                  # what the old brush called water and is not any more
    w=(lev/np.nanmax(lev) if lev.max()>0 else lev)[...,None]; img=img*(1-0.35*w*land[...,None])+LEV*0.35*w*land[...,None]
    img=img*(1+0.10*(ridge[...,None]-0.5)*2*land[...,None]*(ridge[...,None]>0))
    mm=(marsh*land)[...,None]; img=img*(1-mm)+MARSH*mm
    pp=(pond*land)[...,None]; img=img*(1-pp)+SHAL*pp
    ins=~np.isnan(depth); wet=ins&(depth>0); dry=ins&(depth<=0)
    t=np.clip(np.nan_to_num(depth)/prm.get('scale',20.0),0,1)[...,None]**0.7
    img=np.where(wet[...,None],SHAL*(1-t)+DEEP*t,img); img=np.where(dry[...,None],SAND*(1+0.04*np.sin(xx*0.9+yy*0.7))[...,None],img)
    Image.fromarray(np.clip(img,0,255).astype(np.uint8)).save(f"river_{i}_{z}{tag}.png")
    dd=depth[wet]
    print(f"win {i} z {z}: {mpp:.1f} m/px; rivers {len(info)} W {max(a for a,_,_ in info):.0f} m H {max(b for _,b,_ in info):.1f} m; water {100*wet.mean():.1f}% bar {100*dry.mean():.1f}% deepest {dd.max() if dd.size else 0:.1f} m, p50 {np.median(dd) if dd.size else 0:.1f}; deep>2m {100*(dd>2).mean() if dd.size else 0:.0f}% of water; min R {1/max(c for *_,c in info):.0f} m")
    return depth
if __name__=="__main__":
    for i in sys.argv[1:]:
        for z in ("0.00390625","0.0009765625"): run(i,z)
