# Arranque: modo por turnos y modo idle, y panel con secciones plegables

Pedido por Claudio el 2026-12-23, a raíz del agua congelada de los ríos. **HECHO el 2026-12-23: el interruptor en la 0.14.21, los avisos y las secciones en la 0.14.22 (`NoiseLab.Sections.cs`).** Lo que sigue es el diseño de partida; manda el código. Queda para los animales el aviso de «detectado». «Sin fuerza» se cambió por «fuerza recuperada»: en idle la fuerza casi nunca baja, y quedarse sin ella siempre para. Se abre con «sigamos con el tiempo y el panel».

## Qué pidió

1. Un interruptor entre **por turnos** e **idle**, con un botón (en PC, la barra espaciadora). En idle el tiempo avanza solo hasta que ocurre algo importante: peligro de muerte por frío o calor, ser detectado por una entidad hostil, etc.
2. Todos esos avisos, **configurables en su propia sección**.
3. Las secciones del panel, **plegables**, para ordenar la app.

## Qué hay hoy (leído en el código)

- Quieto, el tiempo solo pasa si falta fuerza, con *Rest* (2 minutos por tic) o con *Sleep* (15).
- `BodyRule.Leaves` ya corta el descanso al alejarse medio grado de 37 °C: es la semilla de los avisos.
- *Time* dice cuánto más deprisa va el mundo que el caminante.
- Desde la 0.14.21: botón *By turns / Idle*, barra espaciadora e *Idle speed*. Los avisos son fijos (`ColdMarks`, `HotMarks`, sin fuerza). No hay secciones plegables.

## Propuesta del agente

**Tiempo**
- Por turnos: como hoy; quieto, todo quieto, también el agua. Idle: el tiempo corre a un ritmo ajustable, y a ritmo 1 las motas y los troncos bajan a su velocidad real.
- *Rest* y *Sleep* se quedan: son saltos largos, con los mismos avisos.
- Al saltar un aviso se vuelve a turnos y una línea dice por qué. Un aviso salta al cruzar el umbral, no mientras dura: si no, no se podría reanudar.
- La barra no cuenta mientras se escribe un número.

**Avisos: interruptor y, donde cabe, umbral**

| Aviso | Al abrir | Existe hoy |
| --- | --- | --- |
| Frío o calor peligroso | sí, a 0,5 °C de 37 | sí (`Leaves`) |
| Sin fuerza, o ahogándose | sí | sí |
| Detectado por algo hostil | sí | no: llega con los animales |
| Arrastrado hacia un rápido | sí | no: con el agua que se lee |
| Anochece o amanece; la marea llega a los pies | no | la hora y la marea, sí |

**Panel**
- Secciones: Mapa, Terreno y ríos, A pie, Tiempo y avisos, Cuerpo, Registro. Se recuerda cuáles están abiertas en cada aparato.
- **Trampa:** `play` y la batería solo mueven un mando que se está dibujando (`NoiseLab.Play`). Una sección plegada tiene que abrirse sola cuando la batería pide uno de sus mandos, o las pruebas dirían «no slider called».

## Orden propuesto

1. **Hecho** (0.14.21). Con los ríos (R2b): el interruptor mínimo, botón y barra, con los avisos que ya existen. Sin él, el agua que se mueve no se ve.
2. Tanda propia y pequeña: la sección de avisos y las secciones plegables. Antes de los animales, que añaden el aviso de «detectado» y más mandos.
