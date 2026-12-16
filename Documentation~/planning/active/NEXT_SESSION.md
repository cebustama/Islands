# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice
«continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** por el
arranque nuevo (no se acumula: el historial está en `changelog-ssot.md` y en `planning/archive/`).

Escrito: 2026-12-16, con H4b (*Channels*) hecha y con PASS.

---

Proyecto Islands.PCG — PL-14 H5b: playas, flechas de arena y lagunas en el zoom de NoiseLab.

El foco general sigue en `_comun/foco.md` (ALWTTT hasta el 18-dic; desde entonces, Carrera): recordárselo en **una línea**.

**Material (leer primero):**
- `Documentation~/planning/active/Hydrology_Module_Design.md` **§7b** entera (modelo de Ashton y Murray, H5a), §7 (H4b) y §5c (HZb y la propuesta HZc).
- `changelog-ssot.md`, las entradas de H4b y de H4a/H5a.
- `research/2026-12-15-delta-simulation-state-of-the-art.md`: RAFEM (Ratliff et al. 2021, MIT) une un río con el modelo de costa CEM.
- `Samples/0.1.0-preview/NoiseLab/`: `NoiseLab.Waves.cs` (`waveSwept`, la arena que se llevan las olas, hoy perdida; `carried`, la que cabe por cada costa;
  energía en 16 direcciones), `NoiseLab.Channels.cs` y `NoiseLab.ChannelsJob.cs` (una red por delta, celdas de 4,9 km fijas al mundo, `AddChannels` pone la costa
  nueva en las alturas, área conservada con un solo número), `NoiseLab.Gullies.cs` (baldosas de 156 km; `FineKey` debe incluir lo que mueva la costa).
