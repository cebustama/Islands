# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice «continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** (el historial está en `changelog-ssot.md`).

Escrito: 2026-12-24, de madrugada, tras la 0.14.32.

---

Proyecto Islands.PCG, NoiseLab: **«Ver de más lejos»** (aceptada por Claudio dos veces, el 24-dic). Lo que falle al jugar la 0.14.32 va antes.

**Antes de empezar, en dos minutos:**
1. `git status` y `git log -3` en Islands; compararlos con `CURRENT_STATE.md`.
2. Leer lo que Claudio contestó: `db_list` de `respuestas` en «El siguiente lugar» (https://claude.ai/artifact/4qhxsoAuQumBpAtPHwH278) y la ficha `islands-modo-historia` de «Pendientes por probar».
3. Sacar sus partidas del S22 por adb, si está al alcance. Nuevo en el registro: `chapter`, `sits`, `stands`, `hand`, `strike`.
4. Recordar el foco general (`_comun/foco.md`: Carrera y ALWTTT) en una línea.

## Ver de más lejos
- Zoom :2, :4 y :8 (152, 305 y 610 m de lado). La ventana de reglas sigue en 64 celdas. A :4 y :8 un signo vale por un bloque. A :8, hasta 9 baldosas, justo `WalkTilesKept`.
- Aquí se ven **los cóndores en el aire** (Claudio, 24-dic: que solo se vean si te alejas). Hoy están en el mapa de 1,2 km, y de cerca solo su sombra.
- Otros dibujos, por `groundView`: relieve apilado primero, luego isométrico (`planning/exploration/NoiseLab_Views_Catalog.md`, PL-13).

## En cola
- **Lugares nuevos:** doce propuestos de sus colecciones en `reference/places-catalog.md`; la primera tanda (ballena varada, tres huellas, tronco gigante) espera su respuesta.
- **Lugares encadenados:** el modo historia ya usa las parejas; faltan el rastro en el suelo y las recompensas por región (`planning/exploration/Chained_Places_Seed.md`, D-LINK-1..3 por decidir).
- **Fuego que se propaga** (aceptado): sesión propia con investigación. Primer caso: la máquina del pasto seco de *Brogue*.
- **El puma** (aceptado) y otros animales con la receta del guanaco. Antes, que cada `Animal` lleve su especie: `Species.Guanaco` está escrito a mano en unas 19 líneas. Con él tendrá sentido defenderse con el palo.
- **Supervivencia** (aceptada el 22-dic): sed, hambre, refugio, ropa.
- **Vestíbulos:** en `mundo-islas/PLAN.md`.
- **Escrituras generadas** (Claudio, 24-dic: «no perderlo»): **espera a que haya NPC humanos o capaces de escribir.** `mundo-islas/ideas/2026-12-24-escrituras-generadas.md`.
- La ventana rectangular (aceptada, en tanda propia).

## Lo que hay que saber
- **`NoiseLab.Story.cs`:** mira una baldosa cada 0,35 s, en espiral, y se queda con el mejor lugar que se alcance a pie. `storyX/storyY` es el lugar; `goalX/goalY`, el centro de la zona, desplazado.
- **`NoiseLab.Equip.cs`:** las manos apuntan a objetos de la bolsa; no guardan nada. Un panel nuevo es un valor más de `panel`.
- **`NoiseLab.Places.cs`:** un lugar nuevo es una entrada en `Machines`, su nota en `NotesEs`, su causa en `PlaceEs`, su nombre en la batería y, si encadena, su pareja en `StoryPairs` y su frase en `StoryEs`.
- **Trampa:** los campos estáticos de `NoiseLab` se inicializan por archivos, en un orden que no está fijado. Una tabla que use campos de otro archivo se crea al pedirla.
- **La batería no ve las excepciones:** hay que mirar `Editor.log` en cada pasada.
- **En la batería,** `StandOn` cambia el sitio, pero la ventana tarda en estar lista: hace falta `batteryWait`.
- **Toda nota nueva de una partida** pide su línea en `NotesEs`, `SenseSaid` o `Said`, y en `Notes()` de `ClaudeScreensBridge.cs`. Todo mando que afecte a una partida se fija en `GameStep` y va en `ToolsKept`.

**Hecho cuando** (cada tanda): suite en verde, *Run all tests* con 0 distintas, `screens.trigger` todo True, batería sin excepciones, build en el S22, ficha en «Pendientes por probar» y wrapped.

## Estado comprobado (24-dic, editor, código final)
Suite 415/415 (04:40); batería `historia`, 9 casos y 0 excepciones; *Run all tests*, sentidos 0 de 4.096, objetos 0 de 3.224, lugares 0 distintos e historia igual las dos veces; pantallas, todo True, 120 notas en castellano.
El caso `olor-bosta` se repitió aparte con otro recorrido (04:54): el paso `downwind` de la batería falla en ese sitio; por qué, sin averiguar.
Build de Android 0.14.32 (código 31), sin errores, instalada en el S22 a las 04:53; abre sin excepciones.
**Sin verificar:** nada de la 0.14.32 se ha jugado con el dedo; cuánto se para la imagen en el S22 al buscar el siguiente lugar.

## Fuera de la próxima tanda
`Runtime/`.

## Material
- `CURRENT_STATE.md`, `changelog-ssot.md`, `ARRANQUE_animales.md`.
- `research/2026-12-24-story-hands-and-rest.md`; `research/2026-12-24-machines-in-other-games.md`; `reference/places-catalog.md`.
- «Sigamos con los ríos»: `ARRANQUE_rios.md`.
