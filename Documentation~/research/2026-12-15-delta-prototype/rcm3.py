import numpy as np, numba as nb, time, sys
from rcm import load,R,DX,DY,DL,hx
from rcm2 import dist,grad
from PIL import Image
from scipy.ndimage import distance_transform_edt, gaussian_filter, uniform_filter
@nb.njit(cache=True)
def sim(A,cap,wa,ou,w,h,ix,iy,iq,T,P,DX,DY,DL,seed,inertia,gx,gy,theta,beta,rate,ahead,rnd,reachmax):
    np.random.seed(seed); n=w*h; q=np.zeros(n); dep=np.ones(n); born=np.zeros(n,np.bool_)
    Most=3*(w+h); steps=0; stuck=0; ws=np.zeros(8); cq=np.cumsum(iq)/iq.sum(); Q=iq.sum(); wet=.02
    for t in range(T):
        reach=reachmax*((t+1)/T)**.5 if t<T-1 else 1e18; nq=np.zeros(n)
        for p in range(P):
            r=(p+.5)/P; m=0
            while m<len(cq)-1 and cq[m]<r: m+=1
            x=ix[m];y=iy[m]; Fx=gx[y*w+x];Fy=gy[y*w+x]; L=0; over=0
            while L<Most:
                i=y*w+x; L+=1; steps+=1; nq[i]+=1
                if ou[i] or A[i]>reach:
                    over+=1
                    if over>ahead: break
                Gx=inertia*Fx+(1-inertia)*gx[i]; Gy=inertia*Fy+(1-inertia)*gy[i]; g=(Gx*Gx+Gy*Gy)**.5
                if g>0: Gx/=g;Gy/=g
                s=0.0
                for d in range(8):
                    ws[d]=0.0
                    X=x+DX[d];Y=y+DY[d]
                    if X<0 or Y<0 or X>=w or Y>=h: continue
                    k=Y*w+X
                    if not wa[k]: continue
                    dot=(Gx*DX[d]+Gy*DY[d])/DL[d]
                    if dot<=.1: continue
                    ws[d]=(dep[k]*rnd[k])**theta*dot/DL[d]; s+=ws[d]
                if s<=0: stuck+=1; break
                r=np.random.random()*s; e=-1
                for d in range(8):
                    if ws[d]<=0: continue
                    e=d; r-=ws[d]
                    if r<=0: break
                x+=DX[e];y+=DY[e]
                Fx=.6*Fx+.4*DX[e]/DL[e]; Fy=.6*Fy+.4*DY[e]/DL[e]
        for i in range(n):
            if not wa[i]: continue
            q[i]+=(nq[i]/P-q[i])*rate if born[i] else nq[i]/P-q[i]
            if A[i]<=reach and not ou[i]:
                born[i]=True; dep[i]=wet+(q[i])**beta
            else: dep[i]=.3
    return q,dep,steps,stuck
def setup(run_,z,h0=.01):
    fr,wo,inl=load(run_,z); h,w=fr.shape; wa=((fr<0)|(wo!=fr)); ou=(wo<0)&(fr<0)
    yy,xx=np.nonzero(wa); ix=[];iy=[]
    for a in inl: k=np.argmin((xx-a[0])**2+(yy-a[1])**2); ix.append(xx[k]);iy.append(yy[k])
    ix=np.array(ix);iy=np.array(iy); rough=.75+.5*np.random.RandomState(5).rand(w*h); wf=wa.ravel(); s=np.zeros(w*h,bool); s[iy*w+ix]=True
    A=dist(s,wf,w,h,DX,DY,DL,rough); B=dist(ou.ravel(),wf,w,h,DX,DY,DL,rough)
    sm=lambda F:np.where(wf,F,0)
    return dict(fr=fr,wo=wo,inl=inl,w=w,h=h,wa=wf,ou=ou.ravel(),ix=ix,iy=iy,A=A,B=B,a=grad(A,wf,w,h,DX,DY,DL),b=grad(B,wf,w,h,DX,DY,DL))
first=True
def net(s,T=40,P=600,inertia=.5,theta=1.2,beta=.6,rate=.3,ahead=4,mix=.4,seed=1,noise=.5):
    global first
    gx=(1-mix)*s['a'][0]-mix*s['b'][0]; gy=(1-mix)*s['a'][1]-mix*s['b'][1]; g=np.hypot(gx,gy); g[g==0]=1; gx/=g;gy/=g
    n=s['w']*s['h']; rnd=1+noise*(np.random.RandomState(9).rand(n)-.5)*2; inner=s['wa']&~s['ou']&(s['A']<1e8); rm=s['A'][inner].max()
    f=lambda T:sim(s['A'],s['wo'].ravel(),s['wa'],s['ou'],s['w'],s['h'],s['ix'],s['iy'],s['inl'][:,2],T,P,DX,DY,DL,seed,inertia,gx,gy,theta,beta,rate,ahead,rnd,rm)
    if first: f(2); first=False
    t=time.time(); r=f(T); ms=(time.time()-t)*1e3
    return r[0].reshape(s['h'],s['w'])*s['inl'][:,2].sum(),ms,r[2],r[3]
def draw(s,q,scale=2,qf=100,land=None):
    land=(s['wo']>=0) if land is None else land; new=land&(s['fr']<0); c=np.zeros(land.shape+(3,)); d=np.clip(-s['fr']/.04,0,1)[...,None]; c=hx("BFE0E0")*(1-d)+hx("7FA9C4")*d
    c[land]=hx("B9B48A"); c[new]=hx("6FA06A"); a=np.clip(np.log10(np.maximum(q,1e-9)/qf)/2,0,1)[...,None]*.7+.3; a=np.where((q[...,None]>qf)&land[...,None],a,0); c=c+(hx("1F5FD0")-c)*a
    return Image.fromarray(np.clip(c,0,255).astype(np.uint8)[::-1]).resize((land.shape[1]*scale,land.shape[0]*scale),0)
if __name__=='__main__':
    G=setup('a','G'); L=setup('a','L'); out=[]
    for th,be in((1.,.6),(1.6,.6),(2.2,.6)):
        for s in(G,L):
            q,ms,st,stuck=net(s,theta=th,beta=be); print(th,be,f'ms {ms:.0f} steps {st/1e6:.2f}M stuck {stuck}',flush=True); out.append(draw(s,q,1))
    W=G['w']+L['w']; im=Image.new('RGB',(W*3//1,704),'white')
    x=0
    for o in out: im.paste(o,(x,0)); x+=o.size[0]
    im.save('p3.png'); print(im.size)
