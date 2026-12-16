import numpy as np, numba as nb, time, sys
from rcm import load,draw,prep,R,DX,DY,DL,hx
from PIL import Image
@nb.njit(cache=True)
def dist(src,wa,w,h,DX,DY,DL,rough):
    D=np.full(w*h,1e9)
    for i in range(w*h):
        if src[i]: D[i]=0
    ch=True
    while ch:
        ch=False
        for s in range(4):
            for yy in range(h):
                y=yy if s&1 else h-1-yy
                for xx in range(w):
                    x=xx if s&2 else w-1-xx
                    i=y*w+x
                    if not wa[i]: continue
                    b=D[i]
                    for d in range(8):
                        X=x+DX[d];Y=y+DY[d]
                        if X<0 or Y<0 or X>=w or Y>=h: continue
                        v=D[Y*w+X]+DL[d]*rough[i]
                        if v<b-1e-9: b=v
                    if b<D[i]: D[i]=b; ch=True
    return D
@nb.njit(cache=True)
def grad(P,wa,w,h,DX,DY,DL):
    gx=np.zeros(w*h);gy=np.zeros(w*h)
    for y in range(h):
        for x in range(w):
            i=y*w+x
            if not wa[i] or P[i]>1e8: continue
            for d in range(8):
                X=x+DX[d];Y=y+DY[d]
                if X<0 or Y<0 or X>=w or Y>=h: continue
                k=Y*w+X
                if not wa[k] or P[k]>1e8: continue
                s=(P[k]-P[i])/DL[d]/DL[d]; gx[i]+=s*DX[d]; gy[i]+=s*DY[d]
            n=(gx[i]**2+gy[i]**2)**.5
            if n>0: gx[i]/=n; gy[i]/=n
    return gx,gy
@nb.njit(cache=True)
def sim(eta0,cap,wa,ou,w,h,ix,iy,iq,iw,isd,T,P,PS,mass,DX,DY,DL,seed,fsand,inertia,gx,gy,theta,Ud,Ue,Us,late):
    np.random.seed(seed); n=w*h; eta=eta0.copy(); stage=np.maximum(0.0,cap); q=np.zeros(n); qav=np.zeros(n)
    Most=3*(w+h); steps=0; laid=0.0; lost=0.0; stuck=0
    cq=np.cumsum(iq)/iq.sum(); cs=np.cumsum(isd)/isd.sum(); ws=np.zeros(8)
    for t in range(T):
        nq=np.zeros(n); qs=np.zeros(n)
        tot=P+PS if t<T-late else P; vp0=mass/((T-late)*PS)
        if t==0:pass
        for p in range(tot):
            water=p<P
            if p==P:
                b=0.3 if t else 1.0
                for i in range(n): q[i]=(1-b)*q[i]+b*nq[i]
            sand=not water and (p-P)<fsand*PS
            r=(p+.5)/P if water else np.random.random()
            c=cq if water else cs; m=0
            while m<len(c)-1 and c[m]<r: m+=1
            x=ix[m];y=iy[m]; ang=np.random.random()*0; Fx=gx[y*w+x];Fy=gy[y*w+x]; qp=iw[m]/max(1.0,P*iq[m]/iq.sum()); vp=vp0; L=0; over=0
            th=theta if water else (theta*1.5 if sand else theta*.7)
            while L<Most:
                i=y*w+x; L+=1; steps+=1
                if water: nq[i]+=qp
                else:
                    dep=max(0.0,stage[i]-eta[i]); U=min(4.0,q[i]/max(.05,dep)); dz=0.0
                    if sand:
                        qs[i]+=vp
                        if U<Us: dz=min(vp*.5,.25*dep)
                        elif U>Ue: dz=-min(.2*max(dep,.2),vp0*(U/Ue-1))
                    else:
                        if U<Ud: dz=min(vp*(1-(U/Ud)**3)*.5,.25*dep+.01)
                        elif U>1.3*Ue: dz=-min(.2*max(dep,.2),vp0*(U/Ue-1))
                    if dz>0: dz=min(dz,max(0.0,cap[i]-eta[i]))
                    elif ou[i]: dz=0.0
                    eta[i]+=dz; vp-=dz; laid+=dz
                    if vp<.02*vp0: break
                if ou[i]:
                    over+=1
                    if over>(1 if water else 6): break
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
                    if dot<=.05: continue
                    ws[d]=(max(.02,min(stage[k]-eta[k],3.0)))**th*dot/DL[d]; s+=ws[d]
                if s<=0: 
                    for d in range(8):
                        X=x+DX[d];Y=y+DY[d]
                        if X<0 or Y<0 or X>=w or Y>=h or not wa[Y*w+X]: continue
                        ws[d]=1; s+=1
                    stuck+=1
                if s<=0: break
                r=np.random.random()*s; e=-1
                for d in range(8):
                    if ws[d]<=0: continue
                    e=d; r-=ws[d]
                    if r<=0: break
                x+=DX[e];y+=DY[e]
                a=.5; Fx=(1-a)*Fx+a*DX[e]/DL[e]; Fy=(1-a)*Fy+a*DY[e]/DL[e]
            lost+=0 if water else vp
        if t>=T-late:
            b=0.3
            for i in range(n): q[i]=(1-b)*q[i]+b*nq[i]; qav[i]+=nq[i]/late
        # crumble: banks lean
    return eta,stage,qav,steps,laid,lost,stuck
