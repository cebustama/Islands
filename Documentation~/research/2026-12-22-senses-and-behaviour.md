# Los sentidos y el comportamiento de los animales (PL-14)

Fecha: 2026-12-22. **Investigación y diseño con prototipo en JavaScript; sin código de juego.** Responde a [`ARRANQUE_sentidos.md`](../planning/active/ARRANQUE_sentidos.md). Página para jugar y contestar: «Lo que saben de ti», https://claude.ai/artifact/Bbq9eXvvqsFd3HUEvnoRy3. Fuente y pruebas: [`2026-12-22_sentidos_wrapped/`](2026-12-22_sentidos_wrapped/) (`sentidos.js` es la regla, `prueba.js` las distancias, `emergencia.js` los controles).

**Estado:** propuesta. Lo que está por decidir es de Claudio (§7).

## 1. En corto

- **Cada sentido es un alcance en metros.** Si el otro está más cerca que el alcance, la certeza sube, más deprisa cuanto más adentro; si no, baja. Sin dados. La misma regla para quien juega, el puma y el guanaco.
- **Un animal es una fila de números.** Cada acción posible vale de 0 a 1 según hambre, miedo y lo que cree saber; gana la mayor.
- **Salió sin escribirlo:** el puma evita el lado del viento que lo delata, busca cubierta contra animales que ven y olfatea un rastro.
- **No salió solo:** el ataque justo. Andando, 36 de 46 ataques llegaban sin señal. Hace falta una regla de juego aparte: agazaparse contra quien juega siempre deja una señal.

## 2. Una regla por sentido

Certeza de 0 a 100 por cada par (quién percibe, a quién). Con `a = alcance / distancia`: si `a > 1`, sube `28 · min(a − 1, 2)` por segundo; si no, baja `100 / memoria`. Desde 25, «hay algo»; desde 75, «sé que está ahí».

| Sentido | Alcance | Qué lo acorta | Qué da |
| --- | --- | --- | --- |
| **Vista** | base × luz^noche × postura × tamaño × cubierta × lo que deja pasar cada celda de la línea | quila, matorral, tronco, peñasco, noche, agacharse, no moverse; fuera del campo de visión, 0 | la celda exacta |
| **Oído** | 10^((ruido + oído − fondo)/20): −6 dB por cada doble de distancia | río, viento y los pasos propios (se suman al fondo) | rumbo y una zona, más grande cuanto peor se oye |
| **Olfato** | pluma a favor del viento: larga, estrecha de lado, casi nada en contra; círculo pequeño sin viento | ponerse a contraviento; mucho viento la diluye | que hay algo, en una zona grande |
| **Rastro** | la celda guarda la hora del último paso; se sigue hacia la hora más nueva | el agua, y el tiempo (240 s el puma) | por dónde fue |

**Un número por suelo**, como el tiempo por paso: ruido en dB a 1 m andando (pasto 34, coirón 38, matorral 44, hojarasca 48, río 50, quila 52). El andar suma: sigilo −10, correr +10.

**Medido en el prototipo**, un guanaco que oye a una persona andando, viento de 3 m/s:

| Suelo | En calma | A dos celdas del río |
| --- | --- | --- |
| Pasto | 8 m | nada |
| Coirón | 13 m | 1 m |
| Matorral | 26 m | 2 m |
| Hojarasca | 43 m | 4 m |
| Quila | 68 m | 7 m |

Vista del guanaco sobre pasto: 107 m corriendo, 75 andando, 27 en sigilo, 26 quieto. Olfato: 44 m a favor del viento, 1 m en contra. El puma ve a una persona andando a 55 m de día y a 29 con luna; la persona ve a un puma quieto a 14 m en pasto y a 2 dentro de quila.

### Opciones comparadas

| | A. Dados por turno (*Brogue*) | B. Olor que se difunde por la rejilla (*Cataclysm*) | **C. Alcance cerrado y certeza (elegida)** |
| --- | --- | --- | --- |
| Cómo | dentro de un radio de sigilo, 25 % por turno de notarte | cada turno el olor se reparte entre vecinas | una fórmula por sentido y par |
| A favor | muy barata, muy probada | rodea obstáculos sola | sin dados (D17), con viento, y cada número se puede enseñar |
| En contra | un solo radio para todo; azar después de decidir | toda la rejilla cada turno; el código leído dice que el viento aún no está | el olor no rodea lomas ni troncos |

Del rastro se toma lo de *Brogue*: guardar la hora del paso, no una intensidad que haya que rebajar cada turno.

## 3. Lo que sabe cada uno

Por cada otro: dónde **cree** que está, radio de duda, por qué sentido, y hace cuánto. El radio crece con el tiempo. Con duda grande va a la zona, busca y se cansa (el puma olvida en 90 s, el guanaco en 40). También sabe si el otro lo está mirando a él.

