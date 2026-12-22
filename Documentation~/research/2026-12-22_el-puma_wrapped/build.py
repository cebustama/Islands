# Wrapped «El puma». python build.py -> index.html. Lógica del encuentro en puma.js (prueba: node prueba.js); dibujo en ui.js.
import json,re
exec(open('D:/Projects/_comun/wrapped/plantilla.py',encoding='utf-8').read().split('def escribe(')[0])
C=lambda id,h,b,t='h2':f'<section class="card" id="{id}"><{t}>{h}</{t}>{b}</section>'
def cu(n,m,q,txt): return f"<figure class='q' data-cuad='{json.dumps(dict(n=n,m=m,q=q))}'><figcaption>{txt}</figcaption></figure>"
def t(cab,filas,cl=''): return f'<div class="scroll" tabindex="0" role="region" aria-label="Tabla"><table class="{cl}"><thead><tr>'+''.join(f'<th scope="col">{c}</th>' for c in cab)+'</tr></thead><tbody>'+''.join('<tr>'+''.join((f'<th scope="row">{c}</th>' if i==0 else f'<td>{c}</td>') for i,c in enumerate(f))+'</tr>' for f in filas)+'</tbody></table></div>'
def barra(n,v): return f'<div class="b"><span>{n}</span><i class="{"no" if v>2.2 else ""}" style="width:{v/4.4*100:.0f}%"></i><b>{str(v).replace(".",",")} s</b></div>'
alr=[[x,y] for y in (1,2,3) for x in (1,2,3) if (x,y)!=(2,2)]
yo=[2,2,'yo']
cards=[
C('portada-c','El puma','''<svg id="portada" role="img" aria-label="Un puma agazapado en la quila; una línea roja de casillas llega hasta el caminante"></svg>
<p class="lead">Propongo que la primera prueba de combate de NoiseLab sea un solo animal, sin barra de vida ni dados. Lo que decide es lo que haces y el suelo que pisas.</p>
<p>Aquí puedes jugarla en miniatura. Después van las bases de <em>Tangledeep</em> y cuánto se aleja del <em>Rogue</em> original.</p>''','h1'),
C('encuentro','Llega a la fogata, o haz que se vaya','''<div class="juego"><div class="izq"><svg id="tablero" role="img" aria-label="Mapa del encuentro, visto desde arriba. Las acciones están en los botones."></svg>
<div class="fila" id="sitios" role="group" aria-label="Lugar"></div></div>
<div class="der"><div aria-live="polite"><p id="palabra"></p><p id="nota"></p></div><p id="tiempo"></p>
<div class="fila modo" role="group" aria-label="Manera de moverte"><button type="button" id="caminar">Caminar</button><button type="button" id="retro">Retroceder mirándolo</button></div>
<div class="mandos"><div id="cruz" role="group" aria-label="Dirección"></div><div class="acc"><button type="button" id="plantarse"></button><button type="button" id="tirar"></button><button type="button" id="otra">Empezar de nuevo</button></div></div>
<label class="chk"><input type="checkbox" id="vercuenta" checked> Ver la cuenta del puma</label>
<div id="cuentas"><div class="regla"><i style="width:30%">se va</i><i style="width:30%">observa</i><i style="width:30%">se acerca</i><i style="width:10%"></i><b id="aguja"></b></div><p id="porque" class="note"></p></div></div></div>
<p class="note">Cuando se agazapa, tienes 2,2 segundos. Los botones con borde rojo tardan más que eso. El punto del centro es esperar.</p>'''),
C('decide-puma','Qué piensa el puma','''<p class="lead">El puma lleva una cuenta de 0 a 100: cuántas ganas tiene. La mueven tus actos, nunca un dado.</p>'''+
t(['Lo que haces','La cuenta'],[['Darle la espalda y alejarte','+14'],['Acercarte','+14'],['Moverte de lado sin mirarlo','+12'],['Esperar','+3'],['Retroceder mirándolo (tardas el doble)','−5'],['Parecer más grande','−16, y cada vez menos'],['Acertarle una piedra','−38'],['Que falle su salto','−30']],'num')+
'''<p>Por debajo de 30 se va. Desde 60 se acerca. Desde 90, a seis casillas o menos y con la línea libre, se agazapa.</p><p>El azar cae solo al empezar: dónde aparece y con cuánta hambre. En la miniatura, cada lugar lo trae fijo.</p><p class="note">Todos estos números son reglas nuestras, puestas a mano para probar.</p>'''),
C('salto','El suelo decide si te salvas','''<p class="lead">El aviso dura 2,2 segundos. Un paso en pasto cabe; uno en la quila, no.</p>'''+
barra('Pasto, recto',1.4)+barra('Pasto, en diagonal',2.0)+barra('Coirón, recto',1.9)+barra('Coirón, en diagonal',2.7)+barra('Pasto, retrocediendo',2.8)+barra('Quila, recto',4.3)+
'''<p class="ley"><span class="si"></span> Sales a tiempo <span class="nop"></span> El salto te alcanza si sigues en la línea</p>
<p>Un árbol o un peñasco en medio también te protege: sin línea libre, no puede saltar.</p><p>Por eso el combate usa lo que NoiseLab ya calcula: cuánto tardas en cada suelo. No hace falta una sala de pelea aparte.</p>
<p class="note">1,42 s por casilla de pasto sale de NoiseLab. En la miniatura, el coirón multiplica por 1,35 y la quila por 3; son valores nuestros. El aviso de 2,2 s, también.</p>'''),
C('reglas','Cuatro reglas para que no mienta','''<p class="lead">El mundo sorprende; el combate no miente, aunque puede callar.</p>
<ul><li><strong>No se tira para acertar.</strong> El golpe cae en las casillas que marcó. Si ya no estás, falla.</li><li><strong>Lo que hiere se anuncia</strong> y te deja al menos una acción.</li><li><strong>Lo que no percibes no se anuncia,</strong> pero antes deja una señal: «algo se movió en la quila».</li><li><strong>El azar cae antes de tu decisión</strong> y se puede repetir con la misma semilla.</li></ul>
<p>Es la decisión D17, corregida tras la investigación. La versión anterior no decía qué pasa con lo que el personaje no ve.</p>'''),
C('pruebas','Lo probé con cinco maneras de jugar','''<p>Un programa jugó los tres lugares de cada manera. Repetir la partida da siempre lo mismo.</p>'''+
t(['Manera','Pampa','Bosque','Quilantal'],[['Alejarse corriendo','2 heridas','2 heridas, sin acabar','fuera de juego'],['Quedarse quieto','fuera de juego','fuera de juego','fuera de juego'],['Ir a la fogata sin mirarlo','1 herida','1 herida','1 herida'],['Lo que aconseja CONAF','se va, 0','se va, 0','se va, 0'],['Ignorarlo y esquivar cada salto','llega, 0','llega, 0','llega, 0']])+
'''<p>La primera versión tenía un fallo: ir directo a la fogata salía gratis en los tres lugares. Subí lo que cuesta no mirarlo.</p>
<p><strong>La última fila es un problema que sigue ahí.</strong> Quien lee bien la línea roja nunca sale herido, y ahí el miedo se vuelve un acertijo.</p>'''),
C('td-aviso','Tangledeep: el golpe que se ve venir','''<p class="lead">Es un juego por turnos en cuadrícula. Los enemigos solo se mueven cuando tú actúas.</p><div class="tres">'''+
cu(5,[[1,2],[2,2],[3,2],[2,3],[2,1]],[[4,0,'malo'],yo],'El enemigo prepara la habilidad y marca las casillas.')+cu(5,[[1,2],[2,2],[3,2],[2,3],[2,1]],[[4,0,'malo'],[3,3,'yo']],'Tienes un turno para salir.')+cu(5,[],[[4,0,'malo'],[3,3,'yo']],'El golpe cae donde lo marcó, y ya no estás.')+
'''</div><p>En su código hay 52 habilidades con un turno de aviso y una con tres. Algunas te siguen: fijan la línea hacia ti.</p>
<p><strong>Pero los golpes normales sí tiran dados.</strong> Hay tirada para acertar, limitada entre 5 y 95 %, y luego esquiva, parada, bloqueo y crítico. El aviso es para lo grande.</p>'''),
C('td-armas','Tangledeep: cada arma es una forma','''<p class="lead">Cambiar de arma en la barra es gratis, así que eliges la forma según dónde están los enemigos.</p><div class="seis">'''+
cu(5,[[3,2]],[yo,[3,2,'malo']],'<strong>Espada.</strong> Si paras un golpe, contraatacas.')+cu(5,alr,[yo,[3,2,'malo'],[1,1,'malo'],[2,3,'malo']],'<strong>Hacha.</strong> Golpea a todos alrededor.')+cu(5,[[3,2],[4,2]],[yo,[4,2,'malo']],'<strong>Lanza.</strong> Llega a dos casillas.')+cu(5,[[3,2]],[yo,[3,2,'malo',9]],'<strong>Daga.</strong> Más daño con cada golpe al mismo.')+cu(5,[[3,2]],[yo,[3,2,'malo',5]],'<strong>Maza.</strong> Puede aturdir un turno.')+cu(5,[[4,0]],[yo,[4,0,'malo']],'<strong>Arco.</strong> Ataca de lejos.')+
'''</div><p>Los enemigos que disparan hacen la mitad de daño si te pegas a ellos. La distancia siempre es una decisión.</p>'''),
C('td-ritmo','Tangledeep: ritmo, trabajos y carácter','''<h3>Turnos extra</h3><p>Cada turno acumulas velocidad. Al juntar bastante, juegas dos veces seguidas y el juego te avisa.</p>
<label class="desl">Velocidad: <output id="ctv" for="ct"></output><input type="range" id="ct" min="100" max="130" step="5" value="115"></label><div id="tira" aria-hidden="true"></div><p id="ctx" class="note" aria-live="polite"></p>
<h3>Trabajos que se mezclan</h3><p>Aprendes habilidades en un trabajo y las conservas al cambiar a otro. Se pagan con dos reservas, resistencia y energía, que los enemigos sueltan al pelear.</p>
<h3>Enemigos con carácter</h3><p>Los hay tímidos, que huyen y, si los acorralas, pelean. Otros acechan, llaman a sus amigos o acuden al ruido de una batalla.</p>
<h3>Curarse a tiempo</h3><p>Un frasco cura poco a poco, sin gastar turno. Se rellena en fuentes, y eso empuja a explorar.</p><p class="note">La tira de turnos es una versión simplificada de su cuenta: 100 puntos por turno y uno extra al juntar 200.</p>'''),
C('rogue','Rogue: todo cabe en un dado','''<p class="lead">Chocas con el monstruo y se tira un número entre veinte. Eso es casi todo el combate.</p>
<p>La maza inicial contra un hobgoblin. En nivel 1 es tu primer golpe de la partida; cada nivel suma un 5 %.</p><div class="fila" id="rniv" role="group" aria-label="Tu nivel"><button type="button" data-n="1">Nivel 1</button><button type="button" data-n="5">Nivel 5</button><button type="button" data-n="10">Nivel 10</button></div>
<div id="d20" aria-hidden="true"></div><p class="gran"><span id="rpct"></span> de acertar</p><div class="fila"><button type="button" id="rtira">Golpear</button><span id="rdice" aria-live="polite"></span></div>
<p>Si aciertas, haces entre 4 y 10 de daño. No hay aviso, ni habilidades, ni forma del arma. La táctica está fuera del golpe: pelear en un pasillo, disparar antes, gastar una poción o irte.</p>
<p class="note">Calculado con el código de la versión 5.4.4, que conserva las reglas de sus autores; la primera es de 1980. Corregido: antes decía que pillarlo dormido sube al 55 %. Hay un bono escrito, pero atacar lo despierta antes de tirar y nunca cuenta.</p>'''),
C('diferencia','¿Cuánto se aleja Tangledeep de Rogue?','''<p class="lead">El esqueleto es el mismo. Lo que cambia es que cada turno trae más información y más opciones.</p>'''+
t(['','Rogue','Tangledeep'],[['Turnos en cuadrícula','Sí','Sí'],['Tirada para acertar','Sí','Sí, en el golpe normal'],['Matar da experiencia','Sí','Sí'],['Aviso en el suelo','No','Sí, en habilidades'],['Forma según el arma','No','Sí'],['Habilidades','No; pociones, pergaminos y varas','Sí, por trabajos'],['Turnos extra','Solo con prisa','Se acumulan y se avisan'],['Los monstruos','Persiguen; algunos vuelan o cuidan el oro','Con carácter: huyen, acechan, piden ayuda'],['Curarse','Tiempo sin pelear y pociones','Frasco, fuentes y comida'],['Morir','Se acaba la partida','Tú eliges entre tres modos']])+
'''<p>Mi lectura: <em>Rogue</em> pregunta «¿peleo o no?». <em>Tangledeep</em> pregunta además «¿dónde me pongo y con qué?».</p>'''),
C('otros','Y frente a los otros clásicos','''<p>Casi todos siguen tirando para acertar. Lo que varía es dónde ponen la táctica.</p>'''+
t(['Juego','¿Puede fallar?','Su aporte'],[['<em>NetHack</em>','Sí, dado de 20','Más fácil si está aturdido, dormido o huye'],['<em>Brogue</em>','Sí; seguro si no te ve','Sigilo, y triple daño por sorpresa'],['<em>Dungeon Crawl</em>','Sí','Alejarte puede costarte un golpe gratis'],['<em>Shattered Pixel Dungeon</em>','Sí; seguro por sorpresa','Un jefe que se hincha antes de pegar el triple'],['<em>Caves of Qud</em>','Sí, dado de 20','La reputación decide quién te ataca'],['<em>Into the Breach</em>','No','Todo anunciado; no es un roguelike clásico'],['<strong>El puma</strong>','Solo si sales de la línea','El suelo y el miedo; ganar es que se vaya']])+
'''<p>El puma está más cerca de <em>Into the Breach</em> en el golpe, y de <em>Brogue</em> en lo que no ves. De <em>Tangledeep</em> toma las casillas marcadas y el carácter del enemigo.</p><p class="note">Leí el código de <em>NetHack</em>, <em>Brogue</em>, <em>Dungeon Crawl</em> y <em>Shattered</em>; <em>Qud</em> e <em>Into the Breach</em> los leí en páginas sobre los juegos, no en su código.</p>'''),
C('real','¿Es real?','''<h3>Lo que dice CONAF</h3><p>No correr, porque puede activar su instinto cazador. No darle la espalda. Retroceder despacio, mirándolo. Parecer más grande. Defenderse con piedras o palos.</p><p>Son las mismas acciones de la prueba, y la mejor manera de jugarla es hacerles caso.</p>
<h3>Lo que inventamos</h3><ul><li>La cuenta de 0 a 100 y todos sus números.</li><li>El aviso de 2,2 segundos. Un puma real no pinta su salto.</li><li>Que haya un puma cada vez que enciendes el mando. Es para probar, no una frecuencia real.</li></ul>
<p class="note">CONAF, citado por CNN Chile el 13 de diciembre de 2026.</p>'''),
C('cuestiono','Te cuestiono','''<ul><li><strong>Puede volverse un acertijo.</strong> Si siempre sabes dónde cae, el miedo dura dos encuentros. A <em>Into the Breach</em> le pasó, según tus propios apuntes.</li><li><strong>Te gustan las cuatro cosas de <em>Tangledeep</em>, y esto toma solo dos.</strong> No hay trabajos ni combinaciones de habilidades. Con un combate raro y peligroso quizá no hagan falta, pero es una renuncia.</li><li><strong>El puma como enemigo es una mirada del afuerino.</strong> En el juego sobre la colonización habría que preguntarse quién le teme y quién convive con él.</li><li><strong>Una miniatura de 13 casillas no prueba el miedo.</strong> En NoiseLab hay niebla, noche y 64 casillas por lado. Eso solo se sabe jugándolo allí.</li></ul>'''),
C('cansa','Propuesta: que esquivar canse','''<p class="lead">Cada esquiva a tiempo gastaría fuerza, igual que una cuesta. Con poca fuerza, el paso es más lento y deja de caber en el aviso.</p>
<p><strong>Hoy:</strong> NoiseLab ya tiene la barra de fuerza y el cansancio. En la miniatura no está puesto.</p><p><strong>Qué cambia:</strong> esquivar sirve una o dos veces. Para salir bien hay que convencer al puma, no bailar con él.</p><p><strong>Esfuerzo:</strong> bajo, una vez que exista la prueba.</p>'''),
C('siguiente','Propuesta: la prueba en NoiseLab','''<p class="lead">Un mando «Puma», apagado de fábrica. Al encenderlo, aparece uno cerca y vale todo lo de estas tarjetas.</p>
<p><strong>Hoy:</strong> existen el tiempo por paso, la fuerza, la noche y la semilla. No existen el puma, las piedras ni la fogata.</p><p><strong>Cómo se sabrá si funciona:</strong> juegas cinco encuentros y explicas cada herida sin mirar la cuenta. Y me dices si dio miedo.</p><p><strong>Esfuerzo:</strong> medio. Iría después de los sistemas de supervivencia, que traerán la antorcha y el refugio.</p>'''),
]
preg=[
 dict(sel='#encuentro',tipo='oido',id='ver-encuentro',titulo='Jugar el encuentro',pregunta='¿Te gusta cómo se juega?'),
 dict(sel='#salto',tipo='oido',id='ver-suelo',titulo='El suelo decide',pregunta='¿Se nota que el suelo decide si te salvas?'),
 decide('reglas','Las cuatro reglas (D17 corregida)','reemplazo la D17 en el plan de mundo-islas por estas cuatro reglas.'),
 decide('cansa','Que esquivar canse','lo apunto como regla de la prueba en la nota de investigación.'),
 decide('siguiente','«El puma», primera prueba de combate','lo dejo en la cola de NoiseLab detrás de supervivencia, sin programarlo todavía.')]
