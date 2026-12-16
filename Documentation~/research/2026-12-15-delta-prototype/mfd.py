import numpy as np, numba as nb, time
import v6, rcm4
from v6 import setup,lobes,base,curves
from rcm import DX,DY,DL
from PIL import Image
@nb.njit(cache=True)
def share(phi,order,rank,wa,ou,w,h,ix,iy,iq,T,theta,beta,rate,rnd,open_,blur,DX,DY,DL):
    n=w*h; q=np.zeros(n); dep=np.full(n,open_); Q=iq.sum(); born=np.zeros(n,np.bool_); ws=np.zeros(8); ks=np.zeros(8,np.int64)
    for t in range(T):
        reach=(t+1)/(T*3//4) if t<T*3//4 else 2.0
        nq=np.zeros(n)
        for m in range(len(ix)): nq[iy[m]*w+ix[m]]+=iq[m]/Q
        for j in range(len(order)):
            i=order[j]; a=nq[i]
            if a<=0 or ou[i]: continue
            x=i%w;y=i//w; s=0.0
            if x==0 or y==0 or x==w-1 or y==h-1: continue
            for d in range(8):
                k=i+DY[d]*w+DX[d]; ws[d]=0
                if wa[k] and phi[k]<phi[i]: ws[d]=(phi[i]-phi[k])/DL[d]*(dep[k]*rnd[k])**theta; s+=ws[d]
            if s<=0: continue
            for d in range(8):
                if ws[d]>0: nq[i+DY[d]*w+DX[d]]+=a*ws[d]/s
        for j in range(len(order)):
            i=order[j]; q[i]=q[i]+(nq[i]-q[i])*rate if born[i] else nq[i]
        for j in range(len(order)):
            i=order[j]; x=i%w;y=i//w
            if ou[i] or rank[i]>reach or x==0 or y==0 or x==w-1 or y==h-1: continue
            born[i]=True; z=0.0
            for d in range(8): z+=q[i+DY[d]*w+DX[d]]
            dep[i]=.002+((1-blur)*q[i]+blur*z/3)**beta
    return nq
if __name__=='__main__':
    s=setup('a','L'); n=s['w']*s['h']; wa=s['wa']&((s['phi']>0)|s['ou']); order=np.nonzero(wa)[0]; order=order[np.argsort(-s['phi'][order],kind='stable')]
    ims=[]; f=lambda th,T,no,bl,be=.6:share(s['phi'],order,s['rank'],s['wa'],s['ou'],s['w'],s['h'],s['ix'],s['iy'],s['inl'][:,2],T,th,be,.3,1+no*(np.random.RandomState(9).rand(n)-.5)*2,.3,bl,DX,DY,DL)
    f(1.,2,.5,.5); print('cells',len(order))
    for th,T,no in((1.5,40,.6),(1.8,40,.6),(2.3,40,.6)):
        ts=[]
        for _ in range(5): t=time.time(); q=f(th,T,no,.5); ts.append((time.time()-t)*1e3)
        out=q[s['ou']].sum(); Q=s['inl'][:,2].sum(); qq=q.reshape(s['h'],s['w'])*Q
        top=np.sort(q[s['ou']])[::-1]; nm=(top*Q>100).sum()
        print(th,'ms',round(min(ts),1),'water out',round(out,6),'sea cells >100 m3/s',nm,flush=True)
        ld=lobes(s,qq,9 if th<2 else 4); a=base(s,ld,(0,0,256),640); curves(a,s,qq,(0,0,256),640,100,.35); ims.append(a)
    im=Image.new('RGB',(1920,640)); [im.paste(a,(i*640,0)) for i,a in enumerate(ims)]; im.save('mfd.png')
