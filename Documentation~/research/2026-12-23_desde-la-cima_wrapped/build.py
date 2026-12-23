# Wrapped «Desde la cima»: segunda vuelta del destino (NoiseLab 0.14.20), con la batería desde-la-cima y la plantilla de _comun/wrapped.
import sys,re,json
sys.path.insert(0,'D:/Projects/_comun/wrapped')
from plantilla import *
P=json.load(open('lecturas.json',encoding='utf-8'))
g=lambda r,s:(m:=re.search(r,s)) and m[1]
def paso(s):
    h=g(r'(\d\d:\d\d)',s); b=g(r'body ([\d.]+)',s); m=g(r'goal: (\d+) m',s); f=g(r'feels (-?\d+)',s)
    return ' · '.join(x for x in [h or '','faltan '+m+' m' if m else '','siente '+f.replace('-','−')+' °C' if f else '','cuerpo '+b.replace('.',',')+' °C' if b else ''] if x)
L={k:[paso(r[1]) for r in P[k]] for k in('costa','alero','valle','frio')}
C=[card('portada','','Desde la cima','<p class="lead">Tus respuestas, ya en la 0.14.20: interfaz discreta, comienzos con carácter y viajes de varios destinos.</p>'+vid('valle','De un valle al siguiente destino, y de ahí a otro.')),
card('interfaz','La interfaz','Solo aparece si hace falta',vid('frio','Quieto en la nieve, con el frío nuevo.')+'<p>La flecha es ahora una punta pequeña en el borde. Las barras fijas de la esquina ya no están.</p><p>Bajo tu personaje sale una línea verde cuando te falta fuerza, y otra azul o naranja cuando tienes frío o calor. Los bordes se tiñen más cuanto peor estás.</p><p class="note"><i>Breath of the Wild</i> usa un termómetro fijo que se congela o arde en los extremos, y un modo Pro que lo quita. Me quedé con la idea del Pro.</p>'),
card('comienzo','El comienzo','Despiertas en un sitio',vid('alero','Bajo un alero de roca.')+'<p>El botón <b>Start</b> elige costa, cima, alero o valle. <b>Surprise</b> los mezcla, y viene puesto.</p><p>Los aleros son escasos: si no encuentra ninguno cerca, te lo dice y empiezas en otro sitio.</p>'),
card('viaje','El viaje','Y ahora, sigue',vid('costa','Dos destinos seguidos desde una costa.')+'<p>Al llegar, <b>Go on to another goal</b> marca el siguiente, sin volver atrás. Sigues con el mismo cuerpo y la misma hora.</p><p>El destino queda ahora a 500 metros. Entre dos caminos posibles, elige el que tiene más subida, vado o rodeo.</p>'),
card('dudas','Te cuestiono','Todavía falta el peligro','<ul><li><b>Andar sigue siendo fácil.</b> En los cuatro viajes de prueba la fuerza no bajó del 86 %.</li><li><b>La cima no impresiona.</b> El terreno es suave: a ras de suelo parece una pradera.</li><li><b>El frío va al doble de lo real</b>, como pediste exagerar. En la nieve te desmayas a las 2 h 20 min del mundo.</li></ul><p>El reto de verdad llega con el puma y la supervivencia.</p>')]
Q=[ver('interfaz','La interfaz','¿Es bastante discreta? ¿Se nota a tiempo que tienes frío?'),ver('comienzo','Los comienzos','¿Se sienten distintos entre sí?'),ver('viaje','El viaje','¿Dan ganas de seguir a otro destino?')]
escribe('Desde la cima','Baraja de tarjetas en español con videos de un generador de mundos: interfaz discreta, comienzos en costa, cima, alero o valle y viajes de varios destinos. Se avanza con flechas y se responde en cada tarjeta. También: wrapped, resumen visual de una función.','ISLANDS-DESDE-LA-CIMA',C,Q,L,[],bg='#1d2b1f',linea='#3d5540',sol='#ffd030',calor='#ff8a66',frio='#8ccbff',ink='#f4f6ee')
