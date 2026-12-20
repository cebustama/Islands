import math
def annual(lat_deg, slope_deg, facing, tau=None):
    # northern-hemisphere convention: facing 'eq' = toward equator (south), 'pole', 'east'
    L=math.radians(lat_deg); s=math.radians(slope_deg)
    # normal in (east, north, up)
    if facing=='eq': n=(0,-math.sin(s),math.cos(s))
    elif facing=='pole': n=(0,math.sin(s),math.cos(s))
    elif facing=='east': n=(math.sin(s),0,math.cos(s))
    else: n=(0,0,1)
    tot=0
    for d in range(365):
        dec=math.radians(23.44)*math.sin(2*math.pi*(d-80)/365)
        for k in range(0,1440,5):
            h=math.radians((k/1440*360)-180)
            up=math.sin(L)*math.sin(dec)+math.cos(L)*math.cos(dec)*math.cos(h)
            if up<=0: continue
            east=-math.cos(dec)*math.sin(h)
            north=math.cos(L)*math.sin(dec)-math.sin(L)*math.cos(dec)*math.cos(h)
            c=n[0]*east+n[1]*north+n[2]*up
            if c<=0: continue
            t=1 if tau is None else tau**(1/max(up,0.05))
            tot+=c*t
    return tot
for tau in (None,0.75):
  print('tau',tau)
  for lat in (0,10,20,33,50):
    f=annual(lat,0,'flat',tau)
    for s in (5,10,20,30):
        e=annual(lat,s,'eq',tau)/f; p=annual(lat,s,'pole',tau)/f; ea=annual(lat,s,'east',tau)/f
        print(lat,s,'eq %+.1f%% pole %+.1f%% east %+.1f%% eq/pole %.2f'%((e-1)*100,(p-1)*100,(ea-1)*100,e/p))
# equinox-noon dot product
for lat in (33,50):
    for s in (5,10,20,30):
        print('noon-equinox',lat,s, math.cos(math.radians(lat-s))/math.cos(math.radians(lat)), math.cos(math.radians(lat+s))/math.cos(math.radians(lat)))
# McCune eq3 at 40N 
def eq3(L,S,A):
    L,S,A=map(math.radians,(L,S,A)); return 0.339+0.808*math.cos(L)*math.cos(S)-0.196*math.sin(L)*math.sin(S)-0.482*math.cos(A)*math.sin(S)
for lat in (33,50):
    f=eq3(lat,0,0)
    for s in (5,10,20,30):
        print('eq3',lat,s,'eq %+.1f%% pole %+.1f%%'%((eq3(lat,s,180)/f-1)*100,(eq3(lat,s,0)/f-1)*100))