CSS=open('estilo.css',encoding='utf-8').read(); lee=lambda p:open(p,encoding='utf-8').read()
rs=json.dumps(dict(pagina='2026-12-22-el-puma',items=preg),ensure_ascii=False)
html=f'''<!DOCTYPE html><html lang="es"><head><meta charset="utf-8"><title>El puma</title>
<meta name="claude:search" content="Baraja de tarjetas en español sobre el combate propuesto para NoiseLab: un encuentro jugable con un puma en una cuadrícula, sin dados. Explica las bases del combate de Tangledeep, el golpe de Rogue con un dado interactivo y una comparación con NetHack, Brogue, Dungeon Crawl y otros roguelikes, con decisiones que se contestan en la página.">
<meta name="viewport" content="width=device-width,initial-scale=1,viewport-fit=cover">
<link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Atkinson+Hyperlegible:ital,wght@0,400;0,700;1,400&family=Familjen+Grotesk:wght@700&display=swap"><style>{CSS}{_lee(K+'respuestas.css')}</style></head><body><main>
<nav aria-label="Tarjetas"><button id="antes" type="button">Anterior</button><span id="cuenta"></span><button id="luego" type="button">Siguiente</button><i id="avance"></i></nav>
<div class="deck" id="deck">{''.join(cards)}</div></main>
<script>window.RS={rs}</script><script>{lee('puma.js')}</script><script>{lee('ui.js')}</script><script>{_lee(K+'respuestas.js')}</script><script>{NAV}</script></body></html>'''
open('index.html','w',encoding='utf-8').write(html); print(len(cards),'tarjetas',len(html))
