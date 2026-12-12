# Arranque: NoiseLab H1 (ríos con caudal por la lluvia)

Fecha: 2026-12-12. Rama: `main`. Diseño general: `Hydrology_Module_Design.md` §4 (PL-14). Sigue a
PL-16 puntos 1 y 4.

## Objetivo
Ver en NoiseLab por dónde va el agua. H1 se parte en dos (Claudio, 2026-12-12):
- **H1a:** relleno, dirección y caudal en la rejilla del planeta; capas *Rivers* y *Flow*.
- **H1b:** lagos, salares (cuencas sin salida) y cuencas.

## Decisiones (Claudio, 2026-12-12: «vamos con A y tus propuestas»)
| Id | Decisión |
| --- | --- |
| D-H-1 | Escala de la Tierra: un ancho de vista ≈ 1.251 km (`KmPerView`, la de la barra de escala). |
| D-H1-1 | El caudal se calcula en una rejilla fija al planeta; la vista solo añade detalle. Ríos solo con *Planet* y *Biomes*. |
| D-H1-2 | Los lagos sin salida, en H1b. |

## Diseño de H1a (propuesta del agente dentro de esas decisiones)
1. **Rejilla:** 1024 × 512 celdas (32 por vista, ~39 km), este unido al oeste. Una muestra de altura
   por celda, la misma altura que la vista (*Polar sea* incluido).
2. **Lluvia:** el clima de la vista en esa rejilla (siempre con el viento *Sweep*, como el color
   *Biomes* de ×16/×32), con 4 vistas de margen a cada lado para que la costura no se note. Sin el
   término *Aridity*: ese ya es evaporación, y aquí la evaporación va aparte.
3. **Escorrentía:** `r = max(0, lluvia − Evaporation · temperatura)`.
4. **Agua:** el mismo orden de operaciones que `HeightFieldHydrologyOps2D` (Priority-Flood+ε, D8,
   acumulación), en un job de Burst con un montículo binario. La altura entra menos el nivel del mar
   (el paquete supone mar = 0).
5. **Unidades:** escorrentía 1 = 2.000 mm al año (supuesto), así el caudal sale en m³/s.
6. **Dibujo:** cada celda con caudal ≥ *River from* es un nodo, puesto en el punto más bajo de una
   submuestra de 5 × 5 fija al mundo; curvas suaves entre nodos, más anchas con √caudal (ancho
   exagerado: a esta escala un río real es más fino que un píxel).

## Pruebas
- Con `r = 1` y sin unir los bordes: mismo relleno, dirección y caudal que el paquete, celda a celda.
- Burst = C#, y Burst dos veces igual.
- Balance: lo que llueve es lo que sale al mar.
- Mover la vista un cuarto: los mismos ríos en el solape.
- Suite 415/415; `Runtime/` sin tocar.

## Fuera de alcance
Lagos, salares, color *Basins*, erosión (H2), meandros (H3), que los ríos humedezcan el clima (PL-16
punto 6), mundo abierto sin *Planet*.

## Avance (2026-12-12)
- **Código** en `Samples/0.1.0-preview/NoiseLab/NoiseLab.Rivers.cs` (archivo nuevo, `partial`) y los
  enganches en `NoiseLab.cs`: capas *Rivers* y *River flow* (códigos `rivers`, `riverflow`), capa
  superpuesta *Rivers*, pestaña *Climate > Rivers*, colores *Rivers* y *River flow* en las vistas
  grandes, código `rv=<m³/s>,<evaporación>` (solo si no son los valores por defecto, 500 y 0,5). El
  clima de las vistas grandes pasó a una función compartida (`SweepClimate`).
- **Comprobado por línea de comandos (editor sin ventana, PC):**
  - Contra el paquete (`r = 1`): 0 de 524.288 celdas distintas en relleno, dirección y caudal, con
    dos semillas (88775 y 4211) y con *Polar sea*.
  - C# frente a Burst: 0 distintas. Burst dos veces: 0.
  - Balance: pérdida relativa ~1e-8. Vista movida un cuarto: 0 píxeles de río cambian en tres sitios,
    uno sobre la costura (x = 15,5).
  - Lo anterior no cambia: con el código B, *Biomes* ×4 y ×32 y la vista (mapa y humedad) tienen la
    misma huella antes y después.
  - Tiempos con Burst: alturas ~80 ms, clima ~70 ms, agua ~60–90 ms (una vez por mapa); dibujo ~9 ms.
  - Suite 415/415 tras el cambio.
- **Sin comprobar:** los controles en pantalla, arrastrar, y todo en el S22 (pendiente de Claudio).
- **Límites conocidos:**
  - *Demasiada agua en los polos:* a 0 °C en la escala no hay evaporación y la nieve corre como
    lluvia; el río mayor del código B lleva 167.000 m³/s a 72°S. Por decidir (D-H1-3).
  - La primera y la última fila del planeta cuentan como salida (como el borde en el paquete): un río
    puede «desembocar» en el polo.
  - 2.000 mm al año como escorrentía 1 es un supuesto; los m³/s son orientativos.
  - El viento de los ríos es siempre *Sweep*, aunque la vista use *Flow*.
  - Un hoyo se rellena y desagua; los lagos llegan con H1b.

| Id | Pregunta | Recomendación |
| --- | --- | --- |
| D-H1-3 | ¿Que la tierra helada suelte menos agua? | Sí, en H1b: una rampa por temperatura, junto con la evaporación de los lagos. |
