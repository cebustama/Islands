# Hora, día y noche, y mareas (investigación corta)

2026-12-22. Pedido de Claudio: un sistema de hora con día y noche; cómo toca a la temperatura, el viento y la luz; y las mareas, «como en Chiloé o las playas de Andalucía». Chile primero. **Hechos los pasos 1** (reloj, sol y luz; 0.14.14) **, 2** (el aire) **y 3** (luna y mareas); ver el final. Lo demás es una propuesta.

## Lo que se encontró

| Tema | Número | Fuente | Cómo se leyó |
| --- | --- | --- | --- |
| **Marea, seno de Reloncaví** | semidiurna; en sicigia el rango no pasa de 6 m, en cuadratura unos 2 m; en la campaña, unos 6 m y menos de 1 m | Ocean Science 13, 145 (2017) | texto del PDF, los pasajes de marea |
| Marea, bahía Lenca | rango medio 7,46 m | estudio de 2010 | fragmento de búsqueda; no cuadra del todo con el anterior |
| Marea, Mazagón (Huelva) | un día: 3,17 m, 0,72 m y 3,44 m, a las 03:47, 09:38 y 16:02 | tabla del puerto de Huelva | fragmento |
| Corrales de pesca | muro de 1,5 m en lo que queda al aire en bajamar; también en esteros de Chiloé | Wikipedia | completo |
| Periodo | 12 h 25 min; vivas y muertas separadas unos 7 días | Wikipedia, *Tide* | esos dos pasajes, literales |
| **Temperatura en Chile, un día** (22-12-2025) | Calama 3,4–24,1 °C; Valdivia 4,7–20,6; Antofagasta 17,1–23,0; Punta Arenas 10,1–15,0. Mínima entre las 05:01 y las 06:57, máxima entre las 14:14 y las 17:40 | boletín de la Dirección Meteorológica de Chile | fragmento; **un solo día** |
| Amplitud diaria | unos 5,6 °C o menos en lugares húmedos, 22–28 en secos y altos | Wikipedia | completo |
| Viento, Salar del Huasco | mañana, menos de 1 m/s; tarde, más de 15 | ACP 21, 9125 (2021) | fragmento |
| Brisa | del mar de día y de tierra de noche; alcanza de 10 a 100 km | Wikipedia | completo |
| Luz | sol directo 32.000–100.000 lux; ocaso 400; luna llena 0,05–0,3; noche clara sin luna 0,002 | Wikipedia, *Lux* | tabla literal |
| Crepúsculo | civil, hasta 6° bajo el horizonte; náutico 12°; astronómico 18° | Wikipedia | completo |

**Sin encontrar:** por qué crece tanto la marea dentro del mar de Chiloé, la marea de los corrales, velocidades de brisa en un valle chileno. Un sub-agente leyó las páginas; el PDF de Reloncaví lo leí yo.

**Juegos.** *Cataclysm* (código, `weather_gen.cpp`): temperatura del día como un coseno, más fría a las 5, ±5 a 7 °C. *RimWorld* (wiki): la luz sale de la altura del sol, dividida por 0,7 y con tope; una fogata alumbra 7 celdas. Mareas: solo apareció un mod de Minetest que las mueve a mano. No se ha encontrado un juego que las haga solas; la búsqueda fue corta.

## La idea central: un reloj y funciones cerradas

No hay simulación. **Un solo número, el tiempo del mundo**, entra en fórmulas y sale todo lo demás. Se puede saltar a cualquier hora y dos máquinas dan lo mismo.

| Qué | Fórmula | Qué toca |
| --- | --- | --- |
| **Sol** | dirección según latitud, hora y longitud | *Heat* ya la recibe así (hoy, mediodía fijo): sombra, laderas de mañana y de tarde |
| **Luz** | de la altura del sol, más la luna | oscurece la ventana; el fuego alumbra |
| **Aire** | media del clima ± amplitud × coseno; mínima al alba, máxima hacia las 15–16 | «feels»; amplitud grande en lo seco y alto, pequeña junto al mar |
| **Brisa** | del mar a la tierra de día, al revés de noche; valle arriba de día | «feels» (el viento enfría), el fuego, las olas |
| **Marea** | dos ondas, luna (12 h 25 min) y sol (12 h) | qué celdas de fondo quedan al aire |

**La luna une dos cosas:** las mareas vivas caen con luna llena y luna nueva. Una bajamar enorme de noche puede venir con mucha luz (llena) o sin ninguna (nueva).

**Con Reloncaví sale un ajuste redondo:** onda de la luna de 2 m y del sol de 1 m dan 6 m en vivas y 2 en muertas (cálculo nuestro).

