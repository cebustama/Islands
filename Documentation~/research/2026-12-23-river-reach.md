# El río que reacciona: gargantas, rápidos, pozas, islas y estaciones (PL-14, R1 a R4)

Fecha: 2026-12-23. **Investigación con prototipo; R1 y R2 programadas el mismo día (§9).** Diseño: [`Hydrology_Module_Design.md`](../planning/active/Hydrology_Module_Design.md) §7d. Origen: la captura del río Congo ([`2026-12-capturas.md`](2026-12-capturas.md)). Página con el río para mover y tres decisiones: «El río que reacciona», https://claude.ai/artifact/DtrGenEQCscbduxYvfdYAv (fuente: [`2026-12-23_rio-que-reacciona/`](2026-12-23_rio-que-reacciona/)). Guiones y sonda: [`2026-12-23-river-reach/`](2026-12-23-river-reach/).

**Estado:** aceptada por Claudio (2026-12-23): regla B, rápidos y pozas en la misma tanda, paredes más adelante. Arranque: [`ARRANQUE_rios.md`](../planning/active/ARRANQUE_rios.md).

## 1. Lo que hay en el planeta (medido hoy, semillas 88775, 5 y 2026)

Sonda por línea de comandos (`ClaudeRiverProbe.cs.txt`) y `slopes.py`. Celdas de 39,1 km; unos 14.000 tramos de río de 100 m³/s o más por semilla, unos 650.000 km.

- Pendiente: mediana 0,0013–0,0014; la mitad central, 0,0005–0,003. Desde 10.000 m³/s, mediana 0,00012–0,00035 (Bajo Congo: 270 m en 350 km, 0,0008).
- Ajuste: S ≈ 0,009–0,011 · Q^(−0,35 a −0,39). La mediana queda en 1,4 veces ese ajuste, de ahí S_ref = 0,013·Q^(−0,35).
- De un tramo al siguiente la pendiente cambia más de 3 veces en el 24 %.
- **Trampa:** el 5 % más llano baja 0,88 m en una celda: es el paso del relleno de hondonadas, no una pendiente. Todo cociente S/S_ref lleva tope (0,1 a 10).
- La cuadrícula no distingue nada más corto que 39 km, y la ventana del interior del río mira unos 5 km. Una garganta tiene que salir de una regla dentro del tramo.

## 2. Hondura al estrechar: 1/c, no c^(−2/3)

c = ancho real / 5√Q. Hondura contra 0,27·Q^(3/8):

| Sección | c | Medida | c^(−2/3) | 1/c | Resto con 1/c |
| --- | --- | --- | --- | --- | --- |
| Gran Cañón (1.373 m³/s) | 0,36 | 3,01 | 1,97 | 2,77 | 1,09 |
| Bulu, punto 5 | 0,40 | 3,16 | 1,83 | 2,47 | 1,28 |
| Cañón Black, Fraser (1.620 m³/s) | 0,41 | 4,52 | 1,80 | 2,42 | 1,86 |
| Bulu, punto 7 | 0,46 | 4,58 | 1,67 | 2,16 | 2,12 |
| Pioka | 1,52 | 5,39 | 0,76 | 0,66 | 8,2 |
| Luozi | 2,31 | 0,87 | 0,57 | 0,43 | 2,0 |

La regla de la captura (−2/3, Chézy con pendiente constante) se queda corta. Con 1/c, la velocidad media no cambia y Q = w·h·u se cumple solo. Las dos secciones anchas no las explica ninguna; por eso c no pasa de 1,2. Son seis secciones, no una ley.

## 3. Tres maneras (`narrows.py`)

| | Regla | En el planeta | Coste |
| --- | --- | --- | --- |
| A. Suave | c = (1,12 − 0,25·dureza)·(S/S_ref)^(−3/16), entre 0,3 y 1,2 | 5–95 %: 0,67–1,2; mediana 1; nunca bajo 0,5 | Por punto del curso, en `BedOf` |
| **B. Suave y con gargantas (recomendada)** | A × una garganta de 12 anchos por cada 60, si un sorteo con la sal del tramo lo da; más probable con pendiente y dureza | Garganta en el 2,6 % del recorrido; 24 por 1.000 km en total y 8–9 en ríos de 1.000 m³/s o más; c ahí, 0,3–0,57 | Igual, más un sorteo |
| C. Manning (Veloren) | h = (n·Q/(w√S))^(3/5) | 0,5 a 5,5 veces la hondura de hoy; lo más hondo, donde casi no hay pendiente | Raíz quinta, que no sale de √ |

