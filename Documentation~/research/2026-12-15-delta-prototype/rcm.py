import numpy as np, numba as nb, time, sys
from PIL import Image
W,H,PER=1024,512,16
R={'G':(639,110,30,28),'L':(670,48,32,44),'N':(524,86,28,34)}
TH=-0.4820764; CF=96.85916
DX=np.array([1,1,0,-1,-1,-1,0,1]);DY=np.array([0,1,1,1,0,-1,-1,-1]);DL=np.array([1,2**.5]*4)
def load(run,z):
    x0,y0,w,h=R[z]; f=lambda n,t=np.float32:np.fromfile(f'm/{run}_{n}.bin',t)
    fr=np.fromfile(f'm/{run}{z}_from.bin',np.float32).reshape(h*PER,w*PER)-TH; wo=np.fromfile(f'm/{run}{z}_worn.bin',np.float32).reshape(h*PER,w*PER)-TH
    m=f('deltaMouths',np.int32); left=f('deltaLeft',np.float64); fl=f('flow')*CF; df=f('deltaFrom').reshape(H,W); dw=f('deltaWorn').reshape(H,W)
    inl=[]
    for k,c in enumerate(m):
        cx,cy=c%W-x0,c//W-y0
        if 0<=cx<w and 0<=cy<h:
            b=fr[cy*PER:(cy+1)*PER,cx*PER:(cx+1)*PER]; j=np.argmin(b); inl.append((cx*PER+j%PER,cy*PER+j//PER,fl[c],left[k]))
    return fr.astype(float),wo.astype(float),np.array(inl)
@nb.njit(cache=True)
def walk(x,y,w,h,eta,stage,u,v,qw,walkable,out,theta,DX,DY,DL,inertia,px,py):
    # one step; returns direction or -1
    tot=0.0; ws=np.zeros(8); i=y*w+x
    # surface gradient
    n=(u[i]*u[i]+v[i]*v[i])**.5; fx=u[i]/n if n>0 else 0.; fy=v[i]/n if n>0 else 0.
    gx=gy=0.0
    for d in range(8):
        X=x+DX[d];Y=y+DY[d]
        if X<0 or Y<0 or X>=w or Y>=h: continue
        k=Y*w+X
        if not walkable[k]: continue
        s=max(0.0,stage[i]-stage[k])/DL[d]
        gx+=s*DX[d]/DL[d]; gy+=s*DY[d]/DL[d]
    g=(gx*gx+gy*gy)**.5
    if g>0: gx/=g; gy/=g
    Fx=inertia*fx+(1-inertia)*gx; Fy=inertia*fy+(1-inertia)*gy
    if n==0: Fx,Fy=gx,gy
    for d in range(8):
        X=x+DX[d];Y=y+DY[d]
        if X<0 or Y<0 or X>=w or Y>=h: continue
        k=Y*w+X
        if not walkable[k]: continue
        dep=stage[k]-eta[k]
        if dep<0.1: continue
        dot=(Fx*DX[d]+Fy*DY[d])/DL[d]
        if dot<=0: continue
        ws[d]=dep**theta*dot/DL[d]; tot+=ws[d]
    if tot<=0:
        for d in range(8):
            X=x+DX[d];Y=y+DY[d]
            if X<0 or Y<0 or X>=w or Y>=h: continue
            k=Y*w+X
            if not walkable[k] or (X==px and Y==py): continue
            ws[d]=max(1e-3,stage[k]-eta[k])*(1.2+(Fx*DX[d]+Fy*DY[d])/DL[d]); tot+=ws[d]
    if tot<=0: return -1
    r=np.random.random()*tot
    for d in range(8):
        r-=ws[d]
        if ws[d]>0 and r<=0: return d
    return -1
@nb.njit(cache=True)
def run(eta0,cap,walkable,outside,w,h,ix,iy,iq,iw,isd,T,P,PS,mass,DX,DY,DL,seed,S0,fsand,inertia,late):
    np.random.seed(seed); n=w*h; eta=eta0.copy(); stage=np.maximum(0.0,np.where(outside,0.0,0.0)+np.maximum(0,eta*0)); u=np.zeros(n);v=np.zeros(n);q=np.zeros(n); Uo=np.zeros(n)
    Most=4*(w+h); path=np.zeros(Most,np.int64); steps=0; laid=0.0; lost=0.0
    for i in range(n): stage[i]=0.0
    cq=np.cumsum(iq)/iq.sum(); cs=np.cumsum(isd)/isd.sum()
    vis=np.zeros(n,np.int64); tag=0
    qav=np.zeros(n)
    for t in range(T):
        nu=np.zeros(n);nv=np.zeros(n);nq=np.zeros(n);sH=np.zeros(n);cH=np.zeros(n)
        for p in range(P):
            m=np.searchsorted(cq,(p+.5)/P); x,y=ix[m],iy[m]; qp=iw[m]/max(1.0,P*iq[m]/iq.sum()); L=0; tag+=1; px=py=-1; done=False
            while L<Most:
                i=y*w+x
                if vis[i]!=tag: vis[i]=tag; nq[i]+=qp
                path[L]=i; L+=1; steps+=1
                if outside[i]: done=True; break
                d=walk(x,y,w,h,eta,stage,u,v,q,walkable,outside,1.0,DX,DY,DL,inertia,px,py)
                if d<0: break
                px,py=x,y; nu[i]+=qp*DX[d]/DL[d]; nv[i]+=qp*DY[d]/DL[d]; x+=DX[d]; y+=DY[d]
            if done:
                z=0.0; tag+=1
                for k in range(L-1,-1,-1):
                    i=path[k]
                    if vis[i]==tag: continue
                    vis[i]=tag
                    if not outside[i] and q[i]+nq[i]>0.1: z+=S0
                    sH[i]+=z; cH[i]+=1
        a=0.15 if t else 1.0
        for i in range(n):
            if cH[i]>0: stage[i]=(1-a)*stage[i]+a*sH[i]/cH[i]
            if stage[i]<0: stage[i]=0
        s2=stage.copy()  # smooth
        for y in range(1,h-1):
            for x in range(1,w-1):
                i=y*w+x
                if not walkable[i]: continue
                s=0.0;c=0
                for d in range(8):
                    k=i+DY[d]*w+DX[d]
                    if walkable[k]: s+=stage[k]; c+=1
                if c: s2[i]=0.7*stage[i]+0.3*s/c
        stage[:]=s2
        b=0.5 if t else 1.0
        for i in range(n):
            u[i]=(1-b)*u[i]+b*nu[i]; v[i]=(1-b)*v[i]+b*nv[i]; q[i]=(1-b)*q[i]+b*nq[i]
            Uo[i]=min(3.0,q[i]/max(0.1,stage[i]-eta[i])) if q[i]>0 else 0.0
            if t>=T-T//5: qav[i]+=nq[i]
        if t>=T-late: continue
        # sediment
        vp0=mass/((T-late)*PS); qs=np.zeros(n)
        for p in range(PS):
            sand=p<fsand*PS
            r=np.random.random(); m=np.searchsorted(cs,r); x,y=ix[m],iy[m]; vp=vp0; L=0; px=py=-1
            while L<Most and vp>0.02*vp0:
                i=y*w+x; L+=1; steps+=1
                dep=max(0.0,stage[i]-eta[i]); U=Uo[i]; dz=0.0
                if sand:
                    qs[i]+=vp
                    capq=2.0*U*U*U*iw[m]*0+ (0.35*vp0*PS)*U**3/8
                    if qs[i]>capq or U<0.3: dz=min(vp,0.25*dep)
                    elif U>1.05: dz=-min(0.25*dep,vp0*(U**2/1.1-1)*.5)
                else:
                    if U<0.3: dz=min(vp*(1-(U/0.3)**3)*0.5,0.25*dep)
                    elif U>1.5: dz=-min(0.1*dep,vp0*((U/1.5)**2-1)*.5)
                if dz>0: dz=min(dz,max(0.0,cap[i]-eta[i]))
                if outside[i] and dz<0: dz=0
                eta[i]+=dz; vp-=dz; laid+=dz
                Uo[i]=min(3.0,q[i]/max(0.1,stage[i]-eta[i])) if q[i]>0 else 0.0
                if outside[i] and L>3 and np.random.random()<.1: break
                d=walk(x,y,w,h,eta,stage,u,v,q,walkable,outside,2.0 if sand else 1.0,DX,DY,DL,inertia,px,py)
                if d<0: break
                px,py=x,y; x+=DX[d]; y+=DY[d]
            lost+=vp
    return eta,stage,qav/max(1,T//5),u,v,steps,laid,lost
hx=lambda s:np.array([int(s[i:i+2],16) for i in (0,2,4)],float)
def draw(eta,q,old,scale=2,qf=.12):
    h,w=eta.shape; c=np.zeros((h,w,3)); 
    land=eta>=0; new=land&(old<0)
    c[:]=hx("C9DCE6"); d=np.clip(-eta/4,0,1)[...,None]; c=hx("BFE0E0")*(1-d)+hx("7FA9C4")*d
    c[land]=hx("B9B48A"); c[new]=hx("5F8F5B")
    a=np.clip(np.log10(np.maximum(q,1e-9)/qf)/1.2,0,1)[...,None]*.8+.2; a=np.where(q[...,None]>qf,a,0); c=c+(hx("2F6FD0")-c)*a
    return Image.fromarray(np.clip(c,0,255).astype(np.uint8)[::-1]).resize((w*scale,h*scale),0)
def prep(run_,z,h0=.01):
    fr,wo,inl=load(run_,z); h,w=fr.shape; e=fr/h0; cap=wo/h0; 
    walk_=((fr<0)|(wo!=fr)); outs=(wo<0)&(fr<0)
    ix=[];iy=[]
    yy,xx=np.nonzero(walk_)
    for a in inl:
        k=np.argmin((xx-a[0])**2+(yy-a[1])**2); ix.append(xx[k]); iy.append(yy[k])
    return e,cap,walk_,outs,w,h,np.array(ix),np.array(iy),inl
def go(run_,z,T=60,P=1500,PS=1500,S0=.02,fs=.3,inertia=.3,seed=1,late=5,massf=1.0):
    e,cap,wa,ou,w,h,ix,iy,inl=prep(run_,z); iq=inl[:,2].copy(); iw=3*np.sqrt(iq/iq.max()); iw=np.maximum(iw,.5)
    mass=(cap-e)[wa].sum()*massf
    f=lambda T:run(e.ravel(),cap.ravel(),wa.ravel(),ou.ravel(),w,h,ix,iy,iq,iw,inl[:,3],T,P,PS,mass,DX,DY,DL,seed,S0,fs,inertia,late)
    f(6) if not hasattr(go,'w') else 0; go.w=1
    t=time.time(); r=f(T); ms=(time.time()-t)*1e3
    E_=r[0].reshape(h,w); Q=r[2].reshape(h,w); new0=(cap>=0)&(e<0); new=(E_>=0)&(e<0)
    print(run_,z,f'{w}x{h} inlets {len(ix)} T{T} P{P} ms {ms:.0f} steps {r[5]/1e6:.1f}M land H4a {new0.sum()} now {(new).sum()} ({100*new.sum()/new0.sum():.0f}%) laid {r[6]:.0f} of {mass:.0f} lost {r[7]:.0f} stage max {r[1].max():.2f}',flush=True)
    return E_,Q,e,cap,r,inl
if __name__=='__main__':
    for z in 'GL':
        E_,Q,e,cap,r,_=go('a',z); draw(E_,Q,e).save(f'p1_{z}.png')
