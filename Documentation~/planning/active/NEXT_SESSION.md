# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice
«continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** por el
arranque nuevo (no se acumula: el historial está en `changelog-ssot.md` y en `planning/archive/`).

Escrito: 2026-12-16 (noche), tras cerrar H5b (*Sand*), H3 (*Meanders*) y H5d (*Mouths*) con PASS de Claudio en el editor y el S22. Todo subido.

---

Proyecto Islands.PCG — PL-14: acercar el zoom hacia la vista de personaje (tipo roguelike). Primer paso: **coordenadas finas y la vista de 4,9 km**.

El foco general sigue en `_comun/foco.md` (ALWTTT hasta el 18-dic; desde entonces, Carrera): recordárselo en **una línea**.

**Material (leer primero):**
- `Documentation~/planning/active/Hydrology_Module_Design.md` §5c (zoom: HZa, HZb y la propuesta HZc), y por encima §6, §7b y §7c.
- `research/2026-12-16-sand-along-the-coast.md`, «Scale of a view to walk in» (qué celda usan otros juegos).
- `Documentation~/project_instructions.md`, «Research before a new technique»: la fase previa es obligatoria.
- `Samples/0.1.0-preview/NoiseLab/`: `NoiseLab.Zoom.cs` (escalas, `MoveByKey`), `NoiseLab.Gullies.cs` (baldosas y `CutFine`), `MakeBigPicture` en `NoiseLab.cs`. Después, los que leen alturas
  por su cuenta: `NoiseLab.Sand.cs`, `NoiseLab.Meanders.cs`, `NoiseLab.Mouths.cs`, `NoiseLab.Channels.cs`.
- Plan de `D:\Projects\mundo-islas\PLAN.md`, H0 (caminar por turnos por una isla): solo leer.

**Verificado (2026-12-16):** suite 415/415 (22:30, editor abierto). Informes de *Run all tests* del PC (22:11) y del S22 (22:21): 0 diferencias entre C# y Burst en arena, meandros y bocas; S22,
25,9 s en total. 260 imágenes de referencia idénticas con *Mouths* a 0. PASS de Claudio a todo, también al teclado propio del móvil (`NoiseLab.Keypad.cs`); de ese teclado no hay informe posterior.

**Trabajo propuesto:** escalera de vistas ×4: 20 km (hecha) → 4,9 km → 1,2 km → 305 m. A 256 celdas, la última da **1,19 m por celda**: la de un personaje. Por pasos:
1. **Coordenadas.** En `float`, el paso más pequeño es de 2,4 m desde x = 16, y un píxel de 4,9 km a 512 mide 9,5 m: justo. Más cerca, todo saldría a saltos. Hay que pasar a celda entera + resto, o a
   `double`, en todo lo que lee alturas. `offset` se redondea a 1/1000 de vista (1,25 km), en `MoveByKey` y al tocar la imagen: tampoco sirve para moverse, y va en el código `NL1` (`x=`, `y=`).
   Los códigos de antes deben dar los mismos bits en las vistas de hoy.
2. **Vista de 4,9 km**, con detalle nuevo en baldosas fijas al mundo, como las de *Gullies*: hoy nada mide menos de 600 m. Candidatos: ondas más cortas, orillas y diques de los ríos, dunas sobre
   la arena, remolinos en el barro de la boca.
3. **Qué es cada celda** (agua, orilla, arena, hierba, bosque): es lo que leerá el juego. Para cuando se llegue a 305 m.

**Decisiones que pedir, en un solo mensaje, con imagen:** ¿1,2 m por celda al final, o 1 m exacto? · ¿cuántas vistas en esta sesión? (propuesta: solo 4,9 km, con las coordenadas bien) · ¿el detalle
nuevo va en NoiseLab o ya en un módulo aparte que pueda usar `mundo-islas`? · ¿qué detalle primero?

**Pendiente menor:** cada río nuevo de *Sand* cuesta ~50 ms de leer el terreno en el hilo principal, y cada boca nueva ~10 ms (43 en el S22); una imagen nueva de 313 km con todo encendido tarda
1,4–2 s en el PC, casi todo en las baldosas de *Gullies*; las herraduras que pisa un cauce nuevo no se borran; dos ríos vecinos no se ven entre sí; en el móvil, el título de la imagen se corta antes de
los milisegundos; *seed*, la posición y el código siguen con el teclado de Android.

