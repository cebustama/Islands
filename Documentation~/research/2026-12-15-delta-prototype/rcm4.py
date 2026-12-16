import numpy as np, numba as nb, time, sys
from rcm import load,R,DX,DY,DL,hx
from PIL import Image
from scipy.sparse import coo_matrix
from scipy.sparse.linalg import spsolve
from scipy.ndimage import label
@nb.njit(cache=True)
def sim(phi,rank,wa,ou,w,h,ix,iy,iq,T,P,DX,DY,DL,seed,inertia,theta,beta,rate,ahead,rnd,open_,blur):
    np.random.seed(seed); n=w*h; q=np.zeros(n); dep=np.full(n,open_); born=np.zeros(n,np.bool_)
    Most=6*(w+h); steps=0; stuck=0; ws=np.zeros(8); cq=np.cumsum(iq)/iq.sum(); wet=.01
    for t in range(T):
        reach=(t+1)/T if t<T*3//4 else 2.0
        reach=(t+1)/(T*3//4) if t<T*3//4 else 2.0
        nq=np.zeros(n)
        for p in range(P):
            r=(p+np.random.random())/P; m=0
            while m<len(cq)-1 and cq[m]<r: m+=1
            x=ix[m];y=iy[m]; Fx=Fy=0.0; L=0; over=0
            while L<Most:
                i=y*w+x; L+=1; steps+=1; nq[i]+=1
                if ou[i]: break
                if rank[i]>reach:
                    over+=1
                    if over>ahead: break
                s=0.0; big=0.0
                for d in range(8):
                    ws[d]=0.0
                    X=x+DX[d];Y=y+DY[d]
                    if X<0 or Y<0 or X>=w or Y>=h: continue
                    k=Y*w+X
                    if wa[k] and phi[k]<phi[i]: ws[d]=(phi[i]-phi[k])/DL[d]; big=max(big,ws[d])
                if big<=0: stuck+=1; break
                for d in range(8):
                    if ws[d]<=0: continue
                    k=(y+DY[d])*w+x+DX[d]
                    f=(1-inertia)*ws[d]/big+inertia*max(0.0,(Fx*DX[d]+Fy*DY[d])/DL[d])
                    ws[d]=f*(dep[k]*rnd[k])**theta; s+=ws[d]
                r=np.random.random()*s; e=-1
                for d in range(8):
                    if ws[d]<=0: continue
                    e=d; r-=ws[d]
                    if r<=0: break
                x+=DX[e];y+=DY[e]
                Fx=.6*Fx+.4*DX[e]/DL[e]; Fy=.6*Fy+.4*DY[e]/DL[e]
        for i in range(n):
            if wa[i]: q[i]=q[i]+(nq[i]/P-q[i])*rate if born[i] else nq[i]/P
        for y in range(1,h-1):
            for x in range(1,w-1):
                i=y*w+x
                if wa[i] and rank[i]<=reach and not ou[i]:
                    born[i]=True; z=0.0
                    for d in range(8): z+=q[i+DY[d]*w+DX[d]]
                    dep[i]=wet+((1-blur)*q[i]+blur*z/3)**beta
    return q,dep,steps,stuck
def setup(run_,z):
    fr,wo,inl=load(run_,z); h,w=fr.shape; n=w*h; wa=((fr<0)|(wo!=fr)).ravel(); ou=((wo<0)&(fr<0)).ravel()
    yy,xx=np.nonzero(wa.reshape(h,w)); pos=np.array([np.argmin((xx-a[0])**2+(yy-a[1])**2) for a in inl]); ix=xx[pos];iy=yy[pos]
    inner=wa&~ou
    lab,_=label(wa.reshape(h,w),np.ones((3,3))); seas=set(np.unique(lab.ravel()[ou])); ok=np.array([lab[y,x] in seas for x,y in zip(ix,iy)]); ix,iy,inl=ix[ok],iy[ok],inl[ok]
    good=inner&np.isin(lab.ravel(),list(seas)); num=-np.ones(n,int); num[good]=np.arange(good.sum()); I=[];J=[];V=[]; diag=np.zeros(good.sum()); Y,X=np.divmod(np.arange(n),w)
    for dx,dy in((1,0),(-1,0),(0,1),(0,-1)):
        a=np.nonzero(good&(X+dx>=0)&(X+dx<w)&(Y+dy>=0)&(Y+dy<h))[0]; k=a+dy*w+dx; a,k=a[wa[k]],k[wa[k]]; diag+=np.bincount(num[a],minlength=len(diag)); g=good[k]; I.append(num[a[g]]);J.append(num[k[g]]);V.append(-np.ones(g.sum()))
    m=len(diag); diag[diag==0]=1; I.append(np.arange(m));J.append(np.arange(m));V.append(diag); M=coo_matrix((np.concatenate(V),(np.concatenate(I),np.concatenate(J))),(m,m)).tocsc()
    b=np.zeros(m); k=num[iy*w+ix]; np.add.at(b,k[k>=0],inl[k>=0,2]/inl[:,2].max()); b+=1e-7
    ph=np.zeros(n); ph[good]=spsolve(M,b); wf=good|ou
    rank=np.ones(n)*3; o=np.argsort(-ph[good]); r=np.empty(m); r[o]=np.arange(m)/m; rank[good]=r
    return dict(fr=fr,wo=wo,inl=inl,w=w,h=h,wa=wf,ou=ou,ix=ix,iy=iy,phi=ph,rank=rank)
first=True
def net(s,T=40,P=600,inertia=.4,theta=1.2,beta=.6,rate=.3,ahead=12,seed=1,noise=.5,open_=.3,blur=.5):
    global first
    rnd=1+noise*(np.random.RandomState(9).rand(s['w']*s['h'])-.5)*2
    f=lambda T:sim(s['phi'],s['rank'],s['wa'],s['ou'],s['w'],s['h'],s['ix'],s['iy'],s['inl'][:,2],T,P,DX,DY,DL,seed,inertia,theta,beta,rate,ahead,rnd,open_,blur)
    if first: f(4); first=False
    t=time.time(); r=f(T); ms=(time.time()-t)*1e3
    return r[0].reshape(s['h'],s['w'])*s['inl'][:,2].sum(),ms,r[2],r[3]
def draw(s,q,scale=1,qf=100,land=None):
    land=(s['wo']>=0) if land is None else land; new=land&(s['fr']<0); c=np.zeros(land.shape+(3,)); d=np.clip(-s['fr']/.04,0,1)[...,None]; c=hx("BFE0E0")*(1-d)+hx("7FA9C4")*d
    c[land]=hx("B9B48A"); c[new]=hx("86B07C"); a=np.clip(np.log10(np.maximum(q,1e-9)/qf)/2,0,1)[...,None]*.7+.3; a=np.where((q[...,None]>qf)&land[...,None],a,0); c=c+(hx("1848B0")-c)*a
    return Image.fromarray(np.clip(c,0,255).astype(np.uint8)[::-1]).resize((land.shape[1]*scale,land.shape[0]*scale),0)
if __name__=='__main__':
    t=time.time(); G=setup('a','G'); L=setup('a','L'); print('setup',time.time()-t, G['inl'][:,2],L['inl'][:,2])
    rows=[]
    for th,inr in((1.4,.4),(1.8,.4),(2.4,.4)):
        row=[]
        for s in(G,L):
            q,ms,st,stuck=net(s,theta=th,inertia=inr); print(th,inr,f'ms {ms:.0f} steps {st/1e6:.2f}M stuck {stuck}',flush=True); row.append(draw(s,q))
        rows.append(row)
    im=Image.new('RGB',(3*512,704+448),'white')
    for i,(a,b) in enumerate(rows): im.paste(b,(i*512,0)); im.paste(a,(i*512,704))
    im.save('p4.png')
