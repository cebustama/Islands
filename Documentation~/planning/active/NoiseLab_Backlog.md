# NoiseLab: catálogo de pendientes por pieza

Escrito el 2026-12-26 a petición de Claudio («¿convendría catalogar los pendientes y replanificar?»). Reúne lo pedido y lo aceptado, agrupado por **la pieza del código que comparten**: dos ideas que usan la misma pieza se hacen juntas. El orden de las sesiones está en `NEXT_SESSION.md`. Es planificación, no autoridad.

**Estado:** `pedida` (idea de Claudio), `aceptada` (dijo que sí a un diseño), `propuesta` (del agente, sin contestar). **S** = sesión en la que cae; «—» = sin sesión asignada. Renumerado el 26-dic por la tarde: las placas son la sesión 3 y lo demás se corre un puesto; después, la 5 se parte en manada (5) y rasgos y plantas (6), y lo que sigue se corre otro.

## 0. El mundo a partir de las placas (`CombineHeight`, `EnsurePlates`, `HomeMap`)
| Idea | Estado | S | Nota de diseño |
| --- | --- | --- | --- |
| Las placas hacen continentes y cordilleras | pedida 26-dic; tabla aceptada | 3 | `ARRANQUE_placas.md`; se comprueba en el mapa del inicio |
| Punto caliente: una fila de islas que envejece | aceptada 26-dic | — | PL-23; modelo, Juan Fernández |
| Volcanes con caldera | pedida 26-dic | — | PL-24; detrás del borde donde el océano se hunde. Falta leer |
| Terremotos inspirados en Chile | pedida 26-dic | — | PL-25; usa la pieza de sucesos de la 4. Propuesta: un temblor pequeño como causa de las piedras que caen, ya en la 4 |

## 1. Moverse por la cuesta (`Slope`, `Relief`, `Walk`)
| Idea | Estado | S | Nota de diseño |
| --- | --- | --- | --- |
| El surco se desvanece hasta quedar tenue | hecha, 0.14.39 | 1 | por tiempo del mundo; no llega a cero |
| Bajar de frente también resbala, salvo en Sigilo | hecha, 0.14.39 (con palo, andando, sostiene) | 1 | misma prueba que al subir (0,18). La ruta automática tiene que contarlo: baja en diagonal o en Sigilo. Con palo, andando: por decidir (propuesta: sostiene) |
| Correr en cuesta resbala siempre, aun con palo | hecha, 0.14.39 | 1 | al subir y al bajar. El mensaje dice la causa: correr, no llevar palo o no ir en Sigilo |
| Dirigir la caída: moverse de lado mientras se resbala, para esquivar y seguir bajando | pedida 26-dic | 4 (propuesta) | `TumbleStep` ya va celda a celda: con la cruceta pulsada, la celda siguiente sería la de abajo en diagonal, si también resbala. Más adelante, la misma pieza en nieve es esquiar. Va con las piedras y la avalancha: esquivar tiene sentido cuando algo cae |
| El río arrastra celda a celda | propuesta; no cupo en la 1 | — | ficha 2 de `reference/readability-lessons.md` |

## 2. Lo que rueda y lo que pesa (`Items`, `Act`, `Bag` y la caída de la sección 1)
Una sola pieza: un cuerpo que baja con `SlipDown`, celda a celda, y se lleva o para lo que encuentra.
| Idea | Estado | S | Nota de diseño |
| --- | --- | --- | --- |
| La piedra lanzada rueda hasta abajo, y un poco más por inercia | hecha, 0.14.39 | 1 | la inercia crece con lo bajado, con tope. Hace ruido: puede espantar o atraer |
| Levantar y arrojar lo que no cabe en la bolsa: roca o guanaco muerto | roca, hecha en la 0.14.39; guanaco, pedida | 1 (roca), 4 (guanaco) | ocupa las dos manos, sin palo; se anda despacio y se tira cerca |
| Lo que cae también cuenta: aviva un fuego, calla ranas, un tronco para el tiro | fuego, ranas y luciérnagas, hechas en la 0.14.39; el tronco, solo contra animales | 1 | mira la celda donde acaba; ahora, también por donde rueda |
| La vista sigue a la piedra que rueda | **rechazada** (26-dic) | — | «prefiero que no, por defecto, aunque está interesante para pruebas» |
| Llevar lo pesado sobre la cabeza | hecha, 0.14.40 | 1 | pedida el 26-dic |
| Empujar cosas grandes, y balsa | pedida 24-dic | — | con el tronco gigante |