## 4. Comportamiento: acciones que compiten

Acciones, las mismas para todos: lo suyo (pastar o vagar), mirar, vigilar, avisar, huir, buscar, acechar, atacar, seguir el rastro. Cada una se puntúa con hambre, miedo, certeza y distancia.

**Esconderse no es una regla nueva:** al acechar, cada celda cuesta según cuánto lo notaría la presa desde donde cree que está. De ahí salen la cubierta y el viento.

| | Puma | Guanaco |
| --- | --- | --- |
| Vista (m) / noche (exponente, 0 = igual que de día) / campo a cada lado | 55 / 0,3 / 100° | 75 / 0,5 / 155° |
| Oído (dB de más) / pisadas (dB) | +8 / −14 | +8 / +2 |
| Nariz (m) / rastro (s) | 14 / 240 | 45 / no |
| Presa | guanaco 1, persona 0,55 | — |
| Teme | persona 0,45 | puma 1, persona 0,7 |
| Ataca desde | 6 celdas (7 m) | — |
| Memoria (s) | 90 | 40 |
| Propio | — | pasta, avisa a los suyos |

Un animal nuevo es otra columna. **Honesto:** quedan tres reglas escritas a propósito para las personas: correr da más ganas al puma, agacharse un poco más, y saberse visto se las quita. La última vale también entre animales. Falta «defender» (crías, territorio) y la curiosidad, pedidas en el arranque y sin hacer.

## 5. Comprobado contra controles

150 lugares por caso, deterministas (200 partidas repetidas, 0 distintas).

| Qué | Normal | Control |
| --- | --- | --- |
| El puma empieza donde su olor lo delata: ¿acaba oliéndole el guanaco? | 0 de 150 | 130 de 150 con un guanaco sin olfato |
| Tiempo de acecho en cubierta (el lugar tiene 56 %) | 61 % | 43 % con guanacos sin vista |
| Atrapa a uno | 26 | 106 sin vista · 119 sin vista ni olfato · 31 si no avisan |

**Límites de estas pruebas.** La primera es un montaje: matorral parejo, guanaco quieto y puma que siempre sabe dónde está. En partidas libres el viento casi no se nota (lado medio +0,08, contra −0,03 sin olfato; +1 sería siempre el bueno). El 61 % supera por poco al lugar: lo que indica algo es la caída al quitar la vista. Que los guanacos avisen apenas cambia el resultado (26 contra 31).

**Cruzar el lugar con un puma hambriento** (lo hace un programa, no una persona):

| Tú | Te ataca | Te alcanza | Cruzas |
| --- | --- | --- | --- |
| Corres | 68 | 45 | 105 |
| Sigilo | 52 | 35 | 116 |
| Andas | 46 | 8 | 142 |
| Te paras y lo miras cuando notas algo | 49 | 0 | 121 |

**Acercarse a un guanaco desde 17 m** y llegar a menos de 5: corriendo 0 de 150, andando 0–1, en sigilo con el viento en la cara 9, escondiéndose como el puma 14; con el viento a la espalda, siempre 0. Es muy difícil; falta que Claudio lo juegue.

## 6. Contarlo, coste y encaje

**Contarlo.** Lo visto se dibuja, con una palabra de lo que hace. Lo oído u olido es un círculo con «?», del tamaño de la duda. Lo perdido se queda donde estaba y se borra. Lo propio, ruido (círculo) y olor (mancha), se ve siempre: así se enseña que el suelo decide. El final dice quién te notó, con qué sentido y a cuántos metros. Las celdas que alcanza el puma agazapado no están en la miniatura; quedan para «El puma».

**Coste.** Medido en JavaScript, 4 animales: 0,11 ms por segundo de mundo, y 0,35 con otras pruebas corriendo a la vez. Estimado, sin medir, para NoiseLab: 10 criaturas son 90 pares por hasta 60 celdas de línea, unas 5.400 lecturas; bastante menos de 1 ms por paso en el PC y del orden de 1 ms en el S22. El camino para esconderse es lo caro y solo lo busca quien acecha: un trabajo Burst por animal, sobre la ventana ya hecha. El terreno se sigue viendo, así que no hace falta campo de visión para las 4.096 celdas.

**Lo que NoiseLab ya tiene:** suelo, tiempo por paso, hora y luz, brisa. **Lo que falta:** línea de visión con lomas, ruido por suelo, animales. **¿Basta la brisa?** Cerca del mar, sí. Tierra adentro no: es brisa de costa y se apaga con la distancia. Hará falta usar también el viento del clima.

