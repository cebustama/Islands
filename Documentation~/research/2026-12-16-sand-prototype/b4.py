from b3 import *
L=[]
for k in 'ABE':
    for a in (.05,.15,.5):
        h,s,l,riv,left,tot,t=B3(k,amount=a); print(k,a,'sand %d km2 lagoon %d; asked %.2f laid %.2f left %.2f'%(s.sum()*KM**2,l.sum()*KM**2,sum(tot),((-h+.003)*s).sum(),sum(left)),flush=True)
        L.append(show(h,s,l,riv,576,dict(A=(190,130,512),B=(256,200,512),E=(0,220,512))[k]))
sheet(L,'b4.png')
