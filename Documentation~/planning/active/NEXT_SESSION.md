# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice «continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** (el historial está en `changelog-ssot.md`).

Escrito: 2026-12-24, por la tarde, con la 0.14.32 jugada y contestada por Claudio.

---

Proyecto Islands.PCG, NoiseLab: **«Una noche junto al fuego»**. Primero lo que falló o quedó corto al jugar la 0.14.32; después, los tres lugares y el rastro, ya aceptados. El orden es propuesta del agente.

**Antes de empezar, en dos minutos:**
1. `git status` y `git log -3` en Islands; compararlos con `CURRENT_STATE.md`.
2. Leer `research/2026-12-24-feedback-0.14.32.md`: sus palabras y lo que dice el código.
3. **Preguntarle qué quiso decir con «NO SE NOTA» en el modo historia:** no dejó comentario. ¿No vio la zona, la frase, el cambio de lugar? No tocarlo antes de saberlo.
4. Preguntarle si la imagen daba tirones al encontrar un lugar, y sacar sus partidas del S22 por adb, si está al alcance (`chapter`, `sits`, `stands`, `hand`, `strike`).
5. Recordar el foco general (`_comun/foco.md`: Carrera y ALWTTT) en una línea.

## Tanda 1 · Una noche junto al fuego (corta)
1. **Fogata que dura una noche.** Hoy: 1 h al encenderla, 20 min por palo y tope de 2 h (`NoiseLab.Wood.cs`), así que no llega a la mañana de ninguna forma. «Sobrecargar»: echar varios palos de una vez y ver hasta qué hora aguanta. **Por decidir (D-FIRE-1):** A) solo subir el tope: ocho horas son unos 24 palos; **B) (recomendada)** además, un fuego cargado arde más despacio y al final queda en brasas, que calientan menos y casi no alumbran. **En la bolsa caben 4 palos** (`NoiseLab.Items.cs`), así que A sola no vale: hay que juntar leña junto al fuego o que cada palo dure mucho más. Buscar cifras reales. Al esperar, avisar de que el fuego no llega.
2. **Fuego vivo.** Animación sutil de la llama y luz que tiembla. `fireLit` se hace con el calor y no se mueve: el temblor va al pintar, sin rehacer el calor. Las sombras que se mueven piden investigación y medir en el S22; pueden ir aparte.
3. **Salpicadura pequeña:** gotas de un píxel cuadrado que se esparcen y una sola onda pequeña (`NoiseLab.Slide.cs`).
4. **Cóndores:** que avise al jugador, porque el personaje puede mirar hacia arriba. Hoy solo se dice a menos de 130 m, de día y una vez. Propuesta: avisar desde más lejos, con la dirección, y marcar el borde de la vista mientras estén en el aire.
5. **Bastón:** con un palo en la mano, cansa menos en cuesta y en terreno difícil. Hoy solo ayuda en el agua. Antes, buscar cifras reales de los bastones de marcha.

## Tanda 2 · Lugares y rastro (aceptados)
- **Ballena varada, huellas humanas (no tienen por qué ser tres) y tronco gigante:** `reference/places-catalog.md`.
- **El rastro en el suelo entre dos lugares:** `planning/exploration/Chained_Places_Seed.md`; D-LINK-1..3 por decidir. Meta de Claudio: **que un día no hagan falta la flecha ni el círculo.**

## En cola
- **Ver de más lejos** (aceptada dos veces): zoom :2, :4 y :8 (152, 305 y 610 m de lado); la ventana de reglas sigue en 64 celdas. A :4 y :8 un signo vale por un bloque. A :8, hasta 9 baldosas, justo `WalkTilesKept`. Ahí se ven los cóndores en el aire. Otros dibujos por `groundView` (`NoiseLab_Views_Catalog.md`, PL-13).
- **Empujar cosas grandes y balsa** (Claudio, 24-dic): el tronco se empuja al agua, flota y uno se monta. Sesión propia, después del tronco. El agua ya lleva palos (`NoiseLab.Wood.cs`).
- **Piedra y palo** (Claudio, 24-dic): lasca, cuerda y luego hacha o boleadoras. Investigar con las fuentes abiertas.
- **El cielo nocturno** («importantísimo», Claudio, 24-dic): `mundo-islas/ideas/2026-12-24-cielo-nocturno.md`. Sesión de investigación propia.
- **Recompensas por región** (aceptadas), en la semilla de lugares encadenados.
- **Fuego que se propaga** (aceptado): sesión propia con investigación.
- **El puma** (aceptado) y otros animales. Antes, que cada `Animal` lleve su especie: `Species.Guanaco` está escrito a mano en unas 19 líneas.
- **Supervivencia** (aceptada el 22-dic): sed, hambre, refugio, ropa.
- **Vestíbulos:** en `mundo-islas/PLAN.md`. **Escrituras generadas:** esperan a que haya NPC que escriban. La ventana rectangular (aceptada).

## Lo que hay que saber
- **`NoiseLab.Story.cs`:** mira una baldosa cada 0,35 s, en espiral, y se queda con el mejor lugar que se alcance a pie. `storyX/storyY` es el lugar; `goalX/goalY`, el centro de la zona, desplazado.
- **`NoiseLab.Equip.cs`:** las manos apuntan a objetos de la bolsa; no guardan nada. Un panel nuevo es un valor más de `panel`.
- **`NoiseLab.Places.cs`:** un lugar nuevo es una entrada en `Machines`, su nota en `NotesEs`, su causa en `PlaceEs`, su nombre en la batería y, si encadena, su pareja en `StoryPairs` y su frase en `StoryEs`.
- **Trampa:** los campos estáticos de `NoiseLab` se inicializan por archivos, en un orden que no está fijado. Una tabla que use campos de otro archivo se crea al pedirla.
- **La batería no ve las excepciones:** hay que mirar `Editor.log` en cada pasada.
- **En la batería,** `StandOn` cambia el sitio, pero la ventana tarda en estar lista: hace falta `batteryWait`. El paso `downwind` falla en el caso `olor-bosta`; por qué, sin averiguar.
- **Toda nota nueva de una partida** pide su línea en `NotesEs`, `SenseSaid` o `Said`, y en `Notes()` de `ClaudeScreensBridge.cs`. Todo mando que afecte a una partida se fija en `GameStep` y va en `ToolsKept`.

**Hecho cuando** (cada tanda): suite en verde, *Run all tests* con 0 distintas, `screens.trigger` todo True, batería sin excepciones, build en el S22, ficha en «Pendientes por probar» y wrapped. En la tanda 1, además: una noche entera sentado junto a un fuego cargado, en la batería, sin que se apague antes del amanecer.

## Estado comprobado (24-dic, editor, código final de la 0.14.32)
Suite 415/415; batería `historia`, 9 casos y 0 excepciones; *Run all tests*, sentidos 0 de 4.096, objetos 0 de 3.224, lugares 0 distintos e historia igual las dos veces; pantallas, todo True, 120 notas en castellano. Build de Android 0.14.32 (código 31) en el S22, jugada por Claudio.
**Sin verificar:** cuánto se para la imagen en el S22 al buscar el siguiente lugar; él no lo mencionó.

## Fuera de la próxima sesión
`Runtime/`; la balsa, el hacha y el cielo.

## Material
- `CURRENT_STATE.md`, `changelog-ssot.md`, `ARRANQUE_animales.md`.
- `research/2026-12-24-feedback-0.14.32.md`; `research/2026-12-24-story-hands-and-rest.md`; `reference/places-catalog.md`; `planning/exploration/Chained_Places_Seed.md`.
- «Sigamos con los ríos»: `ARRANQUE_rios.md`.
