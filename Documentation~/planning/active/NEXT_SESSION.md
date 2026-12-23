# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice «continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** (el historial está en `changelog-ssot.md`).

Escrito: 2026-12-23, al cerrar la 0.14.28 (los mandos de la caza), sin jugar todavía por Claudio.

---

Proyecto Islands.PCG, NoiseLab: **supervivencia, para que cazar sirva** (aceptada el 23-dic). Es grande: empezar por una investigación corta y un reparto en rebanadas. El orden (→ supervivencia → «El puma») está decidido.

**Antes de empezar, en dos minutos:**
1. `git status` y `git log -3` en Islands; compararlos con `CURRENT_STATE.md`.
2. Leer lo que Claudio contestó: `db_list` de `respuestas` en el wrapped «Las manos de la caza» (https://claude.ai/artifact/TswC3M8TyyWwPnxqp6fwAN, slug `d9aa308c-fbee-41f6-90e7-3b07249159d7`) y la ficha `islands-manos-de-la-caza` de «Pendientes por probar». Lo que falle al jugar va antes que supervivencia.
3. Si falta, instalar la 0.14.28. Sacar sus partidas y su informe del S22 por adb, si está al alcance.
4. Recordar el foco general (`_comun/foco.md`: Carrera y ALWTTT) en una línea.

## Decisiones que esperan en el wrapped
Abrir en zoom ×2 (`walkNear`, `HandsKey`); un borde de «desde aquí te ven»; empezar supervivencia por carne, piel y hambre. Sin respuesta, no se dan por aceptadas.

## Supervivencia
**Lo ya aceptado (22-dic):** sed, hambre y refugio; fuego que pide madera y se apaga, y por tanto **inventario y objetos como entidades**; ropa que abriga (`Body.warmth` ya existe); mandos para la energía total y la velocidad de gasto; la antorcha, que hoy es eterna, se agota y se fabrica. Inspiración por investigar: *Fallout 4* Survival. Primera rebanada propuesta, sin aceptar: el guanaco cazado da carne y piel, y el hambre las pide.

**Hecho cuando** (cada rebanada): suite en verde, *Run all tests* con 0 distintas, `screens.trigger` todo True, batería, build instalada en el S22, ficha en «Pendientes por probar» y wrapped.

## Lo que hay desde la 0.14.28
- **`NoiseLab.Near.cs`:** zoom, cruceta, marcas del borde, alcance de la piedra, ruido de los tres pasos y aviso de aturdido. El zoom solo amplía el dibujo. Todo lo que se dibuje encima usa `shownI/shownJ/shownAcross`; todo toque pasa por `CellAt`.
- **Dificultad de los animales:** `KeenLearns`, `KeenFlees`, `KeenStuns` (`NoiseLab.Animals.cs`).
- **La regla de los sentidos** (`NoiseLab.SenseRule.cs`), la misma para quien camina y para un animal: certeza 25 = sospecha, 75 = seguro. Los animales viven por los segundos de quien camina, no por el reloj del mundo.
- `stones` es un contador, no un objeto; el inventario lo sustituye. La pantalla ya tiene 13 botones y la cruceta: un inventario no cabe como otra fila.
- **Toda nota nueva de una partida** pide su línea en `NotesEs` o `SenseSaid`, y en `Notes()` de `ClaudeScreensBridge.cs`. Todo mando que afecte a una partida se fija en `GameStep` y va en `ToolsKept`.
- **Batería:** además, `near`, `hard` y los tramos `creep N` y `aim`. Ejemplo: `research/2026-12-23_las-manos-de-la-caza_wrapped/battery.json`.

## Estado comprobado (23-dic, editor, código final)
Suite 415/415 (20:18); pantallas, todo True con `adventure=1, start=2`; *Run all tests* (20:20), sentidos 0 de 4.096 distintas; batería `manos`, 11 de 11.
Build 0.14.28 (código 27, con Burst) hecha a las 20:32: `<anfitrión>/Builds/NoiseLab-claude.apk`. **Sin instalar en el S22**, que no aparecía por adb: pedir a Claudio la IP y el puerto e instalar con `adb install -r`. Es lo primero de la sesión, si no se ha hecho.
**Sin verificar:** nadie ha cazado con el dedo. Las líneas gentle y hard de *Run all tests* no distinguen dificultades: en ese sitio ningún animal nota a nadie. Con `adventure=12, start=5` las pantallas dan un False (mismo comienzo, otro destino desde las herramientas), sin investigar.

## Fuera de la próxima tanda
«El puma» (después), la ventana rectangular (aceptada, en tanda propia), `Runtime/`.

## Material
- `ARRANQUE_animales.md` (herramientas, reglas aprendidas y cola de hilos), `CURRENT_STATE.md`, `changelog-ssot.md`.
- `research/2026-12-23-senses-in-noiselab.md` (§7, los mandos); `research/2026-12-22-body-clock-and-seasons.md` (el cuerpo).
- «Sigamos con los ríos»: `ARRANQUE_rios.md`.
