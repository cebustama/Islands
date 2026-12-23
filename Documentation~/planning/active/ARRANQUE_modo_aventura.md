# Arranque: la Aventura como juego, fuera de las herramientas

Escrito el 2026-12-23, tras jugar Claudio la 0.14.24 en el S22. **Pedido por él; falta que diga si va antes que los animales.**

## Lo que dijo
- Los botones de *Adventure* salen muy comprimidos a la izquierda, y es extraño que esté todo escondido en *On foot*.
- Una sección propia: en la pantalla de inicio de la app o, al menos, dentro de *View*, plegable y con sus parámetros.
- «Idealmente me gustaría poder jugar directamente como si fuese un juego con sus propias reglas aparte de todas las herramientas de dev.»

## Propuesta (del agente, sin aceptar)
1. **Jugar** desde la pantalla de inicio: elegir comienzo y distancia al destino, y empezar. Un toque para repetir lo último.
2. **Pantalla de juego limpia:** el mapa, los iconos del cuerpo, la punta dorada y tres botones: Idle, descansar y salir. Sin mandos ni textos de desarrollo.
3. **Reglas propias y fijas:** frío, corriente, hora y ritmo del tiempo no se tocan durante la partida; una *dificultad* los agrupa. Las herramientas siguen donde están y la telemetría dice de qué modo viene cada partida.
4. En *View*, sección plegable **Adventure** (`NoiseLab.Sections.cs`) con *Adventure*, *Start*, *Goal*, *Mark*, y botones de ancho normal: hoy cuatro o cinco comparten fila (`AdventureButtons`).

Coste: interfaz; no toca baldosas ni código del mapa.

## Leer
`NoiseLab.Adventure.cs` (`AdventureButtons`, `AdventurePanel`), `NoiseLab.Start.cs`, `NoiseLab.Sections.cs`, el panel de `NoiseLab.cs` (llamada a `IdleButton`) y la pantalla de inicio. Criterio: interfaz elegante, minimalista y discreta.

## Decidir con Claudio
Qué entra en la dificultad, y si en el juego se ve el mapa grande.

**Hecho cuando:** se empieza una partida desde el inicio en dos toques, sin ver un mando de desarrollo; suite en verde; batería; jugado en el S22.