**El tiempo, sin resolver:** en Aventura el mundo va a ×10. Los animales deben ir al ritmo de los pasos de quien juega, y solo clima, cuerpo y reloj a ×10. Si no, el puma da diez pasos por cada uno.

## 7. Por decidir (en el wrapped)

1. Dibujar siempre el ruido y el olor propios, con botón.
2. El terreno se ve entero; solo se esconden los animales.
3. Agazaparse contra quien juega siempre deja señal y 2,2 s.
4. El guanaco entra en NoiseLab antes que el puma, detrás del destino visible.

## 8. Números reales y fuentes, con cómo se leyó cada una

**Los números de las tablas son nuestros**, elegidos para una ventana de 76 m; los reales van aquí para saber cuánto se comprimen.

| Dato | Fuente | Acceso |
| --- | --- | --- |
| Sigilo 14, mitad a oscuras y mitad quieto; 25 % por turno; olor como hora del paso | [Brogue CE](https://github.com/tmewett/BrogueCE), `time.c`, `monsters.c` | código original, en parte |
| Olor difundido por la rejilla, sin viento; sonido = fuerza − distancia, con error de 10 a 1 celdas | [Cataclysm: DDA](https://github.com/CleverRaven/Cataclysm-DDA), `scent_map.cpp`, `monmove.cpp`, `sounds.cpp` | código original, en parte |
| Urgencias de 0 a 1 que compiten, relaciones de un solo sentido con intensidad, amenaza que se desvanece | *Rain World*: [Game Developer](https://www.gamedeveloper.com/design/crafting-the-complex-chaotic-ecosystem-of-i-rain-world-i-), devlog [033](https://candlesign.github.io/Rain-World-Devlog/Pages/033) y [037](https://candlesign.github.io/Rain-World-Devlog/Pages/037), [Unity](https://unity.com/blog/exploring-procedural-design-rain-world) | páginas enteras, por un subagente |
| Guanaco: huye de un vehículo a 354 m (DE 260) en reserva y 516 (DE 258) donde lo cazan; menos con más vegetación | [Cappa et al. 2017](https://pmc.ncbi.nlm.nih.gov/articles/PMC5578636/) (Argentina) | original, en parte |
| Torres del Paine: 79 % de las presas frescas en árboles y matorral | [Journal of Zoology](https://www.cambridge.org/core/journals/journal-of-zoology/article/abs/predation-of-guanacos-lama-guanicoe-by-southernmost-mountain-lions-puma-concolor-during-a-historically-severe-winter-in-torres-del-paine-national-park-chile/673EE5986DCF4E76C63B8D1B8BDCBA20) | solo fragmento del buscador |
| Puma: ataca desde unos 15 m o menos; olfato considerado flojo, discutido | páginas de divulgación | solo fragmentos; cifras de éxito contradictorias (20 % y 80–90 %) |
| Perros: 82–99 % a 25 m según lo estable del viento; más viento, más distancia | [Sensors 8(4)](https://www.mdpi.com/1424-8220/8/4/2208) | solo fragmento |
| Pisar suave −7,5 dB, con sigilo −12,5 (vibración del suelo en edificios, no aire) | búsqueda | solo fragmento |
| No correr ni dar la espalda | [CNN Chile con CONAF](https://www.cnnchile.com/pais/conaf-entrega-recomendaciones-ante-avistamientos-de-pumas-en-torres-del-paine-que-hacer-si-me-encuentro-con-un-ejemplar/) | leída para la nota de combate |

**No encontrado:** dB de un paso a 1 m por tipo de suelo. **Fallidos:** pdf de CONICET (solo la portada), tafonomía en SciELO (403), vigilancia cooperativa en ResearchGate (403).

**Fuera de esta nota:** lomas, niebla, crías y territorio, zorro culpeo, piedras lanzadas para distraer.

## 9. Respuestas de Claudio (2026-12-23)

- **Ruido y olor propios:** ACEPTAR, con interruptor, y automático cuando una entidad los usa para detectarte.
- **El terreno se ve entero:** NO. Oscurecer lo que no se ve.
- **El ataque siempre avisa:** PENDIENTE DE EVALUAR. Con interruptor: «Vamos a probarlo».
- **El guanaco primero:** ACEPTAR. Con piedra que lo aturda y un modo con dos metas (darle y tocarlo); más adelante, cazarlo, cocinarlo y comerlo.
- **Un animal es una fila de números:** «Me encanta, esto puede ser la base del contexto interno de una entidad del tipo criatura o animal».
- **Tiempo:** uno el del mundo y otro el de las entidades y sus interacciones.
- **Pidió investigar** una vista de los sentidos desde cada entidad: [`2026-12-23-senses-view-and-guanaco.md`](2026-12-23-senses-view-and-guanaco.md), que también contesta qué come el guanaco y por qué el sigilo salía peor.
