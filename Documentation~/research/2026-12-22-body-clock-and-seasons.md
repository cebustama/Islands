# Cuerpo, reloj y estaciones (investigación corta)

2026-12-22. Tres propuestas del wrapped «El agua que duele», aceptadas por Claudio, más su idea de la barra de cansancio (se vacía con el esfuerzo, vuelve quieto; en 0 no se mueve; el sueño baja el máximo). **Construido el mismo día** en la 0.14.16: `NoiseLab.Body.cs` (`BodyRule`) y `NoiseLab.Season.cs` (`SeasonRule`). Claudio pidió hacerlo en NoiseLab, como laboratorio, aunque el destino sea `mundo-islas`.

## Tres capas

Aire (el lugar), sitio (la celda) y cuerpo (cada entidad). Solo el cuerpo tiene memoria. Nada de esto cambia baldosas, código del mapa ni la puerta: vive en la ventana de *Walk*.

## Lo que se encontró

| Tema | Número | Fuente | Cómo se leyó |
| --- | --- | --- | --- |
| Gasto por actividad | llano 3,0 MET; cuesta 6–10 % 7,0; 11–20 % 8,8; 30 % lento 8,5; arena 4,5; nadar suave 6,0; flotar 3,5; andar en agua 2,5 / 4,8 / 6,8; sentado o dormido 1,0 | *Compendium of Physical Activities* 2024 | páginas abiertas; sin entrada para nieve ni vadeo |
| Hipotermia | leve 32–35 °C, tirita; 28–32, deja de tiritar; 20–28, inconsciente. Agua de 10 °C puede matar en una hora; cerca de 0, en 15 min | Wikipedia, *Hypothermia* | en parte, literal |
| Esfuerzo sostenible y reserva | potencia crítica y balance W′ | Skiba 2012 (PubMed 22382171) | solo resultado de búsqueda |
| **Año, Chile:** mes cálido y frío | Santiago 22,0/9,8; Antofagasta 20,2/13,8; Punta Arenas 10,7/1,7; Calama 15,9/10,6; Valdivia 16,4/7,4 | Wikipedia | resumen automático; Calama, tabla leída |
| Año, resto | Moscú 19,7/−6,2; Yakutsk 19,9/−36,9 | Wikipedia | resumen automático |
| Mar | Valparaíso 17,7 (feb) / 13,0 (ago); Valencia 26,9 (ago) / 13,6 (feb) | tablas de temperatura del mar | tablas leídas |
| **Lenga y ñirre** | amarillo y rojo en otoño en el sur de Chile | NASA Ciencia, MMA, SAG | solo resultado de búsqueda |
| Juegos | *The Long Dark*: temperatura, mojado y fatiga por separado | — | solo resultado de búsqueda |

No abrieron: SiriusMedx (403) y PMC4052348 (captcha). **Sin fuente:** el pasto dorado del verano de Chile central; la ecuación de marcha del ACSM, de memoria.

## Opciones

| Opción | A favor | En contra |
| --- | --- | --- |
| Modelo fisiológico (calor por capas, W′ completo) | exacto | muchas constantes sin sentido para quien juega |
| Puntos sueltos (−1 por paso) | trivial | no une pendiente, agua, frío y sueño |
| **Dos cuentas con unidades reales (elegida)** | MET × segundos y °C/h: se comprueba contra tablas y cada número se explica | los tamaños de la barra y del abrigo son nuestros |

Para el año: seno de la fecha con retraso (cerrada, una pasada), y no una simulación mes a mes.

## La regla

- **Fuerza:** por encima de 3,3 MET se gasta; 600 MET·s vacían la barra. En 0 no se mueve hasta el 25 %. El máximo baja entre 16 y 40 h despierto; una hora dormida paga dos. El frío también lo baja.
- **Calor:** a gusto entre 17 y 32 °C sentidos; tiritar cubre 8 °C más y sudar 6. Fuera de eso, 0,35 °C/h por grado hacia abajo y 0,25 hacia arriba. Lo mojado resta. Por debajo de 28 °C o por encima de 42, fuera de juego.
- **Reloj:** *Time* 0 a 60; 0 de fábrica: la hora no corre. Mueve hora, luna y fecha.
- **Estaciones:** sol según fecha y latitud; aire 6,5 °C junto al mar + 12 tierra adentro (alcance 400 km) × seno de la latitud, 28 días tarde; mar 2,5 a 7 °C, 56 días tarde. Nieve de temporada (cuenta para el paso), pasto dorado en el verano seco, copas rojas, doradas y peladas donde la media es menor de 9–12 °C. Sigue *Seasons* 0 = apagado.

## Medido

Sonda, tres ventanas (valle, turbera, mar), C# contra Burst 0 de 4.096 celdas distintas en *Heat* y 0 en la luz; puerta, 0 diferencias. Suite 415/415 (15:50 y 15:54).

- **Año, del mes frío al cálido (regla / medido):** Antofagasta 5,2 / 6,4; Santiago 9,7 / 12,2; Valdivia 9,1 / 9,0; Punta Arenas 10,4 / 9,0; Moscú 26,6 / 25,9; Yakutsk 30,9 / 56,8. Día más largo: 14,2 h a 33° S y 16,7 a 53° S.
- **Flotando:** a 2 °C, bajo 35 en 16 min e inconsciente en 71; a 10 °C, 35 y 156; a 14 °C, 88 y más de 6 h; a 18 °C o más, sin daño en 6 h.
- **Barra:** 223 s nadando, 334 s en cuesta de 30 %, sin gasto en llano. Vacía: 65 s para moverse, 261 para llenarse. Empapado, seco junto al fuego en 23 min.
- **Batería** `cuerpo-y-estaciones` (16 pruebas): baño de invierno (agua a 9 °C), mínimo 35,4 °C a la hora y vuelta a 37 junto a la fogata cerca de una hora después.

## Límites

- `AirInland` empezó en 18 y bajó a 12: con 18, la turbera de 64° S se sentía a 45 °C en enero. Con 12, a 38: el interior del planeta ya era cálido. Yakutsk queda en la mitad.
- La gente vadea más que nada: a 60 celdas de la orilla, 1,14 m de agua.
- Sudar no gasta agua. El sueño solo está comprobado con cuentas. Sin medir en el S22.
- La hipotermia es un ajuste nuestro para parecerse a lo publicado, no un consejo de seguridad.
- El color de la hoja lee la media anual, no la especie.

Wrapped: https://claude.ai/artifact/Q5PwLP1FRaUzCZMPNM9fEi (fuente `research/2026-12-22_cuerpo-y-estaciones_wrapped/`, con su `battery.json`).

## Probado por Claudio en el S22 (0.14.16, 22-dic, 17:40)

PASS: cansarse al nadar, recuperarse, *Time*, *Sleep*, otoño y noche. Quedan tres fallos, con su causa leída en el código y calculada aparte, sin reproducir aún en la app:

- **Flotar en agua fría no devuelve energía nunca:** 2,5 MET de flotar + 1,0 de tiritar superan los 3,3 sostenibles. Calculado: 11 y 14 °C, nunca; 18 °C, 65 min del mundo; 24 °C, 3.
- **_Rest_ junto al fuego lleva al desmayo:** pasa 20 min del mundo por segundo y no para por calor. Sintiendo 40 °C, inconsciente en 10 h del mundo, 30 s reales.
- **De inconsciente no se vuelve** sin apagar *Body*.

Arreglos propuestos: `planning/active/NEXT_SESSION.md`.
