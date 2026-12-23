# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice «continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** (el historial está en `changelog-ssot.md`).

Escrito: 2026-12-23, al cerrar la 0.14.25.

---

Proyecto Islands.PCG: **el juego, segunda vuelta** (NoiseLab 0.14.26, código 25). Lo pedido, lo aceptado y lo que se sabe de cada cosa: `ARRANQUE_juego_segunda_vuelta.md`; leerlo entero después de esto.

**Orden y reparto aceptados por Claudio (23-dic); no volver a preguntarlos:**
1. **Esta tanda:** el castellano; el mapa con zoom y lo andado; la hora, la estación y la luna al empezar; el texto de lo que se pisa y el botón de mirar; la ventana rectangular, al final y solo si cabe.
2. **Después, con los sentidos y el guanaco** (`ARRANQUE_animales.md`): la antorcha y el selector de sigilo, andar y correr.
3. **Con supervivencia:** equipo y características iniciales.

**Hecho cuando:** suite en verde, *Run all tests* sin diferencias nuevas, `screens.trigger` con la misma partida por los tres caminos, build 0.14.26 en el S22 y wrapped con preguntas, con las frases en castellano para que él las revise.

**Antes de empezar, en dos minutos:**
1. `git status` y `git log -3` en Islands; compararlos con `CURRENT_STATE.md`.
2. **Contestado el 23-dic:** «Un juego aparte», todo gusta y las dos propuestas aceptadas; 0.14.25, PASS en el S22. Lo pedido está en `ARRANQUE_juego_segunda_vuelta.md`. Ya registrado; no hace falta releerlo.
3. Fichas de Islands en «Pendientes por probar»: `islands-jugar-el-puma`.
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
Suite 415/415; batería de 18 pruebas con los mismos registros que la 0.14.24; *Run all tests* (13:47) sin diferencias nuevas. **S22:** PASS de Claudio (botones a mano y Atrás incluidos en los pasos). **Sin verificar:** *hard* jugada entera; *Run all tests* en el S22.

## Material
- `ARRANQUE_juego_segunda_vuelta.md` y `ARRANQUE_animales.md` (herramientas, reglas y cola de hilos), `CURRENT_STATE.md`, `changelog-ssot.md`.
- «Sigamos con los ríos»: `ARRANQUE_rios.md`.
