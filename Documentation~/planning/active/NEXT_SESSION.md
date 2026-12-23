# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice «continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** (el historial está en `changelog-ssot.md`).

Escrito: 2026-12-23, al cerrar la 0.14.26.

---

Proyecto Islands.PCG: **los sentidos, el guanaco y la piedra** (NoiseLab 0.14.27, código 26). El arranque completo es `ARRANQUE_animales.md`: leerlo entero después de esto. Orden aceptado por Claudio (23-dic); no volver a preguntarlo. En la misma tanda, pedidos por él: la antorcha y el selector de sigilo, andar y correr (`ARRANQUE_juego_segunda_vuelta.md`, 6 y 7).

**Hecho cuando:** suite en verde, *Run all tests* sin diferencias nuevas, `screens.trigger` con todo en True, batería que se graba sola, build 0.14.27 en el S22 y wrapped con preguntas.

**Antes de empezar, en dos minutos:**
1. `git status` y `git log -3` en Islands; compararlos con `CURRENT_STATE.md`.
2. Leer las respuestas de «Saber dónde pisas» (https://claude.ai/artifact/LGZJYhWhmSzkqYUPRsoNpH, slug `9c09b2bf-21c1-42ab-9b3d-7d1a4baf8dfa`, colección `respuestas`): las frases que él cambie van a `NoiseLab.Spanish.cs`; hay dos propuestas, la ventana rectangular y la distancia en el mapa.
3. Fichas de Islands en «Pendientes por probar»: `islands-juego-segunda-vuelta` e `islands-jugar-el-puma`.
4. Recordar el foco general (`_comun/foco.md`: Carrera y ALWTTT) en una línea.
5. La 0.14.26 (código 25) está instalada en el S22 (23-dic, 16:33) y sin abrir allí. Sin medir: cuánto tarda cada mapa en el móvil (en el PC, de 98 a 619 ms).

## Lo que hay desde la 0.14.26
- **Castellano** (`NoiseLab.Spanish.cs`): las reglas y el registro siguen en inglés; `Said` traduce al dibujar. **Toda nota nueva que salga en una partida necesita su línea en `NotesEs`**; `screens.trigger` cuenta las que faltan.
- **Mapa** (`NoiseLab.GameMap.cs`): cinco niveles, lo andado (`gameTrack`), y del destino solo la dirección. No sabe de estación ni de hora.
- **Cuándo** (`NoiseLab.When.cs`): hora, estación y luna, en Home.
- **Mirar** (`LookAt`): lee una celda sin gastar tiempo. Los animales tendrán que poder mirarse.
- **Sin hacer:** la ventana rectangular. `walkAcross` es el lado de un cuadrado en todo el código; pide tanda propia.
- **`screens.trigger`** acepta `adventure=N` y `start=N` (6 = rápido).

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