- Páginas para Claudio: «Los brazos del delta» (https://claude.ai/artifact/78SdHHviF3zq2AVWssZwS5) y «Deltas y oleaje en NoiseLab»
  (https://claude.ai/artifact/Kiwi3m2Yc2dEbeusth2RMe).

**Verificado (2026-12-16):** suite 415/415 (2026-12-16, open editor). PASS de Claudio en el editor (09:36) y el S22 (09:52), 0 diferencias entre C# y Burst.
Con *Channels* 0, 207 imágenes de referencia idénticas.
**Sin verificar:** las 19 Gt/año de sedimento de los ríos de la Tierra; vientos, 600/6.000 km y periodo `6·√H` (elegidos); el 50 % de oleaje que deja los mínimos brazos
(elegido); la causa del tramo recto de algún lóbulo; el modelo de Ashton y Murray no se ha ejecutado aún aquí.

**Trabajo propuesto:** H5b. Las olas empujan la arena a lo largo de la costa: playas, puntas que crecen hasta ser flechas, barras y lagunas detrás (Doñana). La arena sale de
`waveSwept`; la dirección y la fuerza, de H5a.
1. **Primero, mirar qué hay** (Claudio lo pidió en H4b y cambió el método): código abierto de CEM y parecidos, con licencia, y modelos por líneas de costa en lugar de rejilla.
2. **Prototipo fuera de Unity** con costas reales de NoiseLab (la sonda las vuelca), con imagen, antes de pedir decisiones.

**Lo difícil:** la arena viaja lejos y la ventana no puede cambiar el resultado. Opciones a comparar: una solución por tramo de costa entre dos cabos o bocas, guardada
como las redes de H4b; o resolver en celdas de 4,9 km para todo el planeta una vez y dar solo el detalle en el zoom.

**Decisiones que pedir, en un solo mensaje, en sencillo y con una imagen o medida:**
- ¿Qué formas entran en la primera versión? (Propuesta: playas y flechas; lagunas, las que salgan solas.)
- ¿Celda y escala: 4,9 km como H4b, o más fina? La flecha de Doñana mide ~30 km.
- ¿Mando propio (*Sand*) además de *Wave spread*, o lo enciende *Waves*?
- D-HZ-8: ¿más detalle a 78 km? Claudio preguntó por qué el verde se ve plano (§5c, HZc). Enseñarle un sombreado más fuerte, que es barato.

**Hecho cuando:** con el mando a 0, los mismos bits; la arena se conserva; una costa recta con olas de frente se queda recta; mover la ventana no cambia nada;
Burst = C#; tolerancia de movimiento de la costa acordada antes; coste medido en el PC y el S22; PASS en el editor y el S22.

**Fuera de alcance:** H5c, mareas, H2d, H3, nutrientes (D-H4-2), `Runtime/`.
**No rehacer:** H1, H2, HZa, HZb, H4a, H4b, H5a, el repaso de Burst.
**Después:** con H5b acaba el atajo del Guadalquivir. Quedan H2d (cordilleras con las placas) y H3 (meandros); el agente recomienda H3 antes, porque el algoritmo ya funciona en
la web y serviría para los brazos de H4b. Sin decidir.

**Reglas aprendidas:**
- **Probar en el S22 los valores raros que use Claudio, no solo el mapa de prueba:** el móvil redondea distinto. Si un informe del S22 se aparta del PC, reproducirlo con su código
  exacto en la sonda.
- Los informes del S22 se sacan con adb (memoria `adb-movil`); comprobar que la línea `code:` es la pedida.
- Mirar las costas en ventanas vecinas, no solo en una: lo que corta el borde de la imagen engaña. Y probar la causa de un defecto antes de darla por buena.
- Decir qué hace un mando con números de 0 a 1, no solo en los extremos: *Channels* salta entre 0 y 0,02.
- Elegir las ventanas de prueba por ser las peores del planeta y con el mando a 1, no a ojo.
- Fórmulas nuevas en `double`, con redondeo al guardar. Un trabajo de Burst por solución. En IMGUI, los cambios de valor, en el evento `Layout`.
- **S22 con *Build And Run*, nunca *Patch And Run*.** El informe debe decir «(Burst)».
- La sonda (`scratchpad/u`): si falla con `Unity.Mathematics` no encontrado, la limpieza del temporal vació `Library/PackageCache`: borrar `u/Library`
  entera (3 min de importación). `run.sh` necesita la ruta **absoluta** de la carpeta de trabajos. Código: `research/2026-12-15-delta-prototype/ClaudeNoiseLabProbe.cs.txt`.

**Código de prueba** (es el `TestCode` actual: la app ya abre con él):
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=-10.922;y=-6.5;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;rv=500,0.5,0.03,1,1;er=0.98,0.7,0.7,0.5,0,0.5;sr=0.03;dl=0.8;wv=1;ch=1;gu=0.7;sh=1;ov=rivers:1;v=2:relief,waves`

**Otras ventanas útiles, con el mismo código:** `x=-12.7;y=-4.95` (el golfo que rellenan los deltas) y `wv=3` (la costa retrocede mucho y queda arena que repartir).

**Ritual de arranque:**
1. `git log --oneline -5` y `git status`.
2. Suite: por el puente si el anfitrión está abierto (no arranca si Unity está en *Play*); si no, por línea de comandos. 415/415.
3. Leer el material.
4. Investigación corta y prototipo; después, en **un solo mensaje**, explicar H5b en sencillo y pedir las decisiones.
5. Huellas de las vistas **antes** de tocar el código, con la sonda (proyecto mínimo temporal; método en `../archive/NoiseLab_H2_Startup.md`,
   «Cómo probar sin molestar a Claudio»). No debe llamarse como el de Claudio (`ClaudioBustamante` / `SnakeCave`): compartiría sus `PlayerPrefs`.
   Puede quedar una de una sesión anterior en `AppData/Local/Temp/claude/s/*/scratchpad/u`; copiarla con `robocopy /MT`.
6. Antes de cada prueba de Claudio, poner su código en `TestCode`, `TestName` y `TestColour` (`NoiseLab.TestMap.cs`) y pegarlo también en el mensaje.
7. Al pedir el informe de *Run all tests*, comprobar que el mando nuevo está encendido en la línea `code:`.
8. Al cerrar, una página nueva con la receta de one-pager (`~/.claude/skills/capturar/onepager.md`, con imágenes y mandos como «Los brazos del delta»), su fila en
   `_comun/capturas/wrappeds.md`, y actualizar «Relieve de NoiseLab» (https://claude.ai/artifact/M34Fs8P39hH5onmfJxp6wr; fuente en
   `research/2026-12-13_relieve_noiselab.html`).
