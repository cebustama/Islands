# What the planet grid says of its rivers (seeds 88775, 5, 2026). Reads the arrays written by ClaudeRiverProbe. Use: python slopes.py <dir>
import sys, numpy as np
D=sys.argv[1]; W,H=1024,512; KM=90/8*111.2/32; TALL=8800.0
dx=lambda d: np.where((d>=1)&(d<=3),1,np.where(d>=5,-1,0)); dy=lambda d: np.where((d<=1)|(d==7),-1,np.where((d>=3)&(d<=5),1,0))
pc=lambda v,q=(5,25,50,75,95,99): ' '.join(f'{x:.3g}' for x in np.percentile(v,q))
print(f'cell {KM:.1f} km')
for s in (88775,5,2026):
    r=lambda f,t=np.float32: np.fromfile(f'{D}/{s}_{f}.bin',t)
    flow=r('flow')*96.85916; dir=r('dir',np.int32); fill=np.maximum(0,r('filled')); lake=r('lake',np.int32); sed=r('sedimentAt'); noise=r('noise')
    c=np.where((dir>=0)&(flow>=100))[0]; d=dir[c]; x=(c%W+dx(d))%W; y=c//W+dy(d); ok=(y>=0)&(y<H); c,d,x,y=c[ok],d[ok],x[ok],y[ok]; to=y*W+x
    run=KM*1000*np.where(d%2==1,2**.5,1); drop=(fill[c]-fill[to])*TALL; S=drop/run
    inl=(lake[c]>=0)
    soft=np.exp(-4.5*noise[c]); q=flow[c]
    print(f'\n## {s}: {len(c)} river cells >=100 m3/s, {q.max():.0f} the largest; in lakes {inl.mean():.1%}; negative drops {(drop<-1e-3).sum()}')
    n=~inl; print(' zero slope outside lakes', f'{(S[n]<=1e-7).mean():.1%}')
    print(' percentiles      5 25 50 75 95 99')
    for name,m in (('all',n),('>=1000',n&(q>=1000)),('>=10000',n&(q>=10000))): print(f'  slope {name} ({m.sum()}):',pc(S[m]))
    print('  drop per cell, m:',pc(drop[n])); print('  soft:',pc(soft[n])); print('  sediment, m:',pc(sed[c][n]*TALL))
    # slope against the usual of rivers with the same water: S/S50(Q)
    lq=np.log10(q[n]); ls=np.log10(np.maximum(S[n],1e-6)); a,b=np.polyfit(lq,ls,1); rel=10**(ls-(a*lq+b)); print(f'  fit S = {10**b:.2e} Q^{a:.2f}; S/S(Q):',pc(rel))
    print('  c = (S/fit)^(-3/16):',pc(rel**(-3/16)),'| with soft^(3/16):',pc((soft[n]/rel)**(3/16)))
    # consecutive cells: how much the slope changes from one to the next
    nx=np.full(W*H,-1); nx[c]=np.arange(len(c)); j=nx[to]; k=(j>=0)&n; k[k]&=n[j[k]]
    ra=np.maximum(S[j[k]],1e-6)/np.maximum(S[k],1e-6); print('  slope of the next cell / this one:',pc(ra),'| pairs with a jump over 3x:',f'{((ra>3)|(ra<1/3)).mean():.1%}')
    print('  corr(log slope, log soft):',f'{np.corrcoef(ls,np.log10(soft[n]))[0,1]:.2f}')
