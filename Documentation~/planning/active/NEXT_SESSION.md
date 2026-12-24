# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice «continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** (el historial está en `changelog-ssot.md`).

Escrito: 2026-12-24, por la noche, con la 0.14.35 hecha y sin jugar.

---

Proyecto Islands.PCG, NoiseLab: **que se note que es una historia**, y después los tres lugares nuevos. **Orden aceptado por Claudio** (tarjeta «La historia, primero», 24-dic).

**Antes de empezar, en dos minutos:**
1. `git status` y `git log -3` en Islands; compararlos con `CURRENT_STATE.md`.
2. Leer las respuestas del wrapped de la 0.14.35 (https://claude.ai/artifact/8VHpUa7P1tySfUbGKhMpoZ, colección `respuestas`) y la ficha `islands-elige-y-toca` de «Pendientes por probar».
3. Si el S22 sigue con la 0.14.34, instalar `Builds/NoiseLab-claude.apk` (0.14.35, código 34) por adb: el 24-dic no estaba conectado. Después, sacar del S22 las partidas de la 0.14.35 (`slip`, `leave`, `near` 0,5, `found place`).
4. Si la cuesta sigue sin notarse: la salida que queda es cambiar el terreno (escarpes de verdad), en sesión propia. Medidas en `research/2026-12-24-feedback-0.14.34.md`.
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
- **Araucarias, piñas y setas** (aceptado el 24-dic): por temperatura; setas al pie de algunos árboles, para tener comida. `research/2026-12-24-araucaria-bag-and-wounds.md` y, para las setas (changle al pie, digüeñe en la rama), `research/2026-12-24-feedback-0.14.34.md`. **Falta leer** la temporada y cuáles son venenosas.
- **Heridas** (aceptado el 24-dic, «me gusta muchísimo»): ampollas y quemaduras primero. Inspiración, *Metal Gear Solid 3*: la herida baja el máximo hasta que sana o se cura; el hambre se oye. Falta leer una fuente buena sobre sus curas, animales y comida: lo que hay son resúmenes.
- **Cocina:** cuando haya comida; entra en la caja del fuego.
- **Lo que cae también cuenta** (aceptado el 24-dic, tanda corta): un palo o bosta que cae en una fogata la alimenta, una piedra calla ranas y apaga luciérnagas, y un tronco en medio para el tiro. `Falls` (`NoiseLab.Items.cs`) no mira nada de eso; `Feed` (`Wood.cs`) y `Startles` (`Places.cs`) ya existen. Un caso de batería por cruce, y ver si Claudio lo descubre sin que se lo digan. Origen: *Spelunky*, `research/2026-12-capturas.md`.
- **Sombras que se mueven con el fuego:** investigar y medir en el S22; hay que rehacer la luz en cada latido.
- **Ver de más lejos:** el ×0,5 (152 m) está hecho en la 0.14.35 (`NoiseLab.Far.cs`). Quedan :4 y :8 (305 y 610 m), donde un signo vale por un bloque; a :8, hasta 9 baldosas, justo `WalkTilesKept`.
- **Seguir con la vista Mixta** (la de fábrica desde la 0.14.35; «vamos mejorándola siguiendo esa línea»).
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
- **Interactuar** (`NoiseLab.Act.cs`): modo, como Mirar. `ActsHere` da los objetivos (`Target`: celda, dibujo, qué se puede hacer); lo nuevo que se pueda usar es un `Add` ahí. La caja sale junto a la cosa. Regla de interfaz en `project_instructions.md`, «Interface».
- **El peso** (`NoiseLab.Bag.cs`): `CarryMost` 8 kg, `FitsBag`, `Laden` multiplica el esfuerzo. Lo que se recoja pasa por `TakeFrom`.
- **Resbalar** (`NoiseLab.Slope.cs`): el cuerpo siente la cuesta ×3 y resbala desde 0,18 sin palo; el terreno no se tocó (su máximo medido es 0,26).
- **Lejos** (`walkNear` = 0): el dibujo es más ancho que la ventana de reglas; `shownI/shownJ` son negativos, así que quien indexe capas de la ventana tiene que comprobar los límites.
- **El fuego:** `Campfire` (`NoiseLab.Wood.cs`), llama = (palos / 3)² horas y luego brasas. `heatSources` guarda los dos; `EmbersAt` los distingue. La llama (`NoiseLab.Flames.cs`) es solo dibujo.
- **`NoiseLab.Story.cs`:** mira una baldosa cada 0,35 s, en espiral. `storyX/storyY` es el lugar; `goalX/goalY`, el centro de la zona, desplazado.
- **`NoiseLab.Places.cs`:** un lugar nuevo es una entrada en `Machines`, su nota en `NotesEs`, su causa en `PlaceEs`, su nombre en la batería y, si encadena, su pareja en `StoryPairs` y su frase en `StoryEs`.
- **Trampa:** los campos estáticos de `NoiseLab` se inicializan por archivos, en un orden que no está fijado. Una tabla que use campos de otro archivo se crea al pedirla.
- **La batería no ve las excepciones:** hay que mirar el log del editor en cada pasada. **Un caso con `adventure` ignora `hour`.**
- **Toda nota nueva de una partida** pide su línea en `NotesEs`, `SenseSaid` o `Said`, y en `Notes()` de `ClaudeScreensBridge.cs`. Todo mando que afecte a una partida se fija en `GameStep` y va en `ToolsKept`.
- **Mezcla de finales de línea:** `NoiseLab.cs` está en CRLF y otros en LF; un parche por texto tiene que respetarlo.

**Hecho cuando** (cada tanda): suite en verde, *Run all tests* con 0 distintas, `screens.trigger` todo True, batería sin excepciones, build en el S22, ficha en «Pendientes por probar» y wrapped.

## Estado comprobado (24-dic, editor, código final de la 0.14.35)
- Suite EditMode: 415 pasan, 0 fallan. Pantallas: 130 notas, ninguna sin castellano.
- *Run all tests* (`noiselab-tests-20261224-203859.txt`): sentidos, cosas, lugares y calor, 0 distintos; la historia, igual dos veces. Se pasó antes del último retoque de dos textos.
- Batería `ladera`: sin palo, diez resbalones de diez intentos; con palo, diez pasos de diez. Misma cuesta: 55–57 % de fuerza sin palo y 83–100 % con él.
**Sin verificar:** la 0.14.35 jugada con el dedo; los milisegundos de la vista ×0,5 en el S22 (en el PC, unos 25 por paso).

## Fuera de la próxima sesión
`Runtime/`; la balsa, el hacha y el cielo.

## Material
- `CURRENT_STATE.md`, `changelog-ssot.md`, `ARRANQUE_animales.md`.
- `research/2026-12-24-a-night-by-the-fire.md`; `research/2026-12-24-feedback-0.14.34.md`; `reference/places-catalog.md`; `planning/exploration/Chained_Places_Seed.md`.
- «Sigamos con los ríos»: `ARRANQUE_rios.md`.
