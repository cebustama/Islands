# Combate en roguelikes (investigación)

2026-12-22. Lectura, sin código. Responde a [`ARRANQUE_investigacion_combate.md`](../planning/active/ARRANQUE_investigacion_combate.md) y contrasta D17 («el mundo sorprende, el combate no miente», `mundo-islas/PLAN.md`). **Estado: propuesta, sin contestar por Claudio.**

**Criterios de Claudio (22-dic):** el combate debe ser **raro y peligroso**; huir, esconderse o negociar son salidas de verdad. De *Tangledeep* le gusta todo lo preguntado (posición y habilidades, trabajos y combinaciones, leer a los enemigos, ritmo y ambiente) y «la generación de mapas. Siempre hay algo interesante, tesoros, lugares secretos y variedad de enemigos».

## En corto

1. **No tirar para acertar es una elección, no la norma.** Cuatro de los cinco juegos comprobados tiran (*Tangledeep* también). *Into the Breach* no.
2. **D17 se sostiene, con dos correcciones:** el combate no miente, pero **puede callar** lo que el personaje no ve, si antes deja una señal; y solo se anuncian los golpes que cuentan, no cada gesto.
3. **En campo abierto no hay pasillos: su papel lo hacen lo que tapa la vista, la distancia y el cansancio.** NoiseLab ya tiene las tres piezas a medias.
4. **Primera prueba propuesta: un puma.** Las recomendaciones de CONAF para un encuentro ya son un sistema de combate sin combate.

## La tabla

| Problema | Cómo lo resolvió cada juego | Qué tomamos |
| --- | --- | --- |
| **Acertar o no** | *Tangledeep*: tira; precisión limitada a 5–95 %, y después resta la esquiva de la armadura. *Brogue*: tira; acierto seguro si el otro duerme, no te ha visto o está atrapado (daño ×3; ×5 con daga). *Shattered PD*: dos tiradas enfrentadas; por sorpresa, defensa 0. *Caves of Qud*: 1d20 contra esquiva, y luego tres tiradas de penetración. *Into the Breach*: ninguna en tu turno; solo una pequeña defensa al azar de los edificios | **Sin tirada.** Con pocos combates y graves, la suerte no se compensa a lo largo de la partida (razonamiento nuestro). De *Brogue* y *Shattered*: la sorpresa como ventaja fija, no como probabilidad |
| **Qué se anuncia** | *Into the Breach*: todo, con objetivo y tipo de ataque. *Tangledeep*: solo las habilidades cargadas; pinta las casillas, espera un turno y ejecuta lo guardado (52 habilidades con espera de 1 turno y una de 3); algunas siguen al objetivo con una línea. *Shattered PD*: el jefe Goo se hincha antes de un golpe de daño triple | El modelo de *Tangledeep*: **casillas pintadas y un turno para salir**, solo en el golpe grave. Lo demás se lee en la postura |
| **Por qué moverse importa** | *Hoplite*: se ataca al moverse. *Brogue*: látigo, lanza y mangual golpean formas distintas; hay enemigos que evitan los pasillos. *Rogue Fable IV*: su autor avisa de que, sin movimientos grandes, todo acaba en una fila de enemigos y el jugador retrocediendo | Un arma es **una forma en el suelo**, no un número mayor. En la primera prueba, solo salir de la línea y poner un tronco en medio |
| **El tiempo** | *Tangledeep*: cada uno acumula carga y actúa al llegar a 100; al llegar a 200, turno extra **avisado en pantalla**. *Brogue*: duración propia para mover y atacar (un chacal se mueve en 50, tú en 100). *Cataclysm*: el cuerpo a cuerpo gasta aguante | Ya lo tenemos mejor: `StepRule` da milisegundos por paso. **El otro gasta el mismo tiempo que tú.** El terreno decide la carrera sin reglas nuevas |
| **Terreno abierto** | *Cataclysm* (documento de diseño): en el campo las amenazas son pocas pero difíciles de dejar atrás; el bosque corta la vista, a favor y en contra. *Brogue*: el follaje tapa la vista y se aplasta al pisarlo | La cubierta como escondite, para los dos. Quila, bosque y peñascos ya están en las celdas |
| **No pelear** | *Brogue*: un número de sigilo (14; mitad a oscuras, mitad si descansas) y enemigos que huyen al 25 % de vida. *Tangledeep*: los tímidos huyen y, acorralados, pelean. *Cataclysm*: cada animal tiene enfado y moral, y su actitud se lee en una palabra («Fleeing!», «Tracking.», «Ignoring.»). *Qud*: con reputación de 250 o más, ni los agresivos atacan. *UnReal World*: casi todo animal huye y se le caza **cansándolo** | **Enfado y miedo por separado, y la actitud en una palabra.** La reputación es de la capa social (H3) |
| **Que huir no salga gratis ni sea imposible** | *DCSS*: si te alejas y el monstruo te alcanza, 1 de cada 3 veces te golpea gratis | No: es un dado. Aquí cuesta **fuerza**, que ya se mide |
| **Que matar no sea lo que se premia** | *DCSS* y *Shattered PD* dan experiencia por matar. En *Brogue* no hay nivel de personaje en el código leído; lo único parecido cuenta casillas exploradas, y sirve a los aliados | **Nada por matar.** El premio es seguir vivo, y lo que se encuentra |
| **Aprender al morir** | *Tangledeep*, tres modos: *Heroic* (muerte definitiva; quedan el banco y el pueblo), *Adventure* (vuelves al pueblo y pierdes la mitad del dinero, los JP y la XP) y *Hardcore* (se borra todo) | Para el prototipo, una línea al acabar: **qué lo causó y qué lo habría evitado**. Qué se conserva, cuando haya pueblo |

