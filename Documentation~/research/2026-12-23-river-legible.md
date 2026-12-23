# Que el agua se lea: motas, madera a la deriva, rocas y contracorriente (PL-14, R2b)

Fecha: 2026-12-23. **Investigación y diseño; programado el mismo día en la 0.14.21 (§5b).** Sigue a [`2026-12-23-river-reach.md`](2026-12-23-river-reach.md) (§9). Aceptado por Claudio: contracorriente que se note, ver la corriente, madera a la deriva y «un par de rocas» en el rápido. Arranque: [`ARRANQUE_rios.md`](../planning/active/ARRANQUE_rios.md).

## 1. Contracorriente: −0,34 conserva el agua (medido)

`2026-12-23-river-reach/eddy.py`, cambiando solo `LAM`. Prototipo con un río de 150 m; no es NoiseLab.

| Vuelta en la orilla, del chorro | Agua por sección | Ganancia neta: recto / curva de 6 anchos / de 3 | Quien flota a 0,85 de la orilla, 2 min |
| --- | --- | --- | --- |
| −0,17 (hoy) | 1,000000 | 0,01 % / 0,7 % / 1,5 % | 57 m río arriba |
| **−0,34 (propuesto)** | 1,000000 | 0,01 % / 0,9 % / 1,8 % | 123 m río arriba |
| −0,50 | 1,000000 | 0,01 % / 1,1 % / 2,1 % | 176 m río arriba |

Mando *Eddy*, de 0 a 0,5. `EddyBack` deja de ser constante y viaja en `NarrowRule.At`; las dos integrales (`EddyMean`, `EddyInner`) no dependen de él. Clave `ed`. **Un código antiguo con `rp` y sin `ed` se lee como 0,17**, para que dé los mismos bits; un mapa nuevo empieza en 0,34. El valor se redondea a centésimas en `double` antes de usarlo: 0,17 debe dar exactamente 1,17.

## 2. Madera: números de Chile

| Sitio | Diámetro medio | Largo medio | Largo máximo | Fuente |
| --- | --- | --- | --- | --- |
| Río Blanco (Chaitén), tras la erupción | 0,24–0,27 m | 2,9–4,8 m, según tramo y fecha | 28 m | Tonon et al. 2017 |
| Tres Arroyos | 0,50 m | 3,0 m | 25,7 m | Mao et al. 2013 |
| Río Toro | 0,33 m | 3,6 m | 15 m | Mao et al. 2013 |

- **Viajan alineados con la corriente**, sea cual sea su posición al entrar, por la diferencia de velocidad a lo ancho; giran al tocar un obstáculo (Braudrick 1997, tesis, en canal de laboratorio).
- Troncos movidos por una crecida chilena: 63 % quedaron paralelos a la corriente (Mao et al. 2013).
- En Vuelta de Zorra solo viajaron los más cortos que el ancho del cauce, unos 117 m de media (Ulloa et al. 2011, citado por Mao et al. 2013).
- **No encontrado:** velocidad de un tronco contra la del agua. Se toma la misma.

**Por defecto (nuestro):** largo de 3 a 12 m, más que la media chilena para que se vea (3,6 m son 3 celdas), y nunca más de un tercio del ancho del río.

## 3. Moverse sin guardar nada: tres maneras

| | Cómo | A favor | En contra |
| --- | --- | --- | --- |
| A. Partículas con estado | Cada una avanza en cada paso | Lo normal en un juego | Mover la ventana o recargar las cambia |
| B. Textura deformada en dos fases (Vlachos 2010, Portal 2) | Se arrastra un dibujo y se reinicia | Muy barata en GPU | Pinta ondas, no objetos: un tronco se deformaría |
| **C. Trayectoria corta desde un ancla fija (elegida)** | Una rejilla fija al mundo sortea anclas; cada mota pasa por la suya a mitad de su vida, y se integra hacia atrás o hacia delante | Depende solo de la hora y del lugar | Aparecen y desaparecen: hay que fundirlas |

Con el ancla a mitad de vida el recorrido hasta ella es la mitad, y el margen que hace falta alrededor de la ventana, también. La C es del agente: no se encontró publicada con esta forma.

- **Reloj del agua:** los segundos del caminante, los mismos que arrastran al nadador, así que una mota a su lado baja con él. Vuelve a 0 cada 600 s; vidas de 15 s (motas) y 60 s (troncos), que dividen 600: el salto no se nota.
- **Quieto en la orilla el juego no gasta tiempo.** Decidido por Claudio (23-dic): un interruptor entre por turnos (agua quieta) e idle (el tiempo corre hasta un aviso). El mínimo entra con R2b; el resto, en [`ARRANQUE_tiempo_y_panel.md`](../planning/active/ARRANQUE_tiempo_y_panel.md).
- **Troncos:** dos extremos que leen la corriente; la diferencia los hace girar. Solo + − × ÷ y √, así que Burst y C# dan lo mismo.
- Mando *Drift time* para mover el reloj a mano y grabarlo con la batería.

## 4. Rocas

- En coordenadas del río, como la garganta: una fila cada 20 m del rápido, y en cada fila una roca o ninguna, sorteada con la sal del tramo. Radio de 1,5 a 4 m, y no más de un décimo del ancho. Números nuestros: la búsqueda no dio separación ni tamaño aplicables.
- Mando *Rocks*, clave `rk`; ausente = 0 = los bits de antes. Por defecto 0,5: una cada 40 m, unas dos en la ventana de 76 m.
- Se guardan como la roca grande que ya existe (`Boulder`, nivel 0), así que `StepRule` corta el paso sin reglas nuevas. La corriente no se desvía; una estela de espuma detrás dice hacia dónde va.
- Con *Cover* a 0 tienen que existir igual: hoy esa capa es nula.

