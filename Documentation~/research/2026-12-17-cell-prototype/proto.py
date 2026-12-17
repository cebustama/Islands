import numpy as np, sys, re
from scipy import ndimage as ndi
from PIL import Image, ImageDraw
THR=-0.482076377; KM=90/8*111.2; U=8800.0   # metres in one unit of height (ours: the tallest land, 1.01, is an Everest)
G=256
DX=[0,1,1,1,0,-1,-1,-1]; DY=[-1,-1,0,1,1,1,0,-1]
out=open("d1/out.txt").read(); orig={}
for m in re.finditer(r"## (\S+) cdump.*\ncdump thr \S+ origin (\S+) (\S+)",out): orig[m.group(1)]=(float(m.group(2)),float(m.group(3)))
gout=open("d2/out.txt").read(); gor={}
for m in re.finditer(r"## (\S+) gdump.*\ngdump x (-?\d+) y (-?\d+)",gout): gor[m.group(1)]=(int(m.group(2)),int(m.group(3)))

def drain_level(i, q0):
    f=lambda n,dt=np.float32: np.fromfile(f"d2/g{i}_{n}.bin",dtype=dt).reshape(G,G)
    H=f("h").astype(np.float64)+f("d"); w=f("w"); d=f("dir",np.uint8)
    isdrain=(w>=q0)|(d==255)
    lvl=np.where(H<THR,THR,H); lvl=np.where(isdrain,lvl,np.nan); dist=np.where(isdrain,0.0,np.nan)
    order=np.argsort(H,axis=None)   # low first: downstream is lower (after the fill), so one pass
    for c in order:
        y,x=divmod(c,G)
        if isdrain[y,x]: continue
        k=d[y,x]; ny,nx=y+DY[k],x+DX[k]
        if 0<=ny<G and 0<=nx<G and not np.isnan(lvl[ny,nx]): lvl[y,x]=lvl[ny,nx]; dist[y,x]=dist[ny,nx]+(1.414 if DX[k] and DY[k] else 1)
        else: lvl[y,x]=H[y,x]; dist[y,x]=0
    return lvl,dist*610.0,isdrain,H

def L(n,f,dt=np.float32):
    try: return np.fromfile(f"d1/{n}_{f}.bin",dtype=dt).reshape(512,512)
    except FileNotFoundError: return None

def hashnoise(shape, ox, oy, cell, seed):   # value noise fixed to the world, cell in pixels
    yy,xx=np.mgrid[0:shape[0],0:shape[1]]; gx=(xx+ox)/cell; gy=(yy+oy)/cell
    x0=np.floor(gx).astype(np.int64); y0=np.floor(gy).astype(np.int64); tx=gx-x0; ty=gy-y0
    def h(a,b):
        k=(a*0x9E3779B1 ^ b*0x85EBCA77 ^ seed)&0xFFFFFFFF; k^=k>>15; k=(k*0x2C1B3C6D)&0xFFFFFFFF; k^=k>>12; k=(k*0x297A2D39)&0xFFFFFFFF; k^=k>>15
        return k/4294967295.0*2-1
    u=tx*tx*(3-2*tx); v=ty*ty*(3-2*ty)
    return (h(x0,y0)*(1-u)+h(x0+1,y0)*u)*(1-v)+(h(x0,y0+1)*(1-u)+h(x0+1,y0+1)*u)*v

TYPES=["agua honda","agua somera","arena","grava","barro","pantano","suelo desnudo","pasto","matorral","bosque","roca","nieve"]
COL=np.array([[38,84,140],[86,150,196],[226,208,150],[160,152,140],[122,98,72],[88,120,84],[196,170,124],[150,180,96],[120,140,80],[58,104,62],[120,116,112],[240,244,248]],dtype=np.float64)