## D17, corregida

> **El mundo sorprende; el combate no miente, aunque puede callar.**
> 1. Atacar no lleva tirada de acierto. Un golpe da en las casillas que marcó; si no estás, falla.
> 2. Todo golpe que hiera se anuncia y deja al menos una acción para responder.
> 3. Lo que el personaje no percibe no se anuncia, pero **deja una señal antes**: huella, pájaros que callan, hierba que se mueve. Nadie muere por algo que no podía saber.
> 4. El azar cae antes de tu decisión (dónde está, cuánta hambre tiene) y sale de la semilla, el turno y quién actúa.

**Lo que hay en contra, y es serio.** Los apuntes de Claudio del postmortem de *Into the Breach* terminan en «puzzle game mascarading as strategy game»: anunciarlo todo vuelve el combate un rompecabezas y obligó a una sola pantalla, disparos en línea recta y enemigos fijos. Su autor dice también que, sin azar, empieza a sentirse como un puzzle. Los puntos 2 y 3 buscan evitarlo. Si la prueba sale a rompecabezas, D17 se revisa.

## La primera prueba: «El puma»

**Por qué un puma.** Es chileno, solitario, raro y peligroso, y no exige gente, armas ni inventario. CONAF pide (CNN Chile, 13-dic-2026): no correr, porque «puede activar el instinto cazador del puma»; no darle nunca la espalda; retroceder despacio mirándolo; parecer más grande; y, si es agresivo, defenderse con piedras y palos. **Cada frase es una regla.**

**Qué se ve.** Un signo nuevo en la ventana de *Walk* y una palabra al pie: *te observa · se acerca · se agazapa · se va*.

| Lo que haces | Tiempo | Efecto en su decisión |
| --- | --- | --- |
| Alejarte con un paso normal | el de `StepRule` | Sube mucho: le das la espalda |
| Retroceder mirándolo | el doble | Baja un poco |
| Plantarte y parecer más grande | 3 s | Baja; menos cada vez que lo repites |
| Tirar una piedra | 2 s | Baja mucho, si hay piedra cerca (suelo roto o peñasco) |
| Quedarte junto al fuego | — | No entra en la luz |

