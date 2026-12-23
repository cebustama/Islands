# La vista de sentidos, el guanaco y la piedra (PL-14)

Fecha: 2026-12-23. **Investigación y prototipo en JavaScript; sin código de juego.** Sigue a [`2026-12-22-senses-and-behaviour.md`](2026-12-22-senses-and-behaviour.md) y a sus respuestas. Página: «Con sus sentidos», https://claude.ai/artifact/B2zP5NJAkbPS756VEYu1uW. Fuente: [`2026-12-23_vista-de-sentidos_wrapped/`](2026-12-23_vista-de-sentidos_wrapped/).

## 1. Lo que pidió Claudio

Un botón que, mantenido, active la vista «sentidos», cada uno con su color; verla desde cada entidad y en cada paso; campo de visión con cono y obstáculos, como en su roguelike; el sonido como un punto con «?»; el olor con la dirección de la que viene. Además: terreno oscurecido, avisar solo cuando algo te detecta, tirar piedras, un modo «caza un guanaco».

## 2. Cómo se dibuja

- **Vista (amarillo):** zona iluminada; el resto, a oscuras. Dos sombras: lo ya visto, a media luz; lo desconocido, casi negro. En marcha no se ve a la espalda (100° a cada lado la persona y el puma, 155° el guanaco); quieto se mira alrededor.
- **Oído (azul):** borde de las celdas desde las que se oiría a alguien. Irregular, porque cada suelo suena distinto.
- **Olfato (naranja):** borde y puntos que se mueven con el viento.
- **Lo percibido:** visto, el animal; oído, «?» del tamaño de la duda; olido, la especie en una zona grande.
- **Barras:** lo que llega de cada uno por cada sentido, con la raya de «lo nota», y la certeza.
- **Aviso automático:** si algo te oye o te huele, tu ruido o tu olor aparece 4 segundos, sin decir quién ni dónde.

**Límite:** la persona casi no huele (2 m), así que su naranja apenas se ve. Lo cambiarían el humo, una fogata o un animal muerto; no están hechos.

## 3. Campo de visión: opciones

| | Milazzo (el de su roguelike) | *Symmetric shadowcasting* (Ford) | **Una línea por celda que se apaga (elegida)** |
| --- | --- | --- | --- |
| Tapar | sí o no | sí o no | por partes: quila 0,35, matorral 0,7, coirón 0,93 |
| Simétrico | no comprobado | sí, según su autor | sí: 0 fallos en 40.000 pares, recorriendo siempre desde el mismo extremo |
| Coste | bajo | bajo | mayor; se reparte por celdas |

El código del roguelike está en `D:/Projects/Project-Islands/Assets/Scripts/Algorithms/AdamMilVisibility.cs`, y sus dos niveles de sombra en `Map/MapManager.cs` (`UpdateFogMap`). Si algún día hay cuevas o edificios, cualquiera de los dos primeros vale más.

**Coste medido (JavaScript, 1.024 celdas, una criatura):** 0,4 ms el terreno que ve y 0,9 ms los tres bordes; 1,0 y 1,9 ms con otra prueba a la vez. NoiseLab son 4.096 celdas con líneas el doble de largas: unas 8 veces más. En Burst y en paralelo se espera menos de 1 ms en el PC y unos pocos en el S22; **sin medir**. Se calcula al dar un paso, para uno, con clave (celda, dirección, postura, hora).

## 4. Por qué el sigilo salía peor

150 cruces con un puma hambriento, quitando una causa cada vez (`sigilo.js`):

| Caso | Te descubre | Te alcanza | Dura |
| --- | --- | --- | --- |
| Andando | 131 | 8 | 49 s |
| Sigilo | 96 | 35 | 85 s |
| Sigilo, si agacharse no tienta | 96 | 15 | 94 s |
| Sigilo, además igual de rápido | 80 | 11 | 48 s |

El sigilo sí esconde. La mayor parte del daño venía de una regla nuestra (agacharse multiplicaba por 1,2 las ganas del puma); el resto, de estar más tiempo a su alcance y de que el programa sigue agachado al ser descubierto. En esta versión la regla está quitada, a falta de su OK.

## 5. Qué come el guanaco

Vicuña, Tierra del Fuego chilena, sin ganado, 37 muestras de heces (Muñoz y Simonetti 2013, leído el pdf): pastos 29,3 % (23,7 en primavera, 37,5 en invierno; *Poa* y *Alopecurus magellanicus*), hierbas de hoja 17 (22,2 en primavera, 24,3 en verano), arbustos 16,7 (sobre todo *Empetrum rubrum*, murtilla), parecidas al pasto 16,1, árboles 14,9 (lenga y ñirre 15,2 en verano y nada en invierno; coigüe de Magallanes 22,4 en invierno). *Festuca gracillima*, el coirón, 6,8 solo en invierno. En bosques de lenga argentinos, lenga 38,7 % (Quinteros et al. 2017, en parte).

