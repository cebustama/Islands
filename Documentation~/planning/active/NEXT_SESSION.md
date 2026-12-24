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

## Ideas de Claudio tras jugar la 0.14.29 (24-dic) y reparto propuesto, SIN CONFIRMAR
**En sus términos:**
1. Botón central en la cruceta para esperar un turno en el lugar.
2. Fijar («pinear») los sentidos de una entidad y seguir moviéndose mientras se muestran.
3. Objetos: recogerlos y lanzarlos. Piedras, también cuando se acaban; bosta de guanaco. ¿Cómo saber dónde hay piedras? Sueltas, suelo rocoso infinito (orillas y fondo de ríos) o ambos. Ramas bajo las copas y junto a los troncos, para palos y antorchas que se gastan y se apagan. Todo se lanza, con los tres rangos según el objeto, su peso y, más adelante, la fuerza.
4. Zoom de 0,5, 0,25 y 0,125, manteniendo la vista de signos.
5. Un botón para quitar los signos y ver con la vista normal, solo visual. Primer paso para otros dibujos: wireframe, Roller Coaster Tycoon, isométrico táctico, bloques (PL-13, `planning/exploration/NoiseLab_Views_Catalog.md`).
6. Mapas más interesantes: lugares «a mano» según las características de la celda. Luciérnagas de noche, una laguna entre árboles con luciérnagas y reflejos pixelados; guanacos muertos, frescos o antiguos, con su causa (hambre, sed, depredador); otros animales fáciles con la receta del guanaco.

**Reparto propuesto:** A, «Recoger y lanzar» (1, 2, 3 y el botón de 5; es la primera rebanada de supervivencia, porque trae los objetos). B, «Lugares con historia» (6). C, «Ver de más lejos y de otras maneras» (4 y el resto de 5).
**Apuntes de diseño del agente:**
- La grava ya es un suelo (`CellJob.Gravel`) y hay rocas (`CoverRule.Boulder`): grava = piedras sin fin. Sueltas y palos: un sorteo por celda (`AdventureRule.Draw`), y solo se guarda lo recogido o caído.
- Zoom: 152, 305 y 610 m de lado. La ventana de reglas sigue en 64 celdas (76 m). Un signo tiene 8 puntos: a :4 y :8 no cabe uno por celda, tendría que valer por un bloque. A :8 hacen falta hasta 9 baldosas de 305 m, justo `WalkTilesKept`; cada una nueva, unos 100 ms en el PC.
- Vista sin signos: `cellGlyphs = 0` ya existe en las herramientas; `GameStep` la fija en 1.
- Otros animales: `Species.Guanaco` está escrito a mano en 19 líneas; el primer paso es que cada animal lleve su especie.

**Sus partidas del S22 (0.14.29):** en suave, desde un alero, **tocó su primer guanaco**: 182 pasos, piedra a 9,8 m, 235 s reales. Siguió con la misma vida: otras tres piedras, a 16–20 m, a uno que ya corría (0 %); se quedó sin piedras y siguió 6 min más. 87 de 340 pasos de cruceta, con la flecha mantenida. 79 veces descubierto. Usó «mi punto». No hay *Run all tests* de la 0.14.29 en el móvil.
**Por corregir, visto ahí:** se puede gastar una piedra en un tiro del 0 %. Propuesta: que el primer toque avise y no la gaste.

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
