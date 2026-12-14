# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice
«continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** por el
arranque nuevo (no se acumula: el historial está en `changelog-ssot.md` y en `planning/archive/`).

Escrito: 2026-12-14, con HZb (*Gullies*, erosión fina en el zoom) hecha.

---

Proyecto Islands.PCG — PL-14 H4: deltas en NoiseLab.

El foco general sigue en `_comun/foco.md` (ALWTTT hasta el 18-dic; desde entonces, Carrera): recordárselo en **una línea**.

**Primero, lo que quedó por mirar de HZb** (una pregunta corta, antes de H4). Claudio dio el PASS a la primera versión (editor y S22). Después se corrigió el
cauce de los ríos grandes y se añadieron las flechas y el color inicial. Eso está medido, pero él no lo ha visto. Preguntar por: el peine de rayitas
junto a los ríos grandes (ya no debe salir), las flechas en la vista y en las imágenes, *Relief* como color inicial y el informe del S22 con la última versión.

**Material (leer primero):**
- `Documentation~/planning/active/Hydrology_Module_Design.md` **§7** entera, §5c (HZb) y §7b; en §10, D-H4-1 y D-H4-2.
- `changelog-ssot.md`, la entrada de HZb.
- `Samples/0.1.0-preview/NoiseLab/`: `NoiseLab.Gullies.cs` y `NoiseLab.GulliesJob.cs` (baldosas, caché, `CutFine`), `NoiseLab.Erosion.cs` (`Settle`,
  `Spread`, `totals[1]`: lo que se va al mar) y `NoiseLab.Rise.cs` (dos niveles del mar).

**Verificado (2026-12-14):** suite 415/415 (17:21). *Gullies* a 0, 175 vistas idénticas; encendido, la vista, ×4, ×16 y ×32 idénticas. C# = Burst. Tolerancia
(media 0,005, máximo 0,03) cumplida a 1 en las ventanas peores: 0,00494 y 0,0231. PC: 9 baldosas en ~490 ms; S22, primera versión, 665 ms.
Commit `2319277` y el de cierre. **Sin subir a GitHub** (pedir OK).
**Sin verificar:** la última versión en el S22; el coste de DeltaRCM en Burst; los umbrales de erosión de DeltaRCM (§7, sin leer en su código).

**Trabajo propuesto:** decidir si se empieza por H4a (rejilla del planeta: el 96–99 % del sedimento que hoy se pierde en el mar se posa frente a la
desembocadura y la costa avanza) o por H4b (zoom: canales y lóbulos con DeltaRCM mínimo sobre las baldosas de HZb). Recomiendo H4a primero: da la
masa y el sitio del delta que H4b dibuja. Ojo: toda la erosión está hecha para que la costa **no** se mueva (D-H2-6); H4a reabre eso.

**Decisiones que pedir, en un solo mensaje, explicadas en sencillo y con una imagen o medida** (un prototipo fuera de Unity con datos reales funcionó muy bien en HZb):
- D-H4-1: versión mínima de DeltaRCM (recomendado).
- Nuevas: ¿H4a antes que H4b?; ¿puede la costa avanzar y cuánto?; ¿cuándo hay delta y cuándo costa lisa (el cociente R de §7), si las olas aún no existen?

**Hecho cuando:** con el mando a 0, los mismos bits; lo arrancado = lo posado en tierra + en el delta + en mar abierto; la costa solo avanza en desembocaduras;
el océano y el clima leen la costa nueva; mover la ventana no cambia nada; Burst = C#; PASS en el editor y el S22.

**Fuera de alcance:** H5, H2d, H3, bajar el mar, nutrientes (D-H4-2), `Runtime/`. **No rehacer:** H1, H2, HZa, HZb, el repaso de Burst.

**Mejora pequeña, si sobra tiempo:** ~190 ms de los 490 de *Gullies* son leer los datos de cada baldosa en el hilo principal, copiando cada vez la rejilla del planeta.

**Reglas aprendidas:**
- **Elegir las ventanas de prueba por ser las peores del planeta** (más pendiente, ríos más hundidos) y con el mando a 1, no a ojo: así se escapó un fallo en HZb.
- Fórmulas nuevas en `double`, con redondeo al guardar: el C# del editor (Mono) no redondea como Burst ni como el móvil.
- Un trabajo de Burst por solución, no uno por pasada. En IMGUI, los cambios de valor, en el evento `Layout`.
- **S22 con *Build And Run*, nunca *Patch And Run*:** *Patch* deja Burst fuera del APK. El informe debe decir «(Burst)».

**Código de prueba** (es el `TestCode` actual: la app ya abre con él):
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=-1.207;y=0.169;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;rv=500,0.5,0.03,1,1;er=0.98,0.7,0.7,0.5,0,0.5;sr=0.03;gu=0.7;sh=1;ov=rivers:1;v=2:map,relief`

**Código de la bahía con el mar dentro** (buen sitio para un delta, con *Sea rise* a 0,15):
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=-1.207;y=0.169;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;rv=500,0.5,0.03,1,1;er=0.98,0.7,0.7,0.5,0,0.5;sr=0.15;gu=0.7;sh=1;ov=rivers:1;v=2:map,relief`

**Ritual de arranque:**
1. `git log --oneline -5` y `git status`.
2. Suite: por el puente si el anfitrión está abierto (no arranca si Unity está en *Play*); si no, por línea de comandos. 415/415.
3. Leer el material.
4. En **un solo mensaje**: lo que quedó por mirar de HZb, explicar H4 en sencillo y pedir las decisiones.
5. Huellas de las vistas **antes** de tocar el código, en un proyecto mínimo temporal (método en `../archive/NoiseLab_H2_Startup.md`,
   «Cómo probar sin molestar a Claudio»). No debe llamarse como el de Claudio (`ClaudioBustamante` / `SnakeCave`): compartiría sus `PlayerPrefs`.
   Puede quedar uno de una sesión anterior en `AppData/Local/Temp/claude/s/*/scratchpad/u`; copiarlo con `robocopy /MT` (con `cp` tarda minutos).
6. Antes de cada prueba de Claudio, poner su código en `TestCode`, `TestName` y `TestColour` (`NoiseLab.TestMap.cs`), con todos los módulos encendidos,
   y pegarlo también en el mensaje.
7. Al pedir el informe de *Run all tests*, comprobar que el mando nuevo está encendido en la línea `code:`.
8. Al cerrar, actualizar también «Relieve de NoiseLab» (https://claude.ai/artifact/M34Fs8P39hH5onmfJxp6wr; fuente en
   `research/2026-12-13_relieve_noiselab.html`, las imágenes solo en el artefacto).