## 3. Sucesos de la cuesta (pieza nueva: suceso = señal, aviso, reacción)
| Idea | Estado | S | Nota de diseño |
| --- | --- | --- | --- |
| Una piedra rueda sola y hay que esquivarla | pedida 26-dic | 4 | el cuerpo que rueda de la 2, con aviso de sonido y de hacia dónde |
| Avalancha: muchísimas piedras | pedida 26-dic | 4 | la misma, muchas a la vez. Medir coste en el S22. Siempre hay una salida: roca grande, tronco o un lado |
| Derrumbe: una «burbuja de pendiente» que baja | pedida 26-dic | 4, primera versión | primero, un frente que baja, arrastra y deja suelo suelto, **sin cambiar las alturas**. Mover el terreno de verdad pide investigar: las alturas salen de la semilla |
| Perder el palo: se rompe | pedida 26-dic | 4 | propuesta: por desgaste que se ve (crujido, aviso) y no al azar. «El mundo sorprende, el combate no miente» |
| Perder el palo: te lo roba un pájaro | pedida 26-dic | 4 | suceso raro y cómico. Lo deja en su nido, que es un lugar: se puede recuperar. Candidato chileno, el tiuque: **falta leer** si roba o usa palos |

**Antes de programar los sucesos (4):** su fila en `reference/systems-matrix.md`. Lo que rueda debería alcanzar igual a quien juega, al guanaco y a la fogata; hoy no te alcanza a ti.

## 4. Que se note la historia (`Story`, `Places`)
| Idea | Estado | S | Nota de diseño |
| --- | --- | --- | --- |
| Un tramo sin flecha ni círculo | aceptada; hecha, 0.14.42 (jugada, bien) | 2 | el tercero de cada historia; vuelven si uno se aleja del rastro |
| Más tipos de lugar, y nunca dos iguales seguidos | pedida; hecha, 0.14.42 | 2 | apacheta, taller de piedra y lecho de ramas |
| Hilos, línea al encontrar, parejas, rastro y respiro | hecha, 0.14.41 (jugada, gusta) | 2 | frases ✦ IA hasta el «listo» de Claudio |
| **Dejar una piedra en la apacheta** | pedida 26-dic | sin asignar | *Interactuar* con una piedra en la bolsa. **Para qué sirve, por diseñar con Claudio** antes de programar |
| Huellas humanas | hechas como rastro, 0.14.41; como lugar propio, aceptadas | 2 / 7 | en roca y grava, piedras apiladas |
| Un fogón viejo o un rastro da una herramienta (hacha, cuchillo de piedra) | hecha una primera, 0.14.41: piedra con filo | 2 y 7 | al final de cada historia; ya corta ramas. El hacha, en la 7 |
| Recompensas por región, comarcas con carácter, hilos que se cruzan | aceptadas | — | cuando los cuatro hilos estén jugados |

