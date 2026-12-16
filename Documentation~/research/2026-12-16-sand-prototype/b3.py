from sand import *
from scipy.ndimage import label, maximum_filter, zoom
def noise(shape,sig,seed): 
    z=gf(np.random.RandomState(seed).randn(*shape),sig); return z/z.std()
def B3(k,share=.10,rkm=90,wkm=5.,dmax=.04,top=.003,up=5.,gap=1.0,amount=1.):
    h,w,riv=load(k); t0=time.time(); land=h>=0; R=rkm/KM; W=wkm/KM
    D=edt(~land); far=D>=R+W; C=edt(~far); closed=C>=R
    W16=np.stack([gf(np.kron(a,np.ones((PER,PER))),16) for a in w])
    s=gf(C.clip(0,R+3*W),4); gy,gx=np.gradient(-s); g=np.hypot(gx,gy)+1e-9; nx,ny=gx/g,gy/g
    q=drift(nx,ny,W16); mag=np.abs(q)/np.percentile(np.abs(q),98); tx,ty=-ny*np.sign(q),nx*np.sign(q)
    # where the drift slows down, sand piles up: converging drift makes it wider
    vx,vy=-ny*q,nx*q; conv=-(np.gradient(vx,axis=1)+np.gradient(vy,axis=0)); conv=gf(conv,6); conv/=np.abs(conv[closed&(C<R+W)]).std()+1e-9
    wid=W*np.clip(.62+.22*conv+.12*noise(h.shape,9,7),.34,1.35)
    back=gf((closed&~land&(C>R+W*1.3)&(D>2.5))*1.,3)>.10                 # water behind: a lagoon
    open_=(noise(h.shape,5,11)>gap)&back                          # mouths of the lagoons
    band=closed&~land&((C<R+wid)|((D<3.2)&(C<R+W*1.6)&~back))&(-h<dmax)&~open_
    cost=np.zeros(h.shape); own=np.full(h.shape,-1); left=[a[2]*share*amount*PER*PER for a in riv]; tot=list(left); hp=[]; laid=np.zeros(h.shape,bool)
    yy,xx=np.nonzero(closed&~land&(C<R+W)); reach=closed&~land&(C<R+1.7*W)
    for i,(x,y,v) in enumerate(riv):
        j=np.argmin((xx-x)**2+(yy-y)**2); heapq.heappush(hp,(0.,yy[j],xx[j],i))
    while hp:
        c,y,x,i=heapq.heappop(hp)
        if own[y,x]>=0 or left[i]<=0:
            if own[y,x]>=0 and own[y,x]!=i and left[i]>0: left[own[y,x]]+=left[i]; left[i]=0
            continue
        own[y,x]=i; thin=np.clip(left[i]/(.18*tot[i]),.3,1)
        if band[y,x] and (C[y,x]<R+max(1.2,wid[y,x]*thin) or D[y,x]<3.2): left[i]-=-h[y,x]+top; laid[y,x]=True
        for dy in (-1,0,1):
            for dx in (-1,0,1):
                Y,X=y+dy,x+dx
                if (dx or dy) and 0<=Y<N and 0<=X<N and (reach[Y,X] or (D[Y,X]<2 and not land[Y,X])) and own[Y,X]<0:
                    l=np.hypot(dx,dy); al=(dx*tx[y,x]+dy*ty[y,x])/l; heapq.heappush(hp,(c+l*(1 if al>-.2 else 1+up*min(1,mag[y,x])*-al)*(1 if band[Y,X] else 1.5),Y,X,i))
    sand=laid; wet=(h<0)&~sand; lab,_=label(wet); big=lab[far].max() if far.any() else 0; lag=closed&wet&(edt(~sand)<16)&(C>R+1)
    return h,sand,lag,riv,left,tot,time.time()-t0
def show(h,sand,lag,riv,px,box):
    x0,y0,n=box; f=px//n if px>=n else 1
    cut=lambda a:a[y0:y0+n,x0:x0+n]; up=lambda a:np.clip(zoom(cut(a),px/n,order=1),-9,9)
    H=up(h); S=up(gf(sand*1.,.6)); L=up(gf(lag*1.,1.2)); d=np.clip(-H/.08,0,1)[...,None]
    im=np.where((H<0)[...,None],(1-d)*np.array([190,225,235])+d*np.array([40,90,140]),np.array([170,185,130])-np.clip(H/.3,0,1)[...,None]*60)
    l=(L*(H<0))[...,None]*.55; im=im*(1-l)+l*np.array([120,190,180])
    s=np.clip((S-.42)*8,0,1)[...,None]*(H<0)[...,None]; im=im*(1-s)+s*np.array([246,212,125])
    I=Image.fromarray(im[::-1].astype('u1')); dr=ImageDraw.Draw(I)
    for x,y,v in riv or []:
        x=(x-x0)*px/n; y=px-(y-y0)*px/n; a=4+30*v; dr.ellipse((x-a,y-a,x+a,y+a),outline=(220,40,40),width=2)
    return I
if __name__=='__main__':
    L=[];M=[]
    for k in 'ABE':
        o=B3(k); h,s,l,riv,left,tot,t=o
        print(k,'%.1fs sand %d km2 lagoon %d km2; asked %.2f laid %.2f left %.2f'%(t,s.sum()*KM**2,l.sum()*KM**2,sum(tot),((-h+.003)*s).sum(),sum(left)),flush=True)
        L.append(show(h,s,l,riv,576,(0,0,768)))
        b=dict(A=(270,230,256),B=(380,330,256),E=(150,290,256))[k]; M.append(show(h,s,l,None,576,b))
    sheet(L+M,'b3.png')
