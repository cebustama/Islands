import numpy as np, numba as nb, time
import v6, rcm4, rcm
from v6 import setup,lobes,base
from rcm import DX,DY,DL
from PIL import Image, ImageDraw, ImageFont
from scipy.ndimage import label
NX=np.array([1,-1,0,0]);NY=np.array([0,0,1,-1])
@nb.njit(cache=True)
def grow(phi0,wa,ou,w,h,ix,iy,iq,eta,noise,sweeps,maxsteps,omega,stop,coast,mouths_max):
    n=w*h; chan=np.zeros(n,np.int32); par=np.full(n,-1,np.int64); acc=np.zeros(n); phi=phi0.copy(); when=np.zeros(n)
    xs0,xs1,ys0,ys1=w,0,h,0
    for y in range(h):
        for x in range(w):
            if wa[y*w+x] and not ou[y*w+x]: xs0=min(xs0,x);xs1=max(xs1,x);ys0=min(ys0,y);ys1=max(ys1,y)
    mx=iq.max(); pot=np.zeros(len(ix)+1)
    for m in range(len(ix)):
        i=iy[m]*w+ix[m]; chan[i]=m+1; pot[m+1]=(iq[m]/mx)**.5; phi[i]=pot[m+1]
    mouths=0; steps=0; first=0.0; visits=0; done=np.zeros(n,np.bool_)
    mlist=[]
    front=np.zeros(n,np.int64)
    for s in range(maxsteps):
        steps+=1
        for it in range(sweeps if s else 400):
            for c in range(2):
                for y in range(max(1,ys0),min(h-1,ys1+1)):
                    a=max(1,xs0); a+=(a+y+c)&1
                    for x in range(a,min(w-1,xs1+1),2):
                        i=y*w+x
                        if not wa[i] or ou[i] or chan[i]: continue
                        t=0.0;k=0
                        if wa[i+1]: t+=phi[i+1];k+=1
                        if wa[i-1]: t+=phi[i-1];k+=1
                        if wa[i+w]: t+=phi[i+w];k+=1
                        if wa[i-w]: t+=phi[i-w];k+=1
                        if k: phi[i]+=omega*(t/k-phi[i])
                        visits+=1
        # frontier
        nf=0; best=0.0
        for y in range(max(1,ys0),min(h-1,ys1+1)):
            for x in range(max(1,xs0),min(w-1,xs1+1)):
                i=y*w+x
                if not wa[i] or ou[i] or chan[i]: continue
                f=0.0; c=0
                for d in range(8):
                    k=i+DY[d]*w+DX[d]
                    if chan[k]>0 and not done[k]:
                        v=(pot[chan[k]]-phi[i])/DL[d]
                        if v>f: f=v; par[i]=k
                if f>0:
                    front[nf]=i; nf+=1; when[i]=f
                    best=max(best,f)
        if nf==0 or best<=0: break
        if s==0: first=best
        # time step: the fastest cell opens now
        dt=1e30
        for j in range(nf):
            i=front[j]; g=(when[i]/best)**eta*noise[i]
            if g>0: dt=min(dt,(1-acc[i])/g)
        for j in range(nf):
            i=front[j]; acc[i]+=dt*(when[i]/best)**eta*noise[i]
        for j in range(nf):
            i=front[j]
            if acc[i]>=1-1e-9 or acc[i]>.97:
                k=par[i]; chan[i]=chan[k]; phi[i]=pot[chan[i]]
                for d in range(8):
                    if ou[i+DY[d]*w+DX[d]]:
                        mlist.append(i); mouths+=1
                        # no other mouth of the same coast within `coast` cells
                        X0,Y0=i%w,i//w
                        for yy in range(max(0,Y0-coast),min(h,Y0+coast+1)):
                            for xx in range(max(0,X0-coast),min(w,X0+coast+1)): 
                                if (xx-X0)**2+(yy-Y0)**2<=coast*coast: done[yy*w+xx]=True
                        break
        if mouths>=mouths_max: break
    return chan,par,steps,mouths,visits,np.array(mlist)
def arms(s,r,q):
    # only the arms that reach the sea; water shared by the coast each mouth serves
    chan,par,_,_,_,ml=r; w,h=s['w'],s['h']; ou=s['ou']; inl=s['inl'][:,2]
    F=np.zeros(w*h); src=chan[ml]; edges=set()
    for m in np.unique(src):
        e=ml[src==m]; share=inl[m-1]/len(e)
        for i in e:
            k=i
            while k>=0 and F[k]<1e12:
                F[k]+=share; 
                p=par[k] if chan[k] and k not in inlets else -1
                if p<0: break
                edges.add((p,k)); k=p
    return F,edges
def drawarms(img,s,F,edges,box,px):
    w=s['w']; x0,y0,n=box; sc=px/n; dr=ImageDraw.Draw(img); rng=np.random.RandomState(4); jx=rng.rand(F.size)*.6-.3; jy=rng.rand(F.size)*.6-.3
    P=lambda i:((i%w+.5+jx[i]-x0)*sc,px-(i//w+.5+jy[i]-y0)*sc); kids={}
    for a,b in edges: kids.setdefault(a,[]).append(b)
    for a,b in edges:
        A,B=P(a),P(b); W=max(1.5,5*np.sqrt(F[b])/1000/(39.08/8)*sc,.8*np.log10(F[b]/50+1)*px/512*1.5); m=((A[0]+B[0])/2,(A[1]+B[1])/2)
        for c in [((B[0]+P(j)[0])/2,(B[1]+P(j)[1])/2) for j in kids.get(b,[])] or [B]:
            for t in np.linspace(0,1,9):
                p=((1-t)**2*m[0]+2*t*(1-t)*B[0]+t*t*c[0],(1-t)**2*m[1]+2*t*(1-t)*B[1]+t*t*c[1]); dr.ellipse((p[0]-W/2,p[1]-W/2,p[0]+W/2,p[1]+W/2),fill=(47,134,216))
if __name__=='__main__':
    s=setup('a','L'); inlets=set((s['iy']*s['w']+s['ix']).tolist()); n=s['w']*s['h']; noise=.4+1.2*np.random.RandomState(9).rand(n)
    f0=s['phi']/s['phi'].max()
    act=(s['wa']&~s['ou']).sum(); print('active cells',act)
    ims=[]
    grow(f0,s['wa'],s['ou'],s['w'],s['h'],s['ix'],s['iy'],s['inl'][:,2],1.5,noise,2,2,1.5,0,3,2)
    for eta,coast,mm in((1.0,4,60),(1.5,6,30),(2.5,14,8)):
        t=time.time(); r=grow(f0,s['wa'],s['ou'],s['w'],s['h'],s['ix'],s['iy'],s['inl'][:,2],eta,noise,6,1500,1.6,0,coast,mm); ms=(time.time()-t)*1e3
        F,E=arms(s,r,None); print('eta',eta,'ms',round(ms),'steps',r[2],'mouths',r[3],'visits M',r[4]/1e6,'chan',(r[0]>0).sum(),'edges',len(E),flush=True)
        a=base(s,np.where(s['WO']>=0,50,-50.),(0,0,256),640); drawarms(a,s,F,E,(0,0,256),640); ims.append(a)
    im=Image.new('RGB',(1920,640)); [im.paste(a,(i*640,0)) for i,a in enumerate(ims)]; im.save('mb.png')
