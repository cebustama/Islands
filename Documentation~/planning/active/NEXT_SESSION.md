# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice «continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** (el historial está en `changelog-ssot.md`).

Escrito: 2026-12-24, por la tarde, con la 0.14.34 hecha y sin jugar.

---

Proyecto Islands.PCG, NoiseLab: **que se note que es una historia**, y después los tres lugares nuevos. **Orden aceptado por Claudio** (tarjeta «La historia, primero», 24-dic).

**Antes de empezar, en dos minutos:**
1. `git status` y `git log -3` en Islands; compararlos con `CURRENT_STATE.md`.
2. Leer las respuestas de «A tu alcance» (https://claude.ai/artifact/JP7PFQGGGr6Ti4PyectU6d, slug `8cc1a778-d8b6-4986-978e-3a93067d355a`, colección `respuestas`: bolsa, araucarias y heridas se deciden ahí) y la ficha `islands-a-tu-alcance` de «Pendientes por probar». La 0.14.33 ya está contestada: `research/2026-12-24-feedback-0.14.33.md`.
3. Sacar del S22 las partidas de la 0.14.34 (`burns`, `fire`, `found place`).
4. Preguntarle por lo que quede sin decidir de `research/2026-12-24-araucaria-bag-and-wounds.md`: araucarias (gastan el último número libre de la vegetación), bolsa por peso, primeras heridas.
5. Recordar el foco general (`_comun/foco.md`: Carrera y ALWTTT) en una línea.
6. Mirar qué proyecto tiene abierto Unity: si no es el anfitrión de Islands, el puente no contesta. Se puede abrir en un editor aparte; el de ALWTTT no se toca.

## Tanda 2 · Que se note que es una historia (aceptada)
Lo que no notó (24-dic): **el paso al siguiente lugar** y **que sea una historia**. La zona, la flecha y la frase sí las vio.
1. **El rastro en el suelo entre dos lugares** (aceptado): `planning/exploration/Chained_Places_Seed.md`; D-LINK-1..3 por decidir. Meta de Claudio: **que un día no hagan falta la flecha ni el círculo.**
2. **Solo parejas con sentido, o buscar más lejos.** En sus cuatro partidas de la 0.14.32 hubo seis pasos: **tres llevaron a otro lugar igual**, dos a uno suelto y solo uno (fogón → presa del puma) a una pareja con sentido. `StoryScore` prefiere las parejas, pero solo entre lo que ya encontró cerca.
3. **Una línea discreta al encontrar cada lugar:** número, nombre y qué lo une al anterior.
4. **Respiro tras lo duro** (aceptado el 24-dic; esperaba a saber qué era «NO SE NOTA», y ya se sabe): si el último tramo tuvo mucha subida o vado, `StoryScore` favorece fogón o laguna. `goalClimb` y `goalWade` ya se calculan (`NoiseLab.Goal.cs`), pero se borran al buscar: hay que guardarlos. Usar el tramo y no el cuerpo, para que se repita. No debe pesar más que las parejas con sentido (punto 2). Origen: *Spelunky*, `research/2026-12-capturas.md`.
5. **Un hilo por historia** (aceptado el 24-dic): alguien pasó antes, con un solo deseo, un giro y un final; cada lugar se cuenta desde ahí. Diseño, 44 frases en borrador y comprobaciones en `../../research/2026-12-24-story-threads.md`. Sus frases se leen antes en «Textos pendientes» (`islands-hilos-frases`): sin el «listo» de Claudio van marcadas ✦ IA.

## Tanda 3 · Lugares (aceptados)
- **Ballena varada, huellas humanas (no tienen por qué ser tres) y tronco gigante:** `reference/places-catalog.md`.

## En cola
- **Araucarias y sus piñas, bolsa por peso, ampollas y quemaduras, cocina** (Claudio, 24-dic): investigado y propuesto en `research/2026-12-24-araucaria-bag-and-wounds.md`; espera su decisión.
- **Lo que cae también cuenta** (aceptado el 24-dic, tanda corta): un palo o bosta que cae en una fogata la alimenta, una piedra calla ranas y apaga luciérnagas, y un tronco en medio para el tiro. `Falls` (`NoiseLab.Items.cs`) no mira nada de eso; `Feed` (`Wood.cs`) y `Startles` (`Places.cs`) ya existen. Un caso de batería por cruce, y ver si Claudio lo descubre sin que se lo digan. Origen: *Spelunky*, `research/2026-12-capturas.md`.
- **Sombras que se mueven con el fuego:** investigar y medir en el S22; hay que rehacer la luz en cada latido.
- **Ver de más lejos** (aceptada dos veces): zoom :2, :4 y :8 (152, 305 y 610 m de lado); la ventana de reglas sigue en 64 celdas. A :4 y :8 un signo vale por un bloque. A :8, hasta 9 baldosas, justo `WalkTilesKept`. Ahí se ven los cóndores en el aire. Otros dibujos por `groundView` (`NoiseLab_Views_Catalog.md`, PL-13).
- **Empujar cosas grandes y balsa** (Claudio, 24-dic): sesión propia, después del tronco. El agua ya lleva palos (`NoiseLab.Wood.cs`).
- **Piedra y palo** (Claudio, 24-dic): lasca, cuerda y luego hacha o boleadoras. Investigar con las fuentes abiertas.
- **El cielo nocturno** («importantísimo», Claudio, 24-dic): `mundo-islas/ideas/2026-12-24-cielo-nocturno.md`. Sesión de investigación propia.
- **Recompensas por región** y **comarcas con carácter** (aceptadas), en la semilla de lugares encadenados.
- **Fuego que se propaga** (aceptado): sesión propia con investigación.
- **El puma** (aceptado) y otros animales. Antes, que cada `Animal` lleve su especie: `Species.Guanaco` está escrito a mano en unas 19 líneas.
- **Supervivencia** (aceptada el 22-dic): sed, hambre, refugio, ropa.
- **Un ecosistema completo** (aceptado el 24-dic; idea de Claudio): comer sin cazar, la manada que recuerda y, después, el puma. Propuesta, el este de Torres del Paine. Reglas, meses de cada fruto y números en `../../research/2026-12-24-one-ecosystem.md`; D-ECO-1..3 por decidir. Va con Supervivencia.
- **Vestíbulos:** en `mundo-islas/PLAN.md`. **Escrituras generadas:** esperan a que haya NPC que escriban. La ventana rectangular (aceptada).

## Lo que hay que saber
- **Un lugar solo existe para el juego cuando su baldosa entra en la ventana** (unos 40 m). Lo que deba llamar desde más lejos se busca aparte, como `NoiseLab.Condors.cs` (`condorsFar`, sin poner nada en el suelo).
- **`PlacesOfTile`** (`NoiseLab.Story.cs`) da los lugares de una baldosa lejana; quien lo llama devuelve la vista a su sitio (`SetView`) y recorta la caché.
- **Interactuar** (`NoiseLab.Act.cs`): lo que haya a mano es una fila de `ActsHere`; el fuego tiene su parte propia en `DrawAct`. Cocinar irá ahí cuando haya comida.
- **El fuego:** `Campfire` (`NoiseLab.Wood.cs`), llama = (palos / 3)² horas y luego brasas. `heatSources` guarda los dos; `EmbersAt` los distingue. La llama (`NoiseLab.Flames.cs`) es solo dibujo.
- **`NoiseLab.Story.cs`:** mira una baldosa cada 0,35 s, en espiral. `storyX/storyY` es el lugar; `goalX/goalY`, el centro de la zona, desplazado.
- **`NoiseLab.Places.cs`:** un lugar nuevo es una entrada en `Machines`, su nota en `NotesEs`, su causa en `PlaceEs`, su nombre en la batería y, si encadena, su pareja en `StoryPairs` y su frase en `StoryEs`.
- **Trampa:** los campos estáticos de `NoiseLab` se inicializan por archivos, en un orden que no está fijado. Una tabla que use campos de otro archivo se crea al pedirla.
- **La batería no ve las excepciones:** hay que mirar el log del editor en cada pasada. **Un caso con `adventure` ignora `hour`.**
- **Toda nota nueva de una partida** pide su línea en `NotesEs`, `SenseSaid` o `Said`, y en `Notes()` de `ClaudeScreensBridge.cs`. Todo mando que afecte a una partida se fija en `GameStep` y va en `ToolsKept`.
- **Mezcla de finales de línea:** `NoiseLab.cs` está en CRLF y otros en LF; un parche por texto tiene que respetarlo.

**Hecho cuando** (cada tanda): suite en verde, *Run all tests* con 0 distintas, `screens.trigger` todo True, batería sin excepciones, build en el S22, ficha en «Pendientes por probar» y wrapped.

## Estado comprobado (24-dic, editor, código final de la 0.14.34)
- Suite EditMode: 415 pasan, 0 fallan. Pantallas: todo True; 127 notas, ninguna sin castellano.
- *Run all tests* (`noiselab-tests-20261224-190530.txt`): sentidos, cosas, lugares y calor, 0 distintos; la historia, igual dos veces.
- Batería `interactuar`: doce casos; cuatro cuestas de cuatro.
**Sin verificar:** la 0.14.34 jugada con el dedo; quemarse hasta el final de una partida.

## Fuera de la próxima sesión
`Runtime/`; la balsa, el hacha y el cielo.

## Material
- `CURRENT_STATE.md`, `changelog-ssot.md`, `ARRANQUE_animales.md`.
- `research/2026-12-24-a-night-by-the-fire.md`; `research/2026-12-24-feedback-0.14.32.md`; `reference/places-catalog.md`; `planning/exploration/Chained_Places_Seed.md`.
- «Sigamos con los ríos»: `ARRANQUE_rios.md`.
