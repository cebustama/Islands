import sys,collections
w={'1147010':'Congo Kinshasa','3629000':'Amazonas Obidos','3206720':'Orinoco P.Angostura','2469260':'Mekong Pakse','2969100':'Mekong Mukdahan','2846800':'Ganges Farakka','1134100':'Niger Koulikoro','4207900':'Fraser Hope','6217100':'Guadalquivir Alcala','4152450':'Colorado Lees Ferry','6939050':'Rodano Chancy','6139100':'Rodano Beaucaire'}
S=collections.defaultdict(lambda:collections.defaultdict(list))
for f in ('GRDC663TimeSeries.txt','GRDC1347TimeSeries.txt'):
    for l in open(sys.argv[1]+'/'+f):
        p=[x.strip('"') for x in l.rstrip().split('\t')]
        if p[0] in w and f.startswith('GRDC663'): S[p[0]][p[1][-2:]].append((p[1][:4],float(p[4])))
for k,m in S.items():
    a={i:sum(x[1] for x in v)/len(v) for i,v in m.items()}
    hi=max(a,key=a.get);lo=min(a,key=a.get)
    print(w[k],len(a),'n',min(map(len,m.values())),m['01'][:2],hi,round(a[hi]),lo,round(a[lo]),round(a[hi]/a[lo],2))