## 5. La manada y las plantas (`Animals`, `Cover`, `Act`)
| Idea | Estado | S | Nota de diseño |
| --- | --- | --- | --- |
| La manada que recuerda | aceptada | 5 | tanda 4 |
| La creencia dice sobre quién es | aceptada 26-dic | 5 | con la especie de cada animal, sin cambiar la conducta; abre la puerta al puma |
| Se juntan al huir y se reúnen; la llamada llega a 60 m | aceptada 26-dic | 5 | tanda 4, puntos 6 y 7; `../../research/2026-12-capturas.md` |
| Un macho por familia y tres clases de grupo | aceptada 26-dic | 5 | tanda 4, punto 8 |
| Caiquén (bandada, ×0,5) y puye (cardumen) | aceptada 26-dic | 5b | tanda 4b; por fórmula, con prototipo antes |
| Vicuña y chilihueque manso; después huemul | aceptada 26-dic | — | piden «especie por animal» |
| Huesos de gigante según la zona | aceptada 26-dic | — | hoy todos dicen lo mismo; `../../research/2026-12-26-herds-shoals-and-flocks.md`, §8 |
| Palmas jóvenes en hilera: un gigante cerca | aceptada 26-dic | — | ficha en `../../reference/places-catalog.md`; el rastro puede ir antes que el animal |
| Gonfoterio vivo, como licencia | aceptada 26-dic | — | sesión propia, después del puma |
| Ovejas, cabras y truchas | aceptada 26-dic | — | solo cuando haya afuerinos (D-ECO-3) |
| Fauna pequeña de las cuestas (lagartija, vizcacha, minero) | pedida 26-dic | 5 (propuesta) | `../../research/2026-12-26-slope-fauna.md` |
| Sacar hojas y ofrecerlas para tocar al guanaco en paz | pedida 26-dic | 6 | une las tandas 4 y 5 en un solo gesto |
| Plantas con nombre: calafate, lenga con pan de indio | aceptada | 6 | tanda 5 |
| Fruta de temporada, que se recoge o cae al suelo | pedida 26-dic | 6 | la que cae rueda con la pieza de la 2 |
| Rasgos en la tabla de cosas (arde, rueda, se rompe, dos manos) | aceptada 26-dic | 6 | primer paso, antes de hojas y fruta; `reference/systems-matrix.md`, «Traits, not names» |
| Araucarias con piñas, y setas | aceptada | 7 | falta leer temporada y venenosas |

## 6. Madera, costa y herramientas (`Places`, `Wood`, `Items`)
| Idea | Estado | S | Nota de diseño |
| --- | --- | --- | --- |
| Ballena varada | aceptada | 7 | tanda 3 |
| Tronco gigante, y troncos de varias celdas | aceptada / pedida 26-dic | 7 | misma pieza |
| Piedra y palo: lasca, cuerda, hacha | pedida 24-dic | 7 | el hacha saca leña del tronco |

## 7. El cuerpo (`Body`, `Rest`)
**Pedido el 26-dic, contra el calor:** beber agua fría (con la sed) y sombras que se mueven con el sol (`ARRANQUE_sol_y_sombras.md`; propuesta: junto a esta sesión, por decidir). El aviso de qué hacer está hecho en la 0.14.42.
Hambre, sed e invierno (tanda 6), heridas (aceptada; una caída larga es la primera causa natural), cocina, refugio y ropa. **Sesión 8.**

## 8. El puma
Tanda 7. **Sesión 9.** Lo temerá el guanaco por la creencia de la 5; que los animales rodeen el fuego (propuesta) va aquí. **Techo de guanacos por comarca y terreno donde caza mal:** aceptado el 26-dic, `../../research/2026-12-24-one-ecosystem.md`, §4b.

## 8 bis. Lo que arde (`Wood`, `Items`, `Heat`)
| Idea | Estado | S | Nota de diseño |
| --- | --- | --- | --- |
| Una regla común: combustible, agua, viento y a qué prende | aceptada 26-dic | — | `reference/systems-matrix.md`; el primer paso de la sesión del fuego |
| Fuego que se propaga | aceptada | — | sobre la regla común; pide investigación |
| Encender la antorcha en la fogata sin gastar palo | propuesta | — | hueco visto al hacer la matriz |
| Lluvia al caminar | propuesta, sin diseño | — | sin ella, el agua no llega a una fogata |

## 9. Sueltas, cada una con su investigación
El cielo nocturno («importantísimo»), sombras que se mueven con el fuego, ver de más lejos (:4 y :8), ventana rectangular, otros animales, escrituras generadas.