**En NoiseLab existen:** pasto (`Grass`), coirón (`tussock`), arbustos, árboles de hoja ancha sin especie, pantano y turbera. **No:** hierbas de hoja. Propuesta: un número de alimento por suelo y planta, que baja al comer y vuelve despacio; el guanaco va donde más compensa.

## 6. La piedra y los dos relojes

**Piedra, sin dados:** 10 m, tres por partida, 5 s aturdido. Acierta si el animal no sabe de ti o si estás a menos de 6 m; nunca si corre. Al caer suena, y quien no sabía de ti te cree allí. Un programa tocó a un guanaco en 114 de 150 lugares con ella y en 0 sin ella. Antes de limitar a tres y excluir al que corre, eran 134–143.

**Relojes:** las entidades avanzan con los pasos de quien juega; el mundo (hora, clima, hambre, frío) puede ir a ×10. Con algo acechando o huyendo, todo a ×1.

## 7. Por decidir (en el wrapped)

1. En la partida, solo los sentidos propios; los ajenos, como herramienta de prueba.
2. Agacharse no tienta al puma.
3. Orden: destino y frío → sentidos, guanaco y piedra → supervivencia → puma.

## 8. Fuentes, con cómo se leyó cada una

| Fuente | Para qué | Acceso |
| --- | --- | --- |
| [Muñoz y Simonetti 2013](https://dx.doi.org/10.4067/s0718-16202013000100016) | dieta en Chile | pdf original, texto y tabla 1 |
| [Quinteros et al. 2017](https://fs.revistas.csic.es/index.php/fs/article/view/9164/3388) | dieta en Argentina | original, en parte, por un subagente |
| [Ford, *Symmetric Shadowcasting*](https://www.albertford.com/shadowcasting/) | campo de visión | página entera, por un subagente |
| [Entrevista a Nels Anderson](https://www.gamedeveloper.com/design/reinventing-stealth-in-2d-with-i-mark-of-the-ninja-i-) | anillo azul del ruido | entera, por un subagente |
| [*Legends of Redwall*, 2019](https://legendsofredwall.com/?p=1333) | olor en el viento | entera, por un subagente; efectos aún fuera del juego publicado |
| [Critpoints](https://critpoints.net/2016/02/13/slow-stealth-games/), [School of Stealth](https://amara.org/subtitles/4SwBdOk0E4LH/en/1/download/How%20Stealth%20Game%20Guards%20See%20and%20Hear%20%20School%20of%20Stealth%20Part%201.en.txt) | sigilo en otros juegos | solo fragmentos del buscador |
| `AdamMilVisibility.cs`, `MapManager.cs` | el campo de visión propio | código, en parte |

## 9. Respuestas de Claudio (2026-12-23) y lo que cambió

- **Las tres decisiones: ACEPTAR.** En la partida, solo los sentidos propios (los ajenos, herramienta de prueba); agacharse no tienta al puma; orden: destino y frío → sentidos, guanaco y piedra → supervivencia → puma.
- **Vista y colores: ME GUSTA**, pero la sombra era demasiado oscura y daba claustrofobia. Dieta y dos relojes: de acuerdo. La piedra, sin responder.
- **Hecho en la miniatura:** mando *Oscuridad* (50 %; antes, 86 % lo desconocido y 56 % lo ya visto; ahora 50 y 30) y mando *Pasos que recuerdas* (0 a 12, 4 de fábrica): lo visto en los últimos pasos sigue claro y se apaga poco a poco. Se recuerda el terreno, no los animales. **Los dos mandos pasan a NoiseLab tal cual**; se guardan las últimas vistas (un byte por celda, 4 KB por paso), sin recalcular nada.
- **Al ser descubierto, cambiar de conducta** (pedido para las simulaciones). `reaccion.js`, 150 cruces, con agacharse sin tentar y la vista simétrica:

| Conducta | Ataca | Te alcanza | Cruzas | Dura |
| --- | --- | --- | --- | --- |
| Anda siempre | 46 | 8 | 142 | 49 s |
| Sigilo siempre | 25 | 4 | 146 | 100 s |
| Sigilo; al notarlo, anda | 20 | 3 | 147 | 86 s |
| Sigilo; al notarlo, corre | 62 | 30 | 120 | 66 s |
| Sigilo; al notarlo, de pie y lo mira | 29 | 2 | 123 | 133 s |
| Sigilo; lo mira si está cerca, y si no anda | 26 | 2 | 134 | 109 s |

Con la regla corregida el sigilo ya sale mejor que andar. Reaccionar corriendo es lo peor. Las diferencias de 2 a 4 son demasiado pequeñas para ordenar las demás. «Descubierto» es aquí «la persona nota al puma», que es lo único que ella puede saber. Pelear no está hecho.
