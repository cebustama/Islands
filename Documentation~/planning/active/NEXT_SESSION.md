# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice
«continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** por el
arranque nuevo (no se acumula: el historial está en `changelog-ssot.md` y en `planning/archive/`).

Escrito: 2026-12-14, con H2c-b (el mar sube), HZa (zoom), el repaso de Burst y el botón *play* cerrados.

---

Proyecto Islands.PCG — PL-14 HZb: erosión fina en el zoom de NoiseLab, guiada por los ríos grandes.

El foco general sigue en `_comun/foco.md` (ALWTTT hasta el 18-dic; desde entonces, Carrera): recordárselo en **una línea**.

**Material (leer primero):**
- `Documentation~/planning/active/Hydrology_Module_Design.md` **§5c** entera; en §10, D-HZ-1 a D-HZ-6; y la fila H2e de §5b.
- `changelog-ssot.md`, la entrada del 2026-12-14; `research/2026-12-14_burst_noiselab.md` (qué cuesta cada cosa).
- `research/2026-12-12-erosion-state-of-the-art.md`, lo de Schott 2024 y el filtro de surcos de Johansen 2026.
- `Samples/0.1.0-preview/NoiseLab/`: `NoiseLab.Zoom.cs` y `NoiseLab.Jobs.cs` (enteros), `NoiseLab.Erosion.cs` (`ErosionJob`, `ErodeHeights`),
  `NoiseLab.Rivers.cs` (`DrawRivers`, `ReadPlanet`) y, en `NoiseLab.cs`, `MakeBigPicture`.

**Verificado (2026-12-14):** suite 415/415 (14:00). PASS de Claudio en el editor y el S22 (informe de las 14:15, con Burst): 0 diferencias en ríos,
lagos, erosión, suelo, viento y océano; zoom, 0 de 4.096 puntos cambian entre tierra y mar. Zoom de 313 km: 60 ms en el PC, 30 ms en el S22.
Erosión entera: 1.202 y 960 ms. Commits `3fa4499`, `13fbfb2`, `1cb47fd` y el de cierre. **Subida a GitHub:** mirar `git status` (al escribir esto, pendiente del OK).
**Comprobado en el código:** el zoom lee del planeta las alturas, la roca que queda, el sedimento, el clima, los lagos y los ríos. El ruido más fino de la
altura mide decenas de km: a 78 km todo es liso, así que tallar sin añadir relieve fino daría poco.

**Trabajo propuesto:** al acercarse, unos pocos pasos de erosión en una rejilla fina, con el agua que entra por el borde puesta por la rejilla del
planeta. Deben salir valles secundarios y barrancos que desaguan en los ríos que ya se ven de lejos. Con su mando a 0, los mismos bits.

**Decisiones que pedir, en un solo mensaje, explicadas en sencillo y con una imagen o medida:**
- D-HZ-3: ¿la erosión fina puede mover los ríos grandes? Recomiendo no: cauce y altura los pone el planeta.
- D-HZ-4: ¿de dónde sale el relieve fino? Recomiendo una capa de ruido nueva, fija al mundo, más fuerte con pendiente y roca dura.
- D-HZ-5: ¿cómo se evita que dependa de la ventana? Recomiendo baldosas fijas al mundo, con margen y guardadas en caché.
- D-HZ-6: ¿en qué escalas? Recomiendo primero 313 km.

**Hecho cuando:** con el mando a 0 las imágenes son las mismas; promediar la ventana da la vista dentro de una tolerancia fijada antes; los ríos
grandes entran y salen por el mismo sitio; mover la ventana no cambia lo que se solapa; Burst = C#; tiempo medido en el S22; PASS en el editor y el S22.

**Fuera de alcance:** H2d, H2l, H3, H4, H5, bajar el mar, repartir entre hilos la erosión del planeta, `Runtime/`. **No rehacer:** H1, H2, HZa, el repaso de Burst.

**Reglas aprendidas:**
- Fórmulas nuevas en `double`, con redondeo al guardar: el C# del editor (Mono) no redondea como Burst ni como el móvil.
- Un trabajo de Burst por solución, no uno por pasada. En IMGUI, los cambios de valor, en el evento `Layout`.
- **S22 con *Build And Run*, nunca *Patch And Run*:** *Patch* deja Burst fuera del APK. El informe debe decir «(Burst)».

**Código de prueba** (es el `TestCode` actual: la app ya abre con él):
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=-0.3;y=-0.9;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;rv=500,0.5,0.03,1,1;er=0.98,0.7,0.7,0.5,0,0.5;sr=0.03;sh=1;ov=rivers:1;v=2:map,relief`

**Código de la bahía** (*Open 313 km*; con *Sea rise* a 0 es un valle con río; buen sitio para HZb):
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=-1.207;y=0.169;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;rv=500,0.5,0.03,1,1;er=0.98,0.7,0.7,0.5,0,0.5;sr=0.15;sh=1;ov=rivers:1;v=2:map,relief`

**Ritual de arranque:**
1. `git log --oneline -5` y `git status`.
2. Suite: por el puente si el anfitrión está abierto (no arranca si Unity está en *Play*); si no, por línea de comandos. 415/415.
3. Leer el material.
4. En **un solo mensaje**: explicar HZb en sencillo y pedir las decisiones.
5. Huellas de las vistas **antes** de tocar el código, en un proyecto mínimo temporal (método en `../archive/NoiseLab_H2_Startup.md`,
   «Cómo probar sin molestar a Claudio»). No debe llamarse como el de Claudio (`ClaudioBustamante` / `SnakeCave`): compartiría sus `PlayerPrefs`.
6. Antes de cada prueba de Claudio, poner su código en `TestCode` y `TestName` (`NoiseLab.TestMap.cs`), con todos los módulos encendidos,
   y pegarlo también en el mensaje.
7. Al pedir el informe de *Run all tests*, comprobar que el mando nuevo está encendido en la línea `code:`.
8. Al cerrar, actualizar también «Relieve de NoiseLab» (https://claude.ai/artifact/M34Fs8P39hH5onmfJxp6wr; fuente en
   `research/2026-12-13_relieve_noiselab.html`, las imágenes solo en el artefacto).
