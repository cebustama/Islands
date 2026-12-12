# Arranque: NoiseLab H2 (erosión con edad)

Escrito: 2026-12-12, al cerrar H1. Diseño general: `Hydrology_Module_Design.md` §5 y §10 (PL-14).
**Propuesta del agente, sin decidir:** nada de esto es autoridad hasta que Claudio elija al empezar.

## Objetivo
Que el relieve tenga **edad**: los ríos de H1 tallan valles y las montañas se gastan. Una perilla
visible, *Age*: a 0, el mapa de hoy bit a bit; al subirla, más valles y cimas más bajas.

## De qué se parte (comprobado en el código el 2026-12-12)
- `RiverFlowJob` ya deja lo que pide FastScape: `order` (de la celda más baja a la más alta), `dir` (a
  quién entrega el agua cada celda) y `flow` (el caudal, con la lluvia dentro).
- Todas las alturas pasan por `CombineHeight` (7 llamadas: vista, márgenes, referencia del mundo,
  océano, vistas grandes, rejilla de los ríos). Es la única puerta de entrada. Hoy recibe `originY` y
  `step`, **no `originX`**: hay que añadirlo.
- `HeightKey()` es la clave de todo lo que depende de la altura (cortes, océano, placas, ríos, vistas
  grandes): *Age* tiene que entrar ahí solo cuando no es 0.
- La rejilla de los ríos muestrea su propia altura con `CombineHeight`: debe leer la altura **sin**
  erosionar, o la erosión se alimentaría de sí misma.

## Propuesta de partición
- **H2a (primera sesión):** el job de erosión, el campo de diferencia, la perilla *Age* y verlo en la
  vista, ×4 y ×32.
- **H2b:** lo que pida la imagen: sedimento en las llanuras, difusión de laderas, cobertura vegetal
  (D-H2-4).

## Propuesta de diseño de H2a
1. **Dónde se calcula:** en la rejilla del planeta de H1 (1024 × 512, ~39 km).
2. **Cómo llega a la vista:** no se guarda el relieve nuevo, sino la **diferencia** `Δ = erosionado −
   original` por celda. `CombineHeight` suma Δ, interpolada, a la altura fina. Así se conserva el
   detalle del ruido y nada cambia al arrastrar.
3. **La cuenta** (Braun y Willett 2013, `n = 1`): de la celda más baja a la más alta,
   `h = (h_antes + F · h_receptora) / (1 + F)`, con `F = K · dt · caudal^m / distancia`. Sin iterar y
   estable con pasos grandes. Cada paso: relleno → D8 → caudal → cuenta.
4. **La costa no se mueve:** solo se erosiona tierra, y nunca por debajo del mar (nivel base 0). Así el
   mar, el océano y el corte de % agua deberían quedar igual. **Hipótesis: comprobarla con una prueba.**
5. **Orden con el clima:** lluvia y temperatura sobre el relieve original, una sola vez. Los ríos y los
   lagos finales se recalculan sobre el relieve erosionado. No se itera en la primera versión.
6. **Sin levantamiento** (`U = 0`): H2a solo gasta. El levantamiento, con las placas (Phase K).

**Alternativas descartadas por ahora:** rejilla de todo el planeta al detalle de la vista (8192 × 4096,
33 millones de celdas: no cabe en el S22); erosionar solo la vista (cambiaría al arrastrar, como los
ríos sin rejilla fija).

## Decisiones para Claudio al empezar
| Id | Pregunta | Recomendación |
| --- | --- | --- |
| D-H2-5 (nueva) | ¿Erosión en la rejilla de 39 km (valles anchos, coherentes) o esperar a una más fina? | La de 39 km. Es barata y se ve en la vista, ×4 y ×32; los cañones finos, con el zoom (PL-7). |
| D-H2-6 (nueva) | ¿La costa se queda fija? | Sí en H2a: no toca océano ni clima. |
| D-H2-1 | ¿Difusión de ladera? | Después (H2b). |
| D-H2-2 | ¿`n = 1`? | Sí: directo y estable. |
| D-H2-3 | ¿En vivo o al soltar la perilla? | Medir. Estimación sin verificar: el agua cuesta ~46 ms por pasada en el S22, así que 20 pasos rondan 1 s; si se confirma, al soltar y en caché. |
| D-H2-4 | ¿Cobertura vegetal? | Dial apagado, en H2b. |

## Riesgos que vigilar
- **Valles con escalones:** Δ a 39 km son 8 píxeles de la vista; con interpolación bilineal pueden
  verse facetas. Mirar primero la imagen; si pasa, interpolación más suave.
- **El río dibujado y el valle no coinciden:** el nodo del río busca el punto más bajo de la altura
  fina; comprobar que cae dentro del valle tallado.
- **Los lagos se vacían con la edad:** la salida se erosiona y el lago baja. Es lo que pasa en la
  realidad, pero hay que decidir si gusta.
- **Las unidades de K:** sin calibrar. Elegirla mirando, y decirlo.

## Pruebas (DoD de H2a)
- *Age* 0: mismas huellas que hoy en las vistas (código B y los dos de H1) y mismo texto del código.
- Ninguna celda sube; ninguna baja del mar; la máscara de tierra es idéntica.
- Toda la tierra sigue drenando al mar o a un lago; el agua cuadra.
- Burst = C# y Burst dos veces igual. Vista movida un cuarto: misma altura en el solape.
- Más edad, menos altura media (monótono) en tres semillas.
- Tiempo por paso en el PC y el S22. Suite 415/415. PASS de Claudio en el editor y el S22.

## Cómo probar sin molestar a Claudio (funcionó en H1)
Un script temporal de editor que crea un `NoiseLab`, aplica un código por reflexión (`ApplyCode`,
`RefreshView`, `MakeBigPicture`, `BurstCheck`), guarda PNG y huellas, lanzado con `-batchmode
-executeMethod`. Con el Unity de Islands cerrado, en el anfitrión (y se borra al terminar, con su
`.meta`). Abierto, en un proyecto mínimo en la carpeta temporal con `ProjectSettings` y `Packages` del
anfitrión. Sacar las huellas de **antes** de tocar nada.

## Fuera de alcance
H3 (meandros), H4 (deltas), levantamiento y placas, que los lagos cambien el clima (PL-16 punto 6),
cambios en `Runtime/`.
