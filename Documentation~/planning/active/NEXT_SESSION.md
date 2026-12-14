# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice
«continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** por el
arranque nuevo (no se acumula: el historial está en `changelog-ssot.md` y en `planning/archive/`).

Escrito: 2026-12-13, con H2c-a (mares encerrados como lagos que tallan su salida) cerrada y subida.

> **Estado al 2026-12-14:** H2c-b (*Sea rise*, `sr=`), HZa (zoom de 313 y 78 km), los bucles que faltaban en Burst
> (`NoiseLab.Jobs.cs`; medidas en `research/2026-12-14_burst_noiselab.md`) y el botón *Play* (`NoiseLab.Play.cs`) tienen el **PASS del editor**
> y la suite en 415/415 (11:43). En commits locales, sin subir.
> **S22:** el informe de las 13:50 **no vale para Burst**: se instaló con *Patch And Run*, que deja `lib_burst_generated.so` fuera del APK, y todo corrió en C#
> («Burst NOT compiled»). Falta repetirlo con *Build And Run*. D-HZ-1 y D-HZ-2 siguen como se recomendó, sin confirmar.
> Pendiente de decidir: en el zoom, el mar de *Biomes* sale blanco porque pinta la anomalía de temperatura; propuesta: los azules del mapa.
> Siguiente: HZb. Al cerrar: changelog, `CURRENT_STATE.md` si toca, «Relieve de NoiseLab» y sustituir este archivo. No reprogramar.

---

Proyecto Islands.PCG — PL-14 H2c-b: el nivel del mar se mueve, en NoiseLab: se talla con un nivel y se mira con otro.

El foco general sigue en `_comun/foco.md` (ALWTTT hasta el 18-dic; desde entonces, Carrera): recordárselo en **una línea**.

**Material (leer primero):**
- `Documentation~/planning/active/Hydrology_Module_Design.md` **§5b**: la fila H2c, «H2c-a» y el caso del Guadalquivir; en §10, D-H2-6, 7, 11, 12, 14, 15 y 16.
- `changelog-ssot.md`, las dos entradas del 2026-12-13 («relief layers…» y «H2c-a»), «H2m» y «H2a».
- `Samples/0.1.0-preview/NoiseLab/`: `NoiseLab.Seas.cs` (entero), `NoiseLab.TestMap.cs`, `NoiseLab.Erosion.cs` (`EnsureBase`, `EnsureErosion`, `KeepAt`,
  `ApplyKeep`), `NoiseLab.Rivers.cs` (`EnsureRivers`, `SeaCell`) y, en `NoiseLab.cs`, `Update`, `Flood`, `Climate`, `OceanKey`, `MakeBigPicture`.

**Verificado (2026-12-13):** H2c-a con la salida tallada (`295e121`) y los ajustes de pantalla (`7c13a3b`), con PASS de Claudio. Informe
del S22 de `295e121`, con *Inland seas* encendido: 0 diferencias en ríos, lagos, erosión y suelo; erosión 1.004 ms, pruebas 6,0 s. Con el
mando apagado, 33 huellas iguales. Suite 415/415 por el puente. Los ajustes los dio Claudio por
buenos a la vista; no hay informe del S22 de `7c13a3b`.
**Comprobado en el código:** `threshold` sigue siendo el único nivel del mar: lo leen el clima, el océano, los ríos, la erosión y el
dibujo. La erosión usa los cortes y el clima del relieve original. `ApplyKeep` no toca lo que está bajo `threshold`.
**Medido (semilla 88775, *Evaporation* 0,5):** el mar encerrado de la prueba pasa de 1,46 millones de km² (*Age* 0,12) a 468.000
(*Age* 0,98, a +0,041 del nivel del mar).
**La pantalla:** *Age* está en *Map > Time*; el mando nuevo del nivel iría ahí y en el panel de las vistas grandes, junto a *Age*.

**Trabajo propuesto:** un mando para el nivel con que se mira, distinto del nivel con que se talló. Subirlo inunda valles (rías);
bajarlo deja cañones hasta la costa nueva y terrazas. A 0, los mismos bits. **Ya decidido:** el mar cambia una vez, al final
(D-H2-11); los cortes siguen con el nivel original (D-H2-12).

**Decisiones que pedir, en un solo mensaje y con recomendación:**
- D-H2-15: ¿la lluvia que talla es la del nivel original y el clima que se ve, el del nivel nuevo? Recomiendo sí (como en H2a).
- D-H2-16: si el mar baja, la tierra que aparece no está tallada. ¿Se prolongan los ríos sobre ella tal cual, o se talla? Recomiendo
  empezar solo por subir el mar (rías) y mirar la bajada después.
- D-H-2 (orden del plan o atajo del Guadalquivir): al cerrar H2c-b.

**Hecho cuando:** con el mando a 0 las huellas son las mismas; Burst = C#; el agua cuadra; una costa con valles se inunda en ría; los
mares encerrados se recalculan con el nivel nuevo; suite en verde; PASS de Claudio en el editor y el S22.

**Fuera de alcance:** H2d, H2l, HZ, H3, H4, H5, relieve en el lecho seco, `Runtime/`. **No rehacer:** H1, H2a, H2b, H2m, H2c-a.

**Código de prueba: el mar encerrado y su salida** (es el `TestCode` actual: la app ya abre con él; ×4 en *Rivers* para ver el lago entero;
*Evaporation* 0,5 rebosa, 0,75 sal, 1 casi seco):
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=-0.3;y=-0.9;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;rv=500,0.5,0.03,1,1;er=0.98,0.7,0.7,0.5,0,1;sh=1;ov=rivers:1;v=2:map,relief`

**Código del ex lago y los corredores verdes** (×4, *Biomes* y *Sediment*; *Inland seas* apagado):
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=2.231;y=-2.608;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;er=0.98,0.7,0.7,0.5,0,1;rv=500,0.5,0.03,1;sh=1;ov=rivers:1;v=2:map,moisture`

**Ritual de arranque:**
1. `git log --oneline -4` y `git status`.
2. Suite: por el puente si el anfitrión está abierto; si no, por línea de comandos. 415/415.
3. Leer el material.
4. En **un solo mensaje**: explicar H2c-b en sencillo y pedir las decisiones, con una medida o imagen si ayuda.
5. Huellas de las vistas **antes** de tocar el código, en un proyecto mínimo temporal (método en `../archive/NoiseLab_H2_Startup.md`,
   «Cómo probar sin molestar a Claudio»).
   Ese proyecto no debe llamarse como el de Claudio (`ClaudioBustamante` / `SnakeCave`): compartiría sus `PlayerPrefs`, donde están sus
   mapas guardados.
6. Antes de cada prueba de Claudio, poner su código en `TestCode` y `TestName` (`NoiseLab.TestMap.cs`), con todos los módulos encendidos,
   y pegarlo también en el mensaje.
7. Al pedir el informe de *Run all tests*, comprobar que el mando nuevo está encendido en la línea `code:`.
8. Al cerrar, actualizar también «Relieve de NoiseLab» (https://claude.ai/artifact/M34Fs8P39hH5onmfJxp6wr; fuente en
   `research/2026-12-13_relieve_noiselab.html`, las imágenes solo en el artefacto).
