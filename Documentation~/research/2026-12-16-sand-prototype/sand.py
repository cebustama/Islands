import numpy as np, numba as nb, time, heapq, sys
from scipy.ndimage import distance_transform_edt as edt, gaussian_filter as gf
from PIL import Image, ImageDraw, ImageFont
WIN=dict(A=(510,386),B=(612,108),C=(664,36),E=(560,122),F=(222,384)); N=768; PER=32; KM=39.0625/PER
r=lambda n,t:np.fromfile('s1/a_%s.bin'%n,t)
ways=r('ways','f4').reshape(16,512,1024); mo=r('deltaMouthSea','i4'); ld=r('deltaLoad','f8'); lf=r('deltaLeft','f8'); SW=(ld-lf)*.0064
CX=[1,2,1,1,0,-1,-1,-2,-1,-2,-1,-1,0,1,1,2]; CY=[CX[(d+12)%16] for d in range(16)]
ANG=np.arctan2(CY,CX)
def load(k):
    x0,y0=WIN[k]; h=np.fromfile('s2/a%s_h.bin'%k,'f4').reshape(N,N).astype(float)+.4820764
    w=ways[:,y0:y0+24,x0:x0+24].astype(float)
    tot=w.sum(0); idx=edt(tot==0,return_distances=False,return_indices=True); w=w[:,idx[0],idx[1]]
    riv=[((mo[i]%1024-x0+.5)*PER,(mo[i]//1024-y0+.5)*PER,SW[i]) for i in range(len(mo)) if 0<=mo[i]%1024-x0<24 and 0<=mo[i]//1024-y0<24]
    return h,w,riv
def drift(nx,ny,w):
    """signed push along the coast (positive = normal turned +90), normal points to sea; w: (16,...) energy"""
    q=0; a=np.arctan2(-ny,-nx) # direction waves travel when they hit head on
    for d in range(16):
        t=ANG[d]-a; c=np.cos(t); q=q+np.where(c>0,w[d]*np.abs(c)**1.2*np.sin(t),0)
    H2=w.sum(0); return -q*H2**.2   # sand goes where the wave's along part goes
# ---------------- B: the beach line between headlands, filled from each river
def B(k,share=.10,rkm=25,wkm=3.5,dmax=.03,top=.003,up=5.,waves=1.):
    h,w,riv=load(k); t0=time.time(); land=h>=0; R=rkm/KM; W=wkm/KM
    D=edt(~land); far=D>=R+W; C=edt(~far)                # C: distance to the sea where the disk can stand
    closed=C>=R                                          # land + closed bays + a beach of W
    band=closed&~land&(C<R+W*1.0)                        # the beach itself
    band&=(-h<dmax)
    s=gf(C.clip(0,R+3*W),3); gy,gx=np.gradient(-s); g=np.hypot(gx,gy)+1e-9; nx,ny=gx/g,gy/g
    W16=np.stack([np.kron(w[d],np.ones((PER,PER))) for d in range(16)]); W16=np.stack([gf(a,16) for a in W16])
    q=drift(nx,ny,W16); tx,ty=-ny*np.sign(q),nx*np.sign(q); mag=np.abs(q)/(np.abs(q).max()+1e-9)
    cost=np.full(h.shape,1e18); own=np.full(h.shape,-1); left=[a[2]*share*PER*PER for a in riv]; tot=list(left); hp=[]
    yy,xx=np.nonzero(band); laid=np.zeros(h.shape,bool)
    if len(yy)==0: return h,laid,band,riv,0
    for i,(x,y,v) in enumerate(riv):
        j=np.argmin((xx-x)**2+(yy-y)**2)
        if (xx[j]-x)**2+(yy[j]-y)**2<200**2: heapq.heappush(hp,(0.,yy[j],xx[j],i))
    n=0
    while hp:
        c,y,x,i=heapq.heappop(hp)
        if own[y,x]>=0 or left[i]<=0: 
            # sand meets sand: what is left goes on with the other river
            if own[y,x]>=0 and own[y,x]!=i and left[i]>0: left[own[y,x]]+=left[i]; left[i]=0
            continue
        own[y,x]=i; need=-h[y,x]+top; left[i]-=need; laid[y,x]=True; n+=1
        for dy in (-1,0,1):
            for dx in (-1,0,1):
                Y,X=y+dy,x+dx
                if (dx or dy) and 0<=Y<N and 0<=X<N and band[Y,X] and own[Y,X]<0:
                    l=np.hypot(dx,dy); al=(dx*tx[y,x]+dy*ty[y,x])/l
                    heapq.heappush(hp,(c+l*(1 if al>-.2 else 1+up*mag[y,x]*-al),Y,X,i))
    return h,laid,band,riv,time.time()-t0
def pic(h,sand,riv=None,px=576,box=None):
    d=np.clip(-h/.08,0,1)[...,None]
    im=np.where((h<0)[...,None],(1-d)*np.array([190,225,235])+d*np.array([40,90,140]),np.array([170,185,130])-np.clip(h/.3,0,1)[...,None]*60)
    s=np.clip(sand,0,1)[...,None]; im=im*(1-s)+s*np.array([244,205,110])
    x0,y0,n=box or (0,0,h.shape[0]); im=im[y0:y0+n,x0:x0+n]
    I=Image.fromarray(im[::-1].astype('u1')).resize((px,px),Image.BICUBIC if n<400 else Image.LANCZOS); dr=ImageDraw.Draw(I)
    for x,y,v in riv or []:
        x=(x-x0)*px/n; y=px-(y-y0)*px/n; a=3+40*v**1.0; dr.ellipse((x-a,y-a,x+a,y+a),outline=(220,40,40),width=2)
    return I
def sheet(L,name,cols=3):
    p=L[0].width; R=-(-len(L)//cols); W=Image.new('RGB',(cols*(p+8),R*(p+8)),'white')
    for i,o in enumerate(L): W.paste(o,(i%cols*(p+8),i//cols*(p+8)))
    W.save(name)
if __name__=='__main__':
    L=[]
    for k in 'ABCEF':
        h,s,b,riv,t=B(k); print(k,'%.2fs sand %d km2, band %d km2, rivers %d'%(t,s.sum()*KM*KM,b.sum()*KM*KM,len(riv))); L.append(pic(h,s*1.+(b&~s)*.0,riv))
    sheet(L,'b1.png')
