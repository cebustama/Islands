# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice
«continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** por el
arranque nuevo (no se acumula: el historial está en `changelog-ssot.md` y en `planning/archive/`).

Escrito: 2026-12-15, con H4a (*Deltas*) y H5a (*Waves*) hechas y con PASS.

---

Proyecto Islands.PCG — PL-14 H4b: los canales del delta en el zoom de NoiseLab (DeltaRCM mínimo).

El foco general sigue en `_comun/foco.md` (ALWTTT hasta el 18-dic; desde entonces, Carrera): recordárselo en **una línea**.

**Material (leer primero):**
- `Documentation~/planning/active/Hydrology_Module_Design.md` **§7** entera (reglas de DeltaRCM, H4a y su arreglo), §5c (HZb) y §7b (H5a).
- `changelog-ssot.md`, las entradas de H4a/H5a y de HZb.
- `Samples/0.1.0-preview/NoiseLab/`: `NoiseLab.Deltas.cs` (`deltaTop`, `deltaMouths`, `deltaMouthSea`, `deltaLoad`, `deltaLeft`), `NoiseLab.Waves.cs`
  (`waveShare`, `waveSwept`, `WaveField`), `NoiseLab.Gullies.cs` y `NoiseLab.GulliesJob.cs` (baldosas de 156 km fijas al mundo, caché, `CutFine`).
- Página para Claudio: «Deltas y oleaje en NoiseLab» (https://claude.ai/artifact/Kiwi3m2Yc2dEbeusth2RMe).

**Verificado (2026-12-15):** suite 415/415 (11:07). 207 imágenes de referencia idénticas byte a byte. C# = Burst en deltas y olas; planeta girado, 0.
PASS de Claudio en el editor y el S22 (informes de 10:10, 11:15 y 11:18). Arreglo de la celda al nivel del mar (`LandHeight`) confirmado en el S22.
Commit de cierre de H4a/H5a (local; **sin subir** hasta que Claudio dé el OK).
**Sin verificar:** las 19 Gt/año de sedimento de los ríos de la Tierra; vientos, 600/6.000 km y periodo `6·√H` (elegidos); el coste de DeltaRCM en Burst;
los umbrales de erosión de DeltaRCM (no leídos en su código).

**Trabajo propuesto:** H4b. En las imágenes cercanas (313 y 78 km), donde H4a dejó un delta, dibujar sus canales y lóbulos con una versión mínima de
DeltaRCM (D-H4-1, aceptada): paquetes de agua que eligen vecino por profundidad y dirección, y sedimento que se posa donde la corriente se frena.
La masa y el sitio vienen de H4a; la forma (más ramificado o más liso) puede venir de R (H5a).

**Decisiones que pedir, en un solo mensaje, explicadas en sencillo y con una imagen o medida** (un prototipo fuera de Unity con datos reales funcionó muy bien):
- ¿En qué imágenes (313 km, 78 km o las dos) y con qué celda (las 0,61 km de HZb u otra más fina)?
- ¿Cuántos pasos y paquetes caben en el presupuesto (medir antes: en Burst, un hilo por delta)?
- ¿R de H5a cambia la forma (pocos canales y costa lisa si ganan las olas) o solo el tamaño?
- ¿Un mando nuevo, o lo enciende *Deltas*?

**Hecho cuando:** con el mando a 0, los mismos bits; el delta del zoom ocupa lo que dice H4a en la rejilla (dentro de una tolerancia acordada antes);
mover la ventana no cambia nada (baldosas fijas al mundo); Burst = C#; coste medido en el PC y el S22; PASS en el editor y el S22.

**Fuera de alcance:** H5b (playas y flechas con `waveSwept`), H5c, mareas, H2d, H3, nutrientes (D-H4-2), `Runtime/`.
**No rehacer:** H1, H2, HZa, HZb, H4a, H5a, el repaso de Burst.

**Reglas aprendidas:**
- **Probar en el S22 los valores raros que use Claudio, no solo el mapa de prueba:** el móvil redondea distinto y cae en casos que el PC no toca
  (así salió la celda al nivel del mar). Si un informe del S22 se aparta del PC, reproducirlo con su código exacto en la sonda y, si no sale, añadir
  un diagnóstico a *Run all tests*.
- Las pruebas de Claudio se sacan del S22 con adb (memoria `adb-movil`); comprobar que la línea `code:` es la pedida.
- Elegir las ventanas de prueba por ser las peores del planeta y con el mando a 1, no a ojo.
- Fórmulas nuevas en `double`, con redondeo al guardar. Un trabajo de Burst por solución. En IMGUI, los cambios de valor, en el evento `Layout`.
- **S22 con *Build And Run*, nunca *Patch And Run*.** El informe debe decir «(Burst)».
- La sonda (`scratchpad/u`): si falla con `Unity.Mathematics` no encontrado, la limpieza del temporal vació `Library/PackageCache`: borrar `u/Library`
  entera (3 min de importación). `run.sh` necesita la ruta **absoluta** de la carpeta de trabajos.

**Código de prueba** (es el `TestCode` actual: la app ya abre con él):
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=-12.4;y=-4.8;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;rv=500,0.5,0.03,1,1;er=0.98,0.7,0.7,0.5,0,0.5;sr=0.03;dl=0.8;wv=1;gu=0.7;sh=1;ov=rivers:1;v=2:relief,waves`

**El golfo que rellenan los deltas** (buen sitio para H4b; imagen grande a ×1,5 de la página de deltas):
`x=-12.7;y=-4.95` con el mismo código.

**Ritual de arranque:**
1. `git log --oneline -5` y `git status`.
2. Suite: por el puente si el anfitrión está abierto (no arranca si Unity está en *Play*); si no, por línea de comandos. 415/415.
3. Leer el material.
4. En **un solo mensaje**: explicar H4b en sencillo y pedir las decisiones.
5. Huellas de las vistas **antes** de tocar el código, con la sonda (proyecto mínimo temporal; método en `../archive/NoiseLab_H2_Startup.md`,
   «Cómo probar sin molestar a Claudio»). No debe llamarse como el de Claudio (`ClaudioBustamante` / `SnakeCave`): compartiría sus `PlayerPrefs`.
   Puede quedar una de una sesión anterior en `AppData/Local/Temp/claude/s/*/scratchpad/u`; copiarla con `robocopy /MT`.
6. Antes de cada prueba de Claudio, poner su código en `TestCode`, `TestName` y `TestColour` (`NoiseLab.TestMap.cs`) y pegarlo también en el mensaje.
7. Al pedir el informe de *Run all tests*, comprobar que el mando nuevo está encendido en la línea `code:`.
8. Al cerrar, actualizar también «Relieve de NoiseLab» (https://claude.ai/artifact/M34Fs8P39hH5onmfJxp6wr; fuente en
   `research/2026-12-13_relieve_noiselab.html`) y, si cambia, «Deltas y oleaje en NoiseLab».
