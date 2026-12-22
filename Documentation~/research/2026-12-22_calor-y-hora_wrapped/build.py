# Arma index.html: la plantilla de abajo, los datos de la batería (datos.json) y el módulo de respuestas del skill capturar.
import json
K='C:/Users/cebus/.claude/skills/capturar/'
R=lambda p:open(p,encoding='utf-8').read()
def vid(k,cap,modo='hora'): return f'<figure><video id="v-{k}" data-k="{k}" data-modo="{modo}" src="media/{k}.mp4" poster="media/{k}.jpg" muted loop playsinline controls preload="none"></video><p class="lee" id="l-{k}">&nbsp;</p><figcaption>{cap}</figcaption></figure>'
def img(k,cap,alt): return f'<figure><img src="media/{k}.png" alt="{alt}" loading="lazy"><figcaption>{cap}</figcaption></figure>'
def par(*x): return '<div class="par">'+''.join(x)+'</div>'
def card(id,eye,h,body): return f'<section class="card" id="{id}"><p class="eye">{eye}</p><h2>{h}</h2>{body}</section>'
def bar(n,v,c): return f'<div class="b"><span>{n}</span><i style="width:{v/30*100:.0f}%;background:var(--{c})"></i><b>{str(v).replace(".",",")} °C</b></div>'
C=[]
C.append('''<section class="card" id="portada"><h1>El agua que duele</h1>
<p class="lead">«Las playas de Chile son famosamente MUY frías, incluso en verano. Duelen hasta los huesos.» Lo escribiste hoy. El planeta de NoiseLab ya hacía lo mismo, y ahora se siente al entrar al mar.</p>
<div class="mapa"><img src="media/continent.png" alt="Mapa de la temperatura del mar alrededor de un continente: amarillo y frío en la costa oeste, rojo y cálido en la este"><span class="pin" style="left:25.8%;top:48.5%"><b>11 °C</b> playa fría</span><span class="pin c" style="left:74.2%;top:51.5%"><b>24 °C</b> playa cálida</span></div>
<p>Un mismo continente inventado, dos playas a unos 35° sur. Azul y amarillo es mar frío; rojo, cálido. Avanza con las flechas: cada tarjeta es un cambio, con su video sacado por la batería.</p></section>''')
C.append(card('real','¿Es real?','Nueve grados de diferencia, medidos por satélite',
'<h3>En la Tierra, el mes de agua más cálida</h3>'+bar('Valparaíso, febrero',17.7,'frio')+bar('Cabo de Gata, agosto',25,'calor')+bar('Valencia, agosto',26.9,'calor')+
'<h3>En el planeta, todo el año</h3>'+bar('Playa fría, 36° S',11.4,'frio')+bar('Playa cálida, 35° S',23.9,'calor')+
'<p>Por su latitud, a las dos les tocarían unos 18 °C. Las corrientes le quitan 6 a una y le dan 6 a la otra. En Chile lo hace la corriente de Humboldt, la misma que explica los pingüinos del norte.</p><p class="note">Los números de Cabo de Gata y Valencia varían entre sitios web (de 25 a 27 °C). El planeta no tiene estaciones: 11 °C es su media, y es más frío que Valparaíso en verano.</p>'))
C.append(card('agua','Cambio 1 · El agua','Entrar al mar, en las dos playas',par(vid('cold-walk','Playa fría, a mediodía: 44 pasos mar adentro.','paso'),vid('warm-walk','Playa cálida, el mismo paseo.','paso'))+
'<p>Hasta ahora, quien se metía al agua seguía sintiendo el aire. Ahora siente el agua, tanto más cuanto más le cubre. Un agua de 14 °C se siente como si fueran unos 4, porque el agua roba calor mucho más rápido que el aire.</p><p class="note">Mando <b>Water</b>. Cuánto «duele» es una regla nuestra, exagerada a propósito. Ríos y lagos toman la temperatura media del aire: es una estimación.</p>'))
C.append(card('calor','Cambio 2 · Mapa de calor','Dónde da el sol y dónde no',par(img('noon','Un valle a 4.260 m, a mediodía, como se ve siempre.','Valle con matas verdes y signos'),img('heat-noon','El mismo sitio con <b>Heat</b>.','El valle en gris con tres manchas azules bajo la roca'))+
'<p>Gris es «como a cielo abierto». Las manchas azules son los aleros: a su sombra se está más fresco. De noche se apagan, porque sin sol no hay sombra.</p>'))
C.append(card('fuego','Cambio 2 · Mapa de calor','Fuego y lava',par(img('fire-heat','Dos fogatas y una poza de lava, en el mapa de calor.','Tres focos naranjas y rojos sobre gris'),img('fire-night','Lo mismo, visto a las 22.','De noche, tres luces naranjas'))+vid('dusk','De las 16 a las 23: cae la noche y las fogatas empiezan a alumbrar.')+
'<p>Botones <b>Fire</b> y <b>Lava</b>. Son de prueba: en el juego los pondrá el mundo.</p>'))
C.append(card('hora','Cambio 3 · La hora','Un día entero en 48 fotos',vid('valley-day','El valle, de medianoche a medianoche. Debajo, la temperatura del aire de la ventana.')+
'<p>El sol sale, cruza y se pone según la latitud. La noche oscurece pero deja leer el terreno. Mando <b>Hour</b>; el tiempo aún no corre solo.</p>'))
C.append(card('aire','Cambio 4 · El aire','El valle se congela de noche; la playa, no','<svg id="graf" role="img" aria-label="Temperatura del aire por hora en tres sitios"></svg><p>El valle alto y seco oscila unos 22 grados en un día. Las playas, 5: el mar las templa. Antes, cada sitio tenía la misma temperatura a todas horas.</p><p class="note">Mando <b>Swing</b>. Depende de la distancia al mar, la humedad y la altura.</p>'))
C.append(card('luna','Cambio 5 · La luna','Noches negras y noches claras',vid('moon','Un mes entero, siempre a medianoche.','luna')+'<p>Con luna llena se ve más lejos que con luna nueva. Es sutil: míralo entre el día 0 y el 15. Mando <b>Moon</b>.</p>'))
C.append(card('marea','Cambio 6 · Las mareas','El mar se va y deja 6 metros de fondo',par(vid('tide-day','Una costa encerrada a 56° S, 1,2 km de lado. Un día.'),vid('tide-foot','El mismo día para alguien parado en el fondo.'))+
'<p>Dos pleamares y dos bajamares, con barro y pozas. Donde a mediodía se nada en 3 m de agua, a las 18 se camina. Es el juego de Chiloé: cruzar a pie o esperar.</p><p class="note">Mando <b>Tides</b>. Hasta 6 m en costas encerradas, unos 2 en costa abierta.</p>'))
C.append(card('viva','Cambio 6 · Las mareas','La luna decide cuánto se va',vid('tide-moon','La misma costa, siempre a las 18, durante un mes.','luna')+'<p>Con luna nueva y llena, el mar se retira hasta el fondo. En los cuartos, apenas la mitad del camino. Son las mareas vivas y las muertas.</p>'))
C.append(card('brisa','Cambio 7 · La brisa','El viento cambia de lado al caer la noche',par(vid('cold-day','Playa fría: la brisa viene siempre del mar.'),vid('warm-day','Playa cálida: de día viene del mar; de noche, de tierra.'))+
'<p>Mira la flecha de la esquina. El aire va del lado frío al cálido. Junto a un mar helado, la tierra casi nunca es la fría, así que el viento no se da la vuelta. Esto salió solo de la regla.</p>'+vid('breeze','Playa fría a las 15, en mapa de calor: <b>Breeze</b> de 0 a 2.','brisa')+'<p class="note">Refresca 0,7 °C por cada m/s. La fuerza máxima (7 m/s del mar, 2,5 de tierra) es nuestra. Los árboles paran la mitad.</p>'))
C.append(card('limites','Te cuestiono','Lo que todavía no es verdad',
'<ul><li><b>El mapa de calor engaña un poco en la orilla.</b> Compara con el aire de cada sitio, no entre sitios. Las dos playas salen de un azul parecido; la diferencia está en el número del pie.</li><li><b>No hay verano ni invierno.</b> Tu frase dice «incluso en verano», y el planeta aún no sabe qué es eso.</li><li><b>Sales del agua y el frío se va al instante.</b> El cuerpo no tiene memoria: eso es del juego.</li><li><b>Los ríos se cortan</b> en la costa del mapa cuando baja la marea.</li><li><b>Sin medir en el móvil.</b> En el PC, el agua, el calor, la luz y la marea suman 1 o 2 milisegundos por paso.</li></ul>'))
C.append(card('cuerpo','Propuesta · mundo-islas · empezaría por esta','Que el cuerpo recuerde el frío','<p>Aquí termina lo que hace el <b>sitio</b>. Falta el <b>cuerpo</b>: cada personaje guarda su calor, lo pierde en el agua y lo recupera junto a una fogata.</p><p>Convierte la marea en una decisión: nadar ahora y llegar helado, o esperar la bajamar.</p><p class="note">Hoy: idea tuya, escrita en la nota del mapa de calor. Las reglas del sitio ya se pueden llamar desde fuera. Esfuerzo: código, en el juego.</p>'))
C.append(card('estaciones','Propuesta · Islands','Estaciones','<p>Un mando <b>Season</b>: el sol cambia de altura, los días se alargan y el mar se templa unos grados con retraso. Entonces «frías incluso en verano» se podría probar de verdad.</p><p class="note">Hoy: la cuenta del sol ya admite la inclinación, pero vale siempre 0. Falta el efecto sobre el aire y el mar. Esfuerzo: código.</p>'))
C.append(card('reloj','Propuesta · Islands','Que caminar gaste el tiempo','<p>Cada paso ya tiene su duración en segundos. Sumarla al reloj haría que la marea subiera mientras cruzas.</p><p class="note">Hoy: la hora solo se mueve con el mando. Esfuerzo: código, pequeño.</p>'))
RS=dict(pagina='ISLANDS-CALOR-Y-HORA',items=[dict(sel='#'+s,tipo='oido',id='ver-'+s,titulo=t,pregunta=q) for s,t,q in[
('agua','El agua','¿Te convence cómo baja el número en cada playa?'),('fuego','Fuego y lava','¿Te gustan el color y la luz?'),('hora','El día y la noche','¿La noche se nota y deja leer el terreno?'),('marea','Las mareas','¿Te gusta cómo se retira el mar?'),('brisa','La brisa','¿Se entiende la flecha?')]]+
[dict(sel='#cuerpo',tipo='decide',id='cuerpo',titulo='El calor del cuerpo',accion='lo escribo en el plan de mundo-islas como parte del núcleo del juego, sin programarlo todavía.'),
dict(sel='#estaciones',tipo='decide',id='estaciones',titulo='Estaciones',accion='es el siguiente paso en Islands: investigación corta y mando Season.'),
dict(sel='#reloj',tipo='decide',id='reloj',titulo='Caminar gasta tiempo',accion='lo construyo con un botón para encenderlo; de fábrica, apagado.')])
JS=r'''{
const D=__DATA__,$=i=>document.getElementById(i),n=(x,d=0)=>x.toFixed(d).replace('.',','),hh=h=>{h=h%24;const m=Math.round(h*60);return String(Math.floor(m/60)%24).padStart(2,'0')+':'+String(m%60).padStart(2,'0')};
const lee=(modo,r)=>{const [v,s,a,w,t,b,de]=r,p=[];
 if(modo==='paso')p.push('paso '+n(v)),p.push(w?'agua a '+n(w,2)+' m':'en la arena'),s!=null&&p.push('siente '+n(s)+' °C');
 else if(modo==='luna'){p.push('día '+n(v)+' de la luna')}
 else if(modo==='brisa'){p.push('Breeze '+n(v,1));p.push(b?n(b,1)+' m/s':'sin viento');p.push('siente '+n(s)+' °C')}
 else{p.push(hh(v));a!=null&&p.push('aire '+n(a)+' °C');t!=null&&p.push('marea '+n(t,1)+' m');if(t!=null)p.push(b?'brisa '+n(b,1)+' m/s '+(de==='sea'?'del mar':'de tierra'):'en calma')}
 return p.join(' · ')};
const calma=matchMedia('(prefers-reduced-motion: reduce)').matches,vs=[...document.querySelectorAll('video')];
for(const v of vs){const d=D[v.dataset.k],l=$('l-'+v.dataset.k),f=()=>l.textContent=lee(v.dataset.modo,d[Math.min(d.length-1,Math.floor(v.currentTime*10+.01))]);f();let id;
 const loop=()=>{f();if(!v.paused)id=requestAnimationFrame(loop)};v.addEventListener('play',()=>{cancelAnimationFrame(id);loop()});v.addEventListener('seeked',f)}
const io=new IntersectionObserver(es=>es.forEach(e=>{if(e.isIntersecting&&!calma)e.target.play().catch(()=>{});else e.target.pause()}),{threshold:.35});vs.forEach(v=>io.observe(v));
const g=$('graf'),serie=[['valley-day','Valle alto y seco','var(--sol)'],['warm-day','Playa cálida','var(--calor)'],['cold-day','Playa fría','var(--frio)']];
const pinta=()=>{const W=g.clientWidth||600,H=300,L=34,X=h=>L+(W-L-12)*h/24,Y=t=>H-28-(H-50)*(t+4)/34;g.setAttribute('height',H);g.setAttribute('viewBox',`0 0 ${W} ${H}`);
 let o='';for(const t of[0,10,20,30])o+=`<line x1="${L}" x2="${W-12}" y1="${Y(t)}" y2="${Y(t)}" stroke="currentColor" opacity=".2"/><text x="0" y="${Y(t)+5}">${t}°</text>`;
 for(const h of[0,6,12,18,24])o+=`<text x="${X(h)}" y="${H-6}" text-anchor="${h===24?'end':h?'middle':'start'}">${h} h</text>`;
 const pos={'valley-day':[3.2,-2.6],'warm-day':[1,24],'cold-day':[1,15.8]};
 for(const[k,nom,c]of serie){o+=`<polyline fill="none" stroke="${c}" stroke-width="3.5" stroke-linejoin="round" points="${D[k].map(r=>X(r[0])+','+Y(r[2])).join(' ')}"/><text class="s" x="${X(pos[k][0])}" y="${Y(pos[k][1])}" style="fill:${c}">${nom}</text>`}g.innerHTML=o};
const ro=new ResizeObserver(pinta);ro.observe(g);
}'''.replace('__DATA__',json.dumps(json.load(open('datos.json')),separators=(',',':')))
NAV=r'''{const deck=document.getElementById('deck'),cs=[...deck.children],q=i=>document.getElementById(i);let i=0;
const pt=()=>{q('cuenta').textContent=(i+1)+' de '+cs.length;q('antes').disabled=!i;q('luego').disabled=i===cs.length-1;q('avance').style.width=(i+1)/cs.length*100+'%'};
const ir=n=>{i=Math.max(0,Math.min(cs.length-1,n));deck.scrollTo({left:cs[i].offsetLeft-deck.offsetLeft,behavior:matchMedia('(prefers-reduced-motion: reduce)').matches?'auto':'smooth'});scrollTo({top:0});pt()};
q('antes').onclick=()=>ir(i-1);q('luego').onclick=()=>ir(i+1);
addEventListener('keydown',e=>{if(/TEXTAREA|INPUT|VIDEO/.test(e.target.tagName))return;if(e.key==='ArrowRight'){e.preventDefault();ir(i+1)}if(e.key==='ArrowLeft'){e.preventDefault();ir(i-1)}});
let t;deck.addEventListener('scroll',()=>{clearTimeout(t);t=setTimeout(()=>{i=cs.reduce((b,c,k)=>Math.abs(c.offsetLeft-deck.offsetLeft-deck.scrollLeft)<Math.abs(cs[b].offsetLeft-deck.offsetLeft-deck.scrollLeft)?k:b,0);pt()},90)});pt()}'''
CSS='''
:root{color-scheme:dark;--bg:#0c3440;--ink:#f3f7f5;--linea:#2c5a66;--frio:#7fd0f2;--calor:#ff8f6b;--sol:#f2e08c;--hi:#f2e08c}
*{box-sizing:border-box;min-width:0}
body{margin:0;background:var(--bg);color:var(--ink);font:17px/1.55 "Archivo",system-ui,sans-serif;overflow-x:clip}
main{max-width:1000px;margin:auto;padding:12px max(16px,env(safe-area-inset-right,0px)) 40px max(16px,env(safe-area-inset-left,0px))}
nav{position:sticky;top:0;z-index:3;background:var(--bg);display:flex;align-items:center;gap:10px;padding:10px 0}
nav span{flex:1;text-align:center;font-variant-numeric:tabular-nums}
nav button{font:600 16px "Archivo",sans-serif;min-height:44px;padding:0 18px;color:#0c3440;background:var(--sol);border:0;border-radius:6px;cursor:pointer}nav button:disabled{opacity:.3}
nav i{position:absolute;left:0;bottom:0;height:3px;background:var(--calor)}
:focus-visible{outline:3px solid var(--calor);outline-offset:2px}
.deck{display:flex;overflow-x:auto;scroll-snap-type:x mandatory;gap:32px;align-items:flex-start;scrollbar-width:none}
.card{flex:0 0 100%;scroll-snap-align:start;padding:18px 0}
h1,h2{font-family:"Archivo",sans-serif;font-stretch:118%;font-weight:800;line-height:1.05;margin:0 0 16px;text-wrap:balance}h1{font-size:clamp(38px,7vw,58px)}h2{font-size:clamp(28px,5vw,42px)}
h3{font-size:17px;margin:22px 0 8px}p{margin:0 0 12px;max-width:66ch}.lead{font-size:19px}.eye{color:var(--sol);margin:0 0 6px;font-weight:600}.note{font-size:15px;opacity:.85}
li{margin-bottom:10px;max-width:66ch}ul{padding-left:1.1em}
.mapa{position:relative;margin:18px 0}.mapa img{width:100%;display:block;image-rendering:pixelated}
.pin{position:absolute;transform:translate(6px,-50%);background:#0c3440;color:var(--frio);padding:3px 9px;font-size:14px;line-height:1.25;border-radius:4px;max-width:34%}.pin.c{color:var(--calor);transform:translate(calc(-100% - 8px),-50%)}.pin b{font-size:19px;display:block}
.pin::before{content:"";position:absolute;width:12px;height:12px;border-radius:50%;background:currentColor;border:2px solid #0c3440;left:-13px;top:calc(50% - 8px)}.pin.c::before{left:auto;right:-14px}
.par{display:grid;grid-template-columns:repeat(auto-fit,minmax(min(100%,300px),1fr));gap:18px}
figure{margin:0 0 18px;max-width:620px}figure video,figure img{width:100%;aspect-ratio:1;display:block;background:#06222b;image-rendering:pixelated}
.lee{font-weight:700;font-size:17px;font-variant-numeric:tabular-nums;color:var(--sol);margin:8px 0 2px;min-height:1.6em}figcaption{font-size:15px;padding-top:4px}
.b{display:grid;grid-template-columns:minmax(0,150px) minmax(0,1fr) auto;gap:10px;align-items:center;margin:6px 0}.b i{height:26px;display:block}.b span{font-size:15px}.b b{font-variant-numeric:tabular-nums}
#graf{width:100%;display:block;margin:10px 0 16px}#graf text{fill:currentColor;font-size:14px}#graf .s{font-weight:700;font-size:15px}
'''
html=f'''<!DOCTYPE html><html lang="es"><head><meta charset="utf-8"><title>El agua que duele</title>
<meta name="claude:search" content="Baraja de tarjetas en español con videos y capturas de un generador de mundos: mapa de calor, hora del día, luna, mareas, temperatura del agua y brisa. Se avanza con flechas, se comparan dos playas de un mismo continente inventado y se responde en cada tarjeta. También: wrapped, resumen visual de una función.">
<meta name="viewport" content="width=device-width,initial-scale=1,viewport-fit=cover">
<link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Archivo:wdth,wght@100..125,400..800&display=swap"><style>{CSS}{R(K+'respuestas.css')}</style></head><body><main>
<nav aria-label="Tarjetas"><button id="antes" type="button">Antes</button><span id="cuenta"></span><button id="luego" type="button">Sigue</button><i id="avance"></i></nav>
<div class="deck" id="deck">{''.join(C)}</div></main>
<script>window.RS={json.dumps(RS,ensure_ascii=False)}</script><script>{JS}</script><script>{R(K+'respuestas.js')}</script><script>{NAV}</script></body></html>'''
open('index.html','w',encoding='utf-8').write(html); print(len(html))
