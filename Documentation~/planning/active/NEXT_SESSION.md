# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice «continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** (el historial está en `changelog-ssot.md`).

Escrito: 2026-12-26. La caída de la 0.14.38, jugada: «está genial». **Ruta replanificada ese día y pendiente del sí de Claudio**: agrupa por pieza del código. Catálogo completo en `NoiseLab_Backlog.md`.

---

Proyecto Islands.PCG, NoiseLab: **sesión 1, resbalines y cosas que ruedan** (si Claudio prefiere el orden anterior, la sesión 2).

**Antes de empezar, en dos minutos:**
1. `git status` y `git log -3` en Islands; compararlos con `CURRENT_STATE.md`.
2. Leer la ficha `islands-leer-la-cuesta` de «Pendientes por probar» y las respuestas del wrapped de la 0.14.35 (https://claude.ai/artifact/8VHpUa7P1tySfUbGKhMpoZ, colección `respuestas`).
3. La lectura de la cuesta (0.14.37) y la caída (0.14.38) están aprobadas: no se rehacen. Sacar del S22 el registro `World made in` y `Home map:` (tiempos sin medir).
4. Medidas y decisiones de la cuesta: `research/2026-12-26-reading-a-slope.md`.
5. Recordar el foco general (`_comun/foco.md`: Carrera y ALWTTT) en una línea.
6. Mirar qué proyecto tiene abierto Unity: si no es el anfitrión de Islands, el puente no contesta. Se puede abrir en un editor aparte; el de ALWTTT no se toca.

## La ruta (propuesta el 26-dic)
| Sesión | Qué | Pieza que comparte | Cubre |
| --- | --- | --- | --- |
| **1** (la próxima) | Resbalines y cosas que ruedan | un cuerpo que baja celda a celda | surco que se desvanece, resbalar al bajar y al correr, piedra que rueda, levantar y arrojar una roca; si cabe, lo que cae también cuenta y el río celda a celda |
| **2** | Que se note que es una historia | rastro en el suelo | tanda 2, huellas humanas (de la 3) y herramienta en el fogón viejo |
| **3** | La cuesta está viva | sucesos: señal, aviso, reacción | piedra que cae, avalancha, derrumbe, palo que se rompe, pájaro ladrón, cargar un guanaco muerto |
| **4** | La manada y las plantas | recoger y ofrecer | tandas 4 y 5, hojas para tocar al guanaco y fruta de temporada |
| **5** | Madera, costa y herramientas | cosas de varias celdas | ballena y tronco gigante (de la 3), troncos anchos, lasca y hacha, araucarias y setas |

Después: **6**, el cuerpo (tanda 6, heridas y cocina), y **7**, el puma. Antes, cinco sesiones llegaban hasta el hambre; ahora entra en ellas todo lo pedido el 26-dic y el hambre pasa a ser la sexta.
**Si una sesión se llena:** cae lo marcado «si cabe», nunca las pruebas. La 3 y la 4 son las más cargadas; se parten antes que hacerse a medias.
**Historias** (`../../research/2026-12-24-story-threads.md`) y **ecosistema** (`../../research/2026-12-24-one-ecosystem.md`) siguen siendo las dos líneas de fondo.

## Sesión 1 · Resbalines y cosas que ruedan
1. **El surco** se desvanece con el tiempo del mundo hasta quedar muy tenue.
2. **Bajar de frente** por donde se resbala también resbala, **salvo en Sigilo**, que es bajar con cuidado. Marco y cruceta en rojo también hacia abajo, y la ruta automática lo cuenta. *Decidir:* si el palo sostiene al bajar andando (propuesta: sí).
3. **Correr en cuesta** resbala siempre, con palo o sin él.
4. **Un mensaje por causa:** subir sin palo, bajar sin cuidado o correr; cada uno dice qué hacer.
5. **La piedra lanzada rueda** hasta abajo y sigue un poco por inercia (`SlipDown` ya da el camino). Hace ruido al rodar.
6. **Una roca que no cabe en la bolsa** se levanta con las dos manos, se arroja cerca y rueda.
7. Si cabe: lo que cae también cuenta, y el río que arrastra celda a celda.

**Antes de programar:** nota corta de investigación de la inercia (fórmula cerrada) y medir en seis laderas cuánto se rueda y cuántas bajadas normales pasan a resbalar: si casi todo bajar obliga al Sigilo, se cansa uno del juego.
**Hecho cuando:** batería con un caso por causa de resbalón, con palo y sin él, y la piedra acaba siempre en el mismo sitio con la misma semilla.

**Decisiones:** si Claudio no dice otra cosa, valen las propuestas de cada documento (D-LINK-1..3, D-THREAD-1..3, D-ECO-1..3). No se le vuelven a preguntar todas: solo la que una tanda necesite y no se pueda deshacer.

## Tanda 2 · Que se note que es una historia (aceptada)
**Orden dentro de la sesión:** hilos y línea al encontrar (5 y 3), parejas (2), rastro (1) y respiro (4). El hilo es una tabla y un estado, barato; pero **la sesión no se cierra sin rastro**: solo en una frase puede volver a no notarse. Si no cabe todo, cae el respiro. El rastro empieza por la pareja presa del puma → fogón (D-LINK-1) y se inclina según el hilo (el frío busca abrigo; la sed, el agua).
**Hecho cuando, además de lo de siempre:** diez mil historias en batería sin frase repetida, todas con giro y final, e iguales dos veces; y Claudio juega una y dice, sin mirar, quién pasó y qué quería.

Lo que no notó (24-dic): **el paso al siguiente lugar** y **que sea una historia**. La zona, la flecha y la frase sí las vio.
1. **El rastro en el suelo entre dos lugares** (aceptado): `planning/exploration/Chained_Places_Seed.md`; D-LINK-1..3 por decidir. Meta de Claudio: **que un día no hagan falta la flecha ni el círculo.**
2. **Solo parejas con sentido, o buscar más lejos.** En sus cuatro partidas de la 0.14.32 hubo seis pasos: **tres llevaron a otro lugar igual**, dos a uno suelto y solo uno (fogón → presa del puma) a una pareja con sentido. `StoryScore` prefiere las parejas, pero solo entre lo que ya encontró cerca.
3. **Una línea discreta al encontrar cada lugar:** número, nombre y qué lo une al anterior.
4. **Respiro tras lo duro** (aceptado el 24-dic; esperaba a saber qué era «NO SE NOTA», y ya se sabe): si el último tramo tuvo mucha subida o vado, `StoryScore` favorece fogón o laguna. `goalClimb` y `goalWade` ya se calculan (`NoiseLab.Goal.cs`), pero se borran al buscar: hay que guardarlos. Usar el tramo y no el cuerpo, para que se repita. No debe pesar más que las parejas con sentido (punto 2). Origen: *Spelunky*, `research/2026-12-capturas.md`.
5. **Un hilo por historia** (aceptado el 24-dic): alguien pasó antes, con un solo deseo, un giro y un final; cada lugar se cuenta desde ahí. Diseño, 44 frases en borrador y comprobaciones en `../../research/2026-12-24-story-threads.md`. Sus frases se leen antes en «Textos pendientes» (`islands-hilos-frases`): sin el «listo» de Claudio van marcadas ✦ IA.

## Tanda 3 · Lugares (aceptados)
- **Ballena varada, huellas humanas (no tienen por qué ser tres) y tronco gigante:** `reference/places-catalog.md`.
- **Con los hilos:** cada lugar nuevo trae una frase por hilo (doce en total), que pasan antes por «Textos pendientes». Un lugar sin frase cae en su nombre a secas.
- **Las huellas**, primero: son la señal más barata de que alguien pasó, y sirven también de rastro humano entre dos lugares.
- La comida de la ballena espera a la tanda 6; mientras, no se ofrece.

## Tanda 4 · La manada que recuerda (aceptada; números propuestos)
1. **Cada `Animal`, su especie:** `Species.Guanaco` está escrito a mano en 19 líneas de seis archivos. Sin cambio de conducta: 0 distintas antes de seguir. Sirve también para el puma.
2. **Un número de miedo por manada**, guardado con la partida; hoy un guanaco olvida en 40 s y la manada renace de la semilla.
3. **Estirar `KeenFlees` y no solo `fears`:** tabla en §4 (36 m si te vieron matar, 24 m como hoy, sin huir si confían). Está calculada con la fórmula, no jugada.
4. **Qué lo mueve:** ver matar, un golpe, el olor junto a un herido; a favor, estar cerca sin hacer nada. Ofrecer hojas espera a la tanda 5.
**Hecho cuando:** la batería mide la distancia de huida con cada valor, y a mano se nota sin número en pantalla.

## Tanda 5 · Plantas con nombre (aceptada; ecosistema, el este de Torres del Paine)
1. **Medir primero:** cuántas baldosas de NoiseLab tienen el clima del Paine (5–8 °C y 170–270 mm; parte de la cifra es de memoria). Si casi no sale, se ajusta el rango antes de poner plantas.
2. **Calafate y lenga con pan de indio**, con sus meses (§3). Se recoge con *Interactuar*, y pesa en la bolsa. Regla del tercio: el arbusto da dos de tres.
3. **Ofrecer hojas** a la manada: lenga y ñirre en verano, murtilla.
4. Con la misma pieza, en su propio clima: **araucaria con piñas y setas** (aceptadas; ver «En cola»).
**Hecho cuando:** mil baldosas por fecha, con lo que hay para recoger en cada mes.

## Tanda 6 · Hambre, sed y el invierno (Supervivencia, aceptada)
1. **Hambre y sed** en el cuerpo, con mando y 0 = apagado; refugio y ropa, en la siguiente.
2. **Junio, julio y agosto no dan fruto en la lista:** se seca comida al fuego en verano. Es el papel que hoy le falta al fogón.
3. **Siempre otra forma:** desde cada comienzo, algo de comer sin matar a menos de 480 m, según la fecha. En invierno, algo seco en un fogón viejo o la orilla.
4. **Falta leer antes:** cuánto alimenta cada cosa y en qué meses se marisca.
**Hecho cuando:** mil comienzos por fecha, ninguno sin comida al alcance; y tres días jugados sin matar, tan interesantes como cazando.

## Tanda 7 · El puma (aceptado)
Sigue a la manada y a ti con los sentidos que hay; la alarma de una manada tranquila lo delata. Diseño de partida: `ARRANQUE_investigacion_combate.md` y «El puma». Pide su propio arranque al cerrar la 6.

## En cola
- **El río que arrastra, celda a celda**, como la caída (ficha 2 de `reference/readability-lessons.md`): propuesta del agente, sin decidir.
**Lo pedido el 26-dic** está repartido en la ruta y en `NoiseLab_Backlog.md`.

- **Araucarias, piñas y setas** (aceptado el 24-dic; **van con la tanda 5**): por temperatura; setas al pie de algunos árboles, para tener comida. `research/2026-12-24-araucaria-bag-and-wounds.md` y, para las setas (changle al pie, digüeñe en la rama), `research/2026-12-24-feedback-0.14.34.md`. **Falta leer** la temporada y cuáles son venenosas.
- **Heridas** (aceptado el 24-dic, «me gusta muchísimo»): ampollas y quemaduras primero. Inspiración, *Metal Gear Solid 3*: la herida baja el máximo hasta que sana o se cura; el hambre se oye. Falta leer una fuente buena sobre sus curas, animales y comida: lo que hay son resúmenes.
- **Cocina:** cuando haya comida (tanda 6); entra en la caja del fuego.
- **Lo que cae también cuenta** (aceptado el 24-dic, tanda corta): un palo o bosta que cae en una fogata la alimenta, una piedra calla ranas y apaga luciérnagas, y un tronco en medio para el tiro. `Falls` (`NoiseLab.Items.cs`) no mira nada de eso; `Feed` (`Wood.cs`) y `Startles` (`Places.cs`) ya existen. Un caso de batería por cruce, y ver si Claudio lo descubre sin que se lo digan. Origen: *Spelunky*, `research/2026-12-capturas.md`.
- **Sombras que se mueven con el fuego:** investigar y medir en el S22; hay que rehacer la luz en cada latido.
- **Ver de más lejos:** el ×0,5 (152 m) está hecho en la 0.14.35 (`NoiseLab.Far.cs`). Quedan :4 y :8 (305 y 610 m), donde un signo vale por un bloque; a :8, hasta 9 baldosas, justo `WalkTilesKept`.
- **Seguir con la vista Mixta** (la de fábrica desde la 0.14.35; «vamos mejorándola siguiendo esa línea»).
- **Empujar cosas grandes y balsa** (Claudio, 24-dic): sesión propia, después del tronco. El agua ya lleva palos (`NoiseLab.Wood.cs`).
- **Piedra y palo** (Claudio, 24-dic): lasca, cuerda y luego hacha o boleadoras. Investigar con las fuentes abiertas.
- **El cielo nocturno** («importantísimo», Claudio, 24-dic): `mundo-islas/ideas/2026-12-24-cielo-nocturno.md`. Sesión de investigación propia.
- **Recompensas por región** y **comarcas con carácter** (aceptadas), en la semilla de lugares encadenados.
- **Fuego que se propaga** (aceptado): sesión propia con investigación.
- **Otros animales**, después del puma y solo si cambian a otra pieza: ñandú, caiquén, zorros, mariscos. **Liebres no**, hasta que haya afuerinos (D-ECO-3).
- **Refugio y ropa** (Supervivencia, aceptada el 22-dic): detrás de la tanda 6.
- **Hilos que se cruzan** y **el hilo eres tú** (`../../research/2026-12-24-story-threads.md`): cuando los cuatro primeros estén jugados.
- **Vestíbulos:** en `mundo-islas/PLAN.md`. **Escrituras generadas:** esperan a que haya NPC que escriban. La ventana rectangular (aceptada).

## Lo que hay que saber
- **Un lugar solo existe para el juego cuando su baldosa entra en la ventana** (unos 40 m). Lo que deba llamar desde más lejos se busca aparte, como `NoiseLab.Condors.cs` (`condorsFar`, sin poner nada en el suelo).
- **`PlacesOfTile`** (`NoiseLab.Story.cs`) da los lugares de una baldosa lejana; quien lo llama devuelve la vista a su sitio (`SetView`) y recorta la caché.
- **Interactuar** (`NoiseLab.Act.cs`): modo, como Mirar. `ActsHere` da los objetivos (`Target`: celda, dibujo, qué se puede hacer); lo nuevo que se pueda usar es un `Add` ahí. La caja sale junto a la cosa. Regla de interfaz en `project_instructions.md`, «Interface».
- **El peso** (`NoiseLab.Bag.cs`): `CarryMost` 8 kg, `FitsBag`, `Laden` multiplica el esfuerzo. Lo que se recoja pasa por `TakeFrom`.
- **Resbalar** (`NoiseLab.Slope.cs`): el cuerpo siente la cuesta ×3 y resbala desde 0,18 sin palo; el terreno no se tocó (su máximo medido es 0,26).
- **Leer la cuesta** (`NoiseLab.Relief.cs`): `SteepClass`, `SlipsBy(dx,dy)` dice si un paso resbala, la caída es una serie de pasos (`SlideOne`), uno por fotograma dibujado, y mientras dura (`Tumbling`) no se mueve nada más. Fichas de aprendizaje: `reference/readability-lessons.md`. **Texto de historia:** `StoryGold`; lo demás, blanco. **Comienzos:** `StartKit` va después de vaciar la bolsa.
- **Lejos** (`walkNear` = 0): el dibujo es más ancho que la ventana de reglas; `shownI/shownJ` son negativos, así que quien indexe capas de la ventana tiene que comprobar los límites.
- **El fuego:** `Campfire` (`NoiseLab.Wood.cs`), llama = (palos / 3)² horas y luego brasas. `heatSources` guarda los dos; `EmbersAt` los distingue. La llama (`NoiseLab.Flames.cs`) es solo dibujo.
- **`NoiseLab.Story.cs`:** mira una baldosa cada 0,35 s, en espiral. `storyX/storyY` es el lugar; `goalX/goalY`, el centro de la zona, desplazado.
- **`NoiseLab.Places.cs`:** un lugar nuevo es una entrada en `Machines`, su nota en `NotesEs`, su causa en `PlaceEs`, su nombre en la batería y, si encadena, su pareja en `StoryPairs` y su frase en `StoryEs`.
- **Trampa:** los campos estáticos de `NoiseLab` se inicializan por archivos, en un orden que no está fijado. Una tabla que use campos de otro archivo se crea al pedirla.
- **La batería no ve las excepciones:** hay que mirar el log del editor en cada pasada. **Un caso con `adventure` ignora `hour`.**
- **Toda nota nueva de una partida** pide su línea en `NotesEs`, `SenseSaid` o `Said`, y en `Notes()` de `ClaudeScreensBridge.cs`. Todo mando que afecte a una partida se fija en `GameStep` y va en `ToolsKept`.
- **Mezcla de finales de línea:** `NoiseLab.cs` está en CRLF y otros en LF; un parche por texto tiene que respetarlo.

**Hecho cuando** (cada tanda): suite en verde, *Run all tests* con 0 distintas, `screens.trigger` todo True, batería sin excepciones, build en el S22, ficha en «Pendientes por probar» y wrapped.

## Estado comprobado (26-dic, editor; lo de la 0.14.38, en el changelog)
- Suite EditMode: 415 pasan, 0 fallan. Pantallas: 131 notas, ninguna sin castellano. *Run all tests* (`noiselab-tests-20261226-033335.txt`): solo cambian los tiempos. Las dos se pasaron antes del último retoque (las palabras se callan con la caja de *Interactuar* abierta); las pantallas se repitieron después.
- Batería `ladera`: sin palo, diez resbalones de diez; con palo, ninguno. En «cuesta» se empieza con el palo en la mano: los casos «sin» piden `right stone`.
- Puente nuevo, `ClaudeHillLab.cs` (`hill.trigger`: `home`, `sea`, `hill`).
- Build 0.14.37 (código 36), 0 errores, instalada en el S22 por wifi el 26-dic. Sin abrir por el agente.
**Sin verificar:** los tiempos en el S22 de rehacer el mundo, de las capas del inicio y del ×0,5.

## Fuera de la próxima sesión
`Runtime/`; la balsa, el hacha y el cielo.

## Material
- `CURRENT_STATE.md`, `changelog-ssot.md`, `ARRANQUE_animales.md`.
- `research/2026-12-24-a-night-by-the-fire.md`; `research/2026-12-24-feedback-0.14.34.md`; `reference/places-catalog.md`; `planning/exploration/Chained_Places_Seed.md`.
- «Sigamos con los ríos»: `ARRANQUE_rios.md`.