**«Por las tardes»:** la bajamar se retrasa unos 50 minutos al día, así que no es siempre por la tarde. Pero, con esas dos ondas, **las mareas vivas de cada playa caen siempre a la misma hora**: por eso se recuerdan así (deducción nuestra, no leída).

## La marea en este mapa: prueba con costas reales

![Tres momentos de la marea en dos costas](2026-12-22-day-night-and-tides/marea.png)

Seis ventanas de 20 km. Las costas son muy planas:

| Rango | Fondo al aire en bajamar, media de cada ventana |
| --- | --- |
| 2 m | 190–600 m |
| 3 m (Huelva, más o menos) | 285–910 m |
| 6 m (Reloncaví) | 560–1.850 m |

- **La costa del mapa tiene que ser la pleamar viva.** Si el mar sube 3 m sobre ella, entra más de un kilómetro en el bosque. Si solo baja, los biomas quedan como están.
- Así la regla es corta: una celda de mar con menos agua que lo que ha bajado la marea queda al aire (arena o barro). Sin inundación que calcular.
- **Lo que quede hondo y aislado es una poza**, sin regla aparte.
- El borde del agua se movería de media 1,5–5 m por minuto con 6 m de rango: se ve venir al caminar, y puede cortar el paso.

## Riesgos y límites

- El fondo cercano a la costa es liso en estas ventanas: haría falta relieve (surcos, rocas) para que haya pozas y canales.
- Marea en la desembocadura de los ríos y puertas de las bahías: fuera del primer paso.
- La subida depende del lugar: en mar abierto poca, en mares encerrados mucha. Se propone un mando *Tides* con un rango por costa según lo encerrada que esté. Es una regla nuestra: no se encontró la causa en Chiloé.
- El tiempo que pasa por paso y lo que se ve de noche son del juego (`mundo-islas`). Aquí solo un mando de hora.

## Propuesta, por pasos

1. **Reloj, sol y luz:** mando *Hour* de 0 a 24, con *play*. *Heat* sigue al sol y la ventana se oscurece; el fuego alumbra.
2. **Aire del día y de la noche**, con la amplitud por humedad, altura y distancia al mar.
3. **Luna y mareas:** mando del día de la luna y *Tides* (0 = apagado, como hoy).
4. **Brisa.** Al final, porque es lo que menos se ve.

Coste esperado: el sol y la marea son una cuenta por celda; el paso 1 no debería notarse frente al milisegundo de *Heat*. Sin medir. Sin estaciones por ahora: siempre equinoccio.

## Paso 1, hecho y medido (2026-12-22, con el OK de Claudio)

`NoiseLab.Hour.cs`: `HourRule` (pública, sin estado) y el mando *Hour* bajo la fila de *Heat*, de 0 a 24 cada media hora, con su *play*.

![Ocaso, noche y noche con dos fogatas, en el valle y en el bosque](2026-12-22-day-night-and-tides/noche.png)

- **Sol:** fórmula con latitud, hora y declinación (0: siempre equinoccio, sale a las 6 y se pone a las 18). *Heat* lo sigue: la misma ladera sale fría a las 8 y cálida a las 16. El seno es un polinomio propio, con sumas y productos, para que dé los mismos bits en toda máquina.
- **Luz:** toda con el sol a más de 10°, cálida en el horizonte y azul oscura con el sol 12° por debajo (fin del crepúsculo náutico). **La noche es mucho más clara que la real**, a propósito: con la primera versión (17 %, 23 % y 40 % del color) no se leía el terreno; quedó en 30, 38 y 62.
- **Fuego:** alumbra 12 m, y la lava 9 (*RimWorld*: 7 celdas la fogata). Troncos y peñascos grandes tapan su luz.
- **Con *Heat* encendido la ventana no se oscurece:** es una lectura.
- **Sonda (PC):** C# contra Burst, 0 de 4.096 celdas y 0 de 262.144 píxeles distintos; ventana movida, 0 cambios; el sol contra los senos del sistema, 2·10⁻¹¹ de diferencia. La luz cuesta 0,3–0,4 ms, más los 0,4 de *Heat* si no estaba puesta.
- A mediodía no se toca ningún píxel, salvo a más de 80° de latitud, donde el sol no pasa de 10°.

Falta: sombras largas, luna, el S22 y el veredicto de Claudio.

## Paso 2, hecho y medido (2026-12-22): el aire del día y de la noche

