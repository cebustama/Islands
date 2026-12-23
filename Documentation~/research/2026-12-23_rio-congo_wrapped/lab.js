(function(){
  const $=i=>document.getElementById(i),cv=$('cv'),x=cv.getContext('2d'),nf=new Intl.NumberFormat('es-ES',{maximumFractionDigits:1}),n0=new Intl.NumberFormat('es-ES',{maximumFractionDigits:0});
  // Medidas: Oberg y otros 2009, tabla 1 [nombre, Q, ancho, hondura media, máxima, velocidad media]
  const M=[['Luozi',35800,2190,12,24,1.39],['Bulu, una',36800,388,44,79,2.15],['Bulu, otra',34200,429,62,102,1.28],['Pioka',36700,1460,75,118,.33]];
  const W=q=>5*Math.sqrt(q),H=q=>.27*Math.pow(q,.375);let sel=2;
  const PR=[['NoiseLab hoy',null],...M.map(m=>[m[0],m])];
  $('pre').replaceChildren(...PR.map(([t,m],i)=>{const b=document.createElement('button');b.type='button';b.textContent=t;b.onclick=()=>{
    if(!m){$('c').value=1;$('p').value=1;sel=-1}else{const c=m[2]/W(m[1]);$('q').value=m[1];$('c').value=c;$('p').value=m[3]/(H(m[1])*Math.pow(c,-2/3));sel=i-1}draw()};return b}));
  function draw(){
    const q=+$('q').value,c=+$('c').value,p=+$('p').value,w=W(q)*c,h=H(q)*Math.pow(c,-2/3)*p,v=q/(w*h),deep=1.65*h,m=sel>=0?M[sel]:null;
    $('oc').value='× '+nf.format(c);$('op').value='× '+nf.format(p);$('oq').value=n0.format(q);
    const cw=cv.clientWidth,ch=Math.max(120,Math.min(210,cw*.26)),r=devicePixelRatio||1;cv.width=cw*r;cv.height=ch*r;cv.style.height=ch+'px';x.setTransform(r,0,0,r,0,0);
    const st=getComputedStyle(document.documentElement),col=k=>st.getPropertyValue(k).trim(),k=cw/2500,top=30,mid=cw/2;
    x.fillStyle=col('--roca');x.fillRect(0,top,cw,ch);
    const f=u=>Math.min(1.65,1.25*1.32*(1-u*u*u*u)); // media ~1,3 en el dibujo: solo forma
    const sec=(ww,d)=>{x.beginPath();x.moveTo(mid-ww*k/2,top);for(let i=0;i<=60;i++){const u=-1+i/30;x.lineTo(mid+u*ww*k/2,top+d*k*f(u)/1.65)}x.closePath()};
    sec(w,deep);x.fillStyle=col('--agua');x.fill();
    sec(W(q),1.65*H(q));x.setLineDash([5,4]);x.lineWidth=1.5;x.strokeStyle=col('--fg');x.stroke();x.setLineDash([]);
    x.fillStyle=col('--fg');x.font='13px Barlow, sans-serif';x.fillText('Discontinua: NoiseLab con la misma agua',8,18);
    x.fillStyle='#f3ead6';x.fillRect(12,ch-14,500*k,3);x.fillText('500 m',12,ch-20);
    const f2=[['Ancho',n0.format(w)+' m'],['Hondura media',n0.format(h)+' m'],['Lo más hondo',n0.format(deep)+' m'],['Velocidad media',nf.format(v)+' m/s'],['Cruzar a nado',n0.format(w/.4/60)+' min']];
    $('read').replaceChildren(...f2.map(([a,b])=>{const d=document.createElement('div'),s=document.createElement('span'),t=document.createElement('b');s.textContent=a;t.textContent=b;d.append(t,s);return d}));
    if(m){const d=document.createElement('p');d.textContent='Medido en '+m[0]+': '+n0.format(m[2])+' m de ancho, '+m[3]+' m de media, '+m[4]+' m lo más hondo, '+nf.format(m[5])+' m/s.';$('read').append(d)}
    [...$('pre').children].forEach((b,i)=>b.setAttribute('aria-pressed',String(i-1===sel)));
  }
  for(const i of['c','p','q']){$(i).addEventListener('input',()=>{sel=-2;draw()});$(i).addEventListener('keydown',e=>e.stopPropagation())}
  new ResizeObserver(draw).observe(cv.parentElement);matchMedia('(prefers-color-scheme: dark)').addEventListener('change',draw);
  new MutationObserver(draw).observe(document.documentElement,{attributes:true,attributeFilter:['data-theme']});
  window.__rio={W,H,M};draw();
  const G=[['0053','Los dos cruces del ecuador','fuera'],['0155','Congo y Amazonas comparados','fuera'],['0750','Rápidos de Boyoma y pescadores','i 3574 · Places'],['0814','Grabado: trípodes wagenia','i 3575 · Places'],['0825','Trípodes wagenia hoy','i 3576 · Places'],['0832','Nasa de mimbre en la corriente','i 3577 · Tools'],['0852','Río en la selva (sin rótulo de lugar)','fuera'],['1045','El tramo navegable','fuera'],['1625','Canoas en la ribera (sin rótulo de lugar)','fuera'],['1715','Malebo Pool desde el espacio','i 3578 · Terrain'],['1748','Embudo de 14 km a 250 m','fuera'],['1839','«La presión taladra»','fuera'],['1850','La sonda del USGS, 2008','fuera'],['1936','Perfil del lecho','fuera'],['2021','«Direcciones opuestas»','fuera'],['2041','El cíclido ciego','i 3579 · Creatures'],['2426','Cañón submarino','fuera'],['2514','Avalancha de 2020','fuera'],['2545','Rápidos de Inga','i 3580 · Places']];
  $('gal').replaceChildren(...G.map(([t,d,z])=>{const f=document.createElement('figure'),i=document.createElement('img'),c=document.createElement('figcaption'),b=document.createElement('b');i.src='g/'+t+'.jpg';i.alt=d;i.loading='lazy';b.textContent=t.slice(0,2)+':'+t.slice(2)+' · '+z;c.append(b,document.createElement('br'),d);f.append(i,c);return f}));
})();
