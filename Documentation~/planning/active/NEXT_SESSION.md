# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice
«continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** por el
arranque nuevo (no se acumula: el historial está en `changelog-ssot.md` y en `planning/archive/`).

Escrito: 2026-12-17 (mañana), tras cerrar HZc (coordenadas enteras, vistas de 4,9 y 1,2 km, *Ground*) con PASS de Claudio en el editor y el S22, y dos rondas de investigación sobre el detalle que se pisa.

---

Proyecto Islands.PCG — PL-14: el detalle que se pisa. Primer paso de seis: **qué es cada celda**.

El foco general sigue en `_comun/foco.md` (ALWTTT hasta el 18-dic; desde entonces, Carrera): recordárselo en **una línea**.

**Material (leer primero):**
- `Documentation~/research/2026-12-17-detail-at-walking-scale.md`: la investigación (diez juegos, tres charlas de la industria, ciencia del paisaje), la propuesta por capas y el registro de qué se leyó
  y cómo. Explicada para Claudio en https://claude.ai/artifact/VC1DozRgd2jmw2ioWZyDax (fuente: `research/2026-12-17_zoom_roguelike/index.html`).
- `Documentation~/planning/active/Hydrology_Module_Design.md` §5c: HZc hecha y «Lo que sigue», con las decisiones D-HZ-10 a D-HZ-13 en §10.
- `research/2026-12-16-closer-than-20-km.md`: cómo están hechas las coordenadas y las baldosas de suelo.
- `Samples/0.1.0-preview/NoiseLab/`: `NoiseLab.Ground.cs` (baldosas, `CloseRead`, `Banked`), `NoiseLab.GroundJob.cs`, `NearLand` en `NoiseLab.Zoom.cs` (dónde se pinta),
  `RiverCover` y `BigRivers` en `NoiseLab.Rivers.cs`, `BigBiomes` (el bioma que hoy se lee a 39 km).
- `Documentation~/project_instructions.md`, «Research before a new technique»: la fase previa de este paso está hecha en lo general; falta lo concreto (abajo).

**Verificado (2026-12-17):** 31 imágenes de referencia de las vistas de antes, idénticas tras HZc y tras los dos arreglos finales (sonda, 09:50). Informes de *Run all tests* del PC (08:22) y del
S22 (08:29, sacado por adb): línea `ground:` con «(Burst)», 0 de 262.144 puntos distintos, 0 cambios al mover; S22, 21,2 s en total. PASS de Claudio («creo que todo bien») con tres videos.
Suite 415/415 el 16-dic a las 23:58, con todo el código de HZc salvo los dos arreglos finales.

**Sin verificar:** la suite **no corrió** después de los dos arreglos finales (barra de escala en metros; agua lisa en las bocas y bajo ríos pequeños): el puente no recogió el disparador
(probablemente Unity en *Play*). Compilan en la sonda. Claudio no ha visto esos dos arreglos en pantalla. Correr la suite es lo primero del ritual.

**Trabajo propuesto (paso 1, qué es cada celda):**
1. **Campos finos por píxel**, en una pasada, para las vistas de 20 km hacia abajo: distancia al agua, altura sobre el agua más cercana (HAND), orientación de la ladera, curvatura.
   Hoy existen: altura, pendiente (se deduce), cobertura del río (`RiverCover`), humedad y temperatura a 39 km.
2. **Cascada de tipos de suelo** (unos 12): agua honda → somera → arena → barro → roca por pendiente → grava → suelo; cada uno con su color, y color en tres escalas de ruido.
3. **Bioma por celda** con borde irregular, en lugar del salto cada 39 km.
4. Un color nuevo en las imágenes cercanas (propuesta: *Colour: Ground*) y un mando; a 0, los mismos bits.

**Fase de investigación que falta, corta:** (a) cómo calcular la distancia y la altura sobre el agua sin depender de la ventana: en la baldosa de suelo, con margen, o desde los cauces como curvas;
(b) umbrales de HAND propios: los publicados (5,3 m y 15 m) son de la Amazonía y nuestras alturas no están en metros: hace falta la equivalencia; (c) medir cuánto cuesta en el PC y el S22.

**Decisiones que pedir, en un solo mensaje, con imagen** (recomendaciones en §10 del diseño): D-HZ-10, lista de tipos de celda (12) · D-HZ-11, dónde vive (NoiseLab, archivos propios) ·
D-HZ-13, con qué biomas se empieza (la llanura de río y uno seco) · ¿el tipo de celda se ve como color nuevo o sustituye al de *Rivers*? D-HZ-12 (puntos con rango) es del paso 4.

**Los seis pasos** (detalle en el diseño §5c): 1 qué es cada celda · 2 el río por dentro · 3 arroyos menores · 4 cubierta y objetos (aptitud por especie; puntos con rango) ·
5 la vista de celdas de 305 m y modo caminar · 6 patrones por bioma, a elegir. No abrir la vista de 305 m antes de los pasos 1 y 2.

**Cuánto creerse la investigación:** firme, lo leído en código (Veloren, Brogue, Factorio, Tangledeep) y en los artículos enteros (Kopf 2006, Klausmeier 1999, Sankaran 2005). Débil: el coeficiente
del fondo del río en las curvas (K ≈ 7, solo de un resultado de búsqueda), los números de Dwarf Fortress y de plantas de RimWorld, y todo Cataclysm (leído con resumen automático). Nuestras y sin
probar: la versión sin estado de las manchas de Brogue y la fórmula de las franjas de matorral. Si un número de otro juego entra en el código, abrir antes el original.

