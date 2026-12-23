# Wrapped «Un lugar al que llegar»: medios de la batería un-lugar (2026-12-23) y sus registros, con la plantilla de _comun/wrapped.
import sys,re,json
sys.path.insert(0,'D:/Projects/_comun/wrapped')
from plantilla import *
P=json.load(open('lecturas.json',encoding='utf-8'))
g=lambda r,s:(m:=re.search(r,s)) and m[1]
c=lambda x:str(x).replace('.',',')
def paso(s):
    h=g(r'(\d\d:\d\d)',s); b=g(r'body ([\d.]+)',s); m=g(r'goal: (\d+) m',s); f=g(r'feels (-?\d+)',s)
    return ' · '.join(x for x in [h or '','faltan '+m+' m' if m else '','siente '+f.replace('-','−')+' °C' if f else '','cuerpo '+c(b)+' °C' if b else ''] if x)
L={k:[paso(r[1]) for r in P[k]] for k in('bosque','playa','rio','frio-abrigo')}
R=lambda n:[json.loads(l) for l in open(n,encoding='utf-8')]
T=lambda n:[(r['w']/60,r['body']) for r in R(n)]
G=[dict(id='g-frio',x=[0,240],y=[27,38],xm=[[0,'0 h'],[60,'1 h'],[120,'2 h'],[180,'3 h'],[240,'4 h']],ym=[[28,'28°'],[30,'30°'],[35,'35°'],[37,'37°']],
 series=[['Antes','calor',T('07-frio-antes.jsonl'),[12,29]],['Ahora','frio',T('08-frio-ahora.jsonl'),[130,33.6]],['Con ropa','sol',[(0,37),(240,37)],[170,36.2]]])]
fila=lambda *x:'<tr>'+''.join(f'<td>{y}</td>' for y in x)+'</tr>'
C=[card('portada','','Un lugar al que llegar','<p class="lead">La 0.14.18 trae lo que pediste: cada aventura tiene un destino visible y el frío se ajusta.</p>'+vid('bosque','Aventura 2: 300 m por el bosque hasta el destino.')),
card('destino','Lo nuevo','Sigue la flecha dorada',vid('playa','Playa: la primera dirección caía al mar, así que eligió otra.')+'<p>La flecha gira a tu alrededor y dice cuántos metros faltan. Cuando el destino entra en pantalla, se vuelve un marco dorado. Llegar termina la aventura.</p><p><b>Goal</b> cambia la distancia de la próxima aventura, de 0 a 600 metros. En 0 no hay destino.</p>'),
card('camino','Lo nuevo','Siempre se llega a pie',vid('rio','Junto a un río que arrastra, al caer la tarde.')+'<p>Antes de poner el destino, busca un camino andando o vadeando, nunca a nado. Si no lo hay, prueba otra dirección.</p><p>En 84 aventuras seguidas encontró camino. Recorrí diez caminos de punta a punta, en bosque, pradera, playa y ribera, y todos llegaron.</p>'),
card('frio','Lo que pediste','El frío mata más despacio',grafica('g-frio','Temperatura del cuerpo durante cuatro horas a unos diez grados bajo cero, antes, ahora y con ropa')+'<p>Quieto en la nieve, sintiendo unos −12 °C. Antes te desmayabas a los 74 minutos. Ahora, tras cuatro horas, sigues consciente por poco.</p><p>El error era usar en el aire la velocidad del agua fría.</p>'),
card('mandos','Lo nuevo','Frío y abrigo, con mando',vid('frio-abrigo','Las mismas cuatro horas, con Warmth en 30.')+'<ul><li><b>Cold</b>: 1 es lo publicado, 0 apaga el frío y 4 es casi como antes.</li><li><b>Warmth</b>: lo que abriga tu ropa. Con 30, unas dos capas, esa noche no te hace daño. Empapada pierde casi todo.</li></ul><p>Después, la ropa del inventario moverá ese número.</p>'),
card('real','¿Es real?','Se acerca al modelo publicado','<p>Horas hasta 30 °C de cuerpo, sin ropa y quieto:</p><table><tr><th>Aire</th><th>Publicado</th><th>NoiseLab</th></tr>'+fila('−30 °C','1,8 h','1,9 h')+fila('−20 °C','2,5 h','2,6 h')+fila('−10 °C','4,1 h','3,9 h')+fila('0 °C','9,0 h','8,2 h')+'</table><p>Con ropa acierta menos: a −50 °C salen 2,6 horas y lo publicado es 4,0.</p><p class="note">Fuente: Tikuisis, 1995, leído solo en su resumen. El autor llama especulativas a sus propias cifras. Busqué datos de la tragedia de Antuco para comparar y no encontré números fiables.</p>'),
card('dudas','Te cuestiono','Lo que no me convence todavía','<ul><li><b>Llegar es fácil.</b> En los recorridos con cuerpo normal nadie estuvo cerca de morir: son 300 metros y una hora del mundo.</li><li><b>El destino no es nada.</b> Es un punto en el suelo, sin objeto ni motivo.</li><li><b>No avisa de una noche fría.</b> Comprueba que hay camino, no que tu cuerpo aguante.</li><li><b>Elegir el comienzo</b> (costa, cima, alero, valle) no ha entrado en esta tanda.</li></ul>'),
card('cadena','Propuesta · Islands','Un viaje de varios destinos','<p>Al llegar, un botón marca el siguiente destino y sigues con el mismo cuerpo: el cansancio, el frío y la hora se acumulan. La pregunta pasa a ser hasta dónde llegas.</p><p class="note">Hoy: cada destino termina la aventura. Esfuerzo: código, pequeño.</p>'),
card('comienzo','Propuesta · Islands','Elegir dónde despiertas','<p>Un botón con costa, cima, alero o valle, además del azar de ahora.</p><p class="note">Hoy: el comienzo solo mira que el sitio sea habitable. Esfuerzo: código, mediano, porque hay que buscar cada tipo de sitio en el mapa.</p>')]
Q=[ver('destino','La flecha','¿Se entiende? ¿Estorba para ver el terreno?'),ver('camino','La distancia','¿300 metros es poco, bien o mucho?'),ver('frio','El frío nuevo','¿Lo dejo realista, o prefieres que apriete más?'),
decide('cadena','Un viaje de varios destinos','añadir el siguiente destino con el mismo cuerpo en la próxima tanda de código.'),decide('comienzo','Elegir dónde despiertas','añadir los comienzos a elegir en la próxima tanda de código.')]
escribe('Un lugar al que llegar','Baraja de tarjetas en español con videos de un generador de mundos: destino visible en cada aventura, camino comprobado a pie, frío ajustable y abrigo. Se avanza con flechas y se responde en cada tarjeta. También: wrapped, resumen visual de una función.','ISLANDS-UN-LUGAR-AL-QUE-LLEGAR',C,Q,L,G,bg='#1d2b1f',linea='#3d5540',sol='#ffd030',calor='#ff8a66',frio='#8ccbff',ink='#f4f6ee')
