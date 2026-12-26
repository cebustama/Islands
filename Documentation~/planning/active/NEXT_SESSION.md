# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice «continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** (el historial está en `changelog-ssot.md`).

Escrito: 2026-12-26, tras los arreglos de la 0.14.43 (jugada: «todo probado y bien»). **Las placas van antes de la cuesta.** Catálogo completo en `NoiseLab_Backlog.md`.

---

Proyecto Islands.PCG, NoiseLab: **sesión 3, las placas hacen el mundo**. Diseño, trampas y pruebas en [`ARRANQUE_placas.md`](ARRANQUE_placas.md): léelo entero antes de programar. Se comprueba en el mapa del inicio, pasando de «Placas» a «Relieve». Es la base de lo que Claudio quiere en el juego: cordilleras, fosas, archipiélagos, volcanes con caldera (PL-24) y terremotos (PL-25), con Chile como modelo. Después va la cuesta viva (sesión 4).

**Antes de empezar, en dos minutos:**
1. `git status` y `git log -3` en Islands; compararlos con `CURRENT_STATE.md`.
2. **Se nota que es una historia** (contestado el 26-dic). La 0.14.43 está probada y su ficha, cerrada. Si hay fotos o vídeos nuevos, se traen con `python D:/Projects/_comun/remoto/traer_capturas.py`. Leer también «Elige y toca» (https://claude.ai/artifact/8VHpUa7P1tySfUbGKhMpoZ, sin contestar el 26-dic).
3. Leer en «Textos pendientes» si `islands-hilos-frases` está lista: las 60 frases están en `NoiseLab.Thread.cs` como borrador ✦ IA y se cambian ahí.
4. Sacar del S22 el registro `World made in` y `Home map:` (tiempos sin medir), y si se nota un tirón al encontrar un lugar (la búsqueda del siguiente para hasta 0,5 s en el editor).
5. Recordar el foco general (`_comun/foco.md`: Carrera y ALWTTT) en una línea.
6. Mirar qué proyecto tiene abierto Unity: si no es el anfitrión de Islands, el puente no contesta. Se puede abrir en un editor aparte; el de ALWTTT no se toca.

## La ruta (aceptada el 26-dic)
| Sesión | Qué | Pieza que comparte | Cubre |
| --- | --- | --- | --- |
| **1** (hecha, 0.14.39) | Resbalines y cosas que ruedan | un cuerpo que baja celda a celda | surco que se desvanece, resbalar al bajar y al correr, piedra que rueda, levantar y arrojar una roca; si cabe, lo que cae también cuenta y el río celda a celda |
| **2** (hecha, 0.14.41, jugada; retoques en la 0.14.42 y la 0.14.43) | Que se note que es una historia | rastro en el suelo | tanda 2, huellas humanas (de la tanda 3) y herramienta en el fogón viejo |
| **3** (la próxima; pedida el 26-dic) | Las placas hacen el mundo | la altura (`CombineHeight`) | corteza, continentes y cordilleras a partir de las placas (`ARRANQUE_placas.md`) |
| **4** (+ dirigir la caída, pedida el 26-dic) | La cuesta está viva | sucesos: señal, aviso, reacción | piedra que cae, avalancha, derrumbe, palo que se rompe, pájaro ladrón, cargar un guanaco muerto |
| **5** (+ fauna de cuestas, pedida el 26-dic) | La manada que recuerda | cada animal: especie y creencia | tanda 4 |
| **5b** (aceptada el 26-dic) | La bandada y el cardumen | un grupo que se mueve por fórmula | tanda 4b: caiquén y puye |
| **6** (separada de la 5 el 26-dic) | Rasgos y plantas | la tabla de cosas; recoger y ofrecer | tanda 5, hojas para tocar al guanaco y fruta de temporada |
| **7** | Madera, costa y herramientas | cosas de varias celdas | ballena y tronco gigante (de la tanda 3), troncos anchos, lasca y hacha, araucarias y setas |

Después: **8**, el cuerpo (tanda 6, heridas y cocina), y **9**, el puma. El 26-dic las placas entraron delante y la 5 se partió en dos (aceptado por Claudio). Los números de las **tandas** de abajo no cambian.
**Si una sesión se llena:** cae lo marcado «si cabe», nunca las pruebas. La 4 es la más cargada; se parte antes que hacerse a medias.
**Historias** (`../../research/2026-12-24-story-threads.md`) y **ecosistema** (`../../research/2026-12-24-one-ecosystem.md`) siguen siendo las dos líneas de fondo.

**Decisiones:** si Claudio no dice otra cosa, valen las propuestas de cada documento (D-LINK-1..3, D-THREAD-1..3, D-ECO-1..3). No se le vuelven a preguntar todas: solo la que una tanda necesite y no se pueda deshacer.

## Lo que deja la sesión 2
Hecho: hilos, línea al encontrar, parejas, rastro, respiro y una piedra con filo al final. Diseño y medidas en `../../research/2026-12-24-story-threads.md`, «Built».
- **Su meta sigue en pie:** «que un día no hagan falta la flecha ni el círculo». El tercer tramo de cada historia ya va sin ellos (0.14.42): falta que lo juegue.
- **Sin hacer:** el lugar siguiente puesto a propósito (`Chained_Places_Seed.md`), recompensas por región, comarcas con carácter, hilos que se cruzan.

## Tanda 3 · Lugares (aceptados)
- **Ballena varada, huellas humanas (no tienen por qué ser tres) y tronco gigante:** `reference/places-catalog.md`.
- **Con los hilos:** cada lugar nuevo trae una frase por hilo (doce en total), que pasan antes por «Textos pendientes». Un lugar sin frase cae en su nombre a secas.
- **Las huellas** ya son el rastro entre dos lugares (0.14.41); como lugar propio, siguen aceptadas.
- La comida de la ballena espera a la tanda 6; mientras, no se ofrece.

## Tanda 4 · La manada que recuerda (aceptada; números propuestos)
1. **Cada `Animal`, su especie:** `Species.Guanaco` está escrito a mano en 19 líneas de seis archivos. Sin cambio de conducta: 0 distintas antes de seguir. Sirve también para el puma.
2. **Una creencia sobre alguien** (aceptada el 26-dic): hoy `Animal` guarda solo `ofYou`; la creencia dirá **sobre quién es**, y `Learn` y `Act` valdrán para cualquiera. Va con el punto 1, porque toca los mismos archivos (51 usos de `ofYou` en ocho). Sin cambio de conducta hasta el puma: 0 distintas antes de seguir. `reference/systems-matrix.md`, «Beliefs are about someone».
3. **Un número de miedo por manada**, guardado con la partida; hoy un guanaco olvida en 40 s y la manada renace de la semilla.
4. **Estirar `KeenFlees` y no solo `fears`:** tabla en §4 (36 m si te vieron matar, 24 m como hoy, sin huir si confían). Está calculada con la fórmula, no jugada.
5. **Qué lo mueve:** ver matar, un golpe, el olor junto a un herido; a favor, estar cerca sin hacer nada. Ofrecer hojas espera a la tanda 5.
6. **Se juntan al huir y vuelven a reunirse** (aceptado el 26-dic): un término hacia el centro de la manada en `Flee` (0,25 para empezar) y, en `Graze`, andar en vez de pastar a más de 12 m de los suyos. Perseguirla no la rompe; sorprenderla, sí. Los números salen de una réplica en prado llano: `../../research/2026-12-capturas.md`, «The herd without a chief». Con los dos a 0, 0 distintas.
7. **La llamada llega a 60 m, para todos** (aceptado el 26-dic): hoy avisa a toda la manada a cualquier distancia (`Act`, `Warning`). 0 distintas mientras estén a menos de 60 m.
8. **Un macho por familia** (aceptado el 26-dic): avisa primero y corre el último, entre los suyos y quien viene. Tomado de la vicuña: licencia escrita. Y **tres clases de grupo**: familia (4 a 9), tropilla de machos y, a veces, uno solo. Medir antes cuánto cuesta una manada de 9. `../../research/2026-12-26-herds-shoals-and-flocks.md`, §1.
**Hecho cuando:** la batería mide la distancia de huida con cada valor, y a mano se nota sin número en pantalla. Y, con muchas semillas en terreno real y mirando el peor caso: cuántas manadas se rompen y cuánto tardan en reunirse.
**Si se llena:** los puntos 1, 2, 6 y 7 van primero; el 8 puede pasar a la 5b.

## Tanda 4b · La bandada y el cardumen (aceptada el 26-dic, antes del puma)
Dibujo con señal y susto, sin mente: un centro que sigue un camino y cada uno con su desfase, por fórmula (`../../research/2026-12-26-herds-shoals-and-flocks.md`, §6). **Primero un prototipo**, porque decide el ojo; coste sin medir en el PC y en el S22. Antes de programar, sus filas en `reference/systems-matrix.md`.
1. **Caiquén:** se ve al ×0,5 (`NoiseLab.Far.cs`), dice dónde hay agua y se levanta si algo se acerca. Bandadas en otoño, parejas en primavera.
2. **Puye:** cardumen de día en agua dulce, quieta y poco profunda (`PlaceGround.pond`); se abre si entras o cae una piedra; de noche no está.
**Hecho cuando:** misma semilla y hora, mismo dibujo; se ve sin que se lo digan; y el susto se nota.

## Tanda 5 · Plantas con nombre (aceptada; ecosistema, el este de Torres del Paine)
0. **Antes de la primera hoja o fruta, los rasgos en la tabla** (aceptado el 26-dic): lo que hoy se pregunta por el nombre de la cosa (arde y cuánto, rueda, se rompe al caer, pide las dos manos) pasa a columnas de `Items`; las nuevas, «se come» y «corta», solo cuando una regla las use. Sin cambio de conducta: 0 distintas antes de seguir. Lista en `reference/systems-matrix.md`, «Traits, not names».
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
**Hecho cuando:** mil comienzos por fecha, ninguno sin comida al alcance; y tres días jugados sin matar, tan interesantes como cazando. Los números del hambre, con «Many games, not one» (`project_instructions.md`): se mira el peor caso.

## Tanda 7 · El puma (aceptado)
Sigue a la manada y a ti con los sentidos que hay; la alarma de una manada tranquila lo delata: lo teme por la creencia de la tanda 4. Sería el primero al que le importe el fuego en sí. Antes de programarlo, su fila y su columna en `reference/systems-matrix.md`. Diseño de partida: `ARRANQUE_investigacion_combate.md` y «El puma». Pide su propio arranque al cerrar la 6.
- **Techo y refugio** (aceptado el 26-dic): los guanacos no se simulan por nacimientos y muertes. Cada comarca tiene un techo y se rellena a ritmo fijo, y hay terreno donde el puma caza mal. `research/2026-12-24-one-ecosystem.md`, §4b. Antes de programarlo, decir **en qué momento lo nota quien juega**.
**Hecho cuando:** además de lo de abajo, muchas partidas largas con arranques parecidos y, en la peor, siguen el puma y la manada.

## En cola
- **Dejar una piedra en la apacheta** (Claudio, 26-dic; sesión posterior, sin fecha): primero se diseña con él para qué sirve.
- **El río que arrastra, celda a celda**, como la caída (ficha 2 de `reference/readability-lessons.md`): propuesta del agente, sin decidir.
**Lo pedido el 26-dic** está repartido en la ruta y en `NoiseLab_Backlog.md`.

- **Araucarias, piñas y setas** (aceptado el 24-dic; **van con la tanda 5**): por temperatura; setas al pie de algunos árboles, para tener comida. `research/2026-12-24-araucaria-bag-and-wounds.md` y, para las setas (changle al pie, digüeñe en la rama), `research/2026-12-24-feedback-0.14.34.md`. **Falta leer** la temporada y cuáles son venenosas.
- **Heridas** (aceptado el 24-dic, «me gusta muchísimo»): ampollas y quemaduras primero. Inspiración, *Metal Gear Solid 3*: la herida baja el máximo hasta que sana o se cura; el hambre se oye. Falta leer una fuente buena sobre sus curas, animales y comida: lo que hay son resúmenes.
- **Cocina:** cuando haya comida (tanda 6); entra en la caja del fuego.
- **Lo que cae también cuenta:** hecho en la 0.14.39, menos que un tronco en medio pare lo que se lanza al suelo (contra un animal ya lo para). Ver si Claudio lo descubre sin que se lo digan.
- **Sombras que se mueven con el fuego:** investigar y medir en el S22; hay que rehacer la luz en cada latido.
- **Ver de más lejos:** el ×0,5 (152 m) está hecho en la 0.14.35 (`NoiseLab.Far.cs`). Quedan :4 y :8 (305 y 610 m), donde un signo vale por un bloque; a :8, hasta 9 baldosas, justo `WalkTilesKept`.
- **Seguir con la vista Mixta** (la de fábrica desde la 0.14.35; «vamos mejorándola siguiendo esa línea»).
- **Empujar cosas grandes y balsa** (Claudio, 24-dic): sesión propia, después del tronco. El agua ya lleva palos (`NoiseLab.Wood.cs`).
- **Piedra y palo** (Claudio, 24-dic): lasca, cuerda y luego hacha o boleadoras. Investigar con las fuentes abiertas.
- **El cielo nocturno** («importantísimo», Claudio, 24-dic): `mundo-islas/ideas/2026-12-24-cielo-nocturno.md`. Sesión de investigación propia.
- **Recompensas por región** y **comarcas con carácter** (aceptadas), en la semilla de lugares encadenados.
- **Fuego que se propaga** (aceptado): sesión propia con investigación. **Empieza por la regla común de lo que arde** (aceptada el 26-dic; `reference/systems-matrix.md`): fogata, antorcha, palos y pasto seco responden igual al agua y al viento. El viento va primero, porque ya existe; hoy ninguna agua llega a una fogata (no llueve al caminar). Falta leer cuánto acelera el viento, cuándo algo está demasiado mojado y qué arde en cada bioma.
- **Otros animales**, solo si cambian a otra pieza. Caiquén y puye van antes del puma (tanda 4b). **Vicuña y chilihueque**, cuando esté «especie por animal»: el chilihueque es manso (`fears` bajo), no huye, y su bosta dice que ahí vive gente (aceptado 26-dic; prueba: a 10 m el guanaco se ha ido y él sigue); **huemul** después (huye a la ladera rocosa); ñandú, zorros y mariscos, tras el puma.
- **El paisaje de antes de los afuerinos** (Claudio, 26-dic): nada traído por ellos: ni liebres, ni **ovejas, cabras o truchas** (D-ECO-3). Y con animales extintos: **chilihueque** primero. **Época, aceptada el 26-dic (D-HERD-4): justo antes del contacto.** Los gigantes son huesos, del animal de cada zona; **uno sigue vivo como licencia**, el gonfoterio, en pocos sitios apartados con palmas y agua, en sesión propia tras el puma. Antes puede ir su rastro, las palmas jóvenes en hilera (`../../reference/places-catalog.md`). Por zonas y fechas: `../../research/2026-12-26-herds-shoals-and-flocks.md`, §8.
- **Refugio y ropa** (Supervivencia, aceptada el 22-dic): detrás de la tanda 6.
- **Hilos que se cruzan** y **el hilo eres tú** (`../../research/2026-12-24-story-threads.md`): cuando los cuatro primeros estén jugados.
- **Vestíbulos:** en `mundo-islas/PLAN.md`. **Escrituras generadas:** esperan a que haya NPC que escriban. La ventana rectangular (aceptada).

## Lo que hay que saber
- **La primera build de cada sesión del editor se para en un diálogo** («Unsupported Input Handling», por `activeInputHandler: 2`): hay que contestar *Yes*. Si `build.txt` sigue en `building` y Unity no gasta CPU, es eso. Al instalar, `adb -s`: el móvil puede salir dos veces.
- **El mundo tiene final** (`NoiseLab.Start.cs`): se anda de `WalkSouth` a `WalkNorth`. Todo lo que elija una celda a la que ir pasa por `Walkable`. Más allá, las alturas se rompen en línea recta: ver si las placas lo heredan.
- **Para volver a un sitio de Claudio** en el editor hace falta su mundo entero, no solo la semilla: `hill.trigger` con `picked` (mandos de su código, en el orden de `Knobs`).
- **Hacer una baldosa lejana mueve la vista:** quien llame a `StoryTile`, `PlacesOfTile` o `GoalWay` la devuelve (`SetView`) antes de volver a usar `WalkX`. Ese fallo estuvo desde la 0.14.32.
- **El hilo** (`NoiseLab.Thread.cs`): `Thread.Begin` y `Thread.Tells` solo dependen de sorteos; `ThreadSays` pone las palabras. El rastro son señales `Shoe` y `Cairn` sobre `goalPath`; `leanTo` inclina la búsqueda, nunca por debajo de 100.
- **Probar historias sin andar:** `hill.trigger` con `threads` (un minuto y medio, seis partidas) y `follow` (escena para vídeo). Una batería que anda una historia entera tarda más de 2 minutos por partida; `battery.stop` la corta.
- **Un lugar solo existe para el juego cuando su baldosa entra en la ventana** (unos 40 m). Lo que deba llamar desde más lejos se busca aparte, como `NoiseLab.Condors.cs` (`condorsFar`, sin poner nada en el suelo).
- **`PlacesOfTile`** (`NoiseLab.Story.cs`) da los lugares de una baldosa lejana; quien lo llama devuelve la vista a su sitio (`SetView`) y recorta la caché.
- **Interactuar** (`NoiseLab.Act.cs`): modo, como Mirar. `ActsHere` da los objetivos (`Target`: celda, dibujo, qué se puede hacer); lo nuevo que se pueda usar es un `Add` ahí. La caja sale junto a la cosa. Regla de interfaz en `project_instructions.md`, «Interface».
- **El peso** (`NoiseLab.Bag.cs`): `CarryMost` 8 kg, `FitsBag`, `Laden` multiplica el esfuerzo. Lo que se recoja pasa por `TakeFrom`.
- **Resbalar** (`NoiseLab.Slope.cs`): el cuerpo siente la cuesta ×3 y resbala desde 0,18 sin palo; el terreno no se tocó (su máximo medido es 0,26).
- **Leer la cuesta** (`NoiseLab.Relief.cs`): `SteepClass`, `SlipsBy(dx,dy)` dice si un paso resbala, la caída es una serie de pasos (`SlideOne`), uno por fotograma dibujado, y mientras dura (`Tumbling`) no se mueve nada más. Fichas de aprendizaje: `reference/readability-lessons.md`. **Texto de historia:** `StoryGold`; lo demás, blanco. **Comienzos:** `StartKit` va después de vaciar la bolsa.
- **Por qué se resbala:** `SlipCause(de, a, modo)`; `TooSteep` es solo el suelo. Un paso de una ruta va con `WalkOneStep(..., true)` y `CarefulGait`.
- **Lo que rueda** (`NoiseLab.Roll.cs`): `RollFrom` da el camino entero y `RollStep` lo recorre; lo que pase por el camino (espantar, sonar) va en `RollStep`, no antes. Las piedras que caen solas y la avalancha (sesión 4) salen de ahí. `SoundsAt` es el ruido de cualquier cosa en cualquier sitio.
- **Fuera de la bolsa:** la roca y los huesos van en las manos (`Heavy`, `Carries`; `RockInHands` vale para los dos) y la piedra con filo es herramienta (`Edge`, no se lanza ni se suelta). Los paneles recorren `BagKinds`; quien recorra `has` excluye `Edge`.
- **Foto y Grabar** (`NoiseLab.Film.cs`): con `cleanDraw` puesto, lo que se pinte es para la foto. Un signo de interfaz nuevo en `WalkSigns`, `DrawSenses` o `DrawSlides` va después de su salida.
- **Tocar lejos** (`FarWay`): ruta sobre baldosas; `FarLeg` da el tramo que cabe en la ventana.
- **Lejos** (`walkNear` = 0): el dibujo es más ancho que la ventana de reglas; `shownI/shownJ` son negativos, así que quien indexe capas de la ventana tiene que comprobar los límites.
- **El fuego:** `Campfire` (`NoiseLab.Wood.cs`), llama = (palos / 3)² horas y luego brasas. `heatSources` guarda los dos; `EmbersAt` los distingue. La llama (`NoiseLab.Flames.cs`) es solo dibujo.
- **`NoiseLab.Story.cs`:** mira una baldosa cada 0,35 s, en espiral. `storyX/storyY` es el lugar; `goalX/goalY`, el centro de la zona, desplazado.
- **`NoiseLab.Places.cs`:** un lugar nuevo es una entrada en `Machines`, su nota en `NotesEs`, su causa en `PlaceEs`, su nombre en la batería y, si encadena, su pareja en `StoryPairs` su nombre en `PlaceNamesEs` y sus cuatro frases en `ThreadEs` (`NoiseLab.Thread.cs`).
- **Trampa:** los campos estáticos de `NoiseLab` se inicializan por archivos, en un orden que no está fijado. Una tabla que use campos de otro archivo se crea al pedirla.
- **La batería no ve las excepciones:** hay que mirar el log del editor en cada pasada. **Un caso con `adventure` ignora `hour`.**
- **Toda nota nueva de una partida** pide su línea en `NotesEs`, `SenseSaid` o `Said`, y en `Notes()` de `ClaudeScreensBridge.cs`. Todo mando que afecte a una partida se fija en `GameStep` y va en `ToolsKept`.
- **Mezcla de finales de línea:** `NoiseLab.cs` está en CRLF y otros en LF; un parche por texto tiene que respetarlo.

**Hecho cuando** (cada tanda): si entró un sistema o una entidad, `reference/systems-matrix.md` al día (fila, columna y «Changes»); suite en verde, *Run all tests* con 0 distintas, `screens.trigger` todo True, batería sin excepciones, build en el S22, ficha en «Pendientes por probar» y wrapped.

## Estado comprobado (26-dic, editor, 0.14.41)
- Suite: 415 pasan, 0 fallan. *Run all tests*: los mismos recuentos, y 10 000 historias contadas dos veces, 0 distintas (`noiselab-tests-20261226-133852.txt`). Pantallas: 186 notas, 0 sin castellano.
- Seis partidas de cinco lugares: 24 rastros, ninguno vacío, el hueco más largo de 9 celdas.
- **`RollCheck` en *Run all tests* cae en suelo llano (0 de 0): no garantiza nada ahí.** Las rodadas, con `hill.trigger` y `check`.
**Sin verificar:** los tiempos en el S22 de rehacer el mundo, de las capas del inicio, del ×0,5 y de lo que rueda.

## Fuera de la próxima sesión
`Runtime/`; la balsa, el hacha y el cielo.

## Material
- `CURRENT_STATE.md`, `changelog-ssot.md`, `ARRANQUE_animales.md`.
- `research/2026-12-24-a-night-by-the-fire.md`; `research/2026-12-24-feedback-0.14.34.md`; `reference/places-catalog.md`; `reference/systems-matrix.md` (quién escucha a qué; al día con cada sistema); `planning/exploration/Chained_Places_Seed.md`.
- Las placas: `ARRANQUE_placas.md`. El sol y las sombras (pedido el 26-dic; falta decidir cuándo): `ARRANQUE_sol_y_sombras.md`.
- «Sigamos con los ríos»: `ARRANQUE_rios.md`.