def classify(i, z, q0=10.0, P=None):
    P=P or {}
    n=f"p{i}_{z}"; px=KM*1000*z/512
    h=L(n,"h").astype(np.float64); cover=L(n,"cover"); lakes=L(n,"lakes",np.uint8); sand=L(n,"bigSand"); moist=L(n,"moist").astype(np.float64); temp=L(n,"temp").astype(np.float64)
    sm=L(n,"smooth"); sm=h if sm is None else sm.astype(np.float64)
    sea=h<THR; river=cover>=0.5; lake=(lakes==1)|(lakes==2); water=sea|river|lake
    # near: distance to the water drawn, capped
    cap=P.get("cap",300.0)
    dn=np.minimum(ndi.distance_transform_edt(~water)*px,cap) if water.any() else np.full(h.shape,cap)
    din=ndi.distance_transform_edt(water)*px
    # far: the level of the water each fine cell drains to, read at the pixels
    lvl,fd,isd,H=drain_level(i,q0)
    ox,oy=orig[n]; gx,gy=gor[f"g{i}"]; s=z*2048/512
    yy,xx=np.mgrid[0:512,0:512]
    cx=(ox*2048-gx)+(xx+0.5)*s-0.5; cy=((oy+8)*2048-gy)+(yy+0.5)*s-0.5
    level=ndi.map_coordinates(lvl,[cy,cx],order=1,mode="nearest"); far=ndi.map_coordinates(fd,[cy,cx],order=1,mode="nearest")
    hand=np.maximum(0,(h-level)*U)
    sg=max(0.5,19.0/px)                                               # the slope over some 40 m, whatever the picture
    gxx=ndi.gaussian_filter(sm*U,sg,order=(0,1))/px; gyy=ndi.gaussian_filter(sm*U,sg,order=(1,0))/px; slope=np.degrees(np.arctan(np.hypot(gxx,gyy)))
    wx=int(round(ox*2097152/(px/0.596))); wy=int(round((oy+8)*2097152/(px/0.596)))
    N=lambda metres,seed: hashnoise(h.shape,wx,wy,metres/px,seed)
    nz=0.5*N(600,1)+0.3*N(150,2)+0.2*N(40,3)
    wet=np.clip(1-hand/P.get("wetTop",15.0),0,1)*np.clip(1-far/3000.0,0.3,1)
    m=np.clip(moist+P.get("wetGain",0.3)*wet*(1-moist)+0.10*nz,0,0.999); t=np.clip(temp+0.04*N(900,4),0,0.999)
    tb=np.minimum((t*4).astype(int),3); mb=np.minimum((m*4).astype(int),3)
    WH=np.array([[2,2,1,1],[4,5,3,3],[9,6,6,7],[8,9,10,11]]); bt=WH[tb,mb]      # the table of the package
    veg=np.array([0,11,7,9,6,8,9,9,6,7,9,9,2])[bt]                               # snow, sparse grass, forest, bare, shrub...
    dens=np.array([0,0,.05,.6,.05,.25,.65,.85,.02,.15,.7,.9,.02])[bt]
    patch=0.5+0.5*(0.6*N(120,5)+0.4*N(30,6))
    ty=veg.copy()
    ty=np.where((ty==9)&(patch>dens+0.25),8,ty); ty=np.where((ty==8)&(patch>dens+0.55),7,ty); ty=np.where((ty==7)&(patch>dens+0.78),6,ty)
    ty=np.where((hand<P.get("marsh",2.0))&(slope<P.get("marshSlope",0.6))&(moist>=0.5)&(t>0.25)&(nz>-0.2),5,ty)
    ty=np.where((dn<P.get("mud",8.0)+6*nz)&(hand<3)&(moist>=0.3),4,ty)
    sR=P.get("rock",7.0); sG=P.get("gravel",5.0)
    ty=np.where(slope>sG+1.0*nz,3,ty); ty=np.where(slope>sR+1.0*nz,10,ty)
    ty=np.where((ty==3)&(t<0.25)&(m>=0.5),11,ty)                                 # under the snow line the scree is white too
    ty=np.where((dn<10+6*nz)&(moist<0.3),3,ty)
    if sand is not None: ty=np.where(sand>0,2,ty)
    seaD=np.minimum(ndi.distance_transform_edt(~sea)*px,cap) if sea.any() else np.full(h.shape,cap)
    ty=np.where((seaD<25+15*nz)&((h-THR)*U<2.0)&(temp>0.25),2,ty)
    depth=np.where(sea,(THR-h)*U,din*0.15)
    ty=np.where(water,np.where(depth>P.get("deep",2.0),0,1),ty)
    return dict(ty=ty,bt=bt,hand=hand,dn=dn,far=far,slope=slope,px=px,water=water,h=h,nz=nz,m=m)

BC=np.array([[0x55,0x88,0xAA],[0xF5,0xF5,0xFF],[0xB8,0xC4,0xCC],[0x2F,0x4F,0x35],[0xC9,0xB8,0x8A],[0xA8,0xA0,0x65],[0x4A,0x7C,0x44],[0x2F,0x68,0x42],[0xE6,0xC9,0x89],[0xB8,0xC6,0x6A],[0x5C,0x98,0x40],[0x1F,0x75,0x35],[0xF0,0xE5,0xB0]],dtype=np.float64)
MIX={5:([70,96,78],0.6),6:([200,176,132],0.5),7:([176,196,110],0.45),8:([150,150,96],0.45),9:([0,0,0],0.0)}

def render(R):
    ty=R["ty"]; c=COL[ty].copy(); b=BC[R["bt"]]
    for k,(col,w) in MIX.items():
        sel=ty==k; c[sel]=b[sel]*(1-w)+np.array(col,dtype=float)*w
    tone=1+0.07*R["nz"][...,None]
    gy,gx=np.gradient(R["h"]*U,R["px"]); sh=np.clip(1+(gx-gy)*2.5,0.75,1.25)[...,None]
    sh=np.where(R["water"][...,None],1,sh)
    return Image.fromarray(np.clip(c*tone*sh,0,255).astype(np.uint8)[::-1])

if __name__=="__main__":
    names={0.015625:"20 km",0.00390625:"4,9 km",0.0009765625:"1,2 km"}
    for i in range(1,7):
        row=[]
        for z in names:
            R=classify(i,z,q0=1.0); a=Image.open(f"d1/p{i}_{z}.png").convert("RGB").transpose(Image.FLIP_TOP_BOTTOM) if False else Image.open(f"d1/p{i}_{z}.png").convert("RGB")
            row.append((a,render(R)))
            cnt=np.bincount(R["ty"].ravel(),minlength=12)/R["ty"].size*100
            print(f"p{i} {names[z]:7s} "+" ".join(f"{TYPES[k][:6]} {cnt[k]:.0f}" for k in range(12) if cnt[k]>=0.5), f"| HAND p50 {np.percentile(R['hand'],50):.1f} p90 {np.percentile(R['hand'],90):.1f} far p50 {np.percentile(R['far'],50):.0f}")
        W=Image.new("RGB",(3*516,2*516),(20,20,20))
        for k,(a,b) in enumerate(row): W.paste(a,(k*516,0)); W.paste(b,(k*516,516))
        W.save(f"proto_p{i}.png")