- **Por qué no la C** (pregunta de Claudio). A igual pendiente ahonda c^(−3/5): en las cuatro gargantas medidas da 1,6–1,8 veces la hondura de hoy, y se midieron 3,0–4,6. Además h ∝ S^(−3/10): ahonda lo casi plano, que en la cuadrícula es a menudo relleno, y no pone gargantas dentro del tramo. A su favor: la velocidad lee la pendiente; en la B eso lo hacen los rápidos. La raíz quinta es un estorbo menor.
- El exponente −3/16 es de Finnegan 2005; sale de cuatro √ seguidas y un producto. La dureza (el ruido de *Rock*), la probabilidad y los topes son nuestros.
- *Narrows* mezcla: c_final = 1 + N·(c − 1). Con N = 0 no se llama y los bits son los de hoy.
- **Coste esperado, sin medir:** menos de 1 ms por imagen. Hoy el interior del río cuesta 3–7 ms en el PC y 5–15 en el S22. Un `NativeArray` más por punto (c) y otro para la poza y el rápido; se guardan con el tramo (`bedQ`…), y la clave gana el mando.

## 4. Rápido, poza y contracorriente

- **La garganta sola no acelera.** La mitad de la caída en el 9 % del largo (Leopold 1969): pendiente local 5,5·S en el rápido y 0,55·S en el resto. Velocidad = min(2,2·u; 0,7·√(g·h)).
- **Poza:** largo, unos 5 anchos; hondura × 1,65 la de la entrada, en roca; lo más hondo, 1–2 anchos tras la garganta.
- **Dos clases de estrechamiento.** En el Gran Cañón, el de abanico de derrubios es somero (0,52 de la hondura de arriba) y la poza viene después. Se hace primero el de roca.
- **Contracorriente:** unos 0,17 de la velocidad del chorro, un tercio a la mitad del cauce; largo, 4 a 12 veces el escalón de la orilla. Una función de corriente ψ con las orillas en ±Q/2 conserva el agua por construcción (principio de Yu 2009 y Bridson 2007). La forma cerrada es del agente y solo se probó en un canal recto.

## 5. Islas y estaciones (para R3 y R4)

- **Islas:** modo de barras m² ≈ k·√Q·S·c³ (Crosato y Mosselman 2009; k ≈ 130 en grava y 190 en arena, cálculo del agente). Isla si m ≥ 2,5, y solo en aluvión. Largo, 3–4 veces el ancho. No se usa ancho/hondura solo: con nuestra ley depende únicamente de Q y pondría islas en todo río grande.
- **Estaciones, mes mayor entre mes menor.** Chile, con CAMELS-CL desde 1979: Itata 24,6; Maule en Forel 7,2 (intervenido) y en Armerillo 6,4; Biobío 7,1; Aconcagua 5,6; Maipo 3,3; Pascua 2,3; Futaleufú 1,9; Loa en Lequena 1,9; Baker 1,8. Medianas por latitud: norte de 30° S, 2,4; 30–34°, 6,1; 34–38°, 7,2; 38–42°, 7,4; sur de 42°, 3,8. Mundo (GRDC/UNH): Congo 1,8; Amazonas 2,1; Orinoco 9,2; Níger 72.
- Con ancho fijo, h ∝ Q^(3/5): cuatro veces más agua da 2,3 veces más hondura.

## 6. Cómo se mide R1 (con R2, si va junto)

1. *Narrows* = 0: las huellas de las imágenes de antes, iguales.
2. Q = w·h·u en todos los puntos.
3. Gargantas por 1.000 km y su parte del recorrido, contra el §3.
4. C# contra Burst y ventana movida, 0 distintas.
5. Los escalones suman la caída del tramo; quien nada en la orilla de la poza acaba río arriba.

