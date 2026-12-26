(()=>{const $=i=>document.getElementById(i),css=n=>getComputedStyle(document.documentElement).getPropertyValue(n).trim(),quieto=matchMedia('(prefers-reduced-motion:reduce)').matches;
const lienzo=c=>{const r=c.getBoundingClientRect(),d=devicePixelRatio||1,w=Math.max(1,r.width),h=Math.max(1,r.height);if(c.width!==Math.round(w*d)||c.height!==Math.round(h*d)){c.width=Math.round(w*d);c.height=Math.round(h*d)}const g=c.getContext('2d');g.setTransform(d,0,0,d,0,0);g.clearRect(0,0,w,h);return[g,w,h]};
const flecha=(g,x,y,ux,uy,s)=>{g.beginPath();g.moveTo(x+ux*s,y+uy*s);g.lineTo(x-ux*s*.8-uy*s*.6,y-uy*s*.8+ux*s*.6);g.lineTo(x-ux*s*.35,y-uy*s*.35);g.lineTo(x-ux*s*.8+uy*s*.6,y-uy*s*.8-ux*s*.6);g.closePath();g.fill()};
const veo=(c,f)=>{let on=false;new IntersectionObserver(e=>{on=e[0].isIntersecting;f()},{threshold:.3}).observe(c);return()=>on};
/* bandada */
{const c=$('cb'),K=['junta','rumbo','evita','centro'],P=[['Las tres',[4,1,2,.3]],['Solo juntarse',[4,0,0,0]],['Solo rumbo',[0,1,0,0]],['Solo evitarse',[0,0,2,0]]];let A,anda=!quieto,raf=0;
const o=()=>Object.fromEntries(K.map(k=>[k,+$('b-'+k).value]));
const pon=()=>{const v=o();K.forEach(k=>$('v-'+k).textContent=v[k].toFixed(1));[...$('bp').children].forEach((b,i)=>b.setAttribute('aria-pressed',K.every((k,j)=>v[k]===P[i][1][j])))};
const dib=()=>{const[g,w,h]=lienzo(c),e=Math.min(w,h)/36;g.fillStyle=css('--ember');for(const a of A)flecha(g,w/2+a.x*e,h/2+a.y*e,a.ux,a.uy,5.5)};
const otra=()=>{A=Bandada.nueva(150,(Math.random()*1e6|0)+1);dib()};
const bucle=()=>{raf=0;if(!anda||!ve())return;Bandada.paso(A,o(),1/60);dib();raf=requestAnimationFrame(bucle)};
const sigue=()=>{if(!raf)raf=requestAnimationFrame(bucle)};const ve=veo(c,sigue);
P.forEach(([n,v])=>{const b=document.createElement('button');b.type='button';b.textContent=n;b.onclick=()=>{K.forEach((k,i)=>$('b-'+k).value=v[i]);pon();otra();sigue()};$('bp').append(b)});
K.forEach((k,i)=>{$('b-'+k).value=P[0][1][i];$('b-'+k).addEventListener('input',pon);$('b-'+k).addEventListener('keydown',e=>e.stopPropagation())});
const pa=()=>$('b-pausa').textContent=anda?'Pausa':'Seguir';$('b-pausa').onclick=()=>{anda=!anda;pa();sigue()};$('b-otra').onclick=()=>{otra();sigue()};pa();pon();otra();addEventListener('resize',dib)}
/* manada */
{const c=$('cm'),R=[['Hoy',{}],['Se juntan al huir',{junta:.25}],['Se juntan y vuelven',{junta:.25,vuelve:12}]],I=[['Sorpresa a 8 m',8],['De lejos, a 35 m',35]];let r=0,ini=0,seed=13,W,H,anda=false,raf=0,antes=0,peor=0,cam=null;
const op=()=>({...R[r][1],far:I[ini][1],chase:30,matas:60,N:400});
const marca=()=>{[...$('mr').children].forEach((b,i)=>b.setAttribute('aria-pressed',i===r));[...$('mi').children].forEach((b,i)=>b.setAttribute('aria-pressed',i===ini))};
const dib=()=>{const[g,w,h]=lienzo(c),X=[...W.a.map(a=>a.x),W.p.x],Y=[...W.a.map(a=>a.y),W.p.y],x0=Math.min(...X),x1=Math.max(...X),y0=Math.min(...Y),y1=Math.max(...Y),q={x:(x0+x1)/2,y:(y0+y1)/2,e:Math.min(w/(x1-x0+16),h/(y1-y0+16),11)};
 cam=cam?{x:cam.x+(q.x-cam.x)*.08,y:cam.y+(q.y-cam.y)*.08,e:cam.e+(q.e-cam.e)*.08}:q;const e=cam.e,px=x=>w/2+(x-cam.x)*e,py=y=>h/2+(y-cam.y)*e;
 g.fillStyle=css('--mata');const i0=Math.max(0,cam.x-w/2/e-1|0),i1=Math.min(W.N-1,cam.x+w/2/e+1|0),j0=Math.max(0,cam.y-h/2/e-1|0),j1=Math.min(W.N-1,cam.y+h/2/e+1|0);
 for(let j=j0;j<=j1;j++)for(let i=i0;i<=i1;i++)if(W.wall[j*W.N+i])g.fillRect(px(i-.5),py(j-.5),e+.6,e+.6);
 g.lineWidth=2;H.forEach(t=>{g.strokeStyle=css('--ember');g.globalAlpha=.35;g.beginPath();t.forEach((p,k)=>k?g.lineTo(px(p[0]),py(p[1])):g.moveTo(px(p[0]),py(p[1])));g.stroke()});g.globalAlpha=1;
 g.fillStyle=css('--ember');W.a.forEach(a=>{const l=Math.hypot(a.fx,a.fy)||1;flecha(g,px(a.x),py(a.y),a.fx/l,a.fy/l,Math.max(8,e*.9))});
 g.fillStyle=css('--teal');g.beginPath();g.arc(px(W.p.x),py(W.p.y),Math.max(6,e*.6),0,7);g.fill();g.font='600 14px sans-serif';g.fillText('tú',px(W.p.x)+11,py(W.p.y)+5);
 const m=[5,10,20,50,100].find(v=>v/Manada.M*e>60)||100,L=m/Manada.M*e;g.fillStyle=g.strokeStyle=css('--fg');g.beginPath();g.moveTo(14,h-14);g.lineTo(14+L,h-14);g.stroke();g.fillText(m+' m',14,h-21)};
const di=()=>{const a=Manada.ancho(W),s=W.t|0;$('md').textContent=`${s} s · de punta a punta, ${a.toFixed(0)} m`+(peor>25?' · se rompió':'')+(W.t>=240?(a>15?' · sigue suelta':' · junta otra vez'):'')};
const nueva=()=>{W=Manada.nueva(seed*7919,op());H=W.a.map(a=>[[a.x,a.y]]);peor=0;cam=null;$('m100').textContent='';marca();dib();di()};
const bucle=t=>{raf=0;if(!anda||!ve())return;if(t-antes>62){antes=t;Manada.tick(W);W.a.forEach((a,i)=>{const h=H[i],u=h[h.length-1];if(u[0]!==a.x||u[1]!==a.y)h.push([a.x,a.y])});peor=Math.max(peor,Manada.solo(W));di();if(W.t>=240){anda=false;pa()}}dib();raf=requestAnimationFrame(bucle)};
const sigue=()=>{if(!raf&&anda)raf=requestAnimationFrame(bucle)};const ve=veo(c,sigue);const pa=()=>$('m-go').textContent=anda?'Pausa':W.t>=240?'Repetir':'Empezar';
const lista=(id,L,f)=>L.forEach(([n],i)=>{const b=document.createElement('button');b.type='button';b.textContent=n;b.onclick=()=>{f(i);nueva();anda=true;pa();sigue()};$(id).append(b)});
lista('mr',R,i=>r=i);lista('mi',I,i=>ini=i);$('m-go').onclick=()=>{if(W.t>=240)nueva();anda=!anda;pa();sigue()};$('m-otra').onclick=()=>{seed++;nueva();anda=true;pa();sigue()};
$('m-100').onclick=()=>{let ro=0,su=0;for(let s=1;s<=100;s++){const V=Manada.nueva((seed+s)*7919,op());let m=0;for(let t=0;t<480;t++){Manada.tick(V);m=Math.max(m,Manada.solo(V))}if(m>25)ro++;if(Manada.ancho(V)>15)su++}$('m100').textContent=`De 100 manadas: ${ro} se rompen y ${su} siguen sueltas a los 4 minutos.`};
nueva();pa();addEventListener('resize',dib)}
})();
