"""Une la página: python build.py -> index.html. Las imágenes (img/, g/) son de terceros y viven en
D:/Projects/_bandeja/capturas/2026-12-26-systemic-game-series/wrapped/, fuera del repo."""
import re, pathlib
H=pathlib.Path(__file__).parent; K=pathlib.Path('C:/Users/cebus/.claude/skills/capturar')
P=(K/'plantilla-wrapped.html').read_text(encoding='utf-8')
css=re.search(r'<style>(.*?)</style>',P,re.S)[1]; deck=re.findall(r'<script>\s*(\(function\(\)\{.*?)</script>',P,re.S)[-1]
css=css.replace('Noche de campamento: azul profundo, una hoguera ámbar en el centro.','Un claro de bosque: verde muy oscuro, ocre de hoja seca.')
D=dict(bg='#0f1913',surface='#17231c',**{'surface-2':'#22332a'},line='#38503f',fg='#ecf1e6',muted='#a5b7a6',ember='#e2b04a',**{'ember-ink':'#1a1405'},teal='#8fd0a0',warn='#e9c46a')
L=dict(bg='#e6eadb',surface='#f7f8f1',**{'surface-2':'#dbe2cd'},line='#b7c3a8',fg='#1a261c',muted='#506152',ember='#8a5a00',**{'ember-ink':'#fff8e6'},teal='#1f6b3a',warn='#7d5200')
def pon(bloque,t):
    for k,v in t.items(): bloque=re.sub(r'--'+re.escape(k)+r':#[0-9a-f]{6}','--'+k+':'+v,bloque)
    return bloque
i=css.index('@media (prefers-color-scheme: light)'); css=pon(css[:i],D)+pon(css[i:],L)
css+='''
:root{--g:#3f9d4f;--r:#4a8fe0;--w:#d9772b}
@media (prefers-color-scheme: light){:root:not([data-theme="dark"]){--g:#2f8a43;--r:#2b6fc4;--w:#c2601a}}
:root[data-theme="light"]{--g:#2f8a43;--r:#2b6fc4;--w:#c2601a}
figure{margin:0}figure img{width:100%;height:auto;border-radius:8px;display:block;border:1px solid var(--line)}figcaption{font-size:14px;color:var(--muted);margin-top:6px}
.gal{display:grid;grid-template-columns:repeat(auto-fill,minmax(170px,1fr));gap:14px}
.lab{display:grid;gap:14px}.ctl{display:grid;grid-template-columns:repeat(auto-fit,minmax(200px,1fr));gap:12px 20px}
.ctl label{font-size:14.5px;display:grid;gap:4px}.ctl b{font-family:var(--mono);font-variant-numeric:tabular-nums}.ctl input[type=range]{width:100%;accent-color:var(--ember);min-height:28px}
.pre{display:flex;flex-wrap:wrap;gap:8px}.pre button{font:600 14.5px var(--body);color:var(--fg);background:var(--surface-2);border:1px solid var(--line);border-radius:6px;padding:8px 13px;min-height:44px;cursor:pointer}
.pre button:hover,.pre button[aria-pressed=true]{border-color:var(--ember)}.pre button.p{background:var(--ember);color:var(--ember-ink);border-color:transparent}
.pre button:focus-visible,.ctl input:focus-visible{outline:2px solid var(--ember);outline-offset:2px}
.leg{display:flex;flex-wrap:wrap;gap:6px 18px;font-size:14.5px}.leg i{display:inline-block;width:18px;height:3px;border-radius:2px;vertical-align:middle;margin-right:7px}
.graf{position:relative}.graf svg{width:100%;touch-action:pan-y}.graf text{font:12px var(--mono);fill:var(--muted)}
.tip{position:absolute;top:4px;pointer-events:none;background:var(--surface-2);border:1px solid var(--line);border-radius:6px;padding:6px 10px;font-size:13.5px;white-space:nowrap}
.tip div{display:flex;gap:8px;align-items:center}.tip i{width:12px;height:3px;border-radius:2px}
.dice{font-size:1.05em;font-weight:600}
.barras{display:grid;gap:12px}.barras .f{display:grid;gap:4px}.barras .p{height:16px;background:var(--surface-2);border-radius:4px;overflow:hidden}.barras .p span{display:block;height:100%;background:var(--ember);border-radius:0 4px 4px 0}
.barras .t{display:flex;justify-content:space-between;gap:12px;font-size:15.5px}.barras .t b{font-family:var(--mono);white-space:nowrap}
code{font-family:var(--mono);font-size:.88em}
'''
B={'d':'g/%s.jpg'}
def card(ojo,mins,tit,cuerpo,tuyo='',id=''):
    m=f' <span class="min">{mins}</span>' if mins else ''
    y=f'<div class="yours"><h3>En tus proyectos</h3>{tuyo}</div>' if tuyo else ''
    return f'<section class="card"{f" id={chr(34)}{id}{chr(34)}" if id else ""}><div class="eyebrow">{ojo}{m}</div><h2>{tit}</h2>{cuerpo}{y}</section>'
