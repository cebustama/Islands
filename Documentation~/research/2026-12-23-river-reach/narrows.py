# Three ways of narrowing a river: against measured sections, and on the rivers of the planet. python narrows.py <dir of the arrays>
import sys, numpy as np
D=sys.argv[1]; W,H=1024,512; KM=90/8*111.2/32; TALL=8800.
w0=lambda q:5*q**.5; h0=lambda q:.27*q**.375
print('MEASURED: section, c, h/h0 | c^-2/3 | c^-1 | pool that is left over with c^-1')
for n,q,w,h in (('Bulu 5',36800,388,44),('Bulu 7',34200,429,62),('Grand Canyon',1373,67,12.2),('Black Canyon, Fraser',1620,83,19.5),('Luozi',35800,2190,12),('Pioka',36700,1460,75)):
    c=w/w0(q); print(f'  {n:22s} {c:.2f}  {h/h0(q):.2f} | {c**(-2/3):.2f} | {1/c:.2f} | {h/h0(q)*c:.2f}')
def val(i,salt):
    k=(i.astype(np.uint32)*np.uint32(0x9E3779B1))^(salt.astype(np.uint32)*np.uint32(0x85EBCA77)); k^=k>>np.uint32(15); k*=np.uint32(0x2C1B3C6D); k^=k>>np.uint32(12); k*=np.uint32(0x297A2D39); k^=k>>np.uint32(15); return (k&np.uint32(0xFFFF))/65535.
for s in (88775,5,2026):
    r=lambda f,t=np.float32: np.fromfile(f'{D}/{s}_{f}.bin',t)
    flow=r('flow').astype(float)*96.85916; dr=r('dir',np.int32); fill=np.maximum(0,r('filled')).astype(float); lake=r('lake',np.int32); noise=r('noise').astype(float)
    c=np.where((dr>=0)&(flow>=100)&(lake<0))[0]; d=dr[c]
    dx=np.where((d>=1)&(d<=3),1,np.where(d>=5,-1,0)); dy=np.where((d<=1)|(d==7),-1,np.where((d>=3)&(d<=5),1,0)); y=c//W+dy; ok=(y>=0)&(y<H)
    c=c[ok]; to=y[ok]*W+(c%W+dx[ok])%W; run=KM*1000*np.where(d[ok]%2==1,2**.5,1); q=flow[c]; S=(fill[c]-fill[to])*TALL/run
    hard=np.clip(.5+noise[c]*1.5,0,1)                       # 0 soft, 1 hard: the noise the erosion uses
    ref=.013*q**-.35; rel=np.clip(S/ref,.1,10)
    A=np.clip((1.12-.25*hard)*rel**(-3/16),.3,1.2)
    # B: A, and in it gorges: one place in each stretch of 60 widths, 12 long, if a die says so; the steeper and harder, the likelier
    w=w0(q); per=60*w; n=np.maximum(1,(run/per)).astype(int); seg=np.repeat(np.arange(len(c)),n); k=np.concatenate([np.arange(m) for m in n])
    p=np.clip(.35*(hard[seg]+.2)*np.clip(rel[seg],0,2)/2,0,.4); die=val(k,c[seg]); g=die<p; deep=.35+.25*val(k,c[seg]+977)
    km=run.sum()/1000
    print(f'\n## {s}: {km:.0f} km of river; A: c 1/5/50/95 %',np.round(np.percentile(A,(1,5,50,95)),2),f'c<0.5 in {np.average(A<.5,weights=run):.1%} of the length')
    big=q[seg]>=1000
    print(f'  B: gorges {g.sum()} = {g.sum()/km*1000:.1f} per 1000 km; {(g*12*w[seg]).sum()/1000/km:.1%} of the length; big rivers {(g&big).sum()/(run[q>=1000].sum()/1e6):.1f} per 1000 km; c in them',np.round(np.percentile((A[seg]*deep)[g].clip(.3),(5,50,95)),2))
    print('  widths of a gorge, m:',np.round(np.percentile((w[seg]*(A[seg]*deep).clip(.3))[g],(5,50,95))),' of the river there:',np.round(np.percentile(w[seg][g],(5,50,95))))
    # C: Manning, n 0.035, width as A
    hC=(.035*q/(w*A*np.sqrt(np.maximum(S,1e-6))))**.6; print('  C/today depth, 1/5/50/95/99 %:',np.round(np.percentile(hC/h0(q),(1,5,50,95,99)),2),'| A with c^-1:',np.round(np.percentile(1/A,(1,5,50,95,99)),2))
    assert np.allclose(w*A*(h0(q)/A)*(q/(w*h0(q))),q)