first=True
def go(run_,z,T=60,P=1000,PS=1000,fs=.3,inertia=.4,seed=1,late=8,massf=1.3,theta=1.5,Ud=.3,Ue=1.0,Us=.6,width=3,mix=.5,verbose=True):
    global first
    e,cap,wa,ou,w,h,ix,iy,inl=prep(run_,z); iq=inl[:,2].copy(); iw=np.maximum(.3,width*np.sqrt(iq/iq.max()))
    rng=np.random.RandomState(5); rough=.75+.5*rng.rand(w*h); wf=wa.ravel()&True; s1=np.zeros(w*h,bool); s1[iy*w+ix]=True
    inner=wf&~ou.ravel()
    A=dist(s1,wf,w,h,DX,DY,DL,rough); B=dist(ou.ravel(),wf,w,h,DX,DY,DL,rough)
    ax,ay=grad(A,wf,w,h,DX,DY,DL); bx,by=grad(B,wf,w,h,DX,DY,DL)
    gx=(1-mix)*ax-mix*bx; gy=(1-mix)*ay-mix*by; g=np.hypot(gx,gy); g[g==0]=1; gx/=g;gy/=g
    mass=(cap-e)[wa].sum()*massf
    f=lambda T:sim(e.ravel(),cap.ravel(),wf,ou.ravel(),w,h,ix,iy,iq,iw,inl[:,3],T,P,PS,mass,DX,DY,DL,seed,fs,inertia,gx,gy,theta,Ud,Ue,Us,min(late,T-1))
    if first: f(3); first=False
    t=time.time(); r=f(T); ms=(time.time()-t)*1e3
    E_=r[0].reshape(h,w); Q=r[2].reshape(h,w); new0=(cap>=0)&(e<0); new=(E_>=0)&(e<0)
    if verbose: print(run_,z,f'{w}x{h} inlets {len(ix)} T{T} P{P} ms {ms:.0f} steps {r[3]/1e6:.1f}M stuck {r[6]} land {new0.sum()} now {new.sum()} ({100*new.sum()/max(1,new0.sum()):.0f}%) laid {r[4]:.0f} of {mass:.0f} cap {(cap-e)[wa].sum():.0f}',flush=True)
    return E_,Q,e,cap,r,inl
if __name__=='__main__':
    for z in 'GL':
        E_,Q,e,cap,r,_=go('a',z); draw(E_,Q,e).save(f'p2_{z}.png')