**Fuera de alcance:** `Runtime/`, H2d, H5c, mareas, jugabilidad (es de `mundo-islas`).

**Reglas aprendidas:**
- **Probar en el S22 los valores raros que use Claudio, no solo el mapa de prueba:** el móvil redondea distinto. Si un informe del S22 se aparta del PC, reproducirlo con su código
  exacto en la sonda.
- Los informes del S22 se sacan con adb (memoria `adb-movil`); comprobar que la línea `code:` es la pedida.
- Mirar las costas en ventanas vecinas, no solo en una: lo que corta el borde de la imagen engaña. Y probar la causa de un defecto antes de darla por buena.
- Decir qué hace un mando con números de 0 a 1, no solo en los extremos. Un mando nuevo debe notarse por igual en todo su recorrido.
- Elegir las ventanas de prueba por ser las peores del planeta y con el mando a 1, no a ojo.
- Fórmulas nuevas en `double`, con redondeo al guardar. Un trabajo de Burst por solución. En IMGUI, los cambios de valor, en el evento `Layout`.
- **La pantalla del móvil mide 373 × 800 unidades de la interfaz**, y una fila del panel cercano, 310: los botones, con `MinWidth` y `MaxWidth`, no con `Width`. Se puede mirar en el PC con una ventana de ese tamaño.
- **S22 con *Build And Run*, nunca *Patch And Run*.** El informe debe decir «(Burst)».
- La sonda (`scratchpad/u`): si falla con `Unity.Mathematics` no encontrado, la limpieza del temporal vació `Library/PackageCache`: borrar `u/Library`
  entera (3 min de importación). Código: `research/2026-12-16-sand-prototype/ClaudeNoiseLabProbe.cs.txt`.

**Código de prueba** (es el `TestCode` actual: la app ya abre con él):
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=-8.624;y=-4.408;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;rv=500,0.5,0.03,1,1;er=0.98,0.7,0.7,0.5,0,0.5;sr=0.03;dl=0.8;wv=1;ch=1;sd=0.6;mo=0.5;me=0.6;gu=0.7;sh=1;ov=rivers:1;v=2:relief,waves`

**Otras ventanas útiles, con el mismo código:** `x=6.124;y=5.809` (boca de 12.800 m³/s entre barras) · `x=5.078;y=0.172` (meandros) · `x=-12.925;y=-4.706` (barras de arena y lagunas) ·
`x=-11.234;y=-6.453` (brazos de un delta que serpentean) · `x=-4.172;y=-0.141` (río de 26.000 m³/s en una llanura). Para las coordenadas, las peores están cerca de x = ±16.

**Ritual de arranque:**
1. `git log --oneline -5` y `git status`.
2. Suite: por el puente si el anfitrión está abierto (no arranca si Unity está en *Play*); si no, por línea de comandos. 415/415.
3. Leer el material.
4. Fase de investigación y prototipo; después, en **un solo mensaje**, explicar el paso en sencillo y pedir las decisiones.
5. Huellas de las vistas **antes** de tocar el código, con la sonda (proyecto mínimo temporal; método en `../archive/NoiseLab_H2_Startup.md`,
   «Cómo probar sin molestar a Claudio»). No debe llamarse como el de Claudio (`ClaudioBustamante` / `SnakeCave`): compartiría sus `PlayerPrefs`.
   Puede quedar una de una sesión anterior en `AppData/Local/Temp/claude/s/*/scratchpad/u`; copiarla con `robocopy /MT`.
6. Antes de cada prueba de Claudio, poner su código en `TestCode`, `TestName` y `TestColour` (`NoiseLab.TestMap.cs`) y pegarlo también en el mensaje.
7. Al pedir el informe de *Run all tests*, comprobar que el mando nuevo está encendido en la línea `code:`.
8. Al cerrar, una página nueva con la receta de one-pager (`~/.claude/skills/capturar/onepager.md`, con imágenes y mandos como «El río llega al mar»), su fila en
   `_comun/capturas/wrappeds.md`, y actualizar «Relieve de NoiseLab» (https://claude.ai/artifact/M34Fs8P39hH5onmfJxp6wr; fuente en
   `research/2026-12-13_relieve_noiselab.html`).
