# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice «continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** (el historial está en `changelog-ssot.md`).

Escrito: 2026-12-23; actualizado a las 24:00, después de que Claudio jugara la 0.14.28 en el S22.

---

Proyecto Islands.PCG, NoiseLab: primero **«Encontrar al guanaco»** (abajo; orden propuesto por el agente a partir de lo jugado, **sin confirmar por Claudio**). Después, **supervivencia, para que cazar sirva** (aceptada el 23-dic). Es grande: empezar por una investigación corta y un reparto en rebanadas. El orden (→ supervivencia → «El puma») está decidido.

**Antes de empezar, en dos minutos:**
1. `git status` y `git log -3` en Islands; compararlos con `CURRENT_STATE.md`.
2. Leer lo que Claudio contestó: `db_list` de `respuestas` en el wrapped «Las manos de la caza» (https://claude.ai/artifact/TswC3M8TyyWwPnxqp6fwAN, slug `d9aa308c-fbee-41f6-90e7-3b07249159d7`) y la ficha `islands-manos-de-la-caza` de «Pendientes por probar». Lo que falle al jugar va antes que supervivencia.
3. Sacar sus partidas y su informe del S22 por adb, si está al alcance.
4. Recordar el foco general (`_comun/foco.md`: Carrera y ALWTTT) en una línea.

## Encontrar al guanaco (propuesto, 0.14.29)
**Ideas de Claudio (23-dic, tras jugar), en sus términos:**
1. Mantener apretadas las flechas de la cruceta para seguir andando en esa dirección.
2. Rastrear guanacos u otras entidades: huellas, ramas masticadas o rotas. «Si no los encuentro al comienzo no tengo forma de llegar a ellos.»
3. Más de una manada por partida: varias en un radio alrededor, o que reaparezcan cada cierto tiempo.
4. Cuando un guanaco te descubre, decir por qué: vista, oído, olfato o varios a la vez.
5. Elegir en las herramientas unas coordenadas o un punto, y jugar ahí.

**Lo que dicen sus partidas del S22 (0.14.28):**
- 23:39, normal, rápido: 46 pasos, todos con la cruceta. Notado 3 veces, las 3 por vista (31, 27 y 15 m; la última, en sigilo). Ninguna piedra.
- 23:42, suave, costa: solo el comienzo.
- 23:44, suave, valle: 1.754 pasos, 2,6 km, 10 min. **Ningún guanaco visto ni alertado.** 218 pasos con la cruceta. 1.648 pasos en bosque y 106 en agua somera; 28,6 °C al empezar.
- *Run all tests* del S22 (23:54): sentidos, 0 de 4.096 distintas.

**La causa, leída en el código (`NoiseLab.Animals.cs`, `HerdsHere` y `Herd`):** la manada de la caza nace una sola vez, a unos 45–75 m, y se anuncia solo al empezar. Las demás salen en 1 de cada 3 baldosas de 305 m, con comida >= 0,5 y sitio de 22 °C o menos (`HerdWarmest`). El bosque vale 0,3 (`SenseRule.Food`): **en bosque no puede nacer ninguna otra**. Una arboleda con pasto sí puede.
**Fallo del registro:** `hunt` se escribe en `HerdsHere`, y en ninguna de las tres partidas salió la línea. Probable: el archivo aún no está abierto (`TraceOpen` va después). Sin ella no se sabe dónde estaba la manada. Arreglarlo primero.
**El aviso de ser visto:** ya dice vista, oído u olfato, pero solo el sentido que más pesó, y calla a propósito si te ve un animal que tú no ves.

**Orden propuesto:** registro de la manada → cruceta mantenida (parar si algo te descubre o el cuerpo avisa) → por qué te descubren → manadas alrededor → rastros → jugar desde un punto de las herramientas. Los rastros piden la investigación corta de siempre, con el guanaco en Chile primero (huellas, bosteaderos, revolcaderos, ramoneo): la manada debe nacer con un rastro ya andado, o no habría nada que seguir.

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
Build 0.14.28 (código 27, con Burst) hecha a las 20:32: `<anfitrión>/Builds/NoiseLab-claude.apk`. **Instalada en el S22** el 23-dic a las 23:32 por adb inalámbrico (`versionName` 0.14.28 leído del móvil). Jugada esa noche por Claudio; el wrapped sigue sin contestar.
**Sin verificar:** nadie ha acertado una piedra ni tocado un guanaco con el dedo en esta versión. Las líneas gentle y hard de *Run all tests* no distinguen dificultades: en ese sitio ningún animal nota a nadie. Con `adventure=12, start=5` las pantallas dan un False (mismo comienzo, otro destino desde las herramientas), sin investigar.

## Fuera de la próxima tanda
«El puma» (después), la ventana rectangular (aceptada, en tanda propia), `Runtime/`.

## Material
- `ARRANQUE_animales.md` (herramientas, reglas aprendidas y cola de hilos), `CURRENT_STATE.md`, `changelog-ssot.md`.
- `research/2026-12-23-senses-in-noiselab.md` (§7, los mandos); `research/2026-12-22-body-clock-and-seasons.md` (el cuerpo).
- «Sigamos con los ríos»: `ARRANQUE_rios.md`.