`NoiseLab.Air.cs`: `AirRule` (pública, sin estado) y el mando *Swing* bajo *Hour* (0 = el aire del clima a toda hora; 1 = la regla; 2 = el doble).

**De dónde sale cada parte**

| Parte | Regla | Origen | Cómo se leyó |
| --- | --- | --- | --- |
| Curva del día | seno de día, decaimiento de noche; máxima 1,86 h tras el mediodía, decaimiento 2,2 | Parton y Logan (1981), aire a 1,5 m en Denver | los números, en la documentación de TrenchR (completa); **el original no, y las ecuaciones tampoco estaban ahí**: la forma es la que describen los resúmenes, y el cierre de la noche en la mínima es nuestro |
| De qué depende la amplitud | sube con la distancia al mar y la altura; baja con la nube y la humedad del suelo | Jackson y Forster (2010), *Journal of Climate* | fragmento; el original respondió 403 |
| Cuánto | 5 °C en la orilla; tierra adentro, 5 más, hasta 8 más por sequedad y 1,5 por km de altura; el mar deja de notarse con una escala de 30 km | **nuestro**, ajustado a ojo con días sueltos de estaciones chilenas | boletines de la DMC, fragmentos |

**La regla contra lo medido.** Son días sueltos de diciembre, no promedios. Distancia y humedad de cada ciudad, puestas a ojo.

| Lugar | Regla | Medido |
| --- | --- | --- |
| Antofagasta | 5,4 °C | 5,5 y 5,9 |
| Calama | 21,1 | 20,7 y 20,7 |
| Punta Arenas | 5,3 | 4,9 y 9,2 |
| Valdivia | 8,3 | 15,9 (un solo día): **se queda corta** |

- **En el mapa:** el valle alto a 16°S va de −0,9 a 21,7 °C; un bosque a 113 km del mar, de 4,1 a 18,6; una costa tropical, de 21,3 a 26,3.
- **Distancia al mar:** una vez por planeta, en su rejilla de 39 km, con la costa situada dentro de la celda. 49–98 ms en el PC, una sola vez; después, cuatro lecturas por paso. Contra todos los puntos de la costa, 3,5 km de error como mucho en 200 celdas. C# contra Burst, 0 de 524.288 distintas.
- **Ningún píxel cambia:** *Swing* solo mueve los grados del pie. Los colores de *Heat* comparan con el suelo llano a la misma hora.
- **«view» ya no es la media del clima, sino el aire a esa hora.** Con *Swing* en 0 vuelve a serlo.

**Límites:** sin estaciones ni nubes que cambien de un día a otro; el fondo de un valle no se enfría más que la ladera (en la realidad sí, por el aire frío que baja); quien nada «siente» el aire y el sol, no el agua; la niebla no reduce la amplitud.

## Paso 3, hecho y medido (2026-12-22): la luna y las mareas

`NoiseLab.Tide.cs`: `TideRule` (pública, sin estado) y los mandos *Moon* (día de la luna, 0 a 29,5) y *Tides* (0 = apagado; 1 = la regla; 2 = el doble).

![Costa encerrada a 56°S: pleamar, media marea, bajamar viva y luna llena a las 23, a 9,8 km, 2,4 km y caminando](2026-12-22-day-night-and-tides/mareas-hechas.png)

- **Dos ondas**, la de la luna el doble que la del sol. Con 6 m de rango, los días van de 2,0 m (cuartos) a 6,0 (luna nueva y llena), como Reloncaví. Entre pleamares, 12,42 h, que sale solo del retraso de la luna.
- **Horas:** en mareas vivas, pleamar a las 12 y a las 0, y bajamar a las 6 y a las 18: el mar se recoge por la tarde. Es una elección nuestra; en la realidad cada puerto tiene su retraso.
- **Cuánto baja (regla nuestra):** por la parte de tierra que hay en unos 120 km a la redonda. 1 m en medio del océano, 2 en costa abierta, hasta 6 desde un 70 % de tierra. De las 2.923 celdas de costa contadas, 58 (2 %) llegan al máximo.
- **La costa del mapa es la pleamar viva.** Ninguna celda de tierra cambia, y con *Moon* en 0 y *Hour* en 12 la imagen es idéntica a la de *Tides* en 0 (nueve parejas de imágenes, el mismo resumen).
- **Lo que deja el mar:** arena, o barro si la costa es encerrada, más oscuro donde el agua acaba de irse; pozas de hasta 0,5 m. Se camina con la regla de siempre: donde había 3,11 m de agua y se nadaba, a las 18 se pisa barro.
- **Se ve desde menos de 20 km**, no solo al caminar.
- **La luna** aclara la noche según su parte iluminada y su altura.
- **Sonda (PC):** C# contra Burst, 0 de 65.536 celdas; ventana movida, 0 cambios; 0,3–1,2 ms al caminar; 3–8 ms en las imágenes de lejos (una de 17).