**Pendiente menor:** un paso de flecha a 1,2 km junto a un río ancho cuesta 140–200 ms en el PC, sin desglosar (sospecha: el pincel del río); no medido en el S22. Los cauces viejos de los
meandros enseñan lados rectos a 1,2 km. Rayas verticales en el color del mar cerca de las bocas, de antes. Siguen los de la sesión anterior: ~50 ms por río nuevo de *Sand* en el hilo principal,
1,4–2 s una imagen nueva de 313 km con todo encendido, el título de la imagen cortado en el móvil.

**Fuera de alcance:** `Runtime/`, la vista de 305 m, objetos y vegetación (pasos 4 y 6), aldeas y población, jugabilidad (es de `mundo-islas`).

**Reglas aprendidas:**
- **Decir siempre cómo se leyó una fuente** (original, en parte, con resumen automático, solo resultado de búsqueda) y qué no se pudo abrir. Claudio lo pidió para decidir informado.
- La esquina de una imagen cercana es un píxel entero y cabe en `float` hasta la vista de 1,2 km; a 305 m ya no. Comprobar antes de dar algo por inexacto.
- Lo que se pinta después del sombreado (bocas ensanchadas) debe calcularse antes, o el agua sale con el relieve de la tierra.
- **Probar en el S22 los valores raros que use Claudio, no solo el mapa de prueba.** Los informes del S22 se sacan con adb (memoria `adb-movil`); comprobar la línea `code:`.
- Mirar las costas en ventanas vecinas, no solo en una. Probar la causa de un defecto antes de darla por buena.
- Decir qué hace un mando con números de 0 a 1, no solo en los extremos. Elegir las ventanas de prueba por ser las peores, con el mando a 1.
- Fórmulas nuevas en `double`, con redondeo al guardar. Un trabajo de Burst por solución. En IMGUI, los cambios de valor, en el evento `Layout`.
- La pantalla del móvil mide 373 × 800 unidades de la interfaz; los botones, con `MinWidth` y `MaxWidth`.
- **S22 con *Build And Run*, nunca *Patch And Run*.** El informe debe decir «(Burst)».
- La sonda (`scratchpad/u`): si falla con `Unity.Mathematics` no encontrado, borrar `u/Library` entera (3 min de importación). Código, ya con los trabajos `top` y `close`:
  `research/2026-12-16-sand-prototype/ClaudeNoiseLabProbe.cs.txt`. A `run.sh` hay que darle la ruta absoluta de la carpeta de trabajos.
- Los videos de Claudio están en `C:\Users\cebus\Desktop\Islands\Islands Audiovisual\Videos`; con `ffmpeg` se sacan fotogramas para ver lo que él ve.

**Código de prueba** (es el `TestCode` actual: la app ya abre con él; *Map > View > Open 4.9 km* u *Open 1.2 km*):
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=5.078;y=0.172;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;rv=500,0.5,0.03,1,1;er=0.98,0.7,0.7,0.5,0,0.5;sr=0.03;dl=0.8;wv=1;ch=1;sd=0.6;mo=0.5;me=0.6;gu=0.7;gd=0.5;sh=1;ov=rivers:1;v=2:relief,waves`

**Otras ventanas útiles, con el mismo código:** `x=5.078;y=0.172` (meandros en llanura, cerca de la costa: la de la captura de Claudio) · `x=-2.484;y=-2.359` (montaña) ·
`x=-4.172;y=-0.141` (río de 26.000 m³/s en una llanura) · `x=-14.547;y=5.453` (ladera abrupta) · `x=6.124;y=5.809` (boca entre barras) · `x=-12.925;y=-4.706` (barras de arena y lagunas).
Falta elegir una ventana seca para el segundo bioma.

**Ritual de arranque:**
1. `git log --oneline -5` y `git status`.
2. Suite: por el puente si el anfitrión está abierto (no arranca si Unity está en *Play*); si no, por línea de comandos. 415/415. **Esta vez es la primera comprobación de los dos arreglos finales.**
3. Leer el material.
4. La fase de investigación que falta y un prototipo de la clasificación sobre una imagen; después, en **un solo mensaje**, explicar el paso en sencillo y pedir las decisiones.
5. Huellas de las vistas **antes** de tocar el código, con la sonda (proyecto mínimo temporal; método en `../archive/NoiseLab_H2_Startup.md`,
   «Cómo probar sin molestar a Claudio»). No debe llamarse como el de Claudio (`ClaudioBustamante` / `SnakeCave`). Puede quedar una en `AppData/Local/Temp/claude/s/*/scratchpad/u`;
   copiarla con `robocopy /MT`. Añadir a las huellas las vistas de 4,9 y 1,2 km con *Ground* a 0,5.
6. Antes de cada prueba de Claudio, poner su código en `TestCode`, `TestName` y `TestColour` (`NoiseLab.TestMap.cs`) y pegarlo también en el mensaje.
7. Al pedir el informe de *Run all tests*, comprobar que el mando nuevo está encendido en la línea `code:`.
8. Al cerrar, una página nueva con la receta de one-pager (`~/.claude/skills/capturar/onepager.md`, con imágenes y mandos), su fila en `_comun/capturas/wrappeds.md`, y actualizar
   «Relieve de NoiseLab» (https://claude.ai/artifact/M34Fs8P39hH5onmfJxp6wr; fuente en `research/2026-12-13_relieve_noiselab.html`).
