# The rule of the narrows, the rapid, the pool and the eddy, as NarrowRule has it: does it keep the water, straight and in a bend? python eddy.py
import numpy as np
LAM,A1,A2=1.17,.40,.75; D=A2-A1; P=np.polynomial.polynomial
S=lambda x:np.clip(x,0,1)**2*(3-2*np.clip(x,0,1))
# G(t) = integral of 1.25 (1 - a^4) sigma(a) da from A1, a = A1 + D t, sigma = 3t^2 - 2t^3
prof=P.polysub([1],P.polypow([A1,D],4)); g=P.polyint(P.polymul(prof,[0,0,3,-2]))*1.25*D
F0=lambda a:1.25*a-.25*a**5
def G(a): t=np.clip((a-A1)/D,0,1); return P.polyval(t,g)+np.where(a>A2,F0(a)-F0(A2),0)
M=float(G(np.array(1.)))
print('G coefficients t^3..t^8:',[float(f'{v:.17g}') for v in g[3:]]); print('M =',repr(M),' F0(A2) =',repr(float(F0(A2))))
def rule(p,A,f,N,R,u=1.8,h0=3.6):   # p from the entrance of the gorge, in units of 6 widths
    g_=S((p+.4)/.4)*(1-S((p-2)/.12)); full=np.maximum(.3,A*(1-(1-f)*g_)); c=1+N*(full-1)
    out=1+N*(A-1); inn=1+N*(max(.3,A*f)-1); step=max(0,(out-inn)/2); ln=12*step/6
    m=np.minimum(2.2,np.maximum(1,.7*np.sqrt(9.81*h0/c)/u)); r=S((p-1)/.25)*(1-S((p-1.9)/.3)); b=S((p-2.05)/.2)*(1-S((p-2.35)/.6))
    k=(1+R*r*(m-1))/(1+.65*R*b)
    E=R*min(1,step/.2)*S((p-2)/.15)*(1-S((p-2.15-.65*ln)/(.35*ln))) if ln>0 else 0*p
    return c,k,E
def V(a,E): s=S((np.abs(a)-A1)/D); return (1-LAM*E*s)/(1-LAM*E*M)
if __name__=='__main__':
    a=np.linspace(-1,1,200001); pr=1.25*(1-a**4)
    for E in (0,.5,1): v=V(a,E); print(f'E {E}: water through the section {np.trapezoid(pr*v,a)/2:.6f}; bank/jet {v[-1]/v[len(a)//2]:.3f}; share of the width that goes back {np.mean(v<0):.2f}')
    p=np.linspace(-1,8.5,95001); c,k,E=rule(p,1,.45,1,1)
    fall=np.where((p>1)&(p<2.2),1,0); print('narrowest',c.min().round(3),' fastest',k.max().round(2),' pool depth x',(1/k).max().round(2),'at',((p[np.argmax(1/k)]-2)*6).round(1),'widths after the gorge')
    # Divergence of depth x speed on a grid, straight and round a bend of 6 widths of radius (river coordinates: arc and offset)
    w0=150.; h0=3.6; U=1.8; s=np.linspace(1.6,3.2,1601); n=np.linspace(-.7,.7,701)*w0; ds=(s[1]-s[0])*6*w0; dn=n[1]-n[0]
    c,k,E=rule(s,1,.45,1,1); c=c[:,None]; E=E[:,None]; dc=np.gradient(c[:,0],s)[:,None]/6; dE=np.gradient(E[:,0],s)[:,None]/(6*w0); W=w0*c; A=2*n[None]/W; ab=np.abs(A); inn=ab<1
    J=1/(1-LAM*E*M); vv=V(A,E); q=U*h0/c*1.25*(1-ab**4)           # mean speed x depth
    qs=q*vv; Gs=np.where(inn,G(np.minimum(ab,1)),0); br=J*M*(F0(ab)-LAM*E*Gs)-Gs
    qn=q*vv*A*dc/2-np.sign(A)*U*h0*w0/2*LAM*dE*J*br
    for name,R in (('straight',np.inf),('bend of 6 widths',6*w0),('bend of 3 widths',3*w0)):
        lame=1-n[None]/R
        div=np.gradient(qs,ds,axis=0)+np.gradient(qn*lame,dn,axis=1); ok=ab<.93
        print(f'{name}: net gain of water, mean |div| x width / flow: {np.mean(np.abs(div[ok]))*w0/(U*h0):.4f}')
    # A swimmer 0.85 out of the middle, just past the gorge, and one in the middle
    for a0 in (.85,0.):
        x,y=2.3*6*w0,a0*w0*.5; x0=x
        for _ in range(600):
            i=np.clip(np.searchsorted(s,x/(6*w0)),0,len(s)-1); j=np.clip(np.searchsorted(n,y),0,len(n)-1); d=max(q[i,j]/U,.05); x+=.2*qs[i,j]/d; y+=.2*qn[i,j]/d
        print(f'swimmer at {a0} of the half width: {x-x0:+.0f} m along the river after 2 min, from {a0:.2f} to {y/(w0*.5):.2f}')
