# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice «continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** (el historial está en `changelog-ssot.md`).

Escrito: 2026-12-23, al cerrar la 0.14.27.

---

Proyecto Islands.PCG: **supervivencia, para que cazar sirva** (NoiseLab 0.14.28, código 27). Es lo que sigue en el orden aceptado por Claudio (sentidos, guanaco y piedra → supervivencia → «El puma»); no volver a preguntar qué hilo sigue. Es una tanda grande: **empezar por una investigación corta y un reparto en rebanadas**, y preguntar a Claudio solo lo que cambie el diseño.

**Lo ya aceptado para supervivencia (22-dic):** sed, hambre y refugio; fuego que pide madera y se apaga, y por tanto **inventario y objetos como entidades**; ropa que abriga (`Body.warmth` ya existe); mandos para la energía total y la velocidad de gasto; la antorcha, que hoy es eterna, se agota y se fabrica. Inspiración por investigar: *Fallout 4* Survival. Primera rebanada propuesta, sin aceptar: el guanaco cazado da carne y piel, y el hambre las pide.

**Antes de empezar, en dos minutos:**
1. `git status` y `git log -3` en Islands; compararlos con `CURRENT_STATE.md`.
2. Leer las respuestas del wrapped «El guanaco y la piedra» (https://claude.ai/artifact/ViXhFU3QTjAcJSYotzsEur, slug `e88c4af9-a639-4534-a159-a0908d9b960d`, colección `respuestas`). Lleva tres decisiones: `distancia` (que venga encendida; hoy, apagada), `dificultad` (que cambie a los animales) y `supervivencia`. Si acepta las dos primeras, son pequeñas y van al empezar.
3. Leer su ficha `islands-guanaco-y-piedra` en «Pendientes por probar» (slug `46c0d1d9-b8f5-4092-989f-49425fca8276`).
4. La 0.14.27 (código 26) está instalada en el S22 (17:33), **sin abrir todavía**. Las tres partidas de la 0.14.26 ya están en `<anfitrión>/NoiseLab-outputs/2026-12-23/s22-0.14.26/`. Con el móvil conectado, sacar las nuevas por adb de `…/files/NoiseLab-outputs/partidas/` y, si pasó *Run all tests*, el informe, para leer los ms de `senses:`.
5. Recordar el foco general (`_comun/foco.md`: Carrera y ALWTTT) en una línea.

## Lo que hay desde la 0.14.27
- **La regla de los sentidos** (`NoiseLab.SenseRule.cs`), la misma para quien camina y para un animal: certeza 25 = sospecha, 75 = seguro. Lo dibuja `NoiseLab.Senses.cs`.
- **Animales** (`NoiseLab.Animals.cs`): `Species` tiene Person y Guanaco; el puma entra ahí. **Dos relojes:** los animales viven por los segundos de quien camina, no por el del mundo.
- **Piedra, antorcha, paso y caza** (`NoiseLab.Hunt.cs`): `stones` es un contador, no un objeto; el inventario lo sustituye.
- **Toda nota nueva de una partida** pide su línea en `NotesEs` o `SenseSaid`, y en `Notes()` de `ClaudeScreensBridge.cs`. Todo mando que afecte a una partida se fija en `GameStep` y va en `ToolsKept`.
- **Batería:** `animals`, `gait`, `dark`, `remembers`, `hunt`, `torch`, `traces`, y tramos `hunt N`, `gait x`, `torch`, `stone e,n`. Ejemplo: `research/2026-12-23_el-guanaco-y-la-piedra_wrapped/battery.json`.
- **`screens.trigger`** juega además una caza entera desde el inicio.

## Estado comprobado (23-dic, editor, código final)
Suite 415/415 (17:21). *Run all tests* (17:22): sentidos, 0 de 4.096 distintas; dos vidas iguales, iguales. Pantallas, todo True, 47 frases en castellano. Batería `sentidos`, 10 de 10; el cazador automático logra 4 de 7. Vista, 0,31 ms; animales, 0,04 ms por segundo suyo.
**Sin verificar:** el coste en el S22; si la caza divierte con un dedo; la piedra acertó 9 de 9 y puede ser demasiado fácil.

## Fuera de la próxima tanda
«El puma» (después), la ventana rectangular (aceptada, en tanda propia), `Runtime/`.

## Material
- `ARRANQUE_animales.md` (herramientas, reglas aprendidas y cola de hilos), `CURRENT_STATE.md`, `changelog-ssot.md`.
- `research/2026-12-23-senses-in-noiselab.md`; `research/2026-12-22-body-clock-and-seasons.md` (el cuerpo).
- «Sigamos con los ríos»: `ARRANQUE_rios.md`.