**Límites:** los ríos terminan en la costa del mapa y no cruzan el fondo seco; el agua no corre al subir o bajar; las baldosas, y por tanto la puerta de `mundo-islas`, dan el mar en pleamar (`TideRule` permite aplicarla allí); el tiempo solo pasa con el mando, no al caminar.

**Mapa para probarla** (56°S, 6 m; *Hour* de 12 a 18):

```
NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=15.195;y=-5.46;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;rv=500,0.5,0.03,1,1;er=0.98,0.7,0.7,0.5,0,0.5;sr=0.03;dl=0.8;wv=1;ch=1;sd=0.6;mo=0.5;me=0.6;gu=0.7;gd=0.5;cv=0.5;as=0.75;wl=0.5;fg=0.5;ro=0.5;xf=-856,344;sh=1;ov=rivers:1;v=2:relief,waves
```

## Paso 4, hecho y medido (2026-12-22): el agua en la que se está y la brisa

`NoiseLab.Exposure.cs`: `PlaceRule` (pública, sin estado) y los mandos *Water* (0 a 1) y *Breeze* (0 a 2; 0 = nada). Wrapped con los videos de toda la función: https://claude.ai/artifact/9BFmBhTfCtDhw4tn2kdquY (fuente: `2026-12-22_calor-y-hora_wrapped/`).

**De dónde sale:** Claudio contó que las playas de Chile «duelen hasta los huesos» incluso en verano y que las del Mediterráneo dan gusto.

| Mar, mes más cálido | Media | Cómo se leyó |
| --- | --- | --- |
| Valparaíso, febrero | 17,7 °C (15,6–19,8) | seatemperature.org, página abierta con resumen automático; dice usar satélite de NOAA |
| Cabo de Gata, agosto | 25 °C (otro sitio, 26,1) | seatemperature.net y temperaturadomar.pt, igual |
| Valencia, agosto | 26,9 °C (24,9–29,9) | seatemperature.info, igual |

No se abrieron: Viña del Mar y Valencia en seatemperature.org (403). No se encontró la fuerza medida de la brisa en Chile central.

- **El mar tiene la temperatura de sus corrientes** (`RiverSeaAnomaly`, la misma que lee la costa). En un mismo continente: costa oeste a 36°S, 11,4 °C (por latitud, 17,5); costa este a 35°S, 23,9 (18,1). A 21°S, 16,3 (24,1).
- **Se siente** 1,5 °C menos por cada grado bajo 33, según cuánto cubre: 14 °C se sienten 4,5; 25, 21,0. Los dos números son nuestros y exagerados a propósito. Ríos y lagos toman la media del aire (estimación).
- **La brisa** va del lado frío al cálido: hasta 7 m/s del mar y 2,5 de tierra, un tercio a 40 km (nuestros). Enfría 0,7 °C por m/s (coeficiente de la temperatura aparente de Steadman, leído solo en resultados de búsqueda). La copa para la mitad; la roca, el 80 %. Junto al mar frío no se da la vuelta de noche; junto al cálido, sí.
- **Mapa de calor:** el azul se saturaba a −6 °C y dos mares muy distintos se veían iguales; desde ahí va hacia blanco hielo hasta −34. Aun así compara con el aire de cada sitio, no entre sitios.
- **Comprobado:** suite 415/415 con el código final; sonda, C# contra Burst 0 de 4.096 y ventana movida 0 cambios en tres mapas (antes de cambiar el color); 22 pruebas de la batería, ninguna saltada. **Sin medir:** el S22.

**La batería** puede ahora estar a pie sin andar (`foot`) y fijar `hour`, `moon`, `tides`, `swing`, `breeze`, `water`, `heat`, `fires`, `lava` y `height`; `info.txt` guarda los renglones del pie de cada foto. `ClaudeTests/battery.trigger` (anfitrión, `ClaudeBatteryBridge.cs`) la lanza sin manos: entra en *Play*, corre `battery.json`, sale y deja la escena que había. Tarda unos dos minutos.

**Mapas de prueba:** en el código de arriba, playa fría `x=5.48;y=-3.725;xf=184,-442`; playa cálida `x=9.232;y=-3.609;xf=649,-1021`.

**Límites:** sin estaciones; al salir del agua el frío se va al instante (el cuerpo es de `mundo-islas`); no hay más viento que la brisa.