- **Una sola cuenta, la decisión del puma (0 a 100), sin dados.** De 0 a 30 se va; hasta 60 observa; hasta 90 se acerca; por encima, si está a 6 celdas o menos, se agazapa.
- **Agazaparse es el aviso:** se pinta la línea de celdas del salto y tienes una acción. Salir de la línea o dejar un tronco en medio lo hace fallar. Si acierta, una herida baja un cuarto el máximo de la barra de fuerza; tres, fuera de juego.
- **Azar, solo al nacer:** dónde está y con cuánta hambre, por semilla.
- **La señal previa:** antes de verlo, un aviso al pie («algo se movió en la quila, al norte»).

Todos estos números son **nuestros**, para empezar. Los datos reales de velocidad y distancia de ataque no se pudieron leer.

**Dónde encaja (código leído, sin ejecutar):**
- Todo el tiempo de quien camina pasa por `SpendTime` (`NoiseLab.Body.cs`): ahí gasta el puma los mismos segundos.
- El paso del puma usa `StepRule` con un factor propio; `Body` ya está escrito para darse a otras criaturas.
- Hoy no hay ni línea de visión ni otra criatura: es lo nuevo de verdad.
- Mando *Puma*: 0 = apagado, con los bits de antes. Nada en `Runtime/`, ni en el código del mapa.

**El límite que hay que aceptar.** La ventana son 64 × 64 celdas: se ve a unos 38 m. Los 50 m de CONAF ya quedan fuera, así que las distancias van comprimidas (D-HZ-38 lo permite). Ampliar la vista con la altura, idea de Claudio del mismo día, ayudaría, pero no hace falta para probar.

**Coste.** Una criatura y una búsqueda de camino por acción, sobre 4.096 celdas, como la que ya hace un toque. Se espera del mismo orden; **sin medir**.

**Cómo se sabe si funciona:**
1. Batería que se graba sola, misma semilla: correr acaba en salto; retroceder y plantarse, en que se va; el tronco para el salto. Dos pasadas dan lo mismo.
2. Claudio juega cinco encuentros y, tras cada herida, dice por qué ocurrió. Si alguna vez no puede, falla.
3. La pregunta de fondo: ¿dio miedo o pareció un puzzle?

**Riesgo conocido:** el PC y el S22 difieren en unas 40 de 4.096 celdas; un encuentro podría acabar distinto en cada aparato.

**Fuera de la prueba:** armas, botín, varios enemigos, gente, habilidades y trabajos.

### Las otras dos que se compararon

| Prueba | A favor | En contra |
| --- | --- | --- |
| **El puma (recomendada)** | Prueba D17, el terreno y no pelear a la vez; pocas piezas | Hay que inventar los números |
| Cazar un guanaco cansándolo (*UnReal World*) | Usa la barra de fuerza en los dos; muy de aquí | Huye a 160–400 m según resúmenes de búsqueda, y la ventana ve 38: pide huellas y otra vista |
| Un encuentro con gente | Lo más cercano al tema del juego | Sin capa social (H3), hablar sería un botón. Hacerlo mal pesa más que no hacerlo |

## La miniatura jugable y lo que enseñó

Wrapped «El puma»: https://claude.ai/artifact/CKBuGoA3qBVmcMgJ7bsPxu. Fuente en `2026-12-22_el-puma_wrapped/` (`puma.js`, la lógica; `node prueba.js`, cinco maneras de jugar en tres lugares, dos pasadas iguales y 3.000 partidas sin estados imposibles). Es una miniatura de 13 × 13 en JavaScript, no NoiseLab.

