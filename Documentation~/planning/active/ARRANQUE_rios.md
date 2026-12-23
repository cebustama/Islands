# Arranque: el río que reacciona (R1 + R2)

Se abre con «sigamos con los ríos». Escrito el 2026-12-23. **Aceptado por Claudio ese día; no volver a preguntar.** Tanda de código en NoiseLab.

**Antes de empezar:**
1. `git status` y `git log` en Islands. Si otra sesión tiene cambios sin commitear en `Samples/.../NoiseLab`, esperar: dos sesiones no tocan el mismo código.
2. Leer `research/2026-12-23-river-reach.md` (reglas, números, sitios que hay que tocar) y `Hydrology_Module_Design.md` §7d.
3. La versión es la siguiente a la que esté publicada; no darla por sabida.

## Qué se decidió
- **Regla B:** ancho suave según pendiente y roca, más gargantas de 12 anchos sorteadas con semilla, una posible por cada 60 anchos. Hondura entre el estrechamiento (1/c).
- **Rápidos, pozas y contracorriente en la misma tanda.** Dos mandos: *Narrows* y *Rapids*, los dos con 0 = apagado y los mismos bits.
- **Sin paredes** (D-HZ-18): apuntadas para más adelante, sin fecha.
- **La C (Manning), descartada:** se queda corta en las gargantas medidas y ahonda los tramos casi planos. Lo que hace bien, correr más donde hay más pendiente, lo dan aquí los rápidos.

## Orden
1. Huellas de las imágenes de hoy, antes de tocar nada.
2. Una sola función de ancho para los sitios que hoy lo calculan aparte (`Zoom`, `Rivers`, `Meanders`, `Streams`, `Mouths`), sin cambiar bits.
3. *Narrows* en `BedOf` y en `RiverBedJob`: c por punto; sin barras ni dique natural en la garganta; alcance ensanchado para c de hasta 1,2.
4. *Rapids*: rápido, poza y contracorriente. La contracorriente en curva está **sin probar** (solo en un canal recto): prototipo antes del job.
5. Medir, batería que se graba sola, build del S22 y wrapped con preguntas.

## Hecho cuando
- Mandos a 0: huellas iguales. C# contra Burst y ventana movida, 0 distintas. Suite en verde.
- Q = ancho × hondura × velocidad en todos los puntos.
- Gargantas: cerca de 24 por 1.000 km en total y 8–9 en ríos de 1.000 m³/s o más, 2,6 % del recorrido (`narrows.py`).
- Los escalones suman la caída del tramo; quien nada en la orilla de la poza acaba río arriba.
- Coste medido en el PC y en el S22 (estimado: menos de 1 ms por imagen).

**Fuera:** estaciones (R3), islas (R4), cañón submarino (R5), paredes.
