# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice
«continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** por el
arranque nuevo (no se acumula: el historial está en `changelog-ssot.md` y en `planning/archive/`).

Escrito: 2026-12-12, con H1a escrita y a la espera de la prueba de Claudio.

---

Proyecto Islands.PCG — PL-14 H1a (ríos en NoiseLab): recoger la prueba en pantalla y cerrar.

**Material (leer primero):**
- `Documentation~/planning/active/NoiseLab_H1_Startup.md` (decisiones, diseño, avance, límites).
- `Samples/0.1.0-preview/NoiseLab/NoiseLab.Rivers.cs`.

**Verificado (con evidencia, 2026-12-12, editor sin ventana):** paridad con el paquete, Burst = C#,
balance, vista movida un cuarto y vistas antiguas sin cambios; suite 415/415. Detalle en «Avance».

**Sin verificar:** controles en pantalla, arrastre, S22.

**Pendiente para cerrar H1a:**
1. Prueba de Claudio en el editor y en el S22 (*Run all tests*) con el código de abajo.
2. D-H1-3: ¿la tierra helada suelta menos agua? (recomendado, en H1b).
3. Docs de cierre: `changelog-ssot.md`, `CURRENT_STATE.md` si procede, PL-14 en `PCG_Roadmap.md`,
   fila en `NoiseLab_Migration_Matrix.md` (FV1), §4 y §10 de `Hydrology_Module_Design.md`. Commit.

**Después:** H1b (lagos, salares, *Basins*). Foco general: `_comun/foco.md` (ALWTTT hasta el 18-dic;
desde entonces, Carrera).

**Fuera de alcance:** H2–H4, cambios en `Runtime/`.

**Código de prueba:**
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=-0.515;y=0.593;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;ov=rivers:1;v=4:map,rivers,riverflow,moisture`

**Ritual de arranque:**
1. `git status` y `git log --oneline -4`: ver si H1a está commiteada.
2. Suite: por el puente si el anfitrión está abierto; si no, por línea de comandos. 415/415.
3. Pedir a Claudio el resultado de la prueba si no lo ha dado.
