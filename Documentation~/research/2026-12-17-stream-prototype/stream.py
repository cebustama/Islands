# Prototype of step 3, small streams, painted over today's Ground picture. Not NoiseLab code.
import numpy as np, sys, re
from scipy.spatial import cKDTree
from PIL import Image
N=512; UNIT=90/8*111.2*1000/2**21      # metres in a unit
P=65536
DX=[0,1,1,1,0,-1,-1,-1]; DY=[-1,-1,0,1,1,1,0,-1]
def pt(cx,cy):
    k=((cx%P)*0x9E3779B1 ^ (cy*0x85EBCA77))&0xFFFFFFFF; k^=k>>15; k=(k*0x2C1B3C6D)&0xFFFFFFFF; k^=k>>13
    return np.array([(cx+0.15+0.7*(k&1023)/1023)*1024.0,(cy+0.15+0.7*((k>>10)&1023)/1023)*1024.0])
def h32(*a):
    k=7
    for v in a: k=((k^(int(v)&0xFFFFFFFF))*0x9E3779B1)&0xFFFFFFFF; k^=k>>15
    return k/4294967295.0
def run(d,z,based,out,qmin,K0=1.3,wig=True):
    line=[l for l in open(f"{d}/out.txt") if l.startswith("zdump") and f"pixel {16 if z=='0.00390625' else 4} " in l][0]
    g=dict(zip(line.split()[1::2],line.split()[2::2])); cx0,cy0,pix,x0,y0,G=[int(g[k]) for k in ("closeX","closeY","pixel","x0","y0","G")]
    w=np.fromfile(f"{d}/z_{z}_sw.bin",np.float32).reshape(G,G); dr=np.fromfile(f"{d}/z_{z}_sdir.bin",np.uint8).reshape(G,G)
    hts=np.fromfile(f"{d}/c_{z}_smooth.bin",np.float32).reshape(N,N); mpp=pix*UNIT
    def hat(p):
        i=int((p[0]-cx0)/pix); j=int((p[1]-cy0)/pix)
        return hts[j,i]*8800 if 0<=i<N and 0<=j<N else None
    ok=lambda i,j: 0<=i<G and 0<=j<G and dr[j,i]<8 and qmin<=w[j,i]<100
    fed=np.zeros((G,G),bool)
    for j in range(G):
        for i in range(G):
            if ok(i,j):
                a,b=i+DX[dr[j,i]],j+DY[dr[j,i]]
                if 0<=a<G and 0<=b<G: fed[b,a]=True
    pts=[];info=[]
    def piece(p0,p1,p2,q0,q1,key,slope):
        L=np.hypot(*(p1-p0))+np.hypot(*(p2-p1)); Lm=L*UNIT; q=0.5*(q0+q1); wid=5*np.sqrt(q)
        lam=7.5*wid**1.12; k=max(1,round(Lm/lam))
        K=1+(K0-1)*np.clip((0.03-slope)/0.025,0,1)            # sinuosity: K0 on flat ground, 1 from a slope of 3 %
        amp=0.5*(Lm/k)*max(0.0,0.9743*np.log(K)+0.0803*(K-1)/0.3)/UNIT if wig else 0.0
        n=max(8,int(L/(0.5*pix))); t=np.linspace(0,1,n,endpoint=False)[:,None]
        B=(1-t)**2*p0+2*(1-t)*t*p1+t*t*p2; T=2*(1-t)*(p1-p0)+2*t*(p2-p1); T/=np.hypot(T[:,0],T[:,1])[:,None]
        tt=t[:,0]; i0=np.floor(tt*k).astype(int); f=tt*k-i0; u=f*f*(3-2*f)
        r0=np.array([h32(key,i) for i in range(k+2)]); mod=1+0.5*(2*(r0[i0]*(1-u)+r0[i0+1]*u)-1)*np.sin(np.pi*tt)**2
        r1=np.array([h32(key+7,i) for i in range(2*k+3)]); j0=np.floor(tt*2*k).astype(int); f2=tt*2*k-j0; u2=f2*f2*(3-2*f2)
        warp=(0.22/k)*(2*(r1[j0]*(1-u2)+r1[j0+1]*u2)-1)*np.sin(np.pi*tt)**2      # bends of uneven length
        mod=1+0.8*(2*(r0[i0]*(1-u)+r0[i0+1]*u)-1)*np.sin(np.pi*tt)**2
        off=amp*mod*np.sin(2*np.pi*k*(tt+warp))
        B=B+off[:,None]*np.c_[-T[:,1],T[:,0]]
        Q=q0+(q1-q0)*tt
        for b_,q_ in zip(B,Q): pts.append((b_[0],b_[1],q_))
        info.append((q,wid,lam,k,K,slope))
    for j in range(G):
        for i in range(G):
            if not ok(i,j): continue
            a=pt(x0+i,y0+j); ni,nj=i+DX[dr[j,i]],j+DY[dr[j,i]]
            if not(0<=ni<G and 0<=nj<G): continue
            b=pt(x0+ni,y0+nj); e=dr[nj,ni]; mid=0.5*(a+b); qa=w[j,i]; qb=max(qa,min(w[nj,ni],100.0))
            ha,hb=hat(a),hat(b); slope=abs(ha-hb)/(np.hypot(*(b-a))*UNIT) if ha is not None and hb is not None else 0.01
            key=(x0+i)*73856093 ^ (y0+j)*19349663
            if e<8:
                c=pt(x0+ni+DX[e],y0+nj+DY[e]); piece(mid,b,0.5*(b+c),qa,qb,key,slope)
            else: piece(0.5*(mid+b),b,b,qa,qb,key,slope)
            if not fed[j,i]: piece(a,0.5*(a+mid),mid,qa,qa,key+1,slope)
    base=np.asarray(Image.open(based).convert("RGB")).astype(float); img=base.copy()
    if pts:
        A=np.array(pts); X=(A[:,0]-cx0)/pix; Y=(A[:,1]-cy0)/pix
        yy,xx=np.mgrid[0:N,0:N]; dist,idx=cKDTree(np.c_[X,Y]).query(np.c_[xx.ravel()+0.5,(N-yy.ravel())-0.5]); dist=dist.reshape(N,N); Q=A[idx,2].reshape(N,N)
        wid=5*np.sqrt(Q)/mpp; dep=0.27*Q**0.375
        cov=np.clip(np.maximum(0.5*wid,0.5)-dist+0.5,0,1)*np.clip(wid,0.35,1)**0.5
        nu=np.clip(dist/np.maximum(0.5*wid,0.5),0,1); dd=dep*1.25*(1-nu**4)
        SH=np.array([0x6C,0xAE,0xD2],float); DE=np.array([0x1E,0x46,0x7C],float); t=(np.clip(dd/20,0,1)**0.5)[...,None]
        col=SH*(1-t)+DE*t; img=img*(1-cov[...,None])+col*cov[...,None]
        inpic=(X>0)&(X<N)&(Y>0)&(Y<N); print(f"{out}: {mpp:.1f} m/px; pieces {len(info)}, points {len(pts)} ({inpic.sum()} in the picture); water {100*(cov>=0.5).mean():.2f}% of the picture")
        for q,wd,lam,k,K,s in sorted(set((round(a,1),round(b,1),round(c),d_,round(e_,2),round(f_,3)) for a,b,c,d_,e_,f_ in info))[:40:4]: print(f"   Q {q} m3/s width {wd} m ({wd/mpp:.2f} px) wavelength {lam} m, {k} waves, K {K}, slope {s}")
    else: print(out,"no streams")
    Image.fromarray(np.clip(img,0,255).astype(np.uint8)).save(out)
    return img
if __name__=="__main__":
    for d,z,today,basef,tag in (("s2","0.00390625","s2/q_0.00390625.png","s3/q_0.00390625.png","49"),("s4","0.0009765625","s4/q_0.0009765625.png","s5/q_0.0009765625.png","12")):
        ims=[np.asarray(Image.open(today).convert("RGB")).astype(float)]
        for qmin in (1.0,0.1): ims.append(run(d,z,basef,f"st_{tag}_{qmin}.png",qmin))
        sep=np.full((N,6,3),255.0); Image.fromarray(np.clip(np.hstack([ims[0],sep,ims[1],sep,ims[2]]),0,255).astype(np.uint8)).save(f"cmp_{tag}.png")