- **Pasar de largo salía gratis** con los primeros números. Moverse sin mirarlo o acercarse sube ahora la cuenta casi tanto como darle la espalda (+12, +14 y +14).
- **Hacer lo que dice CONAF** termina sin heridas en los tres lugares; correr y quedarse quieto salen mal.
- **Quien esquiva bien cada salto nunca sale herido.** Es el riesgo de puzzle, visto en la prueba. Regla aceptada: que esquivar gaste fuerza.
- **El suelo decide:** con un aviso de 2,2 s cabe un paso en pasto (1,4 s; 2,0 en diagonal), no uno en quila (4,3) ni retroceder (2,8).

## *Tangledeep* frente a *Rogue*

*Rogue* 5.4.4 (`fight.c`): 1d20 + bonos ≥ 20 − nivel − armadura. La maza inicial contra un hobgoblin acierta el 35 % en nivel 1 y hace 4–10; cada nivel suma un 5 %, y un acierto lo mata unas 84 de cada 100 veces (tiene 1d8 de vida). **Corregido el mismo día:** hay un +4 contra quien duerme (`fight.c:442`), pero al atacar tú, `fight()` llama antes a `runto()`, que lo despierta: ese bono no llega a contar. Los monstruos persiguen, con prisa o lentitud en pasos dobles o alternos; la vida vuelve tras un rato sin pelear. *NetHack* (`uhitm.c`) mantiene el d20, con +2 si el otro está aturdido, dormido o huyendo.

*Tangledeep* conserva turnos, cuadrícula, tirada y experiencia por matar. Añade el aviso en casillas, armas con forma, habilidades por trabajos, turnos extra acumulados, monstruos con carácter, un frasco que no gasta turno y tres modos de muerte.

## Lo que decidió Claudio (22-dic, en el wrapped)

- **D17 corregida: aceptada** («me parecen buenas reglas»). Pasa a `mundo-islas/PLAN.md`.
- **Que esquivar canse: aceptada.** Regla de la prueba: cada esquiva a tiempo gasta fuerza; con poca, el paso es más lento y deja de caber en el aviso.
- **«El puma», primera prueba: aceptada**, en cola detrás de supervivencia. El botón solo dice que hay un puma cerca, **no dónde**; aparece algo fuera de la vista y te percibe con sus sentidos.
- **Antes, una sesión de sentidos:** `planning/active/ARRANQUE_sentidos.md`.
- **«El puma no es enemigo, es un animal con instinto.»** No pelear tiene que ser siempre factible. Si ataca, uno se defiende; quien quiera provocarlo, puede, y tendrá que luchar con un puma.
- **Formidable.** Su referencia es *Red Dead Redemption*: escondido entre arbustos, mata al caballo y ataca en segundos. Más aún si protege a sus crías. Encaja con la regla 3: si no lo percibes, no hay línea roja, solo la señal previa.
- **Le gustan** los monstruos con carácter y las armas con forma, y quiere comportamiento emergente con reglas propias. Lo de los otros clásicos, al plan: «estamos en hombros de gigantes».
- **El suelo decide** se nota, pero «para mí, que lo programo»: falta transmitirlo a quien juega.

**Orden:** telemetría y Aventura mínima → sentidos → supervivencia → «El puma» → el segundo animal. (Claudio, 22-dic: los sentidos, justo después de la sesión ya definida.)

**Sin resolver:** qué pasa si alguien quiere luchar con el puma. La prueba no tiene armas ni heridas del animal.

**Propuestas del agente, sin decidir:**
- **Siguiente encuentro: el guanaco.** Es el puma al revés: el peligro eres tú, y el viento y el ruido te delatan. Si sale de la misma regla con otros números, el modelo es general. Con los dos en el mapa, el puma puede preferir al guanaco.
- **Después:** una puma con crías (defender en lugar de cazar) o una jauría de perros (varios a la vez).
- **Armas con forma, empezando por un palo:** golpea al lado y mantiene a raya; una lanza llega a dos casillas; las boleadoras enredan de lejos.

## Lo que queda apuntado para después

