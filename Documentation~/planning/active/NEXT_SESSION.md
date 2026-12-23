# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice «continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** (el historial está en `changelog-ssot.md`).

Escrito: 2026-12-23, tras jugar Claudio la 0.14.27 en el S22 y contestar su wrapped.

---

Proyecto Islands.PCG, NoiseLab. Dos partes, en este orden:

1. **Que la caza se maneje bien** (0.14.28, código 27): lo que Claudio pidió al jugarla. Pequeña; va primero porque supervivencia usará los mismos mandos.
2. **Supervivencia, para que cazar sirva** (la siguiente, aceptada el 23-dic). Es grande: empezar por una investigación corta y un reparto en rebanadas.

Si solo cabe una, la parte 1. Preguntar a Claudio solo lo que cambie el diseño; el orden (→ supervivencia → «El puma») está decidido.

**Antes de empezar, en dos minutos:**
1. `git status` y `git log -3` en Islands; compararlos con `CURRENT_STATE.md`.
2. Leer `research/2026-12-23-senses-in-noiselab.md` §5 (lo que dicen sus partidas) y §6 (sus palabras exactas). El wrapped y la ficha ya están leídos y cerrados: no hace falta volver a abrirlos.
3. Recordar el foco general (`_comun/foco.md`: Carrera y ALWTTT) en una línea.

## Parte 1: que la caza se maneje bien
**Aceptado o pedido por Claudio:**
- *Distancia* encendida de fábrica (`MapMetres`, `NoiseLab.Game.cs:429`). El botón se queda.
- La **dificultad cambia a los animales**. Falta decidir cuánto; proponer números (certeza que ganan por segundo, distancia de huida, segundos de aturdimiento).
- **Alcance de la piedra** a la vista al elegirla (10 m; segura a menos de 6).
- **Vista más cerca:** mismo mapa y mismo dibujo, con el personaje y las celdas más grandes. Hoy caben 64 celdas en el ancho de la ventana: como mucho 17 píxeles por celda en el S22.
- **Cruceta con diagonales** en el móvil, un paso por toque.
- **Un solo botón de paso** que rote Sigilo → Andar → Correr.
- **Hasta dónde llega el ruido propio** al correr, comparable con andar y sigilo.
- **Cada capa de sentidos** (vista, oído, olfato) se enciende y se apaga.

**Fallo encontrado en sus partidas, propuesta del agente:** acertó dos piedras y no pudo tocar a ninguno. Aturden 5 s y un paso en Sigilo por matorral cuesta de 4,8 a 6 s. El cazador automático no lo mostró porque corre tras acertar (`NoiseLab.Hunt.cs:123`). Opciones: avisar («corre: está aturdido») o alargar `StunsFor`; probar primero el aviso. La batería debe incluir una caza que siga en Sigilo tras el acierto.

**Cuidado:**
- Con la vista más cerca pueden quedar fuera animales que ya te ven (de día, 28 m en sigilo, 75 andando): hace falta un indicio en el borde.
- `walkAcross` es el lado de la ventana en cálculo, calor, camino, dibujo y batería. Mirar antes si basta con **recortar y ampliar el dibujo** sin tocarlo; el toque (`NoiseLab.Game.cs:496`) tendría que usar el mismo recorte.
- Interfaz discreta: la cruceta es pequeña, va en el borde y se puede apagar.

**Hecho cuando:** suite en verde, *Run all tests* con 0 distintas, `screens.trigger` todo True, batería, build instalada en el S22, ficha en «Pendientes por probar» y wrapped.

## Parte 2: supervivencia
**Lo ya aceptado (22-dic):** sed, hambre y refugio; fuego que pide madera y se apaga, y por tanto **inventario y objetos como entidades**; ropa que abriga (`Body.warmth` ya existe); mandos para la energía total y la velocidad de gasto; la antorcha, que hoy es eterna, se agota y se fabrica. Inspiración por investigar: *Fallout 4* Survival. Primera rebanada propuesta, sin aceptar: el guanaco cazado da carne y piel, y el hambre las pide.

## Lo que hay desde la 0.14.27
- **La regla de los sentidos** (`NoiseLab.SenseRule.cs`), la misma para quien camina y para un animal: certeza 25 = sospecha, 75 = seguro. Lo dibuja `NoiseLab.Senses.cs`.
- **Animales** (`NoiseLab.Animals.cs`): `Species` tiene Person y Guanaco; el puma entra ahí. **Dos relojes:** los animales viven por los segundos de quien camina, no por el del mundo.
- **Piedra, antorcha, paso y caza** (`NoiseLab.Hunt.cs`): `stones` es un contador, no un objeto; el inventario lo sustituye.
- **Toda nota nueva de una partida** pide su línea en `NotesEs` o `SenseSaid`, y en `Notes()` de `ClaudeScreensBridge.cs`. Todo mando que afecte a una partida se fija en `GameStep` y va en `ToolsKept`.
- **Batería:** `animals`, `gait`, `dark`, `remembers`, `hunt`, `torch`, `traces`, y tramos `hunt N`, `gait x`, `torch`, `stone e,n`. Ejemplo: `research/2026-12-23_el-guanaco-y-la-piedra_wrapped/battery.json`.
- **`screens.trigger`** juega además una caza entera desde el inicio.

## Estado comprobado (23-dic)
Editor, código final: suite 415/415 (17:21); *Run all tests* (17:22), sentidos 0 de 4.096 distintas; pantallas, todo True; batería `sentidos`, 10 de 10.
S22 (18:25): **PASS de Claudio**, siete pasos de siete. Vista, 0,17 ms; animales, 0,01 ms por segundo suyo; paso, 3,3 ms de mediana. Datos en `<anfitrión>/NoiseLab-outputs/2026-12-23/s22-0.14.27/`.
**Sin verificar:** nadie ha completado una caza a mano; no hay partida registrada corriendo.

## Fuera de la próxima tanda
«El puma» (después), la ventana rectangular (aceptada, en tanda propia), `Runtime/`.

## Material
- `ARRANQUE_animales.md` (herramientas, reglas aprendidas y cola de hilos), `CURRENT_STATE.md`, `changelog-ssot.md`.
- `research/2026-12-23-senses-in-noiselab.md`; `research/2026-12-22-body-clock-and-seasons.md` (el cuerpo).
- «Sigamos con los ríos»: `ARRANQUE_rios.md`.
