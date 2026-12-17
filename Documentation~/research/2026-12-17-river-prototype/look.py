import numpy as np, sys
KM=90/8*111.2
def load(f):
    R=[];cur=None;head=None
    for line in open(f):
        p=line.split()
        if p[0]=="origin": head=dict(ox=float(p[1]),oy=float(p[2]),z=float(p[4]),frm=float(p[6]),steps=int(p[8]))
        elif p[0]=="reach": cur=dict(x0=int(p[1]),y0=int(p[2]),shift=float(p[3])); R.append(cur)
        else: cur[p[0]]=np.array([float(v) for v in p[1:]])
    return head,R
for i in sys.argv[1:]:
    for z in ("0.00390625","0.0009765625"):
        h,R=load(f"rd/r{i}_{z}_reaches.txt"); n=512
        print(f"win {i} z {z} origin {h['ox']:.5f} {h['oy']:.5f} from {h['frm']} steps {h['steps']} reaches {len(R)}")
        for r in R:
            wx=(r['x0']+r['x'])/32+r['shift']; wy=(r['y0']+r['y'])/32-8
            px=(wx-h['ox'])*n/h['z']; py=(wy-h['oy'])*n/h['z']
            ins=(px>-50)&(px<n+50)&(py>-50)&(py<n+50)
            seg=np.hypot(np.diff(wx),np.diff(wy))*KM*1000
            q=np.interp(r['u'],np.arange(len(r['water'])),r['water'])
            print(f"   pts {len(wx)} in/near picture {ins.sum()} seg m p50 {np.median(seg):.0f} max {seg.max():.0f} Q {q.min():.0f}-{q.max():.0f} width5sqrtQ {5*np.sqrt(q.max()):.0f} m old {len(r['oldEnd'])} loops {len(r['loopEnd'])} oldpts {len(r['oldX'])}")
