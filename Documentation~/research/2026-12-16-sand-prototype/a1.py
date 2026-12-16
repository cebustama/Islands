from sand import *
@nb.njit(cache=True)
def simA(h,w,W,S0,srcx,srcy,srcv,T,feed,UX,UY,ANG,ray,per,critw,top,rate):
    # S: sand thickness per cell; the old land is rock. a cell is full when S >= cap
    n=h.shape[0]; S=S0.copy(); cap=np.maximum(top-h,0.0); DX=np.array([1,1,0,-1,-1,-1,0,1]);DY=np.array([0,1,1,1,0,-1,-1,-1]); DL=np.array([1,2**.5]*4)
    U=np.zeros((n,n)); F=np.zeros((n,n)); given=0.0; lost=0.0
    K=np.exp(-np.arange(-4,5)**2/(2*1.6**2)); K/=K.sum(); tmp=np.zeros((n,n))
    for t in range(T):
        for y in range(n):
            for x in range(n): F[y,x]=1.0 if h[y,x]>=0 else min(1.0,S[y,x]/cap[y,x])
        for y in range(n):
            for x in range(n):
                s=0.0
                for j in range(9): s+=K[j]*F[y,min(n-1,max(0,x+j-4))]
                tmp[y,x]=s
        for y in range(n):
            for x in range(n):
                s=0.0
                for j in range(9): s+=K[j]*tmp[min(n-1,max(0,y+j-4)),x]
                U[y,x]=s
        if t<feed:
            for i in range(len(srcx)): S[srcy[i],srcx[i]]+=srcv[i]/feed; given+=srcv[i]/feed
        mv=np.zeros((n,n))
        for y in range(2,n-2):
            for x in range(2,n-2):
                if S[y,x]<=0: continue
                # only sand that the sea can reach
                op=False
                for d in range(0,8): 
                    if F[y+DY[d],x+DX[d]]<.5: op=True
                if not op and F[y,x]>=.5: continue
                gx=-(U[y,x+1]-U[y,x-1]); gy=-(U[y+1,x]-U[y-1,x]); g=(gx*gx+gy*gy)**.5
                if g<1e-6: continue
                nx,ny=gx/g,gy/g; a=np.arctan2(-ny,-nx); q=0.0; H=0.0
                py,px=y//per,x//per
                for d in range(16):
                    e=w[d,py,px]; 
                    if e<=0: continue
                    th=ANG[d]-a; c=np.cos(th)
                    if c<=0: continue
                    sh=False # shadow: full cells against the wave
                    for m in range(3,ray):
                        X=int(x+.5+nx*1.0-UX[d]*m);Y=int(y+.5+ny*1.0-UY[d]*m)
                        if X<0 or Y<0 or X>=n or Y>=n: break
                        if F[Y,X]>=.9: sh=True; break
                    if sh: continue
                    q+=e*c**1.2*np.sin(th); H+=e
                q*=H**.2
                tx,ty=ny*np.sign(q),-nx*np.sign(q)
                amt=min(S[y,x],abs(q)*rate)*1.0
                if amt<=0: continue
                # along the coast, to the neighbours ahead, rather those that are coast
                s=0.0; ws=np.zeros(8)
                for d in range(8):
                    Y,X=y+DY[d],x+DX[d]; al=(tx*DX[d]+ty*DY[d])/DL[d]
                    if al<=.35 or h[Y,X]>=0: continue
                    ws[d]=al*al*max(0.02,1-4*abs(U[Y,X]-U[y,x])); s+=ws[d]
                if s<=0: continue
                mv[y,x]-=amt
                for d in range(8):
                    if ws[d]>0: mv[y+DY[d],x+DX[d]]+=amt*ws[d]/s
        S+=mv
        # over the top: to the neighbours with room, where the coast is most filled in (fills hollows first)
        for it in range(3):
            for y in range(1,n-1):
                for x in range(1,n-1):
                    ex=S[y,x]-cap[y,x]
                    if ex<=1e-9: continue
                    best=-1.0;bd=-1
                    for d in range(8):
                        Y,X=y+DY[d],x+DX[d]
                        if h[Y,X]>=0 or S[Y,X]>=cap[Y,X]: continue
                        v=U[Y,X]/DL[d]
                        if v>best: best=v;bd=d
                    if bd>=0: S[y+DY[bd],x+DX[bd]]+=ex; S[y,x]-=ex
                    else:
                        # none: one step outwards
                        bu=9.0
                        for d in range(8):
                            Y,X=y+DY[d],x+DX[d]
                            if h[Y,X]>=0: continue
                            if U[Y,X]<bu: bu=U[Y,X];bd=d
                        if bd>=0: S[y+DY[bd],x+DX[bd]]+=ex; S[y,x]-=ex
    return S,F,given
def A(k,T=1500,feed=1000,share=.1,rate=.02,q=2,ray=80,top=.003):
    h,w,riv=load(k); hh=h.reshape(N//q,q,N//q,q).mean((1,3)); n=N//q
    xs,ys,vs=[],[],[]; sea=np.zeros_like(hh,bool); from scipy.ndimage import label
    lab,_=label(hh<0); big=np.argmax(np.bincount(lab.ravel())[1:])+1; yy,xx=np.nonzero(lab==big)
    for x,y,v in riv:
        j=np.argmin((xx-x/q)**2+(yy-y/q)**2); xs.append(xx[j]);ys.append(yy[j]);vs.append(v*share*(PER/q)**2)
    UX=np.array(CX)/np.hypot(CX,CY);UY=np.array(CY)/np.hypot(CX,CY)
    t0=time.time(); S,F,g=simA(hh,w,None,np.zeros_like(hh),np.array(xs),np.array(ys),np.array(vs),T,feed,UX,UY,ANG,ray,PER//q,0,top,rate)
    print(k,'%.1fs given %.3f now %.3f'%(time.time()-t0,g,S.sum()),'full km2',((F>=.5)&(hh<0)).sum()*(KM*q)**2,flush=True)
    return hh,np.where(hh<0,F,0),[(x/q,y/q,v) for x,y,v in riv]
if __name__=='__main__':
    sheet([pic(*A(k)) for k in 'ABE'],'a1.png')
