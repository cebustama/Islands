# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice «continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** (el historial está en `changelog-ssot.md`).

Escrito: 2026-12-23, al cerrar la 0.14.24.

---

Proyecto Islands.PCG: **la Aventura como juego, fuera de las herramientas** (NoiseLab 0.14.25, código 24).

**Aceptado por Claudio (23-dic):** esta tanda va antes que los animales. No volver a preguntar el orden. La propuesta de abajo la conoce en resumen; los detalles, no.

**Antes de empezar, en dos minutos:**
1. `git status` y `git log -3` en Islands; compararlos con `CURRENT_STATE.md`.
2. Fichas de Islands en «Pendientes por probar» (`islands-destino-y-frio`: nadie ha llegado aún a un destino con esta versión; `islands-jugar-el-puma`) y respuestas del wrapped «Desde la cima» (https://claude.ai/artifact/Yc7B2B8dZjvYrz9mNhcXxw, slug `fff2226f-3f82-4798-8523-889ee41498fc`, colección `respuestas`): hablan de interfaz, comienzos y viaje.
3. Recordar el foco general (`_comun/foco.md`: Carrera y ALWTTT) en una línea.

## Lo que dijo (23-dic, tras jugar en el S22)
- Los botones de *Adventure* salen muy comprimidos a la izquierda, y es extraño que esté todo escondido en *On foot*.
- Una sección propia en la pantalla de inicio de la app o, al menos, dentro de *View*, plegable y con sus parámetros.
- «Idealmente me gustaría poder jugar directamente como si fuese un juego con sus propias reglas aparte de todas las herramientas de dev.»
- Criterio de siempre: interfaz elegante, minimalista y nada intrusiva.

## Propuesta del agente (el orden, aceptado; los detalles, por confirmar)
1. **Jugar** desde la pantalla de inicio: elegir comienzo y distancia al destino, y empezar. Un toque para repetir lo último.
2. **Pantalla de juego limpia:** mapa, iconos del cuerpo, punta dorada y tres botones: Idle, descansar y salir. Sin mandos ni textos de desarrollo.
3. **Reglas propias y fijas:** frío, corriente, hora y ritmo no se tocan durante la partida; una *dificultad* los agrupa. Las herramientas siguen donde están, y la telemetría dice de qué modo viene cada partida.
4. En *View*, sección plegable **Adventure** con *Adventure*, *Start*, *Goal* y *Mark*, y botones de ancho normal.

**Preguntar a Claudio antes de programar (una sola vez, juntas):** qué cambia con la dificultad; si se ve el mapa grande durante la partida; si al abrir la app sale primero *Jugar* o las herramientas.

## Cómo está hoy el código (leído el 23-dic)
- **No hay pantalla de inicio:** la app abre en `Page.Map`, pestaña *View* (`NoiseLab.cs`, `enum Page`, `MapTabLabels`, `MapPage`). `OnGUI` dibuja `DrawBigPicture` y vuelve si `bigPicture != null`; si no, vista y `DrawControls`. Una pantalla de juego sería otra rama al principio de `OnGUI`.
- `AdventureButtons` (`NoiseLab.Adventure.cs`) pone en **una fila** *Adventure*, *Start* y los de `TraceButtons`, y debajo *Goal*. La llama `HeatButtons` (`NoiseLab.Heat.cs`), dentro de la sección `foot`: por eso está escondida.
- `StartAdventure` **necesita una imagen abierta y a pie** (`RiversAvailable`, `bigPicture`, `walking`): *Jugar* tiene que abrir antes `WalkScale` con *Walk*. `AskAdventure` muestra «Looking for a place…» y luego empieza.
- `StartAdventure` ya fija estaciones, mareas, hora y ritmo; el frío, la corriente y *Fire heat* siguen siendo mandos.
- `AdventurePanel`: el final, con *Another place*, *Same place*, *Leave* y *Go on to another goal*. `DrawBody`, `DrawGoal`: los iconos y la punta, dentro de la imagen.
- Secciones: `NoiseLab.Sections.cs` (`Section`, `SectionEnds`). Los mandos deben seguir encontrándose por la batería aunque estén plegados.
- `IdleButton` (`NoiseLab.Drift.cs`) y la barra espaciadora.

**Coste esperado:** solo interfaz; no toca baldosas, mapa ni la puerta. Encontrar comienzo tardó 0,6 a 3,8 s en el S22.

**Hecho cuando:** se empieza una partida desde el inicio en dos toques, sin ver un mando de desarrollo; las herramientas siguen igual; suite en verde; *Run all tests* con 0 distintas; batería (el campo `adventure` y `start` siguen valiendo); build 0.14.25 en el S22 y wrapped con preguntas.
**Fuera:** animales, inventario, sed y hambre, y el brillo por río (`ARRANQUE_rios.md`).

## Estado comprobado (23-dic, 0.14.24)
Suite 415/415; *Run all tests* en el PC (10:07), 0 distintas; instalada en el S22 y PASS de Claudio en Idle, destellos, *rapid* y copo. **Sin verificar:** *Run all tests* en el S22 con esta versión; coste de los destellos; el sol en el móvil. El copo es PASS de Claudio, pero en sus registros el cuerpo no baja de 36,9 °C.

## Material
- Herramientas (batería, build por el puente, adb), reglas aprendidas y cola de hilos: `ARRANQUE_animales.md`, desde «Las herramientas». La primera build de cada sesión del editor abre el aviso «Unsupported Input Handling»: mirarlo a los 30 s.
- `CURRENT_STATE.md`, `changelog-ssot.md` (0.14.17 a 0.14.24), `research/2026-12-23-goal-and-cold.md`.
- Después de esta: `ARRANQUE_animales.md`. «Sigamos con los ríos»: `ARRANQUE_rios.md`.
