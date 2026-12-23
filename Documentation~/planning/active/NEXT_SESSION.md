# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice «continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** (el historial está en `changelog-ssot.md`).

Escrito: 2026-12-23, al cerrar la 0.14.25.

---

Proyecto Islands.PCG: **los sentidos, el guanaco y la piedra** (NoiseLab 0.14.26, código 25). El arranque completo está en `ARRANQUE_animales.md`: leerlo entero después de esto. El orden está aceptado por Claudio; no volver a preguntarlo.

**Antes de empezar, en dos minutos:**
1. `git status` y `git log -3` en Islands; compararlos con `CURRENT_STATE.md`.
2. Respuestas del wrapped «Un juego aparte» (https://claude.ai/artifact/DiRd85Fh9TYhoRgHPdfXdy, slug `66f65534-0133-45ea-9f5b-b1b94afe2008`, colección `respuestas`). Lleva dos propuestas: *Un mapa de lo andado* y *El juego en castellano*. Si acepta alguna, preguntar si va antes que los animales.
3. Fichas de Islands en «Pendientes por probar»: `islands-juego-aparte` e `islands-jugar-el-puma`.
4. Recordar el foco general (`_comun/foco.md`: Carrera y ALWTTT) en una línea.
5. La 0.14.25 (código 24) está instalada en el S22 desde el 23-dic a las 13:54 (`versionName` leído con adb), sin abrir. Si Claudio jugó, sacar por adb `…/files/NoiseLab-outputs/partidas/`: las del juego llevan `mode: game` y `difficulty`.

## Lo que hay desde la 0.14.25
- **Tres pantallas** (`NoiseLab.Game.cs`, `Screens`): Home, Game y Tools. `OnGUI` llama a `DrawGameScreens` y no sigue si no son las herramientas. La app abre en Home.
- **Una partida** la abre `GameStep` (guarda los mandos con `KeepTools`, pone los suyos) y la empieza `StartAdventure`, la misma de las herramientas. `LeaveGame` lo devuelve todo con `GiveToolsBack`.
- **Regla para lo nuevo:** cada mando que afecte a una partida (los de los animales, también) se fija en `GameStep` y se añade a `ToolsKept`. En la partida no hay mandos ni números: solo lo que pasa (`WalkLines` devuelve únicamente `walkNote`).
- **El mapa** (`gameMapOpen`) para el tiempo desde `Update`. Los animales tienen que pararse también ahí.
- **Dificultad:** `HardCold`, `HardCurrent`. Decidido por Claudio: frío y corriente. Que cambie también a los animales es una pregunta para él.

## Herramienta nueva
`ClaudeTests/screens.trigger` (línea `adventure=12` opcional) recorre las pantallas en el editor, las captura en `NoiseLab-outputs/screens/` y escribe en `screens.txt` si el mapa para el tiempo, si las herramientas recuperan lo suyo y si la partida es la misma por los tres caminos. Tarda menos de un minuto. Está en el anfitrión, sin git: `Assets/Editor/ClaudeScreensBridge.cs`.

## Estado comprobado (23-dic, 0.14.25, editor)
Suite 415/415; batería de 18 pruebas con los mismos registros que la 0.14.24; *Run all tests* (13:47) sin diferencias nuevas. **Sin verificar:** pulsar los botones a mano, el botón Atrás de Android y todo en el S22.

## Material
- `ARRANQUE_animales.md` (qué hacer, herramientas, reglas y cola de hilos), `CURRENT_STATE.md`, `changelog-ssot.md`.
- «Sigamos con los ríos»: `ARRANQUE_rios.md`.
