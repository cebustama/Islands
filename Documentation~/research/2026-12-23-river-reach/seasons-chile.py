import csv,sys,glob,re,collections
at=glob.glob(sys.argv[1]+'/x_camels_at/**/*.txt',recursive=True)[0]
q=glob.glob(sys.argv[1]+'/x_camels_q3/**/*.txt',recursive=True)[0]
A={}
R=[[c.strip().strip('"').strip() for c in l.rstrip('\n').split('\t')] for l in open(at,encoding='utf-8-sig',errors='replace')]
hdr=R[0]; print(len(hdr),[r[0] for r in R][:12])
A={r[0]:dict(zip(hdr[1:],r[1:])) for r in R}
pat=re.compile(r'maule|biob|baker|loa |loa$|aconcagua|maipo|futaleuf|valdivia|calle calle|itata|bueno|copiap|elqui|pascua|imperial|cautin|tolten|huasco|cisnes|puelo|lauca',re.I)
rd=csv.reader(open(q),delimiter='\t'); h=next(rd)
ids=[x.strip().strip('"').strip() for x in h[1:]]; S=[collections.defaultdict(lambda:collections.defaultdict(list)) for _ in ids]
for r in rd:
    d=r[0]
    if not re.match(r'\d{4}-\d\d-\d\d',d): continue
    if d<'1979': continue
    y,m=int(d[:4]),int(d[5:7])
    for i,v in enumerate(r[1:]):
        v=v.strip().strip('"').strip()
        if v: S[i][m][y].append(float(v))
out=[]
for i,g in enumerate(ids):
    mm=[];n=99
    for m in range(1,13):
        ys=[sum(v)/len(v) for v in S[i][m].values() if len(v)>=20]
        n=min(n,len(ys)); mm.append(sum(ys)/len(ys) if ys else None)
    if n<8: continue
    nm=A['gauge_name'][g]; 
    hi,lo=max(mm),min(mm)
    out.append((g,nm,A['gauge_lat'][g],A['area'][g],n,sum(mm)/12,mm.index(hi)+1,hi,mm.index(lo)+1,lo,hi/lo if lo>0 else None,A.get('interv_degree',{}).get(g),A.get('big_dam',{}).get(g)))
for o in out:
    if pat.search(o[1]) and float(o[3])>1500: print('|'.join(str(round(x,2)) if isinstance(x,float) else str(x) for x in o))
import statistics as st
def lat(o): return float(o[2])
for a,b,n in((-30,-17,'arid'),(-34,-30,'nival30-34'),(-38,-34,'34-38'),(-42,-38,'38-42'),(-56,-42,'<-42')):
    v=sorted(o[10] for o in out if a<=lat(o)<b and o[10] and (o[11] or '9') not in('','NA') and float(o[11])<0.1)
    k=len(v)
    if k: print(n,k,[round(v[int(p*(k-1))],2) for p in(.1,.25,.5,.75,.9)])