- **«Siempre hay algo interesante» es del mapa, no del combate.** Encaja con la fase P del roadmap (puntos de salida) y con las señales: que lo raro del paisaje se note desde lejos.
- **Trabajos y combinaciones:** un oficio como conjunto de formas en el suelo y de maneras de no pelear. Después de la primera prueba.
- **Actitud en una palabra** para toda criatura, también la gente: puente con Buffer Souls.

## Cómo se leyó cada fuente

| Fuente | Acceso |
| --- | --- |
| *Tangledeep*, código del autor (`aaversa/tangledeep`, `8c297da`, 2024): `CombatManagerScript.cs`, `Monster_TurnBehavior.cs`, `GameMasterScript_*`, XML | original, en parte. Es el código público, no la versión que se vende hoy |
| *Brogue CE* (`6623152`): `Combat.c`, `Time.c`, `Monsters.c`, `Globals.c` | original, en parte |
| *Shattered Pixel Dungeon* (`f04c9b0`): `Char.java`, `Mob.java`, `Goo.java` | original, en parte |
| *DCSS* (`83eead0`): `mon-act.cc`, manual | original, en parte |
| *Rogue* 5.4.4 (`Davidslv/rogue`, `f4653c2`): `fight.c`, `chase.c`, `daemons.c`, `extern.c`; *NetHack* 5.0: `uhitm.c`, `allmain.c` | original, en parte |
| *Cataclysm: DDA* (`1691072`): `monster.cpp`, documentos de diseño | original, en parte. El aguante, solo por búsqueda en el código |
| *Into the Breach*: apuntes de Claudio del postmortem (Google Drive) y captura de sus referencias | leídos enteros; la charla, no vista |
| *Into the Breach*: [claridad](https://gamedeveloper.com/design/-i-into-the-breach-i-dev-on-ui-design-sacrifice-cool-ideas-for-the-sake-of-clarity-every-time-) e [IGF](https://gamedeveloper.com/game-platforms/road-to-the-igf-subset-games-i-into-the-breach-i-) | enteras, por sub-agente |
| *Caves of Qud*: [Combat](https://wiki.cavesofqud.com/wiki/Combat), [Reputation](https://wiki.cavesofqud.com/wiki/Reputation) | enteras, por sub-agente |
| *UnReal World*: [Combat](https://www.unrealworld.fi/wiki/index.php?title=Combat) (de 2019), [Hunting](https://www.unrealworld.fi/wiki/index.php?title=Hunting) | enteras, por sub-agente |
| [*Rogue Fable IV*](https://justin-wang123.itch.io/rogue-fable-iv/devlog/649194/game-design-combat); [*Positional Dungeon Crawling*](https://gamedeveloper.com/design/positional-dungeon-crawling) (de aquí sale *Hoplite*) | enteras, por sub-agente |
| Puma: [CNN Chile con CONAF](https://www.cnnchile.com/pais/conaf-entrega-recomendaciones-ante-avistamientos-de-pumas-en-torres-del-paine-que-hacer-si-me-encuentro-con-un-ejemplar/), [Meganoticias](https://www.meganoticias.cl/nacional/538585-conaf-advierte-posibles-ataques-pumas-turistas-torres-del-paine-13-12-2026.html) | enteras, por sub-agente |
| Guanaco: distancias de huida (163 m; 300–400 m) | solo resumen de búsqueda |
| Pumas contra perros (PeerJ 3701); capítulo de Donadio sobre guanacos | no abrieron (403) |
| *Cogmind* (dos entradas del blog) | en parte; **no dicen** si matar da experiencia: no se usa |
| *Hoplite* (ficha oficial), *Jupiter Hell* (wiki) | no abrieron; *Jupiter Hell* queda sin mirar |

Los repositorios se clonaron en una carpeta temporal y no se copió código. El de *Tangledeep* no trae licencia: leer, sí; reutilizar, no.
