# Arranque: NoiseLab H1 (ríos con caudal por la lluvia)

**Cerrada el 2026-12-12** (H1a y H1b, editor y S22). Ver `changelog-ssot.md`. Sigue H2, la erosión con edad.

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
- **Editor, en pantalla:** PASS de Claudio (2026-12-12). **S22:** con H1b.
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
| D-H1-3 ✔ 2026-12-12 | ¿Que la tierra helada suelte menos agua? | Sí, en H1b: rampa lineal de 0 (temperatura 0) a todo (0,25, la fila fría de `BiomeTable`). |

# H1b: lagos, salares y cuencas (2026-12-12)

Claudio: «sigamos de una con H1b con tus recomendaciones».

## Diseño
- **Qué es un lago:** un hoyo de los que rellena H1a (un grupo conexo de celdas levantadas) de al menos
  *Lake depth* (0,03 en unidades de altura). Los menos hondos se dan por rellenos de sedimento: la
  rejilla toma una muestra cada ~39 km y muchos hoyos pequeños son ruido de muestreo.
- **Balance** (`RiverLakesJob`, tras `RiverFlowJob`): cada celda de lago pierde
  `2 · Evaporation · temperatura − lluvia`. Si entra más de lo que pierde lleno, rebosa (*abierto*).
  Si no, las celdas más bajas se inundan una a una hasta gastar lo que entra (*cerrado*): nada sale,
  y sus ríos no llegan al mar.
- **Sal:** hasta donde llegaría el agua con el triple de aporte (supuesto).
- **Orilla:** el nivel sale de la rejilla; el borde, de la altura fina de la vista.
- **Vistas ×16 y ×32:** solo los lagos grandes, con la forma de la rejilla.
- **Cuencas** (*Basins*): verdes y azules llegan al mar; naranjas y rosas acaban en un lago cerrado.
- **Código:** `rv=<m³/s>,<evaporación>,<hondura>`. Capa `basins`.

**Por qué el balance se hace en el orden del agua.** Cada lago se resuelve cuando ya ha llegado todo
lo que entra en él; si se hiciera en otro orden, un lago río abajo no sabría que el de arriba se
quedó con el agua.

## Avance
- **Comprobado (editor sin ventana, PC), en tres sitios con tres semillas:** C# frente a Burst 0 de
  524.288; Burst dos veces 0; paridad con el paquete (sin lagos) 0; lo que llueve = mar + evaporado en
  lagos (~1e-8); vista movida un cuarto, 0 píxeles de río. Vistas antiguas, misma huella. Suite
  415/415 (en un proyecto temporal con el mismo paquete).
- **Coste:** ~15 ms más con Burst.
- **Cifras** (semillas 88775, 4211, 12): 5, 18 y 28 % de la tierra no desagua en el mar; el río mayor
  baja de 167.000 a 76.000 m³/s en la primera, por la tierra helada.
- **Editor, en pantalla:** PASS de Claudio (2026-12-12).
- **S22:** PASS (*Run all tests*, semilla 12): todas las pruebas de ríos a 0 y las mismas cifras que el
  PC; alturas 74 ms, clima 100, agua 46, lagos 7. Cubre también H1a.
- **Controles de vista (pedido de Claudio, 2026-12-12):** ×4, ×16 y ×32 salen de *Climate > Ocean* y
  pasan a *Map > View*. Dentro de la vista grande, escala con flechas (×1, ×4, ×16, ×32) y *Colour* con
  flechas; en los colores del agua, sus perillas van primero. Compila y las vistas antiguas dan la
  misma huella; **falta verlo en pantalla**.
- **Wrapped de la fase:** «La lluvia busca el mar», https://claude.ai/artifact/VG9PQxDnsuBdVViHwYazg3
  (fuente: `../../research/2026-12-12_hidrologia_wrapped.html`).
- **Visto al prepararlo:** un charco interior bajo el nivel del mar cuenta como mar; el río que cruza
  el desierto en el código 1 acaba en uno, no en la costa.
- **Límites conocidos:** los lagos no humedecen ni templan el clima; algún borde recto donde el
  relieve fino deja un hueco que la rejilla no ve; la prueba de mover la vista cuenta píxeles de río,
  no de lago.