def fig(n,alt,pie): return f'<figure><img src="img/{n}.jpg" alt="{alt}" loading="lazy"><figcaption>{pie}</figcaption></figure>'
OK='<span class="tag ok">%s</span>'; ID='<span class="tag idea">Propuesta</span>'; OJ='<span class="tag warn">Ojo</span>'
nota=lambda s:f'<p class="note">{s}</p>'
C=[]
C.append('''<section class="card"><div class="hero"><div style="display:flex;flex-direction:column;gap:16px">
<div class="eyebrow">Wrapped de una serie · 26-dic-2026</div><h1>El bosque que se cae</h1>
<p class="lead">Dieciocho videos de 2018: primero, qué hace que un sistema sea bueno; después, uno construido desde cero con hierba, conejos y lobos. Se extingue a los 65 turnos, y arreglarlo enseña más que construirlo.</p>
<p>He rehecho el bosque aquí dentro para que lo toques. También probé lo que la serie deja sin probar, y su arreglo final resulta más frágil de lo que parece.</p>
<p class="note">Avanza con las flechas, los botones o deslizando. Al final se contesta.</p></div>
<svg viewBox="0 0 300 260" role="img" aria-label="La hierba alimenta a los conejos y los conejos a los lobos; al caer los conejos, caen los lobos">
<path class="hub-line" d="M20 40V230H285"/><path d="M20 215H60V205H100V180H140V140H180V95H220V60H280" fill="none" stroke="var(--g)" stroke-width="3"/>
<path d="M20 150H62V140H92V178H112V160H132V198H150V212H168V230H280" fill="none" stroke="var(--r)" stroke-width="3"/>
<path d="M20 190H112V176H168V190H190V200H232V214H262V230H280" fill="none" stroke="var(--w)" stroke-width="3"/>
<text class="hub-txt" x="250" y="50">hierba</text><text class="hub-txt" x="70" y="130">conejos</text><text class="hub-txt" x="215" y="180">lobos</text></svg></div></section>''')
C.append(card('Diseño 1 y 2','p. 1 y 2','Entra algo, se evalúa, sale algo','''<p class="lead">Un sistema recibe condiciones del mundo, las evalúa con una regla y cambia algo. Hace dos cosas: imita un fenómeno y produce resultados que nadie escribió.</p>
<p>El ejemplo (p. 2, 1:25): haces una regla para tus hechizos, «la electricidad enciende la madera». Sin tocar nada más, las tormentas empiezan a quemar árboles.</p>'''+fig('p2-0152-magia-y-clima','Un hechizo y una tormenta comparten la electricidad, que con madera da fuego','Parte 2, 1:52. La misma regla sirve a dos sistemas.'),
'<p>'+OK%'Ya aceptado'+'<strong>Islands.</strong> Es la regla común de lo que arde y la matriz de quién escucha a qué, de la captura de esta mañana. Esta serie llega al mismo sitio por otro camino.</p>'+nota('reference/systems-matrix.md')))
C.append(card('Diseño 3 y 5','p. 3, 0:12–3:12 · p. 5','Que te convenga usarlo','''<p class="lead">Tener sistemas no hace sistémico a un juego. Lo es si quien juega puede actuar sobre ellos y el juego le empuja a hacerlo.</p>
<ul><li>En un plataformas la gravedad te afecta, pero no puedes usarla.</li><li>En <em>Hitman</em> puedes entrar disparando. El juego te puntúa mejor si aprovechas las rutinas de los guardias (p. 3, 2:29).</li>
<li>Donde mejor funcionan: simuladores, sigilo, tableros con casillas y mundos abiertos (p. 5).</li></ul>'''+fig('p5-0152-vista-y-guardia','Te mueves, la línea de visión decide si te detectan y el guardia reacciona','Parte 5, 1:52. El sigilo como dos sistemas encadenados.'),
'<p>'+OK%'Conexión fuerte'+'<strong>NoiseLab</strong> es sigilo con casillas en un mundo abierto: tres de sus cuatro casos. El guanaco que ve, oye y huele es su guardia.</p><p>'+OJ+'La definición pide «ganar». NoiseLab no tiene victoria: el empujón lo dan el frío, la noche y la historia que sigues.</p>'))
C.append(card('Un buen sistema, 1','p. 4, 0:22–2:00','Azar con pistas','''<p class="lead">El azar interesa cuando puedes decidir con él.</p>
<ul><li>Un dado: las seis caras valen igual, así que adivinar es tirar a ciegas.</li><li>Dos dados: los cinco valores del centro salen dos de cada tres veces.</li><li>Tres dados, y el primero lo ves antes de apostar: ahora sabes algo y puedes jugártela con criterio.</li></ul>'''+fig('p4-0150-dados-tres','Un dado visible, dos por tirar, y la curva de probabilidad desplazada hacia arriba','Parte 4, 1:50. El dado visto mueve la curva.'),
'<p>'+OK%'Ya está'+'<strong>NoiseLab.</strong> Cóndores, huellas y la zona marcada son el primer dado: dicen algo antes de que decidas, sin dar el sitio exacto.</p>'+nota('planning/active/NEXT_SESSION.md: NoiseLab.Condors.cs, rastro del hilo, centro de zona desplazado.')))
C.append(card('Un buen sistema, 2','p. 4, 2:06–4:12','Un bucle que sube y otro que frena','''<p class="lead">Si usar algo te da más de lo mismo, crece sin parar. Si te lo gasta, se apaga. Los buenos sistemas juntan los dos.</p>
<p>En un juego de rol, cada combate te deja con menos vida y pociones (frena), pero te sube de nivel y aguantas más combates (sube).</p>
<p>En el bosque: más conejos hacen más conejos, y más conejos dejan menos hierba.</p>''',
'<p>'+OK%'Ya planeado'+'<strong>Islands.</strong> El frío y el peso ya frenan. El hambre (tanda 6) y el puma (tanda 7) son los siguientes, y ahí es donde un bucle mal puesto se desboca.</p>'+nota('planning/active/NEXT_SESSION.md')))
C.append(card('Un buen sistema, 3','p. 4, 4:12–5:40','Adjetivos, no nombres','''<p class="lead">Ninguna cosa se define por cómo se llama, sino por lo que es: afilada, arrojable, de una mano, que arde.</p>
<p>Si el código pregunta «¿es una espada?», cada cosa nueva pide código nuevo. Si pregunta «¿está afilada?», el hacha ya funciona.</p>'''+fig('p4-0514-adjetivos','Rasgos de un arma y, debajo, farol de una mano, hacha afilada y roca arrojable','Parte 4, 5:14.'),
'<p>'+ID+'<strong>NoiseLab está a medio camino.</strong> Cada cosa ya tiene su fila con peso, alcance, ruido y si flota. Pero si arde, si rueda, si se rompe o si pide las dos manos se decide preguntando por su nombre.</p>'+nota('Leído en el código: tabla <code>Items</code> (NoiseLab.Items.cs:36), <code>FeedsOf</code> (NoiseLab.Act.cs:19), <code>Rolls</code> (NoiseLab.Roll.cs:23), <code>Falls</code> (NoiseLab.Items.cs:260). Hay cinco cosas; las próximas sesiones traen hojas, fruta, carne y hacha.')))
C.append(card('El bosque','tutorial 2–8 y 10','Tres seres, veinte perillas','''<p class="lead">Cada turno, los seres se multiplican si hay suficientes sanos, pasan hambre, comen y mueren.</p>'''+fig('t10-0238-ajustes-del-bosque','Tabla con los ajustes de hierba, conejos y lobos','Tutorial 10, 2:38. Los ajustes de partida.')+'''
<p>El autor lo llama <strong>una máquina de extinciones que funciona perfectamente</strong>. Los conejos desaparecen en el turno 34, los lobos en el 65, y queda la hierba: casi 30.000.</p>
<ul><li>Hizo una tabla turno a turno y una gráfica escalonada, sin líneas suaves: nunca hay siete conejos y medio.</li><li>Así vio que la hierba sobraba, que los lobos iban bien y que faltaban conejos.</li></ul>'''+fig('t10-0850-grafica-escalonada','Gráfica escalonada: caen los conejos y, después, los lobos','Tutorial 10, 8:50.')))
C.append(card('El bosque, para tocar','','Intenta que no se caiga','''<p>Empieza con los ajustes originales. La escala sube de diez en diez veces, porque la hierba se dispara.</p>
<div class="lab"><div class="pre" id="pre" role="group" aria-label="Ajustes preparados"></div>
<div class="ctl"><label>Padres para una camada: <b id="v-padres"></b><input type="range" id="padres" min="2" max="6"></label><label>Crías por camada: <b id="v-crias"></b><input type="range" id="crias" min="1" max="6"></label>
<label>Hambre a la que caza el lobo: <b id="v-umbral"></b><input type="range" id="umbral" min="30" max="100" step="5"></label><label>Hierba: <b id="v-fija"></b><input type="range" id="fija" min="0" max="200" step="10"></label>
<label>Conejos a salvo en su refugio: <b id="v-refugio"></b><input type="range" id="refugio" min="0" max="30"></label></div>
<div class="leg"><span><i style="background:var(--g)"></i>Hierba</span><span><i style="background:var(--r)"></i>Conejos</span><span><i style="background:var(--w)"></i>Lobos</span></div>
<div class="graf" id="graf"></div><p id="dice" class="dice" role="status"></p>
<div class="pre"><button type="button" class="p" id="cuarenta">Probar 40 bosques casi iguales</button></div><p id="dice40" role="status"></p></div>
<p class="note">«Casi iguales»: el hambre sube 0, 5 o 10 por turno al azar, en vez de 5 fijos. Sobrevive el que conserva las tres especies 200 turnos. El refugio es un añadido mío, no de la serie.</p>''',id='lab'))
C.append(card('El arreglo','tutorial 9 y 11','Cambia una cosa, y a lo grande','''<p class="lead">Hay más de veinte números que mover. Su método: un poco de cuentas para saber dónde mirar, y después probar, de uno en uno y apuntándolo todo.</p>
<ul><li><strong>Dobla o parte por la mitad.</strong> Regla de Sid Meier: con cambios pequeños no se aprende nada (t. 9, 2:26).</li><li>Con 2 padres por camada, los conejos se comen toda la hierba en 25 turnos. Con 3, el bosque dura 85.</li>
<li>Con los lobos cazando algo más tarde (de 50 a 55 de hambre), llega vivo al turno 100. Ahí para: «sostenible».</li></ul>
<p>Avisa de dos cosas: es crecimiento, no equilibrio, y tendría más sentido que la hierba creciera a ritmo fijo (t. 11, 13:11–13:54). No lo prueba.</p>'''))
C.append(card('Lo que probé yo','réplica, no la serie','Se sostiene por suerte','''<p class="lead">Mi réplica da sus mismos números en pantalla. Con ella repetí su arreglo cambiando muy poco el arranque: 75 bosques con entre 18 y 22 hierbas, 8 y 12 conejos, y 4 y 6 lobos.</p>
<div class="barras">
<div class="f"><div class="t"><span>Su arreglo final, 75 arranques casi iguales (120 turnos)</span><b>9 de 75</b></div><div class="p"><span style="width:12%"></span></div></div>
<div class="f"><div class="t"><span>Su arreglo final, con el hambre un poco al azar (120 turnos)</span><b>7 de 100</b></div><div class="p"><span style="width:7%"></span></div></div>
<div class="f"><div class="t"><span>Solo hierba a ritmo fijo (600 turnos)</span><b>0 de 80</b></div><div class="p"><span style="width:0"></span></div></div>
<div class="f"><div class="t"><span>Solo refugio para 10 conejos (140 turnos)</span><b>6 de 20</b></div><div class="p"><span style="width:30%"></span></div></div>
<div class="f"><div class="t"><span>Hierba fija y refugio para 10 (600 turnos)</span><b>79 de 80</b></div><div class="p"><span style="width:98.75%"></span></div></div></div>
<p><strong>Lo que lo salva es la forma, no el número:</strong> un límite que pone el lugar y un sitio al que el lobo no llega. Hacen falta los dos.</p>
<p>En ecología se vio en 1958: Huffaker criaba ácaros y sus cazadores sobre naranjas, y casi siempre se extinguían. Aguantaron tres ciclos cuando puso barreras que frenaban más al cazador que a la presa.</p>'''+nota('Hierba fija: 20, 50, 100 y 200 cada cinco turnos, 20 bosques de cada una. Las tres últimas filas, con el lobo cazando a 50 y el hambre algo al azar. Es un modelo de juguete: vale para sospechar, no para fijar números de guanacos.')))
C.append(card('Contraste','estado a 26-dic-2026','Cuánto creerse','''<div class="tblwrap"><table><thead><tr><th>Lo que dice</th><th>Estado</th><th>Qué se sabe</th></tr></thead><tbody>
<tr><td>Doblar o partir por la mitad, de Sid Meier (t. 9)</td><td>✅</td><td>La cuenta Soren Johnson, que trabajó con él: hay pocas vueltas de prueba y no conviene gastarlas en ajustes finos. <a href="https://www.designer-notes.com/?p=119">Columna de 2009</a></td></tr>
<tr><td>El bosque ajustado es «sostenible» (t. 11)</td><td>❌ como solución</td><td>Vale para ese arranque exacto y sigue creciendo sin techo. Lo muestra mi réplica.</td></tr>
<tr><td>El bosque se extingue por los ajustes, no por el sistema (t. 9, 0:18)</td><td>⚖️</td><td>En mis pruebas pesa más la forma que los números. Con seres reales, en un sitio simple también tendían a extinguirse: <a href="https://en.wikipedia.org/wiki/Huffaker%27s_mite_experiment">Huffaker, 1958</a> (leído en Wikipedia, no el artículo)</td></tr>
<tr><td>Los sistemas ayudan a llenar un mundo abierto (p. 5)</td><td>⚖️</td><td><em>Ultima Online</em> quitó su ecología antes de salir. Según su diseñador, falló una economía cerrada: se acaparó la lana y dejaron de nacer ovejas. <a href="https://www.raphkoster.com/?p=46439">Raph Koster</a></td></tr>
<tr><td>Definición de juego sistémico (p. 3)</td><td>❓</td><td>Es suya, y lo dice. No encontré una de consenso.</td></tr></tbody></table></div>
<p><strong>Veredicto:</strong> muy buena para entender y para empezar. El código es de aprendizaje, y él lo avisa.</p>'''))
C.append(card('Propuestas','','Primero, el techo del lugar','''<p><strong>Empezaría por esta</strong>, porque decide cómo se diseña el puma.</p>
<p class="lead">'''+ID+'''Cuando entre el puma, los guanacos no se calculan por nacimientos y muertes. Cada comarca tiene un <strong>techo</strong> según su comida y se rellena a ritmo fijo, y siempre hay <strong>terreno donde el puma caza mal</strong>.</p>
<ul><li><strong>Hoy:</strong> las manadas salen de la semilla, de 3 a 5 animales, en dos de cada tres baldosas. La hierba comida vuelve en tres días. No hay población que se pueda agotar.</li>
<li><strong>Qué cambia:</strong> cazar mucho en un sitio lo deja vacío un tiempo y otro sitio sigue vivo. Sin riesgo de extinguir el mapa.</li>
<li><strong>En mundo-islas</strong> ya está propuesto lo mismo para las aldeas (techo de población, H5): sería la misma pieza.</li><li><strong>Esfuerzo:</strong> ahora, solo diseño.</li></ul>'''+nota('NoiseLab.Animals.cs:43–55; mundo-islas/PLAN.md, H5.'),id='pr-techo'))
C.append(card('Propuestas','','Rasgos en la tabla','''<p class="lead">'''+ID+'''Pasar a la tabla de cosas lo que hoy se pregunta por nombre: <strong>arde</strong> (y cuánto), <strong>rueda</strong>, <strong>se rompe al caer</strong>, <strong>pide las dos manos</strong>. Y las nuevas: <strong>se come</strong>, <strong>corta</strong>.</p>
<ul><li><strong>Cuándo:</strong> al empezar la sesión 5, antes de añadir hojas y fruta.</li><li><strong>Qué cambia:</strong> una cosa nueva es una fila. Es también lo que necesita la regla de lo que arde.</li>
<li><strong>Límite:</strong> solo rasgos que ya use alguna regla. Los demás esperan.</li><li><strong>Esfuerzo:</strong> código, pequeño; sin cambio de conducta, comprobable con 0 distintas.</li></ul>''',id='pr-rasgos'))
C.append(card('Propuestas','','Muchas partidas, no una','''<p class="lead">'''+ID+'''Una regla para todo lo que cambie con el tiempo (hambre, fuego, manada, puma): ningún número se da por bueno por una partida que salió bien.</p>
<ul><li>Muchas semillas y arranques parecidos, durante mucho tiempo de juego. Se mira <strong>el peor caso</strong>, no la media.</li><li>Al ajustar: una cosa cada vez, y <strong>doblar o partir</strong> antes de afinar.</li>
<li><strong>Hoy:</strong> ya cuentas miles de baldosas y de historias al generar. Falta lo mismo para lo que evoluciona jugando.</li><li><strong>Esfuerzo:</strong> una regla escrita y una línea en «Hecho cuando» de las tandas 6 y 7.</li></ul>'''+nota('project_instructions.md; planning/active/NEXT_SESSION.md.'),id='pr-muchas'))
G=[('p2-0114-capas','p. 2 · 1:14','Capas de una ciudad','fuera'),('p2-0152-magia-y-clima','p. 2 · 1:52','Una regla, dos sistemas','general · i 3638'),('p3-0022-definicion','p. 3 · 0:22','Definición','fuera'),('p3-0140-invisible-inc','p. 3 · 1:40','Invisible, Inc.: visión sobre casillas','general · i 3639'),('p3-0248-hitman','p. 3 · 2:48','Hitman: objetivo escurridizo','fuera'),
('p4-0150-dados-tres','p. 4 · 1:50','Azar con pistas','general · i 3640'),('p4-0232-bucle-positivo','p. 4 · 2:32','Bucle que sube','fuera'),('p4-0403-dos-sistemas-encadenados','p. 4 · 4:03','Dos sistemas en bucle','fuera'),('p4-0514-adjetivos','p. 4 · 5:14','Adjetivos, no nombres','general · i 3641'),('p5-0152-vista-y-guardia','p. 5 · 1:52','Sigilo como dos sistemas','fuera'),('p5-0342-eventide','p. 5 · 3:42','Zelda: la isla sin equipo','fuera'),
('t10-0238-ajustes-del-bosque','t. 10 · 2:38','Ajustes del bosque','fuera'),('t10-0508-hoja-de-calculo','t. 10 · 5:08','Hoja turno a turno','fuera'),('t10-0850-grafica-escalonada','t. 10 · 8:50','Gráfica escalonada','general · i 3642'),('t11-0238-perfil-del-conejo','t. 11 · 2:38','Perfil del conejo en Unity','fuera'),('t11-0545-turno-85-quedan-4','t. 11 · 5:45','Turno 85: quedan 4','fuera'),('t11-1258-turno-100','t. 11 · 12:58','Turno 100, «sostenible»','fuera')]
C.append(card('Galería','17 fotogramas','Todos los fotogramas','<p>Es una serie de esquemas y pantallas de Unity, así que cinco están ya en tus referencias generales, con su número. El resto se queda en la bandeja.</p><div class="gal">'+''.join(f'<figure><img src="g/{a}.jpg" alt="{c}" loading="lazy"><figcaption>{b} · {c}<br><strong>{"→ "+d if d!="fuera" else "fuera"}</strong></figcaption></figure>' for a,b,c,d in G)+'</div>'))
C.append(card('Antes de aplicarlo','','Te cuestiono','''<ul><li><strong>Una ecología que nadie nota no existe.</strong> Si cazas tres guanacos en una partida, jamás verás el techo de una comarca. Antes de programarlo, di en qué momento lo notaría quien juega.</li>
<li><strong>El puma no necesita un ecosistema.</strong> Basta con que siga a la manada y a ti. Lo demás puede ser un número por comarca.</li><li>Mi refugio es un truco de números: diez conejos intocables. En el mapa habría que dibujarlo (roquedo, vista abierta), y no he leído cuánto cambia la caza del puma según el terreno.</li></ul>
<div class="yours"><h3>Foco</h3><p>Nada de esto adelanta ninguna sesión. La próxima de Islands sigue siendo las placas; el foco general, Carrera y ALWTTT.</p></div>
<div class="yours"><h3>Para profundizar</h3><p>Michael Sellers, <em>Advanced Game Design: A Systems Approach</em>, el libro que cita la serie. Zack Simpson, <em>The In-game Economics of Ultima Online</em> (1999). Y tu serie de Primer: su «crecimiento logístico» es el techo que aquí falta.</p></div>'''))
lab='''(()=>{const $=id=>document.getElementById(id),K=['padres','crias','umbral','fija','refugio'],
PRE=[['Original',[4,3,50,0,0]],['Su arreglo',[3,3,55,0,0]],['Hierba fija',[3,3,50,50,0]],['Refugio',[3,3,50,0,10]],['Los dos',[3,3,50,50,10]]],N=['hierba','conejos','lobos'],CO=['var(--g)','var(--r)','var(--w)'],nf=new Intl.NumberFormat('es-ES'),
X=640,Y=300,L=44,A=14,B=28;let H;
const leer=()=>Object.fromEntries(K.map(k=>[k,+$(k).value])),S='http://www.w3.org/2000/svg';
const mk=(t,a,p,x)=>{const e=document.createElementNS(S,t);for(const k in a)e.setAttribute(k,a[k]);if(x!=null)e.textContent=x;p.append(e);return e};
function pinta(){const o=leer();for(const k of K)$('v-'+k).textContent=k==='fija'?(o.fija?'+'+o.fija+' cada 5 turnos':'se duplica cada 5 turnos'):k==='refugio'?(o.refugio||'ninguno'):o[k];
 [...$('pre').children].forEach((b,i)=>b.setAttribute('aria-pressed',PRE[i][1].every((v,j)=>v===o[K[j]])));
 H=bosque({...o,T:200});const g=$('graf');g.replaceChildren();const s=mk('svg',{viewBox:`0 0 ${X} ${Y}`,role:'img','aria-label':'Hierba, conejos y lobos por turno'},g);
 const top=Math.max(3,Math.ceil(Math.log10(1+Math.max(...H.flat())))),x=t=>L+t/200*(X-L-12),y=v=>Y-B-Math.log10(1+v)/top*(Y-A-B);
 for(let e=0;e<=top;e+=top>6?2:1){const v=e?10**e:0;mk('line',{x1:L,x2:X-12,y1:y(v),y2:y(v),stroke:'var(--line)','stroke-width':1,opacity:.6},s);mk('text',{x:L-6,y:y(v)+4,'text-anchor':'end'},s,v>=1e6?nf.format(v/1e6)+' M':v>=1e4?nf.format(v/1e3)+' k':nf.format(v))}
 for(const t of [0,50,100,150,200])mk('text',{x:x(t),y:Y-8,'text-anchor':t===200?'end':'middle'},s,t?'turno '+t:'0');
 for(let k=0;k<3;k++){let d=`M${x(0)} ${y(H[0][k])}`;for(let t=1;t<H.length;t++)d+=`H${x(t)}V${y(H[t][k])}`;mk('path',{d,fill:'none',stroke:CO[k],'stroke-width':2,'stroke-linejoin':'round'},s)}
 const cr=mk('line',{y1:A,y2:Y-B,stroke:'var(--fg)','stroke-width':1,opacity:0},s),tip=document.createElement('div');tip.className='tip';tip.hidden=true;g.append(tip);
 const mover=e=>{const r=s.getBoundingClientRect(),t=Math.max(0,Math.min(H.length-1,Math.round(((e.clientX-r.left)/r.width*X-L)/(X-L-12)*200)));cr.setAttribute('x1',x(t));cr.setAttribute('x2',x(t));cr.setAttribute('opacity',.5);
  tip.replaceChildren();const c=document.createElement('div');c.textContent='Turno '+t;tip.append(c);H[t].forEach((v,k)=>{const f=document.createElement('div'),i=document.createElement('i'),b=document.createElement('b');i.style.background=CO[k];b.textContent=nf.format(v);f.append(i,b,' '+N[k]);tip.append(f)});
  tip.hidden=false;const px=x(t)/X*r.width;tip.style.left=(px>r.width/2?px-tip.offsetWidth-10:px+10)+'px'};
 s.addEventListener('pointermove',mover);s.addEventListener('pointerdown',mover);s.addEventListener('pointerleave',()=>{tip.hidden=true;cr.setAttribute('opacity',0)});
 const f=H.at(-1),T=H.length-1,q=k=>H.findIndex(h=>h[k]===0);let m;
 if(!f[1]&&!f[2])m=`Se cae: sin conejos en el turno ${q(1)} y sin lobos en el ${q(2)}. Quedan ${nf.format(f[0])} de hierba.`;
 else if(!f[1]||!f[2])m=`Turno ${T}: ya no quedan ${f[1]?'lobos':'conejos'}.`;
 else m=T<200?`Desbocado: en el turno ${T} pasa de 20.000 animales y paro la cuenta.`:`Vivo en el turno 200: ${nf.format(f[0])} de hierba, ${nf.format(f[1])} conejos y ${nf.format(f[2])} lobos.`;
 $('dice').textContent=m;$('dice40').textContent=''}
PRE.forEach(([n,v])=>{const b=document.createElement('button');b.type='button';b.textContent=n;b.onclick=()=>{K.forEach((k,i)=>$(k).value=v[i]);pinta()};$('pre').append(b)});
K.forEach((k,i)=>{$(k).value=PRE[0][1][i];$(k).addEventListener('input',pinta);$(k).addEventListener('keydown',e=>e.stopPropagation())});
$('cuarenta').onclick=()=>{let v=0,d=0;for(let i=1;i<=40;i++){const h=bosque({...leer(),azar:1,seed:i,T:200});if(Math.min(...h.at(-1))>0){v++;if(h.length<201)d++}}$('dice40').textContent=`Sobreviven ${v} de 40`+(d?`, ${d} de ellos creciendo sin techo.`:'.')};
pinta()})();'''
RS='''window.RS={pagina:"2026-12-26-bosque-que-se-cae",items:[
{sel:"#pr-techo",tipo:"decide",id:"techo-del-lugar",titulo:"Techo del lugar y refugio, en el diseño del puma",accion:"lo escribo en el documento del ecosistema (2026-12-24-one-ecosystem.md), en la tanda 7 de NEXT_SESSION.md y, en una línea, en H5 de mundo-islas. Sin código."},
{sel:"#pr-rasgos",tipo:"decide",id:"rasgos-en-la-tabla",titulo:"Rasgos en la tabla de cosas",accion:"lo pongo como primer paso de la tanda 5 en NEXT_SESSION.md, en el backlog y en la matriz de sistemas. El código se hace en esa sesión, no ahora."},
{sel:"#pr-muchas",tipo:"decide",id:"muchas-partidas",titulo:"Muchas partidas, no una",accion:"añado la regla a project_instructions.md y una línea a «Hecho cuando» de las tandas 6 y 7. Sin código."}]}'''
bar='''<div class="wrap"><div class="bar"><div class="src">Board To Bits Games, «Systemic Game Series» · 18 videos, 2018 · <a href="https://www.youtube.com/playlist?list=PL5KbKbJ6Gf98b44ckrGGVhuxtPN4u20K7">ver la lista</a></div>
<div class="nav"><button id="prev" type="button" aria-label="Tarjeta anterior">←</button><span class="count" id="count"></span><button id="next" type="button" aria-label="Tarjeta siguiente">→</button></div></div><div class="deck" id="deck" tabindex="0" aria-label="Tarjetas del resumen">'''
fonts=re.search(r'<link rel="stylesheet"[^>]+>',P)[0]
S=lambda s:f'<script>{s}</script>\n'
html='<!DOCTYPE html>\n<html lang="es"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1,viewport-fit=cover"><title>El bosque que se cae</title><meta name="claude:viewport-fit-sides" content="cover">'+fonts+'<style>'+css+(K/'respuestas.css').read_text(encoding='utf-8')+'</style></head><body>'+bar+'\n'.join(C)+'</div><div class="dots" id="dots" aria-label="Ir a una tarjeta"></div></div>\n'+S((H/'sim.js').read_text(encoding='utf-8'))+S(lab)+S(RS)+S((K/'respuestas.js').read_text(encoding='utf-8'))+S(deck)+'</body></html>'
(H/'index.html').write_text(html,encoding='utf-8',newline='\n'); print(len(C),'tarjetas',len(html))
