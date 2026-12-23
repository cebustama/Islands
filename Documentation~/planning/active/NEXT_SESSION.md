# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice «continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** (el historial está en `changelog-ssot.md`).

Escrito: 2026-12-24, de madrugada, tras instalar la 0.14.29 en el S22.

---

Proyecto Islands.PCG, NoiseLab: **supervivencia, para que cazar sirva** (aceptada el 23-dic). Es grande: empezar por una investigación corta y un reparto en rebanadas. Después, «El puma». Lo que falle al jugar la 0.14.29 va antes.

**Antes de empezar, en dos minutos:**
1. `git status` y `git log -3` en Islands; compararlos con `CURRENT_STATE.md`.
2. Leer lo que Claudio contestó: `db_list` de `respuestas` en «Encontrar al guanaco» (https://claude.ai/artifact/DpGLedzjSLwq9RxmvW1bnh, slug `67c712ef-68bb-4e23-bd13-c8cf74d89a92`), en «Las manos de la caza» (slug `d9aa308c-fbee-41f6-90e7-3b07249159d7`, vacío el 24-dic) y la ficha `islands-encontrar-al-guanaco` de «Pendientes por probar».
3. Sacar sus partidas y su informe del S22 por adb, si está al alcance. Ahora el registro dice `herd` (dónde nace cada manada), `sign` (qué señal encontró) y `drank`.
4. Recordar el foco general (`_comun/foco.md`: Carrera y ALWTTT) en una línea.

## Decisiones que esperan en el wrapped
Quitar «analizar un guanaco» en difícil; abrir en zoom ×2 (`walkNear`, `HandsKey`); empezar supervivencia por carne, piel y hambre. Sin respuesta, no se dan por aceptadas.

## Supervivencia
**Lo ya aceptado (22-dic):** sed, hambre y refugio; fuego que pide madera y se apaga, y por tanto **inventario y objetos como entidades**; ropa que abriga (`Body.warmth` ya existe); mandos para la energía total y la velocidad de gasto; la antorcha, que hoy es eterna, se agota y se fabrica. Inspiración por investigar: *Fallout 4* Survival. Primera rebanada propuesta, sin aceptar: el guanaco cazado da carne y piel, y el hambre las pide.

**Hecho cuando** (cada rebanada): suite en verde, *Run all tests* con 0 distintas, `screens.trigger` todo True, batería, build instalada en el S22, ficha en «Pendientes por probar» y wrapped.

## Lo que hay desde la 0.14.29
- **`NoiseLab.Tracks.cs`:** señales por celda (`Sign`: clase, manada, hora, dirección), el camino ya andado al nacer (`MakePast`), el agua de cada manada (`MakeWater`, útil para la sed de quien juega) y el programa que rastrea.
- **`NoiseLab.Insight.cs`:** `SensesOf` es la única cuenta de lo que un animal percibe; la usan los animales y el dibujo. Todo cambio de sentidos va ahí.
- **`HerdsHere`:** la manada de la caza, otra que pasa si la más cercana está a más de 110 m, y las de las baldosas.
- **`noticeSaid`** mantiene un aviso 4 s; `crossHeld` se suelta en `DropGoal`.
- **`hereChosen`/`herePlays`:** el punto elegido y el de la partida.
- `stones` es un contador, no un objeto; el inventario lo sustituye. La pantalla ya tiene 13 botones y la cruceta: un inventario no cabe como otra fila.
- **Toda nota nueva de una partida** pide su línea en `NotesEs`, `SenseSaid` o `Said`, y en `Notes()` de `ClaudeScreensBridge.cs`. Todo mando que afecte a una partida se fija en `GameStep` y va en `ToolsKept`.
- **Batería:** además, los tramos `track N`, `look` y `throw`. Ejemplo: `research/2026-12-24_encontrar-al-guanaco_wrapped/battery.json`.

## Estado comprobado (24-dic, editor, código final)
Suite 415/415 (00:23); pantallas, todo True con `adventure=1, start=2`; *Run all tests* (00:20), sentidos 0 de 4.096 distintas, y los mismos dos minutos vividos dos veces, iguales, señales incluidas; batería `rastros`, 12 de 12.
Build 0.14.29 (código 28, 416 s) instalada en el S22 a las 00:33 por adb (`versionName` leído del móvil); arranca.
**Sin verificar:** la flecha mantenida y el toque en el planeta, con un dedo; el coste en el S22; encontrar una manada sin tener una cerca al empezar. Con `adventure=12, start=5` las pantallas daban un False en la 0.14.28 (mismo comienzo, otro destino desde las herramientas), sin investigar.

## Fuera de la próxima tanda
«El puma» (después; las señales ya valen para él, faltan sus clases y textos), la ventana rectangular (aceptada, en tanda propia), `Runtime/`.

## Material
- `ARRANQUE_animales.md` (herramientas, reglas aprendidas y cola de hilos), `CURRENT_STATE.md`, `changelog-ssot.md`.
- `research/2026-12-24-tracks-and-water.md`; `research/2026-12-23-senses-in-noiselab.md`; `research/2026-12-22-body-clock-and-seasons.md` (el cuerpo).
- «Sigamos con los ríos»: `ARRANQUE_rios.md`.
