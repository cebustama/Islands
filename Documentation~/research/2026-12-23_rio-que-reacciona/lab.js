(function(){
  const $=i=>document.getElementById(i),cv=$('cv'),pf=$('pf'),nf=new Intl.NumberFormat('es-ES',{maximumFractionDigits:1}),n0=new Intl.NumberFormat('es-ES',{maximumFractionDigits:0});
  const L=60,G0=24,G1=36;let modo='BR',ver='hondura';                    // widths along; the gorge
  const ss=(a,b,t)=>{t=Math.max(0,Math.min(1,(t-a)/(b-a)));return t*t*(3-2*t)},cl=(v,a,b)=>Math.max(a,Math.min(b,v));
  function rule(){
    const N=+$('n').value,rel=Math.pow(10,+$('s').value),hard=+$('h').value,Q=Math.pow(10,+$('q').value),W=5*Math.sqrt(Q),H=.27*Math.pow(Q,.375);
    const A=cl((1.12-.25*hard)*Math.pow(rel,-3/16),.3,1.2),on=modo!=='hoy',gor=modo==='B'||modo==='BR',R=modo==='BR';
    const inG=x=>gor?ss(G0-1.5,G0+1.5,x)*(1-ss(G1-1,G1+1,x)):0;
    const c=x=>on?1+N*(cl(A*(1-.52*inG(x)),.3,1.2)-1):1;
    const U=Q/(W*H),cg=c((G0+G1)/2),jump=(c(G1+6)-cg)/2,eL=R?4*jump*3:0;  // eddy: 12 steps, the expressive end
    const pool=x=>R?1+.65*N*ss(G1-1,G1+2,x)*(1-ss(G1+2,G1+6,x)):1;
    const rap=x=>R?N*ss(G0-1,G0+1,x)*(1-ss(G0+4,G0+6,x)):0;
    const h=x=>H/c(x)*pool(x)/(1+rap(x)*1.2),u=x=>Q/(W*c(x)*h(x));      // the water is kept at every x
    return{N,Q,W,H,A,c,h,u,U,R,jump,eL,cg};
  }
  const cs=k=>getComputedStyle(document.documentElement).getPropertyValue(k).trim();
  const fit=(k,ch)=>{const w=k.clientWidth,r=Math.min(2,devicePixelRatio||1);k.width=w*r;k.height=ch*r;k.style.height=ch+'px';const x=k.getContext('2d');x.setTransform(r,0,0,r,0,0);return[x,w,ch,r]};
  const mix=(a,b,t)=>a.map((v,i)=>v+(b[i]-v)*t);
  function draw(){
    const r=rule();$('on').value=nf.format(r.N*100)+' %';$('os').value='× '+nf.format(Math.pow(10,+$('s').value));$('oh').value=n0.format(100*$('h').value)+' %';$('oq').value=n0.format(r.Q);
    const cw=cv.clientWidth,[x,w,ch]=fit(cv,Math.max(150,Math.min(250,cw*.3))),k=w/L,wide=3*k;
    x.fillStyle=cs('--tierra');x.fillRect(0,0,w,ch);
    const mid=t=>ch/2+Math.sin(t/L*6.28)*ch*.13;
    for(let px=0;px<w;px++){const t=px/k,half=wide*r.c(t)/2,h=r.h(t),u=r.u(t),e=t-36,ed=r.eL>0&&e>0&&e<r.eL?Math.sin(Math.PI*e/r.eL):0;
      for(let y=-half;y<half;y+=2){const v=y/half,d=1.25*(1-v*v*v*v),back=ed>0&&Math.abs(v)>1-.36*ed;let col;
        if(ver==='hondura')col=mix([150,196,190],[14,48,82],cl(h*d/(r.H*4),0,1));
        else col=back?[214,96,30]:mix([176,206,200],[20,60,110],cl(u*Math.sqrt(d)/(r.U*2.4),0,1));
        x.fillStyle='rgb('+col.map(Math.round)+')';x.fillRect(px,mid(t)+y,1.5,2.5)}}
    x.font='600 14px Barlow, sans-serif';x.fillStyle=cs('--fg');
    if(r.N>0&&(modo==='B'||modo==='BR')){x.fillText('garganta',G0*k,20);if(r.R){x.fillText('rápido',G0*k,ch-10);x.fillText('poza',38*k,ch-10)}}
    const[p,pw,ph]=fit(pf,120),top=16,bot=ph-20,mh=r.H*6.2,mu=r.U*2.8;p.font='600 13px Barlow, sans-serif';
    p.strokeStyle=cs('--line');p.beginPath();p.moveTo(0,bot);p.lineTo(pw,bot);p.stroke();
    for(const[f,m,c,l,lx]of[[r.h,mh,'--agua2','hondura media',8],[r.u,mu,'--ember','velocidad media',120]]){p.strokeStyle=cs(c);p.lineWidth=2.5;p.beginPath();for(let i=0;i<=pw;i+=2){const Y=bot-(bot-top)*Math.min(1,f(i/pw*L)/m);i?p.lineTo(i,Y):p.moveTo(i,Y)}p.stroke();p.fillStyle=cs(c);p.fillText(l,lx,ph-4)}
    const g=30,row=[['Ancho en la garganta',n0.format(r.W*r.c(g))+' m'],['Hondura media ahí',nf.format(r.h(g))+' m'],['Velocidad del rápido',nf.format(r.u(26))+' m/s'],['Cruzar a nado',nf.format(r.W*r.c(g)/.4/60)+' min'],['NoiseLab hoy',n0.format(r.W)+' × '+nf.format(r.H)+' m, '+nf.format(r.U)+' m/s']];
    if(modo==='hoy'||modo==='A')row[0][0]='Ancho a mitad del tramo';if(!r.R)row[2][0]='Velocidad media';
    $('read').replaceChildren(...row.map(([a,b])=>{const d=document.createElement('div'),s=document.createElement('span'),t=document.createElement('b');s.textContent=a;t.textContent=b;d.append(t,s);return d}));
  }
  const grp=(id,L,get,set)=>{const ps=()=>[...$(id).children].forEach((b,i)=>b.setAttribute('aria-pressed',String(L[i][0]===get())));
    $(id).replaceChildren(...L.map(([v,t])=>{const b=document.createElement('button');b.type='button';b.textContent=t;b.onclick=()=>{set(v);ps();draw()};return b}));ps()};
  grp('modo',[['hoy','Hoy'],['A','A. Suave'],['B','B. Con gargantas'],['BR','B con rápido y poza']],()=>modo,v=>modo=v);
  grp('ver',[['hondura','Pintar hondura'],['corriente','Pintar corriente']],()=>ver,v=>ver=v);
  for(const i of['n','s','h','q']){$(i).addEventListener('input',draw);$(i).addEventListener('keydown',e=>e.stopPropagation())}
  $('resB').textContent='Gargantas en el 2,6 % del recorrido, con entre 0,3 y 0,6 veces el ancho de hoy. En los ríos de más de 1.000 m³/s, una cada 115 km';
  const B=[['Itata, Coelemu',24.6],['Maule, Forel (intervenido)',7.2],['Biobío, desembocadura',7.1],['Aconcagua',5.6],['Maipo',3.3],['Loa, Lequena',1.9],['Baker',1.8],['Congo, para comparar',1.8]];
  $('bar').replaceChildren(...B.map(([t,v])=>{const d=document.createElement('div'),a=document.createElement('span'),b=document.createElement('i'),c=document.createElement('b');d.className='br';a.textContent=t;b.style.width=v/24.6*100+'%';c.textContent='× '+nf.format(v);const z=document.createElement('div');z.append(b);d.append(a,z,c);return d}));
  new ResizeObserver(draw).observe(cv.parentElement);matchMedia('(prefers-color-scheme: dark)').addEventListener('change',draw);
  new MutationObserver(draw).observe(document.documentElement,{attributes:true,attributeFilter:['data-theme']});
  window.__rule=rule;draw();
})();
