# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice «continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** (el historial está en `changelog-ssot.md`).

Escrito: 2026-12-24, de madrugada, tras la 0.14.31.

---

Proyecto Islands.PCG, NoiseLab: **«Ver de más lejos»** (aceptada por Claudio el 24-dic). Lo que falle al jugar la 0.14.31 va antes.

**Antes de empezar, en dos minutos:**
1. `git status` y `git log -3` en Islands; compararlos con `CURRENT_STATE.md`.
2. Leer lo que Claudio contestó: `db_list` de `respuestas` en «Lugares con historia» (https://claude.ai/artifact/NwERp38YxXD9HX19v5eAgS) («Máquinas de lugar» ya está contestada: las cuatro, aceptadas), y la ficha `islands-lugares-con-historia` de «Pendientes por probar».
3. Sacar sus partidas y su informe del S22 por adb, si está al alcance. Nuevo en el registro: `place`, `found place`, `signal`, `fire`.
4. Recordar el foco general (`_comun/foco.md`: Carrera y ALWTTT) en una línea.

## Ver de más lejos
- Zoom :2, :4 y :8 (152, 305 y 610 m de lado). La ventana de reglas sigue en 64 celdas. A :4 y :8 un signo vale por un bloque. A :8, hasta 9 baldosas, justo `WalkTilesKept`; cada nueva, unos 100 ms en el PC.
- Los lugares con señal (cóndores, luces) deberían verse desde ahí: es donde más se ganan.
- Otros dibujos, por `groundView` (`NoiseLab.Near.cs`): relieve apilado primero, luego isométrico (`planning/exploration/NoiseLab_Views_Catalog.md`, PL-13).

## En cola
- **Fuego que se propaga** (idea de Claudio, 24-dic): antorcha encendida a un matorral seco; se extiende según material, temperatura, humedad y viento; asusta a los animales. Él pide sesión propia con investigación. Primer caso: la máquina del pasto seco de *Brogue*.
- **El puma** y otros animales con la receta del guanaco. Antes, que cada `Animal` lleve su especie: `Species.Guanaco` está escrito a mano en unas 19 líneas. Ya hay presas y huellas suyas.
- **Supervivencia** (aceptada el 22-dic): sed, hambre, refugio, ropa. El fuego que pide madera ya está.
- **Lugares nuevos:** la lista de reales capturados, con lo que falta a cada uno, está en `reference/places-catalog.md`. **Aceptadas el 24-dic, sin código:** lugares encadenados y recompensas que se compensan (`planning/exploration/Chained_Places_Seed.md`, con D-LINK-1..3 por decidir); los vestíbulos quedan en `mundo-islas/PLAN.md`.
- **Escrituras generadas** (Claudio, 24-dic: «no perderlo»): cada pueblo con sus signos. **Espera a que haya NPC humanos o capaces de escribir.** Diseño y prototipo en `mundo-islas/ideas/2026-12-24-escrituras-generadas.md`.

## Lo que hay desde la 0.14.31
- **`NoiseLab.Places.cs`:** tabla `Machines`. Un lugar nuevo es una entrada más, su nota en castellano (`NotesEs`), su causa en `PlaceEs` y su nombre en la batería. Todo cabe en una baldosa de 305 m y se pone encima de las celdas: nunca se escribe en la baldosa.
- `PlaceSurvey` (campo `place: "survey"` de la batería) cuenta cuántos hay; `StandNearAny` busca uno por todo el planeta.
- **`NoiseLab.Slide.cs`:** en una partida, los animales se dibujan encima de la imagen y no en ella. En grabaciones y baterías, en la imagen, como antes.
- **Trampa:** los campos estáticos de `NoiseLab` se inicializan por archivos, en un orden que no está fijado. Una tabla que use campos de otro archivo se crea al pedirla (`ItemMarks`).
- **La batería no ve las excepciones:** una dejó la imagen congelada y dio 10 de 10. Hay que mirar `Editor.log` en cada pasada.
- **Toda nota nueva de una partida** pide su línea en `NotesEs`, `SenseSaid` o `Said`, y en `Notes()` de `ClaudeScreensBridge.cs`. Todo mando que afecte a una partida se fija en `GameStep` y va en `ToolsKept`.
- Una aventura empieza siempre a las 8: para probar de noche, `foot`, `hour` y `time` sin `adventure`.

**Hecho cuando** (cada tanda): suite en verde, *Run all tests* con 0 distintas, `screens.trigger` todo True, batería sin excepciones, build en el S22, ficha en «Pendientes por probar» y wrapped.

## Estado comprobado (24-dic, editor, código final)
Suite 415/415 (03:03, código final); batería `lugares`, 10 de 10 y 0 excepciones; *Run all tests*, sentidos 0 de 4.096, objetos 0 de 3.224 y lugares 0 distintos; pantallas, todo True con `adventure=1, start=2`, 97 notas en castellano. Tras la batería solo se acortó un texto de la bolsa.
Build de Android 0.14.31 (código 30), sin errores, instalada en el S22 a las 03:11; abre sin excepciones.
**Sin verificar:** nada de la 0.14.31 se ha jugado con el dedo; el coste de crear los lugares en el S22.

## Fuera de la próxima tanda
La ventana rectangular (aceptada, en tanda propia), `Runtime/`.

## Material
- `ARRANQUE_animales.md`, `CURRENT_STATE.md`, `changelog-ssot.md`.
- `research/2026-12-24-places-and-machines.md`; `reference/places-catalog.md`; `research/2026-12-24-items-and-torch.md`.
- «Sigamos con los ríos»: `ARRANQUE_rios.md`.
