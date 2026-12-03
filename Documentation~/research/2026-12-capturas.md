# Capturas — December 2026

Ideas, links and videos delivered with `/capturar` that belong to Islands. Most recent first. Research material, not authority. Trace in `../../../_comun/capturas/registro.md`.

## 2026-12-03 · Mazes with knobs (*Procedural Level Design in Eldritch*)
- **Type and origin:** video, David Pittman (Minor Key Games), GDC 2015, «Procedural Level Design in Eldritch», https://youtu.be/BYN0PJOdvzs (50:13). Full transcript read. Wrapped (in Spanish): https://claude.ai/artifact/TMn7emDMmPCnC9LZq8kpkH (source: [`2026-12-02_eldritch_niveles_wrapped.html`](2026-12-02_eldritch_niveles_wrapped.html)).
- **What Claudio said:** «Perfecto. Guarda todo. Creo que lo interesante sería agregar este sistema a nuestro catálogo ya existentes de sistemas de generación de dungeons o mapas»
- **What it is:** a design talk on how Eldritch builds levels: a 3D maze (biased Prim), handbuilt voxel modules with fixed face contracts, then spawners and placement rules. Light contrast only (design talk).
- **In plain words:** see the catalogue entry, which holds the full reconstruction: [`Games Worldgen/Eldritch Levelgen.md`](Games%20Worldgen/Eldritch%20Levelgen.md). Key points: knock random walls down after Prim for loops (20:40, the biggest win); seed shop and exit before the maze (21:01); 64 → 24 module configurations by rotation, kit sized from 10,000 generated mazes (22:15–28:56); dominant theme with fallback (30:11); loot in dead ends, traps in hallways, enemies at junctions (37:51).
- **Contrast (2026-12-02):** ✅ Prim yields a spanning tree (no loops). ✅ 24 = 6 horizontal shapes × 4 up/down combinations. ✅ Released 21-Oct-2013, «Very Positive» on Steam. Development time only from the talk.
- 💡 agent · **Possible use here** (proposals, nothing designed): a maze layout with the two Prim knobs and a knock-down ratio as the cheapest loops before backlog #5; degree-based placement for Phase N via `MaskNeighborOps2D`; the 10,000-seed report as the "report first" step of proposal #3 / Phase P; dominant theme with fallback for PL-21. Details in §F of the catalogue entry.
- **Visual references:** general catalogue, i 3176–3187 (`../../../referencias-visuales/lotes/2026-12-03.md`).
- **To go deeper:** Kazemi, «Spelunky Generator Lessons»; Boris the Brave, «Dungeon Generation in Unexplored»; Pittman's Gamasutra postmortem (Jan-2014).
- **State:** seed, research reference. Not on the current path (PL-16: rain and aridity).

## 2026-12-02 · Texturing an object that has no UVs (*How to texture a procedural object*)
- **Type and origin:** video, The Art of Code (Martijn Steinrucken), «How to texture a procedural object», https://youtu.be/VaYyPTw0V84 (51:00, about 5 years old). Full transcript read (auto captions). Wrapped (in Spanish): https://claude.ai/artifact/8HeepgC6TEN4WXEcGFJv1e (source: [`2026-12-02_texturas_objetos_procedurales_wrapped.html`](2026-12-02_texturas_objetos_procedurales_wrapped.html)).
- **What Claudio said:** «Genial Guarda todo y cerramos esta sesión.»
- **What it is:** a live Shadertoy tutorial on putting an image texture on a ray-marched object (a signed distance function, no mesh, no UV map). Standard technique, so no field contrast was done.
- **In plain words:**
  - **UV coordinates** (2:17–5:40): asking a texture for a colour means giving it two numbers in 0–1. Painting them as red and green shows them.
  - **Outside 0–1** (5:49–9:10; 41:38–43:10): *repeat* keeps the fractional part (so `uv * 2` gives four copies and adding time scrolls forever); *clamp* stretches the last row and column. Repeat can be done by hand with `fract`.
  - **Filters** (10:23–15:20): *nearest* gives blocks (right for pixel art); *linear* (bilinear in Unity) blends neighbours; *mipmaps* are pre-shrunk copies picked by on-screen size, which fix shimmering when the texture is far away.
  - **From 3D to 2D** (15:37–19:15): the simplest map drops one coordinate (`p.xy`), a projection. It is right on the face that looks at the projector and smeared on the sides. `* 0.5 + 0.5` moves a −1..1 range to 0..1.
  - **Pick the projection with the normal** (19:22–24:20): sample all three planes and weight each by the absolute normal component of the axis it does not use: `colYZ * n.x + colXZ * n.y + colXY * n.z`.
  - **One transform function** (24:28–28:07): if the object is rotated in the distance function but the UVs use the unrotated point, the texture swims. Put the transform in one function and call it from both places.
  - **Triplanar mapping** (28:16–33:50): the same blend on a sphere. No poles, no UV layout to design; good for organic shapes. Sharpen the blend with `n *= pow(n, k)` and renormalise with `n /= n.x + n.y + n.z`, or the seams go dark. A sharp blend shows seams; k = 2 hides them (44:35).
  - **Polar mapping** (34:27–41:05): for a band around the sphere, `u = atan(p.x, p.z) / 2π + 0.5`, `v = p.y / height + 0.5`. It has poles where the texture pinches; fade them out with `smoothstep` on `abs(p.y)`.
  - **Displacement** (43:19–50:10): sampling a texture inside the distance function changes the shape. It needs a low-detail texture; a normal photo gives a spiky result. Gaps when rotating are overstepping: shorten the march step.
- 💡 agent · **Possible use here** (proposals, nothing designed):
  - **The closed planet is already "repeat" on one axis.** R6 in [`../planning/active/NoiseLab_Migration_Matrix.md`](../planning/active/NoiseLab_Migration_Matrix.md) (`SampleCylinder`, east–west wrap, measured seam in `changelog-ssot.md`) is the polar idea applied to noise. Showing that world as a spinning globe would bring back the pole pinch of the polar mapping.
  - **Triplanar for 3D terrain.** The usual answer for generated terrain with walls, cliffs or caves, because it needs no UV map. No such 3D view was found in the active plans.
  - **Noise needs no projection.** With Islands.Noise the value can be evaluated at the 3D point directly; triplanar is only needed when the texture is an image. Not checked against the code.
  - **Displacement = heightmap.** Same idea as the height field; the value could also come from a signal (the «audio-reactive landscapes» idea).
  - Table «which technique for which case»: card 12 of the wrapped.
- **Visual references:** general catalogue, i 3163–3175 (`../../../referencias-visuales/lotes/2026-12-02-e.md`).
- **Caveats:** the video is Shadertoy ray marching; in Unity with meshes the concept is the same but the code lives in the material shader or Shader Graph. Two things the video does not say (from memory, not looked up): triplanar costs three texture reads per pixel, and polar mapping shows a thin line at the seam when mipmaps are on.
- **To go deeper:** «Ray Marching for Dummies» (same channel); Inigo Quilez on biplanar mapping (iquilezles.org); Ben Golus, «Normal Mapping for a Triplanar Shader».
- **State:** seed, technical reference. Not on the current path (PL-16: rain and aridity).
