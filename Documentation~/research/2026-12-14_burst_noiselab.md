# Burst en NoiseLab: inventario y medidas (2026-12-14)

Evidencia, no autoridad. PC de Claudio (i7-10870H), editor, mapa de prueba con `sr=0.03`. Mejor de 5 medidas, en ms.

**S22** (informes de *Run all tests*, mismo planeta; el 13-dic a `295e121`, el 14-dic con *Build And Run*): océano 210 → 42 ms, clima del planeta 323 → 148, viento 17,6 → 15,5,
erosión 1.004 → 960. Zoom de 313 km: 30 ms, sin medida anterior. Son una medida por informe, no la mejor de 5.

## Resultado

| Acción | Antes | Ahora |
|---|---|---|
| Mover la vista | 159 | 69 |
| Mover *Age* (vista) | 696 | 250 |
| Mover *Sea rise* (vista) | 429 | 195 |
| Vista grande ×4, biomas | 366 | 73 |
| Zoom de 313 km, biomas | 398 | 60 |
| Zoom de 78 km, biomas | 406 | 54 |
| Mover *Age* dentro del zoom de 313 km | 865 | 212 |
| Erosión entera (*Canyons*, *Rock*…) | 2.835 | 1.202 |
| Otra semilla | 3.717 | 1.550 |

## Qué se hizo
1. **Bucles que seguían en C# y pasan a Burst** (`NoiseLab.Jobs.cs`): corrientes y temperatura del mar en las vistas grandes (lo más caro del zoom), clima del
   zoom, curvas de la altura, sombreado, lagos y mares encerrados por punto, mezcla de la erosión por edad, escorrentía, cuencas, cuerpos de agua y suelo.
2. **Viento y océano:** cada pasada se repartía entre hilos y el reparto costaba más que la pasada. Ahora es un trabajo por solución, con 4 celdas a la
   vez. Las soluciones del océano van en paralelo. Meter las pasadas en un trabajo sin agrupar celdas empeoró el viento (de unos 50 a 78 ms).
3. **`DisableSafetyChecks` en todos los trabajos de NoiseLab.** Los controles de rango del editor eran cerca de la mitad del tiempo. El móvil no los tiene. Siguen
   activos con Burst apagado. Los dos solucionadores agrupados no tienen gemelo en C# con controles: se probaron aparte con ellos puestos, sin errores.
4. **`ErosionSummary` se guarda:** recorría el planeta varias veces por fotograma.

## Comprobación
- 175 casos (vistas y vistas grandes, todas las capas, varias semillas) contra el código anterior: 128 idénticos; en 47 cambian como mucho 13 píxeles
  por imagen, en 1 nivel de 255, salvo una punta de flecha de corriente que se corre un píxel.
- La primera versión cambiaba 21 de 30. El C# del editor hace las cuentas de `float` en doble entre un guardado y el siguiente, y Burst y el
  móvil no. Las fórmulas nuevas van en doble y redondean al guardar.
- El resumen de ríos decía «hollows: 17 %» donde son un 1 %: contaba ruido de redondeo. Corregido.

## Qué queda, por orden de ganancia
| Dónde | Ahora | Qué haría falta |
|---|---|---|
| Erosión | 1.202 ms, un hilo | Repartir entre hilos la dirección del agua, el desgaste de las crestas y el reparto del sedimento. El relleno con montículo es en serie |
| Pintar los paneles | ~35 ms de los 69 de mover la vista | Pasar los colores y las capas a un trabajo; en el móvil (IL2CPP) puede pesar menos. Medir antes |
| Ordenar los valores de la vista | ~12 ms al soltar | Orden con Burst |
| Copias entre arrays de C# y nativos | unos ms por acción | Arrays nativos permanentes; toca casi todo el código |