**Sitios que hay que tocar o unificar:** el ancho se calcula también en `Zoom.cs:56`, `Rivers.cs:488` y `511`, `Meanders.cs:309`, `Streams.cs:160` y `202`, `Mouths.cs:292`. En `RiverBed.cs:258` el alcance usa el ancho mayor del tramo: con c de hasta 1,2 hay que ensancharlo. Dentro de una garganta no van ni barras ni dique natural.

## 7. Límites de la investigación

- **Sin paredes:** la altura no cambia (D-HZ-18). La garganta se nota en el agua, no en el paisaje.
- El prototipo es de la página; no se ha dibujado nada en NoiseLab.
- La roca sedimentaria puede no estrechar el río (Montgomery y Gran 2001, fragmento), y Whitbread no halla relación con la pendiente en roca. La regla es expresiva, no una ley.

## 8. Cómo se leyó cada fuente

- **Original, partes pertinentes** (por subagente): Whitbread 2015; Lague 2014; Kusack 2023 (tesis); Hunt 2017; Schmidt y Graf 1990; Leopold 1969; Kieffer 1987; Crosato y Mosselman 2009; Dufresne 2010; Génevaux 2013; Peytavie 2019; Yu 2009; Bridson 2007.
- **Código:** Veloren (parcial); TerraFirmaCraft (parcial); RimWorld, descompilado por terceros: solo para entender la idea, no se copia.
- **Fragmento o resumen:** Montgomery y Gran 2001; Magirl 2005 y 2009; Grams 2018; Schmidt 1993; Leopold y Wolman 1957; Meshkova y Carling 2013; Horizon Zero Dawn.
- **Fallido:** Kusack 2024 (JGR) y Yanites 2018. **Pendiente que promete:** RiverBuilder, que ondula ancho y lecho a la vez.
- **No encontrado:** percentiles publicados de c; velocidad de retorno medida en un remolino; ningún caso publicado de caudal estacional por cuenca en un juego.

## 9. Hecho: R1 y R2 (NoiseLab 0.14.19, 2026-12-23)

`NarrowRule` (la regla, sin estado), `NoiseLab.Narrows.cs` (mandos, tramos, comprobación) y `RiverBedJob` (píxel a píxel, por el lugar a lo largo del curso). Wrapped: «El río se cierra», https://claude.ai/artifact/SXSvnjePw8jj3ZZcReTyaC. Forma de la contracorriente: `2026-12-23-river-reach/eddy.py`.

**Cambios frente a lo previsto**
- S_ref = 0,0155·Q^(−3/8), igual a la del §1 en 1.000 m³/s: ese exponente sale de √.
- La contracorriente mide 12 veces el escalón (el tope del rango) y se apaga en el último 35 %.
- El rápido solo existe en una garganta; no hay escalones de altura, porque el terreno no cambia. La suma de la caída no se comprueba.
- El ancho no se unificó: los demás sitios usan el nominal, que es el medio, y los brazos de delta no se estrechan. De lejos el río se dibuja con ese ancho; hacia el mar, un lago o un delta, c vuelve a 1.
- Q = ancho × hondura × velocidad se cumple por construcción en la media de la sección (k y c se cancelan), no píxel a píxel.

**Medido**
- Mandos a 0: tipos, honduras, corrientes y colores iguales a los del código anterior en 8 casos (4 sitios, con y sin meandros), repetido con el código final.
- Tres semillas: 23,1–24,5 gargantas por 1.000 km; 11,0–12,4 en ríos de 1.000 m³/s o más (previstas 8–9); 3,2–3,3 % del recorrido (previsto 2,6 %); c 0,30–0,57 en ellas.
- C# contra Burst y ventana movida: 0 distintas en cuatro gargantas.
- Prototipo de la contracorriente: ganancia de agua del 0,01 % en recto, 0,7 % en curva de 6 anchos y 1,5 % en curva de 3.
- Un punto dejado a la deriva en la orilla un minuto: entre 2 y 9 m río arriba. Es flojo para quien nada a 0,4 m/s.
- Coste en el PC, 512 × 512 con corriente: 6–11 ms con los mandos y 4–10 sin ellos; varía entre pasadas, del orden de 1 a 4 ms más. **S22: sin medir.** La estimación de menos de 1 ms era optimista.
