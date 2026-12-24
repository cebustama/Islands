# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice «continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** (el historial está en `changelog-ssot.md`).

Escrito: 2026-12-24, de madrugada, tras la 0.14.30.

---

Proyecto Islands.PCG, NoiseLab: **«Lugares con historia»** (propuesta, **sin confirmar**: preguntar en una línea antes de programar). Empieza por una investigación corta, Chile primero. Lo que falle al jugar la 0.14.30 va antes.

**Antes de empezar, en dos minutos:**
1. `git status` y `git log -3` en Islands; compararlos con `CURRENT_STATE.md`.
2. Leer lo que Claudio contestó: `db_list` de `respuestas` en «Recoger y lanzar» (https://claude.ai/artifact/LtEhH1jeA79J8B9EyMp5ym, slug `a105019c-6b10-4334-9d86-66407a54b844`), «Encontrar al guanaco» (slug `67c712ef-68bb-4e23-bd13-c8cf74d89a92`) y «Las manos de la caza» (slug `d9aa308c-fbee-41f6-90e7-3b07249159d7`); y la ficha `islands-recoger-y-lanzar` de «Pendientes por probar».
3. Sacar sus partidas y su informe del S22 por adb, si está al alcance. Nuevo en el registro: `take`, `pin`, `torch` con lo que queda.
4. Recordar el foco general (`_comun/foco.md`: Carrera y ALWTTT) en una línea.

## Tanda B: lugares con historia (idea de Claudio, 24-dic)
**En sus términos:** luciérnagas de noche; una laguna rodeada de árboles con luciérnagas y reflejos pixelados en el agua, como los destellos de luna; lugares «a mano», que dependan del bioma y de las características de la celda y no del worldgen grueso; guanacos muertos, frescos o antiguos, con su causa (hambre, sed, depredador); otros animales sencillos con la receta del guanaco.
**Apuntes del agente, sin aceptar:**
- Receta de lugar = condición sobre la celda + sorteo raro y determinista + arreglo pequeño + **señal que se ve de lejos**.
- Candidatos: laguna con luciérnagas, guanaco muerto con cóndores, árbol gigante solitario, vega en el desierto. La causa se lee en el sitio: sed, lejos del agua; hambre, en nieve; puma, medio tapado con ramas.
- `DrawGlints` (`NoiseLab.Drift.cs`) dibuja los destellos sin guardar estado: base para luciérnagas y reflejos.
- Animales, de fácil a difícil: cóndor, ñandú, pudú, caiquén, zorro culpeo. Antes, que cada `Animal` lleve su especie: `Species.Guanaco` está escrito a mano en unas 19 líneas.
- Fauna, luciérnagas chilenas y conducta del puma: **de memoria**, por comprobar en la investigación.

## Tanda C: ver de más lejos y de otras maneras (después)
- Zoom :2, :4 y :8 con signos (152, 305 y 610 m de lado). La ventana de reglas sigue en 64 celdas. A :4 y :8 un signo vale por un bloque. A :8, hasta 9 baldosas, justo `WalkTilesKept`; cada nueva, unos 100 ms en el PC.
- Otros dibujos, por `plainView` (`NoiseLab.Near.cs`): relieve apilado primero, luego isométrico tipo Roller Coaster Tycoon; wireframe y bloques piden 3D (`planning/exploration/NoiseLab_Views_Catalog.md`, PL-13).

## Supervivencia (aceptada el 22-dic) y «El puma»
Los objetos ya están (`NoiseLab.Items.cs`) y la antorcha ya se agota: lo que falta es sed, hambre, refugio, fuego que pide madera y ropa (`Body.warmth`). Primera rebanada propuesta, sin aceptar: carne, piel y hambre. Aceptados los objetos, la bosta seca como combustible es una idea del agente.

## Decisiones que esperan, sin respuesta
Que nadar apague la antorcha; quitar «analizar» en difícil; abrir en zoom ×2; carne, piel y hambre como primera rebanada; «Lugares con historia» como próxima tanda.

## Lo que hay desde la 0.14.30
- **`NoiseLab.Items.cs`:** tabla `Items` (peso, tres alcances, ruido, aturdimiento, cuántos se llevan). `LooseAt` es un sorteo por celda: no se guarda nada salvo `itemsTaken` y `itemsFell`. `StonyAt` dice dónde hay piedras sin fin. Un objeto nuevo es una fila más, su regla en `LooseAt` y sus textos.
- `stones` es ahora `has[Stone]`. `SetTorch` gasta un palo si `TorchBurns` (partida, aventura o batería).
- `pinned` dibuja lo mismo que `looked` sin Mirar. Los botones que dependen del momento van en `DrawChips`, al pie de la imagen: no caben más filas.
- El centro de la cruceta es `WaitTurn` (`IdleTick` de 1 s).
- **Toda nota nueva de una partida** pide su línea en `NotesEs`, `SenseSaid` o `Said`, y en `Notes()` de `ClaudeScreensBridge.cs`. Todo mando que afecte a una partida se fija en `GameStep` y va en `ToolsKept`.
- **Batería:** tramos `take`, `hold stone|stick|dung`, `to stone|stick|gravel`. Una aventura empieza siempre a las 8: para probar de noche, `foot`, `hour` y `time` sin `adventure`.

**Hecho cuando** (cada tanda): suite en verde, *Run all tests* con 0 distintas, `screens.trigger` todo True, batería, build en el S22, ficha en «Pendientes por probar» y wrapped.

## Estado comprobado (24-dic, editor, código final)
Suite 415/415 (01:19); batería `objetos`, 9 de 9; *Run all tests* (01:21), sentidos 0 de 4.096 distintas y objetos 0 de 3.224; pantallas, todo True con `adventure=1, start=2`, 73 notas, todas en castellano.
Build de Android 0.14.30 (código 29), sin errores, instalada en el S22 a la 01:30; abre sin excepciones.
**Sin verificar:** nada de la 0.14.30 se ha jugado con el dedo; el coste en el S22; si se encuentran palos y piedras cuando hacen falta. Con `adventure=12, start=5` las pantallas daban un False en la 0.14.28, sin investigar.

**Sus partidas de la 0.14.29:** tocó su primer guanaco en 182 pasos con una piedra a 9,8 m; gastó tres al 0 % y siguió sin piedras. Mantuvo las flechas y usó «mi punto».

## Fuera de la próxima tanda
La ventana rectangular (aceptada, en tanda propia), `Runtime/`.

## Material
- `ARRANQUE_animales.md`, `CURRENT_STATE.md`, `changelog-ssot.md`.
- `research/2026-12-24-items-and-torch.md`; `research/2026-12-24-tracks-and-water.md`; `research/2026-12-18-chile-biomes-and-flora.md`.
- «Sigamos con los ríos»: `ARRANQUE_rios.md`.