## 5. Coste previsto, sin medir

- **Campo de corriente propio**, 256 × 256 celdas de 1,19 m, fijo al mundo y con margen: una llamada más a `RiverBed` cada 64 pasos, 2–4 ms en el PC. Las baldosas de caminar no sirven: el margen obligaría a fabricar vecinas, de unos 250 ms cada una.
- Motas y troncos: unos 1.000 candidatos, menos de 1 ms con Burst.
- Quieto: se guarda la imagen sin motas y solo se copia y se pinta encima, unas 8 veces por segundo; 1–2 ms por imagen en el PC. El S22, por medir.

## 5b. Medido al programarlo (0.14.21, solo en el PC, en el editor)

| Qué | Resultado |
| --- | --- |
| Mandos nuevos a 0 y remolino 0,17 | 923 de 923 imágenes iguales a la 0.14.20 |
| C# contra Burst, ventana movida, vuelta del reloj | 0 distintas, en el río, las motas y los troncos |
| Agua por la poza, 0,34 frente a 0,17 | entre un 1 y un 3 % más. **No se conserva del todo**: la cuenta reparte el ancho como si la hondura fuera igual de lado a lado (explicación probable, sin comprobar) |
| Contracorriente | hasta 0,72 m/s; a la deriva, 75 m río arriba en dos minutos (con 0,17, 35) |
| Roca | quien flota se detiene contra ella |
| Idle con frío (*Cold* 10, de noche) | se para a los 168 s, al bajar de 36,5 °C |
| Coste a pie | el campo, 4–5 ms cada vez que se rehace; motas y troncos, 0,6–1 ms por imagen |
| Coste en el S22 (0.14.22, *Run all tests*) | el campo, 66 ms cada vez que se rehace; motas 2,45 ms y troncos 0,69 por imagen; C# contra Burst, 0 distintas |

- Con el remolino doble apareció un fallo anterior: una brazada que la corriente deshacía entera se tomaba por un polo y soltaba el camino. Corregido.
- El rango de *Flecks* se dobló a pie: con el previsto se veían pocas.
- **Sin medir:** el punto 4 de §6 (nadador y mota juntos), el S22, y el botón y la barra espaciadora pulsados a mano.
- **Espuma con luna (0.14.22):** *Moon foam*, 0,7 de fábrica. De noche, la espuma y el agua blanca se aclaran en proporción a la luz de la luna; sin luna, nada cambia. Solo a pie.
- **Destellos (0.14.24):** *Glints*, 0,5 de fábrica; pedidos por Claudio («más místico, como con destellos»). Cada celda del río tiene su ritmo, de 2 a 4 s, y un dado por vuelta; la mayoría pequeños y unos pocos grandes con halo. Todos los números son nuestros. Quietos en modo por turnos.
- **Límite conocido:** las motas pasan por debajo de las rocas, porque la corriente no se desvía.

## 6. Cómo se mide

1. *Eddy* 0,17, *Rocks* 0, motas y troncos a 0: las imágenes de 0.14.19, iguales.
2. C# contra Burst y ventana movida: 0 distintas, también en las posiciones de motas y troncos.
3. Agua por sección conservada con −0,34 dentro de NoiseLab.
4. Un nadador y una mota que salen juntos siguen juntos, salvo el redondeo a celdas.
5. Batería: la poza desde arriba y a nado, el rápido con rocas; y wrapped.

## 6b. Referencias chilenas de Claudio (23-dic)

Las rocas del rápido le recordaron a tres sitios («apúntalos como referencias»). Lo de abajo sale de **resúmenes de búsqueda**, sin leer las páginas.

| Sitio | Qué tiene | Qué podría dar a NoiseLab (propuesta) |
| --- | --- | --- |
| **Saltos del Petrohué** (Los Lagos) | El río pasa entre lava del volcán Osorno; agua clara, verdosa, que sale del lago Todos los Santos; con lahares baja cargada de arena. Media de 270 m³/s, cifra sin fuente en [Wikipedia](https://en.wikipedia.org/wiki/Petrohu%C3%A9_Waterfalls) | Rápido por la roca: donde el río corta lava, muchas rocas negras y canales estrechos |
| **Futaleufú** (Los Lagos) | De unos 200 a 510 m³/s ([Earth River](https://earthriver.com/futaleufu-river-guide/), pasado de pies cúbicos por nosotros); rápidos muy largos, como Terminator. El de Inferno Canyon cambió en 2008, al caer rocas de una obra ([Whitewater Guidebook](https://www.whitewaterguidebook.com/chile/futaleufu-river-inferno/)) | Rocas que caen de la ladera y crean el rápido; con las paredes de garganta |
| **Confluencia del Baker y el Nef** (Aysén) | Baker turquesa; Nef lechoso, de glaciar, más frío; tardan en mezclarse ([Meteored](https://www.meteored.cl/noticias/ocio/el-choque-de-dos-mundos-asi-es-la-confluencia-de-los-rios-baker-y-nef-en-la-patagonia.html)) | El color del agua según su origen, y dos colores lado a lado tras una confluencia |

## 7. Cómo se leyó cada fuente

- **Original, partes pertinentes** (texto extraído del PDF, buscado por palabras): Tonon et al. 2017, *Catena* 156; Mao et al. 2013, *Bosque* 34(3); Braudrick 1997 (tesis).
- **Solo el resumen:** Iroumé, Ulloa, Lenzi et al., *Bosque* (Vuelta de Zorra y Pichún): el largo, y no el diámetro, gobierna la movilidad.
- **Citado por otra fuente:** Ulloa et al. 2011.
- **Resumen de búsqueda:** Vlachos 2010.
